using UnityEngine;

namespace ZooChaos.Pranks
{
    /// <summary>Lookup table for prank tuning assets.</summary>
    [CreateAssetMenu(fileName = "PrankDatabase", menuName = "Monkey Prank/Prank Database")]
    public sealed class PrankDatabase : ScriptableObject
    {
        public PrankDefinition[] pranks = new PrankDefinition[0];

        public PrankDefinition Find(PrankType type)
        {
            if (pranks == null)
            {
                return null;
            }

            for (int i = 0; i < pranks.Length; i++)
            {
                if (pranks[i] != null && pranks[i].type == type)
                {
                    return pranks[i];
                }
            }

            return null;
        }
    }
}
