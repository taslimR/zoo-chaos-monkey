using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.SaveSystem;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Covers the upgrade catalogue maths, save migration and clamping, and the
    /// GameManager purchase rules that gate tiers on coins, player level, and the
    /// maximum tier.
    /// </summary>
    public sealed class UpgradeShopTests
    {
        private string _directory;
        private JsonSaveService _save;
        private GameObject _managerObject;
        private GameManager _manager;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "zoo_chaos_upgrade_tests_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_directory);
            _save = new JsonSaveService(_directory, 12);

            _managerObject = new GameObject("GameManager (upgrade tests)");
            _manager = _managerObject.AddComponent<GameManager>();
            _manager.Initialize(
                GameConfig.CreateDefault(),
                _save,
                new StubAdService(),
                new StubPurchaseService(),
                new DebugAnalyticsService(false));
        }

        [TearDown]
        public void TearDown()
        {
            if (_managerObject != null)
            {
                UnityEngine.Object.DestroyImmediate(_managerObject);
            }

            ServiceLocator.Clear();

            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, true);
            }
        }

        [Test]
        public void CatalogHasSixUpgradesWithThreeTiers()
        {
            Assert.AreEqual(6, UpgradeCatalog.Count);
            CollectionAssert.AreEqual(new[] { 200, 450, 900 }, UpgradeCatalog.TierCosts);
            CollectionAssert.AreEqual(new[] { 1, 3, 5 }, UpgradeCatalog.TierLevels);

            for (int i = 0; i < UpgradeCatalog.Count; i++)
            {
                UpgradeDefinition definition = UpgradeCatalog.Get(i);
                Assert.IsNotNull(definition);
                Assert.IsFalse(string.IsNullOrEmpty(definition.Id));
                Assert.IsFalse(string.IsNullOrEmpty(definition.DisplayName));
            }
        }

        [Test]
        public void TierCostsAndLevelGatesMatchTheShopDesign()
        {
            Assert.AreEqual(200, UpgradeCatalog.CostForTier(1));
            Assert.AreEqual(450, UpgradeCatalog.CostForTier(2));
            Assert.AreEqual(900, UpgradeCatalog.CostForTier(3));
            Assert.AreEqual(0, UpgradeCatalog.CostForTier(4));

            Assert.AreEqual(1, UpgradeCatalog.RequiredLevelForTier(1));
            Assert.AreEqual(3, UpgradeCatalog.RequiredLevelForTier(2));
            Assert.AreEqual(5, UpgradeCatalog.RequiredLevelForTier(3));
        }

        [Test]
        public void EffectHelpersFollowTheThreeTierCurve()
        {
            Assert.AreEqual(1f, UpgradeCatalog.ComboWindowBonus(2), 0.0001f);
            Assert.AreEqual(1.5f, UpgradeCatalog.ComboWindowBonus(3), 0.0001f);

            Assert.AreEqual(0.9f, UpgradeCatalog.PrankCooldownMultiplier(1), 0.0001f);
            Assert.AreEqual(0.7f, UpgradeCatalog.PrankCooldownMultiplier(3), 0.0001f);

            Assert.AreEqual(0.5f, UpgradeCatalog.CoinMagnetBonus(1), 0.0001f);
            Assert.AreEqual(1.5f, UpgradeCatalog.CoinMagnetBonus(3), 0.0001f);

            Assert.AreEqual(0.85f, UpgradeCatalog.ThrowCooldownMultiplier(1), 0.0001f);
            Assert.AreEqual(0.55f, UpgradeCatalog.ThrowCooldownMultiplier(3), 0.0001f);

            Assert.AreEqual(0.9f, UpgradeCatalog.SneakDetectionMultiplier(1), 0.0001f);
            Assert.AreEqual(0.7f, UpgradeCatalog.SneakDetectionMultiplier(3), 0.0001f);

            Assert.AreEqual(0, UpgradeCatalog.BonusLives(1));
            Assert.AreEqual(1, UpgradeCatalog.BonusLives(2));
            Assert.AreEqual(1, UpgradeCatalog.BonusLives(3));
        }

        [Test]
        public void LockReasonReportsLevelGateBeforeCoinShortage()
        {
            int index = UpgradeCatalog.IndexOf(UpgradeKind.ComboWindow);
            Assert.IsFalse(UpgradeCatalog.CanBuy(index, 1, 2, 10000, out string reason));
            StringAssert.Contains("level 3", reason);

            Assert.IsFalse(UpgradeCatalog.CanBuy(index, 0, 1, 150, out reason));
            StringAssert.Contains("50 more coins", reason);

            Assert.IsTrue(UpgradeCatalog.CanBuy(index, 0, 1, 200, out reason));
            Assert.IsEmpty(reason);

            Assert.IsFalse(UpgradeCatalog.CanBuy(index, 3, 5, 10000, out reason));
            StringAssert.Contains("Max tier", reason);
        }

        [Test]
        public void BuyingTierOneDeductsCoinsAndPersistsImmediately()
        {
            int index = UpgradeCatalog.IndexOf(UpgradeKind.PrankCooldown);
            _save.Data.coins = 1000;
            _save.Data.xp = 0;

            Assert.IsTrue(_manager.BuyUpgrade("prank_cooldown"));
            Assert.AreEqual(800, _save.Data.coins);
            Assert.AreEqual(1, _save.Data.upgradeLevels[index]);

            JsonSaveService reloaded = new JsonSaveService(_directory, 12);
            reloaded.Load();
            Assert.AreEqual(800, reloaded.Data.coins);
            Assert.AreEqual(1, reloaded.Data.upgradeLevels[index]);
        }

        [Test]
        public void TierTwoPurchaseRequiresPlayerLevelThree()
        {
            int index = UpgradeCatalog.IndexOf(UpgradeKind.PrankCooldown);
            _save.Data.coins = 1000;
            _save.Data.xp = 0;
            Assert.IsTrue(_manager.BuyUpgrade("prank_cooldown"));

            int coinsAfterTierOne = _save.Data.coins;
            Assert.IsFalse(_manager.BuyUpgrade("prank_cooldown"),
                "Tier two should stay locked until the player reaches level three.");
            Assert.AreEqual(coinsAfterTierOne, _save.Data.coins);
            Assert.AreEqual(1, _save.Data.upgradeLevels[index]);

            _save.Data.xp = 1000;
            _save.Data.coins = 450;
            Assert.IsTrue(_manager.BuyUpgrade("prank_cooldown"));
            Assert.AreEqual(0, _save.Data.coins);
            Assert.AreEqual(2, _save.Data.upgradeLevels[index]);
        }

        [Test]
        public void PurchaseFailsWithoutEnoughCoinsAndChangesNothing()
        {
            int index = UpgradeCatalog.IndexOf(UpgradeKind.CoinMagnet);
            _save.Data.coins = 199;
            _save.Data.xp = 0;

            Assert.IsFalse(_manager.BuyUpgrade("coin_magnet"));
            Assert.AreEqual(199, _save.Data.coins);
            Assert.AreEqual(0, _save.Data.upgradeLevels[index]);
        }

        [Test]
        public void PurchaseFailsAtMaxTierAndForUnknownIds()
        {
            int index = UpgradeCatalog.IndexOf(UpgradeKind.ExtraLife);
            _save.Data.coins = 5000;
            _save.Data.xp = 2000;
            _save.Data.upgradeLevels[index] = UpgradeCatalog.MaxTier;

            Assert.IsFalse(_manager.BuyUpgrade("extra_life"));
            Assert.AreEqual(5000, _save.Data.coins);
            Assert.AreEqual(UpgradeCatalog.MaxTier, _save.Data.upgradeLevels[index]);

            Assert.IsFalse(_manager.BuyUpgrade("not_a_real_upgrade"));
        }

        [Test]
        public void EnsureShapeSizesAndClampsUpgradeLevels()
        {
            SaveData data = new SaveData
            {
                upgradeLevels = new[] { -5, 99, 2 }
            };

            data.EnsureShape(12);

            Assert.AreEqual(UpgradeCatalog.Count, data.upgradeLevels.Length);
            Assert.AreEqual(0, data.upgradeLevels[0]);
            Assert.AreEqual(UpgradeCatalog.MaxTier, data.upgradeLevels[1]);
            Assert.AreEqual(2, data.upgradeLevels[2]);
            Assert.AreEqual(0, data.upgradeLevels[3]);
        }

        [Test]
        public void Version4ProfileMigratesToEmptyUpgradeLevels()
        {
            File.WriteAllText(Path.Combine(_directory, "zoo_chaos_save.json"),
                "{\"schemaVersion\":4,\"coins\":420,\"stars\":[2]}");

            JsonSaveService service = new JsonSaveService(_directory, 12);
            service.Load();

            Assert.AreEqual(SaveData.CurrentSchemaVersion, service.Data.schemaVersion);
            Assert.AreEqual(UpgradeCatalog.Count, service.Data.upgradeLevels.Length);
            Assert.IsTrue(Array.TrueForAll(service.Data.upgradeLevels, level => level == 0));
            Assert.AreEqual(2, service.Data.stars[0]);
        }

        [Test]
        public void UpgradeLevelsRoundTripThroughSave()
        {
            int index = UpgradeCatalog.IndexOf(UpgradeKind.SneakDetection);
            _save.Data.upgradeLevels[index] = 2;
            _save.Save();

            JsonSaveService reader = new JsonSaveService(_directory, 12);
            reader.Load();

            Assert.AreEqual(2, reader.Data.upgradeLevels[index]);
        }
    }
}
