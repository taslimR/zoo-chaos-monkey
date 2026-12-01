using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using ZooChaos.Levels;
using ZooChaos.SaveSystem;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Pure coverage for the offline daily challenge: deterministic plans,
    /// modifier application, streak/reset math, and one reward per UTC day.
    /// </summary>
    public sealed class DailyChallengeTests
    {
        private string _directory;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(),
                "zoo_chaos_daily_tests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_directory);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }

        [Test]
        public void SameUtcDateAlwaysProducesTheSamePlan()
        {
            DateTime date = new DateTime(2026, 11, 30, 15, 42, 0, DateTimeKind.Utc);

            DailyChallengePlan first = DailyChallenge.For(date, 12);
            DailyChallengePlan second = DailyChallenge.For(date, 12);

            Assert.AreEqual("2026-11-30", first.DateKey);
            Assert.AreEqual(first.Seed, second.Seed);
            Assert.AreEqual(first.LevelIndex, second.LevelIndex);
            Assert.AreEqual(first.FirstModifier, second.FirstModifier);
            Assert.AreEqual(first.SecondModifier, second.SecondModifier);
        }

        [Test]
        public void PlansPickAValidLevelAndTwoDistinctModifiers()
        {
            DateTime start = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            for (int day = 0; day < 120; day++)
            {
                DailyChallengePlan plan = DailyChallenge.For(start.AddDays(day), 12);

                Assert.That(plan.LevelIndex, Is.InRange(0, 11));
                Assert.AreNotEqual(plan.FirstModifier, plan.SecondModifier);
                CollectionAssert.Contains(DailyChallenge.Modifiers, plan.FirstModifier);
                CollectionAssert.Contains(DailyChallenge.Modifiers, plan.SecondModifier);
                Assert.IsTrue(plan.IsValid);
            }

            Assert.AreNotEqual(DailyChallenge.SeedFor(start), DailyChallenge.SeedFor(start.AddDays(1)));
        }

        [Test]
        public void ModifiersChangeOnlyTheRuntimeDefinitionValues()
        {
            LevelDefinition definition = CreateDefinition();
            DailyChallengePlan plan = new DailyChallengePlan(
                new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                "2026-01-01",
                1234,
                3,
                DailyModifier.ShortTimer,
                DailyModifier.DoubleCoins);

            DailyChallenge.ApplyModifiers(definition, plan);

            Assert.AreEqual(120f, definition.timeLimitSeconds, 0.0001f);
            Assert.AreEqual(100, definition.rewardCoins);
            Assert.AreEqual(3, definition.npcCount, "A non-elite modifier changed the keeper count.");

            UnityEngine.Object.DestroyImmediate(definition);
        }

        [Test]
        public void ExtraKeeperAndFocusPrankModifiersApply()
        {
            LevelDefinition definition = CreateDefinition();
            DailyChallengePlan plan = new DailyChallengePlan(
                new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
                "2026-01-02",
                4321,
                7,
                DailyModifier.ExtraKeeper,
                DailyModifier.FocusPrankOnly);

            DailyChallenge.ApplyModifiers(definition, plan);

            Assert.AreEqual(4, definition.npcCount);
            Assert.IsTrue(definition.requireFocusPrank);
            Assert.AreEqual(definition.targetPranks, definition.focusCount);

            UnityEngine.Object.DestroyImmediate(definition);
        }

        [Test]
        public void ConsecutiveDailyWinsIncrementStreakAndGapsResetIt()
        {
            SaveData save = new SaveData();
            DateTime day = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc);

            DailyRunResult first = DailyChallengeProgress.RecordWin(save, day, 180);
            Assert.IsTrue(first.Rewarded);
            Assert.AreEqual(1, save.dailyStreak);
            Assert.AreEqual(DailyChallenge.CompletionRewardCoins, first.BonusCoins);
            Assert.AreEqual(180, save.dailyBest);

            DailyRunResult second = DailyChallengeProgress.RecordWin(save, day.AddDays(1), 210);
            Assert.IsTrue(second.Rewarded);
            Assert.AreEqual(2, save.dailyStreak);
            Assert.AreEqual(210, save.dailyBest);

            DailyRunResult afterGap = DailyChallengeProgress.RecordWin(save, day.AddDays(3), 90);
            Assert.IsTrue(afterGap.Rewarded);
            Assert.AreEqual(1, save.dailyStreak, "A missed UTC day should reset the streak.");
            Assert.AreEqual(210, save.dailyBest, "A weaker run should not replace the best.");
        }

        [Test]
        public void RetryingTheSameDayNeverPaysTheRewardTwice()
        {
            SaveData save = new SaveData();
            DateTime day = new DateTime(2026, 11, 30, 8, 0, 0, DateTimeKind.Utc);

            DailyRunResult first = DailyChallengeProgress.RecordWin(save, day, 200);
            DailyRunResult retry = DailyChallengeProgress.RecordWin(save, day.AddHours(3), 300);

            Assert.IsTrue(first.Rewarded);
            Assert.IsFalse(retry.Rewarded, "The second clear on the same UTC day must not reward again.");
            Assert.AreEqual(0, retry.BonusCoins);
            Assert.AreEqual(0, retry.BonusXp);
            Assert.AreEqual(1, save.dailyStreak, "A retry must not increment the streak.");
            Assert.AreEqual(300, retry.Best, "Retries can still improve the best score.");
        }

        [Test]
        public void LosingDoesNotConsumeTheDailyRewardOrStreak()
        {
            SaveData save = new SaveData();
            DateTime day = new DateTime(2026, 11, 30, 8, 0, 0, DateTimeKind.Utc);
            DailyChallengeProgress.RecordWin(save, day, 150);

            DailyRunResult loss = DailyChallengeProgress.RecordLoss(save, day.AddDays(1), 260);
            Assert.IsFalse(loss.Won);
            Assert.IsFalse(loss.Rewarded);
            Assert.AreEqual(1, save.dailyStreak);
            Assert.AreEqual(260, save.dailyBest);

            DailyRunResult retry = DailyChallengeProgress.RecordWin(save, day.AddDays(1), 270);
            Assert.IsTrue(retry.Rewarded, "A win after a loss should still claim that day's reward.");
            Assert.AreEqual(2, save.dailyStreak);
        }

        [Test]
        public void DailyFieldsAreClampedOnSaveShape()
        {
            SaveData save = new SaveData
            {
                lastDailyDate = null,
                dailyStreak = -6,
                dailyBest = -40
            };

            save.EnsureShape(12);

            Assert.AreEqual(string.Empty, save.lastDailyDate);
            Assert.AreEqual(0, save.dailyStreak);
            Assert.AreEqual(0, save.dailyBest);
        }

        [Test]
        public void Version5ProfileMigratesDailyFields()
        {
            string legacy = "{\"schemaVersion\":5,\"dailyStreak\":-3,\"dailyBest\":-12}";
            File.WriteAllText(Path.Combine(_directory, "zoo_chaos_save.json"), legacy);

            JsonSaveService service = new JsonSaveService(_directory, 12);
            service.Load();

            Assert.AreEqual(SaveData.CurrentSchemaVersion, service.Data.schemaVersion);
            Assert.AreEqual(string.Empty, service.Data.lastDailyDate);
            Assert.AreEqual(0, service.Data.dailyStreak);
            Assert.AreEqual(0, service.Data.dailyBest);
        }

        private static LevelDefinition CreateDefinition()
        {
            LevelDefinition definition = ScriptableObject.CreateInstance<LevelDefinition>();
            definition.timeLimitSeconds = 150f;
            definition.npcCount = 3;
            definition.rewardCoins = 50;
            definition.targetPranks = 6;
            definition.focusCount = 2;
            definition.requireFocusPrank = false;
            return definition;
        }
    }
}
