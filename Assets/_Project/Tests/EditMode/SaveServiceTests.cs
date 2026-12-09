using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using ZooChaos.SaveSystem;

namespace ZooChaos.Tests.EditMode
{
    public sealed class SaveServiceTests
    {
        private string _directory;

        [SetUp]
        public void SetUp()
        {
            _directory = Path.Combine(Path.GetTempPath(), "zoo_chaos_save_tests_" + Guid.NewGuid().ToString("N"));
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
        public void NewProfileHasDefaultCoinsAndOneUnlockedLevel()
        {
            JsonSaveService service = new JsonSaveService(_directory, 12);

            Assert.AreEqual(150, service.Data.coins);
            Assert.AreEqual(1, service.Data.unlockedLevels);
            Assert.AreEqual(SaveData.CurrentSchemaVersion, service.Data.schemaVersion);
            Assert.AreEqual(12, service.Data.stars.Length);
            Assert.AreEqual(12, service.Data.bestChaos.Length);
        }

        [Test]
        public void SaveThenLoadRoundTripsEveryField()
        {
            JsonSaveService writer = new JsonSaveService(_directory, 12);
            writer.Data.coins = 725;
            writer.Data.xp = 1400;
            writer.Data.unlockedLevels = 6;
            writer.Data.stars[2] = 3;
            writer.Data.bestChaos[2] = 410;
            writer.Data.selectedSkin = "Pirate";
            writer.Data.ownedSkins.Add("Pirate");
            writer.Data.soundEnabled = false;
            writer.Data.tutorialComplete = true;
            writer.Data.totalPranks = 88;
            writer.Data.sensitivity = 1.4f;
            writer.Data.reduceMotion = true;
            writer.Data.reviewPromptShown = true;
            writer.Data.largeText = true;
            writer.Data.colorBlindSafe = true;
            writer.Save();

            JsonSaveService reader = new JsonSaveService(_directory, 12);
            reader.Load();

            Assert.AreEqual(725, reader.Data.coins);
            Assert.AreEqual(1400, reader.Data.xp);
            Assert.AreEqual(6, reader.Data.unlockedLevels);
            Assert.AreEqual(3, reader.Data.stars[2]);
            Assert.AreEqual(410, reader.Data.bestChaos[2]);
            Assert.AreEqual("Pirate", reader.Data.selectedSkin);
            CollectionAssert.Contains(reader.Data.ownedSkins, "Pirate");
            Assert.IsFalse(reader.Data.soundEnabled);
            Assert.IsTrue(reader.Data.tutorialComplete);
            Assert.AreEqual(88, reader.Data.totalPranks);
            Assert.AreEqual(1.4f, reader.Data.sensitivity, 0.0001f);
            Assert.IsTrue(reader.Data.reduceMotion);
            Assert.IsTrue(reader.Data.reviewPromptShown);
            Assert.IsTrue(reader.Data.largeText);
            Assert.IsTrue(reader.Data.colorBlindSafe);
        }

        [Test]
        public void LoadingMissingFileLeavesDefaults()
        {
            JsonSaveService service = new JsonSaveService(_directory, 12);
            service.Load();

            Assert.AreEqual(150, service.Data.coins);
            Assert.AreEqual(1, service.Data.unlockedLevels);
        }

        [Test]
        public void EnsureShapeGrowsArraysAndKeepsExistingStars()
        {
            SaveData data = new SaveData();
            data.EnsureShape(4);
            data.stars[3] = 2;

            data.EnsureShape(6);

            Assert.AreEqual(6, data.stars.Length);
            Assert.AreEqual(6, data.bestChaos.Length);
            Assert.AreEqual(2, data.stars[3]);
            Assert.AreEqual(0, data.stars[5]);
        }

        [Test]
        public void EnsureShapeShrinksArraysAndClampsUnlockedLevels()
        {
            SaveData data = new SaveData { unlockedLevels = 10 };
            data.EnsureShape(3);

            Assert.AreEqual(3, data.stars.Length);
            Assert.AreEqual(3, data.unlockedLevels);
        }

        [Test]
        public void EnsureShapeRestoresClassicSkin()
        {
            SaveData data = new SaveData { ownedSkins = new System.Collections.Generic.List<string>() };
            data.EnsureShape(12);

            Assert.AreEqual(1, data.ownedSkins.Count);
            Assert.AreEqual("Classic", data.ownedSkins[0]);
        }

        [Test]
        public void EnsureShapeTreatsZeroLevelsAsOne()
        {
            SaveData data = new SaveData();
            data.EnsureShape(0);

            Assert.AreEqual(1, data.stars.Length);
            Assert.AreEqual(1, data.unlockedLevels);
        }

        [Test]
        public void LegacyProfileIsMigratedAndClamped()
        {
            string legacy = "{\"schemaVersion\":1,\"coins\":-40,\"sensitivity\":0.0," +
                            "\"stars\":[3],\"bestChaos\":[90],\"unlockedLevels\":99}";
            File.WriteAllText(Path.Combine(_directory, "zoo_chaos_save.json"), legacy);

            JsonSaveService service = new JsonSaveService(_directory, 12);
            service.Load();

            Assert.AreEqual(SaveData.CurrentSchemaVersion, service.Data.schemaVersion);
            Assert.AreEqual(0, service.Data.coins);
            Assert.AreEqual(1f, service.Data.sensitivity, 0.0001f);
            Assert.AreEqual(3, service.Data.stars[0]);
            Assert.AreEqual(90, service.Data.bestChaos[0]);
            Assert.AreEqual(12, service.Data.stars.Length);
            Assert.AreEqual(12, service.Data.unlockedLevels);
        }

        [Test]
        public void Version2ProfileDefaultsReduceMotionToOff()
        {
            string legacy = "{\"schemaVersion\":2,\"coins\":500,\"sensitivity\":0.0," +
                            "\"tutorialComplete\":true}";
            File.WriteAllText(Path.Combine(_directory, "zoo_chaos_save.json"), legacy);

            JsonSaveService service = new JsonSaveService(_directory, 12);
            service.Load();

            Assert.AreEqual(SaveData.CurrentSchemaVersion, service.Data.schemaVersion);
            Assert.AreEqual(500, service.Data.coins);
            Assert.IsTrue(service.Data.tutorialComplete);
            Assert.IsFalse(service.Data.reduceMotion, "Profiles from before the toggle should keep full motion.");
            Assert.AreEqual(1f, service.Data.sensitivity, 0.0001f);
        }

        [Test]
        public void Version6ProfileDefaultsAccessibilityAndReviewState()
        {
            string legacy = "{\"schemaVersion\":6,\"coins\":300,\"tutorialComplete\":true}";
            File.WriteAllText(Path.Combine(_directory, "zoo_chaos_save.json"), legacy);

            JsonSaveService service = new JsonSaveService(_directory, 12);
            service.Load();

            Assert.AreEqual(SaveData.CurrentSchemaVersion, service.Data.schemaVersion);
            Assert.AreEqual(300, service.Data.coins);
            Assert.IsFalse(service.Data.reviewPromptShown);
            Assert.IsFalse(service.Data.largeText);
            Assert.IsFalse(service.Data.colorBlindSafe);
        }

        [Test]
        public void OutOfRangeSettingsAreClampedOnLoad()
        {
            string profile = "{\"schemaVersion\":3,\"sensitivity\":9.0,\"quality\":7}";
            File.WriteAllText(Path.Combine(_directory, "zoo_chaos_save.json"), profile);

            JsonSaveService service = new JsonSaveService(_directory, 12);
            service.Load();

            Assert.AreEqual(1.55f, service.Data.sensitivity, 0.0001f);
            Assert.AreEqual(2, service.Data.quality);
        }

        [Test]
        public void CorruptPrimaryFallsBackToBackup()
        {
            JsonSaveService writer = new JsonSaveService(_directory, 12);
            writer.Data.coins = 100;
            writer.Save();
            writer.Data.coins = 200;
            writer.Save();

            string primary = writer.SavePath;
            File.WriteAllText(primary, "{ this is not valid json");

            JsonSaveService reader = new JsonSaveService(_directory, 12);
            reader.Load();

            Assert.AreEqual(100, reader.Data.coins);
        }

        [Test]
        public void ResetRestoresDefaultsAndPersists()
        {
            JsonSaveService service = new JsonSaveService(_directory, 12);
            service.Data.coins = 999;
            service.Data.unlockedLevels = 7;
            service.Save();

            service.Reset();
            Assert.AreEqual(150, service.Data.coins);
            Assert.AreEqual(1, service.Data.unlockedLevels);

            JsonSaveService reloaded = new JsonSaveService(_directory, 12);
            reloaded.Load();
            Assert.AreEqual(150, reloaded.Data.coins);
            Assert.AreEqual(1, reloaded.Data.unlockedLevels);
        }

        [Test]
        public void SaveWritesReadableJsonToExpectedPath()
        {
            JsonSaveService service = new JsonSaveService(_directory, 12);
            service.Data.coins = 321;
            service.Save();

            Assert.IsTrue(File.Exists(service.SavePath));
            StringAssert.Contains("\"coins\": 321", File.ReadAllText(service.SavePath));
        }

        [Test]
        public void NewProfileStartsWithAnEmptyGoldenBananaArray()
        {
            JsonSaveService service = new JsonSaveService(_directory, 12);

            Assert.AreEqual(SaveData.CurrentSchemaVersion, service.Data.schemaVersion);
            Assert.AreEqual(12, service.Data.goldenBananas.Length);
            CollectionAssert.DoesNotContain(service.Data.goldenBananas, true);
        }

        [Test]
        public void GoldenBananaFlagsRoundTripThroughSave()
        {
            JsonSaveService writer = new JsonSaveService(_directory, 12);
            writer.Data.goldenBananas[4] = true;
            writer.Data.goldenBananas[11] = true;
            writer.Save();

            JsonSaveService reader = new JsonSaveService(_directory, 12);
            reader.Load();

            Assert.AreEqual(12, reader.Data.goldenBananas.Length);
            Assert.IsTrue(reader.Data.goldenBananas[4]);
            Assert.IsTrue(reader.Data.goldenBananas[11]);
            Assert.IsFalse(reader.Data.goldenBananas[0]);
        }

        [Test]
        public void EnsureShapeResizesGoldenBananasAndKeepsCollectedFlags()
        {
            SaveData data = new SaveData();
            data.EnsureShape(4);
            data.goldenBananas[2] = true;

            data.EnsureShape(6);
            Assert.AreEqual(6, data.goldenBananas.Length);
            Assert.IsTrue(data.goldenBananas[2], "Growing the array dropped a collected banana.");
            Assert.IsFalse(data.goldenBananas[5]);

            data.EnsureShape(3);
            Assert.AreEqual(3, data.goldenBananas.Length);
            Assert.IsTrue(data.goldenBananas[2], "Shrinking the array dropped a kept banana.");
        }

        [Test]
        public void Version3ProfileMigratesToSizedGoldenBananaArray()
        {
            string legacy = "{\"schemaVersion\":3,\"coins\":420,\"stars\":[2],\"bestChaos\":[150]}";
            File.WriteAllText(Path.Combine(_directory, "zoo_chaos_save.json"), legacy);

            JsonSaveService service = new JsonSaveService(_directory, 12);
            service.Load();

            Assert.AreEqual(SaveData.CurrentSchemaVersion, service.Data.schemaVersion);
            Assert.AreEqual(12, service.Data.goldenBananas.Length);
            CollectionAssert.DoesNotContain(service.Data.goldenBananas, true,
                "A pre-v4 profile should not inherit collected bananas.");
            Assert.AreEqual(2, service.Data.stars[0]);
            Assert.AreEqual(150, service.Data.bestChaos[0]);
        }
    }
}
