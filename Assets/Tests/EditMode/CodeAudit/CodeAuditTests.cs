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
            mapType.GetProperty("MapName").SetValue(map, "Test picture");
            mapType.GetProperty("Width").SetValue(map, 1);
            mapType.GetProperty("Height").SetValue(map, 1);
            mapType.GetProperty("CellSize").SetValue(map, 8);
            mapType.GetProperty("Completed").SetValue(map, true);
            pixels.Add(pixel);
            groups.Add(color, pixels);
            pixelsProperty.SetValue(map, groups);

            object snapshot = mapType.GetMethod("CreateSnapshot", PrivateInstance).Invoke(map, null);
            pixelType.GetProperty("Colored").SetValue(pixel, true);
            pixels.Add(Activator.CreateInstance(pixelType, new Vector2Int(1, 0), true));
            mapType.GetProperty("Completed").SetValue(map, false);
            var savedPixels = (IList)((IDictionary)pixelsProperty.GetValue(snapshot))[color];

            Assert.That(savedPixels, Has.Count.EqualTo(1));
            Assert.That(pixelType.GetProperty("Colored").GetValue(savedPixels[0]), Is.EqualTo(false));
            Assert.That(mapType.GetProperty("Id").GetValue(snapshot), Is.EqualTo(mapType.GetProperty("Id").GetValue(map)));
            Assert.That(mapType.GetProperty("MapName").GetValue(snapshot), Is.EqualTo("Test picture"));
            Assert.That(mapType.GetProperty("Width").GetValue(snapshot), Is.EqualTo(1));
            Assert.That(mapType.GetProperty("Height").GetValue(snapshot), Is.EqualTo(1));
            Assert.That(mapType.GetProperty("CellSize").GetValue(snapshot), Is.EqualTo(8));
            Assert.That(mapType.GetProperty("Completed").GetValue(snapshot), Is.EqualTo(true));
        }

        [TestCase("Kitchen", -1, "Kitchen")]
        [TestCase("Kitchen", 1, "Bedroom")]
        [TestCase("Bedroom", -1, "Kitchen")]
        [TestCase("Bedroom", 1, "GamingRoom")]
        [TestCase("GamingRoom", 1, "GamingRoom")]
        public void AdjacentRoomFollowsConfiguredOrderAndStopsAtTheEnds(string current, int direction, string expected)
        {
            var cameraObject = new GameObject("Camera test");
            try
            {
                var roomType = RuntimeType("MainGame.Room");
                var cameraType = RuntimeType("MainGame.CameraController");
                var camera = cameraObject.AddComponent(cameraType);
                var rooms = (IDictionary)cameraType.GetField("rooms").GetValue(camera);
                foreach (string room in new[] { "Kitchen", "Bedroom", "GamingRoom" })
                    rooms.Add(Enum.Parse(roomType, room), cameraObject.transform);

                var arguments = new object[] { Enum.Parse(roomType, current), direction };
                object destination = cameraType.GetMethod("GetAdjacentRoom", PrivateInstance).Invoke(camera, arguments);

                Assert.That(destination, Is.EqualTo(Enum.Parse(roomType, expected)));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(cameraObject);
            }
        }

        [TestCase("idle", 1.65f)]
        [TestCase("obstacle0", .9f)]
        [TestCase("obstacle9", 1.05f)]
        [TestCase("bird0", 1f)]
        public void FoxRunnerSpriteRetainsItsScaleAndBottomCenterPivot(string key, float width)
        {
            var type = RuntimeType("FoxRunner.OrchardSprites");
            var load = type.GetMethod("Load", BindingFlags.Static | BindingFlags.NonPublic);
            var sprite = (Sprite)load.Invoke(null, new object[] { key, width });
            try
            {
                Assert.That(sprite.rect.width / sprite.pixelsPerUnit, Is.EqualTo(width).Within(.0001f));
                Assert.That(sprite.pivot.x, Is.EqualTo(sprite.rect.width / 2f));
                Assert.That(sprite.pivot.y, Is.Zero);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(sprite);
            }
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
