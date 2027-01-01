using System;
using System.IO;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace VisionCards.Editor
{
    /// <summary>
    /// Configures Meta Quest 3 Android PlayerSettings (IL2CPP, ARM64, API 29+, Vulkan, Linear)
    /// and builds the standalone APK to D:\VisionCards-XR\Builds\Quest3\VisionCardsXR.apk.
    /// Does NOT alter the verified desktop scene or force-downgrade any drivers.
    /// </summary>
    public static class Quest3AndroidBuildTool
    {
        private const string ScenePath = "Assets/_AnatoCards/Scenes/SkullExplorer.unity";
        private const string ApkOut = "D:/VisionCards-XR/Builds/Quest3/VisionCardsXR.apk";
        private const string BuildReportPath = "D:/VisionCards-XR/Tests/visioncards_quest3_apk_report.json";
        private const string PackageId = "com.visioncards.xr";

        [MenuItem("VisionCards XR/Quest 3/Apply Android Player Settings")]
        public static void ApplyQuest3PlayerSettings()
        {
            PlayerSettings.companyName = "VisionCards XR";
            PlayerSettings.productName = "VisionCards XR";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, PackageId);
            PlayerSettings.bundleVersion = "0.2.0";
            PlayerSettings.Android.bundleVersionCode = 2;

            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

            // Prefer Vulkan (Quest 3 Multiview + Symmetric Projection) with OpenGLES3 fallback
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[]
            {
                UnityEngine.Rendering.GraphicsDeviceType.Vulkan,
                UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3
            });

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            AssetDatabase.SaveAssets();
            Debug.Log($"[VCXR-QUEST] Applied Android PlayerSettings: {PackageId}, IL2CPP, ARM64, API 29+, Vulkan/GLES3, Linear.");
        }

        [MenuItem("VisionCards XR/Quest 3/Build Android APK")]
        public static void BuildQuest3Apk()
        {
            ApplyQuest3PlayerSettings();
            EnsureOpenXRSettingsRegistered();
            Directory.CreateDirectory(Path.GetDirectoryName(ApkOut));

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = ApkOut,
                target = BuildTarget.Android,
                options = BuildOptions.Development
            });

            var s = report.summary;
            var json = new ApkBuildReport
            {
                timestamp = DateTime.UtcNow.ToString("o"),
                unityVersion = Application.unityVersion,
                result = s.result.ToString(),
                outputPath = s.outputPath,
                totalSizeBytes = (long)s.totalSize,
                totalErrors = s.totalErrors,
                totalWarnings = s.totalWarnings,
                buildTimeSeconds = s.totalTime.TotalSeconds,
                packageId = PackageId,
                note = "Compilation success does NOT verify physical Quest 3 launch, passthrough, QR tracking, or 72 FPS until tested on headset."
            };
            File.WriteAllText(BuildReportPath, JsonUtility.ToJson(json, true));
            Debug.Log($"[VCXR-QUEST] APK Result={s.result} | Size={s.totalSize / (1024f * 1024f):F2} MB | Errors={s.totalErrors} | Warnings={s.totalWarnings} | Time={s.totalTime.TotalSeconds:F1}s");
            if (s.result != BuildResult.Succeeded && Application.isBatchMode)
                EditorApplication.Exit(4);
        }

        private static void EnsureOpenXRSettingsRegistered()
        {
            try
            {
                // Call internal OpenXRPackageSettings.GetOrCreateInstance() BEFORE BuildPipeline starts
                // so EditorBuildSettings registers "com.unity.xr.openxr.settings4" cleanly.
                var t = Type.GetType("UnityEditor.XR.OpenXR.OpenXRPackageSettings, Unity.XR.OpenXR.Editor");
                if (t != null)
                {
                    var m = t.GetMethod("GetOrCreateInstance", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                    var inst = m?.Invoke(null, null) as UnityEngine.Object;
                    if (inst != null)
                    {
                        EditorBuildSettings.AddConfigObject("com.unity.xr.openxr.settings4", inst, true);
                        Debug.Log("[VCXR-QUEST] Registered OpenXRPackageSettings cleanly before build.");
                    }
                }

                // Ensure OpenXR loader is assigned on Android XR Plug-in Management
                var perTarget = UnityEditor.XR.Management.XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Android);
                if (perTarget != null && perTarget.AssignedSettings != null)
                {
                    bool assigned = UnityEditor.XR.Management.Metadata.XRPackageMetadataStore.AssignLoader(
                        perTarget.AssignedSettings,
                        "UnityEngine.XR.OpenXR.OpenXRLoader",
                        BuildTargetGroup.Android);
                    Debug.Log($"[VCXR-QUEST] Android OpenXRLoader assigned={assigned}");
                }

                // Refresh feature registry first — in batchmode Unity does not populate features unless explicitly requested.
                UnityEditor.XR.OpenXR.Features.FeatureHelpers.RefreshFeatures(BuildTargetGroup.Android);

                // Enable required Meta Quest 3 OpenXR features & interaction profiles on Android
                var openxrSettings = UnityEngine.XR.OpenXR.OpenXRSettings.GetSettingsForBuildTargetGroup(BuildTargetGroup.Android);
                if (openxrSettings != null)
                {
                    openxrSettings.renderMode = UnityEngine.XR.OpenXR.OpenXRSettings.RenderMode.SinglePassInstanced;
                    openxrSettings.symmetricProjection = true;
                    string[] enableMatches =
                    {
                        "MetaQuestFeature",
                        "OculusTouchControllerProfile",
                        "MetaQuestTouchPlusControllerProfile",
                        "MetaQuestTouchProControllerProfile",
                        "HandTracking",
                        "MetaHandTrackingAim",
                        "MetaQuestPassthroughFeature"
                    };
                    var features = openxrSettings.GetFeatures<UnityEngine.XR.OpenXR.Features.OpenXRFeature>();
                    int enabledCount = 0;
                    foreach (var f in features)
                    {
                        if (f == null) continue;
                        string tn = f.GetType().Name;
                        if (Array.Exists(enableMatches, m => string.Equals(m, tn, StringComparison.OrdinalIgnoreCase)))
                        {
                            f.enabled = true;
                            EditorUtility.SetDirty(f);
                            enabledCount++;
                            Debug.Log($"[VCXR-QUEST] Enabled OpenXR Feature: {tn} ({f.name})");
                        }
                    }
                    EditorUtility.SetDirty(openxrSettings);
                    Debug.Log($"[VCXR-QUEST] OpenXR Android configured: SinglePassInstanced, symmetricProjection=true, enabledFeatures={enabledCount}/{features.Length}");
                }
                AssetDatabase.SaveAssets();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[VCXR-QUEST] EnsureOpenXRSettingsRegistered warning: {ex.Message}");
            }
        }

        [Serializable]
        private class ApkBuildReport
        {
            public string timestamp;
            public string unityVersion;
            public string result;
            public string outputPath;
            public long totalSizeBytes;
            public int totalErrors;
            public int totalWarnings;
            public double buildTimeSeconds;
            public string packageId;
            public string note;
        }
    }

    /// <summary>
    /// Resolves duplicate libopenxr_loader.so emitted by both com.unity.xr.openxr and jetified AAR
    /// during Gradle mergeDebugNativeLibs on Unity 6000.7 + Gradle 9.3.1.
    /// </summary>
    public class Quest3OpenXRNativeDedupeHook : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 999;

        public void OnPostGenerateGradleAndroidProject(string unityLibraryPath)
        {
            string launcherGradle = Path.Combine(Path.GetDirectoryName(unityLibraryPath) ?? string.Empty, "launcher", "build.gradle");
            if (!File.Exists(launcherGradle)) return;

            string text = File.ReadAllText(launcherGradle);
            const string pickLine = "pickFirsts += ['lib/arm64-v8a/libopenxr_loader.so']";
            if (text.Contains("libopenxr_loader.so")) return;

            string marker = "useLegacyPackaging true";
            if (text.Contains(marker))
            {
                text = text.Replace(marker, marker + "\n            " + pickLine);
                File.WriteAllText(launcherGradle, text);
                Debug.Log("[VCXR-QUEST] Added OpenXR libopenxr_loader.so pickFirst to launcher/build.gradle.");
            }
        }
    }
}
