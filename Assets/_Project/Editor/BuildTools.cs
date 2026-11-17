using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using ZooChaos.Levels;

namespace ZooChaos.EditorTools
{
    /// <summary>
    /// One-click rebuild of every generated asset and scene, plus Android
    /// player settings, release validation, and build entry points.
    /// </summary>
    public static class BuildTools
    {
        private const string AndroidPackageName = "com.zoochaos.monkeyprank";
        private const string AndroidOutputFolder = "Builds/Android";
        private const string AndroidBundlePath = AndroidOutputFolder + "/ZooChaos.aab";
        private const string AndroidApkPath = AndroidOutputFolder + "/ZooChaos.apk";

        /// <summary>
        /// Editor-session escape hatch for unsigned smoke-test builds. Never enable
        /// this for a release: the guard skips signing and scene validation.
        /// </summary>
        public static bool AllowUnsignedTestBuilds { get; set; }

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

        /// <summary>
        /// Checks everything a release build needs before spending time compiling.
        /// Returns an empty list when the project is ready to build.
        /// </summary>
        public static List<string> CollectBuildProblems()
        {
            List<string> problems = new List<string>();

            string[] names = LevelSceneFactory.GetBuildSceneNames();
            if (names.Length < 3)
            {
                problems.Add("Too few scenes in the build list. Run Tools/Zoo Chaos/Build All.");
            }

            foreach (string name in names)
            {
                string path = LevelSceneFactory.SceneFolder + "/" + name + ".unity";
                if (!File.Exists(path))
                {
                    problems.Add($"Missing scene file: {path}");
                }
            }

            ShaderReferences references =
                AssetDatabase.LoadAssetAtPath<ShaderReferences>(AssetFactory.ShaderReferencesPath);
            if (references == null)
            {
                problems.Add(
                    $"Missing {AssetFactory.ShaderReferencesPath}. Run Tools/Zoo Chaos/Build All " +
                    "so player builds keep the art shaders.");
            }
            else
            {
                if (references.lit == null)
                {
                    problems.Add("ShaderReferences.lit is empty (expected Universal Render Pipeline/Lit).");
                }
                else if (references.lit.name != "Universal Render Pipeline/Lit")
                {
                    problems.Add($"ShaderReferences.lit points to '{references.lit.name}', not URP/Lit.");
                }

                if (references.unlit == null)
                {
                    problems.Add("ShaderReferences.unlit is empty (expected Universal Render Pipeline/Unlit).");
                }
                else if (references.unlit.name != "Universal Render Pipeline/Unlit")
                {
                    problems.Add($"ShaderReferences.unlit points to '{references.unlit.name}', not URP/Unlit.");
                }

                if (references.transparent == null)
                {
                    problems.Add("ShaderReferences.transparent is empty (expected Sprites/Default).");
                }

                if (references.particle == null)
                {
                    problems.Add("ShaderReferences.particle is empty (expected URP Particles/Unlit).");
                }

                if (!references.HasTemplates)
                {
                    problems.Add(
                        "One or more template materials are missing under " +
                        $"{AssetFactory.ShaderTemplatesPath}. Run Tools/Zoo Chaos/Build All.");
                }
            }

            if (PlayerSettings.GetScriptingBackend(NamedBuildTarget.Android) != ScriptingImplementation.IL2CPP)
            {
                problems.Add("Android scripting backend must be IL2CPP.");
            }

            if ((PlayerSettings.Android.targetArchitectures & AndroidArchitecture.ARM64) == 0)
            {
                problems.Add("Android target architectures must include ARM64.");
            }

            if (PlayerSettings.Android.minSdkVersion < AndroidSdkVersions.AndroidApiLevel26)
            {
                problems.Add("Android minimum API level must be 26 or higher.");
            }

            if (PlayerSettings.applicationIdentifier != AndroidPackageName)
            {
                problems.Add(
                    $"Android package name is '{PlayerSettings.applicationIdentifier}', " +
                    $"expected '{AndroidPackageName}'.");
            }

            string keystore = PlayerSettings.Android.keystoreName;
            if (!PlayerSettings.Android.useCustomKeystore)
            {
                problems.Add(
                    "Release signing is disabled. Enable PlayerSettings > Publishing Settings > " +
                    "Custom Keystore before building a store release.");
            }

            if (string.IsNullOrEmpty(keystore) || !File.Exists(keystore))
            {
                problems.Add(
                    "Release signing keystore is missing or not set " +
                    $"(PlayerSettings > Publishing Settings). Current value: '{keystore}'.");
            }

            if (string.IsNullOrEmpty(PlayerSettings.Android.keyaliasName))
            {
                problems.Add("Release signing key alias is not set.");
            }

            return problems;
        }

        /// <summary>Validates the project and logs a readable report.</summary>
        [MenuItem("Tools/Zoo Chaos/Validate Release Build", priority = 42)]
        public static void ValidateReleaseBuild()
        {
            List<string> problems = CollectBuildProblems();
            if (problems.Count == 0)
            {
                Debug.Log("ZooChaos: release build validation passed. Scenes, shaders, and Android settings look good.");
                return;
            }

            Debug.LogError("ZooChaos: release build validation found " + problems.Count + " problem(s):\n - " +
                           string.Join("\n - ", problems));
        }

        /// <summary>Builds a signed Android App Bundle for store upload.</summary>
        [MenuItem("Tools/Zoo Chaos/Build Android AAB", priority = 50)]
        public static void BuildAndroidAppBundle()
        {
            BuildAndroid(AndroidBundlePath, true);
        }

        /// <summary>Builds a signed Android APK for direct device testing.</summary>
        [MenuItem("Tools/Zoo Chaos/Build Android APK", priority = 51)]
        public static void BuildAndroidApk()
        {
            BuildAndroid(AndroidApkPath, false);
        }

        private static void BuildAndroid(string outputPath, bool appBundle)
        {
            if (!AllowUnsignedTestBuilds && !ValidateBeforeBuild())
            {
                return;
            }

            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("ZooChaos: could not switch to the Android build target. Is the module installed?");
                return;
            }

            string[] names = LevelSceneFactory.GetBuildSceneNames();
            string[] paths = new string[names.Length];
            for (int i = 0; i < names.Length; i++)
            {
                paths[i] = LevelSceneFactory.SceneFolder + "/" + names[i] + ".unity";
            }

            Directory.CreateDirectory(AndroidOutputFolder);
            EditorUserBuildSettings.buildAppBundle = appBundle;

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = paths,
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"ZooChaos: Android build succeeded at {outputPath} " +
                          $"({summary.totalSize / (1024 * 1024)} MB, {summary.totalTime.TotalSeconds:F0}s).");
            }
            else
            {
                Debug.LogError($"ZooChaos: Android build {summary.result} with {summary.totalErrors} error(s).");
            }
        }

        /// <summary>Runs asset generation and release validation.</summary>
        private static bool ValidateBeforeBuild()
        {
            AssetFactory.BuildShaderReferences();

            List<string> problems = CollectBuildProblems();
            if (problems.Count == 0)
            {
                AssetDatabase.SaveAssets();
                return true;
            }

            Debug.LogError("ZooChaos: build stopped by validation:\n - " + string.Join("\n - ", problems));
            return false;
        }
    }
}
