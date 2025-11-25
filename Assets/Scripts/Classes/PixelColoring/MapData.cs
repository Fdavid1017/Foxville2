using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Unity.VisualScripting;
using UnityEngine;

namespace PixelColoring
{
    [Serializable]
    public class MapData
    {
        public int CellSize;
        public int Height;
        public int Width;

        [JsonIgnore]
        public Texture2D PixelatedImage;

        public readonly HashSet<Vector2Int> FilledPixels = new();

        [Serialize]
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

        [JsonIgnore]
        public Dictionary<Color32, List<Vector2Int>> ColorMap { get; private set; }
    }
}