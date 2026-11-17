using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using ZooChaos.AI;
using ZooChaos.Core;
using ZooChaos.Pranks;
using ZooChaos.UI;

namespace ZooChaos.Tests.PlayMode
{
    /// <summary>
    /// Smoke test for the boot flow: services come up and the menu scene loads
    /// without the player touching anything.
    /// </summary>
    public sealed class BootFlowTests
    {
        [UnityTest]
        public IEnumerator BootCreatesServicesAndLoadsMainMenu()
        {
            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();

            yield return SceneManager.LoadSceneAsync("Boot", LoadSceneMode.Single);

            float deadline = Time.realtimeSinceStartup + 20f;
            while (SceneManager.GetActiveScene().name != "MainMenu" && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name, "Boot did not hand off to the main menu.");
            Assert.IsNotNull(GameManager.Instance, "GameManager was not created.");
            Assert.IsNotNull(GameManager.Instance.Save, "Save profile was not loaded.");
            Assert.Greater(GameManager.Instance.Save.coins, 0, "Default coins are missing from the profile.");
            Assert.IsNotNull(SceneLoader.Instance, "SceneLoader is missing.");
            Assert.IsNotNull(Object.FindAnyObjectByType<MenuController>(), "Main menu UI did not spawn.");
            Assert.IsNotNull(Object.FindAnyObjectByType<Canvas>(), "Main menu has no Canvas.");
            Assert.IsNull(GameObject.Find("Menu_StartupError"),
                "The menu fell back to its startup error screen.");

            GameObject canvas = GameObject.Find("Menu_Canvas");
            Assert.IsNotNull(canvas, "Menu canvas was not found.");
            Transform quitConfirm = canvas.transform.Find("SafeArea/QuitConfirm");
            Assert.IsNotNull(quitConfirm, "The quit confirmation alert was not built.");
            Assert.IsFalse(quitConfirm.gameObject.activeSelf,
                "The quit confirmation alert should start hidden.");

            Transform howToPlay = canvas.transform.Find("SafeArea/HowToPlayScreen");
            Assert.IsNotNull(howToPlay, "The HOW TO PLAY screen was not built.");
            Assert.IsFalse(howToPlay.gameObject.activeSelf,
                "The HOW TO PLAY screen should start hidden.");

            yield return null;
        }
    }
}
