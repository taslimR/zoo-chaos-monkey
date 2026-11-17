using NUnit.Framework;
using UnityEngine;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the touch stick maths. The area uses a bottom-left pivot, so the
    /// rect centre must be removed before the value can be read as a direction.
    /// </summary>
    public sealed class VirtualJoystickTests
    {
        private static readonly Vector2 Center = new Vector2(155f, 155f);
        private const float Radius = 110f;

        [Test]
        public void CenterOfAreaIsDeadZone()
        {
            Vector2 value = VirtualJoystick.ToStickValue(Center, Center, Radius);

            Assert.AreEqual(Vector2.zero, value);
        }

        [Test]
        public void EveryDirectionMapsToMatchingStickValue()
        {
            AssertDirection(new Vector2(1f, 0f), new Vector2(1f, 0f));
            AssertDirection(new Vector2(-1f, 0f), new Vector2(-1f, 0f));
            AssertDirection(new Vector2(0f, 1f), new Vector2(0f, 1f));
            AssertDirection(new Vector2(0f, -1f), new Vector2(0f, -1f));
            AssertDirection(new Vector2(0.7071f, 0.7071f), new Vector2(0.7071f, 0.7071f));
        }

        [Test]
        public void DraggingPastTheRadiusClampsToUnitLength()
        {
            Vector2 value = VirtualJoystick.ToStickValue(Center + new Vector2(500f, -500f), Center, Radius);

            Assert.AreEqual(1f, value.magnitude, 0.0001f);
            Assert.Greater(value.x, 0f, "Rightward drag should stay rightward.");
            Assert.Less(value.y, 0f, "Downward drag should stay downward.");
        }

        [Test]
        public void HalfDragProducesHalfMagnitude()
        {
            Vector2 value = VirtualJoystick.ToStickValue(Center + new Vector2(0f, Radius * 0.5f), Center, Radius);

            Assert.AreEqual(0.5f, value.magnitude, 0.0001f);
        }

        [Test]
        public void ZeroRadiusReturnsZeroInsteadOfDividing()
        {
            Vector2 value = VirtualJoystick.ToStickValue(Center + new Vector2(20f, 20f), Center, 0f);

            Assert.AreEqual(Vector2.zero, value);
        }

        private static void AssertDirection(Vector2 localOffset, Vector2 expected)
        {
            Vector2 value = VirtualJoystick.ToStickValue(Center + localOffset * Radius, Center, Radius);

            Assert.AreEqual(expected.x, value.x, 0.001f);
            Assert.AreEqual(expected.y, value.y, 0.001f);
        }
    }
}
