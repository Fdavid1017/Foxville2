using System;
using System.IO;
using System.Linq;
using AYellowpaper.SerializedCollections;
using SFB;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class OpenFileController : MonoBehaviour, IPointerClickHandler
{
    [SerializedDictionary("Name", "Extensions")]
    public SerializedDictionary<string, string[]> filters = new();

    public UnityEvent<string> onSelected;

    public void OnPointerClick(PointerEventData _)
    {
        var extensions = filters.Select(x => new ExtensionFilter { Name = x.Key, Extensions = x.Value }).ToArray();

        var paths = StandaloneFileBrowser.OpenFilePanel("Open Image", "", extensions, false);

        if (paths.Length == 0)
            return;

        onSelected?.Invoke(paths[0]);
    }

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
}