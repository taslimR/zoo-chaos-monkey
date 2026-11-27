using NUnit.Framework;
using UnityEngine;
using ZooChaos.Player;
using ZooChaos.UI;
using ZooChaos.Utils;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Covers the settings that used to be stored but ignored: handedness
    /// anchors, camera sensitivity, and vibration gating.
    /// </summary>
    public sealed class SettingsTests
    {
        [Test]
        public void RightHandedLayoutKeepsStickLeftAndActionsRight()
        {
            HudController.TouchControlsLayout layout = HudController.GetTouchLayout(false);

            Assert.AreEqual(new Vector2(0f, 0f), layout.JoystickAnchor);
            Assert.AreEqual(new Vector2(0f, 0f), layout.JoystickPivot);
            Assert.AreEqual(new Vector2(58f, 58f), layout.JoystickPosition);
            Assert.AreEqual(new Vector2(1f, 0f), layout.ActionAnchor);
            Assert.AreEqual(new Vector2(0.5f, 0.5f), layout.ActionPivot);
            Assert.IsFalse(layout.Mirrored);
            Assert.AreEqual(new Vector2(-320f, 255f), layout.ActionPosition(new Vector2(-320f, 255f)));
        }

        [Test]
        public void LeftHandedLayoutMirrorsStickAndActions()
        {
            HudController.TouchControlsLayout layout = HudController.GetTouchLayout(true);

            Assert.AreEqual(new Vector2(1f, 0f), layout.JoystickAnchor);
            Assert.AreEqual(new Vector2(1f, 0f), layout.JoystickPivot);
            Assert.AreEqual(new Vector2(-58f, 58f), layout.JoystickPosition);
            Assert.AreEqual(new Vector2(0f, 0f), layout.ActionAnchor);
            Assert.IsTrue(layout.Mirrored);
            Assert.AreEqual(new Vector2(320f, 255f), layout.ActionPosition(new Vector2(-320f, 255f)));
            Assert.AreEqual(new Vector2(135f, 388f), layout.ActionPosition(new Vector2(-135f, 388f)));
        }

        [Test]
        public void HapticsRequireBothTheSettingAndAMobilePlatform()
        {
            Assert.IsTrue(Haptics.ShouldVibrate(true, true));
            Assert.IsFalse(Haptics.ShouldVibrate(true, false));
            Assert.IsFalse(Haptics.ShouldVibrate(false, true));
            Assert.IsFalse(Haptics.ShouldVibrate(false, false));
        }

        [Test]
        public void HapticsCallsAreSafeOnDesktop()
        {
            Assert.DoesNotThrow(() => Haptics.Light());
            Assert.DoesNotThrow(() => Haptics.Medium());
            Assert.DoesNotThrow(() => Haptics.Heavy());
        }

        [Test]
        public void CameraSensitivityCombinesConfigAndProfile()
        {
            Assert.AreEqual(1.5f, ThirdPersonCamera.CombineSensitivity(1f, 1.5f), 0.0001f);
            Assert.AreEqual(0.6f, ThirdPersonCamera.CombineSensitivity(1.2f, 0.5f), 0.0001f);
        }

        [Test]
        public void CameraSensitivityFallsBackWhenAValueIsMissing()
        {
            Assert.AreEqual(1.3f, ThirdPersonCamera.CombineSensitivity(0f, 1.3f), 0.0001f);
            Assert.AreEqual(1f, ThirdPersonCamera.CombineSensitivity(1f, 0f), 0.0001f);
        }

        [Test]
        public void CameraSensitivityClampsHighValuesAndFallsBackBelowZero()
        {
            Assert.AreEqual(6f, ThirdPersonCamera.CombineSensitivity(10f, 10f), 0.0001f);
            Assert.AreEqual(1f, ThirdPersonCamera.CombineSensitivity(-4f, -2f), 0.0001f);
        }
    }
}
