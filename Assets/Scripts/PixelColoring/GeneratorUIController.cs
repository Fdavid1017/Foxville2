using System;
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
        public GameObject horizontalPreviews;

        Debouncer _debouncer;

        [CanBeNull]
        Texture2D originalImage = null;

        void Awake()
        {
            _debouncer = new Debouncer(500, PixelizeImage);

            colorPaletteBar.onValueChanged.AddListener((_) => _debouncer.Call());
            pixelSizeBar.onValueChanged.AddListener((_) => _debouncer.Call());
        }

        public void OnImageSelected(string path)
        {
            originalImage = OpenFileController.LoadToTexture2d(path);
            SetRawImageWithFit(defaultImagePreview, originalImage);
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
            if (originalImage == null)
                return;

            Debug.Log("Generate");
        }
    }
}