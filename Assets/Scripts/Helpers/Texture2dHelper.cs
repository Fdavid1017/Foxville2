using System;
using System.IO;
using UnityEngine;

public static class Texture2dHelper
{
    /// <summary>
    /// Loads the image from the given path to a <code>Texture2D</code>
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
        if (tex == null)
            return ImageAspectType.Square;

        float w = tex.width;
        float h = tex.height;

        if (h == 0)
            return ImageAspectType.Square;

        float ratio = w / h;

        // Square: ~1:1 arány tűréshatárral
        if (ratio >= (1f - bias) && ratio <= (1f + bias))
            return ImageAspectType.Square;

        // Landscape: szélesebb, mint magas
        if (ratio > 1f)
            return ImageAspectType.Landscape;

        // Vertical: magasabb, mint széles
        return ImageAspectType.Vertical;
    }
}