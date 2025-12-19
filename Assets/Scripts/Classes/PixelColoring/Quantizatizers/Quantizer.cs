using System.Collections.Generic;
using UnityEngine;

namespace PixelColoring.Quantizatizers
{
    public abstract class Quantizer
    {
        public abstract Dictionary<Color32, List<Pixel>> Quantize(Texture2D texture, int maxColors);

        protected static float Distance(Color a, Color b)
        {
            var dr = a.r - b.r;
            var dg = a.g - b.g;
            var db = a.b - b.b;
            return dr * dr + dg * dg + db * db;
        }
    }
}