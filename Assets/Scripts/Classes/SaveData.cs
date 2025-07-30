using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

public class SaveData<T> : SaveableItem where T : new()
{
    [JsonProperty]
    public T data;

    [JsonProperty]
    long _saveTime;

    [JsonIgnore]
    public DateTime SaveTime => DateTime.FromFileTime(_saveTime);

    [JsonIgnore]
    DateTime loadTime;

    [JsonIgnore]
    public DateTime LoadTime => loadTime;

    [OnSerializing]
    public new void BeforeSerialize(StreamingContext context)
    {
        _saveTime = DateTime.Now.ToFileTime();
    }

    [OnDeserialized]
    public new void AfterDeserialize(StreamingContext context)
    {
        loadTime = DateTime.Now;
    }
}