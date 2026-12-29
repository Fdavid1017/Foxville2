using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;
using SFB;
using UnityEngine;
using UnityEngine.UI;

namespace PixelColoring
{
    public class WorkshopMenus : MonoBehaviour
    {
        GameManager manager;
        RectTransform root;
        GameObject page;
        Texture2D source;
        string sourceName;
        int pageIndex;
        int colors = 16;
        int blockSize = 8;
        readonly List<MapData> maps = new();
        readonly List<MapData> variants = new();
        int selected;
        bool dirty;
        bool generatorVisible;
        float regenerateAt;

        public static WorkshopMenus Install(GameManager manager, RectTransform root)
        {
            var menus = manager.gameObject.AddComponent<WorkshopMenus>();
            menus.manager = manager;
            menus.root = root;
            return menus;
        }

        void Clear(string title)
        {
            if (page != null) { page.SetActive(false); Destroy(page); }
            page = new GameObject("Workshop menu", typeof(RectTransform));
            page.transform.SetParent(root, false);
            WorkshopUI.Place((RectTransform)page.transform, 0, 0, 1600, 900);
            manager.SetTitle(title);
        }

        static List<MapData> ReadMaps(string directory, string baseDirectory, string[] defaults)
        {
            var paths = Directory.Exists(directory)
                ? Directory.GetFiles(directory, "*." + MapData.MapExtension).OrderByDescending(File.GetLastWriteTimeUtc).ToList()
                : new List<string>();
            var existing = new HashSet<string>(paths.Select(Path.GetFileNameWithoutExtension));
            paths.AddRange(defaults.Where(name => !existing.Contains(name))
                .Select(name => Path.Combine(baseDirectory, name + ".json")));
            var result = new List<MapData>();
            foreach (string path in paths)
            {
                if (!File.Exists(path)) continue;
                try
                {
                    var map = JsonConvert.DeserializeObject<MapData>(File.ReadAllText(path));
                    if (map?.Pixels != null && map.Width > 0 && map.Height > 0) result.Add(map);
                }
                catch (System.Exception exception) { Debug.LogWarning(exception.Message); }
            }
            return result;
        }

        public async Task ShowGallery()
        {
            generatorVisible = false;
            var legacy = FindFirstObjectByType<MapLoadController>(FindObjectsInactive.Include);
            var defaults = legacy?.baseMapNames ?? System.Array.Empty<string>();
            string directory = MapData.MapsBaseLocation;
            string baseDirectory = Path.Combine(Application.streamingAssetsPath, "PixelColoringMaps");
            var loaded = await Task.Run(() => ReadMaps(directory, baseDirectory, defaults));
            if (!this) return;
            foreach (var map in maps) if (map.PixelatedImage) Destroy(map.PixelatedImage);
            maps.Clear();
            maps.AddRange(loaded);
            DrawGallery();
        }

        void DrawGallery()
        {
            Clear("gallery");
            int pages = Mathf.Max(1, Mathf.CeilToInt(maps.Count / 8f));
            pageIndex = Mathf.Clamp(pageIndex, 0, pages - 1);
            for (int i = 0; i < 8; i++)
            {
                int index = pageIndex * 8 + i;
                if (index >= maps.Count) break;
                MapData map = maps[index];
                if (!map.PixelatedImage)
                {
                    var preview = new Texture2D(map.Width, map.Height, TextureFormat.RGBA32, false);
                    preview.filterMode = FilterMode.Point;
                    preview.SetPixels32(map.FlatPixels());
                    preview.Apply();
                    map.PixelatedImage = preview;
                }
                int x = 232 + i % 4 * 288;
                int y = 193 + i / 4 * 272;
                var card = WorkshopUI.Panel(page.transform, "Artwork", x, y, 262, 245, map.Completed ? "gold" : "cream");
                Picture(card.transform, map.PixelatedImage, 12, 12, 238, map.Completed ? 172 : 135);
                card.raycastTarget = true;
                var button = card.gameObject.AddComponent<Button>();
                button.targetGraphic = card;
                button.onClick.AddListener(() => {
                    if (map.Completed) ShowCompleted(map);
                    else StartMap(map);
                });
                int total = map.Pixels.Values.Sum(group => group.Count);
                float progress = map.GetAllColoredPixel().Count / (float)Mathf.Max(1, total);
                if (map.Completed)
                {
                    WorkshopUI.Icon(card.transform, "star", 40, 184, 42);
                    WorkshopUI.Label(card.transform, "100%", 85, 180, 130, 50, 42);
                }
                else
                {
                    WorkshopUI.Label(card.transform, Mathf.RoundToInt(progress * 100) + "%", 20, 144, 222, 36, 34);
                    var track = WorkshopUI.Panel(card.transform, "Progress", 28, 180, 206, 12, "meter");
                    var fill = WorkshopUI.Group(track.transform, "Fill");
                    WorkshopUI.Place(fill, 4, 3, 198 * progress, 6);
                    var bar = fill.gameObject.AddComponent<Image>();
                    bar.color = new Color32(92, 146, 57, 255);
                    bar.raycastTarget = false;
                    var resume = WorkshopUI.Panel(card.transform, "Continue", 38, 196, 186, 40, "actionBrown");
                    resume.pixelsPerUnitMultiplier = 2;
                    WorkshopUI.Label(resume.transform, WorkshopUI.T("continue"), 6, 0, 174, 40, 30, true);
                }
            }
            if (maps.Count == 0) WorkshopUI.Label(page.transform, WorkshopUI.T("empty_gallery"), 350, 370, 900, 100, 30);
            WorkshopUI.Button(page.transform, WorkshopUI.T("own_image"), 46, WorkshopUI.FooterY, 270, WorkshopUI.FooterHeight, ShowGenerator, "cream", "image");
            var pager = WorkshopUI.Panel(page.transform, "Pager", 655, 775, 290, 62, "actionCream");
            WorkshopUI.Button(pager.transform, "", -4, -5, 72, 72, () => { pageIndex--; DrawGallery(); }, "gold", "previous")
                .interactable = pageIndex > 0;
            WorkshopUI.Label(pager.transform, (pageIndex + 1) + " / " + pages, 68, 0, 154, 62, 42);
            WorkshopUI.Button(pager.transform, "", 222, -5, 72, 72, () => { pageIndex++; DrawGallery(); }, "gold", "next")
                .interactable = pageIndex + 1 < pages;
        }

        RawImage Picture(Transform parent, Texture texture, float x, float y, float w, float h)
        {
            var frame = new GameObject("Image frame", typeof(RectTransform));
            frame.transform.SetParent(parent, false);
            WorkshopUI.Place((RectTransform)frame.transform, x, y, w, h);
            var go = new GameObject("Image", typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(frame.transform, false);
            var image = go.GetComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            var fit = go.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            fit.aspectRatio = texture != null ? texture.width / (float)texture.height : 1;
            return image;
        }

        void ShowGenerator()
        {
            generatorVisible = true;
            Clear("generator");
            WorkshopUI.Panel(page.transform, "Settings", 178, 182, 475, 550);
            if (source != null) Picture(page.transform, source, 199, 205, 432, 244);
            WorkshopUI.Button(page.transform, WorkshopUI.T("select_image"), 202, 464, 427, 78, SelectImage, "cream", "image");
            Setting(0, "colors", colors.ToString(), 574);
            Setting(1, "pixel_size", blockSize + " px", 649);
            for (int i = 0; i < 4; i++)
            {
                int index = i;
                int x = 666 + i % 2 * 379;
                int y = 185 + i / 2 * 270;
                var panel = WorkshopUI.Panel(page.transform, "Variant", x, y, 369, 258, i < variants.Count && selected == i ? "green" : "cream");
                if (i < variants.Count)
                    Picture(panel.transform, variants[i].PixelatedImage, 12, 12, 345, 234);
                panel.raycastTarget = true;
                var button = panel.gameObject.AddComponent<Button>();
                button.targetGraphic = panel;
                button.onClick.AddListener(() => { if (index < variants.Count) { selected = index; ShowGenerator(); } });
            }
            WorkshopUI.GalleryButton(page.transform, 160, manager.ReturnToGallery);
            WorkshopUI.Button(page.transform, WorkshopUI.T("start"), 595, WorkshopUI.FooterY, 410, WorkshopUI.FooterHeight, StartSelected, "green", "play").interactable = !dirty && selected < variants.Count;
        }

        void Setting(int index, string key, string value, float y)
        {
            WorkshopUI.Label(page.transform, WorkshopUI.T(key), 198, y, 195, 59, 36);
            WorkshopUI.Panel(page.transform, key, 391, y, 234, 59, "actionCream");
            WorkshopUI.Button(page.transform, "", 390, y, 55, 59, () => Change(index, -1), "gold", "previous", .67f);
            WorkshopUI.Label(page.transform, value, 446, y, 124, 59, 35);
            WorkshopUI.Button(page.transform, "", 570, y, 55, 59, () => Change(index, 1), "gold", "next", .67f);
        }

        void SelectImage()
        {
            var paths = StandaloneFileBrowser.OpenFilePanel(WorkshopUI.T("select_image"), "", new[] {
                new ExtensionFilter(WorkshopUI.T("images"), "png", "jpg", "jpeg") }, false);
            if (paths.Length == 0 || string.IsNullOrEmpty(paths[0])) return;
            var loaded = Texture2dHelper.LoadToTexture2d(paths[0]);
            if (loaded == null) return;
            if (source != null) Destroy(source);
            source = loaded;
            sourceName = Path.GetFileNameWithoutExtension(paths[0]);
            if (source.width > 1000 || source.height > 1000)
                TextureScaler.ScaleKeepAspect(source, 1000, 1000);
            dirty = false;
            Generate();
            ShowGenerator();
        }

        void Change(int setting, int delta)
        {
            if (setting == 0) colors = Mathf.Clamp(colors + delta, 2, 50);
            else blockSize = Mathf.Clamp(blockSize + delta, 5, 50);
            dirty = true;
            regenerateAt = Time.unscaledTime + 0.6f;
            ShowGenerator();
        }

        void Update()
        {
            if (!generatorVisible || !dirty || Time.unscaledTime < regenerateAt) return;
            dirty = false;
            Generate();
            if (page != null && page.activeSelf && generatorVisible) ShowGenerator();
        }

        void Generate()
        {
            foreach (var map in variants) if (map.PixelatedImage != null) Destroy(map.PixelatedImage);
            variants.Clear();
            if (source == null) return;
            foreach (QuantizationType type in new[] { QuantizationType.Simple, QuantizationType.KMeans, QuantizationType.Octree, QuantizationType.MedianCut })
            {
                var result = Pixelate.Convert(source, Mathf.Max(1, source.width / blockSize),
                    Mathf.Max(1, source.height / blockSize), type, colors);
                variants.Add(new MapData { MapName = sourceName, CellSize = blockSize,
                    Width = Mathf.Max(1, source.width / blockSize), Height = Mathf.Max(1, source.height / blockSize),
                    PixelatedImage = result.pixelatedImage, Pixels = result.palette });
            }
        }

        void StartSelected()
        {
            if (dirty || selected >= variants.Count) return;
            StartMap(variants[selected]);
        }

        void StartMap(MapData original)
        {
            manager.StartGame(original);
        }

        void OnDestroy()
        {
            if (source != null) Destroy(source);
            foreach (var map in variants) if (map.PixelatedImage != null) Destroy(map.PixelatedImage);
            foreach (var map in maps) if (map.PixelatedImage != null) Destroy(map.PixelatedImage);
        }

        public void ShowCompleted(MapData map)
        {
            generatorVisible = false;
            Clear("completed");
            if (map.PixelatedImage == null || map.PixelatedImage.width != map.Width * map.CellSize)
            {
                if (map.PixelatedImage) Destroy(map.PixelatedImage);
                map.PixelatedImage = map.ReconstructTexture();
            }
            Picture(page.transform, map.PixelatedImage, 340, 185, 920, 550);
            WorkshopUI.Button(page.transform, WorkshopUI.T("export"), 142, WorkshopUI.FooterY, 270, WorkshopUI.FooterHeight, () => {
                string path = StandaloneFileBrowser.SaveFilePanel(WorkshopUI.T("export"), "", map.MapName + "_pixelart", "png");
                if (!string.IsNullOrEmpty(path)) Texture2dHelper.ExportTextureAsPng(map.PixelatedImage, path);
            }, "green", "export");
            WorkshopUI.GalleryButton(page.transform, 442, manager.ReturnToGallery);
        }
    }
}
