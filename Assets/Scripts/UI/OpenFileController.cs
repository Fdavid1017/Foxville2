using System;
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
        
        Debug.Log("Selected: " + paths[0]);
        onSelected?.Invoke(paths[0]);
    }
}