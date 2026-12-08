using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using ZooChaos.AI;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.SaveSystem;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// End-to-end checks for the optional win-card reward: a ready fake ad
    /// service exposes DOUBLE COINS, the reward is paid once, and an offline
    /// service keeps the button hidden without blocking gameplay.
    /// </summary>
    public sealed class AdFlowPlayModeTests
    {
        private const float LoadTimeoutSeconds = 20f;

        private GameManager _manager;
        private IAdService _originalAds;
        private int[] _stars;
        private int[] _bestChaos;
        private bool[] _bananas;
        private int _unlocked;
        private int _coins;
        private int _xp;

        [UnitySetUp]
        public IEnumerator LoadFirstLevel()
        {
            GoldenBanana.ClearRegistry();
            NpcController.ClearRegistry();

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
            yield return LevelTestUtility.DismissLevelOverlays();

            _manager = GameManager.Instance;
            Assert.IsNotNull(_manager, "GameManager was not available in the level.");
            _manager.Save.EnsureShape(_manager.Config.totalLevels);

            _originalAds = _manager.Ads;
            _stars = (int[])_manager.Save.stars.Clone();
            _bestChaos = (int[])_manager.Save.bestChaos.Clone();
            _bananas = (bool[])_manager.Save.goldenBananas.Clone();
            _unlocked = _manager.Save.unlockedLevels;
            _coins = _manager.Save.coins;
            _xp = _manager.Save.xp;
        }

        [TearDown]
        public void RestoreSave()
        {
            if (_manager != null)
            {
                InjectAds(_originalAds);
            }

            Time.timeScale = 1f;
            GoldenBanana.ClearRegistry();
            NpcController.ClearRegistry();

            if (_manager == null || _manager.Save == null)
            {
                return;
            }

            _stars.CopyTo(_manager.Save.stars, 0);
            _bestChaos.CopyTo(_manager.Save.bestChaos, 0);
            _bananas.CopyTo(_manager.Save.goldenBananas, 0);
            _manager.Save.unlockedLevels = _unlocked;
            _manager.Save.coins = _coins;
            _manager.Save.xp = _xp;
            _manager.SaveNow();
        }

        [UnityTest]
        public IEnumerator ReadyAdsShowDoubleCoinsAndPayOncePerWin()
        {
            LevelController level = LevelController.Instance;
            GameManager manager = _manager;
            FakeAdService ads = new FakeAdService { IsInitialized = true, RewardedEnabled = true };
            InjectAds(ads);

            WinLevel(level);

            HudController hud = level.Hud;
            Assert.IsNotNull(hud, "The level has no HUD result card controller.");
            Assert.IsTrue(hud.DoubleCoinsVisible,
                "A ready rewarded ad did not reveal the DOUBLE COINS button.");

            Button button = FindButton("DoubleCoins");
            Assert.IsNotNull(button, "The win card has no DoubleCoins button.");

            int coinsBefore = manager.Coins;
            int reward = manager.Config.rewardedAdCoins;

            button.onClick.Invoke();
            Assert.AreEqual(1, ads.RewardCalls, "The button did not request the rewarded ad.");
            Assert.AreEqual(coinsBefore, manager.Coins,
                "Coins changed before the ad reported a reward.");

            ads.CompleteWithReward(true);
            yield return null;

            Assert.AreEqual(coinsBefore + reward, manager.Coins,
                "The configured reward was not paid exactly once.");
            Assert.IsFalse(hud.DoubleCoinsVisible,
                "The claimed reward left the DOUBLE COINS button visible.");

            button.onClick.Invoke();
            yield return null;

            Assert.AreEqual(1, ads.RewardCalls,
                "The claimed run requested a second rewarded ad.");
            Assert.AreEqual(coinsBefore + reward, manager.Coins,
                "The reward was paid more than once for the same win.");
        }

        [UnityTest]
        public IEnumerator OfflineAdsHideDoubleCoinsAndNeverBlockTheWin()
        {
            LevelController level = LevelController.Instance;
            GameManager manager = _manager;
            FakeAdService ads = new FakeAdService { IsInitialized = true, RewardedEnabled = false };
            InjectAds(ads);

            int coinsBeforeWin = manager.Coins;
            int coinsAfterWin = WinLevel(level);
            yield return null;

            Assert.AreEqual(GameState.Won, manager.State,
                "A missing ad fill blocked the win flow.");
            Assert.IsTrue(coinsAfterWin > coinsBeforeWin,
                "The normal win payout did not run.");
            Assert.IsFalse(level.Hud.DoubleCoinsVisible,
                "The offline path must hide the optional reward button.");
            Assert.AreEqual(0, ads.RewardCalls,
                "The offline path requested an ad anyway.");
            Assert.AreEqual(coinsAfterWin, manager.Coins,
                "The offline path paid a reward that was never earned.");
        }

        private int WinLevel(LevelController level)
        {
            SaveData save = _manager.Save;
            int index = level.LevelIndex;
            save.bestChaos[index] = 0;
            save.stars[index] = 0;
            save.goldenBananas[index] = true;
            save.unlockedLevels = Mathf.Max(save.unlockedLevels, index + 2);

            level.AddCoins(14);
            level.Chaos.Add(level.Definition.star3Chaos + 5f);
            level.Finish(true);
            return _manager.Coins;
        }

        private static Button FindButton(string name)
        {
            GameObject panel = GameObject.Find("WinPanel");
            if (panel == null)
            {
                return null;
            }

            Button[] buttons = panel.GetComponentsInChildren<Button>(true);
            for (int i = 0; i < buttons.Length; i++)
            {
                if (buttons[i].name == name)
                {
                    return buttons[i];
                }
            }

            return null;
        }

        private static void InjectAds(IAdService ads)
        {
            FieldInfo field = typeof(GameManager).GetField(
                "_ads",
                BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, "GameManager._ads is missing.");
            field.SetValue(GameManager.Instance, ads);
        }

        private sealed class FakeAdService : IAdService
        {
            private Action<bool> _pending;

            public bool IsInitialized { get; set; }
            public bool RemoveAds { get; set; }
            public bool RewardedEnabled { get; set; }
            public bool InterstitialsEnabled => false;
            public int RewardCalls { get; private set; }

            public void Initialize()
            {
                IsInitialized = true;
            }

            public void ShowRewarded(string placement, Action<bool> completed)
            {
                RewardCalls++;
                _pending = completed;
            }

            public void CompleteWithReward(bool earned)
            {
                Action<bool> callback = _pending;
                _pending = null;
                callback?.Invoke(earned);
            }

            public void ShowInterstitial(Action completed)
            {
                completed?.Invoke();
            }
        }
    }
}
