using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Core
{
    /// <summary>
    /// Development ad adapter. It never contacts a network; the real AdMob or
    /// LevelPlay adapter can replace it without touching gameplay code.
    /// </summary>
    public sealed class StubAdService : IAdService
    {
        public bool IsInitialized { get; private set; }
        public bool RemoveAds { get; set; }

        /// <summary>The offline stub never serves rewarded ads.</summary>
        public bool RewardedEnabled => false;

        /// <summary>The offline stub never serves interstitials.</summary>
        public bool InterstitialsEnabled => false;

        public void Initialize()
        {
            IsInitialized = true;
        }

        public void ShowRewarded(string placement, Action<bool> completed)
        {
            // Offline/no-fill path: the optional reward button is hidden from
            // the HUD, and a direct call still grants nothing.
            Debug.Log($"ZooChaos ads: rewarded stub has no fill for '{placement}'.");
            completed?.Invoke(false);
        }

        public void ShowInterstitial(Action completed)
        {
            Debug.Log("ZooChaos ads: interstitial stub completed.");
            completed?.Invoke();
        }
    }

    /// <summary>Local purchase stub used until a store adapter is selected.</summary>
    public sealed class StubPurchaseService : IPurchaseService
    {
        private readonly HashSet<string> _owned = new HashSet<string>();

        public bool IsAvailable => true;

        public bool IsOwned(string productId)
        {
            return _owned.Contains(productId);
        }

        public void Purchase(string productId, Action<bool> completed)
        {
            _owned.Add(productId);
            Debug.Log($"ZooChaos purchases: stub purchase '{productId}' succeeded.");
            completed?.Invoke(true);
        }
    }

    /// <summary>Analytics stub that stays quiet in release builds.</summary>
    public sealed class DebugAnalyticsService : IAnalyticsService
    {
        private readonly bool _verbose;

        public DebugAnalyticsService(bool verbose)
        {
            _verbose = verbose;
        }

        public void Track(string eventName)
        {
            if (_verbose)
            {
                Debug.Log($"ZooChaos analytics: {eventName}");
            }
        }

        public void Track(string eventName, string key, string value)
        {
            if (_verbose)
            {
                Debug.Log($"ZooChaos analytics: {eventName} {key}={value}");
            }
        }

        public void SetUserProperty(string key, string value)
        {
            if (_verbose)
            {
                Debug.Log($"ZooChaos analytics property: {key}={value}");
            }
        }
    }
}
