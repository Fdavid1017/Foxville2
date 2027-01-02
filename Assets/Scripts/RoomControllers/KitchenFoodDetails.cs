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
        readonly VisualElement notebook, icon, recipe, ingredientList;
        readonly Label name, recipeTitle;
        readonly Label[] effects;
        ConsumableItem hoveredItem;
        float progress;

        internal KitchenFoodDetails(UIDocument document, ConsumablesInventoryManager inventory)
        {
            this.inventory = inventory;
            var root = document.rootVisualElement;
            root.pickingMode = PickingMode.Ignore;
            notebook = root.Q("notebook");
            notebook.style.backgroundImage = new StyleBackground(Resources.Load<Texture2D>("Smoothie/Notebook"));
            icon = root.Q("icon");
            name = root.Q<Label>("food-name");
            effects = new[] { root.Q<Label>("Hunger"), root.Q<Label>("Mood"), root.Q<Label>("Fatigue") };
            recipe = root.Q("recipe");
            recipeTitle = root.Q<Label>("recipe-title");
            ingredientList = root.Q("ingredients");
            LocalizationSettings.SelectedLocaleChanged += LocaleChanged;
        }

        static T Add<T>(VisualElement parent, T item, string className) where T : VisualElement
        {
            item.pickingMode = PickingMode.Ignore;
            item.AddToClassList(className);
            parent.Add(item);
            return item;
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
        }
    }
}
