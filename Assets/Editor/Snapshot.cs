using System;
using UnityEngine;


/// <summary>
/// Használat:
/// Tegyél egy UISnapshot komponenst egy GameObjectre.
/// Állítsd be:
/// Camera → amely a UI-t látja
/// RenderTexture → a kívánt méretben
/// Inspectorban a komponens alatt megjelenik a Save as PNG gomb
/// Gombra katt → megnyílik a fájlválasztó → mentés
/// </summary>
public class Snapshot : MonoBehaviour
{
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