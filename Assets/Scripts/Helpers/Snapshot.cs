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

        // Bind camera to RT
        captureCamera.targetTexture = renderTexture;

        // Force camera to render
        captureCamera.Render();

        // Read backpixels
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = renderTexture;

        Texture2D tex = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        tex.Apply();

        byte[] bytes = tex.EncodeToPNG();
        System.IO.File.WriteAllBytes(path, bytes);

        // Cleanup
        RenderTexture.active = prev;
        captureCamera.targetTexture = null;

        Debug.Log("Saved: " + path);
    }
}