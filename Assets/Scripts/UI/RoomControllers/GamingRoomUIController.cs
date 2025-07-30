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
        // var renderer = gameObject.GetComponent<Renderer>();
        // renderer.sortingLayerName = "Foreground";
        // renderer.sortingOrder = 10;
        //
        // var mainCamera = Camera.main;
        //
        // uiDocument.panelSettings.SetScreenToPanelSpaceFunction(screenPosition =>
        // {
        //     var invalidPosition = new Vector2(float.NaN, float.NaN);
        //
        //     var cameraRay = mainCamera.ScreenPointToRay(Input.mousePosition);
        //
        //     RaycastHit hit;
        //     if (!Physics.Raycast(cameraRay, out hit, 100f, LayerMask.GetMask("UI")))
        //     {
        //         return invalidPosition;
        //     }
        //
        //     Vector2 pixelUV = hit.textureCoord;
        //
        //     pixelUV.y = 1 - pixelUV.y;
        //     pixelUV.x *= uiDocument.panelSettings.targetTexture.width;
        //     pixelUV.y *= uiDocument.panelSettings.targetTexture.height;
        //
        //     return pixelUV;
        // });

        // gamePanelContainer = uiDocument.rootVisualElement.Q<VisualElement>("GamePanel");
        gamePanelContainer = uiDocument.rootVisualElement.Q<VisualElement>("unity-content-container");
        Debug.Log(gamePanelContainer.name);
        FillMinigames();
        categoryScrollController.SetupScrollView();
        //CursorController.Instance.SetupUIElements(uiDocument);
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