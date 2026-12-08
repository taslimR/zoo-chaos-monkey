using UnityEngine;
using ZooChaos.Core;
using ZooChaos.Levels;

namespace ZooChaos.UI
{
    /// <summary>
    /// Pooled world-space juice. A single persistent runner owns four particle
    /// systems (confetti, dust, splash, sparkle) and emits into them on demand, so
    /// repeated pranks and wins never allocate a new ParticleSystem. Low graphics
    /// quality and Reduce Motion suppress every effect.
    /// </summary>
    public static class WorldVfx
    {
        public const int MaxParticles = 200;
        public const int ConfettiBudget = 120;
        public const int DustBudget = 24;
        public const int SplashBudget = 32;
        public const int SparkleBudget = 12;

        private static readonly Color[] ConfettiPalette =
        {
            UITheme.Banana, UITheme.Tangerine, UITheme.Leaf,
            UITheme.Sky, UITheme.Berry, UITheme.Grape
        };

        private static WorldVfxRunner _runner;

        /// <summary>Pure quality gate shared by tests and the runtime.</summary>
        public static bool ShouldPlay(int quality, bool reduceMotion)
        {
            return quality > 0 && !reduceMotion;
        }

        /// <summary>True when the current save profile allows particle juice.</summary>
        public static bool EffectsEnabled
        {
            get
            {
                int quality = QualitySettings.GetQualityLevel();
                bool reduceMotion = UIMotion.ReduceMotion;
                GameManager manager = GameManager.Instance;
                if (manager != null)
                {
                    try
                    {
                        if (manager.Save != null)
                        {
                            quality = manager.Save.quality;
                        }
                    }
                    catch
                    {
                        // A save read during teardown should never block a win VFX.
                    }
                }

                return ShouldPlay(quality, reduceMotion);
            }
        }

        /// <summary>Clamps an effect burst to the shared 200-particle ceiling.</summary>
        public static int ClampCount(int requested, int budget)
        {
            int cap = Mathf.Min(Mathf.Max(0, budget), MaxParticles);
            return Mathf.Clamp(requested, 0, cap);
        }

        /// <summary>Celebrates a win with confetti and a gold star burst.</summary>
        public static void WinCelebration(Vector3 position)
        {
            Confetti(position);
            StarBurst(position + Vector3.up * 0.4f);
        }

        /// <summary>Emits a colourful confetti pop at a world position.</summary>
        public static void Confetti(Vector3 position)
        {
            if (!EffectsEnabled)
            {
                return;
            }

            Runner().PlayConfetti(position);
        }

        /// <summary>Emits a small warm dust puff from a landing.</summary>
        public static void Dust(Vector3 position, float strength = 1f)
        {
            if (!EffectsEnabled)
            {
                return;
            }

            Runner().PlayDust(position, strength);
        }

        /// <summary>Emits a blue water splash.</summary>
        public static void Splash(Vector3 position, Color? tint = null)
        {
            if (!EffectsEnabled)
            {
                return;
            }

            Runner().PlaySplash(position, tint ?? new Color(0.42f, 0.82f, 1f));
        }

        /// <summary>Emits a tiny gold sparkle for the Golden Banana shrine.</summary>
        public static void Sparkle(Vector3 position)
        {
            if (!EffectsEnabled)
            {
                return;
            }

            Runner().PlaySparkle(position);
        }

        /// <summary>Emits a short gold/white star burst.</summary>
        public static void StarBurst(Vector3 position)
        {
            if (!EffectsEnabled)
            {
                return;
            }

            Runner().PlayStarBurst(position);
        }

        private static WorldVfxRunner Runner()
        {
            if (_runner == null)
            {
                GameObject go = new GameObject("WorldVfx");
                Object.DontDestroyOnLoad(go);
                _runner = go.AddComponent<WorldVfxRunner>();
                _runner.Build();
            }

            return _runner;
        }

        /// <summary>Confetti palette colour at a wrapped index, used by tests.</summary>
        public static Color ConfettiColor(int index)
        {
            return ConfettiPalette[index % ConfettiPalette.Length];
        }

        /// <summary>Number of shared confetti colours.</summary>
        public static int ConfettiColorCount => ConfettiPalette.Length;
    }

    internal sealed class WorldVfxRunner : MonoBehaviour
    {
        private ParticleSystem _confetti;
        private ParticleSystem _dust;
        private ParticleSystem _splash;
        private ParticleSystem _sparkle;

        public void Build()
        {
            if (_confetti != null)
            {
                return;
            }

            _confetti = CreateSystem("Confetti", WorldVfx.ConfettiBudget,
                0.8f, 1.5f, 3.5f, 7f, 0.08f, 0.16f, 0.65f,
                ParticleSystemShapeType.Box, new Vector3(2.2f, 0.5f, 0.6f), 0.2f, 0f);

            _dust = CreateSystem("Dust", WorldVfx.DustBudget,
                0.28f, 0.55f, 0.9f, 2.2f, 0.14f, 0.26f, -0.05f,
                ParticleSystemShapeType.Cone, Vector3.one, 0.3f, 28f);

            _splash = CreateSystem("Splash", WorldVfx.SplashBudget,
                0.35f, 0.8f, 2.8f, 5.2f, 0.05f, 0.12f, 1.25f,
                ParticleSystemShapeType.Cone, Vector3.one, 0.2f, 34f);

            _sparkle = CreateSystem("Sparkle", WorldVfx.SparkleBudget,
                0.45f, 0.9f, 0.3f, 1.1f, 0.05f, 0.1f, -0.02f,
                ParticleSystemShapeType.Sphere, Vector3.one, 0.22f, 0f);
        }

        public void PlayConfetti(Vector3 position)
        {
            if (_confetti == null)
            {
                Build();
            }

            int remaining = WorldVfx.ConfettiBudget;
            for (int i = 0; i < WorldVfx.ConfettiColorCount && remaining > 0; i++)
            {
                int count = Mathf.Min(remaining,
                    Mathf.CeilToInt(WorldVfx.ConfettiBudget / (float)WorldVfx.ConfettiColorCount));
                count = WorldVfx.ClampCount(count, WorldVfx.ConfettiBudget);
                Emit(_confetti, position + Vector3.up * 1.4f, WorldVfx.ConfettiColor(i), count);
                remaining -= count;
            }
        }

        public void PlayDust(Vector3 position, float strength)
        {
            if (_dust == null)
            {
                Build();
            }

            int count = Mathf.RoundToInt(WorldVfx.DustBudget * Mathf.Clamp(strength * 0.12f, 0.35f, 1f));
            Emit(_dust, position + Vector3.up * 0.08f, new Color(0.78f, 0.7f, 0.56f),
                WorldVfx.ClampCount(count, WorldVfx.DustBudget));
        }

        public void PlaySplash(Vector3 position, Color tint)
        {
            if (_splash == null)
            {
                Build();
            }

            int half = WorldVfx.ClampCount(WorldVfx.SplashBudget / 2, WorldVfx.SplashBudget);
            Emit(_splash, position, tint, half);
            Emit(_splash, position + Vector3.up * 0.12f, Color.white,
                WorldVfx.ClampCount(WorldVfx.SplashBudget - half, WorldVfx.SplashBudget));
        }

        public void PlaySparkle(Vector3 position)
        {
            if (_sparkle == null)
            {
                Build();
            }

            Emit(_sparkle, position, new Color(1f, 0.84f, 0.24f), WorldVfx.SparkleBudget);
        }

        public void PlayStarBurst(Vector3 position)
        {
            if (_sparkle == null)
            {
                Build();
            }

            int half = WorldVfx.ClampCount(WorldVfx.SparkleBudget / 2, WorldVfx.SparkleBudget);
            Emit(_sparkle, position, new Color(1f, 0.86f, 0.3f), half);
            Emit(_sparkle, position, Color.white,
                WorldVfx.ClampCount(WorldVfx.SparkleBudget - half, WorldVfx.SparkleBudget));
        }

        private static void Emit(ParticleSystem system, Vector3 position, Color color, int count)
        {
            if (system == null || count <= 0)
            {
                return;
            }

            system.transform.position = position;
            ParticleSystem.EmitParams emit = new ParticleSystem.EmitParams
            {
                startColor = color
            };
            system.Emit(emit, count);
        }

        private ParticleSystem CreateSystem(
            string name,
            int maxParticles,
            float lifetimeMin,
            float lifetimeMax,
            float speedMin,
            float speedMax,
            float sizeMin,
            float sizeMax,
            float gravity,
            ParticleSystemShapeType shapeType,
            Vector3 shapeScale,
            float radius,
            float angle)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, false);
            ParticleSystem system = go.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = system.main;
            main.playOnAwake = false;
            main.loop = true;
            main.duration = 1f;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetimeMin, lifetimeMax);
            main.startSpeed = new ParticleSystem.MinMaxCurve(speedMin, speedMax);
            main.startSize = new ParticleSystem.MinMaxCurve(sizeMin, sizeMax);
            main.startColor = Color.white;
            main.maxParticles = WorldVfx.ClampCount(maxParticles, maxParticles);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = gravity;
            main.stopAction = ParticleSystemStopAction.None;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.enabled = false;

            ParticleSystem.ShapeModule shape = system.shape;
            shape.enabled = true;
            shape.shapeType = shapeType;
            shape.scale = shapeScale;
            shape.radius = radius;
            shape.angle = angle;

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = MaterialLibrary.Instance.GetParticle(Color.white);
            renderer.renderMode = ParticleSystemRenderMode.Billboard;

            system.Play(true);
            return system;
        }
    }
}
