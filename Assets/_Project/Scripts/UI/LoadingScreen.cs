using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ZooChaos.UI
{
    /// <summary>
    /// Persistent branded loading screen. It owns a screen-space canvas above
    /// every other UI, shows full-bleed key art with a smooth monotonic bar,
    /// and fades out only after the minimum visible time so a fast boot still
    /// reads as a deliberate brand moment.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LoadingScreen : MonoBehaviour
    {
        public const float MinimumVisibleSeconds = 1.2f;
        public const float FadeSeconds = 0.25f;

        public static LoadingScreen Instance { get; private set; }

        private static Sprite _fadeSprite;
        private static int _tipCursor;

        private CanvasGroup _group;
        private Image _fill;
        private TextMeshProUGUI _tipText;
        private float _shownAt;
        private float _targetProgress;
        private float _displayedProgress;
        private bool _visible;
        private bool _hideRequested;
        private Coroutine _hideRoutine;

        public bool IsVisible => _visible;

        /// <summary>Monotonic progress target in the 0..1 range.</summary>
        public float Progress => _targetProgress;

        /// <summary>
        /// Creates the singleton screen if it does not exist yet. Safe to call
        /// from any scene because the object is marked DontDestroyOnLoad.
        /// </summary>
        public static LoadingScreen Create()
        {
            if (Instance != null)
            {
                return Instance;
            }

            GameObject root = new GameObject("LoadingScreen", typeof(RectTransform));
            DontDestroyOnLoad(root);
            return root.AddComponent<LoadingScreen>();
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Build();
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>Shows the screen and rotates to the next tip when none is supplied.</summary>
        public void Show(string tip)
        {
            if (_hideRoutine != null)
            {
                StopCoroutine(_hideRoutine);
                _hideRoutine = null;
            }

            gameObject.SetActive(true);
            transform.SetAsLastSibling();

            _visible = true;
            _hideRequested = false;
            _shownAt = Time.unscaledTime;
            _targetProgress = 0f;
            _displayedProgress = 0f;
            if (_fill != null)
            {
                _fill.fillAmount = 0f;
            }

            if (_group != null)
            {
                _group.alpha = 1f;
                _group.blocksRaycasts = true;
            }

            if (_tipText != null)
            {
                _tipText.text = string.IsNullOrWhiteSpace(tip)
                    ? LoadingTips.Pick(_tipCursor++)
                    : tip;
            }
        }

        /// <summary>Updates the bar. Values are clamped to 0..1 and never move backward.</summary>
        public void SetProgress(float value)
        {
            if (!_visible)
            {
                return;
            }

            float clamped = Mathf.Clamp01(value);
            if (clamped > _targetProgress)
            {
                _targetProgress = clamped;
            }
        }

        /// <summary>Fades out after the minimum visible time and deactivates the canvas.</summary>
        public void Hide()
        {
            if (!_visible || _hideRequested)
            {
                return;
            }

            _hideRequested = true;
            _targetProgress = 1f;
            float delay = Mathf.Max(0f, MinimumVisibleSeconds - (Time.unscaledTime - _shownAt));
            _hideRoutine = StartCoroutine(HideRoutine(delay));
        }

        private void Update()
        {
            if (!_visible)
            {
                return;
            }

            // Scene progress arrives in a few coarse steps. Creep toward the
            // last reported value so a fast local load still reads as progress.
            if (_targetProgress < 0.9f)
            {
                _targetProgress = Mathf.Min(0.9f, _targetProgress + Time.unscaledDeltaTime * 0.8f);
            }

            if (_displayedProgress < _targetProgress)
            {
                _displayedProgress = Mathf.MoveTowards(
                    _displayedProgress, _targetProgress, Time.unscaledDeltaTime * 1.6f);
                if (_fill != null)
                {
                    _fill.fillAmount = _displayedProgress;
                }
            }
        }

        private IEnumerator HideRoutine(float delay)
        {
            if (delay > 0f)
            {
                yield return new WaitForSecondsRealtime(delay);
            }

            float elapsed = 0f;
            float startAlpha = _group != null ? _group.alpha : 1f;
            while (elapsed < FadeSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                if (_group != null)
                {
                    _group.alpha = Mathf.Lerp(startAlpha, 0f, Mathf.Clamp01(elapsed / FadeSeconds));
                }

                yield return null;
            }

            if (_group != null)
            {
                _group.alpha = 0f;
                _group.blocksRaycasts = false;
            }

            _visible = false;
            _hideRequested = false;
            _hideRoutine = null;
            gameObject.SetActive(false);
        }

        private void Build()
        {
            Canvas canvas = UIFactory.CreateCanvas("LoadingCanvas", 100);
            canvas.transform.SetParent(transform, false);
            _group = canvas.gameObject.AddComponent<CanvasGroup>();
            _group.alpha = 1f;
            _group.interactable = false;
            _group.blocksRaycasts = true;

            BuildBackground(canvas.transform);
            BuildForeground(canvas.transform);
        }

        private void BuildBackground(Transform canvas)
        {
            RectTransform artRoot = UIFactory.CreateRect(canvas, "KeyArtRoot");
            artRoot.gameObject.AddComponent<RectMask2D>();

            Sprite keyArt = Resources.Load<Sprite>("ZooChaos/UI/LoadingKeyArt");
            if (keyArt != null)
            {
                Image art = UIFactory.Panel(artRoot, "KeyArt", Color.white, false);
                art.sprite = keyArt;
                art.type = Image.Type.Simple;
                art.raycastTarget = false;
                RectTransform artRect = art.rectTransform;
                artRect.anchorMin = new Vector2(0.5f, 0.5f);
                artRect.anchorMax = new Vector2(0.5f, 0.5f);
                artRect.pivot = new Vector2(0.5f, 0.5f);
                artRect.anchoredPosition = Vector2.zero;
                artRect.sizeDelta = new Vector2(1920f, 1080f);

                AspectRatioFitter fitter = art.gameObject.AddComponent<AspectRatioFitter>();
                fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fitter.aspectRatio = keyArt.rect.width / Mathf.Max(1f, keyArt.rect.height);
            }
            else
            {
                Debug.LogWarning("ZooChaos: LoadingKeyArt sprite is missing; using the procedural loading backdrop.");
                BuildFallbackArt(artRoot);
            }

            Image fade = UIFactory.Panel(canvas, "BottomFade", Color.white, false);
            fade.sprite = FadeSprite;
            fade.type = Image.Type.Simple;
            fade.raycastTarget = false;
            UIFactory.Place(fade.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                Vector2.zero, new Vector2(2400f, 700f));

            Image tint = UIFactory.Fullscreen(canvas, "Tint", new Color(0.04f, 0.03f, 0.02f, 0.08f));
            tint.raycastTarget = true;
        }

        private static void BuildFallbackArt(Transform parent)
        {
            Image sky = UIFactory.Fullscreen(parent, "FallbackSky", new Color(0.97f, 0.58f, 0.28f));
            sky.raycastTarget = false;

            Image sun = UIFactory.CircleImage(parent, "FallbackSun", new Color(1f, 0.82f, 0.36f, 0.95f), 440f);
            sun.raycastTarget = false;
            UIFactory.Place(sun.rectTransform, new Vector2(0.72f, 0.62f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(440f, 440f));

            Image ground = UIFactory.Panel(parent, "FallbackGround", new Color(0.16f, 0.34f, 0.2f));
            ground.raycastTarget = false;
            UIFactory.Place(ground.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, -80f), new Vector2(2400f, 620f));

            for (int i = 0; i < 6; i++)
            {
                float x = -900f + i * 360f;
                Image blob = UIFactory.CircleImage(parent, "FallbackTree" + i,
                    new Color(0.1f, 0.26f, 0.16f), 320f + (i % 3) * 90f);
                blob.raycastTarget = false;
                UIFactory.Place(blob.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                    new Vector2(x, 120f + (i % 2) * 70f), blob.rectTransform.sizeDelta);
            }
        }

        private void BuildForeground(Transform canvas)
        {
            RectTransform safe = UIFactory.CreateRect(canvas, "SafeArea");
            safe.gameObject.AddComponent<SafeAreaFitter>();

            TextMeshProUGUI brand = UIFactory.Text(safe, "Wordmark", UiStrings.Brand,
                UITheme.FontDisplay, UITheme.Cream, TextAlignmentOptions.Left);
            brand.fontStyle = FontStyles.Bold;
            brand.textWrappingMode = TextWrappingModes.NoWrap;
            brand.enableAutoSizing = true;
            brand.fontSizeMin = UITheme.FontTitle;
            brand.fontSizeMax = UITheme.FontDisplay;
            UIFactory.ApplyTextOutline(brand, UITheme.Ink, 3f);
            AddTextShadow(brand);
            UIFactory.Place(brand.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(48f, -48f), new Vector2(1000f, 110f));

            TextMeshProUGUI subtitle = UIFactory.Text(safe, "Subtitle", UiStrings.BrandSubtitle,
                40f, UITheme.Banana, TextAlignmentOptions.Left);
            subtitle.fontStyle = FontStyles.Bold;
            subtitle.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.ApplyTextOutline(subtitle, UITheme.Ink, 2f);
            AddTextShadow(subtitle);
            UIFactory.Place(subtitle.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(52f, -156f), new Vector2(620f, 54f));

            TextMeshProUGUI ready = UIFactory.Text(safe, "GettingReady", UiStrings.GettingReady,
                UITheme.FontCaption, UITheme.Cream, TextAlignmentOptions.Left);
            ready.fontStyle = FontStyles.Bold;
            ready.characterSpacing = 10f;
            ready.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.ApplyTextOutline(ready, UITheme.Ink, 2f);
            UIFactory.Place(ready.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(48f, 242f), new Vector2(620f, 36f));

            BuildProgressBar(safe);
            BuildTipRow(safe);

            TextMeshProUGUI version = UIFactory.Text(safe, "Version",
                UiStrings.VersionLabel(Application.version), 20f,
                UITheme.WithAlpha(UITheme.Cream, 0.78f), TextAlignmentOptions.Right);
            UIFactory.ApplyTextOutline(version, UITheme.Ink, 1.5f);
            UIFactory.Place(version.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-48f, 38f), new Vector2(520f, 30f));
        }

        private void BuildProgressBar(Transform parent)
        {
            Image track = UIFactory.Panel(parent, "ProgressTrack", new Color(0.08f, 0.06f, 0.05f, 0.78f));
            track.sprite = UIFactory.RoundedFor(UITheme.RadiusMedium);
            track.type = Image.Type.Sliced;
            track.raycastTarget = false;
            UIFactory.Place(track.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(48f, 184f), new Vector2(620f, 34f));

            Outline outline = track.gameObject.AddComponent<Outline>();
            outline.effectColor = UITheme.Ink;
            outline.effectDistance = new Vector2(3f, -3f);
            outline.useGraphicAlpha = false;

            _fill = UIFactory.Panel(track.transform, "Fill", UITheme.Banana);
            _fill.sprite = UIFactory.Circle;
            _fill.type = Image.Type.Filled;
            _fill.fillMethod = Image.FillMethod.Horizontal;
            _fill.fillOrigin = 0;
            _fill.fillAmount = 0f;
            _fill.raycastTarget = false;
            RectTransform fillRect = _fill.rectTransform;
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(5f, 5f);
            fillRect.offsetMax = new Vector2(-5f, -5f);

            Image gloss = UIFactory.Panel(track.transform, "Gloss", new Color(1f, 1f, 1f, 0.3f), false);
            gloss.sprite = UIFactory.Gloss;
            gloss.type = Image.Type.Simple;
            gloss.raycastTarget = false;
            RectTransform glossRect = gloss.rectTransform;
            glossRect.anchorMin = new Vector2(0f, 0.5f);
            glossRect.anchorMax = new Vector2(1f, 1f);
            glossRect.offsetMin = new Vector2(8f, 0f);
            glossRect.offsetMax = new Vector2(-8f, -4f);
        }

        private void BuildTipRow(Transform parent)
        {
            Image badge = UIFactory.Panel(parent, "TipBadge", UITheme.Banana);
            badge.sprite = UIFactory.RoundedFor(UITheme.RadiusSmall);
            badge.type = Image.Type.Sliced;
            badge.raycastTarget = false;
            UIFactory.Place(badge.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(48f, 108f), new Vector2(82f, 34f));

            TextMeshProUGUI badgeLabel = UIFactory.Text(badge.transform, "Label", UiStrings.TipLabel,
                18f, UITheme.Ink);
            badgeLabel.fontStyle = FontStyles.Bold;
            badgeLabel.textWrappingMode = TextWrappingModes.NoWrap;
            badgeLabel.rectTransform.offsetMin = Vector2.zero;
            badgeLabel.rectTransform.offsetMax = Vector2.zero;

            _tipText = UIFactory.Text(parent, "Tip", LoadingTips.Pick(0), 26f,
                UITheme.Cream, TextAlignmentOptions.Left);
            _tipText.textWrappingMode = TextWrappingModes.Normal;
            UIFactory.ApplyTextOutline(_tipText, UITheme.Ink, 2f);
            AddTextShadow(_tipText);
            UIFactory.Place(_tipText.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f),
                new Vector2(146f, 92f), new Vector2(1120f, 70f));
        }

        private static void AddTextShadow(TMP_Text text)
        {
            Shadow shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.35f);
            shadow.effectDistance = new Vector2(0f, -3f);
            shadow.useGraphicAlpha = true;
        }

        private static Sprite FadeSprite
        {
            get
            {
                if (_fadeSprite == null)
                {
                    _fadeSprite = BuildFadeSprite();
                }

                return _fadeSprite;
            }
        }

        private static Sprite BuildFadeSprite()
        {
            const int height = 128;
            Texture2D texture = new Texture2D(4, height, TextureFormat.RGBA32, false)
            {
                name = "LoadingBottomFade",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };

            Color[] pixels = new Color[4 * height];
            for (int y = 0; y < height; y++)
            {
                float t = y / (float)(height - 1);
                float alpha = Mathf.Pow(1f - t, 1.8f) * 0.92f;
                Color value = new Color(0.03f, 0.02f, 0.02f, alpha);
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
