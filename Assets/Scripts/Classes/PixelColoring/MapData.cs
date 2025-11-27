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
        public static readonly string MapExtension =
#if DEBUG
            "json";
#else
            "map";
#endif

        public static string MapsBaseLocation => $"{Application.persistentDataPath}/PixelColoringMap";

        [JsonIgnore]
        public string SavePath => $"{MapsBaseLocation}/{Guid.NewGuid()}.{MapExtension}";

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
        [JsonConverter(typeof(Vector2IntSimpleConverter))]
        public readonly HashSet<Vector2Int> FilledPixels = new();

        [Serialize]
        [JsonProperty]
        private List<PixelColors> _palette;

        [JsonIgnore]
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