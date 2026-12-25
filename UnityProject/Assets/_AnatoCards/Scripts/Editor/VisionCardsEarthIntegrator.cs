using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AnatoCards.AI;
using AnatoCards.Anatomy;
using AnatoCards.Core;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace AnatoCards.Editor
{
    public static class VisionCardsEarthIntegrator
    {
        private const string EarthFbx = "Assets/_AnatoCards/Models/EarthStructure.fbx";
        private const string EarthPrefab = "Assets/_AnatoCards/Resources/AnatomyModels/EarthStructure.prefab";
        private const string OpaqueMatPath = "Assets/_AnatoCards/Materials/Mat_AnatomyOpaque.mat";
        private const string ScenePath = "Assets/_AnatoCards/Scenes/SkullExplorer.unity";
        private const string TestsDir = "D:/VisionCards-XR/Tests";
        private const string ReportPath = "D:/VisionCards-XR/Tests/visioncards_phase3_earth_report.json";
        private const string WindowsBuildExe = "D:/VisionCards-XR/Builds/Windows/VisionCardsXR.exe";
        private const string BuildReportPath = "D:/VisionCards-XR/Tests/visioncards_windows_build_report.json";

        [MenuItem("VisionCards XR/Integrate Earth Module (VC-003)")]
        public static void IntegrateEarthModule()
        {
            // Safe branding update (preserves all GUIDs and scenes)
            PlayerSettings.companyName = "VisionCards XR";
            PlayerSettings.productName = "VisionCards XR";

            // 1. Enable pre-baked triangle collision on EarthStructure.fbx (0 warnings!)
            var imp = AssetImporter.GetAtPath(EarthFbx) as ModelImporter;
            if (imp == null) throw new FileNotFoundException($"Missing {EarthFbx}");
            imp.globalScale = 1f;
            imp.useFileScale = true;
            imp.importNormals = ModelImporterNormals.Import;
            imp.importBlendShapes = false;
            imp.importCameras = false;
            imp.importLights = false;
            imp.importAnimation = false;
            imp.animationType = ModelImporterAnimationType.None;
            imp.isReadable = true;
            imp.materialImportMode = ModelImporterMaterialImportMode.None;
            var so = new SerializedObject(imp);
            var prop = so.FindProperty("m_PreBakeTriangleCollisionMesh") ?? so.FindProperty("preBakeTriangleCollisionMesh");
            if (prop != null) { prop.boolValue = true; so.ApplyModifiedPropertiesWithoutUndo(); }
            imp.SaveAndReimport();

            string metaPath = EarthFbx + ".meta";
            if (File.Exists(metaPath))
            {
                string meta = File.ReadAllText(metaPath);
                if (meta.Contains("preBakeTriangleCollisionMesh: 0"))
                {
                    File.WriteAllText(metaPath, meta.Replace("preBakeTriangleCollisionMesh: 0", "preBakeTriangleCollisionMesh: 1"));
                    AssetDatabase.ImportAsset(EarthFbx, ImportAssetOptions.ForceUpdate);
                }
            }

            // 2. Build EarthStructure.prefab rotated so quarter-cutaway faces camera (-Z, slight +X)
            var fbxGo = AssetDatabase.LoadAssetAtPath<GameObject>(EarthFbx);
            var opaqueMat = AssetDatabase.LoadAssetAtPath<Material>(OpaqueMatPath);
            var inst = (GameObject)UnityEngine.Object.Instantiate(fbxGo);
            inst.name = "EarthStructure";
            var renderers = inst.GetComponentsInChildren<MeshRenderer>(true);
            foreach (var r in renderers)
            {
                r.sharedMaterial = opaqueMat;
                r.shadowCastingMode = ShadowCastingMode.On;
                r.receiveShadows = true;
                var mc = r.GetComponent<MeshCollider>();
                if (mc == null) mc = r.gameObject.AddComponent<MeshCollider>();
                var mf = r.GetComponent<MeshFilter>();
                if (mf != null) mc.sharedMesh = mf.sharedMesh;
                mc.convex = false;
            }

            // Open wedge in Blender was (+X, -Y) -> faces (+X, +Z) or (-Z) after FBX conversion;
            // rotate -90 deg Y so the crisp quarter wedge clearly faces front-right toward the camera.
            inst.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            inst.transform.localPosition += new Vector3(0f, -0.104f - b.min.y, 0f);

            PrefabUtility.SaveAsPrefabAsset(inst, EarthPrefab);
            UnityEngine.Object.DestroyImmediate(inst);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[VCXR] Built {EarthPrefab} ({renderers.Length} layers).");
        }

        private static AnatomyLabAppController LocateAppController()
        {
            var app = UnityEngine.Object.FindFirstObjectByType<AnatomyLabAppController>(FindObjectsInactive.Include);
            if (app != null) return app;
            var sys = GameObject.Find("AnatoCardsSystems");
            if (sys != null) return sys.GetComponent<AnatomyLabAppController>();
            var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            Debug.LogError($"[VCXR] Active scene roots ({roots.Length}): {string.Join(", ", roots.Select(r => r.name))}");
            return null;
        }

        [MenuItem("VisionCards XR/Capture Earth Screenshots")]
        public static void CaptureEarthScreenshots()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var app = LocateAppController();
            if (app == null) throw new InvalidOperationException("AnatomyLabAppController not found in SkullExplorer.unity!");
            var cam = Camera.main;
            if (cam == null) throw new InvalidOperationException("Main Camera not found in SkullExplorer.unity!");
            app.InitializeAll("earth");
            // Warm-up render
            CaptureCam(cam, $"{TestsDir}/_vcxr_warmup.png", 128, 128);
            if (File.Exists($"{TestsDir}/_vcxr_warmup.png")) File.Delete($"{TestsDir}/_vcxr_warmup.png");

            CaptureCam(cam, $"{TestsDir}/vcxr_earth_default.png", 960, 640);
            CaptureCam(cam, "Assets/_AnatoCards/Resources/Previews/preview_earth.png", 256, 256);

            app.SetExplosionFactor(0.45f);
            CaptureCam(cam, $"{TestsDir}/vcxr_earth_exploded.png", 960, 640);

            app.SetExplosionFactor(0f);
            app.HighlightStructureById("earth.outer-core", out _);
            CaptureCam(cam, $"{TestsDir}/vcxr_earth_outercore.png", 960, 640);

            app.Library.UnloadActiveModel();
            AssetDatabase.Refresh();
            Debug.Log("[VCXR] Captured Earth URP screenshots + 256x256 preview_earth.png.");
        }

        [MenuItem("VisionCards XR/Run Full VisionCards Validation")]
        public static void RunValidation()
        {
            var checks = new List<TestCheck>();
            bool allPassed = true;
            void Rec(string name, bool passed, string detail)
            {
                checks.Add(new TestCheck { name = name, passed = passed, detail = detail });
                if (!passed) allPassed = false;
                Debug.Log($"[VCXR_TEST] {(passed ? "PASS" : "FAIL")} | {name} — {detail}");
            }

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var app = LocateAppController();
            if (app == null) throw new InvalidOperationException("AnatomyLabAppController not found in SkullExplorer.unity!");
            app.InitializeAll("human_skull");

            Rec("SkullRegression50Meshes", app.ModelController.Parts.Count == 50 && app.ModelController.UnmappedBoneCount == 0,
                $"count={app.ModelController.Parts.Count}, unmapped={app.ModelController.UnmappedBoneCount}");

            bool heartOk = app.SwitchModel("human_heart");
            Rec("HeartRegression18Meshes", heartOk && app.ModelController.Parts.Count == 18 && app.ModelController.UnmappedBoneCount == 0,
                $"count={app.ModelController.Parts.Count}, unmapped={app.ModelController.UnmappedBoneCount}");

            bool earthOk = app.SwitchModel("earth");
            int earthCount = app.ModelController.Parts.Count;
            int earthUnmapped = app.ModelController.UnmappedBoneCount;
            int earthMissingCol = app.ModelController.Parts.Count(p => p.Collider == null);
            Rec("EarthLoads6Layers0Unmapped", earthOk && earthCount == 6 && earthUnmapped == 0 && earthMissingCol == 0,
                $"layers={earthCount}, unmapped={earthUnmapped}, missingCol={earthMissingCol}");

            bool ocHighlight = app.HighlightStructureById("earth.outer-core", out _) && app.Selection.SelectedBone?.Metadata?.id == "earth.outer-core";
            Rec("EarthOuterCoreSelectable", ocHighlight, "earth.outer-core resolved & highlighted");

            var baseline = app.ModelController.Parts.ToDictionary(p => p.Name, p => p.Transform.localPosition);
            app.SetExplosionFactor(1f);
            float disp = app.ModelController.Parts.Max(p => Vector3.Distance(baseline[p.Name], p.Transform.localPosition));
            app.SetExplosionFactor(0f);
            float err = app.ModelController.Parts.Max(p => Vector3.Distance(baseline[p.Name], p.Transform.localPosition));
            Rec("EarthExplodedLayersReversible", disp > 0.02f && err < 1e-5f, $"disp={disp:F4}m, err={err:F7}m");

            bool lessonOk = app.StartGuidedLesson("earth_layers", out _);
            app.Guided.NextStep();
            bool lessonStepOk = lessonOk && app.Guided.CurrentStepIndex == 1;
            app.Guided.StopLesson();
            Rec("EarthGuidedLesson", lessonStepOk, "earth_layers stepped 0 -> 1 cleanly");

            bool qOk = app.Assessment.StartQuizForModel("earth", out _);
            app.Assessment.SubmitMultipleChoice(2); // Outer core
            bool qScoreOk = qOk && app.Assessment.CorrectCount == 1;
            app.Assessment.StopQuiz();
            Rec("EarthQuizScoring", qScoreOk, "QE1 scored correctly (1/1)");

            // All 5 finalized VisionCards IDs VC-001..VC-005
            string[] expectedIds = { "VC-001", "VC-002", "VC-003", "VC-004", "VC-005" };
            var missingCards = expectedIds.Where(id => app.CardCatalog.ResolveCardId(id) == null).ToList();
            bool qrFormatOk = expectedIds.All(id => app.CardCatalog.ResolveCardId(id).qrPayload.StartsWith("VCXR|v1|" + id + "|"));
            Rec("All5VisionCardsRegistered", missingCards.Count == 0 && qrFormatOk,
                missingCards.Count == 0 ? "VC-001..VC-005 mapped with VCXR|v1| payloads" : string.Join(",", missingCards));

            // Pre-baked collision enabled on Earth FBX too
            bool earthBaked = File.ReadAllText(EarthFbx + ".meta").Contains("preBakeTriangleCollisionMesh: 1");
            Rec("EarthPreBakedCollision", earthBaked, $"preBakeTriangleCollisionMesh={earthBaked}");

            // AI action allowlist rejects arbitrary command
            bool badAiRejected = !AnatomyAIActionValidator.TryDispatch(new AnatomyAIActionCommand { action = "RunArbitraryCSharp" }, app, out _);
            Rec("AISafetyAllowlist", badAiRejected, "Arbitrary command rejected");

            // Bonus Brain still works
            bool brainOk = app.SwitchModel("human_brain") && app.ModelController.Parts.Count == 144 && app.ModelController.UnmappedBoneCount == 0;
            Rec("BrainBonusRegression144", brainOk, $"count={app.ModelController.Parts.Count}");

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
            Debug.Log($"[VCXR_TEST] SUMMARY: {rep.passedCount}/{rep.totalCount} passed -> {ReportPath}");
            if (!allPassed && Application.isBatchMode) EditorApplication.Exit(2);
        }

        [MenuItem("VisionCards XR/Build Windows Standalone")]
        public static void BuildWindows()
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
            Debug.Log($"[VCXR_BUILD] Result={s.result} | Size={s.totalSize / (1024f * 1024f):F2} MB | Errors={s.totalErrors} | Warnings={s.totalWarnings}");
            if (s.result != BuildResult.Succeeded && Application.isBatchMode) EditorApplication.Exit(3);
        }

        private static void CaptureCam(Camera cam, string outPath, int w, int h)
        {
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            var prevT = cam.targetTexture;
            var prevA = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(outPath, tex.EncodeToPNG());
            cam.targetTexture = prevT;
            RenderTexture.active = prevA;
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(tex);
        }

        [Serializable] private class TestCheck { public string name; public bool passed; public string detail; }
        [Serializable] private class TestReport { public string timestamp; public string unityVersion; public bool allPassed; public int passedCount; public int totalCount; public List<TestCheck> checks; }
        [Serializable] private class BuildJsonReport { public string timestamp; public string result; public string outputPath; public long totalSizeBytes; public int totalErrors; public int totalWarnings; public double buildTimeSeconds; }
    }
}
