using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
[DefaultExecutionOrder(-1)]
public sealed class MoonlightHud : MonoBehaviour
{
    const string RecordKey = "MoonlightCave.HighScore";
    MinigameRewardConfig.ScoreReward reward;

    UIDocument document;
    VisualElement root;
    VisualElement ready;
    VisualElement results;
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

    void Start()
    {
        var config = new MinigameRewardConfig();
        config.Load();
        reward = config.MoonlightCave;
        record = PlayerPrefs.GetInt(RecordKey);
        document = GetComponent<UIDocument>();
        root = document.rootVisualElement;
        root.pickingMode = PickingMode.Ignore;
        root.Q("hud").parent.pickingMode = PickingMode.Ignore;

        scoreLabel = root.Q<Label>("score");
        ready = root.Q("ready");
        root.Q<Label>("title").text = LocalizationHelper.GetLocalizedString("Main", "Minigames.MoonlightCave");
        startRecord = ready.Q<Label>("start-record");
        ready.Q<Label>("space").text = Caption("Space");
        ready.Q<Label>("w").text = Caption("W");
        ready.Q<Label>("click").text = Caption("LeftClick");
        ready.Q<Label>("start-hint").text = Caption("StartHint");
        BindAction(ready, "ready-quit", "Quit", Exit);

        results = root.Q("results");
        results.Q<Label>("result-title").text = Caption("Result");
        finalScore = results.Q<Label>("final-score");
        finalRecord = results.Q<Label>("final-record");
        rewardLabel = results.Q<Label>("reward");
        BindAction(results, "retry", "Retry", () => Retry?.Invoke());
        BindAction(results, "results-quit", "Quit", Exit);

        Ready();
    }

    public void Ready()
    {
        roundSettled = false;
        SetScore(0);
        startRecord.text = Caption("Record", record);
        Show(ready, true);
        Show(results, false);
    }

    public void Playing(int score)
    {
        SetScore(score);
        Show(ready, false);
        Show(results, false);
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
        int coins = PetStatsHelper.AwardMoney(reward?.CoinsForScore(score) ?? 0);
        rewardLabel.text = LocalizationHelper.GetLocalizedString("Main", "Minigames.CoinsEarned", coins);
        Show(ready, false);
        Show(results, true);
        UI.InteractionAppearance.Play(results);
    }

    public void Exit()
    {
        if (exiting || AsyncLoader.Instance == null)
            return;

        exiting = true;
        document.enabled = false;
        AsyncLoader.Instance.LoadLevel(SceneNames.MainScene);
    }

    void SetScore(int score)
    {
        if (shownScore == score)
            return;

        shownScore = score;
        scoreLabel.text = score.ToString("N0");
    }

    static string Caption(string key, params object[] arguments) =>
        LocalizationHelper.GetLocalizedString("Main", "MoonlightCave." + key, arguments);

    static void Show(VisualElement element, bool visible)
    {
        element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    static void BindAction(VisualElement parent, string name, string key, Action action)
    {
        var button = parent.Q<Button>(name);
        button.text = Caption(key);
        button.clicked += action;
    }
}
