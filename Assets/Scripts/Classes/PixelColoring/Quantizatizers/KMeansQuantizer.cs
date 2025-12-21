using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixelColoring.Quantizatizers
{
    public class KMeansQuantizer : Quantizer
    {
        public override Dictionary<Color32, List<Pixel>> Quantize(Texture2D texture, int maxColors)
        {
            if (texture is null) throw new ArgumentNullException(nameof(texture));
            if (maxColors < 1) throw new ArgumentOutOfRangeException(nameof(maxColors));

            Color32[] allPixels = texture.GetPixels32();
            int totalPixels = allPixels.Length;
            Color32 transparentKey = new Color32(0, 0, 0, 0);

            // 1) Opak pixelek gyűjtése
            List<Color32> opaquePixels = new List<Color32>(totalPixels);
            for (int i = 0; i < totalPixels; i++)
                if (allPixels[i].a >= 128)
                    opaquePixels.Add(allPixels[i]);

            if (opaquePixels.Count == 0)
                return new Dictionary<Color32, List<Pixel>> { { transparentKey, new List<Pixel>() } };

            int opaqueCount = opaquePixels.Count;
            int actualMaxColors = Math.Min(maxColors, opaqueCount);

            // Color helyett Color32-vel vagy float tömbökkel dolgozunk a pontosságért
            float[] centersR = new float[actualMaxColors];
            float[] centersG = new float[actualMaxColors];
            float[] centersB = new float[actualMaxColors];

            // Kezdeti minták (0-255 tartományban tartva)
            float initStep = opaqueCount / (float)actualMaxColors;
            for (int i = 0; i < actualMaxColors; i++)
            {
                Color32 startCol = opaquePixels[(int)(i * initStep)];
                centersR[i] = startCol.r;
                centersG[i] = startCol.g;
                centersB[i] = startCol.b;
            }

            const int iterations = 6;
            float[] sumR = new float[actualMaxColors];
            float[] sumG = new float[actualMaxColors];
            float[] sumB = new float[actualMaxColors];
            int[] clusterCounts = new int[actualMaxColors];

            for (int iter = 0; iter < iterations; iter++)
            {
                Array.Clear(sumR, 0, actualMaxColors);
                Array.Clear(sumG, 0, actualMaxColors);
                Array.Clear(sumB, 0, actualMaxColors);
                Array.Clear(clusterCounts, 0, actualMaxColors);

                // hozzárendelés
                for (int p = 0; p < opaqueCount; p++)
                {
                    Color32 c = opaquePixels[p];
                    int bestIndex = 0;

                    // Első távolság számítása manuálisan centersR/G/B tömbökből
                    float bestDist = GetDistSq(c.r, c.g, c.b, centersR[0], centersG[0], centersB[0]);

                    for (int i = 1; i < actualMaxColors; i++)
                    {
                        float d = GetDistSq(c.r, c.g, c.b, centersR[i], centersG[i], centersB[i]);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            bestIndex = i;
                        }
                    }

                    sumR[bestIndex] += c.r;
                    sumG[bestIndex] += c.g;
                    sumB[bestIndex] += c.b;
                    clusterCounts[bestIndex]++;
                }

                // centroid update
                for (int i = 0; i < actualMaxColors; i++)
                {
                    if (clusterCounts[i] == 0) continue;
                    centersR[i] = sumR[i] / clusterCounts[i];
                    centersG[i] = sumG[i] / clusterCounts[i];
                    centersB[i] = sumB[i] / clusterCounts[i];
                }
            }

            // PixelColors lista inicializálása
            HashSet<Color32> uniquePalette = new HashSet<Color32>();
            for (int i = 0; i < actualMaxColors; i++)
            {
                uniquePalette.Add(new Color32((byte)centersR[i], (byte)centersG[i], (byte)centersB[i], 255));
            }

            Dictionary<Color32, List<Pixel>>
                pixelColors = new Dictionary<Color32, List<Pixel>>(uniquePalette.Count + 1);
            foreach (var col in uniquePalette) pixelColors.Add(col, new List<Pixel>());
            if (!pixelColors.ContainsKey(transparentKey)) pixelColors.Add(transparentKey, new List<Pixel>());

            Color32[] paletteArray = uniquePalette.ToArray();
            int paletteSize = paletteArray.Length;
            int width = texture.width;

            // Minden pixel hozzárendelése a legközelebbi paletta-színhez
            for (int i = 0; i < totalPixels; i++)
            {
                Color32 c = allPixels[i];
                Color32 finalColor;

                if (c.a < 128)
                {
                    finalColor = transparentKey;
                }
                else
                {
                    int closestIndex = 0;
                    float bestDist = GetDistSq(c.r, c.g, c.b, paletteArray[0].r, paletteArray[0].g, paletteArray[0].b);

                    for (int j = 1; j < paletteSize; j++)
                    {
                        float d = GetDistSq(c.r, c.g, c.b, paletteArray[j].r, paletteArray[j].g, paletteArray[j].b);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            closestIndex = j;
                        }
                    }

                    finalColor = paletteArray[closestIndex];
                }

                allPixels[i] = finalColor;
                pixelColors[finalColor].Add(new Pixel(i % width, i / width));
            }

            texture.SetPixels32(allPixels);
            texture.Apply();
            return pixelColors;
        }

        // Gyorsított távolságmérés (négyzetes távolság a gyökvonás elkerülésére)
        private float GetDistSq(float r1, float g1, float b1, float r2, float g2, float b2)
        {
            float dr = r1 - r2;
            float dg = g1 - g2;
            float db = b1 - b2;
            return dr * dr + dg * dg + db * db;
        }
    }
}