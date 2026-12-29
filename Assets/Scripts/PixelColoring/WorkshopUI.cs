using System.Collections.Generic;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PixelColoring
{
    internal static class WorkshopUI
    {
        static readonly Dictionary<string, Sprite> Frames = new();
        static readonly Dictionary<string, string> English =
            JsonConvert.DeserializeObject<Dictionary<string, string>>(Resources.Load<TextAsset>("Workshop/English").text);
        public static TMP_FontAsset Font;
        public static string T(string key) => English[key];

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
            if (!Frames.TryGetValue(style, out var sprite) || !sprite)
            {
                var tex = Resources.Load<Texture2D>("Workshop/" + style);
                float border = style == "meter" ? 14 : style.StartsWith("action") ? 24 : 32;
                sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), Vector2.one * .5f,
                    100, 0, SpriteMeshType.FullRect, Vector4.one * border);
                Frames[style] = sprite;
            }
            image.sprite = sprite;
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
            if (key == "previous" || key == "next" || key == "back")
                image.color = new Color32(76, 34, 18, 255);
            return image;
        }

        public const float FooterHeight = 72;
        public const float FooterY = 770;

        public static Button GalleryButton(Transform parent, float x, UnityAction click) =>
            Button(parent, T("gallery"), x, FooterY, 190, FooterHeight, click, "cream", "gallery");

        public static Button Button(Transform parent, string text, float x, float y, float w, float h, UnityAction click, string style = "brown", string icon = null, float iconScale = 1)
        {
            string faceStyle = "action" + char.ToUpperInvariant(style[0]) + style.Substring(1);
            var face = Panel(parent, text, x, y, w, h, faceStyle);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.disabledColor = new Color(.9f, .9f, .9f, 1);
            colors.highlightedColor = new Color(1.2f,1.15f,1.05f);
            colors.pressedColor = new Color(.75f,.7f,.65f);
            button.colors = colors;
            button.onClick.AddListener(click);
            bool light = style == "brown" || style == "green";
            float iconSize = Mathf.Min(48, h * .56f) * iconScale;
            float gap = icon == null ? 0 : 18;
            float iconWidth = icon == null ? 0 : iconSize;
            float left = (w - iconWidth) * .5f;
            if (!string.IsNullOrEmpty(text))
            {
                float fontSize = Mathf.Min(48, h * .54f);
                var label = Label(face.transform, text, 0, 0, w, h, fontSize, light);
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.enableAutoSizing = false;
                label.fontSize = fontSize;
                label.alignment = TextAlignmentOptions.MidlineLeft;
                float available = w - iconWidth - gap - 40;
                float width = Mathf.Min(available, label.GetPreferredValues(text).x + 4);
                left = (w - iconWidth - gap - width) * .5f;
                Place(label.rectTransform, left + iconWidth + gap, 0, width, h);
                label.fontSizeMin = fontSize * .55f;
                label.enableAutoSizing = true;
            }
            if (icon != null)
            {
                float opticalOffset = icon == "previous" ? -iconSize * .07f : icon == "next" ? iconSize * .07f : 0;
                Icon(face.transform, icon, left + opticalOffset, (h - iconSize) * .5f, iconSize);
            }
            return button;
        }
    }
}
