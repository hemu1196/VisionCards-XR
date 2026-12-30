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
using VisionCards.Animations;

namespace AnatoCards.Editor
{
    public static class VisionCardsModulesIntegrator
    {
        private const string OpaqueMatPath = "Assets/_AnatoCards/Materials/Mat_AnatomyOpaque.mat";
        private const string ScenePath = "Assets/_AnatoCards/Scenes/SkullExplorer.unity";
        private const string EarthFbx = "Assets/_AnatoCards/Models/EarthStructure.fbx";
        private const string EarthPrefab = "Assets/_AnatoCards/Resources/AnatomyModels/EarthStructure.prefab";
        private const string HeartPrefab = "Assets/_AnatoCards/Resources/AnatomyModels/HumanHeart.prefab";
        private const string SolarFbx = "Assets/_AnatoCards/Models/SolarSystem.fbx";
        private const string SolarPrefab = "Assets/_AnatoCards/Resources/AnatomyModels/SolarSystem.prefab";
        private const string VolcanoFbx = "Assets/_AnatoCards/Models/Volcano.fbx";
        private const string VolcanoPrefab = "Assets/_AnatoCards/Resources/AnatomyModels/Volcano.prefab";
        private const string TestsDir = "D:/VisionCards-XR/Tests";
        private const string ReportPath = "D:/VisionCards-XR/Tests/visioncards_phase4_all_modules_report.json";
        private const string WindowsBuildExe = "D:/VisionCards-XR/Builds/Windows/VisionCardsXR.exe";
        private const string BuildReportPath = "D:/VisionCards-XR/Tests/visioncards_windows_build_report.json";

        [MenuItem("VisionCards XR/Integrate All 5 Modules (Fix Earth + Solar + Volcano)")]
        public static void IntegratePhase4Modules()
        {
            ConfigureModelImporterPreBaked(SolarFbx);
            ConfigureModelImporterPreBaked(VolcanoFbx);

            // 1. Fix Earth (VC-003) cutaway orientation so the core faces squarely toward default camera
            FixEarthOrientation();

            // 2. Build SolarSystem.prefab (VC-004) with SolarSystemAnimator
            BuildPrefabFromFbx(
                SolarFbx, SolarPrefab, "SolarSystem",
                localRotEuler: new Vector3(0f, 0f, 0f),
                targetMaxSpan: 0.44f,
                bottomLiftOffset: -0.05f,
                attachAnimator: go =>
                {
                    if (go.GetComponent<SolarSystemAnimator>() == null)
                        go.AddComponent<SolarSystemAnimator>();
                });

            // 3. Build Volcano.prefab (VC-005) with VolcanoEruptionController (flat cutaway facing camera -Z)
            BuildPrefabFromFbx(
                VolcanoFbx, VolcanoPrefab, "Volcano",
                localRotEuler: new Vector3(0f, 180f, 0f),
                targetMaxSpan: 0.30f,
                bottomLiftOffset: -0.104f,
                attachAnimator: go =>
                {
                    if (go.GetComponent<VolcanoEruptionController>() == null)
                        go.AddComponent<VolcanoEruptionController>();
                });

            // 4. Attach HeartAnimationController cleanly to HumanHeart.prefab if missing
            var heartRoot = PrefabUtility.LoadPrefabContents(HeartPrefab);
            if (heartRoot != null)
            {
                if (heartRoot.GetComponent<HeartAnimationController>() == null)
                {
                    heartRoot.AddComponent<HeartAnimationController>();
                    PrefabUtility.SaveAsPrefabAsset(heartRoot, HeartPrefab);
                }
                PrefabUtility.UnloadPrefabContents(heartRoot);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[VCXR] Phase 4 integration complete: Earth oriented, SolarSystem + Volcano prefabs built, Heart animator wired.");
        }

        private static void ConfigureModelImporterPreBaked(string fbxPath)
        {
            var imp = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
            if (imp == null) throw new FileNotFoundException($"Missing FBX: {fbxPath}");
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

            string metaPath = fbxPath + ".meta";
            if (File.Exists(metaPath))
            {
                string meta = File.ReadAllText(metaPath);
                if (meta.Contains("preBakeTriangleCollisionMesh: 0"))
                {
                    File.WriteAllText(metaPath, meta.Replace("preBakeTriangleCollisionMesh: 0", "preBakeTriangleCollisionMesh: 1"));
                    AssetDatabase.ImportAsset(fbxPath, ImportAssetOptions.ForceUpdate);
                }
            }
        }

        private static void FixEarthOrientation()
        {
            var root = PrefabUtility.LoadPrefabContents(EarthPrefab);
            if (root == null) throw new FileNotFoundException($"Missing {EarthPrefab}");

            // Previous rotation (0, 180, 0) showed the side of the quarter wedge (+X).
            // Turning +80 deg around Y (to 260) aims the glowing inner & outer core squarely at the default yaw=24 camera.
            root.transform.localRotation = Quaternion.Euler(0f, 252f, 0f);

            var renderers = root.GetComponentsInChildren<MeshRenderer>(true);
            if (renderers.Length > 0)
            {
                Bounds b = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
                root.transform.localPosition += new Vector3(0f, -0.104f - b.min.y, 0f);
            }

            PrefabUtility.SaveAsPrefabAsset(root, EarthPrefab);
            PrefabUtility.UnloadPrefabContents(root);
            Debug.Log("[VCXR] Earth cutaway oriented toward camera (Y=252 deg).");
        }

        private static void BuildPrefabFromFbx(
            string fbxPath, string prefabPath, string name,
            Vector3 localRotEuler, float targetMaxSpan, float bottomLiftOffset,
            Action<GameObject> attachAnimator)
        {
            var fbxGo = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            var opaqueMat = AssetDatabase.LoadAssetAtPath<Material>(OpaqueMatPath);
            if (fbxGo == null) throw new FileNotFoundException($"Failed to load FBX: {fbxPath}");

            var inst = (GameObject)UnityEngine.Object.Instantiate(fbxGo);
            inst.name = name;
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

            inst.transform.localRotation = Quaternion.Euler(localRotEuler);
            inst.transform.localScale = Vector3.one;

            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            float maxDim = Mathf.Max(b.size.x, b.size.y, b.size.z);
            if (maxDim > 0.001f && targetMaxSpan > 0f)
            {
                float s = targetMaxSpan / maxDim;
                inst.transform.localScale = Vector3.one * s;
            }

            // Recompute bounds after scale and seat cleanly above pedestal
            b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            inst.transform.localPosition = new Vector3(-b.center.x, bottomLiftOffset - b.min.y, -b.center.z);

            attachAnimator?.Invoke(inst);

            PrefabUtility.SaveAsPrefabAsset(inst, prefabPath);
            UnityEngine.Object.DestroyImmediate(inst);
            Debug.Log($"[VCXR] Built {prefabPath} ({renderers.Length} meshes).");
        }

        private static AnatomyLabAppController LocateAppController()
        {
            var app = UnityEngine.Object.FindFirstObjectByType<AnatomyLabAppController>(FindObjectsInactive.Include);
            if (app != null) return app;
            var sys = GameObject.Find("AnatoCardsSystems");
            return sys != null ? sys.GetComponent<AnatomyLabAppController>() : null;
        }

        [MenuItem("VisionCards XR/Capture All Module Screenshots")]
        public static void CaptureAllScreenshots()
        {
            Directory.CreateDirectory(TestsDir);
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var app = LocateAppController();
            if (app == null) throw new InvalidOperationException("AnatomyLabAppController not found!");
            var cam = Camera.main;
            if (cam == null) throw new InvalidOperationException("Main Camera not found!");

            app.InitializeAll("earth");
            CaptureCam(cam, $"{TestsDir}/_warmup.png", 128, 128);
            if (File.Exists($"{TestsDir}/_warmup.png")) File.Delete($"{TestsDir}/_warmup.png");

            // 1. Fixed Earth (VC-003)
            CaptureCam(cam, $"{TestsDir}/vcxr_earth_default_fixed.png", 960, 640);
            CaptureCam(cam, "Assets/_AnatoCards/Resources/Previews/preview_earth.png", 256, 256);

            // 2. Solar System (VC-004) — slightly elevated framing so all orbits read cleanly
            app.SwitchModel("solar-system");
            var solarAnim = app.Library.ActiveInstance.GetComponent<SolarSystemAnimator>();
            if (solarAnim != null) { solarAnim.InitializeOrbits(); solarAnim.StepSimulation(0.8f); }
            app.Orbit.Configure(app.Orbit.Target, 16f, 34f, 0.54f, new Vector3(0f, -0.02f, 0f));
            CaptureCam(cam, $"{TestsDir}/vcxr_solar_system_default.png", 960, 640);
            CaptureCam(cam, "Assets/_AnatoCards/Resources/Previews/preview_solar_system.png", 256, 256);

            // 3. Volcano (VC-005) — front cutaway angle
            app.SwitchModel("volcano");
            var volcAnim = app.Library.ActiveInstance.GetComponent<VolcanoEruptionController>();
            if (volcAnim != null) { volcAnim.Initialize(); volcAnim.StepCycle(6.8f); }
            app.Orbit.Configure(app.Orbit.Target, 14f, 10f, 0.44f, new Vector3(0f, 0.02f, 0f));
            CaptureCam(cam, $"{TestsDir}/vcxr_volcano_default.png", 960, 640);
            CaptureCam(cam, "Assets/_AnatoCards/Resources/Previews/preview_volcano.png", 256, 256);

            app.SetExplosionFactor(0.45f);
            CaptureCam(cam, $"{TestsDir}/vcxr_volcano_exploded.png", 960, 640);

            app.Library.UnloadActiveModel();
            AssetDatabase.Refresh();
            Debug.Log("[VCXR] Captured Earth (fixed), Solar System, and Volcano URP screenshots + previews.");
        }

        [MenuItem("VisionCards XR/Validate All 5 Modules")]
        public static void ValidateAllModules()
        {
            var checks = new List<TestCheck>();
            bool allPassed = true;
            void Rec(string name, bool passed, string detail)
            {
                checks.Add(new TestCheck { name = name, passed = passed, detail = detail });
                if (!passed) allPassed = false;
                Debug.Log($"[VCXR_P4_TEST] {(passed ? "PASS" : "FAIL")} | {name} — {detail}");
            }

            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var app = LocateAppController();
            if (app == null) throw new InvalidOperationException("AnatomyLabAppController not found!");
            app.InitializeAll("earth");

            // Check mixed presentation order & mesh mappings across all 5 + bonus Brain
            var cases = new (string modelId, int expectedMeshes, string cardId)[]
            {
                ("earth", 6, "VC-003"),
                ("human_skull", 50, "VC-001"),
                ("solar-system", 12, "VC-004"),
                ("human_heart", 18, "VC-002"),
                ("volcano", 8, "VC-005"),
                ("human_brain", 144, "BONUS-BRAIN"),
            };

            foreach (var c in cases)
            {
                bool ok = app.SwitchModel(c.modelId);
                int cnt = app.ModelController.Parts.Count;
                int unmap = app.ModelController.UnmappedBoneCount;
                int missingCol = app.ModelController.Parts.Count(p => p.Collider == null);
                Rec($"Module_{c.modelId}", ok && cnt == c.expectedMeshes && unmap == 0 && missingCol == 0,
                    $"card={c.cardId}, meshes={cnt}/{c.expectedMeshes}, unmapped={unmap}, missingCol={missingCol}");
            }

            // Solar System animation & selection check
            app.SwitchModel("solar-system");
            var saturnOk = app.HighlightStructureById("solar-system.saturn", out _);
            var sa = app.Library.ActiveInstance.GetComponent<SolarSystemAnimator>();
            bool solarAnimOk = sa != null;
            if (solarAnimOk) { sa.InitializeOrbits(); sa.StepSimulation(1.0f); sa.Restart(); }
            Rec("SolarSystem_SaturnAndAnimator", saturnOk && solarAnimOk, "Saturn highlighted + orbit step/restart verified");

            // Volcano eruption animator & selection check
            app.SwitchModel("volcano");
            var magmaOk = app.HighlightStructureById("volcano.magma-chamber", out _);
            var va = app.Library.ActiveInstance.GetComponent<VolcanoEruptionController>();
            bool volcAnimOk = va != null;
            if (volcAnimOk) { va.Initialize(); va.StepCycle(7.0f); va.Restart(); }
            Rec("Volcano_MagmaAndAnimator", magmaOk && volcAnimOk, "Magma chamber highlighted + eruption stage step/restart verified");

            // Volcano exploded view reversible
            var vBase = app.ModelController.Parts.ToDictionary(p => p.Name, p => p.Transform.localPosition);
            app.SetExplosionFactor(1f);
            float vDisp = app.ModelController.Parts.Max(p => Vector3.Distance(vBase[p.Name], p.Transform.localPosition));
            app.SetExplosionFactor(0f);
            float vErr = app.ModelController.Parts.Max(p => Vector3.Distance(vBase[p.Name], p.Transform.localPosition));
            Rec("Volcano_ExplodedReversible", vDisp > 0.01f && vErr < 1e-5f, $"disp={vDisp:F4}m, err={vErr:F7}m");

            // Solar + Volcano guided lessons & quizzes
            bool slOk = app.StartGuidedLesson("solar_overview", out _);
            app.Guided.StopLesson();
            bool vlOk = app.StartGuidedLesson("volcano_structure", out _);
            app.Guided.StopLesson();
            Rec("GuidedLessons_SolarAndVolcano", slOk && vlOk, $"solar={slOk}, volcano={vlOk}");

            bool sqOk = app.Assessment.StartQuizForModel("solar-system", out _);
            app.Assessment.SubmitMultipleChoice(1); // Venus
            int sScore = app.Assessment.CorrectCount;
            app.Assessment.StopQuiz();
            bool vqOk = app.Assessment.StartQuizForModel("volcano", out _);
            app.Assessment.SubmitMultipleChoice(1); // Lava
            int vScore = app.Assessment.CorrectCount;
            app.Assessment.StopQuiz();
            Rec("Quizzes_SolarAndVolcano", sqOk && sScore == 1 && vqOk && vScore == 1, $"solar={sScore}/1, volcano={vScore}/1");

            // Pre-baked collision enabled on Solar + Volcano FBXs
            bool solarBaked = File.ReadAllText(SolarFbx + ".meta").Contains("preBakeTriangleCollisionMesh: 1");
            bool volcBaked = File.ReadAllText(VolcanoFbx + ".meta").Contains("preBakeTriangleCollisionMesh: 1");
            Rec("PreBakedCollision_SolarAndVolcano", solarBaked && volcBaked, $"solar={solarBaked}, volcano={volcBaked}");

            // AI allowlist safety
            bool badAiRejected = !AnatomyAIActionValidator.TryDispatch(new AnatomyAIActionCommand { action = "DeleteAllFiles" }, app, out _);
            Rec("AI_SafetyAllowlist", badAiRejected, "Disallowed action rejected");

            // Total 5 required cards present with VCXR|v1| payloads
            string[] req = { "VC-003", "VC-001", "VC-004", "VC-002", "VC-005" };
            bool allCards = req.All(id => app.CardCatalog.ResolveCardId(id) != null && app.CardCatalog.ResolveCardId(id).qrPayload.StartsWith($"VCXR|v1|{id}|"));
            Rec("All5Cards_VCXRv1Payloads", allCards, "VC-003, VC-001, VC-004, VC-002, VC-005 verified");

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
            Debug.Log($"[VCXR_P4_TEST] SUMMARY: {rep.passedCount}/{rep.totalCount} passed -> {ReportPath}");
            if (!allPassed && Application.isBatchMode) EditorApplication.Exit(2);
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
    }
}
