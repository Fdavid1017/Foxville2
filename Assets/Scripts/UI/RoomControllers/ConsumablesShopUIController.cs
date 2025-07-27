using System;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using AYellowpaper.SerializedCollections;
using UnityEngine.UIElements;
using MainGame;

namespace UI.RoomControllers
{
    public class ConsumablesShopUIController : MonoBehaviour
    {
        private static readonly string CONSUMABLES_TAB_TABLE = "Consumables";

        public ScrollViewController categoryScrollController;
        public VisualTreeAsset categoryTabAsset;
        public VisualTreeAsset consumableItemAsset;
        public VisualTreeAsset itemStatAsset;

        public Sprite hungerIconSprite;
        public Sprite moodIconSprite;
        public Sprite fatigueIconSprite;

        public Color positiveColor;
        public Color negativeColor;

        [Min(0)]
        public int itemsPerPage = 6;

        [SerializedDictionary("Category", "Background")]
        public SerializedDictionary<ConsumableCategory, Sprite> categorySprites = new();

        public ConsumablesInventoryManager InventoryManager;


        Dictionary<ConsumableCategory, List<ConsumableItem>> consumableItemsByCategory;
        UIDocument uiDocument;

        void OnEnable()
        {
            uiDocument = GetComponent<UIDocument>();
            var inventoryItemManager = new InventoryItemManager<ConsumableItem>(ConsumableItem.ConsumableItemJsonPath);

            consumableItemsByCategory = inventoryItemManager.Items
                .Values
                .GroupBy(item => item.Category)
                .ToDictionary(group => group.Key, group => group.ToList());

            CreateGuid();

            categoryScrollController.SetupScrollView();

            CursorController.Instance.SetupUIElements(uiDocument);
        }

        void CreateGuid()
        {
            var root = uiDocument.rootVisualElement;
            VisualElement tabContainer = root.Query("unity-content-container");

            foreach (var category in consumableItemsByCategory)
            {
                var pages = SplitConsumablesToPages(category.Value);

                foreach (var page in pages)
                {
                    var tab = CreateConsumableTab(category.Key, page.ToList());
                    tabContainer.Add(tab);
                }
            }
        }

        VisualElement CreateConsumableTab(ConsumableCategory itemCategory,
            List<ConsumableItem> consumableItems)
        {
            VisualElement newCategoryTab = categoryTabAsset.Instantiate();
            newCategoryTab.name = $"{itemCategory}_tab";

            var fullSize = new StyleLength(new Length(100, LengthUnit.Percent));
            newCategoryTab.style.width = fullSize;
            newCategoryTab.style.height = fullSize;

            var tabBackground = newCategoryTab.Query<VisualElement>("TabBackground").First();
            tabBackground.style.backgroundImage = new StyleBackground(categorySprites[itemCategory]);

            var tabCategoryLabel = newCategoryTab.Query<Label>("CategoryLabel").First();
            tabCategoryLabel.text =
                LocalizationHelper.GetLocalizedString(CONSUMABLES_TAB_TABLE, itemCategory.ToString());

            if (consumableItems.Count > itemsPerPage / 2)
            {
                var middleIndex = (int)Mathf.Ceil(consumableItems.Count / 2f);

                // Row 1
                AddItemsToContainer(consumableItems.Take(middleIndex), "ItemsContainer_Row1", newCategoryTab);

                // Row 2
                AddItemsToContainer(consumableItems.Skip(middleIndex), "ItemsContainer_Row2", newCategoryTab);
            }
            else
            {
                // Minden elem egy sorban jelenik meg
                AddItemsToContainer(consumableItems, "ItemsContainer_Row1", newCategoryTab);
            }

            return newCategoryTab;


            /* ===== LOCAL METHODS ===== */
            void AddItemsToContainer(IEnumerable<ConsumableItem> items, string containerName, VisualElement parent)
            {
                var container = parent.Query(containerName).First();
                foreach (var item in items) container.Add(GetConsumableItem(item));
            }
        }

        VisualElement GetConsumableItem(ConsumableItem item)
        {
            VisualElement newConsumableItem = consumableItemAsset.Instantiate();
            newConsumableItem.name = item._id;

            var icon = newConsumableItem.Query("ItemIcon").First();
            icon.style.backgroundImage = new StyleBackground(item.Icon);
            icon.style.height = new Length(225, LengthUnit.Pixel);
            icon.style.width = new Length(225, LengthUnit.Pixel);

            var priceLabelText = newConsumableItem.Query<Label>("PriceLabel").First();
            priceLabelText.text = item.Price.ToPrintFormat();

            #region Stats

            var statsContainer = newConsumableItem.Query("ItemStats").First();

            if (item.HungerModifier != 0)
                statsContainer.Add(GetStatAsset(hungerIconSprite, item.HungerModifier));

            if (item.MoodModifier != 0)
                statsContainer.Add(GetStatAsset(moodIconSprite, item.MoodModifier));

            if (item.FatigueModifier != 0)
                statsContainer.Add(GetStatAsset(fatigueIconSprite, item.FatigueModifier));

            #endregion

            newConsumableItem.RegisterCallback<ClickEvent>((ClickEvent evt) => BuyItem(item));

            return newConsumableItem;
        }

        void BuyItem(ConsumableItem item)
        {
            if (PetController.Instance.PetStats.Money >= item.Price)
            {
                InventoryManager.AddItem(item._id);
                PetController.Instance.PetStats.Money -= item.Price;
            }
            else
            {
                // Todo: Nincs eleg penz figyelmeztetes
                Debug.LogWarning("Not enough money");
            }
        }

        VisualElement GetStatAsset(Sprite sprite, float value)
        {
            var stat = itemStatAsset.Instantiate();
            var icon = stat.Query("StatIcon").First();
            icon.style.backgroundImage = new StyleBackground(sprite);

            var valueLabel = stat.Query<Label>("StatValue").First();
            valueLabel.text = value.ToString();
            valueLabel.style.color = new StyleColor(value > 0 ? positiveColor : negativeColor);

            return stat;
        }

        ConsumableItem[][] SplitConsumablesToPages(List<ConsumableItem> originalList)
        {
            return originalList
                .Select((value, index) => new { Index = index, Value = value })
                .GroupBy(x => x.Index / itemsPerPage)
                .Select(group => group.Select(x => x.Value).ToArray())
                .ToArray();
        }
    }
}