using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.AI;
using ZooChaos.Levels;
using ZooChaos.Pranks;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Verifies that a zone finale scene actually spawns the elite Head Keeper
    /// with the runtime multipliers and flashlight cone applied.
    /// </summary>
    public sealed class EliteKeeperPlayModeTests
    {
        private const float LoadTimeoutSeconds = 20f;

        [UnitySetUp]
        public IEnumerator LoadCafeFinale()
        {
            NpcController.ClearRegistry();
            PrankTarget.ClearRegistry();

            yield return SceneManager.LoadSceneAsync("Level_06_Cafe", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while ((LevelController.Instance == null || LevelController.Instance.Player == null) &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsNotNull(LevelController.Instance, "LevelController was not created by the level scene.");
            Assert.IsNotNull(LevelController.Instance.Player, "The monkey never spawned.");

            yield return null;

            GuidedTour tour = Object.FindAnyObjectByType<GuidedTour>();
            if (tour != null)
            {
                tour.SkipAll();
                yield return null;
            }
        }

        [TearDown]
        public void CleanUp()
        {
            Time.timeScale = 1f;
            NpcController.ClearRegistry();
            PrankTarget.ClearRegistry();
        }

        [UnityTest]
        public IEnumerator LevelSixSpawnsExactlyOneEliteHeadKeeper()
        {
            LevelController level = LevelController.Instance;
            Assert.IsTrue(level.Definition.eliteKeeper,
                "Level 6 should carry the elite keeper flag.");

            NpcController headKeeper = null;
            int eliteCount = 0;
            for (int i = 0; i < NpcController.Active.Count; i++)
            {
                NpcController npc = NpcController.Active[i];
                if (npc != null && npc.Role == NpcRole.HeadKeeper)
                {
                    eliteCount += 1;
                    headKeeper = npc;
                }
            }

            Assert.AreEqual(1, eliteCount, "Level 6 should spawn exactly one Head Keeper.");
            Assert.IsNotNull(headKeeper, "The Head Keeper was not spawned.");
            Assert.IsTrue(headKeeper.IsKeeper, "The Head Keeper should share keeper detection rules.");
            Assert.AreEqual(12.15f, headKeeper.VisionRange, 0.0001f,
                "The Head Keeper did not receive the 1.35x vision range.");
            Assert.IsNotNull(headKeeper.GetComponent<VisionCone>(),
                "The Head Keeper is missing its flashlight cone visual.");
            Assert.AreEqual("Head Keeper", headKeeper.DisplayName);

            yield return null;
        }
    }
}
