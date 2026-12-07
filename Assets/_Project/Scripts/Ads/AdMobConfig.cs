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

        public static AdMobConfig Load()
        {
            AdMobConfig config = Resources.Load<AdMobConfig>("ZooChaos/AdMobConfig");
            return config != null ? config : CreateInstance<AdMobConfig>();
        }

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
