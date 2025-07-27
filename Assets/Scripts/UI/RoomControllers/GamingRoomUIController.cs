using System;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Renderer))]
public class GamingRoomUIController : MonoBehaviour
{
    public UIDocument uiDocument;

    void OnEnable()
    {
        var renderer = gameObject.GetComponent<Renderer>();
        renderer.sortingLayerName = "Foreground";
        renderer.sortingOrder = 10;

        var mainCamera = Camera.main;

        uiDocument.panelSettings.SetScreenToPanelSpaceFunction(screenPosition =>
        {
            var invalidPosition = new Vector2(float.NaN, float.NaN);

            var cameraRay = mainCamera.ScreenPointToRay(Input.mousePosition);

            RaycastHit hit;
            if (!Physics.Raycast(cameraRay, out hit, 100f, LayerMask.GetMask("UI")))
            {
                return invalidPosition;
            }

            Vector2 pixelUV = hit.textureCoord;

            pixelUV.y = 1 - pixelUV.y;
            pixelUV.x *= uiDocument.panelSettings.targetTexture.width;
            pixelUV.y *= uiDocument.panelSettings.targetTexture.height;

            return pixelUV;
        });
    }

    void Start()
    {
        uiDocument.rootVisualElement.Q<VisualElement>("main").RegisterCallback<ClickEvent>((ClickEvent evt) =>
        {
            Debug.Log("CLICKED MAIN");
        });
    }
}