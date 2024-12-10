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
    public DateTime SaveTime
    {
        get => DateTime.FromFileTime(_saveTime);
    }
    
    [JsonIgnore]
    DateTime loadTime;

    [JsonIgnore]
    public DateTime LoadTime
    {
        get => loadTime;
    }

    [OnSerializing]
    public new void BeforeSerialize(StreamingContext context)
    {
        this._saveTime = DateTime.Now.ToFileTime();
    }

    [OnDeserialized]
    public new void AfterDeserialize(StreamingContext context)
    {
        this.loadTime = DateTime.Now;
    }
}