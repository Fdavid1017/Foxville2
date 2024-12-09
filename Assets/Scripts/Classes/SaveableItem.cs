using System.Runtime.Serialization;

public abstract class SaveableItem
{
    [OnSerializing]
    public virtual void BeforeSerialize()
    {
    }

    [OnDeserialized]
    public virtual void AfterDeserialize()
    {
    }
}