using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace PixelColoring
{
    public class MapLoadController : SingletonBehaviour<MapLoadController>
    {
        [Min(1)]
        public int itemsOnPage = 1;

        public GameObject squarePreviewsPrefab;
        public GameObject landscapePreviewsPrefab;
        public GameObject verticalPreviewsPrefab;

        public RectTransform[] previewPositions;

        String[] mapFiles;

        void Start()
        {
            mapFiles = Directory
                .EnumerateFiles(MapData.MapsBaseLocation, $"*.{MapData.MapExtension}", SearchOption.TopDirectoryOnly)
                .ToArray();

            Debug.Log(mapFiles.Count());
        }
    }
}