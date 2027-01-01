using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;

namespace Tests.EditMode
{
    public class SmoothieTests
    {
        static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
        static readonly Type SnapshotType = GameType("MainGame.ConsumablesInventorySave");
        static readonly Type ItemType = GameType("MainGame.ConsumableItem");
        static readonly Type CategoryType = GameType("MainGame.ConsumableCategory");
        static readonly Type RecipeType = GameType("MainGame.SmoothieRecipe");
        static readonly MethodInfo Blend = SnapshotType.GetMethod("TryBlend", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly MethodInfo Read = SnapshotType.GetMethod("Read", BindingFlags.Static | BindingFlags.NonPublic);
        static readonly MethodInfo CanAdd = RecipeType.GetMethod("CanAdd", BindingFlags.Static | BindingFlags.NonPublic);

        static object Item(string id, string category, int mood, int hunger, int fatigue, string color)
        {
            var item = Activator.CreateInstance(ItemType);
            ItemType.GetField("_id").SetValue(item, id);
            ItemType.GetField("_category").SetValue(item, Enum.Parse(CategoryType, category));
            ItemType.GetField("_moodModifier").SetValue(item, mood);
            ItemType.GetField("_hungerModifier").SetValue(item, hunger);
            ItemType.GetField("_fatigueModifier").SetValue(item, fatigue);
            ItemType.GetField("_smoothieColor").SetValue(item, color);
            return item;
        }

        static IDictionary Catalog()
        {
            var catalog = (IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(typeof(string), ItemType));
            catalog.Add("apple", Item("apple", "Fruit", 2, 10, 0, "#C43F3A"));
            catalog.Add("chili", Item("chili", "Vegetable", -2, 5, 5, "#C43227"));
            catalog.Add("water", Item("water", "Drink", 0, 3, 0, null));
            return catalog;
        }

        static object Legacy(string json)
        {
            var jsonType = Read.GetParameters()[0].ParameterType;
            var token = jsonType.GetMethod("Parse", new[] { typeof(string) }).Invoke(null, new object[] { json });
            return Read.Invoke(null, new[] { token });
        }

        static IDictionary Stock(object snapshot) => (IDictionary)SnapshotType.GetField("stock").GetValue(snapshot);
        static IDictionary Smoothies(object snapshot) => (IDictionary)SnapshotType.GetField("smoothies").GetValue(snapshot);

        static (bool success, string id, object recipe) Mix(object snapshot, params string[] selection)
        {
            var arguments = new object[] { selection, Catalog(), null, null };
            return ((bool)Blend.Invoke(snapshot, arguments), (string)arguments[2], arguments[3]);
        }

        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(2, true)]
        [TestCase(3, true)]
        [TestCase(4, false)]
        public void BlendOnlyAcceptsTwoOrThreePieces(int count, bool expected)
        {
            var snapshot = Legacy("{\"apple\":4}");
            var mix = Mix(snapshot, Enumerable.Repeat("apple", count).ToArray());
            Assert.AreEqual(expected, mix.success);
            Assert.AreEqual(expected ? 4 - count : 4, Stock(snapshot)["apple"]);
            Assert.AreEqual(expected ? 1 : 0, Smoothies(snapshot).Count);
        }

        [Test]
        public void SelectionReservesAndReleasesWithoutChangingStock()
        {
            var snapshot = Legacy("{\"apple\":2,\"water\":1}");
            var catalog = Catalog();
            var selection = new List<string>();
            bool Available(string id) =>
                (bool)CanAdd.Invoke(null, new[] { catalog[id], Stock(snapshot)[id], selection });
            Assert.IsTrue(Available("apple"));
            Assert.IsFalse(Available("water"));
            selection.Add("apple");
            Assert.IsTrue(Available("apple"));
            selection.Add("apple");
            Assert.IsFalse(Available("apple"));
            selection.RemoveAt(0);
            Assert.IsTrue(Available("apple"));
            selection.Clear();
            Assert.AreEqual(2, Stock(snapshot)["apple"]);
            Assert.AreEqual(0, Smoothies(snapshot).Count);
        }

        [Test]
        public void RevalidatesEveryPieceBeforeChangingInventory()
        {
            var snapshot = Legacy("{\"apple\":1,\"chili\":1,\"water\":2}");
            Assert.IsFalse(Mix(snapshot, "apple", "water").success);
            Assert.IsFalse(Mix(snapshot, "apple", "apple").success);
            Assert.IsFalse(Mix(snapshot, "apple", "unknown").success);
            Assert.AreEqual(1, Stock(snapshot)["apple"]);
            var result = Mix(snapshot, "apple", "chili");
            Assert.IsTrue(result.success);
            Assert.IsFalse(Mix(snapshot, "apple", "chili").success);
            Assert.AreEqual(1, Smoothies(snapshot).Count);
            Assert.AreEqual(2, Stock(snapshot)["water"]);
            Assert.AreEqual(1, Stock(snapshot)[result.id]);
        }

        [Test]
        public void SeparateRecipesPersistWithTheirColorsAndSignedStats()
        {
            var snapshot = Legacy("{\"apple\":4,\"chili\":4}");
            var first = Mix(snapshot, "apple", "chili", "chili");
            var next = Mix(snapshot, "apple", "apple");
            Assert.AreNotEqual(first.id, next.id);
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".json");
            var saverType = GameType("SaveController`1").MakeGenericType(SnapshotType);
            var saver = Activator.CreateInstance(saverType, path, true, true);
            try
            {
                var save = saverType.GetMethod("Save");
                save.Invoke(saver, new[] { snapshot });
                save.Invoke(saver, new[] { snapshot });
                var loadArguments = new object[] { null, false };
                Assert.IsTrue((bool)saverType.GetMethod("Load").Invoke(saver, loadArguments));
                var restored = loadArguments[0];
                var loaded = Smoothies(restored)[first.id];
                Assert.AreEqual(1, Stock(restored)[first.id]);
                Assert.AreEqual(1, Stock(restored)[next.id]);
                Assert.AreEqual(-2, RecipeType.GetField("mood").GetValue(loaded));
                Assert.AreEqual(20, RecipeType.GetField("hunger").GetValue(loaded));
                Assert.AreEqual(10, RecipeType.GetField("fatigue").GetValue(loaded));
                Assert.AreEqual(new[] { "apple", "chili", "chili" }, RecipeType.GetField("ingredients").GetValue(loaded));
                Assert.AreEqual(RecipeType.GetField("color").GetValue(first.recipe), RecipeType.GetField("color").GetValue(loaded));
                Assert.AreNotEqual(RecipeType.GetField("color").GetValue(next.recipe), RecipeType.GetField("color").GetValue(loaded));
            }
            finally
            {
                File.Delete(path);
                File.Delete(Path.ChangeExtension(path, ".bak"));
            }
        }

        [Test]
        public void ConsumptionClampsStatsAndAppliesCleanlinessOnce()
        {
            var statsType = GameType("PetStatsBase");
            var stats = Activator.CreateInstance(statsType);
            statsType.GetProperty("Mood").SetValue(stats, 1f);
            statsType.GetProperty("Cleanliness").SetValue(stats, 50f);
            var item = Item("smoothie", "Drink", -2, 20, 10, null);
            statsType.GetMethod("UpdateByConsumable").Invoke(stats, new[] { item });
            Assert.AreEqual(0f, statsType.GetProperty("Mood").GetValue(stats));
            Assert.AreEqual(100f, statsType.GetProperty("Hunger").GetValue(stats));
            Assert.AreEqual(100f, statsType.GetProperty("Fatigue").GetValue(stats));
            Assert.AreEqual(50.05f, statsType.GetProperty("Cleanliness").GetValue(stats));
        }
    }
}
