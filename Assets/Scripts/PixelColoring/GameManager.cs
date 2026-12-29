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
        public Animator fullscreenTransition;
        public AppearAnimController fullscreenTransitionController;
        public GameObject menuUI;
        public GameObject gameplayUI;
        public PaletteController paletteUI;
        [SerializeField] TMP_FontAsset workshopFont;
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
        RectTransform galleryFurniture;
        bool busy;

        new void Awake()
        {
            base.Awake();
            menuUI.SetActive(false);
            gameplayUI.SetActive(false);
            fullscreenTransition.gameObject.SetActive(false);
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
            Panel(pages, "Paper", 135, 136, 1330, 740);
            board = Group(root, "Painting tools");
            WorkshopBoard.Install(this, board);
            Button(board, T("gallery"), 1215, 770, 190, 95, () => Leave(false), "cream", "gallery");
            Button(board, T("quit"), 1408, 770, 155, 95, () => Leave(true), "brown", "quit");
            Button(pages, T("quit"), 1300, 772, 258, 90, () => Leave(true), "brown", "quit");

            var decor = Group(root, "Foreground");
            galleryFurniture = Group(decor, "Gallery furniture");
            Art(galleryFurniture, "Left", 0, 285, 158, 490);
            Art(galleryFurniture, "Right", 1422, 382, 185, 385);
            roomFurniture = Group(root, "Coloring furniture");
            roomFurniture.SetSiblingIndex(board.GetSiblingIndex());
            Art(roomFurniture, "ColorLeft", 0, 513, 190, 387);
            Art(roomFurniture, "ColorRight", 1356, 396, 244, 504);
            roomFurniture.gameObject.SetActive(false);
            left = Plant(decor, leftPlant, 142, 378);
            right = Plant(decor, rightPlant, 96, 253);
            lamp = Art(decor, "Lamp", 1490, 0, 106, 250);
            mascot = Art(decor, "gallery", 185, -2, 265, 172);
            Panel(decor, "Title plaque", 510, 15, 565, 123);
            title = Label(decor, "", 534, 18, 517, 110, 66);
            board.gameObject.SetActive(false);
            CreateLoadingScreen(root);
            menus = WorkshopMenus.Install(this, pages);
            menus.ShowGallery();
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
            image.raycastTarget = key == "Left" || key == "Right" || key == "ColorLeft" || key == "ColorRight";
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
            title.text = T(key);
            mascot.sprite = Resources.Load<Sprite>("Workshop/" + key);
            bool coloring = key == "coloring";
            roomFurniture.gameObject.SetActive(coloring);
            galleryFurniture.gameObject.SetActive(!coloring);
        }

        void CreateLoadingScreen(RectTransform root)
        {
            var cover = Group(root, "Workshop loading");
            Wall(cover, 0, 0, 1600, 900);
            Panel(cover, "Loading plaque", 485, 405, 630, 156);
            Art(cover, "coloring", 650, 200, 300, 225);
            Label(cover, T("loading"), 510, 420, 580, 116, 52);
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

        public async void StartGame(MapData selectedMap)
        {
            if (busy) return;
            busy = true;
            controls.interactable = false;
            controls.blocksRaycasts = false;
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(null);
            loading.gameObject.SetActive(true);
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
                menus.ShowGallery();
            }
            finally
            {
                if (this)
                {
                    pixelArt.isLoading = false;
                    loading.alpha = 0;
                    loading.gameObject.SetActive(false);
                    controls.interactable = true;
                    controls.blocksRaycasts = true;
                    busy = false;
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
            busy = true;
            gameState = GameState.Menu;
            CursorController.ResetPencil();
            await PixelColoringSaveManager.Instance.Flush();
            if (!this) return;
            if (quit) AsyncLoader.Instance.LoadLevel("MainScene");
            else
            {
                ShowMenu();
                menus.ShowGallery();
                busy = false;
            }
        }
    }
}
