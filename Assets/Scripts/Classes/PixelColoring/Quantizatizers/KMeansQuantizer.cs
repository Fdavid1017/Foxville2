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

            Color32[] pixels = texture.GetPixels32();
            if (pixels == null || pixels.Length == 0) throw new ArgumentNullException(nameof(texture));

            Color32 transparentKey = new Color32(0, 0, 0, 0);
            // Csak az opak pixeleket használjuk a klaszterezéshez
            var opaquePixels = pixels.Where(p => p.a >= 128).ToList();

            if (opaquePixels.Count == 0)
                return new Dictionary<Color32, List<Pixel>> { { transparentKey, new List<Pixel>() } };

            var centers = new List<Color>();

            // Kezdeti minták (egyenletesen elosztva az opak pixelekből)
            var step = opaquePixels.Count / (float)maxColors;
            for (var i = 0; i < maxColors; i++)
                centers.Add(opaquePixels[(int)(i * step)]);

            const int iterations = 6;
            var clusters = new List<List<Color>>();

            for (var iter = 0; iter < iterations; iter++)
            {
                clusters.Clear();
                for (var i = 0; i < maxColors; i++)
                    clusters.Add(new List<Color>());

                // hozzárendelés
                foreach (var c in opaquePixels)
                {
                    var bestIndex = 0;
                    var best = Distance(c, centers[0]);

                    for (var i = 1; i < centers.Count; i++)
                    {
                        var d = Distance(c, centers[i]);
                        if (d < best)
                        {
                            best = d;
                            bestIndex = i;
                        }
                    }

                    clusters[bestIndex].Add(c);
                }

                // centroid update
                for (var i = 0; i < maxColors; i++)
                {
                    if (clusters[i].Count == 0) continue;
                    float r = 0, g = 0, b = 0;
                    foreach (var c in clusters[i])
                    {
                        r += c.r;
                        g += c.g;
                        b += c.b;
                    }

                    float cnt = clusters[i].Count;
                    centers[i] = new Color(r / cnt, g / cnt, b / cnt);
                }
            }

            // PixelColors lista inicializálása (duplikációk szűrése HashSet-tel)
            var palette = centers.Select(c => (Color32)c).Distinct().ToList();
            Dictionary<Color32, List<Pixel>> pixelColors = new Dictionary<Color32, List<Pixel>>();

            for (int i = 0; i < palette.Count; i++)
                pixelColors.Add(palette[i], new List<Pixel>());

            // Transzparens kulcs hozzáadása
            if (!pixelColors.ContainsKey(transparentKey))
                pixelColors.Add(transparentKey, new List<Pixel>());

            // Minden pixel hozzárendelése a legközelebbi paletta-színhez vagy transzparenciához
            int width = texture.width;
            int height = texture.height;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    Color32 c = pixels[index];
                    Color32 finalColor;

                    if (c.a < 128)
                    {
                        finalColor = transparentKey;
                    }
                    else
                    {
                        int closestIndex = 0;
                        var bestDist = Distance(c, palette[0]);

                        for (int i = 1; i < palette.Count; i++)
                        {
                            var d = Distance(c, palette[i]);
                            if (d < bestDist)
                            {
                                bestDist = d;
                                closestIndex = i;
                            }
                        }

                        finalColor = palette[closestIndex];
                    }

                    pixels[index] = finalColor;
                    pixelColors[finalColor].Add(new Pixel(x, y));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();

            return pixelColors;
        }
    }
}