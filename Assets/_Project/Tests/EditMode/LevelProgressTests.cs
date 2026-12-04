using NUnit.Framework;
using ZooChaos.Levels;

namespace ZooChaos.Tests.EditMode
{
    public sealed class LevelProgressTests
    {
        [Test]
        public void ThreeStarsRequireFlawlessRun()
        {
            Assert.AreEqual(3, LevelProgress.CalculateStars(300, 150, 250, false));
            Assert.AreEqual(2, LevelProgress.CalculateStars(300, 150, 250, true));
        }

        [Test]
        public void BelowTwoStarThresholdGivesOneStar()
        {
            Assert.AreEqual(1, LevelProgress.CalculateStars(20, 150, 250, false));
        }

        [Test]
        public void UnlockRulesAllowFirstLevelAlways()
        {
            Assert.IsTrue(LevelProgress.IsUnlocked(1, 0));
            Assert.IsFalse(LevelProgress.IsUnlocked(1, 1));
            Assert.IsTrue(LevelProgress.IsUnlocked(3, 2));
            Assert.IsFalse(LevelProgress.IsUnlocked(3, 3));
        }

        [Test]
        public void TotalStarsClampsEachEntryToThree()
        {
            // 9 clamps to 3 and -2 clamps to 0, so 3 + 2 + 0 + 3 + 0 = 8.
            Assert.AreEqual(8, LevelProgress.TotalStars(new[] { 3, 2, 0, 9, -2 }));
            Assert.AreEqual(0, LevelProgress.TotalStars(null));
        }

        [Test]
        public void MaxStarsCountsThreePerLevel()
        {
            Assert.AreEqual(36, LevelProgress.MaxStars(12));
            Assert.AreEqual(0, LevelProgress.MaxStars(-4));
        }

        [Test]
        public void NextLevelIndexStopsAtEnd()
        {
            Assert.AreEqual(1, LevelProgress.NextLevelIndex(0, 3));
            Assert.AreEqual(-1, LevelProgress.NextLevelIndex(2, 3));
        }

        [Test]
        public void PlayerLevelAndProgressFollowExperience()
        {
            Assert.AreEqual(1, LevelProgress.PlayerLevel(0));
            Assert.AreEqual(2, LevelProgress.PlayerLevel(500));
            Assert.AreEqual(3, LevelProgress.PlayerLevel(1000));
            Assert.AreEqual(0.5f, LevelProgress.PlayerLevelProgress(250), 0.0001f);
        }

        [Test]
        public void TotalGoldenBananasCountsCollectedFlagsOnly()
        {
            bool[] bananas = { true, false, true, true };

            Assert.AreEqual(3, LevelProgress.TotalGoldenBananas(bananas));
            Assert.AreEqual(2, LevelProgress.TotalGoldenBananas(bananas, 3));
            Assert.AreEqual(0, LevelProgress.TotalGoldenBananas(null));
            Assert.AreEqual(0, LevelProgress.TotalGoldenBananas(new[] { false, false }));
        }

        [Test]
        public void StarRuleTextNamesBothThresholdsAndTheFlawlessCondition()
        {
            Assert.AreEqual(
                "2 stars: chaos 140 - 3 stars: chaos 190 and never caught",
                LevelProgress.StarRuleText(140, 190));
        }

        [Test]
        public void BreakdownBelowTwoStarsExplainsTheGap()
        {
            LevelProgress.StarBreakdown breakdown =
                LevelProgress.BuildStarBreakdown(120, 140, 190, false);

            Assert.IsTrue(breakdown.Star1);
            Assert.IsFalse(breakdown.Star2);
            Assert.IsFalse(breakdown.Star3);
            StringAssert.Contains("(120/140)", breakdown.SecondLine);
            StringAssert.Contains("(120/190)", breakdown.ThirdLine);
            Assert.AreEqual("Next: +20 chaos for 2 stars.", breakdown.NextTip);
        }

        [Test]
        public void BreakdownAtTwoStarsWithCatchExplainsTheFlawlessGate()
        {
            LevelProgress.StarBreakdown breakdown =
                LevelProgress.BuildStarBreakdown(170, 140, 190, true);

            Assert.IsTrue(breakdown.Star2);
            Assert.IsFalse(breakdown.Star3);
            StringAssert.Contains("needs 0 catches", breakdown.ThirdLine);
            Assert.AreEqual("Next: 3 stars needs a catch-free run.", breakdown.NextTip);
        }

        [Test]
        public void BreakdownAtThreeStarsIsPerfect()
        {
            LevelProgress.StarBreakdown breakdown =
                LevelProgress.BuildStarBreakdown(220, 140, 190, false);

            Assert.IsTrue(breakdown.Star1);
            Assert.IsTrue(breakdown.Star2);
            Assert.IsTrue(breakdown.Star3);
            StringAssert.Contains("OK", breakdown.SecondLine);
            StringAssert.Contains("no catch", breakdown.ThirdLine);
            Assert.AreEqual("Perfect star run.", breakdown.NextTip);
        }

        [Test]
        public void MasteryRequiresThreeStarsAndTheBanana()
        {
            Assert.IsTrue(LevelProgress.IsMastered(3, true));
            Assert.IsFalse(LevelProgress.IsMastered(3, false));
            Assert.IsFalse(LevelProgress.IsMastered(2, true));
            Assert.IsTrue(LevelProgress.IsMastered(9, true));
        }

        [Test]
        public void TotalMasteredIsNullSafeAndHonoursTheLevelCount()
        {
            int[] stars = { 3, 3, 2, 3, 3 };
            bool[] bananas = { true, false, true, true, true };

            Assert.AreEqual(3, LevelProgress.TotalMastered(stars, bananas));
            Assert.AreEqual(1, LevelProgress.TotalMastered(stars, bananas, 3));
            Assert.AreEqual(0, LevelProgress.TotalMastered(null, bananas));
            Assert.AreEqual(0, LevelProgress.TotalMastered(stars, null));
            Assert.AreEqual(2, LevelProgress.TotalMastered(new[] { 3, 3 }, new[] { true, true }));
        }

        [Test]
        public void RunTimeFormatsMinutesAndSeconds()
        {
            Assert.AreEqual("0:00", LevelProgress.FormatRunTime(-4f));
            Assert.AreEqual("0:09", LevelProgress.FormatRunTime(9.9f));
            Assert.AreEqual("1:24", LevelProgress.FormatRunTime(84f));
            Assert.AreEqual("60:00", LevelProgress.FormatRunTime(3600f));
        }

        [Test]
        public void RunSummaryNamesEveryRunStat()
        {
            string summary = LevelProgress.FormatRunSummary(84f, 4, 9, 14, 1);

            StringAssert.Contains("TIME 1:24", summary);
            StringAssert.Contains("BEST CHAIN x4", summary);
            StringAssert.Contains("PRANKS 9", summary);
            StringAssert.Contains("COINS 14", summary);
            StringAssert.Contains("CAUGHT 1", summary);
        }
    }
}
