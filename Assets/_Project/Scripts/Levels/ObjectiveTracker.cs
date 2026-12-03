using UnityEngine;
using ZooChaos.Pranks;

namespace ZooChaos.Levels
{
    /// <summary>
    /// Pure objective evaluation for one level: prank count, focus prank count,
    /// chaos target, and optional collectible target.
    /// </summary>
    public sealed class ObjectiveTracker
    {
        public int TargetPranks { get; private set; } = 5;

        public int RequiredChaos { get; private set; } = 100;

        public PrankType FocusPrank { get; private set; } = PrankType.SignSwap;

        public bool RequireFocus { get; private set; }

        public int FocusTarget { get; private set; } = 2;

        public int CollectTarget { get; private set; }

        public int Pranks { get; private set; }

        public int FocusPranks { get; private set; }

        public int Chaos { get; private set; }

        public int Collected { get; private set; }

        public bool PranksDone => Pranks >= TargetPranks;

        public bool FocusDone => !RequireFocus || FocusPranks >= FocusTarget;

        public bool ChaosDone => Chaos >= RequiredChaos;

        public bool CollectDone => CollectTarget <= 0 || Collected >= CollectTarget;

        public bool IsComplete => PranksDone && FocusDone && ChaosDone && CollectDone;

        public float Progress01
        {
            get
            {
                int steps = 2 + (RequireFocus ? 1 : 0) + (CollectTarget > 0 ? 1 : 0);
                float done = 0f;
                done += Mathf.Clamp01(Pranks / (float)Mathf.Max(1, TargetPranks));
                done += Mathf.Clamp01(Chaos / (float)Mathf.Max(1, RequiredChaos));
                if (CollectTarget > 0)
                {
                    done += Mathf.Clamp01(Collected / (float)CollectTarget);
                }
                if (RequireFocus)
                {
                    done += Mathf.Clamp01(FocusPranks / (float)Mathf.Max(1, FocusTarget));
                }

                return Mathf.Clamp01(done / steps);
            }
        }

        public void Setup(LevelDefinition definition)
        {
            Setup(
                definition != null ? definition.targetPranks : 5,
                definition != null ? definition.requiredChaos : 100,
                definition != null ? definition.focusPrank : PrankType.SignSwap,
                definition != null && definition.requireFocusPrank,
                definition != null ? definition.focusCount : 2,
                definition != null ? definition.collectTarget : 0);
        }

        public void Setup(
            int targetPranks,
            int requiredChaos,
            PrankType focusPrank,
            bool requireFocus,
            int focusTarget,
            int collectTarget)
        {
            TargetPranks = Mathf.Max(1, targetPranks);
            RequiredChaos = Mathf.Max(1, requiredChaos);
            FocusPrank = focusPrank;
            RequireFocus = requireFocus;
            FocusTarget = Mathf.Max(1, focusTarget);
            CollectTarget = Mathf.Max(0, collectTarget);
            Pranks = 0;
            FocusPranks = 0;
            Chaos = 0;
            Collected = 0;
        }

        public void RegisterPrank(PrankType type, int chaos)
        {
            Pranks += 1;
            if (type == FocusPrank)
            {
                FocusPranks += 1;
            }

            Chaos = Mathf.Max(0, Chaos + Mathf.Max(0, chaos));
        }

        /// <summary>Mirrors the live chaos meter, which decays over time.</summary>
        public void SyncChaos(int chaos)
        {
            Chaos = Mathf.Max(Chaos, chaos);
        }

        public void RegisterCollect(int amount)
        {
            if (amount > 0)
            {
                Collected += amount;
            }
        }

        /// <summary>One-line progress used by the HUD objective label.</summary>
        public string Summary()
        {
            string pranks = $"Pranks {Mathf.Min(Pranks, TargetPranks)}/{TargetPranks}";
            if (RequireFocus)
            {
                return $"{pranks}  ·  {FocusPrank} {Mathf.Min(FocusPranks, FocusTarget)}/{FocusTarget}";
            }

            if (CollectTarget > 0)
            {
                return $"{pranks}  ·  Coins {Mathf.Min(Collected, CollectTarget)}/{CollectTarget}";
            }

            return pranks;
        }
    }
}
