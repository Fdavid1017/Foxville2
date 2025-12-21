using System.Collections.Generic;
using System.Linq;
using PixelColoring.Quantizatizers;
using UnityEngine;

namespace PixelColoring
{
    public static class Pixelate
    {
        public static (Texture2D pixelatedImage, Dictionary<Color32, List<Pixel>> palette) Convert(Texture2D source,
            int pixelWidth,
            int pixelHeight, QuantizationType quantType,
            int paletteLimit = 16)
        {
            var small = Downscale(source, pixelWidth, pixelHeight);

            Quantizer quantizer = quantType switch
            {
                QuantizationType.Simple => new SimpleQuantizer(),
                QuantizationType.KMeans => new KMeansQuantizer(),
                QuantizationType.Octree => new OctreeQuantizer(),
                QuantizationType.MedianCut => new MedianCutQuantizer(),
                _ => throw new System.NotSupportedException("Unknown quantization type")
            };

            var palette = quantizer.Quantize(small, paletteLimit);
            var upscaled = Upscale(small, source.width, source.height);

            var filteredPalette = palette
                .Where(kvp => kvp.Key.a > 0)
                .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            return (upscaled, filteredPalette);
        }

        static Texture2D Downscale(Texture2D src, int w, int h)
        {
            var small = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point
            };

            var stepX = src.width / (float)w;
            var stepY = src.height / (float)h;

            for (var y = 0; y < h; y++)
            for (var x = 0; x < w; x++)
            {
                var c = src.GetPixelBilinear(
                    (x + 0.5f) * stepX / src.width,
                    (y + 0.5f) * stepY / src.height
                );
                small.SetPixel(x, y, c);
            }

            small.Apply();
            return small;
        }

        static Texture2D Upscale(Texture2D small, int finalW, int finalH)
        {
            var result = new Texture2D(finalW, finalH, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point
            };

            var stepX = small.width / (float)finalW;
            var stepY = small.height / (float)finalH;

            for (var y = 0; y < finalH; y++)
            for (var x = 0; x < finalW; x++)
            {
                var sx = Mathf.FloorToInt(x * stepX);
                var sy = Mathf.FloorToInt(y * stepY);

                result.SetPixel(x, y, small.GetPixel(sx, sy));
            }

            result.Apply();
            return result;
        }
    }
}