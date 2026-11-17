using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.AI;
using ZooChaos.Levels;
using ZooChaos.Player;
using ZooChaos.Pranks;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Verifies the tuned locomotion: the monkey reaches its walk and sprint
    /// speeds, and glides to a stop instead of snapping when input is released.
    /// </summary>
    public sealed class MovementFeelTests
    {
        private const float LoadTimeoutSeconds = 20f;

        [UnitySetUp]
        public IEnumerator LoadLevelAndDismissTour()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();

            yield return SceneManager.LoadSceneAsync("Level_01_Entrance", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while ((LevelController.Instance == null || LevelController.Instance.Player == null) &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsNotNull(LevelController.Instance, "LevelController was not created.");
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
        public void ClearInputAndRegistries()
        {
            InputReader.Instance?.ClearVirtualInput();
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();
        }

        [UnityTest]
        public IEnumerator MovementReachesWalkAndSprintSpeedsThenStops()
        {
            MonkeyController player = LevelController.Instance.Player;
            InputReader input = InputReader.Instance;
            Assert.IsNotNull(input, "InputReader was not created.");

            player.Respawn(player.Checkpoint);
            yield return null;

            input.SetVirtualMove(Vector2.up);
            float walkDeadline = Time.realtimeSinceStartup + 4f;
            while (player.CurrentSpeed < player.Config.walkSpeed * 0.9f &&
                   Time.realtimeSinceStartup < walkDeadline)
            {
                yield return null;
            }

            Assert.GreaterOrEqual(player.CurrentSpeed, player.Config.walkSpeed * 0.9f,
                "The monkey never reached its configured walk speed.");

            player.Respawn(player.Checkpoint);
            yield return null;

            input.SetVirtualMove(Vector2.up);
            input.SetVirtualSprint(true);
            float sprintDeadline = Time.realtimeSinceStartup + 4f;
            while (player.CurrentSpeed < player.Config.sprintSpeed * 0.9f &&
                   Time.realtimeSinceStartup < sprintDeadline)
            {
                yield return null;
            }

            Assert.GreaterOrEqual(player.CurrentSpeed, player.Config.sprintSpeed * 0.9f,
                "The monkey never reached its configured sprint speed.");
            Assert.Greater(player.Config.sprintSpeed, player.Config.walkSpeed,
                "Sprint should be faster than walking.");

            input.SetVirtualMove(Vector2.zero);
            input.SetVirtualSprint(false);
            float stopDeadline = Time.realtimeSinceStartup + 4f;
            while (player.CurrentSpeed > 0.05f && Time.realtimeSinceStartup < stopDeadline)
            {
                yield return null;
            }

            Assert.LessOrEqual(player.CurrentSpeed, 0.05f,
                "The monkey kept sliding after the stick was released.");
        }
    }
}
