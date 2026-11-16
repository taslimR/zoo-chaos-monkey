using UnityEngine;

namespace ZooChaos.AI
{
    /// <summary>Minimal contract the monkey exposes to the AI so NPCs stay decoupled.</summary>
    public interface IDetectable
    {
        Vector3 Position { get; }

        bool IsHidden { get; }

        /// <summary>0..1 multiplier on how quickly NPCs notice the target.</summary>
        float Visibility { get; }
    }
}
