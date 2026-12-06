using System.Collections;
using NUnit.Framework;
using UnityEngine;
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
            Transform geometry = level.transform.Find("LevelGeometry");
            if (geometry == null)
            {
                return false;
            }

            Transform[] all = geometry.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i].name == childName)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
