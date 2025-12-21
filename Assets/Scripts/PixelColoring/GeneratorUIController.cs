using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace PixelColoring
{
    public class GeneratorUIController : MonoBehaviour
    {
        public RawImage defaultImagePreview;
        public PixelProgressBarController colorPaletteBar;
        public PixelProgressBarController pixelSizeBar;

        [Header("Previews")]
        public GameObject squarePreviews;

        public GameObject landscapePreviews;
        public GameObject verticalPreviews;

        Debouncer _debouncer;

        [CanBeNull]
        Texture2D _originalImage = null;

        string _imagePath;

        int BlockSize => pixelSizeBar.Value;
        int PaletteLimit => colorPaletteBar.Value;

        const int MaxImageSize = 1000;

        void Awake()
        {
            _debouncer = new Debouncer(1000, PixelizeImage);

            colorPaletteBar.onValueChanged.AddListener((_) => _debouncer.Call());
            pixelSizeBar.onValueChanged.AddListener((_) => _debouncer.Call());
        }

        public void OnImageSelected(string path)
        {
            _imagePath = path;
            _originalImage = Texture2dHelper.LoadToTexture2d(path);

            if (_originalImage is null)
                return;

            if (_originalImage.width > MaxImageSize || _originalImage.height > MaxImageSize)
                TextureScaler.ScaleKeepAspect(_originalImage, MaxImageSize, MaxImageSize);
            Texture2dHelper.SetRawImageWithFit(defaultImagePreview, _originalImage);
            _debouncer.Call();
        }

        void PixelizeImage()
        {
            if (_originalImage == null)
                return;

            var aspectRatio = Texture2dHelper.GetAspectType(_originalImage);
            GameObject previewParent = aspectRatio switch
            {
                ImageAspectType.Square => squarePreviews,
                ImageAspectType.Landscape => landscapePreviews,
                ImageAspectType.Vertical => verticalPreviews,
                _ => throw new ArgumentOutOfRangeException()
            };

            foreach (GameObject preview in new[] { squarePreviews, landscapePreviews, verticalPreviews })
            {
                preview.SetActive(false);
            }

            previewParent.SetActive(true);

            var rotate = aspectRatio == ImageAspectType.Vertical;
            StartCoroutine(GenerateImage(QuantizationType.Simple, _originalImage, GetPreviewPanel(0), rotate));
            StartCoroutine(GenerateImage(QuantizationType.KMeans, _originalImage, GetPreviewPanel(1), rotate));
            StartCoroutine(GenerateImage(QuantizationType.Octree, _originalImage, GetPreviewPanel(2), rotate));
            StartCoroutine(GenerateImage(QuantizationType.MedianCut, _originalImage, GetPreviewPanel(3), rotate));

            PreviewPanel GetPreviewPanel(int index)
            {
                return previewParent.transform.GetChild(index).GetComponentInChildren<PreviewPanel>();
            }
        }

        IEnumerator GenerateImage(QuantizationType quantizationType, Texture2D texture, PreviewPanel preview,
            bool rotate = false)
        {
            var pixelatedImage = MethodMeasure.MeasureExecutionTime(() => Pixelate.Convert(texture,
                    texture.width / BlockSize,
                    texture.height / BlockSize,
                    quantizationType,
                    PaletteLimit),
                $"{quantizationType}.Convert");

            Texture2D copyTexture = Texture2dHelper.GetCopy(pixelatedImage.pixelatedImage);
            if (rotate)
            {
                copyTexture = Texture2dHelper.Rotate90(copyTexture);
            }

            MapData mapData = new()
            {
                MapName = Path.GetFileNameWithoutExtension(_imagePath),
                CellSize = pixelSizeBar.Value,
                Height = pixelatedImage.pixelatedImage.height / pixelSizeBar.Value,
                Width = pixelatedImage.pixelatedImage.width / pixelSizeBar.Value,

                PixelatedImage = pixelatedImage.pixelatedImage,
                Pixels = pixelatedImage.palette
            };
            preview.SetupPreview(mapData, copyTexture);
            yield return null;
        }

        public void StartGame(MapData mapDataMinimal)
        {
            GameManager.Instance.StartGame(mapDataMinimal);
        }
    }
}