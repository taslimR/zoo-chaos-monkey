using System;

namespace ZooChaos.UI
{
    /// <summary>
    /// Pure rules for the optional rewarded "DOUBLE COINS" button on the win
    /// card. One instance represents one completed run, so the reward can be
    /// claimed at most once per win.
    /// </summary>
    public sealed class ResultRules
    {
        /// <summary>True after this run has already claimed the bonus.</summary>
        public bool DoubleCoinsClaimed { get; private set; }

        /// <summary>Starts a fresh run. Called every time the win card opens.</summary>
        public void ResetForWin()
        {
            DoubleCoinsClaimed = false;
        }

        /// <summary>
        /// Ads must be ready and the player must not own Remove Ads. A zero-coin
        /// run has nothing to double, so the button stays hidden.
        /// </summary>
        public bool CanOfferDoubleCoins(bool adsReady, bool removeAds, int baseCoins)
        {
            return !DoubleCoinsClaimed && adsReady && !removeAds && baseCoins > 0;
        }

        /// <summary>
        /// Claims the one-time bonus. Returns false without changing state when
        /// the run is not eligible or already claimed.
        /// </summary>
        public bool TryClaimDoubleCoins(
            bool adsReady,
            bool removeAds,
            int baseCoins,
            int rewardCoins,
            out int reward)
        {
            reward = 0;
            if (!CanOfferDoubleCoins(adsReady, removeAds, baseCoins))
            {
                return false;
            }

            int amount = Math.Max(0, rewardCoins);
            if (amount <= 0)
            {
                return false;
            }

            DoubleCoinsClaimed = true;
            reward = amount;
            return true;
        }
    }
}
