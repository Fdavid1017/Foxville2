using System;
using System.Collections.Generic;
using System.Linq;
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


        [Serialize]
        [JsonProperty]
        protected List<PixelColors> _palette;

        [JsonIgnore]
        public virtual List<PixelColors> Palette
        {
            get => _palette;
            set => _palette = value;
        }

        public Texture2D ReconstructTexture()
        {
            Texture2D texture = new Texture2D(Width, Height);
            texture.filterMode = FilterMode.Point;

            Color32[] flatColors = PixelColors.PixelGroupsToFlat(Palette, Width, Height);
            texture.SetPixels32(flatColors);
            texture.Apply();

            bool vertical = Texture2dHelper.GetAspectType(Width, Height) == ImageAspectType.Vertical;
            if (vertical)
                texture = Texture2dHelper.Rotate90(texture);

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

        public override List<PixelColors> Palette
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