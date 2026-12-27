using UnityEngine;
using UnityEngine.EventSystems;

namespace DarkSchool
{
    public class MobileJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.7f;
        public Vector2 Value { get; private set; }

        public void Configure(RectTransform backgroundRect, RectTransform handleRect)
        {
            background = backgroundRect;
            handle = handleRect;
        }

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            if (!background || !handle) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, eventData.pressEventCamera, out Vector2 local)) return;

            Vector2 half = background.rect.size * 0.5f;
            Vector2 normalized = new Vector2(local.x / Mathf.Max(half.x, 1f), local.y / Mathf.Max(half.y, 1f));
            Value = Vector2.ClampMagnitude(normalized, 1f);
            handle.anchoredPosition = Value * (Mathf.Min(half.x, half.y) * handleRange);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Value = Vector2.zero;
            if (handle) handle.anchoredPosition = Vector2.zero;
        }
    }
}