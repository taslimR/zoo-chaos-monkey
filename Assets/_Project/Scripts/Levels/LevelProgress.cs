using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>Pure progression math shared by level select, results, and tests.</summary>
    public static class LevelProgress
    {
        /// <summary>
        /// Stars follow chaos thresholds. Flawless (never caught) is required for
        /// the third star so stealth remains part of the challenge.
        /// </summary>
        public static int CalculateStars(int chaosScore, int star2, int star3, bool caughtAny)
        {
            if (chaosScore >= star3 && !caughtAny)
            {
                return 3;
            }

            if (chaosScore >= star2)
            {
                return 2;
            }

            return 1;
        }

        public static bool IsUnlocked(int unlockedLevels, int index)
        {
            return index >= 0 && index < Mathf.Max(1, unlockedLevels);
        }

        public static int TotalStars(int[] stars)
        {
            if (stars == null)
            {
                return 0;
            }

            int total = 0;
            for (int i = 0; i < stars.Length; i++)
            {
                total += Mathf.Clamp(stars[i], 0, 3);
            }

            return total;
        }

        public static int MaxStars(int levelCount)
        {
            return Mathf.Max(0, levelCount) * 3;
        }

        /// <summary>Exact star-rule line shared by level select and the win panel.</summary>
        public static string StarRuleText(int star2Chaos, int star3Chaos)
        {
            return $"2 stars: chaos {star2Chaos} - 3 stars: chaos {star3Chaos} and never caught";
        }

        /// <summary>Counts the Golden Banana flags, optionally capped to the level count.</summary>
        public static int TotalGoldenBananas(bool[] goldenBananas, int levelCount = -1)
        {
            if (goldenBananas == null)
            {
                return 0;
            }

            int count = levelCount >= 0
                ? Mathf.Min(levelCount, goldenBananas.Length)
                : goldenBananas.Length;

            int total = 0;
            for (int i = 0; i < count; i++)
            {
                if (goldenBananas[i])
                {
                    total += 1;
                }
            }

            return total;
        }

        public static int NextLevelIndex(int currentIndex, int levelCount)
        {
            int next = currentIndex + 1;
            return next < levelCount ? next : -1;
        }

        public static int PlayerLevel(int xp, int xpPerLevel = 500)
        {
            xpPerLevel = Mathf.Max(1, xpPerLevel);
            return 1 + Mathf.Max(0, xp) / xpPerLevel;
        }

        public static float PlayerLevelProgress(int xp, int xpPerLevel = 500)
        {
            xpPerLevel = Mathf.Max(1, xpPerLevel);
            return Mathf.Clamp01((Mathf.Max(0, xp) % xpPerLevel) / (float)xpPerLevel);
        }
    }
}
