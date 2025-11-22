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

        if (paths.Length == 0 || string.IsNullOrEmpty(paths[0]))
            return;

        onSelected?.Invoke(paths[0]);
    }
}