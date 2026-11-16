using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ZooChaos.UI
{
    /// <summary>Pointer-driven action button with press and hold callbacks.</summary>
    [DisallowMultipleComponent]
    public sealed class TouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        private Image _image;
        private Color _normal;
        private bool _held;

        public event Action Pressed;

        public event Action<bool> HeldChanged;

        public bool IsHeld => _held;

        /// <summary>Sets the visual tint used as the resting state.</summary>
        public void Configure(Image image, Color normal)
        {
            _image = image;
            _normal = normal;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_held)
            {
                return;
            }

            _held = true;
            if (_image != null)
            {
                _image.color = new Color(_normal.r * 0.85f, _normal.g * 0.85f, _normal.b * 0.85f, _normal.a);
            }

            HeldChanged?.Invoke(true);
            Pressed?.Invoke();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Release();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            Release();
        }

        private void OnDisable()
        {
            Release();
        }

        private void Release()
        {
            if (!_held)
            {
                return;
            }

            _held = false;
            if (_image != null)
            {
                _image.color = _normal;
            }

            HeldChanged?.Invoke(false);
        }
    }
}
