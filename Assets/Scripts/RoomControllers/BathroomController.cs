using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Button = UnityEngine.UI.Button;
using HudButton = UnityEngine.UIElements.Button;

namespace MainGame.RoomControllers
{
    public class BathroomController : MonoBehaviour
    {
        public GameObject bathtubFront;
        [SerializeField] Vector2 bathtubCameraOffset = new(0f, 2.85f);
        [SerializeField] Vector2 bathtubSeatOffset = new(-.2f, -.47f);
        public float bathtubCameraZoomedSize = 3.7f;
        public SoapController soapController;

        Camera mainCamera;
        Vector3 ogCameraPosition;
        Transform bathingPet;
        Vector3 ogPetPosition;
        float ogCameraSize;
        bool subscribed;
        SpriteRenderer background;
        LineRenderer[] streams;
        Material waterMaterial;
        bool tapRunning;
        float waterTime;
        MedicineCabinet medicineCabinet;
        RectTransform bathOverlay, bathExitButton;
        Vector2 bathOverlaySize;
        VisualElement bathHudRoot, bathMoneyRow;
        HudButton bathHudExit;

        public bool InBathtub { get; private set; }

        void Start()
        {
            mainCamera = Camera.main;
            var backgroundTransform = transform.Find("Background");
            if (backgroundTransform != null) background = backgroundTransform.GetComponent<SpriteRenderer>();
            if (background != null && mainCamera != null)
                medicineCabinet = MedicineCabinet.Create(this, background, mainCamera);
            GameState.Instance.onStateChanged.AddListener(OnRoomChanged);
            subscribed = true;
            if (soapController != null) soapController.enabled = false;
        }

        void OnRoomChanged()
        {
            if (medicineCabinet != null) medicineCabinet.Close();
            SetTap(false);
            if (InBathtub) OnBathtubClick(false);
        }

        void OnDestroy()
        {
            if (subscribed) GameState.Instance.onStateChanged.RemoveListener(OnRoomChanged);
            if (waterMaterial != null) Destroy(waterMaterial);
        }

        void OnDisable()
        {
            if (medicineCabinet != null) medicineCabinet.SetAvailable(false);
            SetTap(false);
            if (InBathtub) OnBathtubClick(false);
        }

        void Update()
        {
            if (PauseMenu.Blocked) return;
            if (InBathtub)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) OnBathtubClick(false);
                else UpdateBathExitLayout();
            }
            if (medicineCabinet != null)
                medicineCabinet.SetAvailable(!InBathtub && GameState.Instance.CurrentRoom == Room.Bathroom);
            if (background == null || mainCamera == null) return;
            if (GameState.Instance.CurrentRoom != Room.Bathroom || InBathtub)
            {
                if (tapRunning) SetTap(false);
                return;
            }
            if (tapRunning) AnimateWater(background.bounds);
        }

        public void OnTapClick()
        {
            if (background != null && !InBathtub && GameState.Instance.CurrentRoom == Room.Bathroom &&
                (medicineCabinet == null || !medicineCabinet.IsOpen))
                SetTap(!tapRunning);
        }

        void SetTap(bool running)
        {
            if (tapRunning != running) FoxAudio.TapWater(running);
            tapRunning = running;
            if (running && streams == null)
            {
                var shader = Shader.Find("Sprites/Default");
                if (shader == null) return;
                waterMaterial = new Material(shader);
                streams = new LineRenderer[7];
                for (int i = 0; i < streams.Length; i++)
                {
                    var child = new GameObject("Tap water");
                    child.transform.SetParent(transform, false);
                    var line = child.AddComponent<LineRenderer>();
                    line.sharedMaterial = waterMaterial;
                    line.useWorldSpace = true;
                    line.positionCount = 3;
                    line.sortingLayerID = background.sortingLayerID;
                    line.sortingOrder = 5;
                    line.startColor = i == 0 ? new Color(.55f, .85f, .96f, .64f) : new Color(.86f, .98f, 1f, .9f);
                    line.endColor = new Color(.60f, .88f, .99f, .36f);
                    streams[i] = line;
                }
            }
            if (streams != null)
                foreach (var stream in streams) if (stream != null) stream.enabled = running;
        }

        void AnimateWater(Bounds bounds)
        {
            if (streams == null) return;
            waterTime += Time.deltaTime;
            for (int i = 0; i < streams.Length; i++)
            {
                float phase = Mathf.Repeat(waterTime * 2 + i / (float)streams.Length, 1);
                float x = bounds.min.x + bounds.size.x * (.151f + (i == 0 ? 0f : (i - 3.5f) * .00065f));
                float top = bounds.min.y + bounds.size.y * .598f;
                float length = bounds.size.y * .048f;
                float y = i == 0 ? top : top - phase * length;
                float z = bounds.center.z - .1f;
                var line = streams[i];
                line.startWidth = bounds.size.x * (i == 0 ? .004f : .0013f);
                line.endWidth = line.startWidth * .48f;
                line.SetPosition(0, new Vector3(x, y, z));
                float segment = length * (i == 0 ? 1f : .19f);
                line.SetPosition(1, new Vector3(x + Mathf.Sin(waterTime * 8 + i) * .012f, y - segment * .5f, z));
                line.SetPosition(2, new Vector3(x, y - segment, z));
            }
        }

        void ShowBathExit()
        {
            var hud = FindFirstObjectByType<global::UI.StatsUIController>();
            bathHudRoot = hud != null ? hud.GetComponent<UIDocument>().rootVisualElement : null;
            bathMoneyRow = bathHudRoot?.Q(className: "money-row");
            if (bathMoneyRow != null)
            {
                bathHudExit = new HudButton(() => OnBathtubClick(false));
                bathHudExit.AddToClassList("bath-exit");
                bathMoneyRow.AddToClassList("bath-money-row");
                bathMoneyRow.Add(bathHudExit);
                bathOverlaySize = Vector2.zero;
                UpdateBathExitLayout();
                return;
            }

            bathHudRoot = null;
            if (bathOverlay == null)
            {
                var overlay = new GameObject("Bath exit overlay", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
                overlay.transform.SetParent(transform, false);
                bathOverlay = (RectTransform)overlay.transform;
                var canvas = overlay.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 100;

                var image = KitchenConsumablesController.CreateImage("Exit bath", bathOverlay,
                    Vector2.zero, Vector2.zero, Resources.Load<Sprite>("ClothingShop/Close"), Color.white, true);
                image.preserveAspect = true;
                bathExitButton = image.rectTransform;
                var button = image.gameObject.AddComponent<Button>();
                button.targetGraphic = image;
                button.transition = Selectable.Transition.None;
                button.onClick.AddListener(() => OnBathtubClick(false));
            }

            bathOverlay.gameObject.SetActive(true);
            UpdateBathExitLayout();
        }

        void UpdateBathExitLayout()
        {
            var size = bathHudRoot != null ? bathHudRoot.layout.size : bathOverlay.rect.size;
            if (!(size.x > 0 && size.y > 0) || size == bathOverlaySize) return;
            bathOverlaySize = size;
            if (bathHudExit != null)
            {
                CloseButtonLayout.ApplySize(bathHudExit, size);
                return;
            }

            CloseButtonLayout.Apply(bathExitButton, size);
        }

        public void OnBathtubClick(bool isInTube)
        {
            if (InBathtub == isInTube || mainCamera == null || soapController == null) return;
            if (isInTube && (bathtubFront == null || GameState.Instance.CurrentRoom != Room.Bathroom || PetController.Instance == null ||
                             PetController.Instance.PetStats == null || PetController.Instance.PetStats.IsSleeping ||
                             (medicineCabinet != null && medicineCabinet.IsOpen))) return;
            if (isInTube) FoxAudio.Play(FoxAudio.Cue.Splash);
            InBathtub = isInTube;
            if (isInTube)
            {
                if (LeanTween.isTweening(mainCamera.gameObject)) LeanTween.cancel(mainCamera.gameObject);
                ogCameraPosition = mainCamera.transform.position;
                ogCameraSize = mainCamera.orthographicSize;
                var tubPosition = bathtubFront.transform.position;
                bathingPet = PetController.Instance.transform;
                ogPetPosition = bathingPet.position;
                mainCamera.orthographicSize = bathtubCameraZoomedSize;
                float cameraX = tubPosition.x + bathtubCameraOffset.x;
                if (background != null)
                {
                    var bounds = background.bounds;
                    float halfWidth = Mathf.Min(bounds.extents.x, mainCamera.orthographicSize * mainCamera.aspect);
                    cameraX = Mathf.Clamp(cameraX, bounds.min.x + halfWidth, bounds.max.x - halfWidth);
                }
                mainCamera.transform.position = new Vector3(cameraX, tubPosition.y + bathtubCameraOffset.y, ogCameraPosition.z);
                bathingPet.position = new Vector3(tubPosition.x + bathtubSeatOffset.x,
                    tubPosition.y + bathtubSeatOffset.y, ogPetPosition.z);
                soapController.enabled = true;
                ShowBathExit();
                soapController.BeginBath();
            }
            else
            {
                bathHudExit?.RemoveFromHierarchy();
                bathMoneyRow?.RemoveFromClassList("bath-money-row");
                bathHudExit = null;
                bathMoneyRow = bathHudRoot = null;
                if (bathOverlay != null) bathOverlay.gameObject.SetActive(false);
                soapController.EndBath();
                soapController.enabled = false;
                mainCamera.transform.position = ogCameraPosition;
                mainCamera.orthographicSize = ogCameraSize;
                if (bathingPet != null && GameState.Instance.CurrentRoom == Room.Bathroom)
                    bathingPet.position = ogPetPosition;
                bathingPet = null;
            }

            bathtubFront.SetActive(isInTube);
        }
    }
}
