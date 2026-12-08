using System;
using ZooChaos.Core;

namespace ZooChaos.Ads
{
    /// <summary>
    /// Pure rules for the optional rewarded "DOUBLE COINS" offer on the win
    /// card. One instance represents one completed run, so the bonus can be
    /// claimed at most once per win, only after the SDK reports a reward, and
    /// only when ads are ready and Remove Ads is not owned.
    /// </summary>
    public sealed class RewardRules
    {
        /// <summary>True after this run has already claimed the bonus.</summary>
        public bool Claimed { get; private set; }

        /// <summary>Starts a fresh run. Called every time the win card opens.</summary>
        public void ResetForWin()
        {
            Claimed = false;
        }

        /// <summary>
        /// Ads must be ready, Remove Ads must not be owned, and a zero-coin run
        /// has nothing to double, so the offer stays hidden in those cases.
        /// </summary>
        public bool CanOffer(bool adsReady, bool removeAds, int baseCoins)
        {
            return !Claimed && adsReady && !removeAds && baseCoins > 0;
        }

        /// <summary>
        /// Claims the one-time bonus. Passing <paramref name="adRewarded"/> false
        /// (early close, load failure, or no fill) leaves the claim unused and
        /// returns zero.
        /// </summary>
        public bool TryClaim(
            bool adRewarded,
            bool adsReady,
            bool removeAds,
            int baseCoins,
            int rewardCoins,
            out int reward)
        {
            reward = 0;
            if (!adRewarded || !CanOffer(adsReady, removeAds, baseCoins))
            {
                return false;
            }

            int amount = Math.Max(0, rewardCoins);
            if (amount <= 0)
            {
                return false;
            }

            Claimed = true;
            reward = amount;
            return true;
        }

        /// <summary>Convenience overload that reads the amount from the game config.</summary>
        public bool TryClaim(
            bool adRewarded,
            bool adsReady,
            bool removeAds,
            int baseCoins,
            GameConfig config,
            out int reward)
        {
            return TryClaim(
                adRewarded,
                adsReady,
                removeAds,
                baseCoins,
                AmountFrom(config),
                out reward);
        }

        /// <summary>The configured reward, clamped so a bad asset cannot subtract coins.</summary>
        public static int AmountFrom(GameConfig config)
        {
            return config != null ? Math.Max(0, config.rewardedAdCoins) : 0;
        }
    }
}
