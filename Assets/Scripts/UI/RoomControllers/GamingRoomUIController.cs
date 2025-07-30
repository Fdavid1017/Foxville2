using System;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class GamingRoomUIController : MonoBehaviour
{
    public ScrollViewController categoryScrollController;
    public UIDocument uiDocument;
    public VisualTreeAsset gamePanel;
    public MiniGame[] miniGames;
    public GamingRoomController roomController;

    VisualElement gamePanelContainer;

    void OnEnable()
    {
        gamePanelContainer = uiDocument.rootVisualElement.Q<VisualElement>("unity-content-container");
        uiDocument.rootVisualElement.Q<VisualElement>("CloseBtn")
            .RegisterCallback<ClickEvent>((ClickEvent evt) => { roomController.HideMinigameUI(); });

        FillMinigames();
        categoryScrollController.SetupScrollView();
        CursorController.Instance.SetupUIElements(uiDocument);
    }

    void FillMinigames()
    {
        foreach (var miniGame in miniGames)
            gamePanelContainer.Add(GenerateGamePanel(miniGame));
    }

    VisualElement GenerateGamePanel(MiniGame miniGame)
    {
        VisualElement panel = gamePanel.Instantiate();
        panel.name = miniGame.gameName;

        var cover = panel.Q<VisualElement>("Cover");
        cover.style.backgroundImage = new StyleBackground(miniGame.cover);

        var label = panel.Q<Label>("GameName");
        label.text = miniGame.gameName;


        panel.Q<VisualElement>("PlayBtn")
            .RegisterCallback<ClickEvent>((ClickEvent evt) => StartMinigame(miniGame.scene));

        return panel;
    }

    void StartMinigame(SceneField scene)
    {
        Debug.Log("Start minigame: " + scene.SceneName);
    }
}