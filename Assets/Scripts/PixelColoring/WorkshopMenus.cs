using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;
using SFB;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PixelColoring
{
    public class WorkshopMenus : MonoBehaviour
    {
        [SerializeField] GameManager manager;
        [SerializeField] GameObject gallery;
        [SerializeField] GameObject generator;
        [SerializeField] GameObject completed;
        [SerializeField] RectTransform artwork;
        [SerializeField] TMP_Text emptyGallery;
        [SerializeField] TMP_Text pageNumber;
        [SerializeField] Button ownImage;
        [SerializeField] Button previousPage;
        [SerializeField] Button nextPage;
        [SerializeField] RawImage sourcePreview;
        [SerializeField] Button selectImage;
        [SerializeField] TMP_Text[] settingLabels;
        [SerializeField] TMP_Text[] settingValues;
        [SerializeField] Button[] decrease;
        [SerializeField] Button[] increase;
        [SerializeField] Button[] variantButtons;
        [SerializeField] RawImage[] variantPreviews;
        [SerializeField] Button generatorBack;
        [SerializeField] Button start;
        [SerializeField] RawImage completedPreview;
        [SerializeField] Button export;
        [SerializeField] Button completedBack;
        MapData completedMap;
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

        void Start()
        {
            WorkshopUI.SetButtonText(ownImage, WorkshopUI.T("own_image"));
            WorkshopUI.SetButtonText(selectImage, WorkshopUI.T("select_image"));
            WorkshopUI.SetButtonText(generatorBack, WorkshopUI.T("gallery"));
            WorkshopUI.SetButtonText(completedBack, WorkshopUI.T("gallery"));
            WorkshopUI.SetButtonText(start, WorkshopUI.T("start"));
            WorkshopUI.SetButtonText(export, WorkshopUI.T("export"));
            emptyGallery.text = WorkshopUI.T("empty_gallery");
            settingLabels[0].text = WorkshopUI.T("colors");
            settingLabels[1].text = WorkshopUI.T("pixel_size");

            ownImage.onClick.AddListener(ShowGenerator);
            previousPage.onClick.AddListener(() => { pageIndex--; DrawGallery(); });
            nextPage.onClick.AddListener(() => { pageIndex++; DrawGallery(); });
            selectImage.onClick.AddListener(SelectImage);
            generatorBack.onClick.AddListener(manager.ReturnToGallery);
            completedBack.onClick.AddListener(manager.ReturnToGallery);
            start.onClick.AddListener(StartSelected);
            export.onClick.AddListener(ExportCompleted);
            for (int i = 0; i < decrease.Length; i++)
            {
                int index = i;
                decrease[i].onClick.AddListener(() => Change(index, -1));
                increase[i].onClick.AddListener(() => Change(index, 1));
            }
            for (int i = 0; i < variantButtons.Length; i++)
            {
                int index = i;
                variantButtons[i].onClick.AddListener(() =>
                {
                    if (index >= variants.Count) return;
                    selected = index;
                    ShowGenerator();
                });
            }
        }

        void ShowPage(GameObject page, string key)
        {
            gallery.SetActive(page == gallery);
            generator.SetActive(page == generator);
            completed.SetActive(page == completed);
            manager.SetTitle(key);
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
            var defaults = manager.BaseMapNames ?? System.Array.Empty<string>();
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
            ShowPage(gallery, "gallery");
            foreach (Transform child in artwork)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }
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
                var card = WorkshopUI.Panel(artwork, "Artwork", x, y, 262, 245, map.Completed ? "gold" : "cream");
                Picture(card.transform, map.PixelatedImage, 12, 12, 238, 172);
                var button = UI.FeedbackButton.AddTo(card);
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
                    WorkshopUI.Label(card.transform, Mathf.RoundToInt(progress * 100) + "%", 20, 181, 222, 36, 34);
                    var track = WorkshopUI.Panel(card.transform, "Progress", 28, 221, 206, 12, "meter");
                    var fill = WorkshopUI.Group(track.transform, "Fill");
                    WorkshopUI.Place(fill, 4, 3, 198 * progress, 6);
                    var bar = fill.gameObject.AddComponent<Image>();
                    bar.color = new Color32(92, 146, 57, 255);
                    bar.raycastTarget = false;
                }
            }
            emptyGallery.gameObject.SetActive(maps.Count == 0);
            previousPage.interactable = pageIndex > 0;
            nextPage.interactable = pageIndex + 1 < pages;
            pageNumber.text = (pageIndex + 1) + " / " + pages;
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

        static void SetPicture(RawImage image, Texture texture)
        {
            image.gameObject.SetActive(texture != null);
            image.texture = texture;
            if (texture != null)
                image.GetComponent<AspectRatioFitter>().aspectRatio = texture.width / (float)texture.height;
        }

        void ShowGenerator()
        {
            generatorVisible = true;
            ShowPage(generator, "generator");
            SetPicture(sourcePreview, source);
            settingValues[0].text = colors.ToString();
            settingValues[1].text = blockSize + " px";
            for (int i = 0; i < variantButtons.Length; i++)
            {
                bool available = i < variants.Count;
                var panel = (Image)variantButtons[i].targetGraphic;
                panel.sprite = Resources.Load<Sprite>(available && selected == i ? "Workshop/green" : "Workshop/cream");
                SetPicture(variantPreviews[i], available ? variants[i].PixelatedImage : null);
                variantButtons[i].interactable = available;
            }

            start.interactable = !dirty && selected < variants.Count;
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
            if (generator.activeSelf && generatorVisible) ShowGenerator();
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
            ShowPage(completed, "completed");
            if (map.PixelatedImage == null || map.PixelatedImage.width != map.Width * map.CellSize)
            {
                if (map.PixelatedImage) Destroy(map.PixelatedImage);
                map.PixelatedImage = map.ReconstructTexture();
            }
            completedMap = map;
            SetPicture(completedPreview, map.PixelatedImage);
        }

        void ExportCompleted()
        {
            string path = StandaloneFileBrowser.SaveFilePanel(WorkshopUI.T("export"), "", completedMap.MapName + "_pixelart", "png");
            if (!string.IsNullOrEmpty(path))
                Texture2dHelper.ExportTextureAsPng(completedMap.PixelatedImage, path);
        }
    }
}
