using System;
using System.Collections.Generic;
using System.Linq;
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

        [JsonIgnore]
        public static string MapsBaseLocation => $"{Application.persistentDataPath}/PixelColoringMap";

        [JsonProperty]
        public Guid Id { get; protected set; } = Guid.NewGuid();

        [JsonIgnore]
        public string SavePath => $"{MapsBaseLocation}/{Id}.{MapExtension}";

        [JsonProperty]
        public string MapName { get; set; }

        [JsonProperty]
        public int Height { get; set; }

        [JsonProperty]
        public int Width { get; set; }

        [JsonProperty]
        public int CellSize { get; set; }

        [Serialize]
        [JsonProperty]
        [JsonConverter(typeof(PixelsDataConverter))]
        public Dictionary<Color32, List<Pixel>> Pixels { get; set; }

        [JsonIgnore]
        public Texture2D PixelatedImage { get; set; }

        [JsonProperty]
        public bool Completed { get; set; }

        public Texture2D ReconstructTexture()
        {
            int texWidth = Width * CellSize;
            int texHeight = Height * CellSize;
            Texture2D texture = new Texture2D(texWidth, texHeight);
            texture.filterMode = FilterMode.Point;

            Color32[] flatColors = FlatPixels();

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

        public Color32[] FlatPixels()
        {
            int total = Width * Height;
            Color32[] flat = new Color32[total];

            foreach (var kvp in Pixels)
            {
                Color32 color = kvp.Key;
                List<Pixel> pixels = kvp.Value;

                for (int i = 0; i < pixels.Count; i++)
                {
                    Pixel p = pixels[i];

                    int index = p.Position.y * Width + p.Position.x;
                    flat[index] = color;
                }
            }

            return flat;
        }

        public bool IsPixelFilled(Vector2 pixelPosition)
        {
            foreach (var kvp in Pixels)
            {
                List<Pixel> pixels = kvp.Value;

                for (int i = 0; i < pixels.Count; i++)
                {
                    Pixel p = pixels[i];

                    if (p.Position == pixelPosition)
                    {
                        return p.Colored;
                    }
                }
            }

            throw new KeyNotFoundException("Pixel position not found in the map data.");
        }

        public List<Vector2Int> GetAllColoredPixel()
        {
            List<Vector2Int> coloredPixels = new List<Vector2Int>();

            foreach (var kvp in Pixels)
            {
                List<Pixel> pixels = kvp.Value;

                foreach (var p in pixels)
                {
                    if (p.Colored)
                    {
                        coloredPixels.Add(p.Position);
                    }
                }
            }

            return coloredPixels;
        }

        public List<Pixel> this[Color32 index]
        {
            get => Pixels[index];
            set => Pixels[index] = value;
        }

        public Pixel this[Vector2Int index]
        {
            get
            {
                foreach (KeyValuePair<Color32, List<Pixel>> pixels in Pixels)
                {
                    foreach (Pixel p in pixels.Value)
                    {
                        if (p.Position == index)
                            return p;
                    }
                }

                throw new IndexOutOfRangeException("Pixel position not found in the map data.");
            }
        }

        public Color32 PixelColor(Vector2Int pixelPosition)
        {
            foreach (var color in Pixels)
            {
                foreach (var pixel in color.Value)
                {
                    if (pixel.Position.Equals(pixelPosition))
                        return color.Key;
                }
            }

            throw new Exception("Pixel not found");
        }
    }

    //[Serializable]
    // public class MapData : MapDataMinimal
    // {
    //     [JsonProperty]
    //     [JsonConverter(typeof(Vector2IntSimpleConverter))]
    //     public readonly HashSet<Vector2Int> FilledPixels = new();
    //
    //     public override List<PixelColors> Palette
    //     {
    //         get => _palette;
    //         set
    //         {
    //             _palette = value;
    //             ColorMap = PixelColors.ToDictionary(_palette);
    //         }
    //     }
    //
    //     [JsonIgnore]
    //     Dictionary<Color32, List<Vector2Int>> _colorMap = null;
    //
    //     [JsonIgnore]
    //     public Dictionary<Color32, List<Vector2Int>> ColorMap
    //     {
    //         get
    //         {
    //             if (_colorMap is null)
    //                 _colorMap = PixelColors.ToDictionary(_palette);
    //
    //             return _colorMap;
    //         }
    //         private set => _colorMap = value;
    //     }
    //
    //     public MapData(MapDataMinimal minimal)
    //     {
    //         Id = minimal.Id;
    //         MapName = minimal.MapName;
    //         Height = minimal.Height;
    //         Width = minimal.Width;
    //         CellSize = minimal.CellSize;
    //         PixelatedImage = minimal.PixelatedImage;
    //         _palette = minimal.Palette;
    //         ColorMap = PixelColors.ToDictionary(_palette);
    //     }
    //
    //     public MapData()
    //     {
    //     }
    // }
}