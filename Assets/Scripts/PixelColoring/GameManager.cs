using System.Threading.Tasks;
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

        [SerializeField] WorkshopMenus menus;
        [SerializeField] Button galleryButton;
        [SerializeField] Button boardExitButton;
        [SerializeField] Button pagesExitButton;
        [SerializeField] RectTransform board;
        [SerializeField] RectTransform pages;
        [SerializeField] RectTransform left;
        [SerializeField] RectTransform right;
        [SerializeField] Image lamp;
        [SerializeField] Image mascot;
        [SerializeField] TMP_Text title;
        [SerializeField] CanvasGroup loading;
        [SerializeField] CanvasGroup controls;
        [SerializeField] RectTransform roomFurniture;
        [SerializeField] Image titleLeft;
        [SerializeField] Image titleRight;
        [SerializeField] TMP_Text loadingText;
        bool busy;

        new void Awake()
        {
            base.Awake();
            paletteUI.gameObject.SetActive(false);
        }

        void Start()
        {
            WorkshopUI.Font = workshopFont;
            WorkshopUI.SetButtonText(galleryButton, T("gallery"));
            WorkshopUI.SetButtonText(boardExitButton, T("quit"));
            WorkshopUI.SetButtonText(pagesExitButton, T("quit"));
            galleryButton.onClick.AddListener(ReturnToGallery);
            boardExitButton.onClick.AddListener(() => Leave(true));
            pagesExitButton.onClick.AddListener(() => Leave(true));
            ReturnToGallery();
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
                    var copy = selectedMap.CreateSnapshot();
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
