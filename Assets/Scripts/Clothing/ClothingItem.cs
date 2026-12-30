using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace MainGame
{
    public enum ClothingCategory
    {
        Body, Feet, Head, Face, Neck
    }

    [Serializable]
    public class ClothingLayer
    {
        public string Path;
        public string Anchor;
        public float X;
        public float Y;
        public float Width;
        public int Order;

        public ClothingLayer WithPath(string path)
        {
            var layer = (ClothingLayer)MemberwiseClone();
            layer.Path = path;
            return layer;
        }
    }

    public class ClothingColor
    {
        [JsonProperty("_iconPath")] public string IconPath;
        [JsonProperty("color")] public string Hex;
        [JsonProperty("_layers")] public ClothingLayer[] Layers;
    }

    [Serializable]
    public class ClothingItem
    {
        [Newtonsoft.Json.JsonProperty("_id")]
        public string ID { get; set; }
        [Newtonsoft.Json.JsonProperty("_price")]
        public int Price { get; set; }
        [Newtonsoft.Json.JsonProperty("_category")]
        public ClothingCategory Category { get; set; }
        [Newtonsoft.Json.JsonProperty("_iconPath")]
        public string IconPath { get; set; }
        [Newtonsoft.Json.JsonProperty("_layers")]
        public ClothingLayer[] Layers { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public Sprite Icon => string.IsNullOrEmpty(IconPath) ? null : Resources.Load<Sprite>(IconPath);

        [JsonProperty("colors")] Dictionary<string, ClothingColor> colors;
        [JsonIgnore] public Color Swatch { get; private set; }

        public IEnumerable<ClothingItem> Variants(string key)
        {
            if (colors == null || colors.Count == 0)
            {
                if (string.IsNullOrEmpty(ID)) ID = key;
                yield return this;
                yield break;
            }

            foreach (var (id, variant) in colors)
            {
                if (!ColorUtility.TryParseHtmlString(variant.Hex, out var color))
                    throw new JsonException($"Invalid color for {id}: {variant.Hex}");

                yield return new ClothingItem
                {
                    ID = id,
                    Category = Category,
                    Price = Price,
                    IconPath = variant.IconPath,
                    Swatch = color,
                    Layers = variant.Layers ?? Layers.Select(layer =>
                        layer.Path == IconPath ? layer.WithPath(variant.IconPath) : layer).ToArray()
                };
            }
        }
    }
}
