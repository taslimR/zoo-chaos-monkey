using UnityEngine;

namespace ZooChaos.Levels
{
    /// <summary>Ordered list of level assets used by level select and progression.</summary>
    [CreateAssetMenu(fileName = "LevelDatabase", menuName = "Monkey Prank/Level Database")]
    public sealed class LevelDatabase : ScriptableObject
    {
        public LevelDefinition[] levels = new LevelDefinition[0];

        public int Count => levels != null ? levels.Length : 0;

        public LevelDefinition Get(int index)
        {
            if (levels == null || index < 0 || index >= levels.Length)
            {
                return null;
            }

            return levels[index];
        }
    }
}
