using UnityEngine;
using ZooChaos.AI;

namespace ZooChaos.Levels
{
    /// <summary>Where an NPC starts and the route it patrols.</summary>
    public struct NpcSpawn
    {
        public NpcRole Role;
        public Vector3 Position;
        public Vector3[] Route;
        public Color Shirt;
        public Color Hair;
    }
}
