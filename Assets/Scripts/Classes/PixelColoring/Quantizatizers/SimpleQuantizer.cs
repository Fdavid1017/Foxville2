using System;
using System.Collections.Generic;
using System.Linq;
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
            Color32[] allPixels = texture.GetPixels32();
            Color32 transparentKey = new Color32(0, 0, 0, 0);

            // 1) Összes szín begyűjtése
            var opaqueColors = allPixels.Where(c => c.a > 0).ToList();

            if (opaqueColors.Distinct().Count() <= maxColors)
            {
                // Minden színhez hozzárendeljük a pixeleket
                Dictionary<Color32, List<Pixel>> pixelMapping = new Dictionary<Color32, List<Pixel>>();
                foreach (var c in opaqueColors.Distinct())
                    pixelMapping.Add(c, new List<Pixel>());

                if (!pixelMapping.ContainsKey(transparentKey))
                    pixelMapping.Add(transparentKey, new List<Pixel>());

                return pixelMapping;
            }

            // 2) Paletta kiválasztása (egyenletes mintavétel)
            var palette = new List<Color32>();
            float step = opaqueColors.Count / (float)maxColors;
            for (int i = 0; i < maxColors; i++)
            {
                Color32 sampledColor = opaqueColors[(int)(i * step)];
                if (!palette.Contains(sampledColor))
                    palette.Add(sampledColor);
            }

            // 3) Pixel hozzárendelés a legközelebbi paletta-színhez
            Dictionary<Color32, List<Pixel>> pixelColors = new Dictionary<Color32, List<Pixel>>();
            foreach (var pColor in palette)
                pixelColors.Add(pColor, new List<Pixel>());

            pixelColors.Add(transparentKey, new List<Pixel>());

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color32 c = allPixels[y * width + x];
                    Color32 finalColor;

                    if (c.a < 128) // Ha nagyrészt transzparens (küszöbérték)
                    {
                        finalColor = transparentKey;
                    }
                    else
                    {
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

                        finalColor = palette[closestIndex];
                    }

                    // Textúra frissítése
                    texture.SetPixel(x, y, finalColor);
                    // Hozzárendelés a PixelColors-hoz
                    pixelColors[finalColor].Add(new Pixel(x, y));
                }
            }

            texture.Apply();
            return pixelColors;
        }
    }
}