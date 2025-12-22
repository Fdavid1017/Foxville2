using System;
using System.Collections.Generic;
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
        public CompletedUiController completedUiController;
        public string[] baseMapNames;


        List<string> _mapFiles;
        int currentPage = 0;

        void Start()
        {
            if (!Directory.Exists(MapData.MapsBaseLocation))
                return;

            _mapFiles = Directory
                .EnumerateFiles(MapData.MapsBaseLocation, $"*.{MapData.MapExtension}",
                    SearchOption.TopDirectoryOnly)
                .Select(file => new FileInfo(file))
                .OrderByDescending(fileInfo => fileInfo.LastWriteTime)
                .Select(fileInfo => fileInfo.FullName)
                .ToList();

            List<string> baseMaps = baseMapNames
                .Where(map =>
                    !_mapFiles.Any(x =>
                        Path.GetFileNameWithoutExtension(x)
                            .Equals(map, StringComparison.OrdinalIgnoreCase))
                ).Select(x => $"{Application.streamingAssetsPath}/PixelColoringMaps/{x}.json")
                .ToList();

            _mapFiles.AddRange(baseMaps);

            Debug.Log($"Found maps: {_mapFiles.Count}, with {baseMaps.Count} added base maps.");

            ShowPreviews(currentPage);
        }

        void ShowPreviews(int page)
        {
            if (page < 0)
            {
                Debug.LogError($"Page {page} is negative");
                return;
            }

            if (page * maxItemOnPage > _mapFiles.Count)
            {
                Debug.LogError($"{page * maxItemOnPage} is more than {_mapFiles.Count}");
                return;
            }

            currentPage = page;
            var toShow = _mapFiles.Skip(page * maxItemOnPage)
                .Take(maxItemOnPage)
                .ToArray();

            var mapData = toShow.Select(path => JsonConvert.DeserializeObject<MapData>(File.ReadAllText(path)))
                .ToArray();

            foreach (MapData mapDataMinimal in mapData)
            {
                mapDataMinimal.PixelatedImage = mapDataMinimal.ReconstructTexture();
            }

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


        public void OnMapSelected(MapData mapData)
        {
            Debug.Log($"Selected Map: {mapData.MapName}");

            if (mapData.Completed)
            {
                completedUiController.gameObject.SetActive(true);
                completedUiController.Setup(mapData.PixelatedImage, mapData.MapName);
            }
            else
            {
                GameManager.Instance.StartGame(mapData);
            }
        }
    }
}