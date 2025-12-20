using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelColoring.Quantizatizers
{
    public class SimpleQuantizer : Quantizer
    {
        public override Dictionary<Color32, List<Pixel>> Quantize(Texture2D texture, int maxColors)
        {
            if (texture is null) throw new ArgumentNullException(nameof(texture));
            if (maxColors < 1) throw new ArgumentOutOfRangeException(nameof(maxColors));

            int width = texture.width;
            int height = texture.height;

            // 1) Összes szín begyűjtése
            var colors = new List<Color32>();
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                Color32 c = texture.GetPixel(x, y);
                if (c.Equals(new Color32(0, 0, 0, 0))) // Átlátszó pixel kihagyása
                    colors.Add(c);
            }

            if (colors.Count <= maxColors)
            {
                // Minden színhez hozzárendeljük a pixeleket
                Dictionary<Color32, List<Pixel>> pixelMapping = new Dictionary<Color32, List<Pixel>>();
                foreach (var c in colors)
                    pixelMapping.Add(c, new List<Pixel>());
                return pixelMapping;
            }

            // 2) Paletta kiválasztása (egyenletes mintavétel)
            var palette = new List<Color32>();
            float step = colors.Count / (float)maxColors;
            for (int i = 0; i < maxColors; i++)
            {
                // Duplikált színek elkerülése
                Color32? c = null;

                int colorExtra = 0;
                do
                {
                    int colorIndex = (int)(i * step + colorExtra);
                    if (colorIndex >= colors.Count)
                        break;
                    Color32 temp = colors[colorIndex];

                    if (!palette.Contains(temp))
                        c = temp;

                    colorExtra++;
                } while (!c.HasValue);

                if (c.HasValue)
                    palette.Add(c.Value);
            }

            // 3) Pixel hozzárendelés a legközelebbi paletta-színhez
            Dictionary<Color32, List<Pixel>> pixelColors = new Dictionary<Color32, List<Pixel>>();
            for (int i = 0; i < palette.Count; i++)
                pixelColors.Add(palette[i], new List<Pixel>());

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
                    pixelColors[palette[closestIndex]].Add(new Pixel(x, y));
                }
            }

            texture.Apply();
            return pixelColors;
        }
    }
}