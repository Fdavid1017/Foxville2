using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace PixelColoring
{
    internal sealed class WorkshopGalleryCard : MonoBehaviour
    {
        [SerializeField] Button button;
        [SerializeField] Sprite completedFrame;
        [SerializeField] RawImage preview;
        [SerializeField] AspectRatioFitter aspect;
        [SerializeField] GameObject completedBadge;
        [SerializeField] GameObject progressBadge;
        [SerializeField] TMP_Text percentage;
        [SerializeField] RectTransform fill;

        internal void Bind(Texture image, bool completed, float progress, UnityAction open)
        {
            preview.texture = image;
            aspect.aspectRatio = image.width / (float)image.height;
            button.onClick.AddListener(open);
            completedBadge.SetActive(completed);
            progressBadge.SetActive(!completed);
            if (completed)
            {
                ((Image)button.targetGraphic).sprite = completedFrame;
                return;
            }

            percentage.text = Mathf.RoundToInt(progress * 100) + "%";
            var size = fill.sizeDelta;
            size.x = (((RectTransform)fill.parent).rect.width - 2 * fill.anchoredPosition.x) * progress;
            fill.sizeDelta = size;
        }
    }
}
