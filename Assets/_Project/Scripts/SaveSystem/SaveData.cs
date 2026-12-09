using System;
using System.Collections.Generic;
using ZooChaos.Levels;

namespace ZooChaos.SaveSystem
{
    /// <summary>
    /// Versioned player profile. Only plain fields and lists so JsonUtility can
    /// round-trip it without custom converters.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentSchemaVersion = 7;
        public const int DefaultLevelCount = 12;

        public int schemaVersion = CurrentSchemaVersion;

        public int coins = 150;
        public int xp;
        public int unlockedLevels = 1;

        public int[] stars = new int[DefaultLevelCount];
        public int[] bestChaos = new int[DefaultLevelCount];
        public bool[] goldenBananas = new bool[DefaultLevelCount];
        public int[] upgradeLevels = new int[UpgradeCatalog.Count];

        public string selectedSkin = "Classic";
        public List<string> ownedSkins = new List<string> { "Classic" };

        public bool soundEnabled = true;
        public bool musicEnabled = true;
        public bool vibrationEnabled = true;
        public bool touchControls = true;
        public bool leftHanded;
        public bool reduceMotion;
        public bool removeAds;
        public float sensitivity = 1f;
        public int quality = 2;

        public bool tutorialComplete;
        public int totalPranks;
        public int interstitialCounter;

        /// <summary>True after the one-time neutral review prompt has been shown.</summary>
        public bool reviewPromptShown;
        public bool largeText;
        public bool colorBlindSafe;

        /// <summary>UTC date key ("yyyy-MM-dd") of the last rewarded daily clear.</summary>
        public string lastDailyDate = string.Empty;
        public int dailyStreak;
        public int dailyBest;

        /// <summary>Keeps arrays in step with the level count after content updates.</summary>
        public void EnsureShape(int levelCount = DefaultLevelCount)
        {
            levelCount = Math.Max(1, levelCount);
            stars = Resize(stars, levelCount);
            bestChaos = Resize(bestChaos, levelCount);
            goldenBananas = Resize(goldenBananas, levelCount);
            upgradeLevels = Resize(upgradeLevels, UpgradeCatalog.Count);
            for (int i = 0; i < upgradeLevels.Length; i++)
            {
                upgradeLevels[i] = Math.Max(0, Math.Min(UpgradeCatalog.MaxTier, upgradeLevels[i]));
            }

            if (ownedSkins == null)
            {
                ownedSkins = new List<string> { "Classic" };
            }

            if (!ownedSkins.Contains("Classic"))
            {
                ownedSkins.Insert(0, "Classic");
            }

            if (lastDailyDate == null)
            {
                lastDailyDate = string.Empty;
            }

            dailyStreak = Math.Max(0, dailyStreak);
            dailyBest = Math.Max(0, dailyBest);
            unlockedLevels = Math.Max(1, Math.Min(unlockedLevels, levelCount));
        }

        private static int[] Resize(int[] source, int size)
        {
            if (source != null && source.Length == size)
            {
                return source;
            }

            int[] result = new int[size];
            if (source != null)
            {
                Array.Copy(source, result, Math.Min(source.Length, size));
            }

            return result;
        }

        private static bool[] Resize(bool[] source, int size)
        {
            if (source != null && source.Length == size)
            {
                return source;
            }

            bool[] result = new bool[size];
            if (source != null)
            {
                Array.Copy(source, result, Math.Min(source.Length, size));
            }

            return result;
        }
    }
}
