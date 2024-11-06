using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class InventoryItemManager<T> where T : IInventoryItem
{
    private class InventoryData
    {
        public T[] items;
    }

    // TODO https://github.com/Fdavid1017/Foxville/blob/main/FoxvilleGame/Assets/Scripts/SaveManager.cs
    public Dictionary<string, T> Load(string path)
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            var items = JsonUtility.FromJson<InventoryData>(json).items;

            var mappedItems = new Dictionary<string, T>();
            foreach (T inventoryItem in items)
            {
                mappedItems.Add(inventoryItem.ID, inventoryItem);
            }

            return mappedItems;
        }

        throw new FileNotFoundException($"File {path} not found");
    }
}