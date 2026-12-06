using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using ZooChaos.AI;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Pranks;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Smoke tests for a real level scene: world spawn, prank loop, and the
    /// finish hand-off. They load Level_01 from build settings like the player.
    /// </summary>
    public sealed class LevelSmokeTests
    {
        private const float LoadTimeoutSeconds = 20f;

        private LevelBriefing _briefing;

        [UnitySetUp]
        public IEnumerator LoadFirstLevel()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();

            if (GameManager.Instance == null)
            {
                yield return SceneManager.LoadSceneAsync("Boot", LoadSceneMode.Single);

                float bootDeadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
                while (SceneManager.GetActiveScene().name != "MainMenu" &&
                       Time.realtimeSinceStartup < bootDeadline)
                {
                    yield return null;
                }
            }

            GameManager manager = GameManager.Instance;
            Assert.IsNotNull(manager, "GameManager was not created.");
            // The briefing is the onboarding path for a returning profile; the
            // guided tour owns the very first entry.
            manager.Save.tutorialComplete = true;

            yield return SceneManager.LoadSceneAsync("Level_01_Entrance", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + LoadTimeoutSeconds;
            while ((LevelController.Instance == null || LevelController.Instance.Player == null) &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.IsNotNull(LevelController.Instance, "LevelController was not created by the level scene.");
            Assert.IsNotNull(LevelController.Instance.Player, "The monkey never spawned.");

            // Let Start run so the level is reported ready and the briefing opens.
            yield return null;

            _briefing = Object.FindAnyObjectByType<LevelBriefing>();
        }

        [TearDown]
        public void ClearRegistries()
        {
            Time.timeScale = 1f;
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();
        }

        [UnityTest]
        public IEnumerator BriefingPausesThenPlayStartsTheLevel()
        {
            LevelController level = LevelController.Instance;
            GameManager manager = GameManager.Instance;

            Assert.IsNotNull(_briefing, "The pre-level briefing did not appear.");
            Assert.IsTrue(_briefing.IsActive, "The briefing was already dismissed.");
            Assert.IsTrue(level.Hud.BriefingShownThisEntry, "The HUD did not record the briefing.");
            Assert.AreEqual(GameState.Paused, manager.State, "The level kept running behind the briefing.");
            Assert.AreEqual(0f, Time.timeScale, 0.0001f, "The briefing did not pause the level.");

            Button play = _briefing.PlayButton;
            Assert.IsNotNull(play, "The briefing has no PLAY button.");
            play.onClick.Invoke();
            yield return null;

            Assert.IsFalse(_briefing.IsActive, "PLAY did not close the briefing.");
            Assert.IsNull(Object.FindAnyObjectByType<LevelBriefing>(),
                "The briefing overlay was not removed.");
            Assert.AreEqual(GameState.Playing, manager.State, "PLAY did not start the level.");
            Assert.AreEqual(1f, Time.timeScale, 0.0001f, "PLAY leaked the briefing's time scale.");

            Vector3 spawn = level.Player.transform.position;
            float nearest = float.MaxValue;
            for (int i = 0; i < PrankTarget.Active.Count; i++)
            {
                PrankTarget target = PrankTarget.Active[i];
                if (target == null)
                {
                    continue;
                }

                Vector3 offset = target.transform.position - spawn;
                offset.y = 0f;
                nearest = Mathf.Min(nearest, offset.magnitude);
            }

            Assert.Less(nearest, 6f, "Level 1 has no prank prop inside the opening walk.");

            float deadline = Time.realtimeSinceStartup + 3f;
            while (level.Hud.CurrentPrompt != LevelController.FirstPrankHintText &&
                   Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual(LevelController.FirstPrankHintText, level.Hud.CurrentPrompt,
                "The first-prank prompt did not appear after the briefing.");
        }

        [UnityTest]
        public IEnumerator LevelBuildsPlayerPropsNpcsAndHud()
        {
            yield return LevelTestUtility.DismissLevelOverlays();
            LevelController level = LevelController.Instance;

            Assert.IsNotNull(level.Definition, "Level definition did not resolve.");
            Assert.AreEqual(0, level.LevelIndex);
            Assert.IsNotNull(level.Hud, "HUD was not built.");
            Assert.IsNotNull(level.Chaos, "Chaos meter was not created.");
            Assert.Greater(level.TimeLeft, 0f, "Level timer did not start.");

            Assert.GreaterOrEqual(NpcController.Active.Count, 1, "No NPCs spawned.");
            Assert.GreaterOrEqual(PrankTarget.Active.Count, 1, "No prank props spawned.");

            Renderer[] renderers = level.Player.GetComponentsInChildren<Renderer>();
            Assert.GreaterOrEqual(renderers.Length, 1, "Player has no visible renderers.");

            yield return null;
        }

        [UnityTest]
        public IEnumerator PrankingTargetRaisesChaosAndObjectiveProgress()
        {
            yield return LevelTestUtility.DismissLevelOverlays();
            LevelController level = LevelController.Instance;
            PrankTarget target = FindPrankableTarget();
            Assert.IsNotNull(target, "No prankable target was available.");

            int chaosBefore = level.Chaos.Score;
            int pranksBefore = level.Objective.Pranks;

            bool executed = target.ExecutePrank(level.Player.transform.position);
            Assert.IsTrue(executed, "ExecutePrank refused a ready target.");

            yield return null;

            Assert.Greater(level.Chaos.Score, chaosBefore, "Chaos did not increase after a prank.");
            Assert.AreEqual(pranksBefore + 1, level.Objective.Pranks, "Objective did not count the prank.");
            Assert.IsFalse(target.CanBePranked, "Target should be cooling down immediately after a prank.");
        }

        [UnityTest]
        public IEnumerator PrankNearNpcPutsItIntoReactionState()
        {
            yield return LevelTestUtility.DismissLevelOverlays();
            NpcController npc = FirstNpc();
            Assert.IsNotNull(npc, "No NPC was available for the reaction test.");

            NpcController.NotifyPrank(npc.transform.position, 6f, NpcReactionType.Scream, PrankType.FakeSnake);
            yield return null;

            Assert.AreEqual(NpcState.Reacting, npc.Brain.State, "NPC ignored a prank right on top of it.");
        }

        [UnityTest]
        public IEnumerator NoiseOutsideVisionMakesKeeperSuspicious()
        {
            yield return LevelTestUtility.DismissLevelOverlays();
            NpcController keeper = FirstKeeper();
            Assert.IsNotNull(keeper, "No keeper spawned in level 1.");
            keeper.Brain.Reset();

            int startSuspicion = Mathf.RoundToInt(keeper.Brain.Suspicion * 100f);
            keeper.HearNoise(keeper.transform.position + keeper.transform.forward * 3f);
            yield return null;

            Assert.Greater(Mathf.RoundToInt(keeper.Brain.Suspicion * 100f), startSuspicion,
                "A heard noise did not raise suspicion.");
        }

        [UnityTest]
        public IEnumerator FinishingLevelLocksControllerAndRaisesEvent()
        {
            yield return LevelTestUtility.DismissLevelOverlays();
            LevelController level = LevelController.Instance;
            bool? finishedAsWin = null;
            level.Finished += won => finishedAsWin = won;

            level.Finish(true);
            yield return null;

            Assert.IsTrue(level.IsOver, "Finish did not mark the level as over.");
            Assert.IsTrue(finishedAsWin.HasValue && finishedAsWin.Value, "Finished event did not report a win.");
        }

        private static PrankTarget FindPrankableTarget()
        {
            for (int i = 0; i < PrankTarget.Active.Count; i++)
            {
                PrankTarget target = PrankTarget.Active[i];
                if (target != null && target.CanBePranked)
                {
                    return target;
                }
            }

            return null;
        }

        private static NpcController FirstNpc()
        {
            for (int i = 0; i < NpcController.Active.Count; i++)
            {
                if (NpcController.Active[i] != null)
                {
                    return NpcController.Active[i];
                }
            }

            return null;
        }

        private static NpcController FirstKeeper()
        {
            for (int i = 0; i < NpcController.Active.Count; i++)
            {
                NpcController npc = NpcController.Active[i];
                if (npc != null && npc.Role == NpcRole.Keeper)
                {
                    return npc;
                }
            }

            return null;
        }
    }
}
