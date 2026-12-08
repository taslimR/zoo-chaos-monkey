using ZooChaos.Ads;

namespace ZooChaos.UI
{
    /// <summary>
    /// Win-card facade over <see cref="RewardRules"/>. Kept as the UI-facing
    /// name so the HUD does not need to know where ad rules live.
    /// </summary>
    public sealed class ResultRules
    {
        private readonly RewardRules _reward = new RewardRules();

        /// <summary>True after this run has already claimed the bonus.</summary>
        public bool DoubleCoinsClaimed => _reward.Claimed;

        /// <summary>Starts a fresh run. Called every time the win card opens.</summary>
        public void ResetForWin()
        {
            _reward.ResetForWin();
        }

        /// <summary>
        /// Ads must be ready and the player must not own Remove Ads. A zero-coin
        /// run has nothing to double, so the button stays hidden.
        /// </summary>
        public bool CanOfferDoubleCoins(bool adsReady, bool removeAds, int baseCoins)
        {
            return _reward.CanOffer(adsReady, removeAds, baseCoins);
        }

        /// <summary>
        /// Claims the one-time bonus after a rewarded ad completed. Returns false
        /// without changing state when the run is not eligible or already claimed.
        /// </summary>
        public bool TryClaimDoubleCoins(
            bool adsReady,
            bool removeAds,
            int baseCoins,
            int rewardCoins,
            out int reward)
        {
            return _reward.TryClaim(
                true,
                adsReady,
                removeAds,
                baseCoins,
                rewardCoins,
                out reward);
        }
    }
}
