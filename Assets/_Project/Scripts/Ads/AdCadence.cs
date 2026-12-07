using System;

namespace ZooChaos.Ads
{
    /// <summary>
    /// Pure interstitial pacing rules: only between levels, every third
    /// completed level, and never more often than the cooldown. No first-level
    /// interruption and no retry ads.
    /// </summary>
    public sealed class AdCadence
    {
        public const int LevelsPerAd = 3;
        public static readonly TimeSpan Cooldown = TimeSpan.FromSeconds(180);

        private int _completedLevels;
        private DateTime? _lastShownUtc;

        public int CompletedLevels => _completedLevels;

        public void RegisterCompletedLevel()
        {
            _completedLevels++;
        }

        public bool ShouldShow(bool removeAds, bool adReady, DateTime nowUtc)
        {
            if (removeAds || !adReady)
            {
                return false;
            }

            if (_completedLevels < LevelsPerAd || _completedLevels % LevelsPerAd != 0)
            {
                return false;
            }

            return !_lastShownUtc.HasValue || nowUtc - _lastShownUtc.Value >= Cooldown;
        }

        public void MarkShown(DateTime nowUtc)
        {
            _lastShownUtc = nowUtc;
        }

        public void Reset()
        {
            _completedLevels = 0;
            _lastShownUtc = null;
        }
    }
}
