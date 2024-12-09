using Unity.VisualScripting;
using UnityEngine;

public class ConsumableInventoryItem
{
    public string id;
    public int count = 0;

    private ConsumableItem item;

    private InventoryItemManager<ConsumableItem> itemLoader =
        new InventoryItemManager<ConsumableItem>($"{Application.streamingAssetsPath}/Consumables.json");


    public ConsumableItem Item
    {
        get => this.item;
    }

    public ConsumableInventoryItem(){}

    public ConsumableInventoryItem(string id, int count)
    {
        this.id = id;
        this.count = count;

        this.item = itemLoader.GetItem(id);
    }
}