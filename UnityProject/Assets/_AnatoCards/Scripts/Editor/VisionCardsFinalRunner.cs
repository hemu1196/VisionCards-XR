using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AnatoCards.AI;
using AnatoCards.Core;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using VisionCards.Cards;
using VisionCards.Learning;

namespace AnatoCards.Editor
{
    /// <summary>
    /// End-to-end automated regression test suite (Phases 4–10) + Windows standalone builder.
    /// </summary>
    public static class VisionCardsFinalRunner
    {
        private const string ScenePath = "Assets/_AnatoCards/Scenes/SkullExplorer.unity";
        private const string ReportPath = "D:/VisionCards-XR/Tests/visioncards_final_regression_report.json";
        private const string WindowsBuildExe = "D:/VisionCards-XR/Builds/Windows/VisionCardsXR.exe";
        private const string BuildReportPath = "D:/VisionCards-XR/Tests/visioncards_final_windows_build_report.json";

        [MenuItem("VisionCards XR/Run Final Regression Suite")]
        public static void RunFinalRegression()
        {
            var checks = new List<TestCheck>();
            bool allPassed = true;
            void Rec(string name, bool passed, string detail)
            {
                checks.Add(new TestCheck { name = name, passed = passed, detail = detail });
                if (!passed) allPassed = false;
                Debug.Log($"[VCXR_FINAL] {(passed ? "PASS" : "FAIL")} | {name} — {detail}");
            }

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var app = UnityEngine.Object.FindFirstObjectByType<AnatomyLabAppController>(FindObjectsInactive.Include);
            if (app == null) throw new InvalidOperationException("AnatomyLabAppController not found!");
            app.InitializeAll("earth");

            // 1. Bilingual LearningContent bundled & loaded (5 modules, 100 questions)
            var bilingual = new BilingualLearningLibrary();
            bilingual.LoadAllFromResources();
            Rec("BilingualContent_5Mods100Qs", bilingual.TotalLoadedModules == 5 && bilingual.TotalLoadedQuestions == 100,
                $"modules={bilingual.TotalLoadedModules}, questions={bilingual.TotalLoadedQuestions}");

            // 2. CardRecognitionManager payload validation
            bool pOk = CardRecognitionManager.TryParsePayload("VCXR|v1|VC-003|earth", out string cid, out string mid, out _);
            bool badRejected = !CardRecognitionManager.TryParsePayload("BAD|PAYLOAD", out _, out _, out _);
            Rec("CardPayloadParser_ValidAndInvalid", pOk && cid == "VC-003" && mid == "earth" && badRejected,
                $"valid=({cid},{mid}), badRejected={badRejected}");

            // 3. All 5 core modules + bonus Brain mapped with 0 unmapped & 0 missing colliders
            int totalMeshes = 0;
            bool allModsOk = true;
            var expected = new (string id, int count)[]
            {
                ("earth", 6),
                ("human_skull", 50),
                ("solar-system", 12),
                ("human_heart", 18),
                ("volcano", 8),
                ("human_brain", 144),
            };
            foreach (var e in expected)
            {
                bool ok = app.SwitchModel(e.id);
                int cnt = app.ModelController.Parts.Count;
                int unm = app.ModelController.UnmappedBoneCount;
                int mc = app.ModelController.Parts.Count(p => p.Collider == null);
                totalMeshes += cnt;
                if (!ok || cnt != e.count || unm != 0 || mc != 0) allModsOk = false;
            }
            Rec("All6Models_238MeshesZeroUnmapped", allModsOk && totalMeshes == 238, $"totalMeshes={totalMeshes}");

            // 4. Telugu localized title & intro check
            bilingual.ActiveLanguage = "te";
            string teTitle = bilingual.GetLocalizedTitle("earth", "fallback");
            bool hasTelugu = teTitle.Any(ch => ch >= '\u0C00' && ch <= '\u0C7F');
            Rec("TeluguLocalization_Earth", hasTelugu, $"title='{teTitle}'");

            // 5. AI command allowlist rejects arbitrary command
            bool badAi = !AnatomyAIActionValidator.TryDispatch(new AnatomyAIActionCommand { action = "ExecShell" }, app, out _);
            Rec("AI_AllowlistRejectsUnsafe", badAi, "ExecShell rejected");

            // 6. All 5 cards present in mixed order inside anatomy_models.json
            var catJson = Resources.Load<TextAsset>("AnatomyData/anatomy_models");
            bool hasOrder = catJson != null && catJson.text.Contains("\"VC-003\", \"VC-001\", \"VC-004\", \"VC-002\", \"VC-005\"");
            Rec("MixedPresentationOrder", hasOrder, "VC-003 -> VC-001 -> VC-004 -> VC-002 -> VC-005");

            app.Library.UnloadActiveModel();
            var rep = new TestReport
            {
                timestamp = DateTime.UtcNow.ToString("o"),
                unityVersion = Application.unityVersion,
                allPassed = allPassed,
                passedCount = checks.Count(c => c.passed),
                totalCount = checks.Count,
                checks = checks
            };
            File.WriteAllText(ReportPath, JsonUtility.ToJson(rep, true));
            Debug.Log($"[VCXR_FINAL] SUMMARY: {rep.passedCount}/{rep.totalCount} passed -> {ReportPath}");
            if (!allPassed && Application.isBatchMode) EditorApplication.Exit(2);
        }

        [MenuItem("VisionCards XR/Build Final Windows Standalone")]
        public static void BuildFinalWindows()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(WindowsBuildExe));
            var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = WindowsBuildExe,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            });
            var s = r.summary;
            var json = new BuildJsonReport
            {
                timestamp = DateTime.UtcNow.ToString("o"),
                result = s.result.ToString(),
                outputPath = s.outputPath,
                totalSizeBytes = (long)s.totalSize,
                totalErrors = s.totalErrors,
                totalWarnings = s.totalWarnings,
                buildTimeSeconds = s.totalTime.TotalSeconds
            };
            File.WriteAllText(BuildReportPath, JsonUtility.ToJson(json, true));
            Debug.Log($"[VCXR_FINAL_BUILD] Result={s.result} | Size={s.totalSize / (1024f * 1024f):F2} MB | Errors={s.totalErrors} | Warnings={s.totalWarnings}");
            if (s.result != BuildResult.Succeeded && Application.isBatchMode) EditorApplication.Exit(3);
        }

        [Serializable] private class TestCheck { public string name; public bool passed; public string detail; }
        [Serializable] private class TestReport { public string timestamp; public string unityVersion; public bool allPassed; public int passedCount; public int totalCount; public List<TestCheck> checks; }
        [Serializable] private class BuildJsonReport { public string timestamp; public string result; public string outputPath; public long totalSizeBytes; public int totalErrors; public int totalWarnings; public double buildTimeSeconds; }
    }
}
