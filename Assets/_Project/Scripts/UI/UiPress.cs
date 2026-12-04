using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ZooChaos.UI
{
    /// <summary>
    /// Chunky button press offset: moves the whole button down six reference
    /// pixels while held, then restores it. Uses no Update loop and respects
    /// the Reduce Motion setting.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UiPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public float Offset = 6f;

        private RectTransform _rect;
        private Selectable _selectable;
        private Vector2 _basePosition;
        private bool _pressed;

        private void Awake()
        {
            _rect = transform as RectTransform;
            _selectable = GetComponent<Selectable>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_rect == null || UIMotion.ReduceMotion ||
                (_selectable != null && !_selectable.IsInteractable()))
            {
                return;
            }

            _basePosition = _rect.anchoredPosition;
            _pressed = true;
            _rect.anchoredPosition = _basePosition + new Vector2(0f, -Offset);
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
            if (!_pressed)
            {
                return;
            }

            _pressed = false;
            if (_rect != null)
            {
                _rect.anchoredPosition = _basePosition;
            }
        }
    }
}
