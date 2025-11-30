using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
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

        [CanBeNull]
        RectTransform _currentRow = null;

        public int FillPage(IEnumerable<MapDataMinimal> mapData)
        {
            MapDataMinimal[] mapDataMinimals = mapData as MapDataMinimal[] ?? mapData.ToArray();
            bool fillingLeftSide = true;
            
            
            foreach (var map in mapDataMinimals)
            {
                ImageAspectType aspect = Texture2dHelper.GetAspectType(map.Width, map.Height);
                GameObject prefab = GetPrefab(aspect);
                Vector2 prefabSize = prefab.GetComponent<RectTransform>().rect.size;
                prefabSize = aspect == ImageAspectType.Vertical ? new Vector2(prefabSize.y, prefabSize.x) : prefabSize;

                if (_currentRow is null)
                {
                    // Check is column has enough height

                    Vector2 panelSize = CurrentColumn().rect.size;
                }
                else
                {
                    // Check if row has enough width
                }
            }

            return mapDataMinimals.Count();

            RectTransform CurrentColumn() => fillingLeftSide ? leftPageContent : rightPageContent;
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