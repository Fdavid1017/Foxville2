using UnityEngine;
using UnityEngine.UIElements;

namespace MainGame
{
    internal static class CloseButtonLayout
    {
        const float Size = 74f;
        const float Right = 26f;
        const float Top = 8f;

        internal static float ReferenceScale(Vector2 viewport) =>
            Mathf.Min(viewport.x / 1240f, viewport.y / 940f);

        internal static void Apply(VisualElement button, float scale, VisualElement wallet = null)
        {
            button.style.width = button.style.height = Size * scale;
            var anchor = wallet == null ? button : button.parent;
            anchor.style.right = Right * scale;
            anchor.style.top = Top * scale;
            if (wallet == null) return;

            anchor.style.position = Position.Absolute;
            anchor.style.flexDirection = FlexDirection.Row;
            anchor.style.alignItems = Align.Center;
            button.style.position = Position.Relative;
            button.style.flexShrink = 0;
            wallet.style.flexShrink = 0;
            wallet.style.marginRight = 16f * scale;
            wallet.style.height = (Size - 10f) * scale;
        }

        internal static void ApplySize(VisualElement button, Vector2 viewport)
        {
            var scale = ReferenceScale(viewport);
            button.style.width = button.style.height = Size * scale;
            button.style.marginLeft = 16f * scale;
        }

        internal static void Apply(RectTransform button, Vector2 viewport)
        {
            var scale = ReferenceScale(viewport);
            button.anchorMin = button.anchorMax = Vector2.one;
            button.pivot = Vector2.one;
            button.sizeDelta = Vector2.one * (Size * scale);
            button.anchoredPosition = new Vector2(-Right, -Top) * scale;
        }
    }
}
