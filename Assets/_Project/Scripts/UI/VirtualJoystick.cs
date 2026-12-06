using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ZooChaos.Player;

namespace ZooChaos.UI
{
    /// <summary>
    /// On-screen stick. Writes straight into the same virtual move channel the
    /// keyboard uses, and pushes the stick fully to sprint on mobile.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class VirtualJoystick : MonoBehaviour,
        IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private RectTransform _area;
        private RectTransform _handle;
        private Canvas _canvas;
        private float _radius = 110f;
        private bool _dragging;

        /// <summary>Current normalized stick value.</summary>
        public Vector2 Value { get; private set; }

        /// <summary>True while a finger is holding the stick.</summary>
        public bool IsDragging => _dragging;

        public void Setup(RectTransform area, RectTransform handle, Canvas canvas, float radius)
        {
            _area = area;
            _handle = handle;
            _canvas = canvas;
            _radius = radius;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _dragging = true;
            UpdateValue(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_dragging)
            {
                UpdateValue(eventData);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Release();
        }

        private void OnDisable()
        {
            Release();
        }

        private void UpdateValue(PointerEventData eventData)
        {
            if (_area == null)
            {
                return;
            }

            Camera camera = _canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? _canvas.worldCamera
                : null;

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(_area, eventData.position, camera, out Vector2 local))
            {
                return;
            }

            Value = ToStickValue(local, _area.rect.center, _radius);

            if (_handle != null)
            {
                _handle.anchoredPosition = Value * _radius;
            }

            InputReader.Instance?.SetVirtualMove(Value);
            InputReader.Instance?.SetVirtualSprint(Value.magnitude > 0.92f);
        }

        /// <summary>
        /// Turns a point in the stick area's local space into a normalized stick
        /// value. <see cref="RectTransformUtility.ScreenPointToLocalPointInRectangle"/>
        /// reports positions relative to the rect's pivot, and the touch area uses
        /// a bottom-left pivot, so the rect centre has to be removed before the
        /// value can be read as direction. Skipping this made every drag positive,
        /// which is why the monkey could only walk forward-right.
        /// </summary>
        public static Vector2 ToStickValue(Vector2 localPoint, Vector2 rectCenter, float radius)
        {
            if (radius <= 0f)
            {
                return Vector2.zero;
            }

            return Vector2.ClampMagnitude(localPoint - rectCenter, radius) / radius;
        }

        private void Release()
        {
            _dragging = false;
            Value = Vector2.zero;
            if (_handle != null)
            {
                _handle.anchoredPosition = Vector2.zero;
            }

            InputReader.Instance?.SetVirtualMove(Vector2.zero);
            InputReader.Instance?.SetVirtualSprint(false);
        }

        /// <summary>Hides the visual stick when desktop input is in use.</summary>
        public void SetVisible(bool visible)
        {
            gameObject.SetActive(visible);
        }
    }
}
