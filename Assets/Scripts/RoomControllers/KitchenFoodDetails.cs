using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UIElements;

namespace MainGame
{
    internal sealed class KitchenFoodDetails
    {
        readonly ConsumablesInventoryManager inventory;
        readonly GameObject host;
        readonly PanelSettings panel;
        readonly VisualElement notebook, icon, recipe, ingredientList;
        readonly Label name, recipeTitle;
        readonly Label[] effects;
        ConsumableItem hoveredItem;
        float progress;

        internal KitchenFoodDetails(Transform parent, ConsumablesInventoryManager inventory)
        {
            this.inventory = inventory;
            host = new GameObject("Food hover details");
            host.SetActive(false);
            host.transform.SetParent(parent, false);
            panel = Object.Instantiate(Resources.Load<PanelSettings>("MoonlightHudPanel"));
            panel.sortingOrder = 8;
            var document = host.AddComponent<UIDocument>();
            document.panelSettings = panel;
            host.SetActive(true);
            var root = document.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            root.styleSheets.Add(Resources.Load<StyleSheet>("Smoothie/FoodDetails"));

            notebook = Add(root, new VisualElement(), "food-notebook");
            notebook.style.backgroundImage = new StyleBackground(Resources.Load<Texture2D>("Smoothie/Notebook"));
            notebook.style.display = DisplayStyle.None;
            icon = Add(notebook, new VisualElement(), "food-image");
            name = Add(notebook, new Label(), "food-name");
            var stats = Add(notebook, new VisualElement(), "food-stats");
            effects = new[]
            {
                AddEffect(stats, "Hunger"), AddEffect(stats, "Mood"), AddEffect(stats, "Fatigue")
            };
            recipe = Add(notebook, new VisualElement(), "food-recipe");
            recipeTitle = Add(recipe, new Label(), "food-recipe-title");
            ingredientList = Add(recipe, new VisualElement(), "food-ingredients");
            LocalizationSettings.SelectedLocaleChanged += LocaleChanged;
        }

        static T Add<T>(VisualElement parent, T item, string className) where T : VisualElement
        {
            item.pickingMode = PickingMode.Ignore;
            item.AddToClassList(className);
            parent.Add(item);
            return item;
        }

        static Label AddEffect(VisualElement parent, string stat)
        {
            var effect = Add(parent, new VisualElement(), "food-effect");
            var statIcon = Add(effect, new VisualElement(), "food-stat-icon");
            statIcon.AddToClassList("food-stat-" + stat.ToLowerInvariant());
            return Add(effect, new Label { name = stat }, "food-effect-value");
        }

        internal void Show(ConsumableItem item)
        {
            if (hoveredItem == item) return;
            hoveredItem = item;
            if (item != null)
            {
                Refresh(item, LocalizationSettings.SelectedLocale);
                notebook.style.display = DisplayStyle.Flex;
                Position();
            }
            else if (progress == 0f)
            {
                notebook.style.display = DisplayStyle.None;
            }
        }

        void LocaleChanged(Locale locale)
        {
            if (hoveredItem != null) Refresh(hoveredItem, locale);
        }

        void Refresh(ConsumableItem item, Locale locale)
        {
            var smoothie = item as SmoothieItem;
            name.text = Name(smoothie != null ? "smoothie" : item.ID);
            icon.style.backgroundImage = new StyleBackground(item.Icon);
            var culture = locale?.Identifier.CultureInfo ?? CultureInfo.InvariantCulture;
            SetEffect(effects[0], item.HungerModifier, culture);
            SetEffect(effects[1], item.MoodModifier, culture);
            SetEffect(effects[2], item.FatigueModifier, culture);
            notebook.EnableInClassList("has-recipe", smoothie != null);
            recipe.style.display = smoothie != null ? DisplayStyle.Flex : DisplayStyle.None;
            ingredientList.Clear();
            if (smoothie == null) return;

            recipeTitle.text = LocalizationHelper.GetLocalizedString("Consumables", "Smoothie.Ingredients");
            foreach (var group in smoothie.Recipe.ingredients.GroupBy(id => id))
            {
                var row = Add(ingredientList, new VisualElement(), "food-ingredient");
                if (inventory.TryGetIngredient(group.Key, out var ingredient))
                    Add(row, new VisualElement(), "food-ingredient-icon").style.backgroundImage =
                        new StyleBackground(ingredient.Icon);
                var text = Name(group.Key);
                if (group.Count() > 1)
                    text = LocalizationHelper.GetLocalizedString("Consumables", "Smoothie.IngredientQuantity", text, group.Count());
                Add(row, new Label(text), "food-ingredient-name");
            }
        }

        static string Name(string id) => LocalizationHelper.GetLocalizedString("Consumables", "Item." + id);

        static void SetEffect(Label label, int value, CultureInfo culture)
        {
            label.text = value.ToString("+0;-0;0", culture);
            label.parent.tooltip = LocalizationHelper.GetLocalizedString("Main", "Shop." + label.name);
            label.EnableInClassList("food-negative", value < 0);
            label.EnableInClassList("food-zero", value == 0);
        }

        internal void Tick()
        {
            var target = hoveredItem != null ? 1f : 0f;
            if (progress == target) return;
            progress = Mathf.MoveTowards(progress, target, 4.7f * Time.unscaledDeltaTime);
            Position();
            if (progress == 0f) notebook.style.display = DisplayStyle.None;
        }

        void Position() =>
            notebook.style.translate = new Translate(Mathf.SmoothStep(-342f, 0f, progress), 0);

        internal void Reset()
        {
            hoveredItem = null;
            progress = 0f;
            notebook.style.display = DisplayStyle.None;
        }

        internal void Dispose()
        {
            LocalizationSettings.SelectedLocaleChanged -= LocaleChanged;
            if (host != null)
            {
                host.SetActive(false);
                Object.Destroy(host);
            }
            Object.Destroy(panel);
        }
    }
}
