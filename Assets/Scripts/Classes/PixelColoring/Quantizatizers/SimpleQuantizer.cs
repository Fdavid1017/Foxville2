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

            int width = texture.width;
            Color32[] allPixels = texture.GetPixels32();
            int totalPixels = allPixels.Length;

            Color32 transparentKey = new Color32(0, 0, 0, 0);

            // 1) Opak színek gyűjtése allokáció minimalizálásával
            List<Color32> opaqueColors = new List<Color32>(totalPixels);
            for (int i = 0; i < totalPixels; i++)
            {
                if (allPixels[i].a > 0) opaqueColors.Add(allPixels[i]);
            }

            // 2) Paletta kiválasztása és duplikáció szűrés HashSet-tel
            HashSet<Color32> paletteSet = new HashSet<Color32>();
            int opaqueCount = opaqueColors.Count;

            if (opaqueCount > 0)
            {
                float step = (float)opaqueCount / maxColors;
                for (int i = 0; i < maxColors; i++)
                {
                    paletteSet.Add(opaqueColors[(int)(i * step)]);
                }
            }

            List<Color32> palette = new List<Color32>(paletteSet);
            Dictionary<Color32, List<Pixel>> pixelColors = new Dictionary<Color32, List<Pixel>>(palette.Count + 1);

            foreach (var col in palette) pixelColors.Add(col, new List<Pixel>());
            pixelColors.Add(transparentKey, new List<Pixel>());

            // 3) Pixel hozzárendelés - Cache-elt paletta méret és direkt tömb elérés
            int paletteCount = palette.Count;
            for (int i = 0; i < totalPixels; i++)
            {
                Color32 c = allPixels[i];
                Color32 finalColor;

                if (c.a < 128)
                {
                    finalColor = transparentKey;
                }
                else if (paletteCount > 0)
                {
                    int closestIndex = 0;
                    float bestDist = Distance(c, palette[0]);

                    for (int j = 1; j < paletteCount; j++)
                    {
                        float d = Distance(c, palette[j]);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            closestIndex = j;
                        }
                    }

                    finalColor = palette[closestIndex];
                }
                else
                {
                    finalColor = transparentKey;
                }

                allPixels[i] = finalColor;
                pixelColors[finalColor].Add(new Pixel(i % width, i / width));
            }

            texture.SetPixels32(allPixels);
            texture.Apply();
            return pixelColors;
        }
    }
}