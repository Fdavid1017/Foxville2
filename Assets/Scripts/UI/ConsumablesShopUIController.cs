using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine.UIElements;

public class ConsumablesShopUIController : MonoBehaviour
{
    public ScrollViewController categoryScrollController;
    public VisualTreeAsset categoryTabAsset;

    [Min(0)]
    public int itemsPerPage = 6;

    [SerializedDictionary("Category", "Background")]
    public SerializedDictionary<ConsumableCategory, Sprite> categorySprites =
        new SerializedDictionary<ConsumableCategory, Sprite>();


    Dictionary<ConsumableCategory, List<ConsumableItem>> consumableItemsByCategory;

    void Start()
    {
        var itemLoader = new InventoryItemManager<ConsumableItem>();
        var consumableItems = itemLoader.Load($"{Application.streamingAssetsPath}/Consumables.json");

        consumableItemsByCategory = consumableItems
            .Values
            .GroupBy(item => item.Category)
            .ToDictionary(group => group.Key, group => group.ToList());

        CreateGuid();

        categoryScrollController.SetupScrollView();
    }

    private void CreateGuid()
    {
        VisualElement root = gameObject.GetComponent<UIDocument>().rootVisualElement;
        VisualElement tabContainer = root.Query("unity-content-container");

        foreach (var category in consumableItemsByCategory)
        {
            var pages = SplitConsumablesToPages(category.Value);

            foreach (var page in pages)
            {
                var tab = CreateConsumableTab(category.Key, page);
                tabContainer.Add(tab);
            }
        }
    }

    private VisualElement CreateConsumableTab(ConsumableCategory itemCategory,
        IEnumerable<ConsumableItem> consumableItems)
    {
        VisualElement newCategoryTab = categoryTabAsset.Instantiate();
        newCategoryTab.name = $"{itemCategory}_tab";

        var fullSize = new StyleLength(new Length(100, LengthUnit.Percent));
        newCategoryTab.style.width = fullSize;
        newCategoryTab.style.height = fullSize;

        var tabBackground = newCategoryTab.Query<VisualElement>("TabBackground").First();
        tabBackground.style.backgroundImage = new StyleBackground(categorySprites[itemCategory]);

        var tabCategoryLabel = newCategoryTab.Query<Label>("CategoryLabel").First();
        tabCategoryLabel.text = itemCategory.ToString();

        return newCategoryTab;
    }

    private ConsumableItem[][] SplitConsumablesToPages(List<ConsumableItem> originalList)
    {
        return originalList
            .Select((value, index) => new { Index = index, Value = value })
            .GroupBy(x => x.Index / itemsPerPage)
            .Select(group => group.Select(x => x.Value).ToArray())
            .ToArray();
    }
}