using System.Collections.Generic;
using UnityEngine;

namespace PixelColoring
{
    public class MapData
    {
        public int CellSize;
        public int Height;
        public int OriginalSize { get; init; }
        public int Width;

        public Texture2D PixelatedImage;
        public List<PixelColors> Palette;
    }
}