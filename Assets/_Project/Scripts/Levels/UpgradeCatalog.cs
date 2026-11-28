using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>Every permanent upgrade the coin + XP shop sells.</summary>
    public enum UpgradeKind
    {
        ComboWindow,
        PrankCooldown,
        CoinMagnet,
        ThrowCooldown,
        SneakDetection,
        ExtraLife
    }

    /// <summary>Static description of one upgrade line.</summary>
    public sealed class UpgradeDefinition
    {
        public UpgradeDefinition(string id, string displayName, UpgradeKind kind)
        {
            Id = id;
            DisplayName = displayName;
            Kind = kind;
        }

        public string Id { get; }

        public string DisplayName { get; }

        public UpgradeKind Kind { get; }
    }

    /// <summary>
    /// Pure upgrade catalogue and effect maths shared by the shop, the save
    /// system, and level setup. Three tiers per upgrade cost 200 / 450 / 900
    /// coins and unlock at player levels 1 / 3 / 5.
    /// </summary>
    public static class UpgradeCatalog
    {
        public const int MaxTier = 3;

        public static readonly int[] TierCosts = { 200, 450, 900 };
        public static readonly int[] TierLevels = { 1, 3, 5 };

        public const float ComboWindowPerTier = 0.5f;
        public const float PrankCooldownReductionPerTier = 0.1f;
        public const float CoinMagnetPerTier = 0.5f;
        public const float ThrowCooldownReductionPerTier = 0.15f;
        public const float SneakDetectionReductionPerTier = 0.1f;

        private static readonly UpgradeDefinition[] Definitions =
        {
            new UpgradeDefinition("combo_window", "COMBO WINDOW", UpgradeKind.ComboWindow),
            new UpgradeDefinition("prank_cooldown", "PRANK COOLDOWN", UpgradeKind.PrankCooldown),
            new UpgradeDefinition("coin_magnet", "COIN MAGNET", UpgradeKind.CoinMagnet),
            new UpgradeDefinition("throw_cooldown", "THROW COOLDOWN", UpgradeKind.ThrowCooldown),
            new UpgradeDefinition("sneak_detection", "SNEAK DETECTION", UpgradeKind.SneakDetection),
            new UpgradeDefinition("extra_life", "EXTRA LIFE", UpgradeKind.ExtraLife)
        };

        /// <summary>All upgrade definitions in shop order.</summary>
        public static IReadOnlyList<UpgradeDefinition> All => Definitions;

        public static int Count => Definitions.Length;

        public static UpgradeDefinition Get(int index)
        {
            return index >= 0 && index < Definitions.Length ? Definitions[index] : null;
        }

        public static bool TryGet(string id, out UpgradeDefinition definition)
        {
            definition = null;
            int index = IndexOf(id);
            if (index < 0)
            {
                return false;
            }

            definition = Definitions[index];
            return true;
        }

        public static int IndexOf(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return -1;
            }

            for (int i = 0; i < Definitions.Length; i++)
            {
                if (string.Equals(Definitions[i].Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        public static int IndexOf(UpgradeKind kind)
        {
            for (int i = 0; i < Definitions.Length; i++)
            {
                if (Definitions[i].Kind == kind)
                {
                    return i;
                }
            }

            return -1;
        }

        /// <summary>Coin cost of the given 1-based tier, or 0 when out of range.</summary>
        public static int CostForTier(int tier)
        {
            return tier >= 1 && tier <= MaxTier ? TierCosts[tier - 1] : 0;
        }

        /// <summary>Player level required to buy the given 1-based tier.</summary>
        public static int RequiredLevelForTier(int tier)
        {
            return tier >= 1 && tier <= MaxTier ? TierLevels[tier - 1] : int.MaxValue;
        }

        /// <summary>Reads a saved tier, clamped to the valid range.</summary>
        public static int GetTier(int[] levels, int index)
        {
            if (levels == null || index < 0 || index >= levels.Length)
            {
                return 0;
            }

            return Mathf.Clamp(levels[index], 0, MaxTier);
        }

        public static int GetTier(int[] levels, UpgradeKind kind)
        {
            return GetTier(levels, IndexOf(kind));
        }

        public static float ComboWindowBonus(int tier)
        {
            return Mathf.Clamp(tier, 0, MaxTier) * ComboWindowPerTier;
        }

        public static float PrankCooldownMultiplier(int tier)
        {
            return Mathf.Clamp(1f - Mathf.Clamp(tier, 0, MaxTier) * PrankCooldownReductionPerTier, 0.1f, 1f);
        }

        public static float CoinMagnetBonus(int tier)
        {
            return Mathf.Clamp(tier, 0, MaxTier) * CoinMagnetPerTier;
        }

        public static float ThrowCooldownMultiplier(int tier)
        {
            return Mathf.Clamp(1f - Mathf.Clamp(tier, 0, MaxTier) * ThrowCooldownReductionPerTier, 0.1f, 1f);
        }

        public static float SneakDetectionMultiplier(int tier)
        {
            return Mathf.Clamp(1f - Mathf.Clamp(tier, 0, MaxTier) * SneakDetectionReductionPerTier, 0.1f, 1f);
        }

        /// <summary>Extra starting lives. The bonus arrives at tier 2 and caps at +1.</summary>
        public static int BonusLives(int tier)
        {
            return Mathf.Clamp(tier, 0, MaxTier) >= 2 ? 1 : 0;
        }

        /// <summary>Player-facing effect line for a tier.</summary>
        public static string EffectText(int index, int tier)
        {
            UpgradeDefinition definition = Get(index);
            if (definition == null)
            {
                return string.Empty;
            }

            int clamped = Mathf.Clamp(tier, 0, MaxTier);
            switch (definition.Kind)
            {
                case UpgradeKind.ComboWindow:
                    return $"Combo window +{ComboWindowBonus(clamped):0.0} s";
                case UpgradeKind.PrankCooldown:
                    return $"Prank cooldown -{clamped * 10}%";
                case UpgradeKind.CoinMagnet:
                    return $"Coin magnet +{CoinMagnetBonus(clamped):0.0} m";
                case UpgradeKind.ThrowCooldown:
                    return $"Throw cooldown -{clamped * 15}%";
                case UpgradeKind.SneakDetection:
                    return $"Sneak detection -{clamped * 10}%";
                default:
                    return clamped >= 2 ? "Starting lives +1" : "Tier 2: +1 starting life";
            }
        }

        /// <summary>
        /// Why the next tier cannot be bought, or an empty string when it can.
        /// Level gates are reported before coin shortages so the card explains
        /// the real blocker.
        /// </summary>
        public static string LockReason(int index, int currentTier, int playerLevel, int coins)
        {
            CanBuy(index, currentTier, playerLevel, coins, out string reason);
            return reason;
        }

        public static bool CanBuy(int index, int currentTier, int playerLevel, int coins, out string reason)
        {
            reason = string.Empty;
            if (index < 0 || index >= Definitions.Length)
            {
                reason = "Unknown upgrade";
                return false;
            }

            currentTier = Mathf.Clamp(currentTier, 0, MaxTier);
            if (currentTier >= MaxTier)
            {
                reason = "Max tier reached";
                return false;
            }

            int nextTier = currentTier + 1;
            int requiredLevel = RequiredLevelForTier(nextTier);
            if (playerLevel < requiredLevel)
            {
                reason = $"Reach player level {requiredLevel}";
                return false;
            }

            int cost = CostForTier(nextTier);
            if (coins < cost)
            {
                reason = $"Need {cost - coins} more coins";
                return false;
            }

            return true;
        }
    }
}
