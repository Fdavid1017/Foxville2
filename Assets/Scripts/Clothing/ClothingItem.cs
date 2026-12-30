using System;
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
    }
}
