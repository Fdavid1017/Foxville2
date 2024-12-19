using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using UnityEngine;
using Newtonsoft.Json;

namespace MainGame
{
    public class InventoryItemManager<T> where T : IInventoryItem
    {
        private Dictionary<string, T> _items = new Dictionary<string, T>();

        public Dictionary<string, T> Items
        {
            get => new(_items);
        }

        public InventoryItemManager(string path)
        {
            var saveController =
                new SaveController<Dictionary<string, T>>(path, false);

            saveController.Load(out _items);
        }

        public T GetItem(string id) => _items[id];
    }
}