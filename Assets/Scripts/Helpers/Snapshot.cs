using System;
using SaintsField;
using UnityEngine;

public class Snapshot : MonoBehaviour
{
    [InfoBox(
        "Használat: Tegyél egy UISnapshot komponenst egy GameObjectre.\nÁllítsd be:\nCamera → amely a UI-t látja\n" +
        "RenderTexture → a kívánt méretben\nInspectorban a komponens alatt megjelenik a Save as PNG gomb\nGombra katt → megnyílik a fájlválasztó → mentés")]
    public Camera captureCamera;

    public RenderTexture renderTexture;

    public void SavePNG(string path)
    {
        if (captureCamera == null || renderTexture == null)
        {
            Debug.LogError("Camera or RenderTexture missing");
            return;
        }

        var previousTarget = captureCamera.targetTexture;
        var previousActive = RenderTexture.active;
        Texture2D texture = null;
        try
        {
            captureCamera.targetTexture = renderTexture;
            captureCamera.Render();
            RenderTexture.active = renderTexture;
            texture = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, false);
            texture.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
            texture.Apply();
            System.IO.File.WriteAllBytes(path, texture.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active = previousActive;
            captureCamera.targetTexture = previousTarget;
            if (Application.isPlaying) Destroy(texture);
            else DestroyImmediate(texture);
        }

        Debug.Log("Saved: " + path);
    }
}
