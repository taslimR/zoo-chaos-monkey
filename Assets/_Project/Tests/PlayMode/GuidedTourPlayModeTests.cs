using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.AI;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Pranks;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Verifies the first-run tour appears once, pauses play, and that SKIP ALL
    /// records the profile and resumes the level.
    /// </summary>
    public sealed class GuidedTourPlayModeTests
    {
        [UnityTest]
        public IEnumerator FirstRunTourPausesLevelAndSkipAllResumesIt()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();

            if (GameManager.Instance == null)
            {
                yield return SceneManager.LoadSceneAsync("Boot", LoadSceneMode.Single);

                float bootDeadline = Time.realtimeSinceStartup + 20f;
                while (SceneManager.GetActiveScene().name != "MainMenu" &&
                       Time.realtimeSinceStartup < bootDeadline)
                {
                    yield return null;
                }
            }

            GameManager manager = GameManager.Instance;
            Assert.IsNotNull(manager, "GameManager was not created.");
            manager.Save.tutorialComplete = false;

            manager.LoadLevel(0, "Level_01_Entrance");

            float deadline = Time.realtimeSinceStartup + 20f;
            while ((LevelController.Instance == null || LevelController.Instance.Player == null) &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsNotNull(LevelController.Instance, "The level did not load.");
            Assert.IsNotNull(LevelController.Instance.Player, "The monkey never spawned.");

            // Let Start build and show the tour.
            yield return null;

            GuidedTour tour = Object.FindAnyObjectByType<GuidedTour>();
            Assert.IsNotNull(tour, "The first-run tour did not appear for a new profile.");
            Assert.IsTrue(tour.IsActive, "The tour was created but not active.");
            Assert.AreEqual(0, tour.StepIndex, "The tour did not start on its first step.");
            Assert.AreEqual(GameState.Paused, manager.State, "The level kept running behind the tour.");

            tour.SkipAll();
            yield return null;

            Assert.IsTrue(manager.Save.tutorialComplete, "Skip All did not record the tour as seen.");
            Assert.AreEqual(GameState.Playing, manager.State, "Skipping the tour did not resume the level.");
            Assert.IsNull(Object.FindAnyObjectByType<GuidedTour>(), "The tour overlay was not removed.");

            yield return null;
        }

        [TearDown]
        public void ClearRegistries()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();
        }
    }
}
