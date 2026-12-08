using NUnit.Framework;
using UnityEngine;
using ZooChaos.Ads;

namespace ZooChaos.Tests.EditMode
{
    public sealed class AdMobConfigTests
    {
        [Test]
        public void DebugBuildsResolveGoogleTestUnits()
        {
            AdMobConfig config = ScriptableObject.CreateInstance<AdMobConfig>();
            config.androidInterstitialUnitId = "production/interstitial";
            config.androidRewardedUnitId = "production/rewarded";

            Assert.AreEqual(AdMobConfig.TestAndroidInterstitialUnitId,
                config.InterstitialUnitIdFor(true, false));
            Assert.AreEqual(AdMobConfig.TestAndroidRewardedUnitId,
                config.RewardedUnitIdFor(true, false));
        }

        [Test]
        public void ReleaseBuildsResolveTheConfiguredProductionUnits()
        {
            AdMobConfig config = ScriptableObject.CreateInstance<AdMobConfig>();
            config.androidInterstitialUnitId = "production/interstitial";
            config.androidRewardedUnitId = "production/rewarded";
            config.useTestAdsInDebugBuilds = true;

            Assert.AreEqual("production/interstitial",
                config.InterstitialUnitIdFor(false, false));
            Assert.AreEqual("production/rewarded",
                config.RewardedUnitIdFor(false, false));
        }

        [Test]
        public void MissingUnitsKeepAdsDisabled()
        {
            AdMobConfig config = ScriptableObject.CreateInstance<AdMobConfig>();

            Assert.IsFalse(config.HasConfiguredUnits(false));
            Assert.IsFalse(config.HasConfiguredUnits(true));
        }

        [Test]
        public void DebugBuildsFallBackToTestUnitsWithAnEmptyConfig()
        {
            AdMobConfig config = ScriptableObject.CreateInstance<AdMobConfig>();

            Assert.IsTrue(config.HasUsableUnits(false, true),
                "A debug build should still run Google's test units.");
            Assert.IsFalse(config.HasUsableUnits(false, false),
                "A release build with empty IDs must fail closed to the stub.");
        }

        [Test]
        public void PlatformSelectionUsesTheMatchingUnits()
        {
            AdMobConfig config = ScriptableObject.CreateInstance<AdMobConfig>();
            config.androidInterstitialUnitId = "android/interstitial";
            config.androidRewardedUnitId = "android/rewarded";
            config.iosInterstitialUnitId = "ios/interstitial";
            config.iosRewardedUnitId = "ios/rewarded";

            Assert.AreEqual("android/interstitial",
                config.InterstitialUnitIdFor(false, false));
            Assert.AreEqual("ios/interstitial",
                config.InterstitialUnitIdFor(false, true));
        }
    }
}
