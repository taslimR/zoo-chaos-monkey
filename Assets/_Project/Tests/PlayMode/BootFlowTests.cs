using System.Collections;
using System.Text.RegularExpressions;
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

            // Another fixture may have booted the persistent services already.
            // Reset them so this still exercises a cold boot and sees the
            // initialization logs.
            if (GameBootstrap.Instance != null)
            {
                Object.Destroy(GameBootstrap.Instance.gameObject);
                yield return null;
            }

            if (LoadingScreen.Instance != null)
            {
                Object.Destroy(LoadingScreen.Instance.gameObject);
                yield return null;
            }

            ServiceLocator.Clear();

            // Debug builds log two analytics calls during GameManager.Initialize.
            // They are expected boot noise, not failures; everything else must be clean.
            LogAssert.Expect(LogType.Log, new Regex("^ZooChaos analytics property: game_version="));
            LogAssert.Expect(LogType.Log, new Regex("^ZooChaos analytics: session_start$"));

            yield return SceneManager.LoadSceneAsync("Boot", LoadSceneMode.Single);
            yield return null;

            Assert.IsNotNull(LoadingScreen.Instance, "The loading screen was not created during boot.");
            Assert.IsTrue(LoadingScreen.Instance.IsVisible, "The loading screen should be visible while the menu loads.");

            GameObject loadingCanvasObject = GameObject.Find("LoadingCanvas");
            Assert.IsNotNull(loadingCanvasObject, "The loading screen canvas was not found.");
            Canvas loadingCanvas = loadingCanvasObject.GetComponent<Canvas>();
            Assert.IsNotNull(loadingCanvas, "The loading screen has no Canvas.");
            Assert.AreEqual(100, loadingCanvas.sortingOrder, "The loading screen must sort above the menu.");

            float deadline = Time.realtimeSinceStartup + 20f;
            while (SceneManager.GetActiveScene().name != "MainMenu" && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual("MainMenu", SceneManager.GetActiveScene().name, "Boot did not hand off to the main menu.");

            float hideDeadline = Time.realtimeSinceStartup + 6f;
            while (LoadingScreen.Instance != null &&
                   LoadingScreen.Instance.IsVisible &&
                   Time.realtimeSinceStartup < hideDeadline)
            {
                yield return null;
            }

            Assert.IsNotNull(LoadingScreen.Instance, "The loading screen was destroyed instead of hiding.");
            Assert.IsFalse(LoadingScreen.Instance.IsVisible, "The loading screen never hid after the menu loaded.");
            Assert.IsFalse(LoadingScreen.Instance.gameObject.activeSelf,
                "The loading screen should deactivate after its fade.");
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

            LogAssert.NoUnexpectedReceived();
            yield return null;
        }
    }
}
