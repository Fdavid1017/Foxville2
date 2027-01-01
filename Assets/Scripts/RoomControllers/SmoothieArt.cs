using System;
using System.Collections.Generic;
using UnityEngine;

namespace MainGame
{
    internal sealed class SmoothieArt : IDisposable
    {
        readonly Dictionary<string, Sprite> cups = new();
        Texture2D glass;

        internal Sprite GetCup(string hex)
        {
            if (cups.TryGetValue(hex, out var existing)) return existing;
            glass ??= Resources.Load<Texture2D>("Smoothie/Glass");
            ColorUtility.TryParseHtmlString(hex, out var color);
            var width = glass.width;
            var height = glass.height;
            var pixels = glass.GetPixels32();
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                var vertical = (y + .5f) / height;
                var side = Mathf.Abs((x + .5f) / width - .5f);
                var widthAtHeight = Mathf.Lerp(.35f, .445f, Mathf.InverseLerp(.16f, .78f, vertical));
                var edge = side / widthAtHeight;
                var curve = Mathf.Sqrt(Mathf.Max(0, 1f - edge * edge));
                var lower = .18f - .042f * curve;
                var upper = .75f + .06f * curve;
                var distance = Mathf.Min(widthAtHeight - side, vertical - lower, upper - vertical);
                var alpha = Mathf.Clamp01(distance * height) * .98f;
                if (alpha <= 0f) continue;

                var shade = Mathf.Lerp(.78f, 1.05f, Mathf.InverseLerp(lower, upper, vertical)) - side * .17f;
                var tint = color * shade;
                if (vertical > .75f - .045f * curve)
                    tint = Color.Lerp(tint, new Color(1f, .96f, .86f), .22f);

                var index = y * width + x;
                Color rim = pixels[index];
                var glassAlpha = rim.a;
                var liquidAlpha = alpha * (1f - glassAlpha);
                var totalAlpha = glassAlpha + liquidAlpha;
                var pixel = (rim * glassAlpha + tint * liquidAlpha) / totalAlpha;
                pixel.a = totalAlpha;
                pixels[index] = pixel;
            }

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "Smoothie " + hex,
                wrapMode = TextureWrapMode.Clamp
            };
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            var cup = Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(.5f, .5f),
                100, 0, SpriteMeshType.FullRect);
            cups.Add(hex, cup);
            return cup;
        }

        public void Dispose()
        {
            foreach (var sprite in cups.Values)
            {
                UnityEngine.Object.Destroy(sprite.texture);
                UnityEngine.Object.Destroy(sprite);
            }
            cups.Clear();
        }
    }
}
