using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[DefaultExecutionOrder(10000)]
[RequireComponent(typeof(UIDocument))]
public sealed class PauseMenu : MonoBehaviour
{
    static readonly string[] Scenes = { "MainScene", "Hangman", "TicTacToe", "PixelColoring",
        "FoxRunner", "MoonlightCave", "RockPaperScissors", "Moonhopp", "FoxSorting" };

    static readonly int BlurDirection = Shader.PropertyToID("_Direction");
    static PauseMenu current;
    public static bool Blocked => current && (current.open || current.loading || current.closedFrame == Time.frameCount);

    internal static bool CapturingBackdrop => current && current.capture != null;

    Coroutine capture;
    RenderTexture backdrop;
    Material blur;
    VisualElement root, shade, actions, menuPage, confirmPage, settingsPage, audioPage, graphicsPage;
    Image backdropImage;
    Button launcher;
    FoxSortingGame sorting;
    Texture2D controls;
    Label counter;
    int escapedFrame = -1, frames;
    float elapsed;
    int tile, closedFrame = -1;
    bool open, loading, saving;
    float speed;
    Action back;

    static string T(string key) => LocalizationHelper.GetLocalizedString("Main", "Pause." + key);

    void Start()
    {
        tile = Array.IndexOf(Scenes, gameObject.scene.name);
        if (tile < 0) { enabled = false; return; }
        current = this;
        sorting = FindFirstObjectByType<FoxSortingGame>();
        controls = Resources.Load<Texture2D>("PauseControls");
        root = GetComponent<UIDocument>().rootVisualElement;
        root.pickingMode = PickingMode.Ignore;
        root.AddToClassList(tile == 0 ? "home" : "arcade");
        counter = root.Q<Label>("counter");
        shade = root.Q("shade");
        actions = root.Q("actions");
        backdropImage = shade.Q<Image>("backdrop");
        backdropImage.tintColor = new Color(.68f, .65f, .72f);
        backdropImage.uv = new Rect(0, 1, 1, -1);

        var pauseButton = root.Q<Button>("pause");
        if (sorting) pauseButton.style.display = DisplayStyle.None;
        else
        {
            launcher = pauseButton;
            SetPaint(launcher.Q<Image>(), Part.Pause);
            launcher.clicked += Open;
            launcher.RegisterCallback<PointerDownEvent>(_ => Open());
        }

        menuPage = actions.Q("menu");
        confirmPage = actions.Q("confirm");
        settingsPage = actions.Q("settings");
        audioPage = settingsPage.Q("audio");
        graphicsPage = settingsPage.Q("graphics");
        BindChoice("menu-Resume", "Resume", Part.Gold, Resume);
        BindChoice("menu-Settings", "Settings", Part.Cream, () => Settings(false));
        BindChoice("menu-More", "More", Part.Cream, () => { Resume(); sorting.OpenOptions(); });
        BindChoice("menu-Home", "Home", Part.Cream, () => Leave(false));
        BindChoice("menu-Exit", "Exit", Part.Red, Confirm);
        if (!sorting) Hide(actions.Q("menu-More"));
        if (tile == 0) Hide(actions.Q("menu-Home"));
        BindChoice("confirm-Cancel", "Cancel", Part.Gold, Menu);
        BindChoice("confirm-Exit", "Exit", Part.Red, () => Leave(true));
        BindChoice("audio-tab", "Audio", Part.Cream, () => Settings(false));
        BindChoice("graphics-tab", "Graphics", Part.Cream, () => Settings(true));
        BindChoice("settings-back", "Back", Part.Gold, Menu);
        BindVolume(true);
        BindVolume(false);
        foreach (var key in new[] { "Resolution", "Mode", "Limit", "Sync", "Visuals", "Shake", "Counter" })
        {
            var row = graphicsPage.Q(key);
            BindArrow(row.Q<Button>("previous"), -1, () => ChangeGraphics(key, -1));
            BindArrow(row.Q<Button>("next"), 1, () => ChangeGraphics(key, 1));
        }
    }

    internal static bool PointerOverLauncher
    {
        get
        {
            var panel = current ? current.launcher?.panel : null;
            if (panel == null) return false;
            Vector2 position = Input.mousePosition;
            position.y = Screen.height - position.y;
            return panel.Pick(RuntimePanelUtils.ScreenToPanel(panel, position)) == current.launcher;
        }
    }

    public static bool TakeEscape()
    {
        if (!Input.GetKeyDown(KeyCode.Escape) || Blocked) return false;
        if (!current) return true;
        if (current.escapedFrame == Time.frameCount) return false;
        current.escapedFrame = Time.frameCount;
        return true;
    }

    void LateUpdate()
    {
        if (loading) return;
        var visibility = FoxGraphics.Counter ? DisplayStyle.Flex : DisplayStyle.None;
        if (counter.style.display.value != visibility) counter.style.display = visibility;
        if (FoxGraphics.Counter)
        {
            elapsed += Time.unscaledDeltaTime;
            frames++;
            if (elapsed >= .4f)
            {
                counter.text = LocalizationHelper.GetLocalizedString("Main", "Pause.FPS", Mathf.RoundToInt(frames / elapsed));
                elapsed = 0;
                frames = 0;
            }
        }
        if (saving || closedFrame == Time.frameCount || !Input.GetKeyDown(KeyCode.Escape)) return;
        if (open) back();
        else if (TakeEscape()) Open();
    }

    public static void Open()
    {
        if (!current || Blocked) return;
        current.Show();
    }

    void Show()
    {
        open = true;
        speed = Time.timeScale;
        Time.timeScale = 0;
        if (launcher != null) launcher.style.display = DisplayStyle.None;
        FoxAudio.Play(FoxAudio.Cue.Switch);
        back = Resume;
        capture = StartCoroutine(CaptureBackdrop());
    }

    IEnumerator CaptureBackdrop()
    {
        yield return new WaitForEndOfFrame();
        capture = null;
        var shader = Resources.Load<Shader>("PauseBackdropBlur");
        if (shader != null && shader.isSupported)
        {
            blur ??= new Material(shader);
            int width = Screen.width;
            int height = Screen.height;
            int reducedWidth = Mathf.Max(1, width / 4);
            int reducedHeight = Mathf.Max(1, height / 4);
            var screen = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            var pass = RenderTexture.GetTemporary(reducedWidth, reducedHeight, 0, RenderTextureFormat.ARGB32);
            var previous = RenderTexture.active;
            try
            {
                backdrop = new RenderTexture(reducedWidth, reducedHeight, 0, RenderTextureFormat.ARGB32)
                {
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp
                };
                screen.filterMode = pass.filterMode = FilterMode.Bilinear;
                screen.wrapMode = pass.wrapMode = TextureWrapMode.Clamp;
                ScreenCapture.CaptureScreenshotIntoRenderTexture(screen);
                Graphics.Blit(screen, backdrop);
                blur.SetVector(BlurDirection, new Vector4(1f / reducedWidth, 0, 0, 0));
                Graphics.Blit(backdrop, pass, blur);
                blur.SetVector(BlurDirection, new Vector4(0, 1f / reducedHeight, 0, 0));
                Graphics.Blit(pass, backdrop, blur);
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(pass);
                RenderTexture.ReleaseTemporary(screen);
            }
        }
        ShowMenu();
    }

    void ShowMenu()
    {
        backdropImage.image = backdrop;
        backdropImage.style.display = backdrop == null ? DisplayStyle.None : DisplayStyle.Flex;
        Show(shade);
        UI.InteractionAppearance.Play(shade.Q("card"));
        Menu();
        shade.Focus();
    }

    static void Show(VisualElement element) => element.style.display = DisplayStyle.Flex;
    static void Hide(VisualElement element) => element.style.display = DisplayStyle.None;

    void Page(string title, VisualElement page, Action goBack)
    {
        back = goBack;
        Hide(menuPage);
        Hide(confirmPage);
        Hide(settingsPage);
        Show(page);
        actions.Q<Label>("title").text = T(title);
    }

    void BindChoice(string name, string key, Part part, Action callback)
    {
        var button = actions.Q<Button>(name);
        var skin = button.Q<Image>();
        SetPaint(skin, part);
        button.RegisterCallback<GeometryChangedEvent>(evt =>
            skin.style.height = evt.newRect.width * Regions[(int)part].height / Regions[(int)part].width);
        button.clicked += () => Click(callback);
    }

    void Click(Action callback)
    {
        if (loading || saving) return;
        FoxAudio.Play(FoxAudio.Cue.Tap);
        callback();
    }

    void TranslateChoice(string name, string key) => actions.Q<Button>(name).Q<Label>().text = T(key);

    void Menu()
    {
        Page("Title", menuPage, Resume);
        foreach (var key in new[] { "Resume", "Settings", "More", "Home", "Exit" })
            TranslateChoice("menu-" + key, key);
    }

    void Confirm()
    {
        Page("Confirm", confirmPage, Menu);
        TranslateChoice("confirm-Cancel", "Cancel");
        TranslateChoice("confirm-Exit", "Exit");
    }

    enum Part { Gold, Cream, Red, Mint, Track, Fill, Pause, Paw, Arrow }
    static readonly Rect[] Regions =
    {
        new(38, 40, 830, 211), new(38, 256, 830, 199), new(38, 458, 830, 207),
        new(38, 669, 830, 209), new(40, 884, 816, 193), new(47, 1084, 791, 137),
        new(873, 89, 368, 370), new(893, 478, 320, 333), new(879, 823, 350, 367)
    };

    void SetPaint(Image image, Part part)
    {
        Rect r = Regions[(int)part];
        image.image = controls;
        image.scaleMode = ScaleMode.StretchToFill;
        image.uv = new Rect(r.x / controls.width, 1 - r.yMax / controls.height, r.width / controls.width, r.height / controls.height);
    }

    void Settings(bool graphics)
    {
        Page("Settings", settingsPage, Menu);
        TranslateChoice("audio-tab", "Audio");
        TranslateChoice("graphics-tab", "Graphics");
        TranslateChoice("settings-back", "Back");
        SetPaint(settingsPage.Q<Button>("audio-tab").Q<Image>(), graphics ? Part.Cream : Part.Mint);
        SetPaint(settingsPage.Q<Button>("graphics-tab").Q<Image>(), graphics ? Part.Mint : Part.Cream);
        audioPage.style.display = graphics ? DisplayStyle.None : DisplayStyle.Flex;
        graphicsPage.style.display = graphics ? DisplayStyle.Flex : DisplayStyle.None;
        if (graphics) GraphicsPage();
        else
        {
            UpdateVolume(true);
            UpdateVolume(false);
        }
    }

    VisualElement VolumeBar(bool music) => audioPage.Q(className: music ? "music-volume" : "effects-volume");

    void UpdateVolume(bool music)
    {
        int value = Mathf.RoundToInt((music ? FoxAudio.Music : FoxAudio.Effects) * 100);
        VolumeBar(music).Q<SliderInt>().SetValueWithoutNotify(value);
        DrawVolume(music, value);
    }

    void DrawVolume(bool music, int value)
    {
        var bar = VolumeBar(music);
        audioPage.Q<Label>(music ? "music-caption" : "effects-caption").text = $"{T(music ? "Music" : "Effects")}   {value}%";
        bar.Q("fill").style.width = Length.Percent(value);
        bar.Q("paw").style.left = Length.Percent(value);
    }

    void BindVolume(bool music)
    {
        var bar = VolumeBar(music);
        var slider = bar.Q<SliderInt>();
        SetPaint(bar.Q<Image>(className: "track"), Part.Track);
        SetPaint(bar.Q<Image>("strip"), Part.Fill);
        SetPaint(bar.Q<Image>("paw"), Part.Paw);
        slider.RegisterValueChangedCallback(evt =>
        {
            FoxAudio.SetVolume(music, evt.newValue / 100f);
            DrawVolume(music, evt.newValue);
            if (!music) FoxAudio.Play(FoxAudio.Cue.Tap, .55f, .15f);
        });
        slider.RegisterCallback<FocusInEvent>(_ => bar.AddToClassList("volume-focused"));
        slider.RegisterCallback<FocusOutEvent>(_ => bar.RemoveFromClassList("volume-focused"));
    }

    void BindArrow(Button button, int direction, Action callback)
    {
        var skin = button.Q<Image>();
        SetPaint(skin, Part.Arrow);
        if (direction < 0) skin.style.scale = new Scale(new Vector3(-1, 1, 1));
        button.clicked += () => Click(callback);
    }

    static readonly FullScreenMode[] Modes = { FullScreenMode.Windowed, FullScreenMode.FullScreenWindow, FullScreenMode.ExclusiveFullScreen };
    static readonly string[] ModeNames = { "Window", "Borderless", "Full" };
    static readonly int[] Limits = { -1, 30, 60, 120 };

    void GraphicsPage()
    {
        var size = FoxGraphics.Size;
        int mode = Mathf.Max(0, Array.IndexOf(Modes, FoxGraphics.Mode));
        int limit = FoxGraphics.Limit;
        string State(bool on) => T(on ? "On" : "Off");
        void Row(string key, string value)
        {
            var row = graphicsPage.Q(key);
            row.Q<Label>("setting").text = T(key);
            row.Q<Label>("value").text = value;
        }
        Row("Resolution", $"{size.x} × {size.y}");
        Row("Mode", T(ModeNames[mode]));
        Row("Limit", FoxGraphics.Sync ? T("Sync") : limit < 0 ? T("Unlimited") : limit.ToString());
        Row("Sync", State(FoxGraphics.Sync));
        Row("Visuals", State(FoxGraphics.Effects));
        Row("Shake", State(FoxGraphics.Shake));
        Row("Counter", State(FoxGraphics.Counter));
    }

    void ChangeGraphics(string key, int delta)
    {
        var size = FoxGraphics.Size;
        var sizes = FoxGraphics.Sizes;
        int mode = Mathf.Max(0, Array.IndexOf(Modes, FoxGraphics.Mode));
        int limit = FoxGraphics.Limit;
        int Next(int index, int count) => (index + delta + count) % count;
        switch (key)
        {
            case "Resolution": FoxGraphics.Display(sizes[Next(Array.IndexOf(sizes, size), sizes.Length)], Modes[mode]); break;
            case "Mode": FoxGraphics.Display(size, Modes[Next(mode, Modes.Length)]); break;
            case "Limit": FoxGraphics.FrameRate(Limits[Next(Array.IndexOf(Limits, limit), Limits.Length)], false); break;
            case "Sync": FoxGraphics.FrameRate(limit, !FoxGraphics.Sync); break;
            case "Visuals": FoxGraphics.ToggleEffects(); break;
            case "Shake": FoxGraphics.ToggleShake(); break;
            case "Counter": FoxGraphics.ToggleCounter(); break;
        }
        GraphicsPage();
    }

    async void Leave(bool quit)
    {
        saving = true;
        try
        {
            if (tile == 3) await PixelColoring.PixelColoringSaveManager.Instance.Flush();
            if (!this) return;
            PlayerPrefs.Save();
            if (!quit)
            {
                AsyncLoader.Instance.LoadLevel(SceneNames.MainScene);
                return;
            }
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        finally { saving = false; }
    }

    void Resume()
    {
        PlayerPrefs.Save();
        Time.timeScale = speed;
        open = false;
        closedFrame = Time.frameCount;
        ClearBackdrop();
        if (launcher != null) launcher.style.display = DisplayStyle.Flex;
    }

    void ClearBackdrop()
    {
        if (capture != null)
        {
            StopCoroutine(capture);
            capture = null;
        }
        if (shade != null) Hide(shade);
        if (backdropImage != null) backdropImage.image = null;
        if (backdrop == null) return;
        backdrop.Release();
        Destroy(backdrop);
        backdrop = null;
    }

    public static void HideForLoading()
    {
        if (!current) return;
        current.loading = true;
        if (current.open)
        {
            Time.timeScale = current.speed;
            current.open = false;
            current.ClearBackdrop();
        }
        current.root.style.display = DisplayStyle.None;
    }

    void OnDestroy()
    {
        if (current == this)
        {
            if (open) Time.timeScale = speed;
            current = null;
        }
        ClearBackdrop();
        Destroy(blur);
    }
}
