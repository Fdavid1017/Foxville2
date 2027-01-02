using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PixelColoring
{
    public class WorkshopBoard : MonoBehaviour
    {

        [SerializeField] TMP_Text progressText;
        [SerializeField] Image progressFill;
        float nextUpdate;
        [SerializeField] RectTransform rootRect;
        Rect lastViewport;

        void UpdateViewport()
        {
            if (rootRect == null || Screen.width == 0 || Screen.height == 0) return;
            Vector3[] corners = new Vector3[4];
            rootRect.GetWorldCorners(corners);
            Vector2 bottomLeft = RectTransformUtility.WorldToScreenPoint(null, corners[0]);
            Vector2 topRight = RectTransformUtility.WorldToScreenPoint(null, corners[2]);
            float width = topRight.x - bottomLeft.x;
            float height = topRight.y - bottomLeft.y;
            Rect viewportRect = new Rect(
                (bottomLeft.x + width * 150 / 1600) / Screen.width,
                (bottomLeft.y + height * 135 / 900) / Screen.height,
                width * 1300 / 1600 / Screen.width,
                height * 605 / 900 / Screen.height);
            if (viewportRect == lastViewport) return;
            lastViewport = viewportRect;
            CameraController cameraController = Camera.main != null ? Camera.main.GetComponent<CameraController>() : null;
            if (cameraController == null) return;
            cameraController.ConfigureViewport(viewportRect);
            if (PixelArtController.Instance != null && PixelArtController.Instance.mapBounds.size.y > 0)
                cameraController.FitMap(PixelArtController.Instance.mapBounds);
        }

        void Update()
        {
            UpdateViewport();
            if (!progressText.gameObject.activeInHierarchy || Time.unscaledTime < nextUpdate) return;
            nextUpdate = Time.unscaledTime + .3f;
            MapData map = PixelArtController.Instance != null ? PixelArtController.Instance.MapData : null;
            if (map?.Pixels == null || progressText == null) return;
            int total = 0;
            int colored = 0;
            foreach (var group in map.Pixels.Values)
            {
                total += group.Count;
                foreach (Pixel pixel in group)
                    if (pixel.Colored) colored++;
            }
            float fraction = total == 0 ? 0 : (float)colored / total;
            progressText.text = WorkshopUI.T("progress", Mathf.FloorToInt(fraction * 100));
            progressFill.enabled = fraction > 0;
            progressFill.rectTransform.anchorMax = new Vector2(fraction, 1);
        }
    }
}
