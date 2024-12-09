using System.Runtime.Serialization;

public abstract class SaveableItem
{
    [OnSerializing]
    public void BeforeSerialize(StreamingContext context)
    {
    }

    [OnDeserialized]
    public void AfterDeserialize(StreamingContext context)
    {
    }
}