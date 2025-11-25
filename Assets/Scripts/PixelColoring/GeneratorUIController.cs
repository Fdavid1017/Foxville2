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

        Dictionary<QuantizationType, (Texture2D pixelatedImage, List<PixelColors> palette)> _pixelatedImages = new()
        {
            { QuantizationType.Simple, (null, null) },
            { QuantizationType.KMeans, (null, null) },
            { QuantizationType.Octree, (null, null) },
            { QuantizationType.MedianCut, (null, null) }
        };

        void Awake()
        {
            _debouncer = new Debouncer(1000, PixelizeImage);

            colorPaletteBar.onValueChanged.AddListener((_) => _debouncer.Call());
            pixelSizeBar.onValueChanged.AddListener((_) => _debouncer.Call());

            PreviewPanel.OnSelected.AddListener(StartGame);
        }

        public void OnImageSelected(string path)
        {
            _imagePath = path;
            _originalImage = Texture2dHelper.LoadToTexture2d(path);
            SetRawImageWithFit(defaultImagePreview, _originalImage);
            _debouncer.Call();
        }

        void SetRawImageWithFit(RawImage target, Texture2D tex)
        {
            if (target == null)
                throw new ArgumentNullException(nameof(target));

            if (tex == null)
                throw new ArgumentNullException(nameof(tex));

            target.texture = tex;
            target.color = Color.white;

            RectTransform rt = target.rectTransform;

            float maxW = rt.sizeDelta.x;
            float maxH = rt.sizeDelta.y;

            float imgW = tex.width;
            float imgH = tex.height;

            float scale = Mathf.Min(maxW / imgW, maxH / imgH);

            float newW = imgW * scale;
            float newH = imgH * scale;

            rt.sizeDelta = new Vector2(newW, newH);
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

            RawImage GetPreviewPanel(int index)
            {
                return previewParent.transform.GetChild(index).GetComponentInChildren<RawImage>();
            }
        }

        IEnumerator GenerateImage(QuantizationType quantizationType, Texture2D texture, RawImage displayImage,
            bool rotate = false)
        {
            var pixelatedImage = MethodMeasure.MeasureExecutionTime(() => Pixelate.Convert(texture,
                    texture.width / BlockSize,
                    texture.height / BlockSize,
                    quantizationType, PaletteLimit),
                $"{quantizationType}.Convert");

            Texture2D copyTexture = Texture2dHelper.GetCopy(pixelatedImage.pixelatedImage);
            if (rotate)
            {
                copyTexture = Texture2dHelper.Rotate90(copyTexture);
            }

            _pixelatedImages[quantizationType] = pixelatedImage;
            SetRawImageWithFit(displayImage, copyTexture);
            displayImage.color = Color.white;
            displayImage.transform.parent.GetComponent<PreviewPanel>().type = quantizationType;

            yield return null;
        }

        void StartGame(QuantizationType quantizationType)
        {
            Debug.Log("Start Game");
            var selected = _pixelatedImages[quantizationType];
            int cellSize = pixelSizeBar.Value;
            MapData mapData = new()
            {
                MapName = Path.GetFileNameWithoutExtension(_imagePath),
                CellSize = cellSize,
                Height = selected.pixelatedImage.height / cellSize,
                Width = selected.pixelatedImage.width / cellSize,

                PixelatedImage = selected.pixelatedImage,
                Palette = selected.palette
            };

            GameManager.Instance.StartGame(mapData);
        }
    }
}