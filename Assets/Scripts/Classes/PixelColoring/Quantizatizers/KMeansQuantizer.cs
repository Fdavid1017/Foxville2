using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixelColoring.Quantizatizers
{
    public class KMeansQuantizer : Quantizer
    {
        public override List<PixelColors> Quantize(Texture2D texture, int maxColors)
        {
            if (texture == null) throw new System.ArgumentNullException(nameof(texture));
            if (maxColors < 1) return new List<PixelColors>();

            var pixels = texture.GetPixels();
            var centers = new List<Color>();

            // Kezdeti minták (egyenletesen elosztva)
            var step = pixels.Length / (float)maxColors;
            for (var i = 0; i < maxColors; i++)
                centers.Add(pixels[(int)(i * step)]);

            const int iterations = 6;
            var clusters = new List<List<Color>>();

            for (var iter = 0; iter < iterations; iter++)
            {
                clusters.Clear();
                for (var i = 0; i < maxColors; i++)
                    clusters.Add(new List<Color>());

                // hozzárendelés
                foreach (var c in pixels)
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

            // PixelColors lista inicializálása
            var palette = centers.Select(c => (Color32)c).ToList();
            var pixelColors = new List<PixelColors>();
            for (int i = 0; i < palette.Count; i++)
                pixelColors.Add(new PixelColors(palette[i]));

            // Minden pixel hozzárendelése a legközelebbi paletta-színhez
            int width = texture.width;
            int height = texture.height;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color32 c = (Color32)pixels[y * width + x];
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

                    pixels[y * width + x] = palette[closestIndex];
                    pixelColors[closestIndex].Pixels.Add(new Vector2Int(x, y));
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return pixelColors;
        }
    }
}