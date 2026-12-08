using UnityEngine;

namespace ZooChaos.Ads
{
    /// <summary>
    /// AdMob app and ad-unit identifiers. The asset lives in
    /// Resources/ZooChaos/AdMobConfig so builds pick it up without a scene
    /// reference; development builds resolve Google's test units instead.
    /// </summary>
    [CreateAssetMenu(fileName = "AdMobConfig", menuName = "Monkey Prank/AdMob Config")]
    public sealed class AdMobConfig : ScriptableObject
    {
        // Google's always-safe test identifiers, used by every debug build.
        public const string TestAndroidAppId = "ca-app-pub-3940256099942544~3347511713";
        public const string TestAndroidInterstitialUnitId = "ca-app-pub-3940256099942544/1033173712";
        public const string TestAndroidRewardedUnitId = "ca-app-pub-3940256099942544/5224354917";
        public const string TestIosAppId = "ca-app-pub-3940256099942544~1458002511";
        public const string TestIosInterstitialUnitId = "ca-app-pub-3940256099942544/4411468910";
        public const string TestIosRewardedUnitId = "ca-app-pub-3940256099942544/1712485313";

        [Header("Android")]
        public string androidAppId = "";
        public string androidInterstitialUnitId = "";
        public string androidRewardedUnitId = "";

        [Header("iOS")]
        public string iosAppId = "";
        public string iosInterstitialUnitId = "";
        public string iosRewardedUnitId = "";

        [Header("Builds")]
        [Tooltip("Development builds use Google's test ad units instead of the production units above.")]
        public bool useTestAdsInDebugBuilds = true;

        /// <summary>
        /// Loads the committed config, preferring an untracked local copy so
        /// production IDs can be used for a release build without committing
        /// them. The committed asset keeps every ID empty.
        /// </summary>
        public static AdMobConfig Load()
        {
            AdMobConfig local = Resources.Load<AdMobConfig>("ZooChaos/AdMobConfigLocal");
            if (local != null)
            {
                return local;
            }

            AdMobConfig config = Resources.Load<AdMobConfig>("ZooChaos/AdMobConfig");
            return config != null ? config : CreateInstance<AdMobConfig>();
        }

        /// <summary>
        /// True when the effective IDs for this build/platform are present.
        /// Debug builds resolve Google's test units even with an empty asset;
        /// release builds need production IDs in the local override.
        /// </summary>
        public bool HasUsableUnits(bool ios, bool debugBuild)
        {
            return !string.IsNullOrEmpty(InterstitialUnitIdFor(debugBuild, ios)) &&
                   !string.IsNullOrEmpty(RewardedUnitIdFor(debugBuild, ios));
        }

        /// <summary>Production-only check used by tests and release validation.</summary>
        public bool HasConfiguredUnits(bool ios)
        {
            return !string.IsNullOrEmpty(InterstitialUnitIdFor(false, ios)) &&
                   !string.IsNullOrEmpty(RewardedUnitIdFor(false, ios));
        }

        public string AppIdFor(bool debugBuild, bool ios)
        {
            if (useTestAdsInDebugBuilds && debugBuild)
            {
                return ios ? TestIosAppId : TestAndroidAppId;
            }

            return ios ? iosAppId : androidAppId;
        }

        public string InterstitialUnitIdFor(bool debugBuild, bool ios)
        {
            if (useTestAdsInDebugBuilds && debugBuild)
            {
                return ios ? TestIosInterstitialUnitId : TestAndroidInterstitialUnitId;
            }

            return ios ? iosInterstitialUnitId : androidInterstitialUnitId;
        }

        public string RewardedUnitIdFor(bool debugBuild, bool ios)
        {
            if (useTestAdsInDebugBuilds && debugBuild)
            {
                return ios ? TestIosRewardedUnitId : TestAndroidRewardedUnitId;
            }

            return ios ? iosRewardedUnitId : androidRewardedUnitId;
        }
    }
}
