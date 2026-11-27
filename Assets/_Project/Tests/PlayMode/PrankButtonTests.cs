using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.AI;
using ZooChaos.Levels;
using ZooChaos.Pranks;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Drives the on-screen PRANK button the way a player does (finger down and
    /// up) and checks that props stay usable and banana peels remain visible.
    /// </summary>
    public sealed class PrankButtonTests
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
        }

        [TearDown]
        public void CleanUp()
        {
            Time.timeScale = 1f;
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();
        }

        [UnityTest]
        public IEnumerator PrankButtonPranksAgainAtAnotherProp()
        {
            LevelController level = LevelController.Instance;
            GameObject button = GameObject.Find("PrankButton");
            Assert.IsNotNull(button, "The HUD PRANK button was not built.");

            PrankTarget first = FirstReadyTarget();
            Assert.IsNotNull(first, "No ready prank prop was available.");
            MoveNextTo(level, first);
            yield return null;

            int beforeFirst = level.Chaos.Score;
            Tap(button);
            yield return null;
            yield return null;
            Assert.Greater(level.Chaos.Score, beforeFirst, "The first PRANK tap did not prank a prop.");

            PrankTarget second = FirstReadyTarget(first);
            Assert.IsNotNull(second, "No second ready prank prop was available.");
            MoveNextTo(level, second);
            yield return null;

            int beforeSecond = level.Chaos.Score;
            Tap(button);
            yield return null;
            yield return null;
            Assert.Greater(level.Chaos.Score, beforeSecond,
                "The second PRANK tap did nothing: the button stopped working after one use.");
        }

        [UnityTest]
        public IEnumerator PrankPropIsUsableAgainAfterItsCooldown()
        {
            PrankTarget target = FirstReadyTarget();
            Assert.IsNotNull(target, "No ready prank prop was available.");

            Assert.IsTrue(target.ExecutePrank(target.transform.position), "The prop refused its first prank.");
            yield return null;
            Assert.IsFalse(target.CanBePranked, "The prop did not enter cooldown.");

            Transform ring = target.transform.Find("RestRing");
            Assert.IsNotNull(ring, "A cooling-down prop should show a rest ring.");
            Assert.IsTrue(ring.gameObject.activeSelf, "The rest ring should be visible while cooling down.");

            // Advance Time.time past the cooldown without slowing the suite down.
            Time.timeScale = 25f;
            yield return new WaitForSecondsRealtime(1f);
            Time.timeScale = 1f;
            yield return null;

            Assert.IsTrue(target.CanBePranked, "The prop never became prankable again after its cooldown.");
            Assert.IsFalse(ring.gameObject.activeSelf, "The rest ring should hide once the prop is ready again.");
            Assert.IsTrue(target.ExecutePrank(target.transform.position),
                "The prop stayed permanently spent after one prank.");
        }

        [UnityTest]
        public IEnumerator BananaPeelStaysVisibleAfterTheEffectEnds()
        {
            PrankTarget banana = FirstReadyTargetOfType(PrankType.BananaPeel);
            Assert.IsNotNull(banana, "Level 1 has no banana peel prop.");

            Assert.IsTrue(banana.ExecutePrank(banana.transform.position), "The banana prop refused the prank.");
            yield return null;

            Assert.IsNotNull(GameObject.Find("BananaPeel0"),
                "The dropped banana peel was not created.");

            // The effect root self-destructs after 0.1 s. The peels must not go
            // with it.
            yield return new WaitForSeconds(0.35f);
            Assert.IsNotNull(GameObject.Find("BananaPeel0"),
                "The banana peel vanished together with the effect root.");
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

        private static PrankTarget FirstReadyTarget(PrankTarget except = null)
        {
            for (int i = 0; i < PrankTarget.Active.Count; i++)
            {
                PrankTarget target = PrankTarget.Active[i];
                if (target != null && target != except && target.CanBePranked)
                {
                    return target;
                }
            }

            return null;
        }

        private static PrankTarget FirstReadyTargetOfType(PrankType type)
        {
            for (int i = 0; i < PrankTarget.Active.Count; i++)
            {
                PrankTarget target = PrankTarget.Active[i];
                if (target != null && target.Type == type && target.CanBePranked)
                {
                    return target;
                }
            }

            return null;
        }
    }
}
