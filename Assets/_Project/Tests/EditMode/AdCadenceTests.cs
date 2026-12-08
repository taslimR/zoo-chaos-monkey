using System;
using NUnit.Framework;
using ZooChaos.Ads;

namespace ZooChaos.Tests.EditMode
{
    public sealed class AdCadenceTests
    {
        private static readonly DateTime Start =
            new DateTime(2026, 12, 7, 12, 0, 0, DateTimeKind.Utc);

        [Test]
        public void NoInterstitialBeforeThreeCompletedLevels()
        {
            AdCadence cadence = new AdCadence();

            Assert.IsFalse(cadence.ShouldShow(false, true, Start),
                "A fresh session offered an interstitial before any level.");

            for (int i = 0; i < AdCadence.LevelsPerAd - 1; i++)
            {
                cadence.RegisterCompletedLevel();
                Assert.IsFalse(cadence.ShouldShow(false, true, Start),
                    "An interstitial was offered before the minimum level count.");
            }
        }

        [Test]
        public void RetriedLevelsDoNotAdvanceTheInterstitialCadence()
        {
            AdCadence cadence = new AdCadence();
            cadence.RegisterCompletedLevel();
            cadence.RegisterCompletedLevel();

            // A failed level is retried without RegisterCompletedLevel; polling
            // the cadence on every retry must not unlock an ad.
            for (int i = 0; i < 5; i++)
            {
                Assert.IsFalse(cadence.ShouldShow(false, true, Start),
                    "A retried level unlocked an interstitial.");
            }

            cadence.RegisterCompletedLevel();
            Assert.IsTrue(cadence.ShouldShow(false, true, Start),
                "The third completed level should offer the interstitial.");
        }

        [Test]
        public void OffersAnInterstitialOnEveryThirdCompletedLevel()
        {
            AdCadence cadence = new AdCadence();

            for (int i = 0; i < AdCadence.LevelsPerAd; i++)
            {
                cadence.RegisterCompletedLevel();
            }

            Assert.IsTrue(cadence.ShouldShow(false, true, Start),
                "The third completed level did not offer an interstitial.");

            cadence.MarkShown(Start);
            cadence.RegisterCompletedLevel();
            cadence.RegisterCompletedLevel();
            Assert.IsFalse(cadence.ShouldShow(false, true, Start.AddHours(1)),
                "The cadence offered an ad between the third and sixth levels.");

            cadence.RegisterCompletedLevel();
            Assert.IsTrue(cadence.ShouldShow(false, true, Start.AddHours(1)),
                "The sixth completed level did not offer an interstitial.");
        }

        [Test]
        public void CooldownBlocksAnEarlyRepeat()
        {
            AdCadence cadence = new AdCadence();
            for (int i = 0; i < AdCadence.LevelsPerAd; i++)
            {
                cadence.RegisterCompletedLevel();
            }

            cadence.MarkShown(Start);
            for (int i = 0; i < AdCadence.LevelsPerAd; i++)
            {
                cadence.RegisterCompletedLevel();
            }

            Assert.IsFalse(
                cadence.ShouldShow(false, true, Start + TimeSpan.FromSeconds(179)),
                "An interstitial ignored the cooldown.");
            Assert.IsTrue(
                cadence.ShouldShow(false, true, Start + TimeSpan.FromSeconds(180)),
                "An interstitial did not become available after the cooldown.");
        }

        [Test]
        public void RemoveAdsAndUnreadyAdsDisableInterstitials()
        {
            AdCadence cadence = new AdCadence();
            for (int i = 0; i < AdCadence.LevelsPerAd; i++)
            {
                cadence.RegisterCompletedLevel();
            }

            Assert.IsFalse(cadence.ShouldShow(true, true, Start),
                "Remove Ads still offered an interstitial.");
            Assert.IsFalse(cadence.ShouldShow(false, false, Start),
                "An unready ad still counted as showable.");
        }

        [Test]
        public void ResetClearsLevelsAndCooldown()
        {
            AdCadence cadence = new AdCadence();
            for (int i = 0; i < AdCadence.LevelsPerAd; i++)
            {
                cadence.RegisterCompletedLevel();
            }

            cadence.MarkShown(Start);
            cadence.Reset();

            Assert.AreEqual(0, cadence.CompletedLevels);
            Assert.IsFalse(cadence.ShouldShow(false, true, Start),
                "Reset kept the previous cadence state.");
        }
    }
}
