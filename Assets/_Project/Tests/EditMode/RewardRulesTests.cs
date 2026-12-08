using NUnit.Framework;
using ZooChaos.Ads;
using ZooChaos.Core;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the rewarded double-coin gate: ready ads, no Remove Ads, a coin
    /// reward to double, an earned reward, and at most one claim per win.
    /// </summary>
    public sealed class RewardRulesTests
    {
        [Test]
        public void OffersTheBonusOnlyWhenAdsAreReadyAndNotRemoved()
        {
            RewardRules rules = new RewardRules();

            Assert.IsTrue(rules.CanOffer(true, false, 120));
            Assert.IsFalse(rules.CanOffer(false, false, 120));
            Assert.IsFalse(rules.CanOffer(true, true, 120));
            Assert.IsFalse(rules.CanOffer(true, false, 0));
        }

        [Test]
        public void ClaimsOncePerWin()
        {
            RewardRules rules = new RewardRules();

            Assert.IsTrue(
                rules.TryClaim(true, true, false, 120, 60, out int first));
            Assert.AreEqual(60, first);
            Assert.IsTrue(rules.Claimed);

            Assert.IsFalse(
                rules.TryClaim(true, true, false, 120, 60, out int second));
            Assert.AreEqual(0, second);
            Assert.IsFalse(rules.CanOffer(true, false, 120));
        }

        [Test]
        public void NoRewardWhenTheAdFailsOrClosesEarly()
        {
            RewardRules rules = new RewardRules();

            Assert.IsFalse(
                rules.TryClaim(false, true, false, 120, 60, out int reward));
            Assert.AreEqual(0, reward);
            Assert.IsFalse(rules.Claimed,
                "A failed ad consumed the one claim for this run.");
            Assert.IsTrue(rules.CanOffer(true, false, 120),
                "The player should still be able to retry the optional ad.");
        }

        [Test]
        public void ResetForWinAllowsTheNextRunToClaim()
        {
            RewardRules rules = new RewardRules();
            Assert.IsTrue(rules.TryClaim(true, true, false, 80, 60, out _));

            rules.ResetForWin();

            Assert.IsFalse(rules.Claimed);
            Assert.IsTrue(rules.CanOffer(true, false, 80));
        }

        [Test]
        public void RewardAmountComesFromTheGameConfig()
        {
            GameConfig config = GameConfig.CreateDefault();
            config.rewardedAdCoins = 75;
            RewardRules rules = new RewardRules();

            Assert.AreEqual(75, RewardRules.AmountFrom(config));
            Assert.IsTrue(
                rules.TryClaim(true, true, false, 120, config, out int reward));
            Assert.AreEqual(75, reward);

            config.rewardedAdCoins = -10;
            Assert.AreEqual(0, RewardRules.AmountFrom(config),
                "A negative configured reward must clamp to zero.");
            Assert.AreEqual(0, RewardRules.AmountFrom(null));
        }

        [Test]
        public void ZeroConfiguredRewardDoesNotConsumeTheClaim()
        {
            RewardRules rules = new RewardRules();

            Assert.IsFalse(
                rules.TryClaim(true, true, false, 80, 0, out int reward));
            Assert.AreEqual(0, reward);
            Assert.IsFalse(rules.Claimed);
        }
    }
}
