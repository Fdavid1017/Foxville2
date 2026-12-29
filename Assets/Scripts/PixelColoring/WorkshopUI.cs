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

        public static Button Button(Transform parent, string text, float x, float y, float w, float h, UnityAction click, string style = "brown", string icon = null)
        {
            string faceStyle = "action" + char.ToUpperInvariant(style[0]) + style.Substring(1);
            var face = Panel(parent, text, x, y, w, h, faceStyle);
            face.raycastTarget = true;
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var colors = button.colors;
            colors.normalColor = new Color(.95f,.95f,.95f);
            colors.highlightedColor = new Color(1.2f,1.15f,1.05f);
            colors.pressedColor = new Color(.75f,.7f,.65f);
            button.colors = colors;
            button.onClick.AddListener(click);
            bool light = style == "brown" || style == "green";
            float iconSize = Mathf.Min(42, h * .48f);
            float left = 10;
            if (icon != null)
            {
                var rect = Group(face.transform, "Icon");
                left = string.IsNullOrEmpty(text) ? (w - iconSize) * .5f : 20;
                Place(rect, left, (h - iconSize) * .5f, iconSize, iconSize);
                var graphic = rect.gameObject.AddComponent<Image>();
                graphic.sprite = Resources.Load<Sprite>("Workshop/icon-" + icon);
                graphic.preserveAspect = true;
                graphic.raycastTarget = false;
                graphic.color = light ? new Color32(255,244,215,255) : new Color32(76,34,18,255);
                left += iconSize + 6;
            }
            if (!string.IsNullOrEmpty(text))
                Label(face.transform, text, left, 3, w - left - 12, h - 8, 41, light);
            return button;
        }
    }
}
