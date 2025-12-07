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
        public int maxItemOnPage = 6;

        public LoadedPageController pagesPreviewController;

        String[] _mapFiles;
        int _itemsOffset = 0;

        void Start()
        {
            if (!Directory.Exists(MapDataMinimal.MapsBaseLocation))
                return;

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
            var t = _mapFiles.Skip(_itemsOffset);
            var toShow = t
                .Take(maxItemOnPage)
                .ToArray();

            var mapData = toShow.Select(path => JsonConvert.DeserializeObject<MapDataMinimal>(File.ReadAllText(path)))
                .ToArray();

            pagesPreviewController.FillPage(mapData);
        }
    }
}