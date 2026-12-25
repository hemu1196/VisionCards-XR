using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AnatoCards.AI;
using AnatoCards.Anatomy;
using AnatoCards.Assessment;
using AnatoCards.Cards;
using AnatoCards.Core;
using AnatoCards.Interaction;
using AnatoCards.Learning;
using AnatoCards.Library;
using AnatoCards.UI;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AnatoCards.Editor
{
    public static class Phase2SceneBuilder
    {
        private const string ScenePath = "Assets/_AnatoCards/Scenes/SkullExplorer.unity";
        private const string MaterialsDir = "Assets/_AnatoCards/Materials";
        private const string ResModelsDir = "Assets/_AnatoCards/Resources/AnatomyModels";
        private const string ResPreviewsDir = "Assets/_AnatoCards/Resources/Previews";
        private const string WindowsBuildExe = "D:/AnatoCards-AI-XR/Builds/Windows/AnatoCardsAIXR.exe";
        private const string TestReportPath = "D:/AnatoCards-AI-XR/Tests/phase2_unity_test_report.json";
        private const string BuildReportPath = "D:/AnatoCards-AI-XR/Tests/phase2_windows_build_report.json";
        private const string TestsDir = "D:/AnatoCards-AI-XR/Tests";

        private static readonly Color BgNavy = new Color(0.043f, 0.071f, 0.125f, 1.0f);
        private static readonly Color AccentCyan = new Color(0.11f, 0.74f, 0.90f, 1.0f);

        private static readonly (string id, string fbx, string json, string prefab, string forwardObj, string backObj)[] Models =
        {
            ("human_skull", "Assets/_AnatoCards/Models/HumanSkull.fbx", "Assets/_AnatoCards/Resources/AnatomyData/skull_anatomy_data.json", $"{ResModelsDir}/HumanSkull.prefab", "Nasal bone.l", "Occipital bone"),
            ("human_heart", "Assets/_AnatoCards/Models/HumanHeart.fbx", "Assets/_AnatoCards/Resources/AnatomyData/heart_anatomy_data.json", $"{ResModelsDir}/HumanHeart.prefab", "Right ventricle", "Left atrium"),
            ("human_brain", "Assets/_AnatoCards/Models/HumanBrain.fbx", "Assets/_AnatoCards/Resources/AnatomyData/brain_anatomy_data.json", $"{ResModelsDir}/HumanBrain.prefab", "Superior frontal gyrus.l", "Occipital pole.l"),
        };

        [MenuItem("AnatoCards/Phase 2/1. Build Phase 2 Lab & Prefabs")]
        public static void BuildPhase2Lab()
        {
            PlayerSettings.companyName = "AnatoCards";
            PlayerSettings.productName = "AnatoCards AI-XR";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            EditorSettings.serializationMode = SerializationMode.ForceText;

            Directory.CreateDirectory(MaterialsDir);
            Directory.CreateDirectory(ResModelsDir);
            Directory.CreateDirectory(ResPreviewsDir);
            Directory.CreateDirectory(TestsDir);

            // 1. Reimport all 3 FBXs with pre-baked triangle collision enabled (root-cause fix for Unity 6.7 warning!)
            int fixedCollisionCount = 0;
            foreach (var m in Models)
            {
                if (ConfigureFbxWithPrebakedCollision(m.fbx)) fixedCollisionCount++;
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);
            Debug.Log($"[Phase2] Configured pre-baked triangle collision on {fixedCollisionCount} FBX models.");

            // 2. Create shared URP clipping shaders materials
            var opaqueShader = Shader.Find("AnatoCards/AnatomyClippedLit");
            var transShader = Shader.Find("AnatoCards/AnatomyClippedTransparent");
            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (opaqueShader == null || transShader == null)
            {
                throw new InvalidOperationException("Custom shaders AnatoCards/AnatomyClippedLit or AnatomyClippedTransparent failed to compile!");
            }

            Material matOpaque = CreateOrUpdateMat($"{MaterialsDir}/Mat_AnatomyOpaque.mat", opaqueShader, new Color(0.87f, 0.82f, 0.72f, 1f), 0.44f, 0f);
            Material matTrans = CreateOrUpdateMat($"{MaterialsDir}/Mat_AnatomyTransparent.mat", transShader, new Color(0.87f, 0.82f, 0.72f, 1f), 0.44f, 0f);
            Material matPedestal = CreateOrUpdateMat($"{MaterialsDir}/Mat_Pedestal.mat", urpLit, new Color(0.08f, 0.12f, 0.19f, 1f), 0.55f, 0.35f);
            Material matRing = CreateOrUpdateMat($"{MaterialsDir}/Mat_CyanRing.mat", urpLit, AccentCyan, 0.7f, 0.2f, true, new Color(0.05f, 0.45f, 0.62f, 1f));
            AssetDatabase.SaveAssets();

            // 3. Build reusable model prefabs in Resources/AnatomyModels/
            foreach (var m in Models)
            {
                BuildModelPrefab(m.fbx, m.json, m.prefab, matOpaque, m.forwardObj, m.backObj);
            }
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // 4. Construct upgraded SkullExplorer.unity scene
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.32f, 0.40f, 0.52f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.18f, 0.22f, 0.30f, 1f);
            RenderSettings.ambientGroundColor = new Color(0.07f, 0.09f, 0.14f, 1f);
            RenderSettings.fog = false;

            CreateLight("KeyLight", new Vector3(30f, -36f, 0f), new Color(1.0f, 0.97f, 0.92f), 1.48f, LightShadows.Soft);
            CreateLight("FillLight", new Vector3(18f, 132f, 0f), new Color(0.68f, 0.85f, 1.0f), 0.65f, LightShadows.None);
            CreateLight("RimLight", new Vector3(-24f, 175f, 0f), new Color(0.42f, 0.86f, 1.0f), 0.52f, LightShadows.None);

            // Studio display pedestal (dark matte slate top with sleek thin cyan accent rim, zero z-fighting)
            var ped = new GameObject("StudioPedestal");
            var baseCyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseCyl.name = "PedestalBase";
            baseCyl.transform.SetParent(ped.transform, false);
            baseCyl.transform.localPosition = new Vector3(0f, -0.128f, 0f);
            baseCyl.transform.localScale = new Vector3(0.28f, 0.014f, 0.28f);
            baseCyl.GetComponent<Renderer>().sharedMaterial = matPedestal;
            UnityEngine.Object.DestroyImmediate(baseCyl.GetComponent<Collider>());

            var ringCyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ringCyl.name = "PedestalCyanRing";
            ringCyl.transform.SetParent(ped.transform, false);
            ringCyl.transform.localPosition = new Vector3(0f, -0.141f, 0f);
            ringCyl.transform.localScale = new Vector3(0.294f, 0.002f, 0.294f);
            ringCyl.GetComponent<Renderer>().sharedMaterial = matRing;
            UnityEngine.Object.DestroyImmediate(ringCyl.GetComponent<Collider>());

            // Model anchor (models load dynamically here from Resources/AnatomyModels/)
            var anchor = new GameObject("AnatomyModelAnchor");
            // Keep a default Skull preview instance inside the anchor only for Edit-mode visual inspection?
            // No — keep clean single-load runtime architecture; Phase2LabBootstrapper loads HumanSkull on Start().

            // Main camera
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(OrbitCameraController));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BgNavy;
            cam.fieldOfView = 38f;
            cam.nearClipPlane = 0.02f;
            cam.farClipPlane = 30f;
            var orbit = camGo.GetComponent<OrbitCameraController>();
            orbit.Configure(anchor.transform, 24f, 8f, 0.56f, Vector3.zero);

            // EventSystem (Input System)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            // HUD Canvas
            var canvasGo = new GameObject("AnatoCardsHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(AnatomyLabHudController));
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            var lblLayerGo = new GameObject("LabelsLayer", typeof(RectTransform));
            lblLayerGo.transform.SetParent(canvasGo.transform, false);
            var lblLayer = lblLayerGo.GetComponent<RectTransform>();
            lblLayer.anchorMin = Vector2.zero; lblLayer.anchorMax = Vector2.one;
            lblLayer.offsetMin = Vector2.zero; lblLayer.offsetMax = Vector2.zero;
            var hud = canvasGo.GetComponent<AnatomyLabHudController>();

            // Systems GameObject
            var sys = new GameObject("AnatoCardsSystems",
                typeof(AnatomyModelLibrary),
                typeof(AnatomyModelController),
                typeof(BoneSelectionController),
                typeof(ExplodedViewController),
                typeof(VisualizationController),
                typeof(MeasurementToolController),
                typeof(GuidedExplorationController),
                typeof(AssessmentManager),
                typeof(AnatomyCardCatalog),
                typeof(AnatomyLabelController),
                typeof(ModelResetController),
                typeof(AnatomyLabAppController),
                typeof(Phase2LabBootstrapper));

            var app = sys.GetComponent<AnatomyLabAppController>();
            var boot = sys.GetComponent<Phase2LabBootstrapper>();

            app.ConfigureReferences(
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_AnatoCards/Resources/AnatomyData/anatomy_models.json"),
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_AnatoCards/Resources/AnatomyData/anatomy_cards.json"),
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_AnatoCards/Resources/AnatomyData/guided_lessons.json"),
                AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/_AnatoCards/Resources/AnatomyData/anatomy_quiz.json"),
                cam, matOpaque, matTrans, anchor.transform, lblLayer,
                sys.GetComponent<AnatomyModelLibrary>(),
                sys.GetComponent<AnatomyModelController>(),
                orbit,
                sys.GetComponent<BoneSelectionController>(),
                sys.GetComponent<ExplodedViewController>(),
                sys.GetComponent<VisualizationController>(),
                sys.GetComponent<MeasurementToolController>(),
                sys.GetComponent<GuidedExplorationController>(),
                sys.GetComponent<AssessmentManager>(),
                sys.GetComponent<AnatomyCardCatalog>(),
                sys.GetComponent<AnatomyLabelController>(),
                sys.GetComponent<ModelResetController>());

            boot.Configure(app, hud, "human_skull");

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log($"[Phase2] Saved scene {ScenePath} successfully.");
        }

        [MenuItem("AnatoCards/Phase 2/2. Capture Real Unity Screenshots")]
        public static void CaptureUnityScreenshots()
        {
            if (!File.Exists(ScenePath)) BuildPhase2Lab();
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var app = UnityEngine.Object.FindFirstObjectByType<AnatomyLabAppController>();
            var cam = Camera.main;
            if (app == null || cam == null) throw new InvalidOperationException("App controller or Main Camera missing.");

            app.InitializeAll("human_skull");
            // Warm-up render ensures URP material constant buffers settle before capturing screenshots.
            CaptureCam(cam, $"{TestsDir}/_warmup.png", 128, 128);
            if (File.Exists($"{TestsDir}/_warmup.png")) File.Delete($"{TestsDir}/_warmup.png");
            CaptureCam(cam, $"{TestsDir}/unity_skull_default.png", 960, 640);
            CaptureCam(cam, "Assets/_AnatoCards/Resources/Previews/preview_skull.png", 256, 256);

            // Color-coded skull
            app.SetVisualizationMode(VisualizationMode.ColorCoded, out _);
            CaptureCam(cam, $"{TestsDir}/unity_skull_colorcoded.png", 960, 640);

            // Exploded skull
            app.SetVisualizationMode(VisualizationMode.Natural, out _);
            app.SetExplosionFactor(0.65f);
            CaptureCam(cam, $"{TestsDir}/unity_skull_exploded.png", 960, 640);

            // Cross-section vertical skull
            app.SetExplosionFactor(0f);
            app.SetCrossSection(CrossSectionAxis.Vertical, 0.50f);
            CaptureCam(cam, $"{TestsDir}/unity_skull_cross_section.png", 960, 640);

            // Transparency with sphenoid highlighted
            app.SetCrossSection(CrossSectionAxis.Off, 0.5f);
            app.HighlightStructureById("SKL_SPHENOID", out _);
            app.SetTransparency(true, 0.25f);
            CaptureCam(cam, $"{TestsDir}/unity_skull_transparent.png", 960, 640);

            // Heart
            app.SwitchModel("human_heart");
            CaptureCam(cam, $"{TestsDir}/unity_heart_default.png", 960, 640);
            CaptureCam(cam, "Assets/_AnatoCards/Resources/Previews/preview_heart.png", 256, 256);

            // Brain (Natural + Color-coded)
            app.SwitchModel("human_brain");
            CaptureCam(cam, $"{TestsDir}/unity_brain_default.png", 960, 640);
            CaptureCam(cam, "Assets/_AnatoCards/Resources/Previews/preview_brain.png", 256, 256);
            app.SetVisualizationMode(VisualizationMode.ColorCoded, out _);
            CaptureCam(cam, $"{TestsDir}/unity_brain_colorcoded.png", 960, 640);

            // Clean up runtime-loaded object before refreshing previews
            app.Library.UnloadActiveModel();
            AssetDatabase.Refresh();
            Debug.Log("[Phase2] Captured all real Unity URP screenshots + 256x256 Library preview thumbnails.");
        }

        [MenuItem("AnatoCards/Phase 2/3. Run Phase 2 Regression Tests")]
        public static void RunPhase2Tests()
        {
            var checks = new List<TestCheck>();
            bool allPassed = true;
            void Record(string name, bool passed, string detail)
            {
                checks.Add(new TestCheck { name = name, passed = passed, detail = detail });
                if (!passed) allPassed = false;
                Debug.Log($"[P2_TEST] {(passed ? "PASS" : "FAIL")} | {name} — {detail}");
            }

            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var app = UnityEngine.Object.FindFirstObjectByType<AnatomyLabAppController>();
            Record("SceneOpensAndHasAppController", scene.IsValid() && app != null, $"scene={scene.name}, app={app != null}");

            // Check pre-baked collision flag on all 3 FBXs
            int bakedCount = 0;
            foreach (var m in Models)
            {
                var imp = AssetImporter.GetAtPath(m.fbx) as ModelImporter;
                var so = new SerializedObject(imp);
                var prop = so.FindProperty("m_PreBakeTriangleCollisionMesh") ?? so.FindProperty("preBakeTriangleCollisionMesh");
                if (prop != null && prop.boolValue) bakedCount++;
                else if (File.ReadAllText(m.fbx + ".meta").Contains("preBakeTriangleCollisionMesh: 1")) bakedCount++;
            }
            Record("PreBakedMeshCollisionEnabled", bakedCount == 3, $"{bakedCount}/3 FBX models have preBakeTriangleCollisionMesh=1");

            app.InitializeAll("human_skull");

            // Phase 1 regression checks on Skull
            Record("SkullLoads50Meshes0Unmapped", app.ModelController.Parts.Count == 50 && app.ModelController.UnmappedBoneCount == 0,
                $"count={app.ModelController.Parts.Count}, unmapped={app.ModelController.UnmappedBoneCount}");

            int missingCols = app.ModelController.Parts.Count(p => p.Collider == null);
            Record("SkullCollidersIntact", missingCols == 0, $"missingColliders={missingCols}");

            var exp = app.Exploded;
            var baseline = app.ModelController.Parts.ToDictionary(p => p.Name, p => p.Transform.localPosition);
            exp.SetExplosionFactor(1f);
            float disp = app.ModelController.Parts.Max(p => Vector3.Distance(baseline[p.Name], p.Transform.localPosition));
            exp.RestoreAssembled();
            float err = app.ModelController.Parts.Max(p => Vector3.Distance(baseline[p.Name], p.Transform.localPosition));
            Record("ExplodedViewReversible", disp > 0.05f && err < 1e-5f, $"disp={disp:F4}m, restoreErr={err:F7}m");

            app.ModelController.TryGetPartByName("Mandible", out var mand);
            app.ModelController.HideBone(mand);
            int h = app.ModelController.GetVisibleCount();
            app.ModelController.IsolateBone(mand);
            int iso = app.ModelController.GetVisibleCount();
            app.ModelController.RestoreAllBones();
            int res = app.ModelController.GetVisibleCount();
            Record("HideIsolateRestore", h == 49 && iso == 1 && res == 50, $"hide={h}, iso={iso}, restore={res}");

            // Phase 2 visualization checks
            app.SetCrossSection(CrossSectionAxis.Horizontal, 0.4f);
            bool csOn = app.Visualization.CurrentClipAxis == CrossSectionAxis.Horizontal && Mathf.Abs(app.Visualization.CurrentClipPosition - 0.4f) < 1e-4f;
            app.SetCrossSection(CrossSectionAxis.Off, 0.5f);
            Record("CrossSectionControls", csOn && app.Visualization.CurrentClipAxis == CrossSectionAxis.Off, "Horizontal set & reset cleanly");

            app.HighlightStructureById("SKL_SPHENOID", out _);
            app.SetTransparency(true, 0.28f);
            bool transActive = app.Visualization.TransparencyEnabled && Mathf.Abs(app.Visualization.CurrentOpacity - 0.28f) < 1e-4f;
            app.Visualization.ResetAllVisuals();
            bool transRestored = !app.Visualization.TransparencyEnabled && app.Visualization.CurrentMode == VisualizationMode.Natural;
            Record("TransparencyAndMaterialRestore", transActive && transRestored, "Activated 0.28 opacity & restored cleanly");

            app.SetVisualizationMode(VisualizationMode.ColorCoded, out _);
            var legend = app.Visualization.GetActiveLegend();
            bool colorOk = app.Visualization.CurrentMode == VisualizationMode.ColorCoded && legend.Count >= 2;
            app.SetVisualizationMode(VisualizationMode.Natural, out _);
            Record("ColorCodedVisualizationAndLegend", colorOk, $"legendCategories={legend.Count}");

            // Guided lesson progression
            bool lessonStart = app.StartGuidedLesson("skull_intro", out _);
            int idx0 = app.Guided.CurrentStepIndex;
            app.Guided.NextStep();
            int idx1 = app.Guided.CurrentStepIndex;
            app.Guided.PreviousStep();
            int idxBack = app.Guided.CurrentStepIndex;
            app.Guided.StopLesson();
            Record("GuidedLessonProgression", lessonStart && idx0 == 0 && idx1 == 1 && idxBack == 0 && !app.Guided.IsRunning,
                $"steps={idx0}->{idx1}->{idxBack}->stopped");

            // Model library switching + resource cleanup + 100% metadata mapping
            bool heartOk = app.SwitchModel("human_heart");
            int heartCount = app.ModelController.Parts.Count;
            int heartUnmapped = app.ModelController.UnmappedBoneCount;
            bool brainOk = app.SwitchModel("human_brain");
            int brainCount = app.ModelController.Parts.Count;
            int brainUnmapped = app.ModelController.UnmappedBoneCount;
            app.SwitchModel("human_skull");
            Record("ModelSwitchingAndCleanup", heartOk && heartCount == 18 && heartUnmapped == 0 && brainOk && brainCount == 144 && brainUnmapped == 0 && app.ModelController.Parts.Count == 50,
                $"heart={heartCount}(unmapped={heartUnmapped}), brain={brainCount}(unmapped={brainUnmapped}), skull={app.ModelController.Parts.Count}");

            // Structure ID lookup
            bool idOk = app.HighlightStructureById("SKL_MANDIBLE", out _) && app.Selection.SelectedBone?.Metadata?.id == "SKL_MANDIBLE";
            Record("StructureIdLookup", idOk, "SKL_MANDIBLE resolved and highlighted");

            // AI action allowlist validation
            bool badActionRejected = !AnatomyAIActionValidator.TryDispatch(new AnatomyAIActionCommand { action = "ExecuteShellCode" }, app, out _);
            bool validActionOk = AnatomyAIActionValidator.TryDispatch(new AnatomyAIActionCommand { action = "SetLabelsVisible", boolValue = true }, app, out _) && app.Labels.LabelsVisible;
            app.SetLabelsVisible(false);
            Record("AIActionAllowlistValidation", badActionRejected && validActionOk, "Rejected arbitrary action; allowed SetLabelsVisible");

            // Offline assessment scoring
            bool qStart = app.Assessment.StartQuizForModel("human_skull", out _);
            app.Assessment.SubmitMultipleChoice(1); // Q1 correct (Mandible)
            app.Assessment.NextQuestion();
            app.Assessment.SubmitStructureClick("SKL_OCCIPITAL", "Occipital bone"); // Q2 wrong (expected Frontal)
            int correctSoFar = app.Assessment.CorrectCount;
            app.Assessment.StopQuiz();
            Record("OfflineAssessmentScoring", qStart && correctSoFar == 1, $"correct={correctSoFar}/2 attempted");

            // Card-to-model mapping
            var c1 = app.CardCatalog.ResolveCardId("ANATO-SKULL-001");
            var c2 = app.CardCatalog.ResolveCardId("ANATO-HEART-001");
            var c3 = app.CardCatalog.ResolveCardId("ANATO-BRAIN-001");
            Record("CardToModelMapping", c1?.modelId == "human_skull" && c2?.modelId == "human_heart" && c3?.modelId == "human_brain",
                "All 3 card IDs mapped cleanly");

            // Invalid data handling
            bool badModelRejected = !app.SwitchModel("nonexistent_organ");
            bool invalidJsonRejected = !AnatomyDataLoader.TryLoadFromJson("{corrupt", out _, out _);
            Record("InvalidDataHandling", badModelRejected && invalidJsonRejected, "Unknown model & corrupt JSON rejected cleanly");

            // Unload cleanup
            app.Library.UnloadActiveModel();
            Record("ResourceCleanup", app.Library.ActiveInstance == null, "Active instance destroyed cleanly");

            var report = new TestReport
            {
                timestamp = DateTime.UtcNow.ToString("o"),
                unityVersion = Application.unityVersion,
                allPassed = allPassed,
                passedCount = checks.Count(c => c.passed),
                totalCount = checks.Count,
                checks = checks
            };
            File.WriteAllText(TestReportPath, JsonUtility.ToJson(report, true));
            Debug.Log($"[P2_TEST] SUMMARY: {report.passedCount}/{report.totalCount} passed -> {TestReportPath}");
            if (!allPassed && Application.isBatchMode) EditorApplication.Exit(2);
        }

        [MenuItem("AnatoCards/Phase 2/4. Build Windows Standalone")]
        public static void BuildWindowsStandalone()
        {
            if (!File.Exists(ScenePath)) BuildPhase2Lab();
            Directory.CreateDirectory(Path.GetDirectoryName(WindowsBuildExe));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = WindowsBuildExe,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            });
            var s = report.summary;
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
            Debug.Log($"[P2_BUILD] Result={s.result} | Size={s.totalSize / (1024f * 1024f):F2} MB | Errors={s.totalErrors} | Warnings={s.totalWarnings}");
            if (s.result != BuildResult.Succeeded && Application.isBatchMode) EditorApplication.Exit(3);
        }

        private static bool ConfigureFbxWithPrebakedCollision(string fbxPath)
        {
            var importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
            if (importer == null) return false;

            importer.globalScale = 1f;
            importer.useFileScale = true;
            importer.importNormals = ModelImporterNormals.Import;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importAnimation = false;
            importer.animationType = ModelImporterAnimationType.None;
            importer.isReadable = true;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.meshCompression = ModelImporterMeshCompression.Off;

            // Root-cause fix for Unity 6.7 pre-baked triangle collision warning:
            var so = new SerializedObject(importer);
            var prop = so.FindProperty("m_PreBakeTriangleCollisionMesh") ?? so.FindProperty("preBakeTriangleCollisionMesh");
            if (prop != null)
            {
                prop.boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            importer.SaveAndReimport();

            // Double-verify meta file actually flipped preBakeTriangleCollisionMesh to 1
            string metaPath = fbxPath + ".meta";
            if (File.Exists(metaPath))
            {
                string meta = File.ReadAllText(metaPath);
                if (meta.Contains("preBakeTriangleCollisionMesh: 0"))
                {
                    meta = meta.Replace("preBakeTriangleCollisionMesh: 0", "preBakeTriangleCollisionMesh: 1");
                    File.WriteAllText(metaPath, meta);
                    AssetDatabase.ImportAsset(fbxPath, ImportAssetOptions.ForceUpdate);
                }
            }
            return true;
        }

        private static void BuildModelPrefab(string fbxPath, string jsonPath, string prefabPath, Material opaqueMat, string fwdObj, string backObj)
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (fbx == null) throw new FileNotFoundException($"Missing FBX: {fbxPath}");

            var inst = (GameObject)UnityEngine.Object.Instantiate(fbx);
            inst.name = Path.GetFileNameWithoutExtension(prefabPath);
            var renderers = inst.GetComponentsInChildren<MeshRenderer>(true);

            float fZ = 0f, bZ = 0f;
            bool hasF = false, hasB = false;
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

                if (r.gameObject.name == fwdObj) { fZ = r.bounds.center.z; hasF = true; }
                if (r.gameObject.name == backObj) { bZ = r.bounds.center.z; hasB = true; }
            }

            // Ensure anterior face points toward -Z (default camera sits at -Z looking toward +Z)
            if (hasF && hasB && fZ > bZ)
            {
                inst.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            }

            // Rest model neatly above pedestal top (-0.118m)
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            inst.transform.localPosition += new Vector3(0f, -0.104f - b.min.y, 0f);

            PrefabUtility.SaveAsPrefabAsset(inst, prefabPath);
            UnityEngine.Object.DestroyImmediate(inst);
            Debug.Log($"[Phase2] Created prefab {prefabPath} ({renderers.Length} meshes).");
        }

        private static void CaptureCam(Camera cam, string outPath, int w, int h)
        {
            var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            var prevTarget = cam.targetTexture;
            var prevActive = RenderTexture.active;

            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;

            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();

            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(outPath, png);

            cam.targetTexture = prevTarget;
            RenderTexture.active = prevActive;
            UnityEngine.Object.DestroyImmediate(rt);
            UnityEngine.Object.DestroyImmediate(tex);
        }

        private static Material CreateOrUpdateMat(string path, Shader shader, Color color, float smooth, float metallic, bool emission = false, Color emissionCol = default)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
            else m.shader = shader;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", metallic);
            if (emission && m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emissionCol); }
            EditorUtility.SetDirty(m);
            return m;
        }

        private static void CreateLight(string name, Vector3 euler, Color color, float intensity, LightShadows shadows)
        {
            var go = new GameObject(name, typeof(Light));
            go.transform.rotation = Quaternion.Euler(euler);
            var l = go.GetComponent<Light>();
            l.type = LightType.Directional;
            l.color = color;
            l.intensity = intensity;
            l.shadows = shadows;
            if (shadows != LightShadows.None) { l.shadowStrength = 0.35f; l.shadowBias = 0.02f; }
        }

        [Serializable] private class TestCheck { public string name; public bool passed; public string detail; }
        [Serializable] private class TestReport { public string timestamp; public string unityVersion; public bool allPassed; public int passedCount; public int totalCount; public List<TestCheck> checks; }
        [Serializable] private class BuildJsonReport { public string timestamp; public string result; public string outputPath; public long totalSizeBytes; public int totalErrors; public int totalWarnings; public double buildTimeSeconds; }
    }
}
