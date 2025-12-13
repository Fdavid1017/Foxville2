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

        int currentPage = 0;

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

            ShowPreviews(currentPage);
        }

        void ShowPreviews(int page)
        {
            if (page < 0)
            {
                Debug.LogError($"Page {page} is negative");
                return;
            }

            if (page * maxItemOnPage > _mapFiles.Length)
            {
                Debug.LogError($"{page * maxItemOnPage} is more than {_mapFiles.Length}");
                return;
            }

            currentPage = page;
            var toShow = _mapFiles.Skip(page * maxItemOnPage)
                .Take(maxItemOnPage)
                .ToArray();

            var mapData = toShow.Select(path => JsonConvert.DeserializeObject<MapDataMinimal>(File.ReadAllText(path)))
                .ToArray();

            pagesPreviewController.FillPage(mapData);
        }

        public void PreviousPage()
        {
            Debug.Log($"Previous page {currentPage - 1}");
            ShowPreviews(currentPage - 1);
        }

        public void NextPage()
        {
            Debug.Log($"Next page {currentPage + 1}");
            ShowPreviews(currentPage + 1);
        }
    }
}