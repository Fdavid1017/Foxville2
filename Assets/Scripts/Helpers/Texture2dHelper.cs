using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public static class Texture2dHelper
{
    /// <summary>
    ///     Loads the image from the given path to a <code>Texture2D</code>
    /// </summary>
    /// <param name="path">Path of the image</param>
    /// <returns>Loaded Image</returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="FileNotFoundException"></exception>
    /// <exception cref="FileLoadException"></exception>
    public static Texture2D LoadToTexture2d(string path)
    {
        if (string.IsNullOrEmpty(path))
            throw new ArgumentNullException(nameof(path));

        if (!File.Exists(path))
            throw new FileNotFoundException("File not found", path);

        byte[] bytes = File.ReadAllBytes(path);
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        bool ok = tex.LoadImage(bytes);

        return ok ? tex : throw new FileLoadException("Failed to load image");
    }

    public static ImageAspectType GetAspectType(Texture2D tex, float bias = 0.05f)
    {
        return tex == null ? ImageAspectType.Square : GetAspectType(tex.width, tex.height, bias);
    }

    public static ImageAspectType GetAspectType(float w, float h, float bias = 0.05f)
    {
        if (h == 0)
            return ImageAspectType.Square;

        float ratio = w / h;

        // Square: ~1:1 arány tűréshatárral
        if (ratio >= 1f - bias && ratio <= 1f + bias)
            return ImageAspectType.Square;

        // Landscape: szélesebb, mint magas
        if (ratio > 1f)
            return ImageAspectType.Landscape;

        // Vertical: magasabb, mint széles
        return ImageAspectType.Vertical;
    }

    public static Texture2D Rotate90(Texture2D src, bool left = true)
    {
        int w = src.width;
        int h = src.height;

        Texture2D dst = new Texture2D(h, w, src.format, false)
        {
            filterMode = src.filterMode
        };

        Color32[] srcPx = src.GetPixels32();
        Color32[] dstPx = new Color32[srcPx.Length];

        // left:  (x,y) -> (y, w-1-x)
        // right: (x,y) -> (h-1-y, x)

        int i = 0;
        for (int y = 0; y < h; y++)
        {
            int row = y * w;
            for (int x = 0; x < w; x++, i++)
            {
                if (left)
                {
                    int nx = y;
                    int ny = w - 1 - x;
                    dstPx[ny * h + nx] = srcPx[i];
                }
                else
                {
                    int nx = h - 1 - y;
                    int ny = x;
                    dstPx[ny * h + nx] = srcPx[i];
                }
            }
        }

        dst.SetPixels32(dstPx);
        dst.Apply(false);
        return dst;
    }

    public static Texture2D GetCopy(Texture2D originalTexture)
    {
        Texture2D copyTexture = new Texture2D(originalTexture.width, originalTexture.height);
        copyTexture.SetPixels(originalTexture.GetPixels());
        copyTexture.Apply();
        return copyTexture;
    }

    public static void SetRawImageWithFit(RawImage target, Texture2D tex)
    {
        if (target == null)
            throw new ArgumentNullException(nameof(target));

        if (tex == null)
            throw new ArgumentNullException(nameof(tex));

        target.texture = tex;
        target.color = Color.white;

        RectTransform rt = target.rectTransform;

        float maxW = rt.sizeDelta.x;
        float maxH = rt.sizeDelta.y;

        float imgW = tex.width;
        float imgH = tex.height;

        float scale = Mathf.Min(maxW / imgW, maxH / imgH);

        float newW = imgW * scale;
        float newH = imgH * scale;

        rt.sizeDelta = new Vector2(newW, newH);
    }

    public static void ExportTextureAsPng(Texture2D texture, string path)
    {
        if (texture == null)
            throw new ArgumentNullException(nameof(texture));

        if (string.IsNullOrEmpty(path))
            throw new ArgumentNullException(nameof(path));

        byte[] pngData = texture.EncodeToPNG();
        File.WriteAllBytes(path, pngData);
    }
}