using System;
using System.Collections.Generic;
using System.IO;
using AYellowpaper.SerializedCollections;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace MainGame
{
    [DefaultExecutionOrder(-1)]
    public class ConsumablesInventoryManager : SingletonBehaviour<ConsumablesInventoryManager>
    {
        [SerializedDictionary("ItemID", "Items Count")]
        [SerializeField]
        SerializedDictionary<string, int> consumablesInventory = new();

        public UnityEvent<string> onItemAdded = new();
        public UnityEvent<string> onItemRemoved = new();
        public UnityEvent<string> onItemModified = new();
        Dictionary<string, ConsumableItem> catalog;
        Dictionary<string, SmoothieRecipe> smoothies = new();
        SaveController<ConsumablesInventorySave> saveController;
        readonly SmoothieArt smoothieArt = new();

        public SerializedDictionary<string, int> ConsumablesInventory => consumablesInventory;


        new void Awake()
        {
            base.Awake();
            catalog = new InventoryItemManager<ConsumableItem>(ConsumableItem.ConsumableItemJsonPath).Items;
            saveController = new SaveController<ConsumablesInventorySave>(SavePath(), atomic: true);

            var loader = new SaveController<JObject>(SavePath(), canSave: false);
            if (loader.Load(out var data, warnIfMissing: false) && data != null)
                Apply(ConsumablesInventorySave.Read(data));
            else if (!HasSave(SavePath()) && !HasSave(PetStats.GetSaveLocation()) &&
                     !HasSave(GameState.GetSaveLocation()))
                AddItem("carrot");
        }

        static bool HasSave(string path) => File.Exists(path) || File.Exists(Path.ChangeExtension(path, ".bak"));

        void OnDestroy() => smoothieArt.Dispose();

        public static string SavePath()
        {
            return $"{Application.persistentDataPath}/ConsumablesInventory.json";
        }

        public int GetItemCount(string itemID)
        {
            return consumablesInventory.GetValueOrDefault(itemID);
        }

        public ConsumableItem GetItem(string itemID)
        {
            return smoothies.TryGetValue(itemID, out var recipe)
                ? new SmoothieItem(itemID, recipe, smoothieArt.GetCup)
                : catalog[itemID];
        }

        internal bool TryGetIngredient(string id, out ConsumableItem item) =>
            catalog.TryGetValue(id, out item) && SmoothieRecipe.IsIngredient(item);

        internal Sprite GetSmoothieCup(string color) => smoothieArt.GetCup(color);

        internal bool TryBlend(IReadOnlyList<string> ingredients, out string id, out SmoothieRecipe recipe)
        {
            var next = Snapshot();
            if (!next.TryBlend(ingredients, catalog, out id, out recipe)) return false;
            try
            {
                saveController.Save(next);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Debug.LogWarning($"Could not save smoothie: {exception.Message}");
                return false;
            }

            Apply(next);
            var notified = new HashSet<string>();
            foreach (var ingredient in ingredients)
            {
                if (!notified.Add(ingredient)) continue;
                var change = GetItemCount(ingredient) == 0 ? onItemRemoved : onItemModified;
                change.Invoke(ingredient);
            }
            onItemAdded.Invoke(id);
            return true;
        }

        public int AddItem(string itemId, int itemCount = 1)
        {
            var exists = consumablesInventory.TryGetValue(itemId, out var previous);
            if (!exists && itemCount < 0)
                throw new ArgumentException($"{nameof(itemCount)} cannot be negative");

            var next = Snapshot();
            var quantity = previous + itemCount;
            if (exists && quantity < 1)
            {
                next.stock.Remove(itemId);
                next.smoothies.Remove(itemId);
                quantity = 0;
            }
            else
            {
                next.stock[itemId] = quantity;
            }

            saveController.Save(next);
            Apply(next);
            var change = !exists ? onItemAdded : quantity < 1 ? onItemRemoved : onItemModified;
            change.Invoke(itemId);
            return quantity;
        }

        ConsumablesInventorySave Snapshot() => new()
        {
            stock = new Dictionary<string, int>(consumablesInventory),
            smoothies = new Dictionary<string, SmoothieRecipe>(smoothies)
        };

        void Apply(ConsumablesInventorySave save)
        {
            consumablesInventory = new SerializedDictionary<string, int>(save.stock);
            smoothies = save.smoothies;
        }
    }
}
