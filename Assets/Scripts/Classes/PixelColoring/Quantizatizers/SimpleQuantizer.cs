using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelColoring.Quantizatizers
{
    public class SimpleQuantizer : Quantizer
    {
        public override List<PixelColors> Quantize(Texture2D texture, int maxColors)
        {
            if (texture == null) throw new ArgumentNullException(nameof(texture));

            int width = texture.width;
            int height = texture.height;

            // 1) Összes szín begyűjtése
            var colors = new List<Color32>();
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                colors.Add(texture.GetPixel(x, y));

            if (colors.Count <= maxColors)
            {
                // Minden színhez hozzárendeljük a pixeleket
                var pixelMapping = new List<PixelColors>();
                foreach (var c in colors)
                    pixelMapping.Add(new PixelColors(c));
                return pixelMapping;
            }

            // 2) Paletta kiválasztása (egyenletes mintavétel)
            var palette = new List<Color32>();
            float step = colors.Count / (float)maxColors;
            for (int i = 0; i < maxColors; i++)
                palette.Add(colors[(int)(i * step)]);

            // 3) Pixel hozzárendelés a legközelebbi paletta-színhez
            var pixelColors = new List<PixelColors>();
            for (int i = 0; i < palette.Count; i++)
                pixelColors.Add(new PixelColors(palette[i]));

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color32 c = texture.GetPixel(x, y);
                    int closestIndex = 0;
                    float bestDist = Distance(c, palette[0]);

                    for (int i = 1; i < palette.Count; i++)
                    {
                        float d = Distance(c, palette[i]);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            closestIndex = i;
                        }
                    }

                    // Textúra frissítése
                    texture.SetPixel(x, y, palette[closestIndex]);
                    // Hozzárendelés a PixelColors-hoz
                    pixelColors[closestIndex].Pixels.Add(new Vector2Int(x, y));
                }
            }

            texture.Apply();
            return pixelColors;
        }
    }
}