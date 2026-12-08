using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.AI;
using ZooChaos.Levels;
using ZooChaos.Pranks;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Confirms two levels in the same zone now build different world landmarks
    /// instead of sharing one plaza layout with only a palette swap.
    /// </summary>
    public sealed class WorldVarietyPlayModeTests
    {
        private const float LoadTimeoutSeconds = 20f;

        [UnitySetUp]
        public IEnumerator ClearRegistries()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator CleanUp()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();
            yield return null;
        }

        [UnityTest]
        public IEnumerator ConsecutiveEntranceLevelsBuildDifferentWorlds()
        {
            LevelController first = null;
            yield return LoadLevel("Level_01_Entrance", level => first = level);

            Assert.AreEqual(WorldTheme.EntrancePlaza, first.Definition.ResolvedWorld);
            Assert.IsTrue(HasGeometry(first, "Fountain"), "The entrance plaza centrepiece was not built.");
            Assert.IsFalse(HasGeometry(first, "Carousel"));

            LevelController second = null;
            yield return LoadLevel("Level_02_Entrance", level => second = level);

            Assert.AreEqual(WorldTheme.CarnivalGate, second.Definition.ResolvedWorld);
            Assert.IsTrue(HasGeometry(second, "Carousel"), "The carnival gate centrepiece was not built.");
            Assert.IsFalse(HasGeometry(second, "Fountain"));
            Assert.IsTrue(HasGeometry(second, "CarnivalTent"), "The carnival signature tent was not built.");
        }

        [UnityTest]
        public IEnumerator EntranceLevelHasReadablePresentationAndGrade()
        {
            LevelController level = null;
            yield return LoadLevel("Level_01_Entrance", value => level = value);

            Assert.IsTrue(HasGeometry(level, "EntrancePresentation"),
                "The entrance dressing group was not built.");
            Assert.IsTrue(HasGeometry(level, "TodaysChallengeBanner"));
            Assert.IsTrue(HasGeometry(level, "ZoneEntranceArch"));
            Assert.IsTrue(HasGeometry(level, "PhotoSpotFrame"));
            Assert.IsTrue(HasGeometry(level, "FirstObjectiveSign"));
            Assert.IsTrue(HasGeometry(level, "StaffOnlySign"));
            Assert.IsTrue(HasGeometry(level, "KeepOutSign"));
            Assert.IsTrue(HasGeometry(level, "ObjectiveArrow0"));
            Assert.IsTrue(HasGeometry(level, "ObjectiveArrow1"));
            Assert.IsTrue(HasGeometry(level, "ObjectiveArrow2"));

            Transform banner = FindGeometry(level, "TodaysChallengeBanner");
            Assert.IsNotNull(banner);
            Assert.IsTrue(HasText(banner, WorldPresentation.ChallengeLabel),
                "The challenge banner header is missing.");
            WorldSpec world = WorldCatalog.Get(level.Definition.ResolvedWorld);
            Assert.IsTrue(HasText(banner, WorldPresentation.ChallengeFor(world)),
                "The challenge banner does not show the world's authored copy.");

            Transform arch = FindGeometry(level, "ZoneEntranceArch");
            Assert.IsNotNull(arch);
            Assert.IsTrue(HasText(arch, WorldPresentation.EntranceTitle(world.DisplayName)),
                "The entrance arch does not name the level.");

            Assert.IsTrue(HasGeometry(level, "GoldenBananaShrine"),
                "The Golden Banana was not given a shrine.");
            Transform shrine = FindGeometry(level, "GoldenBananaShrine");
            Assert.IsNotNull(level.GoldenBanana);
            Assert.AreEqual(level.GoldenBanana.transform.position.x, shrine.position.x, 0.01f,
                "The shrine must sit at the collectible, not move it.");
            Assert.AreEqual(level.GoldenBanana.transform.position.z, shrine.position.z, 0.01f);

            Assert.IsNotNull(RenderSettings.sun, "No sun was assigned.");
            Assert.AreEqual(world.SunIntensity, RenderSettings.sun.intensity, 0.001f);
            Assert.AreEqual(world.SunColor.r, RenderSettings.sun.color.r, 0.001f);
            Assert.AreEqual(world.SunColor.g, RenderSettings.sun.color.g, 0.001f);
            Assert.AreEqual(world.SunColor.b, RenderSettings.sun.color.b, 0.001f);
            Assert.IsTrue(RenderSettings.fog);
            Assert.AreEqual(world.FogStart, RenderSettings.fogStartDistance, 0.01f);
            Assert.AreEqual(world.FogEnd, RenderSettings.fogEndDistance, 0.01f);

            Volume volume = Object.FindFirstObjectByType<Volume>();
            Assert.IsNotNull(volume, "The shared post-processing volume was not created.");
            Assert.IsTrue(volume.isGlobal);
            Assert.IsNotNull(volume.sharedProfile);
            Assert.IsTrue(volume.sharedProfile.Has<Bloom>());
            Assert.IsTrue(volume.sharedProfile.Has<Tonemapping>());
            Assert.IsTrue(volume.sharedProfile.Has<ColorAdjustments>());
            Assert.IsTrue(volume.sharedProfile.Has<Vignette>());

            Assert.IsNotNull(level.Player.transform.Find("RimLight"),
                "The monkey has no warm rim light.");
        }

        private static IEnumerator LoadLevel(string sceneName, System.Action<LevelController> onLoaded)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while (Time.realtimeSinceStartup < deadline)
            {
                LevelController level = LevelController.Instance;
                if (level != null && level.Player != null && level.Definition != null)
                {
                    onLoaded(level);
                    yield return LevelTestUtility.DismissLevelOverlays();
                    yield break;
                }

                yield return null;
            }

            Assert.Fail($"Timed out loading {sceneName}.");
        }

        private static bool HasGeometry(LevelController level, string childName)
        {
            return FindGeometry(level, childName) != null;
        }

        private static Transform FindGeometry(LevelController level, string childName)
        {
            Transform geometry = level.transform.Find("LevelGeometry");
            if (geometry == null)
            {
                return null;
            }

            Transform[] all = geometry.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name == childName)
                {
                    return all[i];
                }
            }

            return null;
        }

        private static bool HasText(Transform root, string text)
        {
            TMP_Text[] labels = root.GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < labels.Length; i++)
            {
                if (labels[i] != null && labels[i].text == text)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
