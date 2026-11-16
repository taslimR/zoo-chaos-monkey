using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ZooChaos.EditorTools
{
    /// <summary>
    /// One-click rebuild of every generated asset and scene, plus Android
    /// player settings and build entry points.
    /// </summary>
    public static class BuildTools
    {
        private const string AndroidPackageName = "com.zoochaos.monkeyprank";
        private const string AndroidOutputPath = "Builds/Android/ZooChaos.aab";

        /// <summary>Regenerates input, data assets, scenes, and player settings.</summary>
        [MenuItem("Tools/Zoo Chaos/Build All", priority = 0)]
        public static void BuildAll()
        {
            InputActionsFactory.Build();
            AssetFactory.BuildAll();
            LevelSceneFactory.BuildAll();
            ConfigureProjectSettings();
            ApplyBuildSettings();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("ZooChaos: Build All finished. Open Assets/_Project/Scenes/Boot.unity and press Play.");
        }

        /// <summary>Applies the Android target, orientation, and scripting settings.</summary>
        [MenuItem("Tools/Zoo Chaos/Configure Project Settings", priority = 40)]
        public static void ConfigureProjectSettings()
        {
            PlayerSettings.companyName = "Zoo Chaos Studio";
            PlayerSettings.productName = "Zoo Chaos: Monkey Prank Game 3D";
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, AndroidPackageName);
            PlayerSettings.Android.bundleVersionCode = 1;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.use32BitDisplayBuffer = true;

            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.minifyRelease = true;
            PlayerSettings.Android.minifyDebug = false;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Medium);
            PlayerSettings.Android.optimizedFramePacing = true;

            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.gpuSkinning = true;

            AssetDatabase.SaveAssets();
            Debug.Log("ZooChaos: Android player settings applied (landscape, ARM64, IL2CPP, API 26+).");
        }

        /// <summary>Rewrites the build scene list to Boot, MainMenu, then every level.</summary>
        [MenuItem("Tools/Zoo Chaos/Apply Build Settings", priority = 41)]
        public static void ApplyBuildSettings()
        {
            string[] names = LevelSceneFactory.GetBuildSceneNames();
            EditorBuildSettingsScene[] scenes = new EditorBuildSettingsScene[names.Length];

            for (int i = 0; i < names.Length; i++)
            {
                string path = LevelSceneFactory.SceneFolder + "/" + names[i] + ".unity";
                bool exists = File.Exists(path);
                scenes[i] = new EditorBuildSettingsScene(path, exists);
                if (!exists)
                {
                    Debug.LogWarning($"ZooChaos: build scene '{path}' is missing. Run Tools/Zoo Chaos/Build Scenes.");
                }
            }

            EditorBuildSettings.scenes = scenes;
            Debug.Log($"ZooChaos: build settings updated with {scenes.Length} scenes.");
        }

        /// <summary>Builds a signed Android App Bundle using the current keystore settings.</summary>
        [MenuItem("Tools/Zoo Chaos/Build Android AAB", priority = 50)]
        public static void BuildAndroidAppBundle()
        {
            if (!File.Exists(LevelSceneFactory.SceneFolder + "/Boot.unity"))
            {
                Debug.LogError("ZooChaos: scenes are missing. Run Tools/Zoo Chaos/Build All first.");
                return;
            }

            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("ZooChaos: could not switch to the Android build target. Is the module installed?");
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(AndroidOutputPath) ?? "Builds/Android");
            EditorUserBuildSettings.buildAppBundle = true;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = LevelSceneFactory.GetBuildSceneNames(),
                locationPathName = AndroidOutputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            // BuildPlayer accepts scene paths, not names.
            string[] names = options.scenes;
            string[] paths = new string[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                paths[i] = LevelSceneFactory.SceneFolder + "/" + names[i] + ".unity";
            }

            options.scenes = paths;

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"ZooChaos: Android AAB built at {AndroidOutputPath} ({summary.totalSize / (1024 * 1024)} MB).");
            }
            else
            {
                Debug.LogError($"ZooChaos: Android build {summary.result} with {summary.totalErrors} error(s).");
            }
        }
    }
}
