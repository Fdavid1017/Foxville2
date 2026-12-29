using System.Collections.Generic;
using System.IO;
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

        void ReadMaps()
        {
            foreach (var map in maps) if (map.PixelatedImage != null) Destroy(map.PixelatedImage);
            maps.Clear();
            var paths = new List<string>();
            if (Directory.Exists(MapData.MapsBaseLocation))
                paths.AddRange(Directory.GetFiles(MapData.MapsBaseLocation, "*." + MapData.MapExtension)
                    .OrderByDescending(File.GetLastWriteTimeUtc));
            var existing = new HashSet<string>();
            foreach (string path in paths)
            {
                AddMap(path);
                existing.Add(Path.GetFileNameWithoutExtension(path));
            }
            var legacy = FindFirstObjectByType<MapLoadController>(FindObjectsInactive.Include);
            if (legacy == null || legacy.baseMapNames == null) return;
            foreach (string name in legacy.baseMapNames)
                if (!existing.Contains(name))
                    AddMap(Path.Combine(Application.streamingAssetsPath, "PixelColoringMaps", name + ".json"));
        }

        void AddMap(string path)
        {
            if (!File.Exists(path)) return;
            try
            {
                var map = JsonConvert.DeserializeObject<MapData>(File.ReadAllText(path));
                if (map?.Pixels == null) return;
                map.PixelatedImage = map.ReconstructTexture();
                maps.Add(map);
            }
            catch (System.Exception exception) { Debug.LogWarning(exception.Message); }
        }

        public void ShowGallery()
        {
            generatorVisible = false;
            if (dirty) Generate();
            dirty = false;
            ReadMaps();
            DrawGallery();
        }

        void DrawGallery()
        {
            Clear("gallery");
            int pages = Mathf.Max(1, Mathf.CeilToInt(maps.Count / 6f));
            pageIndex = Mathf.Clamp(pageIndex, 0, pages - 1);
            for (int i = 0; i < 6; i++)
            {
                int index = pageIndex * 6 + i;
                if (index >= maps.Count) break;
                MapData map = maps[index];
                int x = 170 + (i % 3) * 425;
                int y = 185 + (i / 3) * 272;
                var card = WorkshopUI.Panel(page.transform, "Artwork", x, y, 400, 252, map.Completed ? "gold" : "cream");
                Picture(card.transform, map.PixelatedImage, 16, 12, 368, 170);
                card.raycastTarget = true;
                var button = card.gameObject.AddComponent<Button>();
                button.targetGraphic = card;
                button.onClick.AddListener(() => {
                    if (map.Completed) ShowCompleted(map);
                    else StartMap(map);
                });
                float progress = map.GetAllColoredPixel().Count / (float)Mathf.Max(1, map.Width * map.Height);
                WorkshopUI.Label(card.transform, map.MapName, 12, 182, 376, 30, 30);
                WorkshopUI.Label(card.transform, map.Completed ? WorkshopUI.T("complete") :
                    Mathf.RoundToInt(progress * 100) + "%  ·  " + WorkshopUI.T("continue"), 12, 212, 376, 30, 26);
            }
            if (maps.Count == 0) WorkshopUI.Label(page.transform, WorkshopUI.T("empty_gallery"), 350, 370, 900, 100, 30);
            WorkshopUI.Button(page.transform, WorkshopUI.T("own_image"), 165, 772, 250, 90, ShowGenerator, "cream", "image");
            var pager = WorkshopUI.Panel(page.transform, "Pager", 562, 776, 350, 78, "actionCream");
            WorkshopUI.Button(pager.transform, "", 3, 0, 76, 78, () => { pageIndex--; DrawGallery(); }, "gold", "previous")
                .interactable = pageIndex > 0;
            WorkshopUI.Label(pager.transform, (pageIndex + 1) + " / " + pages, 80, 3, 190, 70, 42);
            WorkshopUI.Button(pager.transform, "", 271, 0, 76, 78, () => { pageIndex++; DrawGallery(); }, "gold", "next")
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
            WorkshopUI.Panel(page.transform, "Settings", 165, 185, 390, 550);
            if (source != null) Picture(page.transform, source, 185, 205, 350, 205);
            WorkshopUI.Button(page.transform, WorkshopUI.T("select_image"), 185, 420, 350, 65, SelectImage, "brown", "image");
            WorkshopUI.Label(page.transform, WorkshopUI.T("colors") + "  " + colors, 185, 495, 350, 40, 32);
            WorkshopUI.Button(page.transform, "", 185, 540, 155, 55, () => Change(0, -1), "gold", "previous");
            WorkshopUI.Button(page.transform, "", 380, 540, 155, 55, () => Change(0, 1), "gold", "next");
            WorkshopUI.Label(page.transform, WorkshopUI.T("pixel_size") + "  " + blockSize, 185, 600, 350, 40, 32);
            WorkshopUI.Button(page.transform, "", 185, 650, 155, 55, () => Change(1, -1), "gold", "previous");
            WorkshopUI.Button(page.transform, "", 380, 650, 155, 55, () => Change(1, 1), "gold", "next");
            for (int i = 0; i < 4; i++)
            {
                int index = i;
                int x = 575 + i % 2 * 430;
                int y = 185 + i / 2 * 270;
                var panel = WorkshopUI.Panel(page.transform, "Variant", x, y, 415, 255, i < variants.Count && selected == i ? "green" : "cream");
                if (i < variants.Count)
                    Picture(panel.transform, variants[i].PixelatedImage, 12, 12, 391, 231);
                panel.raycastTarget = true;
                var button = panel.gameObject.AddComponent<Button>();
                button.targetGraphic = panel;
                button.onClick.AddListener(() => { if (index < variants.Count) { selected = index; ShowGenerator(); } });
            }
            WorkshopUI.Button(page.transform, WorkshopUI.T("back"), 165, 772, 230, 90, ShowGallery, "cream", "back");
            WorkshopUI.Button(page.transform, WorkshopUI.T("start"), 865, 772, 400, 90, StartSelected, "green", "play").interactable = !dirty && selected < variants.Count;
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
            if (!dirty || Time.unscaledTime < regenerateAt) return;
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
            if (map.PixelatedImage == null) map.PixelatedImage = map.ReconstructTexture();
            Picture(page.transform, map.PixelatedImage, 340, 185, 920, 550);
            WorkshopUI.Button(page.transform, WorkshopUI.T("export"), 165, 772, 275, 90, () => {
                string path = StandaloneFileBrowser.SaveFilePanel(WorkshopUI.T("export"), "", map.MapName + "_pixelart", "png");
                if (!string.IsNullOrEmpty(path)) Texture2dHelper.ExportTextureAsPng(map.PixelatedImage, path);
            }, "green", "export");
            WorkshopUI.Button(page.transform, WorkshopUI.T("back"), 470, 772, 310, 90, manager.ReturnToGallery, "cream", "gallery");
        }
    }
}
