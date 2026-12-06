using System;
using ZooChaos.SaveSystem;

namespace ZooChaos.Core
{
    /// <summary>Rewarded and interstitial ads. Real SDK adapters live in ZooChaos.Ads.</summary>
    public interface IAdService
    {
        bool IsInitialized { get; }
        bool RemoveAds { get; set; }

        /// <summary>
        /// True only when a real rewarded adapter is available. The offline stub
        /// reports false so optional reward buttons stay hidden.
        /// </summary>
        bool RewardedEnabled { get; }

        /// <summary>
        /// True only when this adapter will actually serve between-level
        /// interstitials. The offline stub reports false so the pause panel
        /// hides its transparency line.
        /// </summary>
        bool InterstitialsEnabled { get; }

        void Initialize();
        void ShowRewarded(string placement, Action<bool> completed);
        void ShowInterstitial(Action completed);
    }

    /// <summary>Persistence boundary so tests and platform adapters can replace JSON storage.</summary>
    public interface ISaveService
    {
        SaveData Data { get; }
        void Load();
        void Save();
        void Reset();
    }

    /// <summary>Store billing boundary. Stub implementation succeeds locally.</summary>
    public interface IPurchaseService
    {
        bool IsAvailable { get; }
        bool IsOwned(string productId);
        void Purchase(string productId, Action<bool> completed);
    }

    /// <summary>Analytics boundary. Debug implementation logs and never blocks gameplay.</summary>
    public interface IAnalyticsService
    {
        void Track(string eventName);
        void Track(string eventName, string key, string value);
        void SetUserProperty(string key, string value);
    }
}
