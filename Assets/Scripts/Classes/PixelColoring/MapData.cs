using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Unity.VisualScripting;
using UnityEngine;

namespace PixelColoring
{
    [Serializable]
    public class MapDataMinimal : SaveableItem
    {
        [JsonIgnore]
        public static readonly string MapExtension =
#if DEBUG
            "json";
#else
            "map";
#endif

        [JsonIgnore]
        public static string MapsBaseLocation => $"{Application.persistentDataPath}/PixelColoringMap";

        [JsonProperty]
        public Guid Id { get; init; } = Guid.NewGuid();

        [JsonIgnore]
        public string SavePath => $"{MapsBaseLocation}/{Id}.{MapExtension}";

        [JsonProperty]
        public string MapName;

        [JsonProperty]
        public int Height;

        [JsonProperty]
        public int Width;

        public Texture2D ReconstructTexture()
        {
            Texture2D texture = new Texture2D(Width, Height);
            texture.filterMode = FilterMode.Point;

            return texture;
        }
    }

    [Serializable]
    public class MapData : MapDataMinimal
    {
        [JsonProperty]
        public int CellSize;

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