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
        public PreviewGroup[] previewGroups;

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

        public void FillPage(IEnumerable<MapDataMinimal> mapData)
        {
            MapDataMinimal[] mapDataMinimals = mapData as MapDataMinimal[] ?? mapData.ToArray();

            for (var i = 0; i < mapDataMinimals.Length; i++)
            {
                MapDataMinimal map = mapDataMinimals[i];
                ImageAspectType aspect = Texture2dHelper.GetAspectType(map.Width, map.Height);
                GameObject prefab = GetPrefab(aspect);
                GameObject instance = Instantiate(prefab);

                var panel = instance.GetComponent<PreviewPanel>();
                if (panel is null)
                    throw new Exception($"Could not find PreviewPanel component on {instance}");

                bool vertical = Texture2dHelper.GetAspectType(map.PixelatedImage.width, map.PixelatedImage.height) ==
                                ImageAspectType.Vertical;
                Texture2D texture = map.PixelatedImage;
                if (vertical)
                {
                    texture = Texture2dHelper.GetCopy(map.PixelatedImage);
                    texture = Texture2dHelper.Rotate90(texture);
                }

                panel.SetupPreview(map, texture);
                panel.OnSelected.AddListener(MapLoadController.Instance.OnMapSelected);
                previewGroups[i].gameObject.SetActive(true);
                previewGroups[i].SetPreview(instance, aspect);
            }

            for (int i = mapDataMinimals.Length; i < previewGroups.Length; i++)
            {
                previewGroups[i].gameObject.SetActive(false);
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