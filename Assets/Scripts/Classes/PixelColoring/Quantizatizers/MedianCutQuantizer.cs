using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PixelColoring.Quantizatizers
{
    public class MedianCutQuantizer : Quantizer
    {
        public override Dictionary<Color32, List<Pixel>> Quantize(Texture2D texture, int maxColors)
        {
            if (texture is null) throw new ArgumentNullException(nameof(texture));
            if (maxColors < 1) throw new ArgumentOutOfRangeException(nameof(maxColors));

            Color32[] pixels = texture.GetPixels32();
            int totalPixels = pixels.Length;
            Color32 transparentKey = new Color32(0, 0, 0, 0);

            // 1) Csak opak színek gyűjtése a felosztáshoz
            List<Color32> opaqueColors = new List<Color32>(totalPixels);
            for (int i = 0; i < totalPixels; i++)
                if (pixels[i].a >= 128)
                    opaqueColors.Add(pixels[i]);

            if (opaqueColors.Count == 0)
                return new Dictionary<Color32, List<Pixel>> { { transparentKey, new List<Pixel>() } };

            int targetBoxes = Math.Min(maxColors, opaqueColors.Count);
            List<ColorBox> boxes = new List<ColorBox> { new(opaqueColors) };

            // Split until enough boxes
            while (boxes.Count < targetBoxes)
            {
                int splitIndex = -1;
                int maxRange = -1;
                for (int i = 0; i < boxes.Count; i++)
                {
                    int range = boxes[i].Range();
                    if (range > maxRange && boxes[i].Count > 1)
                    {
                        maxRange = range;
                        splitIndex = i;
                    }
                }

                if (splitIndex == -1) break;

                var boxToSplit = boxes[splitIndex];
                var (boxA, boxB) = boxToSplit.Split();
                boxes.RemoveAt(splitIndex);
                boxes.Add(boxA);
                boxes.Add(boxB);
            }

            // Build palette (duplikációk kiszűrése HashSet-tel)
            HashSet<Color32> uniquePalette = new HashSet<Color32>();
            foreach (var b in boxes)
                uniquePalette.Add(b.AverageColor());

            Color32[] paletteArray = uniquePalette.ToArray();
            int paletteSize = paletteArray.Length;

            // PixelColors lista inicializálása
            Dictionary<Color32, List<Pixel>> pixelColors = new Dictionary<Color32, List<Pixel>>(paletteSize + 1);
            foreach (var col in uniquePalette)
                pixelColors.Add(col, new List<Pixel>());

            if (!pixelColors.ContainsKey(transparentKey))
                pixelColors.Add(transparentKey, new List<Pixel>());

            // Map pixels to nearest palette color
            int width = texture.width;
            for (int i = 0; i < totalPixels; i++)
            {
                Color32 p = pixels[i];
                Color32 finalColor;

                if (p.a < 128)
                {
                    finalColor = transparentKey;
                }
                else
                {
                    int closestIndex = 0;
                    float bestDist = GetDistSq(p, paletteArray[0]);

                    for (int j = 1; j < paletteSize; j++)
                    {
                        float d = GetDistSq(p, paletteArray[j]);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            closestIndex = j;
                        }
                    }

                    finalColor = paletteArray[closestIndex];
                }

                pixels[i] = finalColor;
                pixelColors[finalColor].Add(new Pixel(i % width, i / width));
            }

            texture.SetPixels32(pixels);
            texture.Apply();
            return pixelColors;
        }

        float GetDistSq(Color32 c1, Color32 c2)
        {
            float dr = c1.r - c2.r;
            float dg = c1.g - c2.g;
            float db = c1.b - c2.b;
            return dr * dr + dg * dg + db * db;
        }

        class ColorBox
        {
            public List<Color32> Colors;

            public ColorBox(List<Color32> colors)
            {
                Colors = colors ?? new List<Color32>();
            }

            public int Count => Colors.Count;

            public int Range()
            {
                if (Colors.Count == 0) return 0;
                byte minR = 255, maxR = 0, minG = 255, maxG = 0, minB = 255, maxB = 0;

                foreach (var c in Colors)
                {
                    if (c.r < minR) minR = c.r;
                    if (c.r > maxR) maxR = c.r;
                    if (c.g < minG) minG = c.g;
                    if (c.g > maxG) maxG = c.g;
                    if (c.b < minB) minB = c.b;
                    if (c.b > maxB) maxB = c.b;
                }

                return Math.Max(maxR - minR, Math.Max(maxG - minG, maxB - minB));
            }

            public (ColorBox, ColorBox) Split()
            {
                if (Colors.Count <= 1)
                    return (new ColorBox(new List<Color32>(Colors)), new ColorBox(new List<Color32>()));

                byte minR = 255, maxR = 0, minG = 255, maxG = 0, minB = 255, maxB = 0;
                foreach (var c in Colors)
                {
                    if (c.r < minR) minR = c.r;
                    if (c.r > maxR) maxR = c.r;
                    if (c.g < minG) minG = c.g;
                    if (c.g > maxG) maxG = c.g;
                    if (c.b < minB) minB = c.b;
                    if (c.b > maxB) maxB = c.b;
                }

                int rR = maxR - minR, rG = maxG - minG, rB = maxB - minB;
                int channel = rR >= rG && rR >= rB ? 0 : rG >= rR && rG >= rB ? 1 : 2;

                Colors.Sort((a, b) =>
                {
                    return channel == 0
                        ? a.r.CompareTo(b.r)
                        : channel == 1
                            ? a.g.CompareTo(b.g)
                            : a.b.CompareTo(b.b);
                });

                int median = Colors.Count / 2;
                return (new ColorBox(Colors.GetRange(0, median)),
                    new ColorBox(Colors.GetRange(median, Colors.Count - median)));
            }

            public Color32 AverageColor()
            {
                if (Colors.Count == 0) return new Color32(0, 0, 0, 255);
                long r = 0, g = 0, b = 0;
                foreach (var c in Colors)
                {
                    r += c.r;
                    g += c.g;
                    b += c.b;
                }

                return new Color32((byte)(r / Colors.Count), (byte)(g / Colors.Count), (byte)(b / Colors.Count), 255);
            }
        }
    }
}