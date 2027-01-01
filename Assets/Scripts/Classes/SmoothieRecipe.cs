using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MainGame
{
    internal sealed class SmoothieRecipe
    {
        internal const int MinIngredients = 2;
        internal const int MaxIngredients = 3;

        public string[] ingredients;
        public string color;
        public int mood;
        public int hunger;
        public int fatigue;

        internal static bool IsIngredient(ConsumableItem item) =>
            item.Category is ConsumableCategory.Fruit or ConsumableCategory.Vegetable;

        internal static bool CanAdd(ConsumableItem item, int stock, IReadOnlyList<string> selection) =>
            IsIngredient(item) && selection.Count < MaxIngredients && stock > selection.Count(id => id == item.ID);

        internal static SmoothieRecipe Blend(IReadOnlyList<ConsumableItem> items)
        {
            var result = new SmoothieRecipe { ingredients = items.Select(item => item.ID).ToArray() };
            var colorSum = Color.black;
            foreach (var item in items)
            {
                var color = ColorUtility.TryParseHtmlString(item._smoothieColor, out var ingredientColor)
                    ? ingredientColor.linear : new Color(.73f, .64f, .30f).linear;
                colorSum += color;
                result.mood += item.MoodModifier;
                result.hunger += item.HungerModifier;
                result.fatigue += item.FatigueModifier;
            }

            var blended = (colorSum / items.Count).gamma;
            result.color = "#" + ColorUtility.ToHtmlStringRGB(Color.Lerp(blended, new Color(1f, .92f, .75f), .10f));
            return result;
        }

        internal string Description()
        {
            var names = string.Join(LocalizationHelper.GetLocalizedString("Consumables", "Smoothie.Separator"),
                ingredients.Select(id => LocalizationHelper.GetLocalizedString("Consumables", "Item." + id)));
            return LocalizationHelper.GetLocalizedString("Consumables", "Smoothie.Recipe", names);
        }
    }

    internal sealed class SmoothieItem : ConsumableItem
    {
        readonly Func<string, Sprite> getIcon;
        internal SmoothieRecipe Recipe { get; }
        public override Sprite Icon => getIcon(Recipe.color);

        internal SmoothieItem(string id, SmoothieRecipe recipe, Func<string, Sprite> getIcon)
        {
            _id = id;
            _category = ConsumableCategory.Drink;
            _moodModifier = recipe.mood;
            _hungerModifier = recipe.hunger;
            _fatigueModifier = recipe.fatigue;
            Recipe = recipe;
            this.getIcon = getIcon;
        }
    }
}
