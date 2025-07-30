using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.Events;

namespace MainGame
{
    public class ConsumablesInventoryManager : SingletonBehaviour<ConsumablesInventoryManager>
    {
        public static string SavePath()
        {
            return $"{Application.persistentDataPath}/ConsumablesInventory.json";
        }

        [SerializedDictionary("ItemID", "Items Count")]
        [SerializeField]
        SerializedDictionary<string, int> consumablesInventory = new();

        SaveController<Dictionary<string, int>> SaveController;
        InventoryItemManager<ConsumableItem> itemManager;

        public SerializedDictionary<string, int> ConsumablesInventory => consumablesInventory;
        public UnityEvent<string> onItemAdded = new();
        public UnityEvent<string> onItemRemoved = new();
        public UnityEvent<string> onItemModified = new();


        new void Awake()
        {
            base.Awake();
            itemManager = new InventoryItemManager<ConsumableItem>(ConsumableItem.ConsumableItemJsonPath);
            SaveController = new SaveController<Dictionary<string, int>>(SavePath());

            var loaded = SaveController.Load(out var consumables);
            if (loaded) consumablesInventory = new SerializedDictionary<string, int>(consumables);

            onItemAdded.AddListener(Save);
            onItemRemoved.AddListener(Save);
            onItemModified.AddListener(Save);
        }

        public int GetItemCount(string itemID)
        {
            return consumablesInventory[itemID];
        }

        public ConsumableItem GetItem(string itemID)
        {
            return itemManager.GetItem(itemID);
        }

        public int AddItem(string itemId, int itemCount = 1)
        {
            if (consumablesInventory.ContainsKey(itemId))
            {
                consumablesInventory[itemId] += itemCount;

                if (consumablesInventory[itemId] < 1)
                {
                    consumablesInventory.Remove(itemId);
                    onItemRemoved.Invoke(itemId);
                    return 0;
                }
                else
                {
                    onItemModified.Invoke(itemId);
                }
            }
            else
            {
                if (itemCount < 0)
                    throw new System.ArgumentException($"{nameof(itemCount)} cannot be negative");

                consumablesInventory.Add(itemId, itemCount);
                onItemAdded.Invoke(itemId);
            }

            return consumablesInventory[itemId];
        }


        void Save(string _)
        {
            SaveController.Save(consumablesInventory);
        }
    }
}