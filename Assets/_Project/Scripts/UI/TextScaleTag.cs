using TMPro;
using UnityEngine;

namespace ZooChaos.UI
{
    /// <summary>
    /// Captures the authored type size before any accessibility scaling and
    /// reapplies the current factor. Attached by <see cref="UIFactory.Text"/>
    /// so every runtime label, including auto-sized ones, follows the
    /// LARGE TEXT setting without compounding on repeated toggles.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TextScaleTag : MonoBehaviour
    {
        private TextMeshProUGUI _text;
        private bool _captured;

        private float _baseSize;
        private float _baseMin;
        private float _baseMax;
        private bool _autoSize;

        private void Awake()
        {
            _text = GetComponent<TextMeshProUGUI>();
        }

        private void Start()
        {
            Apply(UITextScale.Factor);
        }

        /// <summary>Stores the authored sizes once, before the first scale pass.</summary>
        public void Capture()
        {
            if (_captured)
            {
                return;
            }

            _text = _text != null ? _text : GetComponent<TextMeshProUGUI>();
            if (_text == null)
            {
                return;
            }

            _baseSize = _text.fontSize;
            _baseMin = _text.fontSizeMin;
            _baseMax = _text.fontSizeMax;
            _autoSize = _text.enableAutoSizing;
            _captured = true;
        }

        /// <summary>Applies a scale factor relative to the captured authored sizes.</summary>
        public void Apply(float factor)
        {
            Capture();
            if (_text == null || !_captured)
            {
                return;
            }

            float size = Mathf.Max(_baseSize * factor, UITheme.MinReadableFont);
            _text.fontSize = size;

            if (_autoSize)
            {
                float min = Mathf.Max(_baseMin * factor, UITheme.MinReadableFont);
                float max = Mathf.Max(_baseMax * factor, min);
                _text.fontSizeMin = min;
                _text.fontSizeMax = max;
            }
        }
    }
}
