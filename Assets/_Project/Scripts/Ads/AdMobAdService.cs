using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using UnityEngine;
using ZooChaos.Core;

namespace ZooChaos.Ads
{
    /// <summary>
    /// Google AdMob adapter: UMP consent first, then rewarded and interstitial
    /// ads behind <see cref="IAdService"/>. Everything fails closed: if consent,
    /// the network, or a fill is missing, the optional reward button stays hidden
    /// and gameplay continues without an ad.
    /// </summary>
    public sealed class AdMobAdService : IAdService
    {
        private readonly AdMobConfig _config;
        private readonly string _interstitialUnitId;
        private readonly string _rewardedUnitId;

        private RewardedAd _rewarded;
        private InterstitialAd _interstitial;
        private bool _loadingRewarded;
        private bool _loadingInterstitial;
        private bool _initializing;
        private bool _consentChecked;

        private Action<bool> _rewardedCallback;
        private Action _interstitialCallback;
        private bool _rewardEarned;

        public AdMobAdService(AdMobConfig config)
        {
            _config = config;

            bool debugBuild = Debug.isDebugBuild;
            bool ios = Application.platform == RuntimePlatform.IPhonePlayer;
            _interstitialUnitId = config != null
                ? config.InterstitialUnitIdFor(debugBuild, ios)
                : string.Empty;
            _rewardedUnitId = config != null
                ? config.RewardedUnitIdFor(debugBuild, ios)
                : string.Empty;
        }

        public bool IsInitialized { get; private set; }
        public bool RemoveAds { get; set; }

        public bool RewardedEnabled =>
            IsInitialized && _rewarded != null && _rewarded.CanShowAd();

        public bool InterstitialsEnabled =>
            IsInitialized && _interstitial != null && _interstitial.CanShowAd();

        public void Initialize()
        {
            if (_consentChecked || _initializing || IsInitialized)
            {
                return;
            }

            _initializing = true;

            if (string.IsNullOrEmpty(_interstitialUnitId) ||
                string.IsNullOrEmpty(_rewardedUnitId))
            {
                _initializing = false;
                _consentChecked = true;
                Debug.LogWarning("ZooChaos ads: AdMob unit IDs are missing; ads stay disabled.");
                return;
            }

            // The UMP/SDK callbacks can arrive off the Unity main thread. Make
            // sure the dispatcher exists before the first consent callback is
            // queued, then marshal every callback through it.
            EnsureMainThreadDispatcher();

            try
            {
                ConsentRequestParameters request = new ConsentRequestParameters
                {
                    // General-audience game: never tag the request as
                    // child-directed. UMP still collects regional consent.
                    TagForUnderAgeOfConsent = false
                };
                ConsentInformation.Update(request, error =>
                    ExecuteOnMainThread(() => HandleConsentUpdated(error)));
            }
            catch (Exception error)
            {
                Debug.LogWarning($"ZooChaos ads: consent update failed ({error.Message}).");
                StartSdkIfAllowed();
            }
        }

        private static void EnsureMainThreadDispatcher()
        {
            try
            {
                MobileAdsEventExecutor.Initialize();
            }
            catch (Exception error)
            {
                Debug.LogWarning(
                    $"ZooChaos ads: main-thread dispatcher unavailable ({error.Message}).");
            }
        }

        /// <summary>
        /// Runs SDK callbacks on the Unity main thread. ExecuteInUpdate delays
        /// the action by one frame, so keep time-sensitive telemetry outside it.
        /// </summary>
        private static void ExecuteOnMainThread(Action action)
        {
            if (action == null)
            {
                return;
            }

            try
            {
                if (MobileAdsEventExecutor.IsActive())
                {
                    MobileAdsEventExecutor.ExecuteInUpdate(action);
                    return;
                }
            }
            catch (Exception error)
            {
                Debug.LogWarning(
                    $"ZooChaos ads: main-thread dispatch failed ({error.Message}).");
            }

            // No dispatcher (for example a platform without the Unity plugin):
            // still run the callback rather than dropping the result.
            action();
        }

        private static void ApplyGeneralAudienceRequestConfiguration()
        {
            try
            {
                MobileAds.SetRequestConfiguration(new RequestConfiguration
                {
                    // General-audience game: leave age restriction
                    // unspecified rather than declaring a child audience.
                    AgeRestrictedTreatment = AgeRestrictedTreatment.Unspecified,
                    // Matches the Everyone / PEGI 3 listing. The AdMob console
                    // max ad content rating must be set to G as well.
                    MaxAdContentRating = MaxAdContentRating.G
                });
            }
            catch (Exception error)
            {
                Debug.LogWarning(
                    $"ZooChaos ads: request configuration failed ({error.Message}).");
            }
        }

        private void HandleConsentUpdated(FormError error)
        {
            _consentChecked = true;

            if (error != null)
            {
                Debug.LogWarning($"ZooChaos ads: consent update error ({error.Message}).");
            }

            LoadConsentFormThenStart();
        }

        private static bool CanRequestAds()
        {
            try
            {
                return ConsentInformation.CanRequestAds();
            }
            catch (Exception error)
            {
                Debug.LogWarning($"ZooChaos ads: consent status unavailable ({error.Message}).");
                return false;
            }
        }

        private void LoadConsentFormThenStart()
        {
            try
            {
                ConsentForm.LoadAndShowConsentFormIfRequired(formError =>
                    ExecuteOnMainThread(() =>
                    {
                        if (formError != null)
                        {
                            Debug.LogWarning(
                                $"ZooChaos ads: consent form error ({formError.Message}).");
                        }

                        StartSdkIfAllowed();
                    }));
            }
            catch (Exception error)
            {
                Debug.LogWarning($"ZooChaos ads: consent form failed ({error.Message}).");
                StartSdkIfAllowed();
            }
        }

        private void StartSdkIfAllowed()
        {
            if (!CanRequestAds())
            {
                _initializing = false;
                Debug.Log("ZooChaos ads: consent not granted; ads stay disabled.");
                return;
            }

            try
            {
                ApplyGeneralAudienceRequestConfiguration();
                MobileAds.Initialize(_ =>
                    ExecuteOnMainThread(() =>
                    {
                        _initializing = false;
                        IsInitialized = true;
                        LoadRewarded();
                        LoadInterstitial();
                    }));
            }
            catch (Exception error)
            {
                _initializing = false;
                Debug.LogWarning($"ZooChaos ads: SDK initialization failed ({error.Message}).");
            }
        }

        private void LoadRewarded()
        {
            if (!IsInitialized || _loadingRewarded || _rewarded != null ||
                string.IsNullOrEmpty(_rewardedUnitId))
            {
                return;
            }

            _loadingRewarded = true;
            RewardedAd.Load(_rewardedUnitId, new AdRequest(), (ad, error) =>
                ExecuteOnMainThread(() =>
                {
                    _loadingRewarded = false;
                    if (error != null || ad == null)
                    {
                        _rewarded = null;
                        return;
                    }

                    _rewarded = ad;
                    _rewarded.OnAdFullScreenContentClosed += HandleRewardedClosed;
                    _rewarded.OnAdFullScreenContentFailed += HandleRewardedFailed;
                }));
        }

        private void LoadInterstitial()
        {
            if (!IsInitialized || _loadingInterstitial || _interstitial != null ||
                string.IsNullOrEmpty(_interstitialUnitId))
            {
                return;
            }

            _loadingInterstitial = true;
            InterstitialAd.Load(_interstitialUnitId, new AdRequest(), (ad, error) =>
                ExecuteOnMainThread(() =>
                {
                    _loadingInterstitial = false;
                    if (error != null || ad == null)
                    {
                        _interstitial = null;
                        return;
                    }

                    _interstitial = ad;
                    _interstitial.OnAdFullScreenContentClosed += HandleInterstitialClosed;
                    _interstitial.OnAdFullScreenContentFailed += HandleInterstitialFailed;
                }));
        }

        public void ShowRewarded(string placement, Action<bool> completed)
        {
            if (!IsInitialized || _rewarded == null || !_rewarded.CanShowAd())
            {
                LoadRewarded();
                completed?.Invoke(false);
                return;
            }

            if (_rewardedCallback != null)
            {
                completed?.Invoke(false);
                return;
            }

            _rewardedCallback = completed;
            _rewardEarned = false;

            try
            {
                _rewarded.Show(_ => ExecuteOnMainThread(() => _rewardEarned = true));
            }
            catch (Exception error)
            {
                Debug.LogWarning($"ZooChaos ads: rewarded show failed ({error.Message}).");
                FinishRewarded(false);
            }
        }

        public void ShowInterstitial(Action completed)
        {
            if (!IsInitialized || _interstitial == null || !_interstitial.CanShowAd())
            {
                LoadInterstitial();
                completed?.Invoke();
                return;
            }

            if (_interstitialCallback != null)
            {
                return;
            }

            _interstitialCallback = completed;

            try
            {
                _interstitial.Show();
            }
            catch (Exception error)
            {
                Debug.LogWarning($"ZooChaos ads: interstitial show failed ({error.Message}).");
                FinishInterstitial();
            }
        }

        private void HandleRewardedClosed()
        {
            ExecuteOnMainThread(() => FinishRewarded(true));
        }

        private void HandleRewardedFailed(AdError error)
        {
            ExecuteOnMainThread(() =>
            {
                Debug.LogWarning($"ZooChaos ads: rewarded failed ({error?.GetMessage()}).");
                FinishRewarded(false);
            });
        }

        private void FinishRewarded(bool closed)
        {
            Action<bool> callback = _rewardedCallback;
            _rewardedCallback = null;
            bool earned = closed && _rewardEarned;
            _rewardEarned = false;

            DestroyRewarded();
            LoadRewarded();

            callback?.Invoke(earned);
        }

        private void HandleInterstitialClosed()
        {
            ExecuteOnMainThread(FinishInterstitial);
        }

        private void HandleInterstitialFailed(AdError error)
        {
            ExecuteOnMainThread(() =>
            {
                Debug.LogWarning($"ZooChaos ads: interstitial failed ({error?.GetMessage()}).");
                FinishInterstitial();
            });
        }

        private void FinishInterstitial()
        {
            Action callback = _interstitialCallback;
            _interstitialCallback = null;

            DestroyInterstitial();
            LoadInterstitial();

            callback?.Invoke();
        }

        private void DestroyRewarded()
        {
            if (_rewarded == null)
            {
                return;
            }

            _rewarded.OnAdFullScreenContentClosed -= HandleRewardedClosed;
            _rewarded.OnAdFullScreenContentFailed -= HandleRewardedFailed;
            _rewarded.Destroy();
            _rewarded = null;
        }

        private void DestroyInterstitial()
        {
            if (_interstitial == null)
            {
                return;
            }

            _interstitial.OnAdFullScreenContentClosed -= HandleInterstitialClosed;
            _interstitial.OnAdFullScreenContentFailed -= HandleInterstitialFailed;
            _interstitial.Destroy();
            _interstitial = null;
        }
    }
}
