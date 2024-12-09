using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class ConsumableInventoryManager
{
    [SerializedDictionary("ItemID", "Items Count")]
    public SerializedDictionary<string, int> consumablesInventory =
        new SerializedDictionary<string, int>();
    
    private SaveManaxqger<ConsumableInventoryItem> saveManager = new SaveManager<ConsumableInventoryItem>();

}