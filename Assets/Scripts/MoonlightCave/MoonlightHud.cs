using System;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class MoonlightHud : MonoBehaviour
{
    const string RecordKey = "MoonlightCave.HighScore";
    const int CoinsPerPoint = 1;

    UIDocument document;
    PanelSettings panelSettings;
    VisualElement root;
    VisualElement ready;
    VisualElement results;
    VisualElement pauseMenu;
    Button pauseButton;
    Label scoreLabel;
    Label startRecord;
    Label finalRecord;
    Label finalScore;
    Label rewardLabel;

    int record;
    int shownScore = -1;
    bool roundSettled;
    bool exiting;

    public Action Retry;
    public Action TogglePause;

    public bool BlocksInput
    {
        get
        {
            if (exiting)
                return true;

            var panel = root?.panel;
            if (panel == null)
                return false;

            Vector2 screenPosition = Input.mousePosition;
            screenPosition.y = Screen.height - screenPosition.y;
            var target = panel.Pick(RuntimePanelUtils.ScreenToPanel(panel, screenPosition));
            while (target != null)
            {
                if (target is Button)
                    return true;

                target = target.parent;
            }

            return false;
        }
    }

    void Awake()
    {
        record = PlayerPrefs.GetInt(RecordKey);
        panelSettings = Instantiate(Resources.Load<PanelSettings>("MoonlightHudPanel"));
        panelSettings.sortingOrder = 20;
        var ui = new GameObject("Moonlight Cave HUD");
        ui.transform.SetParent(transform, false);
        document = ui.AddComponent<UIDocument>();
        document.panelSettings = panelSettings;

        root = document.rootVisualElement;
        root.pickingMode = PickingMode.Ignore;
        root.AddToClassList("moonlight-hud");
        root.styleSheets.Add(Resources.Load<StyleSheet>("MoonlightHud"));

        var title = Inset(root, "moonlight-top");
        scoreLabel = Text(title, "0", "moonlight-score");
        pauseButton = ActionButton(root, Caption("Pause"), () => TogglePause?.Invoke(), "moonlight-pause");

        ready = Inset(root, "moonlight-ready");
        Text(ready, LocalizationHelper.GetLocalizedString("Main", "Minigames.MoonlightCave"), "moonlight-heading");
        startRecord = Text(ready, "", "moonlight-record");
        var keys = Inset(ready, "moonlight-row");
        Text(keys, Caption("Space"), "moonlight-key");
        Text(keys, Caption("W"), "moonlight-key");
        Text(keys, Caption("LeftClick"), "moonlight-key");
        Text(ready, Caption("StartHint"), "moonlight-note");
        ActionButton(ready, Caption("Quit"), Exit, "moonlight-secondary");

        results = Inset(root, "moonlight-dialog");
        Text(results, Caption("Result"), "moonlight-heading");
        finalScore = Text(results, "", "moonlight-note");
        finalRecord = Text(results, "", "moonlight-record");
        rewardLabel = Text(results, "", "moonlight-reward");
        var resultActions = Inset(results, "moonlight-row");
        ActionButton(resultActions, Caption("Retry"), () => Retry?.Invoke());
        ActionButton(resultActions, Caption("Quit"), Exit, "moonlight-secondary");

        pauseMenu = Inset(root, "moonlight-dialog");
        Text(pauseMenu, Caption("Paused"), "moonlight-heading");
        var pauseActions = Inset(pauseMenu, "moonlight-row");
        ActionButton(pauseActions, Caption("Resume"), () => TogglePause?.Invoke());
        ActionButton(pauseActions, Caption("Quit"), Exit, "moonlight-secondary");

        Ready();
    }

    public void Ready()
    {
        roundSettled = false;
        SetScore(0);
        startRecord.text = Caption("Record", record);
        Show(ready, true);
        Show(results, false);
        Show(pauseMenu, false);
        Show(pauseButton, false);
    }

    public void Playing(int score)
    {
        SetScore(score);
        Show(ready, false);
        Show(results, false);
        Show(pauseButton, true);
    }

    public void Dead(int score)
    {
        if (roundSettled)
            return;

        roundSettled = true;
        SetScore(score);
        if (score > record)
        {
            record = score;
            PlayerPrefs.SetInt(RecordKey, record);
            PlayerPrefs.Save();
        }

        finalScore.text = Caption("Points", score);
        finalRecord.text = Caption("Record", record);
        rewardLabel.text = Caption("Coins", AwardCoins(score * CoinsPerPoint));
        Show(ready, false);
        Show(results, true);
        Show(pauseButton, false);
        Show(pauseMenu, false);
    }

    public void Pause(bool paused)
    {
        Show(pauseMenu, paused);
        Show(pauseButton, !paused);
    }

    public void Exit()
    {
        if (exiting || AsyncLoader.Instance == null)
            return;

        exiting = true;
        document.enabled = false;
        AsyncLoader.Instance.LoadLevel(SceneNames.MainScene);
    }

    void OnDestroy()
    {
        if (panelSettings != null)
            Destroy(panelSettings);
    }

    void SetScore(int score)
    {
        if (shownScore == score)
            return;

        shownScore = score;
        scoreLabel.text = score.ToString("N0");
    }

    static int AwardCoins(int coins)
    {
        if (coins == 0)
            return 0;

        try
        {
            var stats = new PetStatsHelper();
            stats.PetStatValues.Money += coins;
            stats.Save();
            return coins;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Moonlight Cave reward unavailable: {exception.Message}");
            return 0;
        }
    }

    static string Caption(string key, params object[] arguments) =>
        LocalizationHelper.GetLocalizedString("Main", "MoonlightCave." + key, arguments);

    static void Show(VisualElement element, bool visible)
    {
        element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    static VisualElement Inset(VisualElement parent, string className)
    {
        var element = new VisualElement { pickingMode = PickingMode.Ignore };
        element.AddToClassList(className);
        parent.Add(element);
        return element;
    }

    static Label Text(VisualElement parent, string text, string className)
    {
        var label = new Label(text) { pickingMode = PickingMode.Ignore };
        label.AddToClassList(className);
        parent.Add(label);
        return label;
    }

    static Button ActionButton(VisualElement parent, string text, Action action, string className = null)
    {
        var button = new Button(action) { text = text, focusable = false };
        button.AddToClassList("moonlight-action");
        if (className != null)
            button.AddToClassList(className);

        parent.Add(button);
        return button;
    }
}
