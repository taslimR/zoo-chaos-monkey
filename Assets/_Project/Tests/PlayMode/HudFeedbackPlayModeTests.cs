using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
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
    /// Checks the in-level feedback added for mobile clarity: the mission
    /// progress bar, urgent timer colour, contextual PRANK glow, THROW
    /// cooldown, and the shared help panel.
    /// </summary>
    public sealed class HudFeedbackPlayModeTests
    {
        private const float LoadTimeoutSeconds = 20f;

        [UnitySetUp]
        public IEnumerator LoadFirstLevel()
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

            Assert.IsNotNull(LevelController.Instance, "LevelController was not created by the level scene.");
            Assert.IsNotNull(LevelController.Instance.Player, "The monkey never spawned.");

            yield return null;

            GuidedTour tour = Object.FindAnyObjectByType<GuidedTour>();
            if (tour != null)
            {
                tour.SkipAll();
                yield return null;
            }

            Assert.AreEqual(GameState.Playing, GameManager.Instance.State,
                "The level was not playing after the tour was skipped.");
        }

        [TearDown]
        public void CleanUp()
        {
            Time.timeScale = 1f;
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();
        }

        [UnityTest]
        public IEnumerator MissionBarTracksObjectiveProgress()
        {
            LevelController level = LevelController.Instance;
            Image fill = ObjectiveFill();
            Assert.IsNotNull(fill, "The mission progress bar was not built.");

            Assert.AreEqual(Mathf.Clamp01(level.Objective.Progress01), fill.fillAmount, 0.01f,
                "The bar did not start at the tracker's progress.");

            PrankTarget target = FirstReadyTarget();
            Assert.IsNotNull(target, "No ready prank prop was available.");
            MoveNextTo(level, target);
            yield return null;

            float before = fill.fillAmount;
            Tap(GameObject.Find("PrankButton"));
            yield return null;
            yield return new WaitForSeconds(0.2f);

            Assert.Greater(fill.fillAmount, before,
                "The mission bar did not move after a successful prank.");
        }

        [UnityTest]
        public IEnumerator TimerTurnsUrgentBelowThirtySeconds()
        {
            LevelController level = LevelController.Instance;
            Graphic timer = GameObject.Find("Timer").GetComponent<Graphic>();
            Assert.IsNotNull(timer, "The mission timer was not built.");

            SetTimeLeft(level, 25f);
            yield return null;
            Assert.AreEqual(UIFactory.Red.r, timer.color.r, 0.001f, "The timer did not turn red under 30 seconds.");
            Assert.AreEqual(UIFactory.Red.g, timer.color.g, 0.001f, "The timer did not turn red under 30 seconds.");
            Assert.AreEqual(UIFactory.Red.b, timer.color.b, 0.001f, "The timer did not turn red under 30 seconds.");

            SetTimeLeft(level, 60f);
            yield return null;
            Assert.AreEqual(UIFactory.Ink.r, timer.color.r, 0.001f, "The timer stayed red with plenty of time left.");
            Assert.AreEqual(UIFactory.Ink.g, timer.color.g, 0.001f, "The timer stayed red with plenty of time left.");
            Assert.AreEqual(UIFactory.Ink.b, timer.color.b, 0.001f, "The timer stayed red with plenty of time left.");
        }

        [UnityTest]
        public IEnumerator PrankButtonGlowsOnlyNearAReadyProp()
        {
            LevelController level = LevelController.Instance;
            GameObject button = GameObject.Find("PrankButton");
            Assert.IsNotNull(button, "The HUD PRANK button was not built.");

            Transform glow = button.transform.Find("ReadyGlow");
            Assert.IsNotNull(glow, "The PRANK button has no ready-state glow.");

            PrankTarget target = FirstReadyTarget();
            Assert.IsNotNull(target, "No ready prank prop was available.");

            MoveNextTo(level, target);
            yield return new WaitForSeconds(0.25f);
            Assert.IsTrue(glow.gameObject.activeSelf,
                "The PRANK button did not light up beside a ready prop.");

            Assert.IsTrue(target.ExecutePrank(target.transform.position),
                "The nearby prop refused its prank.");
            yield return new WaitForSeconds(0.3f);
            Assert.IsFalse(glow.gameObject.activeSelf,
                "The PRANK button kept glowing after the only nearby prop went on cooldown.");
        }

        [UnityTest]
        public IEnumerator ThrowButtonShowsRechargeAfterAThrow()
        {
            LevelController level = LevelController.Instance;
            GameObject button = GameObject.Find("ThrowButton");
            Assert.IsNotNull(button, "The HUD THROW button was not built.");

            Transform bar = button.transform.Find("CooldownBar");
            Assert.IsNotNull(bar, "The THROW button has no cooldown bar.");
            Assert.IsFalse(bar.gameObject.activeSelf, "The cooldown bar showed while THROW was ready.");

            Tap(button);
            yield return null;
            yield return null;

            Assert.Less(level.Player.ThrowReady01, 1f,
                "The throw cooldown was not exposed after tapping THROW.");
            Assert.IsTrue(bar.gameObject.activeSelf,
                "The cooldown bar did not appear while THROW was recharging.");

            yield return new WaitForSeconds(0.5f);

            Assert.AreEqual(1f, level.Player.ThrowReady01, 0.001f,
                "The throw never became ready again.");
            Assert.IsFalse(bar.gameObject.activeSelf,
                "The cooldown bar stayed visible after THROW recharged.");
        }

        [UnityTest]
        public IEnumerator HelpButtonPausesAndBackResumes()
        {
            GameManager manager = GameManager.Instance;
            GameObject help = GameObject.Find("HelpButton");
            Assert.IsNotNull(help, "The HUD help button was not built.");

            Click(help);
            yield return null;

            GameObject guide = GameObject.Find("HowToPlayScreen");
            Assert.IsNotNull(guide, "The help button did not open the shared guide.");
            Assert.AreEqual(GameState.Paused, manager.State,
                "Opening help did not pause the run.");

            Transform back = GameObject.Find("HowToPlayCard").transform.Find("Back");
            Assert.IsNotNull(back, "The shared guide has no Back button.");
            Click(back.gameObject);
            yield return null;

            Assert.IsNull(GameObject.Find("HowToPlayScreen"), "The guide did not close.");
            Assert.AreEqual(GameState.Playing, manager.State,
                "Closing help did not resume the run.");
        }

        [UnityTest]
        public IEnumerator SuspiciousKeeperShowsAThreatCue()
        {
            NpcController keeper = null;
            for (int i = 0; i < NpcController.Active.Count; i++)
            {
                NpcController npc = NpcController.Active[i];
                if (npc != null && npc.IsKeeper && npc.Brain != null)
                {
                    keeper = npc;
                    break;
                }
            }

            Assert.IsNotNull(keeper, "The level spawned no keeper to threaten the player.");

            GameObject cue = FindInactiveObject("ThreatIndicator0");
            Assert.IsNotNull(cue, "The HUD did not build a keeper threat cue.");
            Assert.IsFalse(cue.activeSelf, "A threat cue was visible before any keeper noticed the player.");

            keeper.Brain.HearNoise();
            yield return new WaitForSeconds(0.3f);

            Assert.IsTrue(cue.activeSelf,
                "A suspicious keeper did not raise an on-screen or edge threat cue.");
        }

        [UnityTest]
        public IEnumerator GoldenBananaCompassAppearsAfterThirtySeconds()
        {
            LevelController level = LevelController.Instance;
            Assert.IsNotNull(level.GoldenBanana, "The level has no Golden Banana to point at.");

            GameObject hint = FindInactiveObject("BananaHint");
            Assert.IsNotNull(hint, "The HUD did not build the Golden Banana compass.");
            Assert.IsFalse(hint.activeSelf, "The compass appeared before the 30 second hint window.");

            PropertyInfo elapsed = typeof(LevelController).GetProperty("ElapsedSeconds");
            Assert.IsNotNull(elapsed, "LevelController.ElapsedSeconds is missing.");
            elapsed.SetValue(level, 31f);
            yield return new WaitForSeconds(0.3f);

            Assert.IsTrue(hint.activeSelf,
                "The Golden Banana compass did not appear after 30 seconds of play.");
        }

        private static GameObject FindInactiveObject(string name)
        {
            RectTransform[] rects = Resources.FindObjectsOfTypeAll<RectTransform>();
            for (int i = 0; i < rects.Length; i++)
            {
                RectTransform rect = rects[i];
                if (rect != null && rect.name == name && rect.gameObject.scene.IsValid())
                {
                    return rect.gameObject;
                }
            }

            return null;
        }

        private static Image ObjectiveFill()
        {
            GameObject track = GameObject.Find("ObjectiveBar");
            if (track == null)
            {
                return null;
            }

            Transform fill = track.transform.Find("Fill");
            return fill != null ? fill.GetComponent<Image>() : null;
        }

        private static void SetTimeLeft(LevelController level, float seconds)
        {
            PropertyInfo property = typeof(LevelController).GetProperty("TimeLeft");
            Assert.IsNotNull(property, "LevelController.TimeLeft is missing.");
            property.SetValue(level, seconds);
        }

        private static void MoveNextTo(LevelController level, PrankTarget target)
        {
            Vector3 away = target.transform.position;
            away.y = 0f;
            if (away.sqrMagnitude < 0.01f)
            {
                away = Vector3.back;
            }

            Vector3 spot = target.transform.position + away.normalized * 1.1f + Vector3.up * 0.1f;
            level.Player.Respawn(spot);
        }

        private static void Tap(GameObject button)
        {
            PointerEventData data = new PointerEventData(EventSystem.current);
            ExecuteEvents.Execute(button, data, ExecuteEvents.pointerDownHandler);
            ExecuteEvents.Execute(button, data, ExecuteEvents.pointerUpHandler);
        }

        private static void Click(GameObject button)
        {
            Button standard = button.GetComponent<Button>();
            Assert.IsNotNull(standard, $"{button.name} is not a standard button.");
            standard.onClick.Invoke();
        }

        private static PrankTarget FirstReadyTarget()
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
    }
}
