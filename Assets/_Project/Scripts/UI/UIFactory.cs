using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using ZooChaos.Audio;

namespace ZooChaos.UI
{
    /// <summary>
    /// Builds UGUI + TextMeshPro widgets at runtime. Rounded sprites are
    /// generated once so the placeholder UI still reads as a finished cartoon
    /// game without importing art.
    /// </summary>
    public static class UIFactory
    {
        public static readonly Color Cream = new Color(0.996f, 0.965f, 0.898f);
        public static readonly Color Ink = new Color(0.149f, 0.133f, 0.106f);
        public static readonly Color Green = new Color(0.18f, 0.55f, 0.34f);
        public static readonly Color Yellow = new Color(1f, 0.788f, 0.235f);
        public static readonly Color Orange = new Color(1f, 0.549f, 0.259f);
        public static readonly Color Blue = new Color(0.306f, 0.647f, 0.851f);
        public static readonly Color Red = new Color(0.902f, 0.298f, 0.298f);
        public static readonly Color Card = new Color(1f, 0.976f, 0.929f, 0.98f);
        public static readonly Color Dim = new Color(0.05f, 0.04f, 0.03f, 0.68f);
        public static readonly Color Muted = new Color(0.42f, 0.38f, 0.32f);
        public static readonly Color Shadow = new Color(0.1f, 0.09f, 0.07f, 0.22f);

        private static Sprite _rounded;
        private static Sprite _circle;
        private static Sprite _gradient;

        public static Sprite Rounded
        {
            get
            {
                if (_rounded == null)
                {
                    _rounded = BuildRounded(64, 18);
                }

                return _rounded;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (_circle == null)
                {
                    _circle = BuildCircle(64);
                }

                return _circle;
            }
        }

        public static Sprite Gradient
        {
            get
            {
                if (_gradient == null)
                {
                    _gradient = BuildGradient();
                }

                return _gradient;
            }
        }

        /// <summary>Creates a screen-space canvas scaled to a 1920x1080 landscape reference.</summary>
        public static Canvas CreateCanvas(string name, int sortingOrder)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            Canvas canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static RectTransform CreateRect(Transform parent, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
            return rect;
        }

        /// <summary>Positions a rect at a fixed anchor with a pixel size.</summary>
        public static RectTransform Place(RectTransform rect, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static Image Panel(Transform parent, string name, Color color, bool rounded = true)
        {
            RectTransform rect = CreateRect(parent, name);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            if (rounded)
            {
                image.sprite = Rounded;
                image.type = Image.Type.Sliced;
            }
            else
            {
                image.sprite = null;
            }

            return image;
        }

        public static Image Fullscreen(Transform parent, string name, Color color)
        {
            Image image = Panel(parent, name, color, false);
            image.raycastTarget = true;
            return image;
        }

        public static TextMeshProUGUI Text(
            Transform parent,
            string name,
            string content,
            float size,
            Color color,
            TextAlignmentOptions alignment = TextAlignmentOptions.Center)
        {
            RectTransform rect = CreateRect(parent, name);
            TextMeshProUGUI text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (TMP_Settings.defaultFontAsset != null)
            {
                text.font = TMP_Settings.defaultFontAsset;
            }

            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.raycastTarget = false;
            text.margin = new Vector4(4f, 2f, 4f, 2f);
            return text;
        }

        /// <summary>Creates a rounded button with a centered label.</summary>
        public static Button Button(
            Transform parent,
            string name,
            string label,
            Color background,
            Color foreground,
            Action onClick,
            float fontSize = 32f)
        {
            RectTransform rect = CreateRect(parent, name);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = Rounded;
            image.type = Image.Type.Sliced;
            image.color = background;

            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.92f);
            colors.pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.58f, 0.58f, 0.58f, 0.45f);
            colors.fadeDuration = 0.08f;
            button.colors = colors;

            if (onClick != null)
            {
                button.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.Play("click", 0.6f);
                    onClick();
                });
            }

            TextMeshProUGUI text = Text(rect, "Label", label, fontSize, foreground);
            text.rectTransform.offsetMin = new Vector2(16f, 6f);
            text.rectTransform.offsetMax = new Vector2(-16f, -6f);
            text.textWrappingMode = TextWrappingModes.NoWrap;
            return button;
        }

        /// <summary>Creates a rounded progress bar and returns the fill image.</summary>
        public static Image ProgressBar(Transform parent, string name, Color background, Color fillColor, out Image fillImage)
        {
            Image bg = Panel(parent, name, background);
            Image fill = Panel(bg.rectTransform, "Fill", fillColor);
            RectTransform rect = fill.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(5f, 5f);
            rect.offsetMax = new Vector2(-5f, -5f);

            fill.sprite = Circle;
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;
            fill.fillAmount = 1f;
            fillImage = fill;
            return bg;
        }

        /// <summary>Solid diamond used for stars and hearts without relying on font glyphs.</summary>
        public static Image Diamond(Transform parent, string name, Color color, float size)
        {
            Image image = Panel(parent, name, color, false);
            RectTransform rect = image.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(size, size);
            rect.localRotation = Quaternion.Euler(0f, 0f, 45f);
            return image;
        }

        public static Image CircleImage(Transform parent, string name, Color color, float size)
        {
            Image image = Panel(parent, name, color);
            image.sprite = Circle;
            image.type = Image.Type.Simple;
            RectTransform rect = image.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(size, size);
            return image;
        }

        /// <summary>Creates a tintable UI icon from a prebuilt alpha sprite.</summary>
        public static Image IconImage(Transform parent, string name, Sprite sprite, Color color, float size)
        {
            RectTransform rect = CreateRect(parent, name);
            Image image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.type = Image.Type.Simple;
            image.preserveAspect = true;
            image.raycastTarget = false;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(size, size);
            return image;
        }

        /// <summary>Adds a soft drop shadow behind a card image.</summary>
        public static Image CardPanel(Transform parent, string name, Color color)
        {
            Image shadow = Panel(parent, name + "Shadow", Shadow);
            shadow.rectTransform.anchoredPosition = new Vector2(0f, -10f);
            Image card = Panel(parent, name, color);
            return card;
        }

        /// <summary>Convenience for the standard full-screen dim behind modal cards.</summary>
        public static Image ModalBackdrop(Transform parent, string name)
        {
            Image backdrop = Fullscreen(parent, name, Dim);
            return backdrop;
        }

        private static Sprite BuildRounded(int size, int radius)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "ZooRounded",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            Color[] pixels = new Color[size * size];
            float r = radius;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nearestX = Mathf.Clamp(x, r, size - 1 - r);
                    float nearestY = Mathf.Clamp(y, r, size - 1 - r);
                    float distance = Vector2.Distance(new Vector2(x, y), new Vector2(nearestX, nearestY));
                    float alpha = Mathf.Clamp01(r - distance);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f),
                100f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
        }

        private static Sprite BuildCircle(int size)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "ZooCircle",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            Color[] pixels = new Color[size * size];
            Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
            float radius = size * 0.5f - 1f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = Mathf.Clamp01(radius - distance);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        private static Sprite BuildGradient()
        {
            const int height = 128;
            Texture2D texture = new Texture2D(4, height, TextureFormat.RGBA32, false)
            {
                name = "ZooGradient",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            Color[] pixels = new Color[4 * height];
            for (int y = 0; y < height; y++)
            {
                float t = y / (float)(height - 1);
                Color value = new Color(t, t, t, 1f);
                for (int x = 0; x < 4; x++)
                {
                    pixels[y * 4 + x] = value;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 4f, height), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
