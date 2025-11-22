using System;
using System.Collections;
using System.Collections.Generic;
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
            _debouncer = new Debouncer(500, PixelizeImage);

            colorPaletteBar.onValueChanged.AddListener((_) => _debouncer.Call());
            pixelSizeBar.onValueChanged.AddListener((_) => _debouncer.Call());
        }

        public void OnImageSelected(string path)
        {
            _originalImage = Texture2dHelper.LoadToTexture2d(path);
            SetRawImageWithFit(defaultImagePreview, _originalImage);
            PixelizeImage();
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

            Debug.Log("Generating pixelated image");

            GameObject previewParent = Texture2dHelper.GetAspectType(_originalImage) switch
            {
                ImageAspectType.Square => squarePreviews,
                ImageAspectType.Landscape => landscapePreviews,
                ImageAspectType.Vertical => verticalPreviews,
                _ => throw new ArgumentOutOfRangeException()
            };

            StartCoroutine(GenerateImage(QuantizationType.Simple, _originalImage,
                previewParent.transform.GetChild(0).GetComponent<RawImage>()));
            StartCoroutine(GenerateImage(QuantizationType.KMeans, _originalImage,
                previewParent.transform.GetChild(1).GetComponent<RawImage>()));
            StartCoroutine(GenerateImage(QuantizationType.Octree, _originalImage,
                previewParent.transform.GetChild(2).GetComponent<RawImage>()));
            StartCoroutine(GenerateImage(QuantizationType.MedianCut, _originalImage,
                previewParent.transform.GetChild(3).GetComponent<RawImage>()));
        }

        IEnumerator GenerateImage(QuantizationType quantizationType, Texture2D texture, RawImage displayImage)
        {
            var pixelatedImage = Pixelate.Convert(texture, texture.width / BlockSize,
                texture.height / BlockSize, quantizationType, PaletteLimit);

            _pixelatedImages[quantizationType] = pixelatedImage;
            displayImage.texture = pixelatedImage.pixelatedImage;

            yield return null;
        }
    }
}