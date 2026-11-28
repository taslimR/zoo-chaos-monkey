using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.SaveSystem;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// End-to-end Golden Banana flow: the level hides exactly one, picking it up
    /// writes the profile, and the menu shows the collected badge and total.
    /// </summary>
    public sealed class GoldenBananaPlayModeTests
    {
        private const float LoadTimeoutSeconds = 20f;

        [UnitySetUp]
        public IEnumerator LoadFirstLevel()
        {
            GoldenBanana.ClearRegistry();

            yield return SceneManager.LoadSceneAsync("Level_01_Entrance", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while ((LevelController.Instance == null || LevelController.Instance.Player == null) &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsNotNull(LevelController.Instance, "LevelController was not created by the level scene.");
            Assert.IsNotNull(LevelController.Instance.Player, "The monkey never spawned.");

            yield return null;

            GuidedTour tour = Object.FindAnyObjectByType<GuidedTour>();
            if (tour != null)
            {
                tour.SkipAll();
                yield return null;
            }
        }

        [TearDown]
        public void ClearRegistry()
        {
            GoldenBanana.ClearRegistry();
        }

        [UnityTest]
        public IEnumerator CollectingBananaSavesFlagAndShowsMenuBadge()
        {
            LevelController level = LevelController.Instance;
            GameManager manager = GameManager.Instance;
            Assert.IsNotNull(manager, "GameManager was not available in the level.");

            Assert.AreEqual(1, GoldenBanana.Active.Count,
                "The level did not hide exactly one Golden Banana.");

            GoldenBanana banana = GoldenBanana.Active[0];
            Assert.IsNotNull(banana, "The Golden Banana component was missing.");

            int levelIndex = level.LevelIndex;
            int levelCount = manager.Config.totalLevels;
            string expectedRules = LevelProgress.StarRuleText(
                level.Definition.star2Chaos, level.Definition.star3Chaos);

            // Start from a clean slot so a previous run cannot mask the pickup.
            manager.Save.EnsureShape(levelCount);
            manager.Save.goldenBananas[levelIndex] = false;
            manager.SaveNow();

            Vector3 pickupPoint = banana.transform.position;
            Assert.AreEqual(1, GoldenBanana.CollectNear(pickupPoint),
                "CollectNear did not take the banana inside its radius.");
            Assert.AreEqual("Golden Banana found!", level.Hud.ToastText,
                "The pickup did not show the Golden Banana toast.");
            Assert.AreEqual(0, GoldenBanana.CollectNear(pickupPoint),
                "The same banana was collected twice.");
            Assert.IsFalse(manager.CollectGoldenBanana(levelIndex),
                "A second collection should not count as a new banana.");

            yield return null;

            Assert.IsTrue(manager.Save.goldenBananas[levelIndex],
                "The pickup did not set the profile flag.");

            JsonSaveService disk = new JsonSaveService(Application.persistentDataPath, levelCount);
            disk.Load();
            Assert.IsTrue(disk.Data.goldenBananas[levelIndex],
                "The pickup was not persisted to disk.");

            yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            MenuController menu = null;
            while (Time.realtimeSinceStartup < deadline)
            {
                menu = Object.FindAnyObjectByType<MenuController>();
                if (menu != null)
                {
                    break;
                }

                yield return null;
            }

            Assert.IsNotNull(menu, "The main menu did not load.");

            // Let Start build the screens and refresh the badges.
            yield return null;

            Assert.IsTrue(menu.IsGoldenBananaBadgeVisible(levelIndex),
                "Level select did not show the collected Golden Banana badge.");
            StringAssert.Contains($"1/{levelCount}", menu.GoldenBananaTotalText,
                "The menu total did not count the collected banana.");
            Assert.AreEqual(expectedRules, menu.StarRuleTextForLevel(levelIndex),
                "Level select did not show the explicit star rules.");
        }
    }
}
