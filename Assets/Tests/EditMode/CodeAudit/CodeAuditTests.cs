using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace Tests.EditMode
{
    public class CodeAuditTests
    {
        const BindingFlags PrivateInstance = BindingFlags.Instance | BindingFlags.NonPublic;

        static Type RuntimeType(string name) => Type.GetType($"{name}, Assembly-CSharp", true);

        [TestCase("{")]
        [TestCase("null")]
        public void RecoveryKeepsTheLastReadableBackup(string brokenPrimary)
        {
            string directory = Path.Combine(Path.GetTempPath(), "Foxville-CodeAudit-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                string path = Path.Combine(directory, "save.json");
                string backupPath = Path.ChangeExtension(path, ".bak");
                File.WriteAllText(path, brokenPrimary);
                File.WriteAllText(backupPath, "\"last readable\"");
                var type = RuntimeType("SaveController`1").MakeGenericType(typeof(string));
                object controller = Activator.CreateInstance(type, path, true, true);
                object[] loadArguments = { null, null };

                Assert.That(type.GetMethod("LoadRecoverable").Invoke(controller, loadArguments), Is.EqualTo(true));
                Assert.That(loadArguments[0], Is.EqualTo("last readable"));
                type.GetMethod("Save").Invoke(controller, new object[] { "recovered" });
                Assert.That(File.ReadAllText(path), Is.EqualTo("\"recovered\""));
                Assert.That(File.ReadAllText(backupPath), Is.EqualTo("\"last readable\""));

                type.GetMethod("Save").Invoke(controller, new object[] { "later" });
                Assert.That(File.ReadAllText(backupPath), Is.EqualTo("\"recovered\""));
            }
            finally
            {
                Directory.Delete(directory, recursive: true);
            }
        }

        [Test]
        public void ConsumableKeepsEveryStatWithinRange()
        {
            var statsType = RuntimeType("PetStatsBase");
            object stats = Activator.CreateInstance(statsType);
            var itemType = RuntimeType("MainGame.ConsumableItem");
            object item = Activator.CreateInstance(itemType);
            itemType.GetField("_hungerModifier").SetValue(item, 100);
            itemType.GetField("_moodModifier").SetValue(item, -200);
            itemType.GetField("_fatigueModifier").SetValue(item, 100);

            statsType.GetMethod("UpdateByConsumable").Invoke(stats, new[] { item });

            Assert.That(statsType.GetProperty("Hunger").GetValue(stats), Is.EqualTo(100f));
            Assert.That(statsType.GetProperty("Mood").GetValue(stats), Is.EqualTo(0f));
            Assert.That(statsType.GetProperty("Fatigue").GetValue(stats), Is.EqualTo(100f));
            Assert.That(statsType.GetProperty("Cleanliness").GetValue(stats), Is.EqualTo(100f));
        }

        [Test]
        public void HangmanWordMatchesKeyboardUnderTurkishCulture()
        {
            var culture = CultureInfo.CurrentCulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
                var type = RuntimeType("Hangman.WordController");
                object words = Activator.CreateInstance(type);
                type.GetField("words", PrivateInstance).SetValue(words, new[] { "fish" });
                type.GetMethod("SetRandomWord").Invoke(words, null);

                Assert.That(type.GetProperty("CurrentWord").GetValue(words), Is.EqualTo("FISH"));
                Assert.That(type.GetMethod("LetterInWord").Invoke(words, new object[] { 'i' }), Is.EqualTo(true));
            }
            finally
            {
                CultureInfo.CurrentCulture = culture;
            }
        }

        [Test]
        public void ColoringSnapshotKeepsExactlyThePixelsPresentAtCapture()
        {
            var mapType = RuntimeType("PixelColoring.MapData");
            var pixelType = RuntimeType("PixelColoring.Pixel");
            object map = Activator.CreateInstance(mapType);
            var pixelsProperty = mapType.GetProperty("Pixels");
            var groups = (IDictionary)Activator.CreateInstance(pixelsProperty.PropertyType);
            var pixels = (IList)Activator.CreateInstance(pixelsProperty.PropertyType.GetGenericArguments()[1]);
            var color = new Color32(45, 59, 90, 255);
            object pixel = Activator.CreateInstance(pixelType, new Vector2Int(0, 0), false);
            pixels.Add(pixel);
            groups.Add(color, pixels);
            pixelsProperty.SetValue(map, groups);

            object snapshot = mapType.GetMethod("CreateSaveSnapshot", PrivateInstance).Invoke(map, null);
            pixelType.GetProperty("Colored").SetValue(pixel, true);
            pixels.Add(Activator.CreateInstance(pixelType, new Vector2Int(1, 0), true));
            var savedPixels = (IList)((IDictionary)pixelsProperty.GetValue(snapshot))[color];

            Assert.That(savedPixels, Has.Count.EqualTo(1));
            Assert.That(pixelType.GetProperty("Colored").GetValue(savedPixels[0]), Is.EqualTo(false));
            Assert.That(mapType.GetProperty("Id").GetValue(snapshot), Is.EqualTo(mapType.GetProperty("Id").GetValue(map)));
        }

        [Test]
        public void FlushContinuesAfterAPreviousFailure()
        {
            var gameObject = new GameObject("Coloring save test");
            gameObject.SetActive(false);
            try
            {
                var type = RuntimeType("PixelColoring.PixelColoringSaveManager");
                var manager = gameObject.AddComponent(type);
                type.GetField("pending", PrivateInstance).SetValue(manager, Task.FromException(new IOException("Test failure")));

                var retry = (Task)type.GetMethod("Flush").Invoke(manager, null);

                Assert.That(retry.Status, Is.EqualTo(TaskStatus.RanToCompletion));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
            }
        }
    }
}
