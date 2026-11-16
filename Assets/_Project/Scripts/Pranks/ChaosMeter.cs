using System;
using UnityEngine;

namespace ZooChaos.Pranks
{
    /// <summary>Score meter that fills with successful pranks and decays slowly.</summary>
    public sealed class ChaosMeter
    {
        public float Value { get; private set; }
        public float Required { get; private set; } = 100f;
        public float DecayPerSecond { get; set; } = 0.35f;

        public float Normalized => Required <= 0f ? 0f : Mathf.Clamp01(Value / Required);
        public int Score => Mathf.RoundToInt(Value);
        public bool IsComplete => Value >= Required;

        public event Action<float, int> Changed;

        public void Reset(float required)
        {
            Required = Mathf.Max(1f, required);
            Value = 0f;
            Changed?.Invoke(0f, 0);
        }

        public void Add(float amount)
        {
            if (amount <= 0f)
            {
                return;
            }

            Value += amount;
            Changed?.Invoke(Normalized, Score);
        }

        public void Penalty(float amount)
        {
            if (amount <= 0f)
            {
                return;
            }

            Value = Mathf.Max(0f, Value - amount);
            Changed?.Invoke(Normalized, Score);
        }

        public void Tick(float deltaTime)
        {
            if (DecayPerSecond <= 0f || Value <= 0f)
            {
                return;
            }

            Value = Mathf.Max(0f, Value - DecayPerSecond * deltaTime);
            Changed?.Invoke(Normalized, Score);
        }

        public int Stars(int twoStarScore, int threeStarScore, bool flawless)
        {
            if (Score >= threeStarScore && flawless)
            {
                return 3;
            }

            if (Score >= twoStarScore)
            {
                return 2;
            }

            return 1;
        }
    }
}
