using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace MainGame
{
    internal sealed class ConsumablesInventorySave
    {
        public Dictionary<string, int> stock = new();
        public Dictionary<string, SmoothieRecipe> smoothies = new();

        internal static ConsumablesInventorySave Read(JObject data)
        {
            if (data["stock"] != null) return data.ToObject<ConsumablesInventorySave>();
            return new ConsumablesInventorySave { stock = data.ToObject<Dictionary<string, int>>() };
        }

        internal bool TryBlend(IReadOnlyList<string> ingredients, IReadOnlyDictionary<string, ConsumableItem> catalog,
            out string id, out SmoothieRecipe recipe)
        {
            id = null;
            recipe = null;
            if (ingredients.Count is < SmoothieRecipe.MinIngredients or > SmoothieRecipe.MaxIngredients)
                return false;

            var required = new Dictionary<string, int>();
            var items = new List<ConsumableItem>(ingredients.Count);
            foreach (var ingredientId in ingredients)
            {
                if (!catalog.TryGetValue(ingredientId, out var item) || !SmoothieRecipe.IsIngredient(item))
                    return false;
                var quantity = required.GetValueOrDefault(ingredientId) + 1;
                if (quantity > stock.GetValueOrDefault(ingredientId))
                    return false;
                required[ingredientId] = quantity;
                items.Add(item);
            }

            recipe = SmoothieRecipe.Blend(items);
            id = "smoothie-" + Guid.NewGuid().ToString("N");
            foreach (var entry in required)
            {
                var remaining = stock[entry.Key] - entry.Value;
                if (remaining > 0) stock[entry.Key] = remaining;
                else stock.Remove(entry.Key);
            }

            stock.Add(id, 1);
            smoothies.Add(id, recipe);
            return true;
        }
    }
}
