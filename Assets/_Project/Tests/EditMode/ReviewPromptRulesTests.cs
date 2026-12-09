using NUnit.Framework;
using ZooChaos.Core;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// The review prompt is intentionally narrow: one three-star level-3 win,
    /// once per profile, never in Daily Challenge, with no reward attached.
    /// </summary>
    public sealed class ReviewPromptRulesTests
    {
        [Test]
        public void OffersOnlyAfterThreeStarLevelThree()
        {
            Assert.IsTrue(ReviewPromptRules.ShouldOffer(2, 3, false, false));
        }

        [Test]
        public void RejectsLowerStarResults()
        {
            Assert.IsFalse(ReviewPromptRules.ShouldOffer(2, 2, false, false));
            Assert.IsFalse(ReviewPromptRules.ShouldOffer(2, 1, false, false));
        }

        [Test]
        public void RejectsOtherLevels()
        {
            Assert.IsFalse(ReviewPromptRules.ShouldOffer(0, 3, false, false));
            Assert.IsFalse(ReviewPromptRules.ShouldOffer(3, 3, false, false));
        }

        [Test]
        public void ShowsAtMostOncePerProfile()
        {
            Assert.IsFalse(ReviewPromptRules.ShouldOffer(2, 3, true, false));
        }

        [Test]
        public void NeverOffersDuringDailyChallenge()
        {
            Assert.IsFalse(ReviewPromptRules.ShouldOffer(2, 3, false, true));
        }

        [Test]
        public void StoreUrlTargetsTheReleasePackage()
        {
            StringAssert.Contains("com.zoochaos.monkeyprank", ReviewPromptRules.StoreUrl);
            StringAssert.StartsWith("https://play.google.com/", ReviewPromptRules.StoreUrl);
        }
    }
}
