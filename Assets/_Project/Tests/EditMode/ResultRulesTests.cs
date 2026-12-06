using NUnit.Framework;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the rewarded double-coin gate: ready ads, no Remove Ads, a coin
    /// reward to double, and at most one claim per completed run.
    /// </summary>
    public sealed class ResultRulesTests
    {
        [Test]
        public void OffersDoubleCoinsOnlyWhenAdsAreReadyAndNotRemoved()
        {
            ResultRules rules = new ResultRules();

            Assert.IsTrue(rules.CanOfferDoubleCoins(true, false, 120));
            Assert.IsFalse(rules.CanOfferDoubleCoins(false, false, 120));
            Assert.IsFalse(rules.CanOfferDoubleCoins(true, true, 120));
            Assert.IsFalse(rules.CanOfferDoubleCoins(true, false, 0));
        }

        [Test]
        public void ClaimsTheConfiguredRewardOncePerWin()
        {
            ResultRules rules = new ResultRules();

            Assert.IsTrue(rules.TryClaimDoubleCoins(true, false, 120, 60, out int first));
            Assert.AreEqual(60, first);
            Assert.IsTrue(rules.DoubleCoinsClaimed);

            Assert.IsFalse(rules.TryClaimDoubleCoins(true, false, 120, 60, out int second));
            Assert.AreEqual(0, second);
            Assert.IsFalse(rules.CanOfferDoubleCoins(true, false, 120));
        }

        [Test]
        public void ResetForWinAllowsTheNextRunToClaim()
        {
            ResultRules rules = new ResultRules();
            Assert.IsTrue(rules.TryClaimDoubleCoins(true, false, 80, 60, out _));

            rules.ResetForWin();

            Assert.IsFalse(rules.DoubleCoinsClaimed);
            Assert.IsTrue(rules.CanOfferDoubleCoins(true, false, 80));
        }

        [Test]
        public void ZeroConfiguredRewardDoesNotConsumeTheClaim()
        {
            ResultRules rules = new ResultRules();

            Assert.IsFalse(rules.TryClaimDoubleCoins(true, false, 80, 0, out int reward));
            Assert.AreEqual(0, reward);
            Assert.IsFalse(rules.DoubleCoinsClaimed);
        }
    }
}
