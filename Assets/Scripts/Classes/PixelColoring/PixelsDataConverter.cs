using Newtonsoft.Json;
using UnityEngine;
using System;
using System.Collections.Generic;
using PixelColoring;

public class PixelsDataConverter : JsonConverter<Dictionary<Color32, List<Pixel>>>
{
    public override void WriteJson(JsonWriter writer, Dictionary<Color32, List<Pixel>> value, JsonSerializer serializer)
    {
        writer.WriteStartObject();
        foreach (var kvp in value)
        {
            // Mentésnél hex kódot használunk kulcsként
            writer.WritePropertyName(ColorUtility.ToHtmlStringRGBA(kvp.Key));
            serializer.Serialize(writer, kvp.Value);
        }

        writer.WriteEndObject();
    }

    public override Dictionary<Color32, List<Pixel>> ReadJson(JsonReader reader, Type objectType,
        Dictionary<Color32, List<Pixel>> existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        var dict = new Dictionary<Color32, List<Pixel>>();
        var obj = Newtonsoft.Json.Linq.JObject.Load(reader);

        foreach (var prop in obj.Properties())
        {
            if (ColorUtility.TryParseHtmlString("#" + prop.Name, out Color color))
            {
                dict.Add(color, prop.Value.ToObject<List<Pixel>>(serializer));
            }
        }

        return dict;
    }
}