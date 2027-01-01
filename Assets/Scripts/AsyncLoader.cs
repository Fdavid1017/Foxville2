using System.Collections;
using System.Collections.Generic;
using MainGame;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AsyncLoader : SingletonBehaviour<AsyncLoader>
{
    const float MinimumVisibleSeconds = 1.0f;
    public GameObject loadingScreen;
    public TextMeshProUGUI randomFactText;
    public List<GameObject> objectsToDisable;

    [SerializeField] TextMeshProUGUI loadingLabel;

    readonly CanvasGroup[] paws = new CanvasGroup[3];
    readonly RawImage[] leaves = new RawImage[4];
    Texture2D shape;
    Sprite cardSprite;
    static AsyncLoader activeTransition;

    new void Awake()
    {
        if (Instance != null && Instance == activeTransition)
            Instance = this;
        else
            base.Awake();
    }

    void Start()
    {
        new GameObject("Pause Menu").AddComponent<PauseMenu>();
    }

    public void LoadLevel(string levelName)
    {
        if (activeTransition != null)
            return;

        if (!Application.CanStreamedLevelBeLoaded(levelName))
        {
            Debug.LogError($"Scene is unavailable: {levelName}", this);
            return;
        }

        FoxAudio.Play(FoxAudio.Cue.Start);
        randomFactText.SetText(RandomFoxFacts.GetRandomFact());
        loadingLabel.SetText(LocalizationHelper.GetLocalizedString("Loading", "Loading.Status"));
        if (shape == null)
            BuildArtwork();

        activeTransition = this;
        PauseMenu.HideForLoading();
        loadingScreen.SetActive(true);
        foreach (var target in objectsToDisable)
        {
            if (target != null)
                target.SetActive(false);
        }

        StartCoroutine(LoadLevelAsync(levelName));
    }

    IEnumerator LoadLevelAsync(string levelName)
    {
        yield return null;

        var operation = SceneManager.LoadSceneAsync(levelName);
        if (operation != null)
        {
            operation.allowSceneActivation = false;
            yield return new WaitForSecondsRealtime(MinimumVisibleSeconds);
            DontDestroyOnLoad(gameObject);
            operation.allowSceneActivation = true;
            yield return operation;

            if (SceneManager.GetActiveScene().name == SceneNames.MainScene)
            {
                var clothing = FindFirstObjectByType<ClothingManager>();
                while (clothing != null && !clothing.InitializationComplete)
                    yield return null;
            }

            Destroy(gameObject);
        }

        loadingScreen.SetActive(false);
        activeTransition = null;
    }

    void Update()
    {
        if (activeTransition != this)
            return;

        for (int i = 0; i < paws.Length; i++)
        {
            float wave = Mathf.Repeat(Time.unscaledTime * 1.15f - i * 0.18f, 1f);
            float brightness = Mathf.Pow(Mathf.Sin(wave * Mathf.PI), 3f);
            paws[i].alpha = Mathf.Lerp(0.42f, 1f, brightness);
            paws[i].transform.localScale = Vector3.one * Mathf.Lerp(0.86f, 1.08f, brightness);
        }

        for (int i = 0; i < leaves.Length; i++)
        {
            float phase = Mathf.Repeat(Time.unscaledTime * 0.18f + i * 0.24f, 1f);
            float x = (i % 2 == 0 ? 0.13f : 0.76f) + phase * 0.14f;
            var rect = leaves[i].rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(x, 0.88f - phase * 0.58f);
            rect.localRotation = Quaternion.Euler(0f, 0f, 30f + Mathf.Sin(phase * 9f + i) * 55f);
            Color color = leaves[i].color;
            color.a = Mathf.Sin(phase * Mathf.PI) * 0.8f;
            leaves[i].color = color;
        }
    }

    void BuildArtwork()
    {
        Transform canvas = loadingScreen.transform;
        Transform leafParent = canvas;
        var clearing = Resources.Load<Texture2D>("LoadingForestClearing");
        if (clearing != null)
        {
            var illustration = AddGraphic("Forest Clearing", canvas, clearing, Color.white);
            illustration.transform.SetSiblingIndex(1);
            var aspect = illustration.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            aspect.aspectRatio = (float)clearing.width / clearing.height;
            leafParent = illustration.transform;
        }

        shape = CreateDisc();
        for (int i = 0; i < leaves.Length; i++)
        {
            leaves[i] = AddGraphic("Drifting Leaf", leafParent, shape,
                i % 2 == 0 ? new Color32(231, 155, 44, 0) : new Color32(196, 198, 71, 0));
            leaves[i].rectTransform.sizeDelta = new Vector2(30f, 12f);
        }

        RectTransform fact = randomFactText.rectTransform;
        var card = new GameObject("Fox Fact Card", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        card.transform.SetParent(canvas, false);
        cardSprite = Sprite.Create(shape, new Rect(0f, 0f, shape.width, shape.height),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.one * 15f);
        card.sprite = cardSprite;
        card.type = Image.Type.Sliced;
        card.color = new Color32(255, 236, 196, 255);
        card.raycastTarget = false;
        card.rectTransform.anchorMin = fact.anchorMin;
        card.rectTransform.anchorMax = fact.anchorMax;
        card.rectTransform.offsetMin = fact.offsetMin - new Vector2(26f, 8f);
        card.rectTransform.offsetMax = fact.offsetMax + new Vector2(26f, 8f);
        card.transform.SetSiblingIndex(fact.GetSiblingIndex());
        var border = card.gameObject.AddComponent<Outline>();
        border.effectColor = new Color32(109, 60, 28, 255);
        border.effectDistance = new Vector2(3f, -3f);

        for (int i = 0; i < paws.Length; i++)
        {
            var paw = new GameObject("Loading Paw", typeof(RectTransform), typeof(CanvasGroup));
            var rect = (RectTransform)paw.transform;
            rect.SetParent(canvas, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.045f);
            rect.anchoredPosition = new Vector2(100f + 36f * i, 0f);
            rect.sizeDelta = new Vector2(28f, 28f);
            paws[i] = paw.GetComponent<CanvasGroup>();

            AddPawPad(rect, new Vector2(0f, -5f), new Vector2(15f, 12f));
            AddPawPad(rect, new Vector2(-9f, 3f), new Vector2(7f, 9f));
            AddPawPad(rect, new Vector2(0f, 8f), new Vector2(7f, 10f));
            AddPawPad(rect, new Vector2(9f, 3f), new Vector2(7f, 9f));
        }
    }

    void AddPawPad(Transform parent, Vector2 position, Vector2 size)
    {
        var pad = AddGraphic("Pad", parent, shape, new Color32(255, 218, 147, 255));
        pad.rectTransform.anchoredPosition = position;
        pad.rectTransform.sizeDelta = size;
    }

    static RawImage AddGraphic(string name, Transform parent, Texture texture, Color color)
    {
        var graphic = new GameObject(name, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
        graphic.transform.SetParent(parent, false);
        graphic.texture = texture;
        graphic.color = color;
        graphic.raycastTarget = false;
        return graphic;
    }

    static Texture2D CreateDisc()
    {
        const int size = 32;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color[size * size];
        var center = Vector2.one * (size - 1) / 2f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), center);
                pixels[y * size + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(size / 2f - distance));
            }
        }

        texture.SetPixels(pixels);
        texture.Apply(false, true);
        return texture;
    }

    void OnDestroy()
    {
        if (cardSprite != null)
            Destroy(cardSprite);
        if (shape != null)
            Destroy(shape);

        if (Instance == this)
            Instance = null;
        if (activeTransition == this)
            activeTransition = null;
    }
}
