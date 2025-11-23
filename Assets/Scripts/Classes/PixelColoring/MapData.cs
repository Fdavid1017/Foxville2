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

        private List<PixelColors> _palette;

        public List<PixelColors> Palette
        {
            get => _palette;
            set
            {
                _palette = value;
                ColorMap = PixelColors.ToDictionary(_palette);
            }
        }

        public Dictionary<Color32, List<Vector2Int>> ColorMap { get; private set; }
    }
}