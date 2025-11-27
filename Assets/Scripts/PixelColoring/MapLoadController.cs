using System;
using System.IO;
using System.Linq;
using AYellowpaper.SerializedCollections;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace PixelColoring
{
    public class MapLoadController : SingletonBehaviour<MapLoadController>
    {
        [Min(1)]
        public int itemsOnPage = 1;

        [SerializedDictionary("Aspect type", "Prefabs")]
        public SerializedDictionary<ImageAspectType, GameObject[]> previews = new();

        public RectTransform[] previewPositions;

        String[] _mapFiles;
        int _currentPage = 0;

        void Start()
        {
            _mapFiles = Directory
                .EnumerateFiles(MapDataMinimal.MapsBaseLocation, $"*.{MapDataMinimal.MapExtension}",
                    SearchOption.TopDirectoryOnly)
                .Select(file => new FileInfo(file))
                .OrderByDescending(fileInfo => fileInfo.LastWriteTime)
                .Select(fileInfo => fileInfo.FullName)
                .ToArray();

            Debug.Log("Found maps: " + _mapFiles.Count());

            ShowPreviews();
        }

        void ShowPreviews()
        {
            var toShow = _mapFiles.Skip(_currentPage * itemsOnPage)
                .Take(itemsOnPage)
                .ToArray();

            foreach (var file in toShow)
            {
                MapDataMinimal data = JsonConvert.DeserializeObject<MapDataMinimal>(File.ReadAllText(file));
                ImageAspectType aspectType = Texture2dHelper.GetAspectType(data.Width, data.Height);

                Debug.Log($"{data.MapName}({data.Id}) loaded with {aspectType.ToString()} aspect");
            }
        }
    }
}