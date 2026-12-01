using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.AI;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Pranks;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Starts today's run from the menu and verifies the scene receives a cloned
    /// definition with the daily modifiers applied to the runtime copy only.
    /// </summary>
    public sealed class DailyChallengePlayModeTests
    {
        private const float LoadTimeoutSeconds = 25f;

        [UnitySetUp]
        public IEnumerator LoadMenu()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();

            yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);

            MenuController menu = null;
            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while (Time.realtimeSinceStartup < deadline)
            {
                menu = Object.FindAnyObjectByType<MenuController>();
                if (GameManager.Instance != null && menu != null && menu.DailyModifierText != null)
                {
                    break;
                }

                yield return null;
            }

            Assert.IsNotNull(GameManager.Instance, "GameManager was not created by the menu.");
            Assert.IsNotNull(menu, "The main menu UI did not spawn.");
        }

        [UnityTearDown]
        public IEnumerator CleanUp()
        {
            Time.timeScale = 1f;
            NpcController.ClearRegistry();
            PrankTarget.ClearRegistry();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.CancelDailyRun();
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator StartingDailyRunLoadsThePlanAndAppliesModifiersToAClone()
        {
            GameManager manager = GameManager.Instance;
            MenuController menu = Object.FindAnyObjectByType<MenuController>();
            Assert.IsNotNull(menu.DailyModifierText, "The menu daily challenge card was not built.");
            StringAssert.Contains("LEVEL", menu.DailyModifierText);
            StringAssert.Contains("STREAK", menu.DailyProgressText);

            LevelDatabase database = Resources.Load<LevelDatabase>("ZooChaos/Levels/LevelDatabase");
            Assert.IsNotNull(database, "The level database was not found.");

            DailyChallengePlan plan = DailyChallenge.Today(database.Count);
            LevelDefinition original = database.Get(plan.LevelIndex);
            Assert.IsNotNull(original, "Today's level is missing from the database.");

            float originalTime = original.timeLimitSeconds;
            int originalKeepers = original.npcCount;
            int originalReward = original.rewardCoins;
            int originalFocus = original.focusCount;
            bool originalRequireFocus = original.requireFocusPrank;

            manager.StartDailyRun();

            Assert.IsTrue(manager.IsDailyRun, "StartDailyRun did not mark the run as daily.");
            Assert.AreEqual(plan.LevelIndex, manager.DailyPlan.LevelIndex);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while ((LevelController.Instance == null ||
                    LevelController.Instance.Player == null ||
                    SceneManager.GetActiveScene().name != original.sceneName) &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            LevelController level = LevelController.Instance;
            Assert.IsNotNull(level, "The daily level scene did not load.");
            Assert.IsNotNull(level.Player, "The monkey never spawned in the daily level.");
            Assert.AreEqual(plan.LevelIndex, level.LevelIndex);
            Assert.IsTrue(level.IsDailyRun, "The level did not receive the daily plan.");
            Assert.AreNotSame(original, level.Definition,
                "The daily run modified the shared LevelDefinition asset instead of a clone.");

            LevelDefinition applied = level.Definition;
            if (plan.Has(DailyModifier.ShortTimer))
            {
                Assert.AreEqual(originalTime * DailyChallenge.ShortTimerScale,
                    applied.timeLimitSeconds, 0.0001f);
            }

            if (plan.Has(DailyModifier.ExtraKeeper))
            {
                Assert.AreEqual(originalKeepers + DailyChallenge.ExtraKeeperCount, applied.npcCount);
            }

            if (plan.Has(DailyModifier.DoubleCoins))
            {
                Assert.AreEqual(originalReward * DailyChallenge.DoubleCoinMultiplier, applied.rewardCoins);
                Assert.AreEqual(DailyChallenge.DoubleCoinMultiplier, level.CoinMultiplier,
                    "The runtime coin pickups were not doubled by the daily modifier.");
            }

            if (plan.Has(DailyModifier.FocusPrankOnly))
            {
                Assert.IsTrue(applied.requireFocusPrank);
                Assert.AreEqual(applied.targetPranks, applied.focusCount);
            }

            Assert.AreEqual(originalTime, original.timeLimitSeconds, 0.0001f,
                "The source asset timer was changed by the daily run.");
            Assert.AreEqual(originalKeepers, original.npcCount,
                "The source asset keeper count was changed by the daily run.");
            Assert.AreEqual(originalReward, original.rewardCoins,
                "The source asset reward was changed by the daily run.");
            Assert.AreEqual(originalFocus, original.focusCount,
                "The source asset focus count was changed by the daily run.");
            Assert.AreEqual(originalRequireFocus, original.requireFocusPrank,
                "The source asset focus flag was changed by the daily run.");

            GuidedTour tour = Object.FindAnyObjectByType<GuidedTour>();
            if (tour != null)
            {
                tour.SkipAll();
            }

            yield return null;
        }
    }
}
