using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using ZooChaos.Core;
using ZooChaos.Levels;

namespace ZooChaos.EditorTools
{
    /// <summary>
    /// One-click rebuild of every generated asset and scene, plus Android
    /// player settings, release validation, and build entry points.
    /// </summary>
    public static class BuildTools
    {
        private const string AndroidOutputFolder = "Builds/Android";
        private const string AndroidBundlePath = AndroidOutputFolder + "/ZooChaos.aab";
        private const string AndroidApkPath = AndroidOutputFolder + "/ZooChaos.apk";
        private const string AndroidQaApkPath = AndroidOutputFolder + "/ZooChaos-QA.apk";
        private const string KeystorePasswordVariable = "ZOOCHAOS_KEYSTORE_PASSWORD";

        /// <summary>
        /// Editor-session escape hatch for unsigned smoke-test builds. Never enable
        /// this for a release: the guard skips signing and scene validation.
        /// </summary>
        public static bool AllowUnsignedTestBuilds { get; set; }

        /// <summary>Regenerates input, data assets, scenes, and player settings.</summary>
        [MenuItem("Tools/Monkey Prank/Build All", priority = 0)]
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
        [MenuItem("Tools/Monkey Prank/Configure Project Settings", priority = 40)]
        public static void ConfigureProjectSettings()
        {
            PlayerSettings.companyName = ReleaseInfo.CompanyName;
            PlayerSettings.productName = ReleaseInfo.ProductName;
            PlayerSettings.bundleVersion = ReleaseInfo.Version;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, ReleaseInfo.AndroidPackageName);
            PlayerSettings.Android.bundleVersionCode = ReleaseInfo.AndroidVersionCode;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.use32BitDisplayBuffer = true;

            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)ReleaseInfo.AndroidMinSdk;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)ReleaseInfo.AndroidTargetSdk;
            PlayerSettings.Android.preferredInstallLocation = AndroidPreferredInstallLocation.Auto;
            PlayerSettings.Android.forceInternetPermission = false;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.minifyRelease = true;
            PlayerSettings.Android.minifyDebug = false;
            PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Medium);
            PlayerSettings.Android.optimizedFramePacing = true;

            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.gpuSkinning = true;

            StoreIconBuilder.ApplyAndroidIcons();

            AssetDatabase.SaveAssets();
            Debug.Log($"ZooChaos: Android player settings applied (v{ReleaseInfo.Version}, " +
                      $"code {ReleaseInfo.AndroidVersionCode}, landscape, ARM64, IL2CPP, API " +
                      $"{ReleaseInfo.AndroidMinSdk}-{ReleaseInfo.AndroidTargetSdk}).");
        }

        /// <summary>Rewrites the build scene list to Boot, MainMenu, then every level.</summary>
        [MenuItem("Tools/Monkey Prank/Apply Build Settings", priority = 41)]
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
                    Debug.LogWarning($"ZooChaos: build scene '{path}' is missing. Run Tools/Monkey Prank/Build Scenes.");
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
                problems.Add("Too few scenes in the build list. Run Tools/Monkey Prank/Build All.");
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
                    $"Missing {AssetFactory.ShaderReferencesPath}. Run Tools/Monkey Prank/Build All " +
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
                        $"{AssetFactory.ShaderTemplatesPath}. Run Tools/Monkey Prank/Build All.");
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

            if (PlayerSettings.Android.minSdkVersion < (AndroidSdkVersions)ReleaseInfo.AndroidMinSdk)
            {
                problems.Add($"Android minimum API level must be {ReleaseInfo.AndroidMinSdk} or higher.");
            }

            if (PlayerSettings.Android.targetSdkVersion == AndroidSdkVersions.AndroidApiLevelAuto ||
                (int)PlayerSettings.Android.targetSdkVersion < ReleaseInfo.AndroidTargetSdk)
            {
                problems.Add(
                    $"Android target API level is '{PlayerSettings.Android.targetSdkVersion}', " +
                    $"expected API {ReleaseInfo.AndroidTargetSdk} or higher for Google Play.");
            }

            if (PlayerSettings.bundleVersion != ReleaseInfo.Version)
            {
                problems.Add(
                    $"Android version name is '{PlayerSettings.bundleVersion}', " +
                    $"expected '{ReleaseInfo.Version}'.");
            }

            if (PlayerSettings.Android.bundleVersionCode < ReleaseInfo.AndroidVersionCode)
            {
                problems.Add(
                    $"Android version code is {PlayerSettings.Android.bundleVersionCode}, " +
                    $"expected {ReleaseInfo.AndroidVersionCode} or higher. Every Play upload " +
                    "must use a new, higher version code.");
            }

            if (PlayerSettings.productName != ReleaseInfo.ProductName)
            {
                problems.Add(
                    $"Product name is '{PlayerSettings.productName}', " +
                    $"expected '{ReleaseInfo.ProductName}'.");
            }

            if (!StoreIconBuilder.HasAndroidIcons())
            {
                problems.Add(
                    "Android launcher icons are incomplete. Run Tools/Monkey Prank/Apply Store Icons " +
                    $"and make sure {StoreIconBuilder.IconFolder} contains the generated PNGs.");
            }

            if (PlayerSettings.applicationIdentifier != ReleaseInfo.AndroidPackageName)
            {
                problems.Add(
                    $"Android package name is '{PlayerSettings.applicationIdentifier}', " +
                    $"expected '{ReleaseInfo.AndroidPackageName}'.");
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
        [MenuItem("Tools/Monkey Prank/Validate Release Build", priority = 42)]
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
        [MenuItem("Tools/Monkey Prank/Build Android AAB", priority = 50)]
        public static void BuildAndroidAppBundle()
        {
            BuildAndroid(AndroidBundlePath, true);
        }

        /// <summary>Builds a signed Android APK for direct device testing.</summary>
        [MenuItem("Tools/Monkey Prank/Build Android APK", priority = 51)]
        public static void BuildAndroidApk()
        {
            BuildAndroid(AndroidApkPath, false);
        }

        /// <summary>
        /// CI entry point: reads the keystore password from
        /// ZOOCHAOS_KEYSTORE_PASSWORD, builds the signed AAB, then exits.
        /// </summary>
        public static void CiBuildAndroidAppBundle()
        {
            ApplyCiSigning();
            BuildAndroid(AndroidBundlePath, true);
        }

        /// <summary>CI entry point for the signed release APK.</summary>
        public static void CiBuildAndroidApk()
        {
            ApplyCiSigning();
            BuildAndroid(AndroidApkPath, false);
        }

        /// <summary>
        /// CI entry point for a debuggable QA APK signed with the release key.
        /// Used only for device save-state setup; never uploaded.
        /// </summary>
        public static void CiBuildQaApk()
        {
            ApplyCiSigning();
            bool development = EditorUserBuildSettings.development;
            bool allowDebugging = EditorUserBuildSettings.allowDebugging;
            bool connectProfiler = EditorUserBuildSettings.connectProfiler;
            try
            {
                EditorUserBuildSettings.development = true;
                EditorUserBuildSettings.allowDebugging = true;
                EditorUserBuildSettings.connectProfiler = false;
                BuildAndroid(AndroidQaApkPath, false,
                    BuildOptions.Development | BuildOptions.AllowDebugging);
            }
            finally
            {
                EditorUserBuildSettings.development = development;
                EditorUserBuildSettings.allowDebugging = allowDebugging;
                EditorUserBuildSettings.connectProfiler = connectProfiler;
            }
        }

        private static void ApplyCiSigning()
        {
            string password = Environment.GetEnvironmentVariable(KeystorePasswordVariable);
            if (string.IsNullOrEmpty(password))
            {
                throw new BuildFailedException(
                    $"Set {KeystorePasswordVariable} before running a CI build.");
            }

            PlayerSettings.Android.useCustomKeystore = true;
            PlayerSettings.Android.keystorePass = password;
            PlayerSettings.Android.keyaliasPass = password;
        }

        private static void BuildAndroid(string outputPath, bool appBundle,
            BuildOptions buildOptions = BuildOptions.None)
        {
            if (!AllowUnsignedTestBuilds && !ValidateBeforeBuild())
            {
                throw new BuildFailedException("ZooChaos release validation stopped the build.");
            }

            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            {
                throw new BuildFailedException(
                    "ZooChaos: could not switch to the Android build target. Is the module installed?");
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
                options = buildOptions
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
                throw new BuildFailedException(
                    $"ZooChaos: Android build {summary.result} with {summary.totalErrors} error(s).");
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
