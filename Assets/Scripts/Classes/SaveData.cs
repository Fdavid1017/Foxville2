using System;
using UnityEngine;

public class SaveData<T> : SaveableItem where T : new()
{
    [SerializeField]
    public T data;

    [SerializeField]
    long saveTime;

    public DateTime SaveTime
    {
        get => DateTime.FromFileTimeUtc(saveTime);
    }

    [NonSerialized]
    DateTime loadTime;

    public DateTime LoadTime
    {
        get => loadTime;
    }

    public override void BeforeSerialize()
    {
        this.saveTime = DateTime.Now.ToFileTimeUtc();
    }

    public override void AfterDeserialize()
    {
        this.loadTime = DateTime.Now;
    }
}