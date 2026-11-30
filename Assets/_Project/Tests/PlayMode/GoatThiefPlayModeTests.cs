using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.AI;
using ZooChaos.Core;
using ZooChaos.Levels;
using ZooChaos.Levels.Mechanics;
using ZooChaos.Pranks;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// End-to-end goat thief coverage on the first Petting Zoo level: a hidden
    /// monkey is never robbed, and once visible the goat takes coins and leaves a
    /// recoverable pile.
    /// </summary>
    public sealed class GoatThiefPlayModeTests
    {
        private const float LoadTimeoutSeconds = 20f;

        [UnitySetUp]
        public IEnumerator LoadPettingZoo()
        {
            GoatThief.ClearRegistry();
            StolenCoinPile.ClearRegistry();
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();

            yield return SceneManager.LoadSceneAsync("Level_03_PettingZoo", LoadSceneMode.Single);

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
            GoatThief.ClearRegistry();
            StolenCoinPile.ClearRegistry();
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();
        }

        [UnityTest]
        public IEnumerator HiddenMonkeyIsNotRobbedByGoat()
        {
            LevelController level = LevelController.Instance;
            GameManager manager = GameManager.Instance;
            Assert.IsNotNull(manager, "GameManager was not available in the level.");
            Assert.AreEqual(LevelMechanic.GoatThief, level.Definition.mechanic,
                "Level 3 should carry the GoatThief signature mechanic.");
            Assert.GreaterOrEqual(GoatThief.Active.Count, 1, "No goat thief spawned.");

            GoatThief goat = GoatThief.Active[0];
            Assert.IsNotNull(goat, "The goat thief component was missing.");
            goat.BindPlayer(level.Player);

            manager.Save.coins = 20;
            manager.SaveNow();
            int before = manager.Coins;

            level.Player.SetHidden(true);
            goat.transform.position = level.Player.transform.position + Vector3.forward * 1f;
            yield return new WaitForSeconds(GoatThiefRules.StartupDelaySeconds + 0.5f);

            Assert.IsTrue(level.Player.IsHidden, "The monkey should still be hidden.");
            Assert.AreEqual(before, manager.Coins,
                "The goat stole coins while the monkey was hidden.");
            Assert.AreEqual(0, goat.CarriedCoins,
                "The goat should not carry coins taken from a hidden monkey.");

            level.Player.SetHidden(false);
            goat.transform.position = level.Player.transform.position + Vector3.forward * 1f;
            yield return null;
            yield return null;
            yield return new WaitForSeconds(0.1f);

            Assert.Less(manager.Coins, before,
                "The goat did not steal after the monkey became visible.");
            Assert.GreaterOrEqual(goat.CarriedCoins, 1,
                "The goat did not carry the stolen coins.");
            Assert.GreaterOrEqual(StolenCoinPile.Active.Count, 1,
                "No recoverable coin pile was created for the stolen coins.");
        }
    }
}
