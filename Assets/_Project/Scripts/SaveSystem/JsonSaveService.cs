using System;
using System.IO;
using UnityEngine;
using ZooChaos.Core;
using ZooChaos.Levels;

namespace ZooChaos.SaveSystem
{
    /// <summary>
    /// JSON profile storage under Application.persistentDataPath. Writes a temp
    /// file and replaces the live file only after serialization succeeds, so a
    /// crash mid-save cannot leave a truncated profile.
    /// </summary>
    public sealed class JsonSaveService : ISaveService
    {
        private const string FileName = "zoo_chaos_save.json";
        private const string BackupName = "zoo_chaos_save.bak";

        private readonly string _path;
        private readonly string _backupPath;
        private readonly int _levelCount;

        public SaveData Data { get; private set; }

        /// <summary>Full path of the live profile file.</summary>
        public string SavePath => _path;

        /// <summary>Full path of the rolling backup file.</summary>
        public string BackupPath => _backupPath;

        /// <summary>Creates a service that stores the profile under <see cref="Application.persistentDataPath"/>.</summary>
        public JsonSaveService(int levelCount = SaveData.DefaultLevelCount)
            : this(Application.persistentDataPath, levelCount)
        {
        }

        /// <summary>Creates a service rooted at an explicit directory. Used by tests and tools.</summary>
        public JsonSaveService(string directory, int levelCount = SaveData.DefaultLevelCount)
        {
            _levelCount = levelCount;
            _path = Path.Combine(directory, FileName);
            _backupPath = Path.Combine(directory, BackupName);
            Data = new SaveData();
            Data.EnsureShape(_levelCount);
        }

        public void Load()
        {
            Data = ReadFile(_path) ?? ReadFile(_backupPath) ?? new SaveData();
            Migrate(Data);
            Data.EnsureShape(_levelCount);
        }

        public void Save()
        {
            try
            {
                Data.EnsureShape(_levelCount);
                string json = JsonUtility.ToJson(Data, true);
                string directory = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string temp = _path + ".tmp";
                File.WriteAllText(temp, json);

                if (File.Exists(_path))
                {
                    File.Replace(temp, _path, _backupPath);
                }
                else
                {
                    File.Move(temp, _path);
                }
            }
            catch (Exception exception)
            {
                Debug.LogError($"ZooChaos: could not save profile. {exception.Message}");
            }
        }

        public void Reset()
        {
            try
            {
                if (File.Exists(_path))
                {
                    File.Delete(_path);
                }

                if (File.Exists(_backupPath))
                {
                    File.Delete(_backupPath);
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"ZooChaos: could not delete save files. {exception.Message}");
            }

            Data = new SaveData();
            Data.EnsureShape(_levelCount);
            Save();
        }

        private static SaveData ReadFile(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return null;
                }

                string json = File.ReadAllText(path);
                return string.IsNullOrWhiteSpace(json) ? null : JsonUtility.FromJson<SaveData>(json);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"ZooChaos: could not read save at {path}. {exception.Message}");
                return null;
            }
        }

        private static void Migrate(SaveData data)
        {
            if (data.schemaVersion < 2)
            {
                if (data.coins < 0)
                {
                    data.coins = 0;
                }

                if (data.sensitivity <= 0f)
                {
                    data.sensitivity = 1f;
                }
            }

            if (data.schemaVersion < 3)
            {
                // Reduce motion is new in v3. Profiles from before the toggle
                // existed keep the traditional animated presentation.
                data.reduceMotion = false;
            }

            if (data.schemaVersion < 4)
            {
                // Golden bananas are new in v4. EnsureShape sizes the array;
                // this only makes sure a legacy profile never carries a null list.
                data.goldenBananas = data.goldenBananas ?? new bool[SaveData.DefaultLevelCount];
            }

            if (data.schemaVersion < 5)
            {
                // Permanent upgrades are new in v5. EnsureShape sizes and clamps
                // the array; this only protects against a null list.
                data.upgradeLevels = data.upgradeLevels ?? new int[UpgradeCatalog.Count];
            }

            if (data.schemaVersion < 6)
            {
                // Daily challenge state is new in v6. Older profiles start with
                // no streak and no best score, and negative values are clamped.
                data.lastDailyDate = data.lastDailyDate ?? string.Empty;
                data.dailyStreak = Mathf.Max(0, data.dailyStreak);
                data.dailyBest = Mathf.Max(0, data.dailyBest);
            }

            if (data.schemaVersion < 7)
            {
                // Accessibility preferences and the one-time review prompt are
                // new in v7. Missing JSON fields already default to false.
                data.reviewPromptShown = false;
                data.largeText = false;
                data.colorBlindSafe = false;
            }

            data.sensitivity = Mathf.Clamp(data.sensitivity <= 0f ? 1f : data.sensitivity, 0.5f, 1.55f);
            data.quality = Mathf.Clamp(data.quality, 0, 2);
            data.schemaVersion = SaveData.CurrentSchemaVersion;
        }
    }
}
