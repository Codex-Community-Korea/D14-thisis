using UnityEngine;
using UnityEngine.InputSystem;

namespace BottomDeal.UI
{
    // Keep the pointer target fixed while the artwork inside it grows.
    public sealed class ItemHover : MonoBehaviour
    {
        private DealerTable table;
        private RectTransform target, picture;
        private Behaviour rim;
        private Vector3 original;
        private float progress, zoom;

        internal void Bind(RectTransform visual, Behaviour outline, float hoverScale = 1.2f)
        {
            table = GetComponentInParent<DealerTable>();
            target = (RectTransform)transform;
            picture = visual;
            original = visual.localScale;
            rim = outline;
            zoom = hoverScale;
        }

        private void OnEnable()
        {
            if (rim) rim.enabled = true;
        }

        private void OnDisable()
        {
            progress = 0;
            if (picture) picture.localScale = original;
            if (rim) rim.enabled = false;
        }

        private void LateUpdate()
        {
            if (table && table.Suspended) return;
            var mouse = Mouse.current;
            bool over = mouse != null && RectTransformUtility.RectangleContainsScreenPoint(target,mouse.position.ReadValue());
            float next = Mathf.MoveTowards(progress,over ? 1 : 0,Time.unscaledDeltaTime/.13f);
            if (next == progress) return;
            progress = next;
            picture.localScale = original * Mathf.SmoothStep(1f,zoom,progress);
        }
    }
}
