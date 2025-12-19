using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace PixelColoring
{
    [Serializable]
    public class Pixel
    {
        [JsonProperty]
        public Vector2Int Position { get; set; }

        [JsonProperty]
        public bool Colored { get; set; }

        public Pixel(int x, int y, bool colored = false)
        {
            Position = new Vector2Int(x, y);
            Colored = colored;
        }

        public Pixel(Vector2Int position, bool colored = false)
        {
            Position = position;
            Colored = colored;
        }

        public Pixel()
        {
        }
    }
}