using UnityEngine;

namespace Game.UI
{
    public class UIHudPanel : UIPanel
    {
        [SerializeField] private RectTransform _headerTopFill;

        private void OnEnable()
        {
            UpdateHeaderTopFill();
        }

        private void OnRectTransformDimensionsChange()
        {
            UpdateHeaderTopFill();
        }

        private void UpdateHeaderTopFill()
        {
            if (_headerTopFill == null)
                return;

            var panel = (RectTransform)transform;
            var canvasRect = (RectTransform)panel.parent;

            // The header starts at the panel's safe top edge. The fill grows up to the canvas edge.
            float height = canvasRect.rect.height * (1f - panel.anchorMax.y) - panel.offsetMax.y;
            _headerTopFill.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(0f, height));
        }
    }
}
