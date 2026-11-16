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
    }
}
