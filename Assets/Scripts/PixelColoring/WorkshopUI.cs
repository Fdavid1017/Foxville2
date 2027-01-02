using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PixelColoring
{
    internal static class WorkshopUI
    {
        public static TMP_FontAsset Font;
        public static string T(string key, params object[] arguments) =>
            LocalizationHelper.GetLocalizedString("PixelColoring", key, arguments);

        public static void Place(RectTransform rect, float x, float y, float w, float h)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(w, h);
        }

        public static RectTransform Group(Transform parent, string name)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            Place(rect, 0, 0, 1600, 900);
            return rect;
        }

        public static void SetButtonText(Button button, string text)
        {
            var face = (RectTransform)button.transform;
            var label = button.GetComponentInChildren<TMP_Text>(true);
            var icon = face.Find("Icon") as RectTransform;
            label.text = text;
            float w = face.sizeDelta.x;
            float h = face.sizeDelta.y;
            float iconWidth = icon ? icon.sizeDelta.x : 0;
            float gap = icon ? 18 : 0;
            float width = Mathf.Min(w - iconWidth - gap - 40, label.GetPreferredValues(text).x + 4);
            float left = (w - iconWidth - gap - width) * .5f;
            Place(label.rectTransform, left + iconWidth + gap, 0, width, h);
            if (icon)
                icon.anchoredPosition = new Vector2(left + iconWidth * .5f, -h * .5f);
        }
    }
}
