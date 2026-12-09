using System;
using UnityEngine;

namespace ZooChaos.UI
{
    /// <summary>
    /// Procedural, tintable icons for the runtime HUD. Every icon is a white
    /// anti-aliased alpha mask, so an <see cref="UnityEngine.UI.Image"/> can tint
    /// it to match a card or action button without importing art assets.
    /// </summary>
    public static class UIIcons
    {
        private const int IconSize = 128;

        private static readonly Vector2[] StarPoints = BuildStar(0.82f, 0.34f, 5);
        private static readonly Vector2[] HeartTriangle =
        {
            new Vector2(-0.62f, 0.16f),
            new Vector2(0.62f, 0.16f),
            new Vector2(0f, -0.74f)
        };

        private static readonly Vector2[] ArrowPoints =
        {
            new Vector2(0f, 0.86f),
            new Vector2(-0.58f, -0.02f),
            new Vector2(-0.2f, -0.02f),
            new Vector2(-0.2f, -0.8f),
            new Vector2(0.2f, -0.8f),
            new Vector2(0.2f, -0.02f),
            new Vector2(0.58f, -0.02f)
        };

        private static readonly Vector2[] PlayPoints =
        {
            new Vector2(-0.46f, 0.76f),
            new Vector2(0.72f, 0f),
            new Vector2(-0.46f, -0.76f)
        };

        private static readonly Vector2[] BagPoints =
        {
            new Vector2(-0.54f, 0.1f),
            new Vector2(0.54f, 0.1f),
            new Vector2(0.6f, -0.76f),
            new Vector2(-0.6f, -0.76f)
        };

        private static Sprite _target;
        private static Sprite _clock;
        private static Sprite _check;
        private static Sprite _star;
        private static Sprite _heart;
        private static Sprite _sparkle;
        private static Sprite _jump;
        private static Sprite _throw;
        private static Sprite _sneak;
        private static Sprite _eye;
        private static Sprite _pause;
        private static Sprite _joystick;
        private static Sprite _ring;
        private static Sprite _arrow;
        private static Sprite _banana;
        private static Sprite _gear;
        private static Sprite _bag;
        private static Sprite _lock;
        private static Sprite _play;
        private static Sprite _cross;

        public static Sprite Target => Get(ref _target, "ZooIconTarget", TargetMask);

        public static Sprite Clock => Get(ref _clock, "ZooIconClock", ClockMask);

        public static Sprite Check => Get(ref _check, "ZooIconCheck", CheckMask);

        public static Sprite Star => Get(ref _star, "ZooIconStar", StarMask);

        public static Sprite Heart => Get(ref _heart, "ZooIconHeart", HeartMask);

        public static Sprite Sparkle => Get(ref _sparkle, "ZooIconSparkle", SparkleMask);

        public static Sprite Jump => Get(ref _jump, "ZooIconJump", JumpMask);

        public static Sprite Throw => Get(ref _throw, "ZooIconThrow", ThrowMask);

        public static Sprite Sneak => Get(ref _sneak, "ZooIconSneak", SneakMask);

        public static Sprite Eye => Get(ref _eye, "ZooIconEye", EyeMask);

        public static Sprite Pause => Get(ref _pause, "ZooIconPause", PauseMask);

        public static Sprite Joystick => Get(ref _joystick, "ZooIconJoystick", JoystickMask);

        public static Sprite Ring => Get(ref _ring, "ZooIconRing", RingMask);

        public static Sprite Arrow => Get(ref _arrow, "ZooIconArrow", ArrowMask);

        public static Sprite Play => Get(ref _play, "ZooIconPlay", PlayMask);

        /// <summary>Explicit X mark used for lost lives in color-blind-safe mode.</summary>
        public static Sprite Cross => Get(ref _cross, "ZooIconCross", CrossMask);

        public static Sprite Banana => Get(ref _banana, "ZooIconBanana", BananaMask);

        public static Sprite Gear => Get(ref _gear, "ZooIconGear", GearMask);

        public static Sprite Bag => Get(ref _bag, "ZooIconBag", BagMask);

        public static Sprite Lock => Get(ref _lock, "ZooIconLock", LockMask);

        private static Sprite Get(ref Sprite cached, string name, Func<Vector2, float> mask)
        {
            if (cached == null)
            {
                cached = Create(name, mask);
            }

            return cached;
        }

        private static Sprite Create(string name, Func<Vector2, float> mask)
        {
            Texture2D texture = new Texture2D(IconSize, IconSize, TextureFormat.RGBA32, false)
            {
                name = name,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            Color[] pixels = new Color[IconSize * IconSize];
            float pixel = 2f / IconSize;
            for (int y = 0; y < IconSize; y++)
            {
                for (int x = 0; x < IconSize; x++)
                {
                    Vector2 p = new Vector2(
                        (x + 0.5f) * pixel - 1f,
                        (y + 0.5f) * pixel - 1f);
                    float alpha = Mathf.Clamp01(0.5f - mask(p) / pixel);
                    pixels[y * IconSize + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, IconSize, IconSize),
                new Vector2(0.5f, 0.5f), 100f);
        }

        private static float TargetMask(Vector2 p)
        {
            float ring = RingShape(p, Vector2.zero, 0.6f, 0.085f);
            float dot = Circle(p, Vector2.zero, 0.16f);
            float ticks = Union(
                Capsule(p, new Vector2(0f, 0.7f), new Vector2(0f, 0.88f), 0.045f),
                Union(
                    Capsule(p, new Vector2(0f, -0.7f), new Vector2(0f, -0.88f), 0.045f),
                    Union(
                        Capsule(p, new Vector2(0.7f, 0f), new Vector2(0.88f, 0f), 0.045f),
                        Capsule(p, new Vector2(-0.7f, 0f), new Vector2(-0.88f, 0f), 0.045f))));
            return Union(Union(ring, dot), ticks);
        }

        private static float ClockMask(Vector2 p)
        {
            float ring = RingShape(p, Vector2.zero, 0.66f, 0.08f);
            float hour = Capsule(p, Vector2.zero, new Vector2(0f, 0.36f), 0.055f);
            float minute = Capsule(p, Vector2.zero, new Vector2(0.29f, 0.1f), 0.055f);
            float center = Circle(p, Vector2.zero, 0.07f);
            return Union(Union(ring, hour), Union(minute, center));
        }

        private static float CheckMask(Vector2 p)
        {
            float shortArm = Capsule(p, new Vector2(-0.64f, -0.02f), new Vector2(-0.2f, -0.46f), 0.12f);
            float longArm = Capsule(p, new Vector2(-0.2f, -0.46f), new Vector2(0.68f, 0.42f), 0.12f);
            return Union(shortArm, longArm);
        }

        private static float StarMask(Vector2 p)
        {
            return Polygon(p, StarPoints);
        }

        private static float HeartMask(Vector2 p)
        {
            float left = Circle(p, new Vector2(-0.3f, 0.2f), 0.34f);
            float right = Circle(p, new Vector2(0.3f, 0.2f), 0.34f);
            float point = Polygon(p, HeartTriangle);
            return Union(Union(left, right), point);
        }

        private static float SparkleMask(Vector2 p)
        {
            float ax = Mathf.Abs(p.x);
            float ay = Mathf.Abs(p.y);
            float shape = Mathf.Sqrt(ax / 0.86f) + Mathf.Sqrt(ay / 0.86f) - 1f;
            float star = shape * 0.5f;
            float dot = Circle(p, new Vector2(0.63f, -0.63f), 0.09f);
            float spark = Circle(p, new Vector2(-0.67f, 0.57f), 0.065f);
            return Union(Union(star, dot), spark);
        }

        private static float JumpMask(Vector2 p)
        {
            float shaft = Capsule(p, new Vector2(0f, -0.62f), new Vector2(0f, 0.28f), 0.1f);
            float left = Capsule(p, new Vector2(0f, 0.28f), new Vector2(-0.42f, -0.02f), 0.1f);
            float right = Capsule(p, new Vector2(0f, 0.28f), new Vector2(0.42f, -0.02f), 0.1f);
            return Union(shaft, Union(left, right));
        }

        private static float ThrowMask(Vector2 p)
        {
            float ball = Circle(p, new Vector2(0.34f, 0.34f), 0.27f);
            float line1 = Capsule(p, new Vector2(-0.76f, -0.06f), new Vector2(-0.28f, -0.06f), 0.055f);
            float line2 = Capsule(p, new Vector2(-0.66f, 0.25f), new Vector2(-0.3f, 0.25f), 0.055f);
            float line3 = Capsule(p, new Vector2(-0.55f, -0.36f), new Vector2(-0.14f, -0.36f), 0.055f);
            return Union(Union(ball, line1), Union(line2, line3));
        }

        private static float SneakMask(Vector2 p)
        {
            float eye = EyeMask(p);
            Vector2 a = new Vector2(-0.72f, -0.72f);
            Vector2 b = new Vector2(0.72f, 0.72f);
            float gap = Capsule(p, a, b, 0.17f);
            float slash = Capsule(p, a, b, 0.07f);
            return Union(Subtract(eye, gap), slash);
        }

        private static float EyeMask(Vector2 p)
        {
            float outer = Intersect(
                Circle(p, new Vector2(-0.34f, 0f), 0.7f),
                Circle(p, new Vector2(0.34f, 0f), 0.7f));
            float pupil = Circle(p, Vector2.zero, 0.19f);
            return Subtract(outer, pupil);
        }

        private static float PauseMask(Vector2 p)
        {
            float left = RoundedBox(p, new Vector2(-0.26f, 0f), new Vector2(0.12f, 0.42f), 0.04f);
            float right = RoundedBox(p, new Vector2(0.26f, 0f), new Vector2(0.12f, 0.42f), 0.04f);
            return Union(left, right);
        }

        private static float JoystickMask(Vector2 p)
        {
            float baseRing = RingShape(p, Vector2.zero, 0.58f, 0.075f);
            float stick = Capsule(p, Vector2.zero, new Vector2(0.26f, 0.3f), 0.07f);
            float knob = Circle(p, new Vector2(0.26f, 0.3f), 0.16f);
            return Union(Union(baseRing, stick), knob);
        }

        private static float RingMask(Vector2 p)
        {
            return RingShape(p, Vector2.zero, 0.62f, 0.085f);
        }

        private static float ArrowMask(Vector2 p)
        {
            return Polygon(p, ArrowPoints);
        }

        private static float PlayMask(Vector2 p)
        {
            return Polygon(p, PlayPoints);
        }

        private static float BananaMask(Vector2 p)
        {
            float outer = Circle(p, new Vector2(-0.04f, 0.06f), 0.78f);
            float inner = Circle(p, new Vector2(0.22f, 0.3f), 0.62f);
            float body = Subtract(outer, inner);
            float tip = Circle(p, new Vector2(-0.68f, -0.48f), 0.075f);
            float stem = Capsule(p, new Vector2(0.42f, 0.48f), new Vector2(0.58f, 0.66f), 0.055f);
            return Union(Union(body, tip), stem);
        }

        private static float GearMask(Vector2 p)
        {
            float ring = RingShape(p, Vector2.zero, 0.5f, 0.105f);
            float teeth = 1f;
            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 0.25f;
                Vector2 center = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 0.72f;
                teeth = Union(teeth, RoundedBox(p, center, new Vector2(0.11f, 0.11f), 0.035f));
            }

            return Subtract(Union(ring, teeth), Circle(p, Vector2.zero, 0.17f));
        }

        private static float BagMask(Vector2 p)
        {
            float body = Polygon(p, BagPoints);
            float leftHandle = Subtract(
                RingShape(p, new Vector2(-0.28f, 0.16f), 0.13f, 0.05f),
                RoundedBox(p, new Vector2(0f, -0.08f), new Vector2(0.4f, 0.18f), 0.02f));
            float rightHandle = Subtract(
                RingShape(p, new Vector2(0.28f, 0.16f), 0.13f, 0.05f),
                RoundedBox(p, new Vector2(0f, -0.08f), new Vector2(0.4f, 0.18f), 0.02f));
            return Union(body, Union(leftHandle, rightHandle));
        }

        private static float LockMask(Vector2 p)
        {
            float body = RoundedBox(p, new Vector2(0f, -0.2f), new Vector2(0.46f, 0.34f), 0.09f);
            float shackle = Subtract(
                RingShape(p, new Vector2(0f, 0.24f), 0.3f, 0.085f),
                RoundedBox(p, new Vector2(0f, 0.1f), new Vector2(0.36f, 0.2f), 0.02f));
            float shape = Union(body, shackle);
            float keyhole = Union(
                Circle(p, new Vector2(0f, -0.14f), 0.095f),
                RoundedBox(p, new Vector2(0f, -0.3f), new Vector2(0.055f, 0.12f), 0.02f));
            return Subtract(shape, keyhole);
        }

        private static float CrossMask(Vector2 p)
        {
            return Union(
                Capsule(p, new Vector2(-0.52f, -0.52f), new Vector2(0.52f, 0.52f), 0.13f),
                Capsule(p, new Vector2(-0.52f, 0.52f), new Vector2(0.52f, -0.52f), 0.13f));
        }

        private static float Circle(Vector2 p, Vector2 center, float radius)
        {
            return (p - center).magnitude - radius;
        }

        private static float RingShape(Vector2 p, Vector2 center, float radius, float thickness)
        {
            return Mathf.Abs(Circle(p, center, radius)) - thickness;
        }

        private static float Capsule(Vector2 p, Vector2 a, Vector2 b, float radius)
        {
            Vector2 pa = p - a;
            Vector2 ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Vector2.Dot(ba, ba));
            return (pa - ba * h).magnitude - radius;
        }

        private static float RoundedBox(Vector2 p, Vector2 center, Vector2 half, float radius)
        {
            Vector2 d = new Vector2(
                Mathf.Abs(p.x - center.x),
                Mathf.Abs(p.y - center.y)) - half + new Vector2(radius, radius);
            return new Vector2(Mathf.Max(d.x, 0f), Mathf.Max(d.y, 0f)).magnitude
                   + Mathf.Min(Mathf.Max(d.x, d.y), 0f) - radius;
        }

        private static float Polygon(Vector2 p, Vector2[] vertices)
        {
            float distance = Vector2.Dot(p - vertices[0], p - vertices[0]);
            float sign = 1f;
            for (int i = 0, j = vertices.Length - 1; i < vertices.Length; j = i, i++)
            {
                Vector2 edge = vertices[j] - vertices[i];
                Vector2 toPoint = p - vertices[i];
                Vector2 closest = toPoint - edge * Mathf.Clamp01(
                    Vector2.Dot(toPoint, edge) / Vector2.Dot(edge, edge));
                distance = Mathf.Min(distance, Vector2.Dot(closest, closest));

                bool c1 = p.y >= vertices[i].y;
                bool c2 = p.y < vertices[j].y;
                bool c3 = edge.x * toPoint.y > edge.y * toPoint.x;
                if ((c1 && c2 && c3) || (!c1 && !c2 && !c3))
                {
                    sign = -sign;
                }
            }

            return sign * Mathf.Sqrt(distance);
        }

        private static Vector2[] BuildStar(float outer, float inner, int points)
        {
            Vector2[] vertices = new Vector2[points * 2];
            for (int i = 0; i < vertices.Length; i++)
            {
                float radius = i % 2 == 0 ? outer : inner;
                float angle = -Mathf.PI * 0.5f + i * Mathf.PI / points;
                vertices[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            }

            return vertices;
        }

        private static float Union(float a, float b)
        {
            return Mathf.Min(a, b);
        }

        private static float Subtract(float a, float b)
        {
            return Mathf.Max(a, -b);
        }

        private static float Intersect(float a, float b)
        {
            return Mathf.Max(a, b);
        }
    }
}
