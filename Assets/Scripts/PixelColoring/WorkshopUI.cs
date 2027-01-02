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

        public static Image Panel(Transform parent, string name, float x, float y, float w, float h, string style = "cream")
        {
            var rect = Group(parent, name);
            Place(rect, x, y, w, h);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = Resources.Load<Sprite>("Workshop/" + style);
            image.type = Image.Type.Sliced;
            if (style == "meter") image.pixelsPerUnitMultiplier = 2.5f;
            image.raycastTarget = false;
            return image;
        }

        public static TMP_Text Label(Transform parent, string text, float x, float y, float w, float h, float size, bool light = false)
        {
            var rect = Group(parent, text);
            Place(rect, x, y, w, h);
            var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            if (Font) label.font = Font;
            label.text = text;
            label.richText = false;
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = size * .6f;
            label.fontSizeMax = size;
            label.color = light ? new Color32(255,244,215,255) : new Color32(76,34,18,255);
            label.raycastTarget = false;
            return label;
        }

        public static Image Icon(Transform parent, string key, float x, float y, float size)
        {
            var rect = Group(parent, "Icon");
            Place(rect, x, y, size, size);
            rect.pivot = Vector2.one * .5f;
            rect.anchoredPosition += new Vector2(size, -size) * .5f;
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = Resources.Load<Sprite>("Workshop/icon-" + key);
            image.preserveAspect = true;
            image.raycastTarget = false;
            if (key == "previous" || key == "next")
                image.color = new Color32(76, 34, 18, 255);
            return image;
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
