using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using UnityEngine;
using Newtonsoft.Json;

public class InventoryItemManager<T> where T : IInventoryItem
{
    [Serializable]
    private class InventoryData
    {
        public T[] items;
        public Dictionary<string, T> inventory;

        [OnDeserialized]
        void OnAfterDeserialize(StreamingContext context)
        {
            inventory = new Dictionary<string, T>();
            foreach (T inventoryItem in items)
            {
                inventory.Add(inventoryItem.ID, inventoryItem);
            }
        }
    }

    string path;

    public InventoryItemManager(string path)
    {
        this.path = path;
    }

    // TODO https://github.com/Fdavid1017/Foxville/blob/main/FoxvilleGame/Assets/Scripts/SaveManager.cs
    public Dictionary<string, T> Load()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            var items = JsonConvert.DeserializeObject<InventoryData>(json);
            return items.inventory;
        }

        throw new FileNotFoundException($"File {path} not found");
    }

    public T GetItem(string id) => Load()[id];
}