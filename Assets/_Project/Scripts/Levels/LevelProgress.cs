using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>Pure progression math shared by level select, results, and tests.</summary>
    public static class LevelProgress
    {
        /// <summary>Per-requirement result shown on the win card.</summary>
        public readonly struct StarBreakdown
        {
            public StarBreakdown(
                bool star1,
                bool star2,
                bool star3,
                string secondLine,
                string thirdLine,
                string nextTip)
            {
                Star1 = star1;
                Star2 = star2;
                Star3 = star3;
                SecondLine = secondLine;
                ThirdLine = thirdLine;
                NextTip = nextTip;
            }

            public bool Star1 { get; }

            public bool Star2 { get; }

            public bool Star3 { get; }

            public string SecondLine { get; }

            public string ThirdLine { get; }

            public string NextTip { get; }
        }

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

        /// <summary>
        /// Explains every star requirement for the win card. Lines avoid glyphs
        /// because the runtime TMP font may not include check marks.
        /// </summary>
        public static StarBreakdown BuildStarBreakdown(
            int chaos,
            int star2Chaos,
            int star3Chaos,
            bool caughtAny)
        {
            int score = Mathf.Max(0, chaos);
            int secondTarget = Mathf.Max(0, star2Chaos);
            int thirdTarget = Mathf.Max(0, star3Chaos);

            bool star2 = score >= secondTarget;
            bool star3 = score >= thirdTarget && !caughtAny;
            int stars = CalculateStars(score, secondTarget, thirdTarget, caughtAny);

            string secondLine = star2
                ? $"2 STARS: chaos {secondTarget}  OK"
                : $"2 STARS: chaos {secondTarget}  ({score}/{secondTarget})";

            string thirdLine;
            if (star3)
            {
                thirdLine = $"3 STARS: chaos {thirdTarget} + no catch  OK";
            }
            else if (caughtAny)
            {
                thirdLine = "3 STARS: needs 0 catches";
            }
            else
            {
                thirdLine = $"3 STARS: chaos {thirdTarget}  ({score}/{thirdTarget})";
            }

            string nextTip;
            if (stars >= 3)
            {
                nextTip = "Perfect star run.";
            }
            else if (stars == 2 && caughtAny)
            {
                nextTip = "Next: 3 stars needs a catch-free run.";
            }
            else if (stars == 2)
            {
                nextTip = $"Next: +{Mathf.Max(0, thirdTarget - score)} chaos for 3 stars.";
            }
            else
            {
                nextTip = $"Next: +{Mathf.Max(0, secondTarget - score)} chaos for 2 stars.";
            }

            return new StarBreakdown(true, star2, star3, secondLine, thirdLine, nextTip);
        }

        /// <summary>A level is mastered only with all three stars and its banana.</summary>
        public static bool IsMastered(int stars, bool goldenBanana)
        {
            return stars >= 3 && goldenBanana;
        }

        /// <summary>Counts mastered levels, optionally capped to the level count.</summary>
        public static int TotalMastered(int[] stars, bool[] goldenBananas, int levelCount = -1)
        {
            if (stars == null || goldenBananas == null)
            {
                return 0;
            }

            int count = Mathf.Min(stars.Length, goldenBananas.Length);
            if (levelCount >= 0)
            {
                count = Mathf.Min(count, levelCount);
            }

            int total = 0;
            for (int i = 0; i < count; i++)
            {
                if (IsMastered(stars[i], goldenBananas[i]))
                {
                    total += 1;
                }
            }

            return total;
        }

        /// <summary>Formats a run duration as m:ss, clamped at zero.</summary>
        public static string FormatRunTime(float seconds)
        {
            int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return $"{total / 60}:{total % 60:00}";
        }

        /// <summary>One-line run summary shared by the win and lose cards.</summary>
        public static string FormatRunSummary(
            float seconds,
            int bestChain,
            int pranks,
            int coins,
            int caught)
        {
            return $"TIME {FormatRunTime(seconds)}  ·  BEST CHAIN x{Mathf.Max(0, bestChain)}" +
                   $"  ·  PRANKS {Mathf.Max(0, pranks)}  ·  COINS {Mathf.Max(0, coins)}" +
                   $"  ·  CAUGHT {Mathf.Max(0, caught)}";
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
