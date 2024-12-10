using System;
using System.Collections.Generic;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine;

public class ConsumablesInventoryManager : MonoBehaviour
{
    [SerializedDictionary("ItemID", "Items Count")]
    public SerializedDictionary<string, int> consumablesInventory =
        new SerializedDictionary<string, int>();

    SaveController<Dictionary<string, int>> SaveController;

    void Start()
    {
        SaveController =
            new SaveController<Dictionary<string, int>>($"{Application.persistentDataPath}/ConsumablesInventory.json");

        bool loaded = SaveController.Load(out Dictionary<string, int> consumables);

        if (loaded)
        {
            consumablesInventory = new SerializedDictionary<string, int>(consumables);
        }
    }
}