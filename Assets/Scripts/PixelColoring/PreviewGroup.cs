using System;
using UnityEngine;

namespace PixelColoring
{
    public class PreviewGroup : MonoBehaviour
    {
        struct SavedTransformData
        {
            public Vector2 anchoredPosition;
            public Quaternion rotation;
            public Vector3 scale;

            public SavedTransformData(Vector2 anchoredPosition, Quaternion rotation, Vector3 scale)
            {
                this.anchoredPosition = anchoredPosition;
                this.rotation = rotation;
                this.scale = scale;
            }
        }

        public RectTransform landscapeBase;
        public RectTransform verticalBase;
        public RectTransform squareBase;


        SavedTransformData landscape;
        SavedTransformData vertical;
        SavedTransformData square;

        void Awake()
        {
            landscape = CopyRectTransform(landscapeBase);
            vertical = CopyRectTransform(verticalBase);
            square = CopyRectTransform(squareBase);

            Destroy(landscapeBase.gameObject);
            Destroy(verticalBase.gameObject);
            Destroy(squareBase.gameObject);
        }

        public void SetPreview(GameObject preview, ImageAspectType aspect)
        {
            preview.transform.SetParent(transform);
            RectTransform previewRect = preview.GetComponent<RectTransform>();

            SavedTransformData baseTransform = aspect switch
            {
                ImageAspectType.Square => square,
                ImageAspectType.Landscape => landscape,
                ImageAspectType.Vertical => vertical,
                _ => throw new ArgumentOutOfRangeException(nameof(aspect), aspect, null)
            };

            previewRect.anchoredPosition = baseTransform.anchoredPosition;
            previewRect.localScale = baseTransform.scale;
            previewRect.rotation = baseTransform.rotation;
            preview.GetComponent<PreviewPanel>().Reset();
        }

        SavedTransformData CopyRectTransform(RectTransform rectTrans)
        {
            if (rectTrans == null) throw new ArgumentNullException(nameof(rectTrans));

            return new SavedTransformData(rectTrans.anchoredPosition, rectTrans.localRotation, rectTrans.localScale);
        }
    }
}