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
        public Guid Id { get; protected set; } = Guid.NewGuid();

        [JsonIgnore]
        public string SavePath => $"{MapsBaseLocation}/{Id}.{MapExtension}";

        [JsonProperty]
        public string MapName;

        [JsonProperty]
        public int Height;

        [JsonProperty]
        public int Width;

        [JsonProperty]
        public int CellSize;

        [Serialize]
        [JsonProperty]
        protected List<PixelColors> _palette;

        [JsonIgnore]
        public Texture2D PixelatedImage;

        [JsonIgnore]
        public virtual List<PixelColors> Palette
        {
            get => _palette;
            set => _palette = value;
        }

        public Texture2D ReconstructTexture()
        {
            int texWidth = Width * CellSize;
            int texHeight = Height * CellSize;
            Texture2D texture = new Texture2D(texWidth, texHeight);
            texture.filterMode = FilterMode.Point;

            Color32[] flatColors = PixelColors.PixelGroupsToFlat(Palette, Width, Height);

            Color32[] upscaledColors = new Color32[texWidth * texHeight];
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    Color32 color = flatColors[y * Width + x];
                    for (int dy = 0; dy < CellSize; dy++)
                    {
                        for (int dx = 0; dx < CellSize; dx++)
                        {
                            int upX = x * CellSize + dx;
                            int upY = y * CellSize + dy;
                            upscaledColors[upY * texWidth + upX] = color;
                        }
                    }
                }
            }

            texture.SetPixels32(upscaledColors);
            texture.Apply();

            return texture;
        }
    }

    [Serializable]
    public class MapData : MapDataMinimal
    {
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
        Dictionary<Color32, List<Vector2Int>> _colorMap = null;

        [JsonIgnore]
        public Dictionary<Color32, List<Vector2Int>> ColorMap
        {
            get
            {
                if (_colorMap is null)
                    _colorMap = PixelColors.ToDictionary(_palette);

                return _colorMap;
            }
            private set => _colorMap = value;
        }

        public MapData(MapDataMinimal minimal)
        {
            Id = minimal.Id;
            MapName = minimal.MapName;
            Height = minimal.Height;
            Width = minimal.Width;
            CellSize = minimal.CellSize;
            PixelatedImage = minimal.PixelatedImage;
            _palette = minimal.Palette;
            ColorMap = PixelColors.ToDictionary(_palette);
        }

        public MapData()
        {
        }
    }
}