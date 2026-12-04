using NUnit.Framework;
using UnityEngine;
using ZooChaos.AI;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the keeper cue rules and the screen-edge projection that keeps
    /// off-screen arrows on the safe area.
    /// </summary>
    public sealed class ThreatIndicatorMathTests
    {
        [Test]
        public void ChasingAndSuspiciousKeepersAlwaysShow()
        {
            Assert.IsTrue(ThreatIndicatorMath.ShouldShow(NpcState.Chase, 0f));
            Assert.IsTrue(ThreatIndicatorMath.ShouldShow(NpcState.Suspicious, 0f));
        }

        [Test]
        public void CalmKeepersShowOnlyOnceSuspicionPassesTheThreshold()
        {
            Assert.IsFalse(ThreatIndicatorMath.ShouldShow(NpcState.Patrol, 0f));
            Assert.IsFalse(ThreatIndicatorMath.ShouldShow(NpcState.Wander, 0.19f));
            Assert.IsTrue(ThreatIndicatorMath.ShouldShow(NpcState.Patrol, 0.2f));
            Assert.IsTrue(ThreatIndicatorMath.ShouldShow(NpcState.Wander, 0.8f));
        }

        [Test]
        public void OnScreenTargetsAreNotMoved()
        {
            Rect rect = new Rect(-100f, -50f, 200f, 100f);

            Vector2 result = ThreatIndicatorMath.ClampToRect(
                new Vector2(20f, -10f), rect, out bool onScreen, out float angle);

            Assert.IsTrue(onScreen);
            Assert.AreEqual(new Vector2(20f, -10f), result);
            Assert.AreEqual(0f, angle);
        }

        [Test]
        public void RightEdgeTargetClampsAndPointsTheArrowRight()
        {
            Rect rect = new Rect(-100f, -50f, 200f, 100f);

            Vector2 result = ThreatIndicatorMath.ClampToRect(
                new Vector2(300f, 0f), rect, out bool onScreen, out float angle);

            Assert.IsFalse(onScreen);
            Assert.AreEqual(new Vector2(100f, 0f), result);
            Assert.AreEqual(-90f, angle, 0.001f);
        }

        [Test]
        public void TopEdgeTargetClampsAndLeavesTheArrowUp()
        {
            Rect rect = new Rect(-100f, -50f, 200f, 100f);

            Vector2 result = ThreatIndicatorMath.ClampToRect(
                new Vector2(0f, 200f), rect, out bool onScreen, out float angle);

            Assert.IsFalse(onScreen);
            Assert.AreEqual(new Vector2(0f, 50f), result);
            Assert.AreEqual(0f, angle, 0.001f);
        }

        [Test]
        public void DiagonalTargetStopsAtTheFirstEdgeItCrosses()
        {
            Rect rect = new Rect(-100f, -50f, 200f, 100f);

            Vector2 result = ThreatIndicatorMath.ClampToRect(
                new Vector2(200f, 200f), rect, out bool onScreen, out _);

            Assert.IsFalse(onScreen);
            Assert.AreEqual(new Vector2(50f, 50f), result);
        }

        [Test]
        public void CentrePointCountsAsOnScreen()
        {
            Rect rect = new Rect(-100f, -50f, 200f, 100f);

            Vector2 result = ThreatIndicatorMath.ClampToRect(
                Vector2.zero, rect, out bool onScreen, out float angle);

            // A zero-size point at the centre counts as on-screen and is not moved.
            Assert.IsTrue(onScreen);
            Assert.AreEqual(Vector2.zero, result);
            Assert.AreEqual(0f, angle);
        }
    }
}
