using System.Collections.Generic;
using UnityEngine;

public class ItemListManager<T> : SaveableItem
{
    [SerializeField]
    public Dictionary<string, T> items;
}