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

    //  [Serializable]
    // public struct PixelColors
    // {
    //     [JsonProperty]
    //     public Color32 Color;
    //
    //     [JsonProperty]
    //     public List<Pixel> Pixels;
    //
    //     public PixelColors(Color32 color)
    //     {
    //         Color = color;
    //         Pixels = new List<Pixel>();
    //     }

    // public static Dictionary<Color32, List<Vector2Int>> ToDictionary(List<PixelColors> list)
    // {
    //     var dict = new Dictionary<Color32, List<Vector2Int>>();
    //
    //     foreach (var item in list)
    //     {
    //         // Ha véletlenül duplikált szín lenne, összevonjuk a pixeleket
    //         if (dict.TryGetValue(item.Color, out var existingList))
    //         {
    //             existingList.AddRange(item.Pixels);
    //         }
    //         else
    //         {
    //             dict[item.Color] = new List<Vector2Int>(item.Pixels);
    //         }
    //     }
    //
    //     return dict;
    // }

    // public static Color32[] PixelGroupsToFlat(
    //     List<PixelColors> groups,
    //     int width,
    //     int height)
    // {
    //     int total = width * height;
    //     Color32[] flat = new Color32[total];
    //
    //     for (int i = 0; i < groups.Count; i++)
    //     {
    //         var group = groups[i];
    //         var pixels = group.Pixels;
    //         var color = group.Color;
    //
    //         for (int j = 0; j < pixels.Count; j++)
    //         {
    //             Vector2Int p = pixels[j];
    //             flat[p.y * width + p.x] = color;
    //         }
    //     }
    //
    //     return flat;
    // }
    //
    // public static List<PixelColors> FlatToPixelGroups(
    //     List<Color32> flat,
    //     int width,
    //     int height)
    // {
    //     // Color32 → int (ARGB) kulcs gyorsabb dictionary-hez
    //     static int KeyFromColor(Color32 c)
    //     {
    //         return (c.a << 24) | (c.r << 16) | (c.g << 8) | c.b;
    //     }
    //
    //     int pixelCount = flat.Count;
    //
    //     // becsült színmennyiség: kicsi kép esetén lehet kevés
    //     var dict = new Dictionary<int, PixelColors>(64);
    //
    //     int index = 0;
    //     for (int y = 0; y < height; y++)
    //     {
    //         for (int x = 0; x < width; x++, index++)
    //         {
    //             Color32 c = flat[index];
    //             int key = KeyFromColor(c);
    //
    //             // gyorsabb mint ContainsKey+indexelés
    //             if (!dict.TryGetValue(key, out PixelColors pc))
    //             {
    //                 pc = new PixelColors(c);
    //                 dict.Add(key, pc);
    //             }
    //
    //             pc.Pixels.Add(new Vector2Int(x, y));
    //
    //             // fontos! visszaírni, mivel struct-ot módosítunk
    //             dict[key] = pc;
    //         }
    //     }
    //
    //     // dictionary values → list
    //     var result = new List<PixelColors>(dict.Count);
    //     foreach (var kv in dict)
    //         result.Add(kv.Value);
    //
    //     return result;
    // }
    //  }
}