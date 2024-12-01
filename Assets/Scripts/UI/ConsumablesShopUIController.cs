using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

public class ConsumablesShopUIController : MonoBehaviour
{
    Dictionary<ConsumableCategory, List<ConsumableItem>> consumableItemsByCategory;

    void Start()
    {
        var itemLoader = new InventoryItemManager<ConsumableItem>();
        var consumableItems = itemLoader.Load($"{Application.streamingAssetsPath}/Consumables.json");
        Debug.Log(consumableItems.Count);

        consumableItemsByCategory = consumableItems
            .Values
            .GroupBy(item => item.Category)
            .ToDictionary(group => group.Key, group => group.ToList());
    }
}