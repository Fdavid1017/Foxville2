using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MainGame
{
    public class KitchenConsumablesController : SingletonBehaviour<KitchenConsumablesController>
    {
        public GameObject consumableTableItemPrefab;
        public Transform scrollbarContentPanel;
        public ScrollRect scrollController;

        private List<ConsumableItem> spawnedItems = new List<ConsumableItem>();

        private void Start()
        {
            consumableTableItemPrefab.SetActive(false);
            ConsumablesInventoryManager.Instance.onItemAdded.AddListener(ItemBought);
            SpawnItems();
        }

        public void SpawnItems()
        {
            foreach (var item in ConsumablesInventoryManager.Instance.ConsumablesInventory)
            {
                ConsumableItem consumable = ConsumablesInventoryManager.Instance.GetItem(item.Key);
                SpawnNewItem(consumable);
            }
        }

        public void ItemBought(string itemId)
        {
            ConsumableItem consumable = ConsumablesInventoryManager.Instance.GetItem(itemId);
            int indexOfItem = spawnedItems.IndexOf(consumable);
            if (indexOfItem == -1)
            {
                SpawnNewItem(consumable);
            }
        }

        private void SpawnNewItem(ConsumableItem consumable)
        {
            GameObject newConsumable = Instantiate(consumableTableItemPrefab, new Vector3(0, 0, 0), Quaternion.identity,
                scrollbarContentPanel.transform);
            ConsumableTableItemController controller = newConsumable.GetComponent<ConsumableTableItemController>();
            controller.consumable = consumable;
            controller.scrollController = scrollController;
            controller.mainKitchenTransform = transform.parent;
            controller.ConsumableItemEatenEvent.AddListener(OnItemEaten);
            newConsumable.name = $"{consumable.ID}_TableItem";
            newConsumable.SetActive(true);

            spawnedItems.Add(consumable);
        }

        private void OnItemEaten(ConsumableItem item)
        {
            int indexOfItem = spawnedItems.IndexOf(item);
            if (indexOfItem == -1)
            {
                spawnedItems.RemoveAt(indexOfItem);
            }
        }
    }
}