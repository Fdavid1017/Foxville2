using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using JetBrains.Annotations;
using Random = UnityEngine.Random;

namespace PixelColoring
{
    public class LoadedPageController : MonoBehaviour
    {
        public RectTransform leftPageContent;
        public RectTransform rightPageContent;

        public GameObject rowPrefab;

        [Header("Card prefabs")]
        public GameObject[] squarePrefabs;

        public GameObject[] landscapePrefabs;
        public GameObject[] verticalPrefabs;

        GameObject SquarePrefab => squarePrefabs.Length > 0
            ? squarePrefabs[Random.Range(0, squarePrefabs.Length)]
            : throw new ArgumentNullException(nameof(squarePrefabs));

        GameObject LandscapePrefab => landscapePrefabs.Length > 0
            ? landscapePrefabs[Random.Range(0, landscapePrefabs.Length)]
            : throw new ArgumentNullException(nameof(landscapePrefabs));

        GameObject VerticalPrefab => verticalPrefabs.Length > 0
            ? verticalPrefabs[Random.Range(0, verticalPrefabs.Length)]
            : throw new ArgumentNullException(nameof(verticalPrefabs));

        Vector2 _leftPageSize;
        Vector2 _rightPageSize;

        [CanBeNull]
        RectTransform _currentRow = null;

        void Awake()
        {
            _leftPageSize = leftPageContent.rect.size;
            _rightPageSize = rightPageContent.rect.size;
        }

        public void FillPage(IEnumerable<ImageAspectType> mapData)
        {
            foreach (var map in mapData)
            {
            }
        }

        GameObject GetPrefab(ImageAspectType aspectType) => aspectType switch
        {
            ImageAspectType.Square => SquarePrefab,
            ImageAspectType.Landscape => LandscapePrefab,
            ImageAspectType.Vertical => VerticalPrefab,
            _ => throw new ArgumentOutOfRangeException(nameof(aspectType), aspectType, null)
        };
    }
}