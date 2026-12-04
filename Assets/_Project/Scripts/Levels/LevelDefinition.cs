using System;
using UnityEngine;
using ZooChaos.Pranks;

namespace ZooChaos.Levels
{
    public enum ZoneTheme
    {
        Entrance,
        PettingZoo,
        Cafe,
        ReptileHouse,
        Aquarium,
        Safari
    }

    /// <summary>Per-zone signature gameplay mechanic layered on top of the base level.</summary>
    public enum LevelMechanic
    {
        None,
        GoatThief
    }

    /// <summary>Data-driven level contract. BuildTools generates one asset per level.</summary>
    [CreateAssetMenu(fileName = "Level", menuName = "Monkey Prank/Level Definition")]
    public sealed class LevelDefinition : ScriptableObject
    {
        [Header("Identity")]
        public int levelNumber = 1;
        public string displayName = "Entrance Mayhem";
        public string sceneName = "Level_01_Entrance";
        public ZoneTheme zone = ZoneTheme.Entrance;
        public WorldTheme world = WorldTheme.Auto;
        public LevelMechanic mechanic = LevelMechanic.None;

        [Header("Elite")]
        public bool eliteKeeper;

        [Header("Objective")]
        [TextArea] public string objectiveText = "Prank 5 targets";
        public int targetPranks = 5;
        public PrankType focusPrank = PrankType.SignSwap;
        public bool requireFocusPrank;
        public int focusCount = 2;
        public int requiredChaos = 100;
        public int collectTarget;

        [Header("Tutorial")]
        public bool isTutorial;
        [TextArea] public string tutorialHint = "Drag the left stick, then tap the sparkle button beside a glowing prop.";

        [Header("Pacing")]
        public float timeLimitSeconds = 150f;
        public int npcCount = 3;
        public int visitorCount = 2;
        public int coinCount = 18;

        [Header("Rewards and stars")]
        public int rewardCoins = 50;
        public int star2Chaos = 140;
        public int star3Chaos = 190;

        [Header("Layout")]
        public int seed = 1;
        public Vector3 playerSpawn = new Vector3(0f, 0f, -12f);

        /// <summary>The authored world, or the level-order fallback when left on Auto.</summary>
        public WorldTheme ResolvedWorld => WorldCatalog.Resolve(world, levelNumber, zone);

        /// <summary>Human-readable world name for level select and banners.</summary>
        public string WorldName => WorldCatalog.Get(ResolvedWorld).DisplayName;

        /// <summary>One-line objective shown in the HUD and level select.</summary>
        public string ObjectiveSummary()
        {
            return string.IsNullOrWhiteSpace(objectiveText) ? $"Prank {targetPranks} targets" : objectiveText;
        }

        private void OnValidate()
        {
            targetPranks = Mathf.Max(1, targetPranks);
            requiredChaos = Mathf.Max(1, requiredChaos);
            timeLimitSeconds = Mathf.Max(20f, timeLimitSeconds);
            npcCount = Mathf.Clamp(npcCount, 0, 8);
            visitorCount = Mathf.Clamp(visitorCount, 0, 8);
            coinCount = Mathf.Clamp(coinCount, 0, 60);
        }
    }
}
