using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using AnatoCards.Anatomy;
using AnatoCards.Core;
using AnatoCards.Interaction;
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
    public static class SkullExplorerSceneBuilder
    {
        private const string FbxPath = "Assets/_AnatoCards/Models/HumanSkull.fbx";
        private const string JsonPath = "Assets/_AnatoCards/Data/skull_anatomy_data.json";
        private const string ScenePath = "Assets/_AnatoCards/Scenes/SkullExplorer.unity";
        private const string MaterialsDir = "Assets/_AnatoCards/Materials";
        private const string WindowsBuildExe = "D:/AnatoCards-AI-XR/Builds/Windows/AnatoCardsAIXR.exe";
        private const string ValidationReportPath = "D:/AnatoCards-AI-XR/Tests/phase1_unity_test_report.json";
        private const string BuildReportPath = "D:/AnatoCards-AI-XR/Tests/phase1_windows_build_report.json";

        private static readonly Color BgNavy = new Color(0.043f, 0.071f, 0.125f, 1.0f);
        private static readonly Color PanelBg = new Color(0.051f, 0.086f, 0.153f, 0.86f);
        private static readonly Color PanelBorder = new Color(0.11f, 0.62f, 0.78f, 0.45f);
        private static readonly Color AccentCyan = new Color(0.10f, 0.72f, 0.88f, 1.0f);
        private static readonly Color ButtonBg = new Color(0.08f, 0.14f, 0.24f, 0.96f);
        private static readonly Color TextPrimary = new Color(0.95f, 0.98f, 1.0f, 1.0f);
        private static readonly Color TextMuted = new Color(0.68f, 0.78f, 0.88f, 1.0f);

        [MenuItem("AnatoCards/Phase 1/1. Build SkullExplorer Scene")]
        public static void BuildSkullExplorerScene()
        {
            ConfigureProjectSettings();
            ConfigureModelImporter();
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            // Create shared URP materials
            Directory.CreateDirectory(MaterialsDir);
            var urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            Material matBone = CreateOrUpdateMaterial($"{MaterialsDir}/Mat_SkullBone.mat", urpLit,
                new Color(0.87f, 0.82f, 0.72f, 1.0f), 0.44f, 0.0f, false, Color.black);
            Material matTeeth = CreateOrUpdateMaterial($"{MaterialsDir}/Mat_SkullTeeth.mat", urpLit,
                new Color(0.95f, 0.93f, 0.86f, 1.0f), 0.68f, 0.0f, false, Color.black);
            Material matHighlight = CreateOrUpdateMaterial($"{MaterialsDir}/Mat_BoneHighlight.mat", urpLit,
                new Color(0.18f, 0.76f, 0.95f, 1.0f), 0.55f, 0.05f, true, new Color(0.04f, 0.28f, 0.40f, 1.0f));
            Material matPedestal = CreateOrUpdateMaterial($"{MaterialsDir}/Mat_Pedestal.mat", urpLit,
                new Color(0.09f, 0.13f, 0.20f, 1.0f), 0.52f, 0.35f, false, Color.black);
            Material matRing = CreateOrUpdateMaterial($"{MaterialsDir}/Mat_CyanRing.mat", urpLit,
                AccentCyan, 0.7f, 0.2f, true, new Color(0.05f, 0.45f, 0.62f, 1.0f));
            AssetDatabase.SaveAssets();

            // Create fresh scene
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Studio lighting (soft, mobile/Quest-friendly: minimal shadows, 3-point rig)
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.28f, 0.36f, 0.48f, 1.0f);
            RenderSettings.ambientEquatorColor = new Color(0.18f, 0.22f, 0.30f, 1.0f);
            RenderSettings.ambientGroundColor = new Color(0.07f, 0.09f, 0.13f, 1.0f);
            RenderSettings.fog = false;

            CreateDirectionalLight("KeyLight", new Vector3(32f, -38f, 0f), new Color(1.0f, 0.97f, 0.92f), 1.45f, LightShadows.Soft);
            CreateDirectionalLight("FillLight", new Vector3(20f, 130f, 0f), new Color(0.66f, 0.84f, 1.0f), 0.70f, LightShadows.None);
            CreateDirectionalLight("RimLight", new Vector3(-25f, 175f, 0f), new Color(0.45f, 0.85f, 1.0f), 0.55f, LightShadows.None);

            // 2. Display pedestal beneath the skull
            var pedestalRoot = new GameObject("StudioPedestal");
            var baseCyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseCyl.name = "PedestalBase";
            baseCyl.transform.SetParent(pedestalRoot.transform, false);
            baseCyl.transform.localPosition = new Vector3(0f, -0.132f, 0f);
            baseCyl.transform.localScale = new Vector3(0.26f, 0.012f, 0.26f);
            baseCyl.GetComponent<Renderer>().sharedMaterial = matPedestal;
            UnityEngine.Object.DestroyImmediate(baseCyl.GetComponent<Collider>());

            var ringCyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ringCyl.name = "PedestalCyanRing";
            ringCyl.transform.SetParent(pedestalRoot.transform, false);
            ringCyl.transform.localPosition = new Vector3(0f, -0.119f, 0f);
            ringCyl.transform.localScale = new Vector3(0.268f, 0.002f, 0.268f);
            ringCyl.GetComponent<Renderer>().sharedMaterial = matRing;
            UnityEngine.Object.DestroyImmediate(ringCyl.GetComponent<Collider>());

            // 3. Instantiate HumanSkull FBX prefab
            var fbxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
            if (fbxPrefab == null)
            {
                throw new FileNotFoundException($"Could not load FBX at {FbxPath}");
            }

            var skullContainer = new GameObject("SkullModelRoot");
            var skullInstance = (GameObject)PrefabUtility.InstantiatePrefab(fbxPrefab);
            skullInstance.name = "HumanSkull";
            skullInstance.transform.SetParent(skullContainer.transform, false);
            skullInstance.transform.localPosition = Vector3.zero;
            skullInstance.transform.localRotation = Quaternion.identity;
            skullInstance.transform.localScale = Vector3.one;

            // Load anatomy JSON for material assignment + orientation check
            var jsonAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(JsonPath);
            AnatomyDataLoader.TryLoadFromTextAsset(jsonAsset, out var db, out _);
            var lookup = db != null ? db.BuildObjectLookup() : new Dictionary<string, AnatomyStructureEntry>(StringComparer.OrdinalIgnoreCase);

            // Apply clean bone/enamel materials and attach accurate MeshColliders
            var renderers = skullInstance.GetComponentsInChildren<MeshRenderer>(true);
            float nasalZ = 0f, occipitalZ = 0f;
            bool hasNasal = false, hasOccipital = false;
            foreach (var r in renderers)
            {
                bool isTooth = lookup.TryGetValue(r.gameObject.name, out var entry) && entry.category == "Teeth";
                r.sharedMaterial = isTooth ? matTeeth : matBone;
                r.shadowCastingMode = ShadowCastingMode.On;
                r.receiveShadows = true;

                var mc = r.GetComponent<MeshCollider>();
                if (mc == null)
                {
                    mc = r.gameObject.AddComponent<MeshCollider>();
                    var mf = r.GetComponent<MeshFilter>();
                    if (mf != null) mc.sharedMesh = mf.sharedMesh;
                    mc.convex = false;
                }

                if (r.gameObject.name == "Nasal bone.l") { nasalZ = r.bounds.center.z; hasNasal = true; }
                if (r.gameObject.name == "Occipital bone") { occipitalZ = r.bounds.center.z; hasOccipital = true; }
            }

            // Ensure anterior face points toward -Z (default camera sits at positive distance looking forward toward +Z,
            // wait: OrbitCameraController orbits at yaw=0 => cam at (0,0,-dist) looking +Z -> skull face should face -Z!)
            if (hasNasal && hasOccipital && nasalZ > occipitalZ)
            {
                skullInstance.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                Debug.Log("[AnatoCards] Rotated HumanSkull 180 deg Y so anterior face points toward default camera (-Z).");
            }
            else
            {
                Debug.Log($"[AnatoCards] Skull orientation verified (NasalZ={nasalZ:F4}, OccipitalZ={occipitalZ:F4}).");
            }

            // Lift skull slightly so base rests cleanly above pedestal ring
            Bounds totalBounds = CalculateCombinedBounds(renderers);
            float bottomOffset = -0.105f - totalBounds.min.y;
            skullInstance.transform.localPosition += new Vector3(0f, bottomOffset, 0f);
            totalBounds = CalculateCombinedBounds(renderers);

            // 4. Main Camera with OrbitCameraController
            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(OrbitCameraController));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BgNavy;
            cam.fieldOfView = 38f;
            cam.nearClipPlane = 0.02f;
            cam.farClipPlane = 30f;

            var orbit = camGo.GetComponent<OrbitCameraController>();
            Vector3 pivotOffset = new Vector3(0f, totalBounds.center.y, 0f);
            orbit.Configure(skullContainer.transform, 24f, 8f, 0.56f, pivotOffset);

            // 5. EventSystem (New Input System module)
            var esGo = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            // 6. Controllers GameObject
            var systemsGo = new GameObject("AnatoCardsSystems",
                typeof(AnatomyModelController),
                typeof(BoneSelectionController),
                typeof(ExplodedViewController),
                typeof(AnatomyLabelController),
                typeof(ModelResetController),
                typeof(AnatomySceneInitializer));

            var modelCtrl = systemsGo.GetComponent<AnatomyModelController>();
            var selCtrl = systemsGo.GetComponent<BoneSelectionController>();
            var expCtrl = systemsGo.GetComponent<ExplodedViewController>();
            var lblCtrl = systemsGo.GetComponent<AnatomyLabelController>();
            var rstCtrl = systemsGo.GetComponent<ModelResetController>();
            var initCtrl = systemsGo.GetComponent<AnatomySceneInitializer>();

            // 7. Build functional Screen-Space Overlay HUD Canvas
            BuildHudCanvas(
                out RectTransform labelLayer,
                out AnatomyInformationPanel infoPanel);

            initCtrl.Configure(
                jsonAsset,
                skullInstance.transform,
                matHighlight,
                cam,
                modelCtrl,
                orbit,
                selCtrl,
                expCtrl,
                lblCtrl,
                rstCtrl,
                infoPanel,
                labelLayer);

            // Save scene & register in Build Settings
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            AssetDatabase.SaveAssets();
            Debug.Log($"[AnatoCards] Built and saved scene: {ScenePath} ({renderers.Length} meshes).");
        }

        [MenuItem("AnatoCards/Phase 1/2. Run Automated Validation")]
        public static void RunAutomatedValidation()
        {
            var checks = new List<ValidationCheck>();
            bool allPassed = true;

            void Record(string name, bool passed, string detail)
            {
                checks.Add(new ValidationCheck { name = name, passed = passed, detail = detail });
                if (!passed) allPassed = false;
                Debug.Log($"[VALIDATION] {(passed ? "PASS" : "FAIL")} | {name} — {detail}");
            }

            // Open scene
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Record("SceneOpens", scene.IsValid() && scene.name == "SkullExplorer", $"Scene={scene.name}");

            // Check JSON database
            var jsonAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(JsonPath);
            bool jsonOk = AnatomyDataLoader.TryLoadFromTextAsset(jsonAsset, out var db, out var jsonErr);
            Record("AnatomyJsonLoads", jsonOk, jsonOk ? $"{db.structures.Count} structures loaded" : jsonErr);

            // Check graceful error handling on invalid/empty JSON
            bool badJsonHandled = !AnatomyDataLoader.TryLoadFromJson("", out _, out string emptyErr) && !string.IsNullOrEmpty(emptyErr);
            bool malformedHandled = !AnatomyDataLoader.TryLoadFromJson("{bad json", out _, out string malErr) && !string.IsNullOrEmpty(malErr);
            Record("MissingDataHandledGracefully", badJsonHandled && malformedHandled, "Empty and malformed JSON rejected with error message");

            // Check model controller & FBX objects
            var modelCtrl = UnityEngine.Object.FindFirstObjectByType<AnatomyModelController>();
            var initCtrl = UnityEngine.Object.FindFirstObjectByType<AnatomySceneInitializer>();
            var skullObj = GameObject.Find("HumanSkull");
            Record("CoreReferencesPresent", modelCtrl != null && initCtrl != null && skullObj != null,
                $"modelCtrl={modelCtrl != null}, initCtrl={initCtrl != null}, HumanSkull={skullObj != null}");

            if (modelCtrl != null && skullObj != null && db != null)
            {
                modelCtrl.Initialize(skullObj.transform, db, ensureMeshColliders: false);
                Record("MeshCountMatches50", modelCtrl.Parts.Count == 50, $"Found {modelCtrl.Parts.Count} meshes (22 skull bones + 28 teeth expected)");
                Record("AllBonesMappedToData", modelCtrl.UnmappedBoneCount == 0, $"Unmapped={modelCtrl.UnmappedBoneCount}");

                // Check all 14 canonical bone types exist
                string[] required = { "Frontal bone", "Parietal bone.l", "Temporal bone.l", "Occipital bone", "Sphenoid bone", "Ethmoid bone", "Nasal bone.l", "Zygomatic bone.l", "Maxilla.l", "Mandible", "Lacrimal bone.l", "Palatine bone.l", "Vomer", "Inferior nasal concha bone.l" };
                var missing = required.Where(r => !modelCtrl.TryGetPartByName(r, out _)).ToList();
                Record("All14CanonicalStructuresPresent", missing.Count == 0, missing.Count == 0 ? "14/14 verified" : "Missing: " + string.Join(", ", missing));

                // Check MeshColliders exist for selection
                int missingCols = modelCtrl.Parts.Count(p => p.Collider == null);
                Record("SelectionCollidersPresent", missingCols == 0, $"Missing colliders={missingCols}");

                // Test ExplodedView reversibility
                var expCtrl = UnityEngine.Object.FindFirstObjectByType<ExplodedViewController>();
                expCtrl.Configure(modelCtrl, 0.085f);
                var baseline = modelCtrl.Parts.ToDictionary(p => p.Name, p => p.Transform.localPosition);
                expCtrl.SetExplosionFactor(1.0f);
                float maxDisp = modelCtrl.Parts.Max(p => Vector3.Distance(baseline[p.Name], p.Transform.localPosition));
                expCtrl.RestoreAssembled();
                float maxErr = modelCtrl.Parts.Max(p => Vector3.Distance(baseline[p.Name], p.Transform.localPosition));
                Record("ExplodedViewReversible", maxDisp > 0.05f && maxErr < 1e-5f, $"maxDisplacement={maxDisp:F4}m, restoreError={maxErr:F7}m");

                // Test Hide / Isolate / Restore
                modelCtrl.TryGetPartByName("Mandible", out var mandible);
                modelCtrl.HideBone(mandible);
                int afterHide = modelCtrl.GetVisibleCount();
                modelCtrl.IsolateBone(mandible);
                int afterIsolate = modelCtrl.GetVisibleCount();
                modelCtrl.RestoreAllBones();
                int afterRestore = modelCtrl.GetVisibleCount();
                Record("HideIsolateRestore", afterHide == 49 && afterIsolate == 1 && afterRestore == 50,
                    $"afterHide={afterHide}, afterIsolate={afterIsolate}, afterRestore={afterRestore}");

                // Test rotation, scale & root reset
                Vector3 origPos = modelCtrl.ModelRoot.localPosition;
                Quaternion origRot = modelCtrl.ModelRoot.localRotation;
                Vector3 origScale = modelCtrl.ModelRoot.localScale;
                modelCtrl.RotateModelYaw(45f);
                modelCtrl.AdjustModelScale(1.3f);
                modelCtrl.ResetRootTransform();
                bool resetOk = Vector3.Distance(origPos, modelCtrl.ModelRoot.localPosition) < 1e-5f
                    && Quaternion.Angle(origRot, modelCtrl.ModelRoot.localRotation) < 1e-3f
                    && Vector3.Distance(origScale, modelCtrl.ModelRoot.localScale) < 1e-5f;
                Record("TransformResetInvariant", resetOk, $"resetOk={resetOk}");

                // Test search lookup
                var sphenoidSearch = modelCtrl.SearchBones("sphenoid");
                Record("SearchLookupWorks", sphenoidSearch.Count == 1 && sphenoidSearch[0].Name == "Sphenoid bone",
                    $"Matches for 'sphenoid': {sphenoidSearch.Count}");
            }

            // Check UI & EventSystem
            var es = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
            var panel = UnityEngine.Object.FindFirstObjectByType<AnatomyInformationPanel>();
            var labels = UnityEngine.Object.FindFirstObjectByType<AnatomyLabelController>();
            Record("UiAndEventSystemPresent", es != null && panel != null && labels != null,
                $"EventSystem={es != null}, Panel={panel != null}, Labels={labels != null}");

            var report = new ValidationReport
            {
                timestamp = DateTime.UtcNow.ToString("o"),
                unityVersion = Application.unityVersion,
                scenePath = ScenePath,
                allPassed = allPassed,
                passedCount = checks.Count(c => c.passed),
                totalCount = checks.Count,
                checks = checks
            };

            Directory.CreateDirectory(Path.GetDirectoryName(ValidationReportPath));
            File.WriteAllText(ValidationReportPath, JsonUtility.ToJson(report, true));
            Debug.Log($"[VALIDATION] Summary: {report.passedCount}/{report.totalCount} passed. Report: {ValidationReportPath}");

            if (!allPassed && Application.isBatchMode)
            {
                EditorApplication.Exit(2);
            }
        }

        [MenuItem("AnatoCards/Phase 1/3. Build Windows Standalone")]
        public static void BuildWindowsStandalone()
        {
            if (!File.Exists(ScenePath))
            {
                BuildSkullExplorerScene();
            }

            Directory.CreateDirectory(Path.GetDirectoryName(WindowsBuildExe));
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = WindowsBuildExe,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            var jsonReport = new BuildJsonReport
            {
                timestamp = DateTime.UtcNow.ToString("o"),
                result = summary.result.ToString(),
                outputPath = summary.outputPath,
                totalSizeBytes = (long)summary.totalSize,
                totalErrors = summary.totalErrors,
                totalWarnings = summary.totalWarnings,
                buildTimeSeconds = summary.totalTime.TotalSeconds
            };
            Directory.CreateDirectory(Path.GetDirectoryName(BuildReportPath));
            File.WriteAllText(BuildReportPath, JsonUtility.ToJson(jsonReport, true));

            Debug.Log($"[BUILD] Result={summary.result} | Size={summary.totalSize / (1024f * 1024f):F2} MB | Errors={summary.totalErrors} | Warnings={summary.totalWarnings} | Path={summary.outputPath}");

            if (summary.result != BuildResult.Succeeded && Application.isBatchMode)
            {
                EditorApplication.Exit(3);
            }
        }

        private static void ConfigureProjectSettings()
        {
            PlayerSettings.companyName = "AnatoCards";
            PlayerSettings.productName = "AnatoCards AI-XR";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            EditorSettings.serializationMode = SerializationMode.ForceText;
        }

        private static void ConfigureModelImporter()
        {
            var importer = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
            if (importer == null)
            {
                return;
            }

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
            importer.SaveAndReimport();
        }

        private static Material CreateOrUpdateMaterial(string path, Shader shader, Color color, float smoothness, float metallic, bool emission, Color emissionColor)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
            if (emission && mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emissionColor);
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void CreateDirectionalLight(string name, Vector3 euler, Color color, float intensity, LightShadows shadows)
        {
            var go = new GameObject(name, typeof(Light));
            go.transform.rotation = Quaternion.Euler(euler);
            var light = go.GetComponent<Light>();
            light.type = LightType.Directional;
            light.color = color;
            light.intensity = intensity;
            light.shadows = shadows;
            if (shadows != LightShadows.None)
            {
                light.shadowStrength = 0.35f;
                light.shadowBias = 0.02f;
            }
        }

        private static Bounds CalculateCombinedBounds(Renderer[] renderers)
        {
            if (renderers == null || renderers.Length == 0)
            {
                return new Bounds(Vector3.zero, Vector3.one * 0.2f);
            }

            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                b.Encapsulate(renderers[i].bounds);
            }
            return b;
        }

        private static void BuildHudCanvas(out RectTransform labelLayer, out AnatomyInformationPanel infoPanel)
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            var canvasGo = new GameObject("AnatoCardsHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(AnatomyInformationPanel));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            infoPanel = canvasGo.GetComponent<AnatomyInformationPanel>();

            // Floating labels layer behind HUD panels
            var lblLayerGo = new GameObject("LabelsLayer", typeof(RectTransform));
            lblLayerGo.transform.SetParent(canvasGo.transform, false);
            labelLayer = lblLayerGo.GetComponent<RectTransform>();
            labelLayer.anchorMin = Vector2.zero;
            labelLayer.anchorMax = Vector2.one;
            labelLayer.offsetMin = Vector2.zero;
            labelLayer.offsetMax = Vector2.zero;

            // Top Header Bar
            var header = CreatePanel(canvasGo.transform, "HeaderBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, 0f), new Vector2(0f, 54f), PanelBg);
            CreateBorderLine(header.transform, false);
            CreateText(header.transform, "ProjectTitle", font, "ANATOCARDS AI-XR", 20, FontStyle.Bold, AccentCyan, TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(0.5f, 1f), new Vector2(20f, 4f), new Vector2(0f, -4f));
            CreateText(header.transform, "ModelSubtitle", font, "Current Model: Human Skull  •  23CSE375 AR/VR Prototype", 12, FontStyle.Normal, TextMuted, TextAnchor.MiddleRight,
                new Vector2(0.45f, 0f), new Vector2(1f, 1f), new Vector2(0f, 4f), new Vector2(-20f, -4f));

            // Left Controls & Search Panel
            var leftPanel = CreatePanel(canvasGo.transform, "ControlsPanel", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 0.5f), new Vector2(14f, -8f), new Vector2(246f, -124f), PanelBg);
            CreateText(leftPanel.transform, "ControlsHeader", font, "CONTROLS & SEARCH", 12, FontStyle.Bold, AccentCyan, TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(14f, -30f), new Vector2(-14f, -8f));

            // Rotate buttons grid
            CreateText(leftPanel.transform, "RotLabel", font, "Rotate View", 11, FontStyle.Bold, TextMuted, TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(14f, -52f), new Vector2(-14f, -34f));
            var rotL = CreateButton(leftPanel.transform, "RotateLeftBtn", font, "◀ Left", new Vector2(14f, -82f), new Vector2(52f, 26f));
            var rotR = CreateButton(leftPanel.transform, "RotateRightBtn", font, "Right ▶", new Vector2(70f, -82f), new Vector2(56f, 26f));
            var rotU = CreateButton(leftPanel.transform, "RotateUpBtn", font, "▲ Up", new Vector2(130f, -82f), new Vector2(48f, 26f));
            var rotD = CreateButton(leftPanel.transform, "RotateDownBtn", font, "Down ▼", new Vector2(182f, -82f), new Vector2(52f, 26f));

            // Zoom + Reset
            CreateText(leftPanel.transform, "ZoomLabel", font, "Zoom & Reset", 11, FontStyle.Bold, TextMuted, TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(14f, -108f), new Vector2(-14f, -90f));
            var zoomIn = CreateButton(leftPanel.transform, "ZoomInBtn", font, "+ Zoom In", new Vector2(14f, -138f), new Vector2(72f, 26f));
            var zoomOut = CreateButton(leftPanel.transform, "ZoomOutBtn", font, "− Zoom Out", new Vector2(90f, -138f), new Vector2(74f, 26f));
            var resetBtn = CreateButton(leftPanel.transform, "ResetBtn", font, "Reset", new Vector2(168f, -138f), new Vector2(64f, 26f));

            // Visibility buttons
            CreateText(leftPanel.transform, "VisLabel", font, "Bone Visibility", 11, FontStyle.Bold, TextMuted, TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(14f, -166f), new Vector2(-14f, -148f));
            var isolateBtn = CreateButton(leftPanel.transform, "IsolateBtn", font, "Isolate", new Vector2(14f, -196f), new Vector2(69f, 26f));
            var hideBtn = CreateButton(leftPanel.transform, "HideBtn", font, "Hide", new Vector2(88f, -196f), new Vector2(66f, 26f));
            var restoreBtn = CreateButton(leftPanel.transform, "RestoreBtn", font, "Restore", new Vector2(159f, -196f), new Vector2(73f, 26f));

            // Labels Toggle
            var lblToggle = CreateToggle(leftPanel.transform, "LabelsToggle", font, "Show Anatomy Labels", new Vector2(14f, -230f), new Vector2(216f, 24f));

            // Exploded View Slider
            CreateText(leftPanel.transform, "ExplodeLabel", font, "Exploded View", 11, FontStyle.Bold, TextMuted, TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(0.7f, 1f), new Vector2(14f, -264f), new Vector2(0f, -244f));
            var explodeVal = CreateText(leftPanel.transform, "ExplodeValue", font, "0%", 11, FontStyle.Bold, AccentCyan, TextAnchor.MiddleRight,
                new Vector2(0.7f, 1f), new Vector2(1f, 1f), new Vector2(0f, -264f), new Vector2(-14f, -244f));
            var expSlider = CreateSlider(leftPanel.transform, "ExplodeSlider", new Vector2(14f, -288f), new Vector2(216f, 20f));

            // Search Bone Input + Results
            CreateText(leftPanel.transform, "SearchLabel", font, "Search Bone by Name", 11, FontStyle.Bold, TextMuted, TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(14f, -318f), new Vector2(-14f, -298f));
            var searchInput = CreateInputField(leftPanel.transform, "SearchInput", font, "Type e.g. sphenoid, mandible...", new Vector2(14f, -348f), new Vector2(216f, 26f));

            var resultsGo = new GameObject("SearchResults", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(RectMask2D));
            resultsGo.transform.SetParent(leftPanel.transform, false);
            var resRect = resultsGo.GetComponent<RectTransform>();
            resRect.anchorMin = new Vector2(0f, 0f);
            resRect.anchorMax = new Vector2(1f, 1f);
            resRect.offsetMin = new Vector2(14f, 12f);
            resRect.offsetMax = new Vector2(-14f, -356f);
            var vlg = resultsGo.GetComponent<VerticalLayoutGroup>();
            vlg.spacing = 3f;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            // Right Anatomy Info Panel
            var rightPanel = CreatePanel(canvasGo.transform, "InfoPanel", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(1f, 0.5f), new Vector2(-14f, -8f), new Vector2(290f, -124f), PanelBg);
            CreateText(rightPanel.transform, "InfoHeader", font, "ANATOMICAL STRUCTURE", 12, FontStyle.Bold, AccentCyan, TextAnchor.MiddleLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(16f, -30f), new Vector2(-16f, -8f));
            var selTitle = CreateText(rightPanel.transform, "SelectedTitle", font, "Click any skull bone", 19, FontStyle.Bold, TextPrimary, TextAnchor.UpperLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(16f, -64f), new Vector2(-16f, -32f));
            var selSub = CreateText(rightPanel.transform, "SelectedSubtitle", font, "Drag to orbit  |  Scroll to zoom", 11, FontStyle.Italic, AccentCyan, TextAnchor.UpperLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(16f, -86f), new Vector2(-16f, -66f));
            var selCat = CreateText(rightPanel.transform, "SelectedCategory", font, "HUMAN SKULL", 10, FontStyle.Bold, TextMuted, TextAnchor.UpperLeft,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(16f, -108f), new Vector2(-16f, -88f));
            var descTxt = CreateText(rightPanel.transform, "DescriptionText", font, "", 12, FontStyle.Normal, TextPrimary, TextAnchor.UpperLeft,
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(16f, 92f), new Vector2(-16f, -118f));
            descTxt.horizontalOverflow = HorizontalWrapMode.Wrap;
            descTxt.verticalOverflow = VerticalWrapMode.Overflow;
            descTxt.supportRichText = true;
            var refTxt = CreateText(rightPanel.transform, "ReferenceText", font, "", 10, FontStyle.Normal, TextMuted, TextAnchor.LowerLeft,
                new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(16f, 14f), new Vector2(-16f, 82f));
            refTxt.horizontalOverflow = HorizontalWrapMode.Wrap;

            // Bottom Status Bar
            var statusBar = CreatePanel(canvasGo.transform, "StatusBar", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 0f), new Vector2(0f, 32f), PanelBg);
            var statusTxt = CreateText(statusBar.transform, "StatusText", font, "Initializing Human Skull...", 11, FontStyle.Normal, AccentCyan, TextAnchor.MiddleLeft,
                new Vector2(0f, 0f), new Vector2(0.7f, 1f), new Vector2(20f, 2f), new Vector2(0f, -2f));
            var visTxt = CreateText(statusBar.transform, "VisibilityCount", font, "Visible Structures: -- / --", 11, FontStyle.Bold, TextMuted, TextAnchor.MiddleRight,
                new Vector2(0.7f, 0f), new Vector2(1f, 1f), new Vector2(0f, 2f), new Vector2(-20f, -2f));

            // Simple Loading Indicator Overlay (hidden after Start)
            var loadingGo = CreatePanel(canvasGo.transform, "LoadingOverlay", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260f, 64f), new Color(0.03f, 0.06f, 0.12f, 0.94f));
            CreateText(loadingGo.transform, "LoadingText", font, "Loading Human Skull Model...", 14, FontStyle.Bold, AccentCyan, TextAnchor.MiddleCenter,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            loadingGo.SetActive(false);

            infoPanel.WireReferences(
                selTitle, selSub, selCat, descTxt, refTxt,
                visTxt, statusTxt, explodeVal, loadingGo,
                rotL, rotR, rotU, rotD,
                zoomIn, zoomOut, resetBtn,
                isolateBtn, hideBtn, restoreBtn,
                lblToggle, expSlider, searchInput, resRect);
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta, Color bgColor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Outline));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            go.GetComponent<Image>().color = bgColor;
            var ol = go.GetComponent<Outline>();
            ol.effectColor = PanelBorder;
            ol.effectDistance = new Vector2(1f, -1f);
            return go;
        }

        private static void CreateBorderLine(Transform parent, bool top)
        {
            var go = new GameObject("AccentLine", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, top ? 1f : 0f);
            rt.anchorMax = new Vector2(1f, top ? 1f : 0f);
            rt.pivot = new Vector2(0.5f, top ? 1f : 0f);
            rt.sizeDelta = new Vector2(0f, 2f);
            go.GetComponent<Image>().color = AccentCyan;
        }

        private static Text CreateText(Transform parent, string name, Font font, string content, int fontSize, FontStyle style, Color color, TextAnchor align, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            var txt = go.GetComponent<Text>();
            txt.font = font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.raycastTarget = false;
            return txt;
        }

        private static Button CreateButton(Transform parent, string name, Font font, string label, Vector2 topLeftPos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = topLeftPos + new Vector2(0f, size.y);
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = ButtonBg;
            var ol = go.GetComponent<Outline>();
            ol.effectColor = new Color(0.11f, 0.62f, 0.78f, 0.38f);
            ol.effectDistance = new Vector2(1f, -1f);

            var btn = go.GetComponent<Button>();
            var cols = btn.colors;
            cols.normalColor = Color.white;
            cols.highlightedColor = new Color(0.20f, 0.85f, 1.0f, 1f);
            cols.pressedColor = AccentCyan;
            cols.disabledColor = new Color(0.45f, 0.50f, 0.58f, 0.6f);
            btn.colors = cols;

            CreateText(go.transform, "Label", font, label, 11, FontStyle.Bold, TextPrimary, TextAnchor.MiddleCenter,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            return btn;
        }

        private static Toggle CreateToggle(Transform parent, string name, Font font, string label, Vector2 topLeftPos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Toggle));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = topLeftPos + new Vector2(0f, size.y);
            rt.sizeDelta = size;

            var bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image), typeof(Outline));
            bgGo.transform.SetParent(go.transform, false);
            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0f, 0.5f);
            bgRt.anchorMax = new Vector2(0f, 0.5f);
            bgRt.pivot = new Vector2(0f, 0.5f);
            bgRt.sizeDelta = new Vector2(18f, 18f);
            bgGo.GetComponent<Image>().color = ButtonBg;
            bgGo.GetComponent<Outline>().effectColor = AccentCyan;

            var chkGo = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
            chkGo.transform.SetParent(bgGo.transform, false);
            var chkRt = chkGo.GetComponent<RectTransform>();
            chkRt.anchorMin = new Vector2(0.2f, 0.2f);
            chkRt.anchorMax = new Vector2(0.8f, 0.8f);
            chkRt.offsetMin = Vector2.zero;
            chkRt.offsetMax = Vector2.zero;
            var chkImg = chkGo.GetComponent<Image>();
            chkImg.color = AccentCyan;

            CreateText(go.transform, "Label", font, label, 11, FontStyle.Bold, TextPrimary, TextAnchor.MiddleLeft,
                Vector2.zero, Vector2.one, new Vector2(26f, 0f), Vector2.zero);

            var toggle = go.GetComponent<Toggle>();
            toggle.targetGraphic = bgGo.GetComponent<Image>();
            toggle.graphic = chkImg;
            toggle.isOn = false;
            return toggle;
        }

        private static Slider CreateSlider(Transform parent, string name, Vector2 topLeftPos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = topLeftPos + new Vector2(0f, size.y);
            rt.sizeDelta = size;

            var bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(go.transform, false);
            var bgRt = bg.GetComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0f, 0.35f);
            bgRt.anchorMax = new Vector2(1f, 0.65f);
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0.14f, 0.22f, 0.34f, 1f);

            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRt = fillArea.GetComponent<RectTransform>();
            faRt.anchorMin = new Vector2(0f, 0.35f);
            faRt.anchorMax = new Vector2(1f, 0.65f);
            faRt.offsetMin = Vector2.zero;
            faRt.offsetMax = Vector2.zero;

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            var fRt = fill.GetComponent<RectTransform>();
            fRt.anchorMin = Vector2.zero;
            fRt.anchorMax = Vector2.one;
            fRt.offsetMin = Vector2.zero;
            fRt.offsetMax = Vector2.zero;
            fill.GetComponent<Image>().color = AccentCyan;

            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(go.transform, false);
            var haRt = handleArea.GetComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.offsetMin = new Vector2(6f, 0f);
            haRt.offsetMax = new Vector2(-6f, 0f);

            var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(handleArea.transform, false);
            var hRt = handle.GetComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(14f, 18f);
            handle.GetComponent<Image>().color = TextPrimary;

            var slider = go.GetComponent<Slider>();
            slider.fillRect = fRt;
            slider.handleRect = hRt;
            slider.targetGraphic = handle.GetComponent<Image>();
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0f;
            return slider;
        }

        private static InputField CreateInputField(Transform parent, string name, Font font, string placeholder, Vector2 topLeftPos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(InputField), typeof(Outline));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = topLeftPos + new Vector2(0f, size.y);
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = new Color(0.03f, 0.06f, 0.11f, 0.95f);
            go.GetComponent<Outline>().effectColor = PanelBorder;

            var ph = CreateText(go.transform, "Placeholder", font, placeholder, 11, FontStyle.Italic, new Color(0.55f, 0.65f, 0.78f, 0.8f), TextAnchor.MiddleLeft,
                Vector2.zero, Vector2.one, new Vector2(8f, 2f), new Vector2(-8f, -2f));
            var txt = CreateText(go.transform, "Text", font, "", 11, FontStyle.Normal, TextPrimary, TextAnchor.MiddleLeft,
                Vector2.zero, Vector2.one, new Vector2(8f, 2f), new Vector2(-8f, -2f));
            txt.supportRichText = false;

            var input = go.GetComponent<InputField>();
            input.textComponent = txt;
            input.placeholder = ph;
            return input;
        }

        [Serializable]
        private class ValidationCheck
        {
            public string name;
            public bool passed;
            public string detail;
        }

        [Serializable]
        private class ValidationReport
        {
            public string timestamp;
            public string unityVersion;
            public string scenePath;
            public bool allPassed;
            public int passedCount;
            public int totalCount;
            public List<ValidationCheck> checks;
        }

        [Serializable]
        private class BuildJsonReport
        {
            public string timestamp;
            public string result;
            public string outputPath;
            public long totalSizeBytes;
            public int totalErrors;
            public int totalWarnings;
            public double buildTimeSeconds;
        }
    }
}
