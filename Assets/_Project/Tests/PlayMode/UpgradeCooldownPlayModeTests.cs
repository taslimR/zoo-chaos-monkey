using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.AI;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Pranks;
using ZooChaos.SaveSystem;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Buys the Prank Cooldown upgrade, reloads the level, and verifies that the
    /// runtime props actually use the shortened cooldown.
    /// </summary>
    public sealed class UpgradeCooldownPlayModeTests
    {
        private const float LoadTimeoutSeconds = 20f;
        private const string LevelScene = "Level_01_Entrance";

        private bool _saveCaptured;
        private int _originalCoins;
        private int _originalXp;
        private int _originalTier;

        [UnitySetUp]
        public IEnumerator LoadFirstLevel()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();

            yield return LoadLevel();

            GuidedTour tour = Object.FindAnyObjectByType<GuidedTour>();
            if (tour != null)
            {
                tour.SkipAll();
                yield return null;
            }
        }

        [TearDown]
        public void CleanUp()
        {
            Time.timeScale = 1f;
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();

            if (_saveCaptured && GameManager.Instance != null)
            {
                SaveData save = GameManager.Instance.Save;
                int index = UpgradeCatalog.IndexOf(UpgradeKind.PrankCooldown);
                save.coins = _originalCoins;
                save.xp = _originalXp;
                save.upgradeLevels[index] = _originalTier;
                GameManager.Instance.SaveNow();
            }
        }

        [UnityTest]
        public IEnumerator PurchasedPrankCooldownUpgradeShortensPropCooldown()
        {
            GameManager manager = GameManager.Instance;
            Assert.IsNotNull(manager, "GameManager was not available in the level.");

            PrankTarget before = FirstReadyTarget();
            Assert.IsNotNull(before, "No ready prank prop was available.");
            float baseCooldown = before.BaseCooldownSeconds;
            Assert.Greater(baseCooldown, 0f, "The prank prop has no design cooldown.");

            int index = UpgradeCatalog.IndexOf(UpgradeKind.PrankCooldown);
            SaveData save = manager.Save;
            _originalCoins = save.coins;
            _originalXp = save.xp;
            _originalTier = UpgradeCatalog.GetTier(save.upgradeLevels, index);
            _saveCaptured = true;

            save.coins = 1000;
            save.xp = 0;
            save.upgradeLevels[index] = 0;
            Assert.IsTrue(manager.BuyUpgrade("prank_cooldown"), "The cooldown upgrade could not be purchased.");
            Assert.AreEqual(1, UpgradeCatalog.GetTier(save.upgradeLevels, index));

            yield return LoadLevel();

            PrankTarget upgraded = FirstReadyTarget();
            Assert.IsNotNull(upgraded, "No ready prank prop was available after reloading.");
            Assert.AreEqual(0.9f, PrankTarget.CooldownScale, 0.0001f,
                "The level did not apply the purchased cooldown tier.");
            Assert.Less(upgraded.EffectiveCooldownSeconds, upgraded.BaseCooldownSeconds,
                "The upgrade did not shorten the prop cooldown.");
            Assert.AreEqual(upgraded.BaseCooldownSeconds * 0.9f,
                upgraded.EffectiveCooldownSeconds, 0.0001f);
        }

        private static IEnumerator LoadLevel()
        {
            yield return SceneManager.LoadSceneAsync(LevelScene, LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while ((LevelController.Instance == null ||
                    LevelController.Instance.Player == null ||
                    PrankTarget.Active.Count == 0) &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsNotNull(LevelController.Instance, "LevelController was not created by the level scene.");
            Assert.IsNotNull(LevelController.Instance.Player, "The monkey never spawned.");
            Assert.Greater(PrankTarget.Active.Count, 0, "The level did not register any prank props.");
        }

        private static PrankTarget FirstReadyTarget()
        {
            for (int i = 0; i < PrankTarget.Active.Count; i++)
            {
                PrankTarget target = PrankTarget.Active[i];
                if (target != null && target.CanBePranked)
                {
                    return target;
                }
            }

            return null;
        }
    }
}
