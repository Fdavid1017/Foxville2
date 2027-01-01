using System.Threading.Tasks;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static PixelColoring.WorkshopUI;

namespace PixelColoring
{
    public enum GameState { Menu, Game }

    public class GameManager : SingletonBehaviour<GameManager>
    {
        public GameState gameState = GameState.Menu;
        public PaletteController paletteUI;
        [SerializeField] TMP_FontAsset workshopFont;
        [SerializeField] string[] baseMapNames =
        {
            "4918b6b6-e617-449d-9575-a2ca24cd19ce",
            "795f77ad-3108-4f1c-9a60-2b508dd55b65",
            "cda947d8-a179-4aa1-9bda-060ebc009d46",
            "9ceee083-1028-4c72-b5b2-b24ab465be85"
        };
        public string[] BaseMapNames => baseMapNames;
        [SerializeField] Sprite ivy;
        [SerializeField] Vector2 leftPlant = new(0, -8);
        [SerializeField] Vector2 rightPlant = new(1390, -16);

        WorkshopMenus menus;
        RectTransform board;
        RectTransform pages;
        RectTransform left;
        RectTransform right;
        Image lamp;
        Image mascot;
        TMP_Text title;
        CanvasGroup loading;
        CanvasGroup controls;
        RectTransform roomFurniture;
        Image titleLeft;
        Image titleRight;
        TMP_Text loadingText;
        bool busy;

        new void Awake()
        {
            base.Awake();
            paletteUI.gameObject.SetActive(false);
        }

        void Start()
        {
            WorkshopUI.Font = workshopFont;
            var canvas = new GameObject("Workshop", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var overlay = canvas.GetComponent<Canvas>();
            overlay.renderMode = RenderMode.ScreenSpaceOverlay;
            overlay.sortingOrder = 3;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            controls = canvas.AddComponent<CanvasGroup>();
            var root = Group(canvas.transform, "Workshop frame");
            root.anchorMin = root.anchorMax = root.pivot = Vector2.one * .5f;
            root.anchoredPosition = Vector2.zero;

            Wall(root, 0, 0, 1600, 160);
            Wall(root, 0, 160, 150, 605);
            Wall(root, 1450, 160, 150, 605);
            Wall(root, 0, 765, 1600, 135);
            pages = Group(root, "Pages");
            var gallery = Art(pages, "GalleryRoom", 0, 0, 1600, 900);
            gallery.preserveAspect = false;
            SceneVignette.Add(gallery.rectTransform, new Color(.18f, .08f, .04f, .30f));
            Panel(pages, "Oak frame", 130, 131, 1340, 751, "brown");
            Panel(pages, "Paper", 150, 151, 1300, 711);
            var trim = Panel(pages, "Inner trim", 163, 165, 1274, 578, "cream");
            trim.pixelsPerUnitMultiplier = 2.4f;
            board = Group(root, "Painting tools");
            var frame = Panel(board, "Canvas frame", 116, 121, 1368, 683, "brown");
            frame.fillCenter = false;
            frame.pixelsPerUnitMultiplier = .82f;
            WorkshopBoard.Install(this, board);
            GalleryButton(board, 1215, ReturnToGallery, WorkshopBoard.FooterY);
            Button(board, T("quit"), 1408, WorkshopBoard.FooterY, 155, FooterHeight, () => Leave(true), "brown", "quit");
            Button(pages, T("quit"), 1280, FooterY, 276, FooterHeight, () => Leave(true), "brown", "quit");

            var decor = Group(root, "Foreground");
            roomFurniture = Group(board, "Coloring furniture");
            roomFurniture.SetSiblingIndex(1);
            Art(roomFurniture, "ColorLeft", 0, 513, 190, 387);
            Art(roomFurniture, "ColorRight", 1356, 396, 244, 504);
            roomFurniture.gameObject.SetActive(false);
            left = Plant(decor, leftPlant, 105, 271);
            right = Plant(decor, rightPlant, 68, 173);
            lamp = Art(decor, "Lamp", 1488, -8, 88, 198);
            lamp.rectTransform.pivot = new Vector2(.5f, 1);
            lamp.rectTransform.anchoredPosition += Vector2.right * 44;
            mascot = Art(decor, "gallery", 185, -2, 265, 172);
            Panel(decor, "Title plaque", 510, 15, 565, 123);
            titleLeft = Icon(decor, "paw", 550, 52, 48);
            titleRight = Icon(decor, "paw", 987, 52, 48);
            title = Label(decor, "", 605, 18, 375, 110, 76);
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.overflowMode = TextOverflowModes.Ellipsis;
            board.gameObject.SetActive(false);
            CreateLoadingScreen(root);
            menus = WorkshopMenus.Install(this, pages);
            ReturnToGallery();
        }

        static void Wall(Transform parent, float x, float y, float w, float h)
        {
            var rect = Group(parent, "Walnut");
            Place(rect, x, y, w, h);
            var image = rect.gameObject.AddComponent<RawImage>();
            image.texture = Resources.Load<Texture2D>("Workshop/Wall");
            image.uvRect = new Rect(x/1600, 1-(y+h)/900, w/1600, h/900);
            image.raycastTarget = false;
        }

        static Image Art(Transform parent, string key, float x, float y, float w, float h)
        {
            var rect = Group(parent, key);
            Place(rect, x, y, w, h);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = Resources.Load<Sprite>("Workshop/" + key);
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        RectTransform Plant(Transform parent, Vector2 position, float w, float h)
        {
            var plant = Art(parent, "Ivy", position.x, position.y, w, h);
            if (ivy) plant.sprite = ivy;
            var rect = plant.rectTransform;
            rect.pivot = new Vector2(.5f,1);
            rect.anchoredPosition += Vector2.right * w * .5f;
            return rect;
        }

        void Update()
        {
            float t = Time.unscaledTime;
            Sway(left, t);
            Sway(right, t + 3);
            float light = .76f + .24f * Mathf.PerlinNoise(t * 6, 2) + .035f * Mathf.Sin(t * 21);
            float angle = 2.2f * Mathf.Sin(t * 1.65f) + .6f * Mathf.Sin(t * 2.8f);
            lamp.rectTransform.localRotation = Quaternion.Euler(0, 0, angle);
            lamp.color = new Color(1, light, light * light);
        }

        static void Sway(RectTransform plant, float time)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(plant, Input.mousePosition, null, out var p);
            float push = Mathf.Clamp01(1 - Vector2.Distance(p, plant.rect.center) / 205) * Mathf.Clamp(p.x / 40, -1, 1);
            float angle = 2 * Mathf.Sin(time * 1.5f) + .6f * Mathf.Sin(time * 3.1f) - push * 10;
            plant.localRotation = Quaternion.Lerp(plant.localRotation, Quaternion.Euler(0, 0, angle), Time.unscaledDeltaTime * 6);
        }

        public void SetTitle(string key)
        {
            string icon = key switch
            {
                "generator" => "gear",
                "completed" => "star",
                "coloring" => "brush",
                _ => "paw"
            };
            titleLeft.sprite = titleRight.sprite = Resources.Load<Sprite>("Workshop/icon-" + icon);
            title.text = key == "coloring" ? PixelArtController.Instance.MapData.MapName : T(key).ToUpperInvariant();
            title.fontSizeMax = key == "completed" ? 51 : 76;
            mascot.sprite = Resources.Load<Sprite>("Workshop/" + key);
            bool coloring = key == "coloring";
            titleRight.rectTransform.localScale = new Vector3(coloring ? -1 : 1, 1, 1);
            roomFurniture.gameObject.SetActive(coloring);
            right.gameObject.SetActive(!coloring);
            left.sizeDelta = coloring ? new Vector2(158, 418) : new Vector2(105, 271);
        }

        void CreateLoadingScreen(RectTransform root)
        {
            var cover = Group(root, "Workshop loading");
            Wall(cover, 0, 0, 1600, 900);
            Panel(cover, "Loading plaque", 485, 405, 630, 156);
            Art(cover, "coloring", 650, 200, 300, 225);
            loadingText = Label(cover, T("loading"), 510, 420, 580, 116, 52);
            loading = cover.gameObject.AddComponent<CanvasGroup>();
            loading.alpha = 0;
            cover.gameObject.SetActive(false);
        }

        async Awaitable FadeLoading(float target)
        {
            while (loading && loading.alpha != target)
            {
                loading.alpha = Mathf.MoveTowards(loading.alpha, target, 6 * Time.unscaledDeltaTime);
                await Awaitable.NextFrameAsync();
            }
        }

        void BeginLoading(string key)
        {
            loadingText.text = T(key);
            busy = true;
            controls.interactable = false;
            controls.blocksRaycasts = false;
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
            loading.gameObject.SetActive(true);
        }

        void EndLoading()
        {
            loading.alpha = 0;
            loading.gameObject.SetActive(false);
            controls.interactable = true;
            controls.blocksRaycasts = true;
            busy = false;
        }

        public async void StartGame(MapData selectedMap)
        {
            if (busy) return;
            BeginLoading("loading");
            var pixelArt = PixelArtController.Instance;
            try
            {
                await FadeLoading(1);
                int cellSize = pixelArt.upscaledCellSize;
                var prepared = await Task.Run(() =>
                {
                    var copy = JsonConvert.DeserializeObject<MapData>(JsonConvert.SerializeObject(selectedMap));
                    copy.CellSize = cellSize;
                    return (Map: copy, Pixels: copy.ReconstructPixels());
                });
                if (!this) return;
                prepared.Map.PixelatedImage = prepared.Map.CreateTexture(prepared.Pixels);
                await pixelArt.SetupImage(prepared.Map);
                pages.gameObject.SetActive(false);
                board.gameObject.SetActive(true);
                paletteUI.transform.SetParent(board, false);
                paletteUI.gameObject.SetActive(true);
                foreach (Transform child in paletteUI.transform) child.gameObject.SetActive(false);
                paletteUI.Setup(prepared.Map);
                SetTitle("coloring");
                await FadeLoading(0);
                if (this) gameState = GameState.Game;
            }
            catch (System.Exception exception)
            {
                if (!this) return;
                Debug.LogException(exception);
                ShowMenu();
                await menus.ShowGallery();
            }
            finally
            {
                if (this)
                {
                    pixelArt.isLoading = false;
                    EndLoading();
                }
            }
        }

        void ShowMenu()
        {
            gameState = GameState.Menu;
            board.gameObject.SetActive(false);
            pages.gameObject.SetActive(true);
        }

        public void Complete(MapData map)
        {
            ShowMenu();
            if (map.PixelatedImage) Destroy(map.PixelatedImage);
            map.PixelatedImage = map.ReconstructTexture();
            menus.ShowCompleted(map);
        }

        public void ReturnToGallery() => Leave(false);

        async void Leave(bool quit)
        {
            if (busy) return;
            BeginLoading("loading_gallery");
            gameState = GameState.Menu;
            PawCursor.ResetPencil();
            try
            {
                if (!quit) await FadeLoading(1);
                await PixelColoringSaveManager.Instance.Flush();
                if (!this) return;
                if (quit)
                {
                    AsyncLoader.Instance.LoadLevel(SceneNames.MainScene);
                    return;
                }
                ShowMenu();
                await menus.ShowGallery();
                if (!this) return;
                await FadeLoading(0);
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception);
                if (board && board.gameObject.activeSelf) gameState = GameState.Game;
                quit = false;
            }
            finally
            {
                if (this && !quit) EndLoading();
            }
        }
    }
}
