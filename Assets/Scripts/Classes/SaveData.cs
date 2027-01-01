using System;
using System.Runtime.Serialization;
using Newtonsoft.Json;

public class SaveData<T> : SaveableItem where T : new()
{
    [JsonProperty]
    long _saveTime;

    [JsonProperty]
    public T data;

    [JsonIgnore]
    public DateTime SaveTime => DateTime.FromFileTime(_saveTime);

    [JsonIgnore]
    internal bool HasValidSaveTime => _saveTime > 0 && _saveTime <= DateTime.MaxValue.ToFileTimeUtc();

    [JsonIgnore]
    public DateTime LoadTime { get; private set; }

    [OnSerializing]
    public new void BeforeSerialize(StreamingContext context)
    {
        _saveTime = DateTime.Now.ToFileTime();
    }

    [OnDeserialized]
    public new void AfterDeserialize(StreamingContext context)
    {
        LoadTime = DateTime.Now;
    }
}
