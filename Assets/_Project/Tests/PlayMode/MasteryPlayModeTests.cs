using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.Core;
using ZooChaos.SaveSystem;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Verifies the menu's mastery readout: the header counts mastered levels
    /// and a mastered card is labelled in place of the world name.
    /// </summary>
    public sealed class MasteryPlayModeTests
    {
        private const float LoadTimeoutSeconds = 20f;

        private GameManager _manager;
        private int[] _savedStars;
        private bool[] _savedBananas;
        private int _savedUnlocked;

        [UnitySetUp]
        public IEnumerator LoadMenu()
        {
            yield return LoadMainMenu();

            _manager = GameManager.Instance;
            Assert.IsNotNull(_manager, "GameManager was not available in the menu.");

            _manager.Save.EnsureShape(_manager.Config.totalLevels);
            _savedStars = (int[])_manager.Save.stars.Clone();
            _savedBananas = (bool[])_manager.Save.goldenBananas.Clone();
            _savedUnlocked = _manager.Save.unlockedLevels;
        }

        [TearDown]
        public void RestoreSave()
        {
            if (_manager == null || _manager.Save == null)
            {
                return;
            }

            if (_savedStars != null)
            {
                _savedStars.CopyTo(_manager.Save.stars, 0);
            }

            if (_savedBananas != null)
            {
                _savedBananas.CopyTo(_manager.Save.goldenBananas, 0);
            }

            _manager.Save.unlockedLevels = _savedUnlocked;
            _manager.SaveNow();
        }

        [UnityTest]
        public IEnumerator HeaderAndCardShowMasteryOnlyWhenEarned()
        {
            GameManager manager = _manager;
            int levelCount = manager.Config.totalLevels;
            SaveData save = manager.Save;
            save.EnsureShape(levelCount);
            save.unlockedLevels = Mathf.Max(save.unlockedLevels, 2);

            save.stars[0] = 3;
            save.goldenBananas[0] = true;
            save.stars[1] = 3;
            save.goldenBananas[1] = false;
            manager.SaveNow();

            // Reload so Start's RefreshAll rebuilds the header and cards.
            yield return LoadMainMenu();

            MenuController menu = Object.FindAnyObjectByType<MenuController>();
            Assert.IsNotNull(menu, "The main menu did not load.");

            StringAssert.Contains($"MASTERED 1/{levelCount}", menu.MasteredTotalText,
                "The header did not count exactly one mastered level.");
            StringAssert.Contains("MASTERED", menu.LevelLabelText(0),
                "A 3-star level with its banana was not labelled mastered.");
            Assert.IsFalse(menu.LevelLabelText(1).Contains("MASTERED"),
                "A 3-star level without its banana was labelled mastered.");
        }

        private static IEnumerator LoadMainMenu()
        {
            yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while (Object.FindAnyObjectByType<MenuController>() == null &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            // Let Start finish building and refreshing the screens.
            yield return null;
        }
    }
}
