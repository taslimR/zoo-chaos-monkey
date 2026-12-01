using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using ZooChaos.Core;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the store-facing identity: a bumped version code, an explicit
    /// Play-compatible target API, matching product metadata, and complete
    /// launcher icons. These checks fail before an upload, not after.
    /// </summary>
    public sealed class ReleaseReadinessTests
    {
        [Test]
        public void ReleaseIdentityIsValidForGooglePlay()
        {
            StringAssert.IsMatch(@"^\d+\.\d+\.\d+$", ReleaseInfo.Version);
            Assert.GreaterOrEqual(ReleaseInfo.AndroidVersionCode, 2,
                "The first store build used version code 1; every upload needs a higher code.");
            Assert.GreaterOrEqual(ReleaseInfo.AndroidTargetSdk, 36,
                "Google Play requires Android 16 (API 36) for updates in 2026.");
            Assert.GreaterOrEqual(ReleaseInfo.AndroidMinSdk, 26);
            Assert.AreEqual("com.zoochaos.monkeyprank", ReleaseInfo.AndroidPackageName);
            Assert.IsNotEmpty(ReleaseInfo.ProductName);
        }

        [Test]
        public void ProjectSettingsMatchReleaseIdentity()
        {
            Assert.AreEqual(ReleaseInfo.CompanyName, PlayerSettings.companyName);
            Assert.AreEqual(ReleaseInfo.ProductName, PlayerSettings.productName);
            Assert.AreEqual(ReleaseInfo.Version, PlayerSettings.bundleVersion);
            Assert.GreaterOrEqual(PlayerSettings.Android.bundleVersionCode, ReleaseInfo.AndroidVersionCode);
            Assert.AreEqual((AndroidSdkVersions)ReleaseInfo.AndroidTargetSdk,
                PlayerSettings.Android.targetSdkVersion);
            Assert.GreaterOrEqual((int)PlayerSettings.Android.minSdkVersion, ReleaseInfo.AndroidMinSdk);
            Assert.AreEqual(AndroidPreferredInstallLocation.Auto,
                PlayerSettings.Android.preferredInstallLocation);
        }

        [Test]
        public void AndroidLauncherIconsAreComplete()
        {
            AssertIcons(FindKind("Legacy"), 1);
            AssertIcons(FindKind("Round"), 1);
            AssertIcons(FindKind("Adaptive"), 2);
        }

        private static void AssertIcons(PlatformIconKind kind, int layers)
        {
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, kind);
            Assert.IsNotEmpty(icons, $"No {kind} icon slots were found.");
            foreach (PlatformIcon icon in icons)
            {
                Assert.AreEqual(layers, icon.layerCount, $"{kind} {icon.width}x{icon.height} is incomplete.");
                for (int layer = 0; layer < layers; layer++)
                {
                    Assert.IsNotNull(icon.GetTexture(layer),
                        $"{kind} {icon.width}x{icon.height} layer {layer} is empty.");
                }
            }
        }

        private static PlatformIconKind FindKind(string prefix)
        {
            foreach (PlatformIconKind kind in
                     PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android))
            {
                if (kind.ToString().StartsWith(prefix, System.StringComparison.Ordinal))
                {
                    return kind;
                }
            }

            Assert.Fail($"Android icon kind '{prefix}' was not found.");
            return default;
        }
    }
}
