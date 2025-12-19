using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelColoring.Quantizatizers
{
    public class MedianCutQuantizer : Quantizer
    {
        public override Dictionary<Color32, List<Pixel>> Quantize(Texture2D texture, int maxColors)
        {
            if (texture is null) throw new ArgumentNullException(nameof(texture));
            if (maxColors < 1) throw new ArgumentOutOfRangeException(nameof(maxColors));

            var pixels = texture.GetPixels32();
            if (pixels == null || pixels.Length == 0) throw new ArgumentNullException(nameof(texture));

            maxColors = Mathf.Clamp(maxColors, 1, pixels.Length);

            // Initial box
            var all = new List<Color32>(pixels);
            var boxes = new List<ColorBox> { new(all) };

            // Split until enough boxes
            while (boxes.Count < maxColors)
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
                var pair = boxToSplit.Split();
                boxes.RemoveAt(splitIndex);
                boxes.Add(pair.Item1);
                boxes.Add(pair.Item2);
            }

            // Build palette
            var palette = new List<Color32>(boxes.Count);
            foreach (var b in boxes)
                palette.Add(b.AverageColor());

            // PixelColors lista inicializálása
            Dictionary<Color32, List<Pixel>> pixelColors = new Dictionary<Color32, List<Pixel>>();
            for (int i = 0; i < palette.Count; i++)
                pixelColors.Add(palette[i], new List<Pixel>());

            // Map pixels to nearest palette color
            int width = texture.width;
            int height = texture.height;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Color32 p = pixels[y * width + x];
                    int closestIndex = 0;
                    var bestDist = Distance(p, palette[0]);

                    for (int j = 1; j < palette.Count; j++)
                    {
                        var d = Distance(p, palette[j]);
                        if (d < bestDist)
                        {
                            bestDist = d;
                            closestIndex = j;
                        }
                    }

                    pixels[y * width + x] = palette[closestIndex];
                    pixelColors[palette[closestIndex]].Add(new Pixel(x, y));
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply();

            return pixelColors;
        }

        class ColorBox
        {
            List<Color32> Colors;

            public ColorBox(List<Color32> colors)
            {
                Colors = colors ?? new List<Color32>();
            }

            public int Count => Colors.Count;

            public int Range()
            {
                if (Colors.Count == 0) return 0;
                byte minR = 255, maxR = 0;
                byte minG = 255, maxG = 0;
                byte minB = 255, maxB = 0;

                foreach (var c in Colors)
                {
                    if (c.r < minR) minR = c.r;
                    if (c.r > maxR) maxR = c.r;
                    if (c.g < minG) minG = c.g;
                    if (c.g > maxG) maxG = c.g;
                    if (c.b < minB) minB = c.b;
                    if (c.b > maxB) maxB = c.b;
                }

                var rangeR = maxR - minR;
                var rangeG = maxG - minG;
                var rangeB = maxB - minB;
                return Math.Max(rangeR, Math.Max(rangeG, rangeB));
            }

            // Split the box into two by the channel with largest range.
            // Returns tuple (boxA, boxB)
            public Tuple<ColorBox, ColorBox> Split()
            {
                if (Colors.Count <= 1)
                    return new Tuple<ColorBox, ColorBox>(new ColorBox(new List<Color32>(Colors)),
                        new ColorBox(new List<Color32>()));

                // find channel with largest spread
                byte minR = 255, maxR = 0;
                byte minG = 255, maxG = 0;
                byte minB = 255, maxB = 0;

                foreach (var c in Colors)
                {
                    if (c.r < minR) minR = c.r;
                    if (c.r > maxR) maxR = c.r;
                    if (c.g < minG) minG = c.g;
                    if (c.g > maxG) maxG = c.g;
                    if (c.b < minB) minB = c.b;
                    if (c.b > maxB) maxB = c.b;
                }

                var rangeR = maxR - minR;
                var rangeG = maxG - minG;
                var rangeB = maxB - minB;

                // choose channel: 0=R,1=G,2=B
                var channel = 0;
                if (rangeG >= rangeR && rangeG >= rangeB) channel = 1;
                else if (rangeB >= rangeR && rangeB >= rangeG) channel = 2;

                // sort colors by chosen channel
                Colors.Sort((a, b) =>
                {
                    switch (channel)
                    {
                        case 0: return a.r.CompareTo(b.r);
                        case 1: return a.g.CompareTo(b.g);
                        default: return a.b.CompareTo(b.b);
                    }
                });

                var median = Colors.Count / 2;
                // ensure both sides non-empty
                if (median == 0)
                    // cannot split, return same box + empty
                    return new Tuple<ColorBox, ColorBox>(new ColorBox(new List<Color32>(Colors)),
                        new ColorBox(new List<Color32>()));

                var listA = Colors.GetRange(0, median);
                var listB = Colors.GetRange(median, Colors.Count - median);

                return new Tuple<ColorBox, ColorBox>(new ColorBox(listA), new ColorBox(listB));
            }

            // Compute average color of the box
            public Color32 AverageColor()
            {
                if (Colors.Count == 0) return new Color32(0, 0, 0, 255);

                long sumR = 0, sumG = 0, sumB = 0;
                foreach (var c in Colors)
                {
                    sumR += c.r;
                    sumG += c.g;
                    sumB += c.b;
                }

                var r = (byte)(sumR / Colors.Count);
                var g = (byte)(sumG / Colors.Count);
                var b = (byte)(sumB / Colors.Count);
                return new Color32(r, g, b, 255);
            }
        }
    }
}