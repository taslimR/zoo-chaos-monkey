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
    /// Confirms settings changes reach a running level, not just the menu.
    /// </summary>
    public sealed class SettingsPlayModeTests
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

            GameManager manager = GameManager.Instance;
            Assert.IsNotNull(manager, "GameManager was not available in the level.");
            manager.Save.leftHanded = false;
            yield return null;
        }

        [TearDown]
        public void RestoreDefaults()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.Save.leftHanded = false;
                GameManager.Instance.Save.reduceMotion = false;
            }

            PrankTarget.ClearRegistry();
            NpcController.ClearRegistry();
        }

        [UnityTest]
        public IEnumerator LeftHandedSettingFlipsTheTouchLayoutLive()
        {
            GameObject joystickObject = GameObject.Find("Joystick");
            GameObject prankObject = GameObject.Find("PrankButton");
            Assert.IsNotNull(joystickObject, "The HUD joystick was not built.");
            Assert.IsNotNull(prankObject, "The HUD PRANK button was not built.");

            RectTransform joystick = joystickObject.GetComponent<RectTransform>();
            RectTransform prank = prankObject.GetComponent<RectTransform>();

            Assert.AreEqual(0f, joystick.anchorMin.x, 0.001f);
            Assert.AreEqual(1f, prank.anchorMin.x, 0.001f);

            GameManager.Instance.Save.leftHanded = true;
            yield return null;
            yield return null;

            Assert.AreEqual(1f, joystick.anchorMin.x, 0.001f, "The joystick did not move to the right side.");
            Assert.AreEqual(0f, prank.anchorMin.x, 0.001f, "The action buttons did not move to the left side.");
            Assert.Less(joystick.anchoredPosition.x, 0f, "The right-side joystick kept its positive offset.");
            Assert.Greater(prank.anchoredPosition.x, 0f, "The left-side action button kept its negative offset.");
        }
    }
}
