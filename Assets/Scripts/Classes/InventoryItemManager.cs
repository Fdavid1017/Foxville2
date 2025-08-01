using System.Collections.Generic;

namespace MainGame
{
    public class InventoryItemManager<T> where T : IInventoryItem
    {
        readonly Dictionary<string, T> _items = new();

        public InventoryItemManager(string path)
        {
            var saveController =
                new SaveController<Dictionary<string, T>>(path, false);

            saveController.Load(out _items);
        }

        public Dictionary<string, T> Items => new(_items);

        public T GetItem(string id)
        {
            return _items[id];
        }
    }
}