using System;
using UnityEngine;
using ZooChaos.SaveSystem;

namespace ZooChaos.Levels
{
    /// <summary>Fixed modifier pool used by the offline daily challenge.</summary>
    public enum DailyModifier
    {
        ShortTimer,
        ExtraKeeper,
        DoubleCoins,
        FocusPrankOnly
    }

    /// <summary>
    /// Deterministic daily challenge for a UTC date. The same date always
    /// produces the same seed, level, and two distinct modifiers.
    /// </summary>
    public readonly struct DailyChallengePlan
    {
        public DailyChallengePlan(
            DateTime utcDate,
            string dateKey,
            int seed,
            int levelIndex,
            DailyModifier firstModifier,
            DailyModifier secondModifier)
        {
            UtcDate = utcDate.Date;
            DateKey = dateKey ?? string.Empty;
            Seed = seed;
            LevelIndex = levelIndex;
            FirstModifier = firstModifier;
            SecondModifier = secondModifier;
        }

        public DateTime UtcDate { get; }

        public string DateKey { get; }

        public int Seed { get; }

        public int LevelIndex { get; }

        public DailyModifier FirstModifier { get; }

        public DailyModifier SecondModifier { get; }

        public bool IsValid => !string.IsNullOrEmpty(DateKey) && LevelIndex >= 0;

        public bool Has(DailyModifier modifier)
        {
            return FirstModifier == modifier || SecondModifier == modifier;
        }

        public string ModifierSummary()
        {
            return DailyChallenge.ModifierName(FirstModifier) + " + " +
                   DailyChallenge.ModifierName(SecondModifier);
        }
    }

    /// <summary>
    /// Pure daily challenge generation and progress rules. Everything here is
    /// static so EditMode tests can exercise dates without a running scene.
    /// </summary>
    public static class DailyChallenge
    {
        public const string DateFormat = "yyyy-MM-dd";
        public const float ShortTimerScale = 0.8f;
        public const int ExtraKeeperCount = 1;
        public const int DoubleCoinMultiplier = 2;
        public const int CompletionRewardCoins = 100;
        public const int CompletionRewardXp = 100;

        public static readonly DailyModifier[] Modifiers =
        {
            DailyModifier.ShortTimer,
            DailyModifier.ExtraKeeper,
            DailyModifier.DoubleCoins,
            DailyModifier.FocusPrankOnly
        };

        /// <summary>Builds the plan for a UTC date, clamped to the available levels.</summary>
        public static DailyChallengePlan For(DateTime utcDate, int levelCount)
        {
            DateTime date = utcDate.Date;
            string dateKey = DateKey(date);
            int seed = SeedFor(date);
            int count = Mathf.Max(1, levelCount);
            int levelIndex = seed % count;
            int first = seed % Modifiers.Length;
            int second = (seed / Modifiers.Length) % Modifiers.Length;
            if (second == first)
            {
                second = (second + 1) % Modifiers.Length;
            }

            return new DailyChallengePlan(date, dateKey, seed, levelIndex,
                Modifiers[first], Modifiers[second]);
        }

        /// <summary>Today's plan in UTC.</summary>
        public static DailyChallengePlan Today(int levelCount)
        {
            return For(DateTime.UtcNow, levelCount);
        }

        /// <summary>
        /// Stable hash of the calendar date. It avoids string.GetHashCode so the
        /// same seed survives process restarts and platform changes.
        /// </summary>
        public static int SeedFor(DateTime utcDate)
        {
            DateTime date = utcDate.Date;
            int ymd = date.Year * 10000 + date.Month * 100 + date.Day;
            unchecked
            {
                uint value = (uint)ymd ^ 0x9E3779B9u;
                value ^= value >> 16;
                value *= 0x85EBCA6Bu;
                value ^= value >> 13;
                value *= 0xC2B2AE35u;
                value ^= value >> 16;
                int seed = (int)(value & 0x7FFFFFFF);
                return seed == 0 ? 1 : seed;
            }
        }

        public static string DateKey(DateTime utcDate)
        {
            return utcDate.Date.ToString(DateFormat, System.Globalization.CultureInfo.InvariantCulture);
        }

        public static string ModifierName(DailyModifier modifier)
        {
            switch (modifier)
            {
                case DailyModifier.ShortTimer:
                    return "SHORT TIMER";
                case DailyModifier.ExtraKeeper:
                    return "EXTRA KEEPER";
                case DailyModifier.DoubleCoins:
                    return "DOUBLE COINS";
                case DailyModifier.FocusPrankOnly:
                    return "FOCUS PRANKS ONLY";
                default:
                    return modifier.ToString();
            }
        }

        /// <summary>Applies the plan's two modifiers to a clone owned by the level run.</summary>
        public static void ApplyModifiers(LevelDefinition definition, DailyChallengePlan plan)
        {
            if (definition == null || !plan.IsValid)
            {
                return;
            }

            ApplyModifier(definition, plan.FirstModifier);
            ApplyModifier(definition, plan.SecondModifier);
        }

        public static void ApplyModifier(LevelDefinition definition, DailyModifier modifier)
        {
            if (definition == null)
            {
                return;
            }

            switch (modifier)
            {
                case DailyModifier.ShortTimer:
                    definition.timeLimitSeconds = Mathf.Max(20f, definition.timeLimitSeconds * ShortTimerScale);
                    break;
                case DailyModifier.ExtraKeeper:
                    definition.npcCount = Mathf.Clamp(definition.npcCount + ExtraKeeperCount, 0, 8);
                    break;
                case DailyModifier.DoubleCoins:
                    definition.rewardCoins = Mathf.Max(0, definition.rewardCoins * DoubleCoinMultiplier);
                    break;
                case DailyModifier.FocusPrankOnly:
                    definition.requireFocusPrank = true;
                    definition.focusCount = Mathf.Max(1, definition.targetPranks);
                    break;
            }
        }
    }

    /// <summary>Outcome of one daily run, used by the HUD and analytics.</summary>
    public readonly struct DailyRunResult
    {
        public DailyRunResult(
            bool isDailyRun,
            bool won,
            bool rewarded,
            int streak,
            int best,
            int bonusCoins,
            int bonusXp)
        {
            IsDailyRun = isDailyRun;
            Won = won;
            Rewarded = rewarded;
            Streak = streak;
            Best = best;
            BonusCoins = bonusCoins;
            BonusXp = bonusXp;
        }

        public bool IsDailyRun { get; }

        public bool Won { get; }

        public bool Rewarded { get; }

        public int Streak { get; }

        public int Best { get; }

        public int BonusCoins { get; }

        public int BonusXp { get; }
    }

    /// <summary>
    /// Pure save mutation for daily streaks. A clear updates the streak and
    /// best once per UTC day; later retries stay best-effort only.
    /// </summary>
    public static class DailyChallengeProgress
    {
        public static bool HasRewardedToday(SaveData save, DateTime utcDate)
        {
            return save != null &&
                   string.Equals(save.lastDailyDate, DailyChallenge.DateKey(utcDate),
                       StringComparison.Ordinal);
        }

        public static DailyRunResult RecordWin(SaveData save, DateTime utcDate, int chaos)
        {
            if (save == null)
            {
                return default;
            }

            string dateKey = DailyChallenge.DateKey(utcDate);
            bool alreadyRewarded = HasRewardedToday(save, utcDate);
            int streak = Mathf.Max(0, save.dailyStreak);
            if (!alreadyRewarded)
            {
                bool consecutive = string.Equals(save.lastDailyDate,
                    DailyChallenge.DateKey(utcDate.AddDays(-1)), StringComparison.Ordinal);
                streak = consecutive ? streak + 1 : 1;
                save.lastDailyDate = dateKey;
                save.dailyStreak = streak;
            }

            int best = Mathf.Max(Mathf.Max(0, save.dailyBest), Mathf.Max(0, chaos));
            save.dailyBest = best;

            return new DailyRunResult(
                true,
                true,
                !alreadyRewarded,
                streak,
                best,
                alreadyRewarded ? 0 : DailyChallenge.CompletionRewardCoins,
                alreadyRewarded ? 0 : DailyChallenge.CompletionRewardXp);
        }

        public static DailyRunResult RecordLoss(SaveData save, DateTime utcDate, int chaos)
        {
            if (save == null)
            {
                return default;
            }

            int best = Mathf.Max(Mathf.Max(0, save.dailyBest), Mathf.Max(0, chaos));
            save.dailyBest = best;

            return new DailyRunResult(
                true,
                false,
                false,
                Mathf.Max(0, save.dailyStreak),
                best,
                0,
                0);
        }
    }
}
