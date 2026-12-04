using UnityEngine;

namespace ZooChaos.Pranks
{
    /// <summary>Chains pranks performed inside a rolling window into a score multiplier.</summary>
    public sealed class ComboSystem
    {
        public int Chain { get; private set; }
        public int PeakChain { get; private set; }
        public float Remaining { get; private set; }
        public float Window { get; set; } = 4f;
        public float Step { get; set; } = 0.25f;
        public float MaxMultiplier { get; set; } = 4f;

        public float Multiplier =>
            Chain <= 0 ? 1f : Mathf.Min(MaxMultiplier, 1f + (Chain - 1) * Step);

        /// <summary>Registers a prank and returns the multiplier that applies to it.</summary>
        public float Register()
        {
            Chain = Remaining > 0f ? Chain + 1 : 1;
            PeakChain = Mathf.Max(PeakChain, Chain);
            Remaining = Window;
            return Multiplier;
        }

        public void Tick(float deltaTime)
        {
            if (Remaining <= 0f)
            {
                return;
            }

            Remaining -= deltaTime;
            if (Remaining <= 0f)
            {
                Remaining = 0f;
                Chain = 0;
            }
        }

        public void Reset()
        {
            Chain = 0;
            PeakChain = 0;
            Remaining = 0f;
        }
    }
}
