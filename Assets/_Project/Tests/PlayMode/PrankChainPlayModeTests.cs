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
    /// Verifies that one prank can chain into nearby props and pays the chain
    /// bonus, using two isolated props so the result is deterministic.
    /// </summary>
    public sealed class PrankChainPlayModeTests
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
        public void ClearRegistries()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();
        }

        [UnityTest]
        public IEnumerator OnePrankChainsToAdjacentPropsAndAwardsBonusChaos()
        {
            LevelController level = LevelController.Instance;
            PrankChainRunner runner = level.GetComponent<PrankChainRunner>();
            Assert.IsNotNull(runner, "The level root did not create a PrankChainRunner.");

            // Isolate the two test props so level scenery cannot join the burst.
            PrankTarget[] existing = new PrankTarget[PrankTarget.Active.Count];
            for (int i = 0; i < existing.Length; i++)
            {
                existing[i] = PrankTarget.Active[i];
            }

            for (int i = 0; i < existing.Length; i++)
            {
                if (existing[i] != null)
                {
                    existing[i].gameObject.SetActive(false);
                }
            }

            yield return null;

            Vector3 origin = level.Player.transform.position + new Vector3(6f, 0f, 0f);
            PrankTarget first = CreateTarget(level.transform, "ChainFirst", origin);
            PrankTarget second = CreateTarget(level.transform, "ChainSecond", origin + new Vector3(1.5f, 0f, 0f));
            yield return null;

            Assert.IsTrue(first.CanBePranked, "The first test prop started on cooldown.");
            Assert.IsTrue(second.CanBePranked, "The second test prop started on cooldown.");

            int chaosBefore = level.Chaos.Score;
            Assert.IsTrue(first.ExecutePrank(origin), "The first prop refused its prank.");

            yield return new WaitForSecondsRealtime(PrankChainRules.DelaySeconds + 0.2f);
            yield return null;

            Assert.IsFalse(first.CanBePranked, "The pressed prop did not enter cooldown.");
            Assert.IsFalse(second.CanBePranked, "The adjacent prop was not chained.");
            Assert.GreaterOrEqual(runner.ChainCount, 1, "The runner did not record a chained prop.");

            int gained = level.Chaos.Score - chaosBefore;
            Assert.Greater(gained, Mathf.RoundToInt(first.ChaosPoints),
                "One press did not award more chaos than a single prank.");
        }

        private static PrankTarget CreateTarget(Transform parent, string name, Vector3 position)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;

            PrankTarget target = go.AddComponent<PrankTarget>();
            target.Configure(PrankType.SignSwap, name, "Prank " + name, 20f, 10f, 3f,
                NpcReactionType.Scream, new Color(1f, 0.8f, 0.3f));
            return target;
        }
    }
}
