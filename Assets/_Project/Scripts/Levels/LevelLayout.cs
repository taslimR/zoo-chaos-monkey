using System.Collections.Generic;
using UnityEngine;
using ZooChaos.Pranks;

namespace ZooChaos.Levels
{
    /// <summary>Everything LevelController needs after the geometry pass runs.</summary>
    public sealed class LevelLayout
    {
        public Vector3 PlayerSpawn;
        public Vector3 Checkpoint;
        public Bounds PlayableArea;
        public readonly List<NpcSpawn> Npcs = new List<NpcSpawn>();
        public readonly List<PrankTarget> Targets = new List<PrankTarget>();
        public int Coins;
        public GoldenBanana GoldenBanana;
    }
}
