using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public class Vector2IntSimpleConverter : JsonConverter
{
    [Serializable]
    class SimpleVector2Int
    {
        public int x;
        public int y;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        if (value is HashSet<Vector2Int> hashSet)
        {
            writer.WriteStartArray();
            foreach (var vector2Int in hashSet)
            {
                var simpleVector2Int = new SimpleVector2Int()
                {
                    x = vector2Int.x,
                    y = vector2Int.y
                };

                serializer.Serialize(writer, simpleVector2Int);
            }

            writer.WriteEndArray();
        }
        else if (value is Vector2Int vector2Int)
        {
            var simpleVector2Int = new SimpleVector2Int()
            {
                x = vector2Int.x,
                y = vector2Int.y
            };

            serializer.Serialize(writer, simpleVector2Int);
        }
        else
        {
            throw new JsonSerializationException(
                $"Expected Vector2Int or HashSet<Vector2Int>, but got {value?.GetType().Name ?? "null"}.");
        }
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (objectType == typeof(HashSet<Vector2Int>))
        {
            var simpleList = serializer.Deserialize<List<SimpleVector2Int>>(reader);

            if (simpleList == null)
            {
                return new HashSet<Vector2Int>();
            }

            var resultHashSet = new HashSet<Vector2Int>();

            foreach (var simpleVector2Int in simpleList)
            {
                resultHashSet.Add(new Vector2Int(simpleVector2Int.x, simpleVector2Int.y));
            }

            return resultHashSet;
        }
        else if (objectType == typeof(Vector2Int))
        {
            var simpleVector2Int = serializer.Deserialize<SimpleVector2Int>(reader);

            if (simpleVector2Int == null)
            {
                return Vector2Int.zero;
            }

            return new Vector2Int(simpleVector2Int.x, simpleVector2Int.y);
        }

        throw new JsonSerializationException($"Unexpected type for ReadJson: {objectType.Name}");
    }

    public override bool CanConvert(Type objectType)
    {
        if (objectType == typeof(Vector2Int))
        {
            return true;
        }

        if (objectType == typeof(HashSet<Vector2Int>))
        {
            return true;
        }

        return false;
    }
}