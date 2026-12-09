using NUnit.Framework;
using UnityEngine;
using ZooChaos.UI;

namespace ZooChaos.Tests.EditMode
{
    /// <summary>
    /// Guards the procedural HUD icon set: every icon must be a readable,
    /// tintable alpha mask rather than a solid or empty texture.
    /// </summary>
    public sealed class UIIconsTests
    {
        /// <summary>
        /// Read through the cached properties on every test run. A previous
        /// PlayMode session can destroy the generated sprites while the static
        /// field references survive, so snapshotting the array would keep dead
        /// objects around; the properties rebuild them on demand.
        /// </summary>
        private static Sprite[] CurrentIcons => new[]
        {
            UIIcons.Target,
            UIIcons.Clock,
            UIIcons.Check,
            UIIcons.Star,
            UIIcons.Heart,
            UIIcons.Sparkle,
            UIIcons.Jump,
            UIIcons.Throw,
            UIIcons.Sneak,
            UIIcons.Eye,
            UIIcons.Pause,
            UIIcons.Joystick,
            UIIcons.Ring,
            UIIcons.Arrow,
            UIIcons.Play,
            UIIcons.Banana,
            UIIcons.Gear,
            UIIcons.Bag,
            UIIcons.Lock,
            UIIcons.Cross
        };

        [Test]
        public void EveryIconHasVisibleAndTransparentPixels()
        {
            foreach (Sprite sprite in CurrentIcons)
            {
                Assert.IsNotNull(sprite, "An icon sprite was not generated.");
                Texture2D texture = sprite.texture;
                Assert.IsNotNull(texture);

                Color[] pixels = texture.GetPixels();
                int visible = 0;
                for (int i = 0; i < pixels.Length; i++)
                {
                    if (pixels[i].a > 0.5f)
                    {
                        visible++;
                    }
                }

                Assert.Greater(visible, 40, $"{sprite.name} is effectively empty.");
                Assert.Less(visible, pixels.Length, $"{sprite.name} has no transparent background.");
            }
        }

        [Test]
        public void IconsAreCachedInsteadOfRebuilt()
        {
            Assert.AreSame(UIIcons.Heart, UIIcons.Heart);
            Assert.AreSame(UIIcons.Sparkle, UIIcons.Sparkle);
            Assert.AreNotSame(UIIcons.Heart, UIIcons.Sparkle);
        }

        [Test]
        public void ThreatAndCompassIconsUseDistinctTextures()
        {
            string ring = UIIcons.Ring.texture.name;
            string arrow = UIIcons.Arrow.texture.name;
            string banana = UIIcons.Banana.texture.name;

            Assert.AreNotEqual(ring, arrow);
            Assert.AreNotEqual(ring, banana);
            Assert.AreNotEqual(arrow, banana);
        }

        [Test]
        public void DestroyedIconIsRebuiltOnNextAccess()
        {
            Sprite first = UIIcons.Banana;
            Assert.IsNotNull(first);

            Object.DestroyImmediate(first);

            Sprite rebuilt = UIIcons.Banana;
            Assert.IsNotNull(rebuilt, "A destroyed cached icon was not rebuilt.");
            Assert.AreNotSame(first, rebuilt);
        }
    }
}
