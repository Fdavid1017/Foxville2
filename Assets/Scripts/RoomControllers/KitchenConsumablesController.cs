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

        readonly List<ConsumableItem> spawnedItems = new();

        void Start()
        {
            consumableTableItemPrefab.SetActive(false);
            ConsumablesInventoryManager.Instance.onItemAdded.AddListener(ItemBought);
            SpawnItems();
        }

        public void SpawnItems()
        {
            foreach (var item in ConsumablesInventoryManager.Instance.ConsumablesInventory)
            {
                var consumable = ConsumablesInventoryManager.Instance.GetItem(item.Key);
                SpawnNewItem(consumable);
            }
        }

        public void ItemBought(string itemId)
        {
            var consumable = ConsumablesInventoryManager.Instance.GetItem(itemId);
            var indexOfItem = spawnedItems.IndexOf(consumable);
            if (indexOfItem == -1) SpawnNewItem(consumable);
        }

        void SpawnNewItem(ConsumableItem consumable)
        {
            var newConsumable = Instantiate(consumableTableItemPrefab, new Vector3(0, 0, 0), Quaternion.identity,
                scrollbarContentPanel.transform);
            var controller = newConsumable.GetComponent<ConsumableTableItemController>();
            controller.consumable = consumable;
            controller.scrollController = scrollController;
            controller.mainKitchenTransform = transform.parent;
            controller.ConsumableItemEatenEvent.AddListener(OnItemEaten);
            controller.ConsumabeleItemDragStarted.AddListener(OnItemDragStarted);
            controller.ConsumabeleItemDragEnded.AddListener(OnItemDragEnded);
            newConsumable.name = $"{consumable.ID}_TableItem";
            newConsumable.SetActive(true);

            spawnedItems.Add(consumable);
        }

        void OnItemEaten(ConsumableItem item)
        {
            var indexOfItem = spawnedItems.IndexOf(item);
            if (indexOfItem != -1) spawnedItems.RemoveAt(indexOfItem);
        }

        void OnItemDragStarted(ConsumableItem item)
        {
            PetLoveDisplayController.Instance.SetLoveEffectBasedOnConsumable(item);
            if (MouthController.Instance != null) MouthController.Instance.SetFeedingPose(true);
        }

        void OnItemDragEnded()
        {
            if (PetLoveDisplayController.Instance != null) PetLoveDisplayController.Instance.DisableLoveEffect();
            if (MouthController.Instance != null) MouthController.Instance.SetFeedingPose(false);
        }
    }
}
