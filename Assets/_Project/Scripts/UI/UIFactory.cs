using System;
using System.Collections.Generic;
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
        private static Sprite _gloss;
        private static readonly Dictionary<int, Sprite> RoundedByRadius = new Dictionary<int, Sprite>();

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

        /// <summary>Transparent-to-white vertical fade used for button gloss.</summary>
        public static Sprite Gloss
        {
            get
            {
                if (_gloss == null)
                {
                    _gloss = BuildGloss();
                }

                return _gloss;
            }
        }

        /// <summary>
        /// Returns a cached sliced rounded sprite for one of the theme radii.
        /// Radius 18 reuses the original <see cref="Rounded"/> sprite so the
        /// existing look does not change.
        /// </summary>
        public static Sprite RoundedFor(int radius)
        {
            int clamped = Mathf.Clamp(radius, UITheme.RadiusSmall, UITheme.RadiusLarge);
            if (clamped == UITheme.RadiusSmall)
            {
                return Rounded;
            }

            if (!RoundedByRadius.TryGetValue(clamped, out Sprite sprite) || sprite == null)
            {
                sprite = BuildRounded(96, clamped);
                RoundedByRadius[clamped] = sprite;
            }

            return sprite;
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
            text.gameObject.AddComponent<TextScaleTag>();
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
            AddAccessibilityLabel(button, label);
            return button;
        }

        /// <summary>Attaches the semantic label read by accessibility tooling.</summary>
        private static void AddAccessibilityLabel(Button button, string label)
        {
            if (button == null)
            {
                return;
            }

            AccessibilityLabel accessibility = button.gameObject.AddComponent<AccessibilityLabel>();
            accessibility.Set(label);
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

        /// <summary>
        /// Toy Diorama card: soft offset shadow, rounded fill, a thin inner
        /// highlight, and a 4 px ink outline. Returns the fill image so callers
        /// can position and tint it like the existing <see cref="Panel"/>.
        /// </summary>
        public static Image ChunkyPanel(Transform parent, string name, Color fill, Color outline, int radius)
        {
            Image panel = Panel(parent, name, fill);
            panel.sprite = RoundedFor(radius);
            panel.type = Image.Type.Sliced;

            AddShadowEffect(panel, UITheme.Shadow, new Vector2(0f, -10f));
            AddOutlineEffect(panel, outline, UITheme.OutlineThin);

            Image highlight = Panel(panel.rectTransform, "InnerHighlight",
                new Color(1f, 1f, 1f, 0.32f), false);
            highlight.raycastTarget = false;
            RectTransform highlightRect = highlight.rectTransform;
            highlightRect.anchorMin = new Vector2(0f, 1f);
            highlightRect.anchorMax = new Vector2(1f, 1f);
            highlightRect.pivot = new Vector2(0.5f, 1f);
            highlightRect.offsetMin = new Vector2(radius * 0.6f, -8f);
            highlightRect.offsetMax = new Vector2(-radius * 0.6f, -6f);

            return panel;
        }

        /// <summary>
        /// Header plaque with two folded ribbon ends and bold, outlined text.
        /// Returns the centre plaque image.
        /// </summary>
        public static Image Ribbon(Transform parent, string name, string text, Color fill, Color textColor)
        {
            Image plaque = ChunkyPanel(parent, name, fill, UITheme.Outline, UITheme.RadiusMedium);
            RectTransform rect = plaque.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(620f, 84f);

            Color foldColor = UITheme.Darken(fill, 0.22f);
            Image leftFold = Panel(rect, "FoldLeft", foldColor);
            leftFold.sprite = RoundedFor(UITheme.RadiusSmall);
            leftFold.type = Image.Type.Sliced;
            leftFold.raycastTarget = false;
            AddOutlineEffect(leftFold, UITheme.Outline, UITheme.OutlineThin);
            Place(leftFold.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-16f, 0f), new Vector2(54f, 54f));
            leftFold.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            Image rightFold = Panel(rect, "FoldRight", foldColor);
            rightFold.sprite = RoundedFor(UITheme.RadiusSmall);
            rightFold.type = Image.Type.Sliced;
            rightFold.raycastTarget = false;
            AddOutlineEffect(rightFold, UITheme.Outline, UITheme.OutlineThin);
            Place(rightFold.rectTransform, new Vector2(1f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(16f, 0f), new Vector2(54f, 54f));
            rightFold.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            TextMeshProUGUI label = Text(rect, "Label", text, UITheme.FontTitle, textColor);
            label.fontStyle = FontStyles.Bold;
            label.enableAutoSizing = true;
            label.fontSizeMin = UITheme.FontBody;
            label.fontSizeMax = UITheme.FontTitle;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            ApplyTextOutline(label, UITheme.Outline, 1.5f);
            Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(560f, 70f));

            return plaque;
        }

        /// <summary>
        /// Chunky primary button: shadow, base fill, top gloss, optional icon,
        /// outlined label, and a <see cref="UiPress"/> press offset. The
        /// existing <see cref="Button"/> method is unchanged.
        /// </summary>
        public static Button GlossyButton(
            Transform parent,
            string name,
            string label,
            Color fill,
            Color textColor,
            Action onClick,
            Vector2 size,
            Sprite icon = null)
        {
            Image baseImage = ChunkyPanel(parent, name, fill, UITheme.Outline, UITheme.RadiusMedium);
            RectTransform rect = baseImage.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;

            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = baseImage;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.94f);
            colors.pressedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.5f);
            colors.fadeDuration = 0.06f;
            button.colors = colors;

            if (onClick != null)
            {
                button.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.Play("click", 0.6f);
                    onClick();
                });
            }

            rect.gameObject.AddComponent<UiPress>();

            Image gloss = Panel(rect, "Gloss", new Color(1f, 1f, 1f, 0.35f));
            gloss.sprite = Gloss;
            gloss.type = Image.Type.Simple;
            gloss.raycastTarget = false;
            RectTransform glossRect = gloss.rectTransform;
            glossRect.anchorMin = new Vector2(0f, 0.5f);
            glossRect.anchorMax = new Vector2(1f, 1f);
            glossRect.offsetMin = new Vector2(8f, 0f);
            glossRect.offsetMax = new Vector2(-8f, -8f);

            float fontSize = Mathf.Clamp(size.y * 0.36f, UITheme.FontCaption, UITheme.FontBody);
            TextMeshProUGUI labelText = Text(rect, "Label", label, fontSize, textColor);
            labelText.fontStyle = FontStyles.Bold;
            labelText.textWrappingMode = TextWrappingModes.NoWrap;
            labelText.enableAutoSizing = true;
            labelText.fontSizeMin = UITheme.FontCaption;
            labelText.fontSizeMax = fontSize;
            ApplyTextOutline(labelText, UITheme.Outline, 1.5f);

            float iconSize = icon != null ? Mathf.Min(size.y * 0.5f, 52f) : 0f;
            if (icon != null)
            {
                Image iconImage = IconImage(rect, "Icon", icon, textColor, iconSize);
                Place(iconImage.rectTransform, new Vector2(0f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(16f + iconSize * 0.5f, 0f), new Vector2(iconSize, iconSize));
            }

            RectTransform labelRect = labelText.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(icon != null ? iconSize + 28f : 14f, 6f);
            labelRect.offsetMax = new Vector2(-14f, -6f);

            AddAccessibilityLabel(button, label);
            return button;
        }

        /// <summary>Circular chunky icon button with a soft top shine.</summary>
        public static Button IconButton(Transform parent, string name, Sprite sprite, Action onClick, float size)
        {
            Image baseImage = Panel(parent, name, UITheme.Cream);
            baseImage.sprite = Circle;
            baseImage.type = Image.Type.Simple;

            RectTransform rect = baseImage.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(size, size);

            AddShadowEffect(baseImage, UITheme.Shadow, new Vector2(0f, -8f));
            AddOutlineEffect(baseImage, UITheme.Outline, UITheme.OutlineThin);

            Image shine = CircleImage(rect, "Shine", new Color(1f, 1f, 1f, 0.28f), size * 0.5f);
            shine.raycastTarget = false;
            Place(shine.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -size * 0.16f), new Vector2(size * 0.46f, size * 0.24f));

            Button button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = baseImage;
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.94f);
            colors.pressedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.5f);
            colors.fadeDuration = 0.06f;
            button.colors = colors;

            if (onClick != null)
            {
                button.onClick.AddListener(() =>
                {
                    AudioManager.Instance?.Play("click", 0.6f);
                    onClick();
                });
            }

            rect.gameObject.AddComponent<UiPress>();

            if (sprite != null)
            {
                Image icon = IconImage(rect, "Icon", sprite, UITheme.Ink, size * 0.5f);
                Place(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    Vector2.zero, new Vector2(size * 0.5f, size * 0.5f));
            }

            AddAccessibilityLabel(button, name);
            return button;
        }

        /// <summary>
        /// Progress bar with flag pips at the supplied 0..1 milestones.
        /// Returns the fill image so callers can drive <c>fillAmount</c>.
        /// </summary>
        public static Image MilestoneBar(Transform parent, string name, Color fill, float[] milestones)
        {
            Image track = Panel(parent, name,
                new Color(UITheme.Ink.r, UITheme.Ink.g, UITheme.Ink.b, 0.22f));
            RectTransform trackRect = track.rectTransform;
            trackRect.anchorMin = new Vector2(0.5f, 0.5f);
            trackRect.anchorMax = new Vector2(0.5f, 0.5f);
            trackRect.pivot = new Vector2(0.5f, 0.5f);
            trackRect.anchoredPosition = Vector2.zero;
            trackRect.sizeDelta = new Vector2(560f, 28f);

            Image bar = Panel(trackRect, "Fill", fill);
            bar.sprite = Circle;
            bar.type = Image.Type.Filled;
            bar.fillMethod = Image.FillMethod.Horizontal;
            bar.fillOrigin = 0;
            bar.fillAmount = 0f;
            bar.raycastTarget = false;
            RectTransform barRect = bar.rectTransform;
            barRect.anchorMin = Vector2.zero;
            barRect.anchorMax = Vector2.one;
            barRect.offsetMin = new Vector2(4f, 4f);
            barRect.offsetMax = new Vector2(-4f, -4f);

            if (milestones != null)
            {
                for (int i = 0; i < milestones.Length; i++)
                {
                    float t = Mathf.Clamp01(milestones[i]);
                    Image pip = Panel(trackRect, "Milestone" + i, UITheme.Cream);
                    pip.raycastTarget = false;
                    RectTransform pipRect = pip.rectTransform;
                    pipRect.anchorMin = new Vector2(t, 0f);
                    pipRect.anchorMax = new Vector2(t, 1f);
                    pipRect.pivot = new Vector2(0.5f, 0.5f);
                    pipRect.sizeDelta = new Vector2(6f, 12f);
                    pipRect.anchoredPosition = Vector2.zero;
                    AddOutlineEffect(pip, UITheme.Outline, 2f);

                    Image flag = Panel(pipRect, "Flag", fill);
                    flag.raycastTarget = false;
                    RectTransform flagRect = flag.rectTransform;
                    flagRect.anchorMin = new Vector2(0f, 1f);
                    flagRect.anchorMax = new Vector2(0f, 1f);
                    flagRect.pivot = new Vector2(0f, 1f);
                    flagRect.sizeDelta = new Vector2(18f, 14f);
                    flagRect.anchoredPosition = new Vector2(3f, 0f);
                }
            }

            return bar;
        }

        /// <summary>Rotated badge such as NEW BEST or DAILY.</summary>
        public static Image Sticker(Transform parent, string name, string text, Color fill)
        {
            Image badge = ChunkyPanel(parent, name, fill, UITheme.Outline, UITheme.RadiusSmall);
            RectTransform rect = badge.rectTransform;
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(180f, 64f);
            rect.localRotation = Quaternion.Euler(0f, 0f, -10f);

            TextMeshProUGUI label = Text(rect, "Label", text, UITheme.FontCaption, UITheme.Ink);
            label.fontStyle = FontStyles.Bold;
            label.enableAutoSizing = true;
            label.fontSizeMin = 16f;
            label.fontSizeMax = UITheme.FontCaption;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            Place(label.rectTransform, Vector2.zero, Vector2.zero,
                new Vector2(10f, 4f), new Vector2(160f, 56f));

            return badge;
        }

        /// <summary>Adds or updates a chunky outline on a TMP label.</summary>
        public static void ApplyTextOutline(TMP_Text text, Color color, float width)
        {
            if (text == null)
            {
                return;
            }

            Outline outline = text.GetComponent<Outline>();
            if (outline == null)
            {
                outline = text.gameObject.AddComponent<Outline>();
            }

            outline.effectColor = color;
            outline.effectDistance = new Vector2(width, -width);
            outline.useGraphicAlpha = true;
        }

        private static void AddShadowEffect(Graphic graphic, Color color, Vector2 distance)
        {
            Shadow shadow = graphic.gameObject.AddComponent<Shadow>();
            shadow.effectColor = color;
            shadow.effectDistance = distance;
            shadow.useGraphicAlpha = false;
        }

        private static void AddOutlineEffect(Graphic graphic, Color color, float width)
        {
            Outline outline = graphic.gameObject.AddComponent<Outline>();
            outline.effectColor = color;
            outline.effectDistance = new Vector2(width, -width);
            outline.useGraphicAlpha = false;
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

        private static Sprite BuildGloss()
        {
            const int height = 64;
            Texture2D texture = new Texture2D(4, height, TextureFormat.RGBA32, false)
            {
                name = "ZooGloss",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            Color[] pixels = new Color[4 * height];
            for (int y = 0; y < height; y++)
            {
                float t = y / (float)(height - 1);
                Color value = new Color(1f, 1f, 1f, t * t);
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
