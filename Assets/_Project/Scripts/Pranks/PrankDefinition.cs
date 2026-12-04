using System;
using UnityEngine;

namespace ZooChaos.Pranks
{
    public enum PrankType
    {
        BananaPeel,
        SignSwap,
        WaterSplash,
        FakeSnake,
        NoiseMaker,
        BucketDrop,
        WhoopeeCushion,
        FoodCartTip,
        Sprinkler,
        BalloonPop
    }

    public enum NpcReactionType
    {
        Slip,
        Scream,
        Soaked,
        Dizzy
    }

    /// <summary>Tunable prank data. Runtime behaviour switches on Type; assets only carry values.</summary>
    [CreateAssetMenu(fileName = "Prank", menuName = "Monkey Prank/Prank Definition")]
    public sealed class PrankDefinition : ScriptableObject
    {
        public string id = "banana_peel";
        public string displayName = "Banana Peel";
        public PrankType type = PrankType.BananaPeel;
        [TextArea] public string description = "A classic slip.";
        public string prompt = "Drop banana peel";

        [Header("Rules")]
        public float chaosPoints = 22f;
        public float cooldownSeconds = 12f;
        public float effectRadius = 7f;
        public NpcReactionType reaction = NpcReactionType.Slip;

        [Header("Presentation")]
        public Color effectColor = new Color(1f, 0.85f, 0.15f);
        public string sfxId = "prank";
    }
}
