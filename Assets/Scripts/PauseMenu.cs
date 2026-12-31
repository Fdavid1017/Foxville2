using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

[DefaultExecutionOrder(-500)]
public sealed class PauseMenu : MonoBehaviour
{
    static readonly string[] Scenes = { "MainScene", "Hangman", "TicTacToe", "PixelColoring",
        "FoxRunner", "MoonlightCave", "RockPaperScissors", "Moonhopp", "FoxSorting" };
    static readonly string[] Colors = { "#ffad54", "#abd870", "#69d5ff", "#ff96c6",
        "#ffce54", "#50e4db", "#ff946c", "#c5a6ff", "#e7bb67" };

    static PauseMenu current;
    public static bool Blocked => current && (current.open || current.loading || current.closedFrame == Time.frameCount);

    PanelSettings panel;
    VisualElement root, shade, actions;
    Button launcher;
    FoxSortingGame sorting;
    Color accent;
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
        ColorUtility.TryParseHtmlString(Colors[tile], out accent);
        panel = Instantiate(Resources.Load<PanelSettings>("MoonlightHudPanel"));
        panel.sortingOrder = 900;
        var document = gameObject.AddComponent<UIDocument>();
        document.panelSettings = panel;
        root = document.rootVisualElement;
        root.pickingMode = PickingMode.Ignore;
        root.styleSheets.Add(Resources.Load<StyleSheet>("PauseMenu"));
        root.AddToClassList(tile == 0 ? "home" : "arcade");
        if (tile == 5 || sorting) return;
        launcher = new Button(Open) { name = "pause" };
        launcher.style.backgroundColor = accent;
        launcher.Add(new VisualElement());
        launcher.Add(new VisualElement());
        launcher.RegisterCallback<PointerDownEvent>(_ => Open());
        root.Add(launcher);
    }

    void Update()
    {
        if (loading || saving || closedFrame == Time.frameCount) return;
        if (!Input.GetKeyDown(KeyCode.Escape)) return;
        if (open) back();
        else if (!sorting || !sorting.HasPanel) Open();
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
        shade = new VisualElement { name = "shade", focusable = true };
        root.Add(shade);
        var card = new VisualElement { name = "card" };
        shade.Add(card);
        var art = new Image { image = Resources.Load<Texture2D>("PauseArt"), name = "art" };
        art.uv = new Rect((tile % 3 + .015f) / 3, (2 - tile / 3 + .015f) / 3, .97f / 3, .97f / 3);
        card.Add(art);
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
        var button = new Button(() =>
        {
            if (saving || loading) return;
            FoxAudio.Play(FoxAudio.Cue.Tap);
            callback();
        }) { text = T(key) };
        if (primary) button.style.backgroundColor = accent;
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
        Choice("Exit", Confirm).AddToClassList("quit");
    }

    void Confirm()
    {
        Page("Confirm", Menu);
        Choice("Cancel", Menu, true);
        Choice("Exit", () => Leave(true)).AddToClassList("quit");
    }

    void Settings()
    {
        Page("Settings", Menu);
        var tabs = new TabView();
        var sound = new Tab(T("Audio"));
        tabs.Add(sound);
        actions.Add(tabs);
        Volume(sound, true);
        Volume(sound, false);
        Choice("Back", Menu, true);
    }

    void Volume(Tab tab, bool music)
    {
        var caption = new Label();
        var slider = new SliderInt(0, 100);
        string label = T(music ? "Music" : "Effects");
        slider.value = Mathf.RoundToInt((music ? FoxAudio.Music : FoxAudio.Effects) * 100);
        caption.text = $"{label}   {slider.value}%";
        slider.RegisterValueChangedCallback(evt =>
        {
            FoxAudio.SetVolume(music, evt.newValue / 100f);
            caption.text = $"{label}   {evt.newValue}%";
            if (!music) FoxAudio.Play(FoxAudio.Cue.Tap, .55f, .15f);
        });
        tab.Add(caption);
        tab.Add(slider);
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
        shade.RemoveFromHierarchy();
        if (launcher != null) launcher.style.display = DisplayStyle.Flex;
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
        Destroy(panel);
    }
}
