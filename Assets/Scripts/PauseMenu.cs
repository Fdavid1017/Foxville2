using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

[DefaultExecutionOrder(10000)]
public sealed class PauseMenu : MonoBehaviour
{
    static readonly string[] Scenes = { "MainScene", "Hangman", "TicTacToe", "PixelColoring",
        "FoxRunner", "MoonlightCave", "RockPaperScissors", "Moonhopp", "FoxSorting" };

    static readonly int BlurDirection = Shader.PropertyToID("_Direction");
    static PauseMenu current;
    public static bool Blocked => current && (current.open || current.loading || current.closedFrame == Time.frameCount);

    internal static bool CapturingBackdrop => current && current.capture != null;

    PanelSettings panel;
    Coroutine capture;
    RenderTexture backdrop;
    Material blur;
    VisualElement root, shade, actions;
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

    void Awake()
    {
        tile = Array.IndexOf(Scenes, gameObject.scene.name);
        if (tile < 0) { enabled = false; return; }
        current = this;
        sorting = FindFirstObjectByType<FoxSortingGame>();
        controls = Resources.Load<Texture2D>("PauseControls");
        panel = Instantiate(Resources.Load<PanelSettings>("MoonlightHudPanel"));
        panel.sortingOrder = 900;
        var document = gameObject.AddComponent<UIDocument>();
        document.panelSettings = panel;
        root = document.rootVisualElement;
        root.pickingMode = PickingMode.Ignore;
        root.styleSheets.Add(Resources.Load<StyleSheet>("PauseMenu"));
        root.AddToClassList(tile == 0 ? "home" : "arcade");
        counter = new Label { name = "counter", pickingMode = PickingMode.Ignore };
        root.Add(counter);
        if (!sorting)
        {
            launcher = new Button(Open) { name = "pause" };
            launcher.Add(Paint(Part.Pause));
            launcher.RegisterCallback<PointerDownEvent>(_ => Open());
            root.Add(launcher);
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
        shade = new VisualElement { name = "shade", focusable = true };
        root.Add(shade);
        if (backdrop != null)
        {
            var image = new Image
            {
                image = backdrop,
                scaleMode = ScaleMode.StretchToFill,
                uv = new Rect(0, 1, 1, -1),
                tintColor = new Color(.68f, .65f, .72f),
                pickingMode = PickingMode.Ignore
            };
            image.AddToClassList("pause-backdrop");
            shade.Add(image);
        }
        var card = new VisualElement { name = "card" };
        shade.Add(card);
        UI.InteractionAppearance.Play(card);
        actions = new VisualElement { name = "actions" };
        card.Add(actions);
        Menu();
        shade.Focus();
    }

    void Page(string title, Action goBack)
    {
        back = goBack;
        actions.Clear();
        actions.Add(new Label(T(title)) { name = "title" });
    }

    Button Choice(string key, Action callback, bool primary = false)
    {
        var button = PaintedButton(T(key), key == "Exit" ? Part.Red : primary ? Part.Gold : Part.Cream, callback);
        actions.Add(button);
        return button;
    }

    void Menu()
    {
        Page("Title", Resume);
        Choice("Resume", Resume, true);
        Choice("Settings", Settings);
        if (sorting) Choice("More", () => { Resume(); sorting.OpenOptions(); });
        if (tile != 0) Choice("Home", () => Leave(false));
        Choice("Exit", Confirm);
    }

    void Confirm()
    {
        Page("Confirm", Menu);
        Choice("Cancel", Menu, true);
        Choice("Exit", () => Leave(true));
    }

    enum Part { Gold, Cream, Red, Mint, Track, Fill, Pause, Paw, Arrow }
    static readonly Rect[] Regions =
    {
        new(38, 40, 830, 211), new(38, 256, 830, 199), new(38, 458, 830, 207),
        new(38, 669, 830, 209), new(40, 884, 816, 193), new(47, 1084, 791, 137),
        new(873, 89, 368, 370), new(893, 478, 320, 333), new(879, 823, 350, 367)
    };

    Image Paint(Part part)
    {
        Rect r = Regions[(int)part];
        var image = new Image
        {
            image = controls, pickingMode = PickingMode.Ignore, scaleMode = ScaleMode.StretchToFill,
            uv = new Rect(r.x / controls.width, 1 - r.yMax / controls.height, r.width / controls.width, r.height / controls.height)
        };
        image.AddToClassList("paint");
        return image;
    }

    Button PaintedButton(string text, Part part, Action click)
    {
        var b = new Button(() =>
        {
            if (loading || saving) return;
            FoxAudio.Play(FoxAudio.Cue.Tap);
            click();
        });
        var skin = Paint(part);
        if (text != null)
            b.RegisterCallback<GeometryChangedEvent>(evt =>
                skin.style.height = evt.newRect.width * Regions[(int)part].height / Regions[(int)part].width);
        b.Add(skin);
        if (text != null) b.Add(new Label(text) { pickingMode = PickingMode.Ignore });
        return b;
    }

    void Settings() => Settings(false);

    void Settings(bool graphics)
    {
        Page("Settings", Menu);
        var tabs = new VisualElement { name = "tabs" };
        tabs.Add(PaintedButton(T("Audio"), graphics ? Part.Cream : Part.Mint, Settings));
        tabs.Add(PaintedButton(T("Graphics"), graphics ? Part.Mint : Part.Cream, () => Settings(true)));
        actions.Add(tabs);
        if (graphics) GraphicsPage();
        else
        {
            Volume(true);
            Volume(false);
        }
        Choice("Back", Menu, true);
    }

    void Volume(bool music)
    {
        var caption = new Label();
        var slider = new SliderInt(0, 100);
        string label = T(music ? "Music" : "Effects");
        slider.value = Mathf.RoundToInt((music ? FoxAudio.Music : FoxAudio.Effects) * 100);
        var bar = new VisualElement { name = "volume" };
        bar.Add(Paint(Part.Track));
        var lane = new VisualElement { name = "lane", pickingMode = PickingMode.Ignore };
        bar.Add(lane);
        var fill = new VisualElement { name = "fill", pickingMode = PickingMode.Ignore };
        var strip = Paint(Part.Fill);
        strip.name = "strip";
        fill.Add(strip);
        lane.Add(fill);
        var thumb = Paint(Part.Paw);
        thumb.name = "paw";
        lane.Add(thumb);
        void Draw(int value)
        {
            caption.text = $"{label}   {value}%";
            fill.style.width = Length.Percent(value);
            thumb.style.left = Length.Percent(value);
        }
        Draw(slider.value);
        slider.RegisterValueChangedCallback(evt =>
        {
            FoxAudio.SetVolume(music, evt.newValue / 100f);
            Draw(evt.newValue);
            if (!music) FoxAudio.Play(FoxAudio.Cue.Tap, .55f, .15f);
        });
        slider.RegisterCallback<FocusInEvent>(_ => bar.AddToClassList("volume-focused"));
        slider.RegisterCallback<FocusOutEvent>(_ => bar.RemoveFromClassList("volume-focused"));
        actions.Add(caption);
        bar.Add(slider);
        actions.Add(bar);
    }

    void GraphicsPage()
    {
        var sizes = FoxGraphics.Sizes;
        var size = FoxGraphics.Size;
        var modes = new[] { FullScreenMode.Windowed, FullScreenMode.FullScreenWindow, FullScreenMode.ExclusiveFullScreen };
        var names = new[] { "Window", "Borderless", "Full" };
        int mode = Mathf.Max(0, Array.IndexOf(modes, FoxGraphics.Mode));
        int[] limits = { -1, 30, 60, 120 };
        int limit = FoxGraphics.Limit;
        string State(bool on) => T(on ? "On" : "Off");
        void Row(string key, string value, Action<int> change)
        {
            var row = new VisualElement();
            row.AddToClassList("option");
            row.Add(new Label(T(key)) { name = "setting" });
            Button Arrow(int direction)
            {
                var b = PaintedButton(null, Part.Arrow, () => { change(direction); Settings(true); });
                if (direction < 0) b[0].style.scale = new Scale(new Vector3(-1, 1, 1));
                return b;
            }
            row.Add(Arrow(-1));
            row.Add(new Label(value));
            row.Add(Arrow(1));
            actions.Add(row);
        }
        static int Next(int index, int delta, int count) => (index + delta + count) % count;
        Row("Resolution", $"{size.x} × {size.y}", d =>
            FoxGraphics.Display(sizes[Next(Array.IndexOf(sizes, size), d, sizes.Length)], modes[mode]));
        Row("Mode", T(names[mode]), d => FoxGraphics.Display(size, modes[Next(mode, d, modes.Length)]));
        Row("Limit", FoxGraphics.Sync ? T("Sync") : limit < 0 ? T("Unlimited") : limit.ToString(), d =>
            FoxGraphics.FrameRate(limits[Next(Array.IndexOf(limits, limit), d, limits.Length)], false));
        Row("Sync", State(FoxGraphics.Sync), _ => FoxGraphics.FrameRate(limit, !FoxGraphics.Sync));
        Row("Visuals", State(FoxGraphics.Effects), _ => FoxGraphics.ToggleEffects());
        Row("Shake", State(FoxGraphics.Shake), _ => FoxGraphics.ToggleShake());
        Row("Counter", State(FoxGraphics.Counter), _ => FoxGraphics.ToggleCounter());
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
        shade?.RemoveFromHierarchy();
        shade = null;
        if (backdrop == null) return;
        backdrop.Release();
        Destroy(backdrop);
        backdrop = null;
    }

    public static void HideForLoading()
    {
        if (!current) return;
        current.loading = true;
        current.root.style.display = DisplayStyle.None;
    }

    void OnDestroy()
    {
        if (current != this) return;
        if (open) Time.timeScale = speed;
        current = null;
        ClearBackdrop();
        Destroy(blur);
        Destroy(panel);
    }
}
