using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using ZooChaos.AI;
using ZooChaos.Core;
using ZooChaos.Pranks;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Verifies the recomposed hero menu, its continue card, and the restyled
    /// sub-screens keep their public object names and interactions.
    /// </summary>
    public sealed class MenuHeroPlayModeTests
    {
        private const float LoadTimeoutSeconds = 25f;

        private MenuController _menu;
        private GameObject _canvas;

        [UnitySetUp]
        public IEnumerator LoadMenu()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();

            yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while (Time.realtimeSinceStartup < deadline)
            {
                _menu = Object.FindAnyObjectByType<MenuController>();
                if (GameManager.Instance != null && _menu != null && _menu.WordmarkText != null)
                {
                    break;
                }

                yield return null;
            }

            _canvas = GameObject.Find("Menu_Canvas");
            Assert.IsNotNull(GameManager.Instance, "GameManager was not created by the menu.");
            Assert.IsNotNull(_menu, "The main menu UI did not spawn.");
            Assert.IsNotNull(_canvas, "Menu canvas was not found.");
        }

        [UnityTearDown]
        public IEnumerator CleanUp()
        {
            Time.timeScale = 1f;
            NpcController.ClearRegistry();
            PrankTarget.ClearRegistry();
            yield return null;
        }

        [UnityTest]
        public IEnumerator HomeShowsHeroLayoutAndContinueCard()
        {
            Assert.AreEqual(UiStrings.Brand, _menu.WordmarkText);
            StringAssert.StartsWith("LEVEL", _menu.ContinueCardTitle);
            Assert.IsTrue(_menu.ContinueButtonLabel == UiStrings.Continue ||
                          _menu.ContinueButtonLabel == UiStrings.StartAdventure,
                "Continue card label should be CONTINUE or START ADVENTURE.");
            Assert.IsFalse(string.IsNullOrEmpty(_menu.NextUnlockText));

            Transform home = _canvas.transform.Find("SafeArea/Home");
            Assert.IsNotNull(home, "Home screen was not built.");
            Assert.IsNotNull(home.Find("Wordmark"), "Wordmark plaque is missing.");
            Assert.IsNotNull(home.Find("CoinPill"), "Coin pill is missing.");
            Assert.IsNotNull(home.Find("StarsChip"), "Compact stars chip is missing.");
            Assert.IsNotNull(home.Find("ContinueCard"), "Continue card is missing.");
            Assert.IsNotNull(home.Find("DailyCard"), "Daily challenge card is missing.");
            Assert.IsNotNull(home.Find("Footer"), "Footer is missing.");

            // The old six equal-width button column and progress card must be gone.
            Assert.IsNull(home.Find("ProgressCard"), "The old progress card should be removed.");
            Assert.IsNull(home.Find("PLAYButton"), "The old PLAY menu button should be removed.");

            string[] actions = { "PlayButton", "LevelsButton", "ShopButton", "HowToPlayButton" };
            for (int i = 0; i < actions.Length; i++)
            {
                Transform button = home.Find(actions[i]);
                Assert.IsNotNull(button, actions[i] + " is missing from the action stack.");
                Assert.IsNotNull(button.GetComponent<Button>(), actions[i] + " has no Button.");
                Assert.IsNotNull(button.GetComponent<UiPress>(), actions[i] + " has no press feedback.");
            }

            Assert.IsNotNull(home.Find("SettingsButton"), "Settings gear button is missing.");
            Assert.IsNotNull(home.Find("ShopBagButton"), "Shop bag button is missing.");

            Transform monkey = GameObject.Find("MenuDiorama")?.transform.Find("MenuMascotRig/MenuMonkey");
            Assert.IsNotNull(monkey, "The visible menu mascot is missing.");
            Assert.Greater(monkey.localPosition.x, 2f, "The mascot should sit in the right third of the frame.");
            Assert.IsNotNull(GameObject.Find("MenuDiorama")?.transform.Find("MenuMascotRig/MenuSpotlight"),
                "The menu mascot spotlight is missing.");

            yield return null;
        }

        [UnityTest]
        public IEnumerator ContinueCardTracksNextUnlockedLevel()
        {
            GameManager manager = GameManager.Instance;
            int previousUnlocked = manager.Save.unlockedLevels;
            int[] previousStars = manager.Save.stars;

            try
            {
                manager.Save.unlockedLevels = 3;
                manager.Save.stars = new int[Mathf.Max(12, manager.Save.stars?.Length ?? 0)];
                manager.Save.stars[2] = 2;
                RefreshMenu();

                Assert.AreEqual(2, _menu.ContinueCardLevelIndex,
                    "Continue should target the third level.");
                StringAssert.StartsWith("LEVEL 3", _menu.ContinueCardTitle);
                StringAssert.Contains("LEVEL 3", _menu.NextUnlockText);
                StringAssert.Contains("LEVEL 4", _menu.NextUnlockText);

                manager.Save.unlockedLevels = 12;
                RefreshMenu();
                Assert.AreEqual(UiStrings.AllLevelsUnlocked, _menu.NextUnlockText,
                    "A fully unlocked profile should say all levels are unlocked.");
            }
            finally
            {
                manager.Save.unlockedLevels = previousUnlocked;
                manager.Save.stars = previousStars;
                RefreshMenu();
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator ShopCardsShowSelectedLockedAndPriceStates()
        {
            Transform shop = _canvas.transform.Find("SafeArea/ShopScreen");
            Assert.IsNotNull(shop, "ShopScreen was not built.");
            Assert.IsNotNull(shop.Find("ShopCard/TitleRibbon"), "Shop ribbon is missing.");
            Assert.IsNotNull(shop.Find("ShopCard/NextUnlockCard"), "Shop next-unlock card is missing.");

            Transform classic = shop.Find("ShopCard/ShopGrid/Skin0");
            Assert.IsNotNull(classic, "Classic skin card is missing.");
            Assert.IsTrue(classic.Find("SelectedSticker").gameObject.activeSelf,
                "The equipped skin should show the SELECTED sticker.");

            Transform banana = shop.Find("ShopCard/ShopGrid/Skin1");
            Assert.IsNotNull(banana, "Banana skin card is missing.");
            Assert.IsTrue(banana.Find("LockIcon").gameObject.activeSelf,
                "An unowned skin should show a lock icon.");
            Assert.IsTrue(banana.Find("LockDim").gameObject.activeSelf,
                "An unowned skin should be dimmed.");
            Assert.IsTrue(banana.Find("PricePill").gameObject.activeSelf,
                "An unowned skin should show its price pill.");
            Assert.IsFalse(banana.Find("SelectedSticker").gameObject.activeSelf,
                "Only the equipped skin may show the SELECTED sticker.");

            yield return null;
        }

        [UnityTest]
        public IEnumerator SubScreensOpenAndCloseFromTheHeroMenu()
        {
            Transform home = _canvas.transform.Find("SafeArea/Home");
            Transform levels = _canvas.transform.Find("SafeArea/LevelsScreen");
            Transform shop = _canvas.transform.Find("SafeArea/ShopScreen");
            Transform settings = _canvas.transform.Find("SafeArea/SettingsScreen");
            Transform howToPlay = _canvas.transform.Find("SafeArea/HowToPlayScreen");

            Assert.IsNotNull(levels, "LevelsScreen was not built.");
            Assert.IsNotNull(shop, "ShopScreen was not built.");
            Assert.IsNotNull(settings, "SettingsScreen was not built.");
            Assert.IsNotNull(howToPlay, "HowToPlayScreen was not built.");
            Assert.IsNotNull(levels.Find("LevelsCard/TitleRibbon"), "Levels ribbon is missing.");
            Assert.IsNotNull(settings.Find("SettingsCard/TitleRibbon"), "Settings ribbon is missing.");
            Assert.IsNotNull(howToPlay.Find("HowToPlayCard/TitleRibbon"), "How-to-play ribbon is missing.");

            Click(home.Find("LevelsButton"));
            yield return null;
            Assert.IsTrue(levels.gameObject.activeSelf, "LEVELS did not open the level select.");
            Assert.IsFalse(home.gameObject.activeSelf, "The home screen should hide behind level select.");
            Click(levels.Find("LevelsCard/Back"));
            yield return null;
            Assert.IsTrue(home.gameObject.activeSelf, "BACK did not return to the hero menu.");

            Click(home.Find("ShopBagButton"));
            yield return null;
            Assert.IsTrue(shop.gameObject.activeSelf, "The shop bag did not open the shop.");
            Click(shop.Find("ShopCard/Back"));
            yield return null;
            Assert.IsTrue(home.gameObject.activeSelf, "Shop BACK did not return to the hero menu.");

            Click(home.Find("SettingsButton"));
            yield return null;
            Assert.IsTrue(settings.gameObject.activeSelf, "The gear did not open settings.");
            Assert.IsNotNull(settings.Find("SettingsCard/Quit"), "Quit moved into settings but is missing.");
            Click(settings.Find("SettingsCard/Back"));
            yield return null;
            Assert.IsTrue(home.gameObject.activeSelf, "Settings BACK did not return to the hero menu.");

            Click(home.Find("HowToPlayButton"));
            yield return null;
            Assert.IsTrue(howToPlay.gameObject.activeSelf, "HOW TO PLAY did not open the guide.");
            Click(howToPlay.Find("HowToPlayCard/Back"));
            yield return null;
            Assert.IsTrue(home.gameObject.activeSelf, "How-to-play BACK did not return to the hero menu.");
        }

        private void RefreshMenu()
        {
            MethodInfo refresh = typeof(MenuController).GetMethod(
                "RefreshAll", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(refresh, "MenuController.RefreshAll was not found.");
            refresh.Invoke(_menu, null);
        }

        private static void Click(Transform target)
        {
            Assert.IsNotNull(target, "Expected button is missing.");
            Button button = target.GetComponent<Button>();
            Assert.IsNotNull(button, target.name + " has no Button.");
            button.onClick.Invoke();
        }
    }
}
