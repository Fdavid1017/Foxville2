using System;
using UnityEngine;
using UnityEngine.UI;

namespace PixelColoring
{
    public class GeneratorUIController : MonoBehaviour
    {
        public RawImage defaultImagePreview;

        [Header("Previews")]
        public GameObject squarePreviews;

        public GameObject landscapePreviews;
        public GameObject horizontalPreviews;

        public void OnImageSelected(string path)
        {
            Texture2D image = OpenFileController.LoadToTexture2d(path);
            SetRawImageWithFit(defaultImagePreview, image);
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
    }
}