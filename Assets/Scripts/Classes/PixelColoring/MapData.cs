using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Unity.VisualScripting;
using UnityEngine;

namespace PixelColoring
{
    [Serializable]
    public class MapData : SaveableItem
    {
        [JsonIgnore]
        public string SavePath => $"{Application.persistentDataPath}/PixelColoringMap/{Guid.NewGuid()}.map";

        [JsonProperty]
        public string MapName;

        [JsonProperty]
        public int CellSize;

        [JsonProperty]
        public int Height;

        [JsonProperty]
        public int Width;

        [JsonIgnore]
        public Texture2D PixelatedImage;

        [JsonProperty]
        public readonly HashSet<Vector2Int> FilledPixels = new();

        [Serialize]
        [JsonProperty]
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