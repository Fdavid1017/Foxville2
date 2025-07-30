using System;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

//[RequireComponent(typeof(Renderer))]
public class GamingRoomUIController : MonoBehaviour
{
    public ScrollViewController categoryScrollController;
    public UIDocument uiDocument;
    public VisualTreeAsset gamePanel;
    public MiniGame[] miniGames;

    VisualElement gamePanelContainer;

    void OnEnable()
    {
        gamePanelContainer = uiDocument.rootVisualElement.Q<VisualElement>("unity-content-container");
        Debug.Log(gamePanelContainer.name);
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
        Debug.Log("Generate: " + miniGame.gameName);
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