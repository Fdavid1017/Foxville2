using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PixelColoring
{
    public class WorkshopBoard : MonoBehaviour
    {
        const float PaletteY = 765;
        const float PaletteHeight = 110;
        public const float FooterY = PaletteY + (PaletteHeight - WorkshopUI.FooterHeight) * .5f;

        TMP_Text progressText;
        Image progressFill;
        float nextUpdate;
        RectTransform rootRect;
        Rect lastViewport;

        public static void Install(GameManager manager, RectTransform root)
        {
            WorkshopBoard board = manager.gameObject.AddComponent<WorkshopBoard>();
            board.Build(manager, root);
        }

        void Build(GameManager manager, RectTransform root)
        {
            Image tray = WorkshopUI.Panel(root, "Palette", 45, PaletteY, 1160, PaletteHeight, "brown");
            RectTransform trayRect = tray.rectTransform;
            GameObject scrollObject = new GameObject("Palette Scroll", typeof(RectTransform), typeof(ScrollRect));
            scrollObject.transform.SetParent(trayRect, false);
            RectTransform scrollRect = scrollObject.GetComponent<RectTransform>();
            WorkshopUI.Place(scrollRect, 12, 12, 1136, 86);
            GameObject viewportObject = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewportObject.transform.SetParent(scrollRect, false);
            RectTransform viewport = viewportObject.GetComponent<RectTransform>();
            viewport.anchorMin = Vector2.zero;
            viewport.anchorMax = Vector2.one;
            viewport.offsetMin = Vector2.zero;
            viewport.offsetMax = Vector2.zero;
            viewportObject.GetComponent<Image>().color = Color.white;
            viewportObject.GetComponent<Mask>().showMaskGraphic = false;
            GameObject contentObject = new GameObject("Colors", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            contentObject.transform.SetParent(viewport, false);
            RectTransform content = contentObject.GetComponent<RectTransform>();
            content.anchorMin = new Vector2(0, .5f);
            content.anchorMax = new Vector2(0, .5f);
            content.pivot = new Vector2(0, .5f);
            content.anchoredPosition = Vector2.zero;
            HorizontalLayoutGroup layout = contentObject.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 12;
            layout.padding = new RectOffset(8, 8, 8, 8);
            layout.childAlignment = TextAnchor.MiddleCenter;
            contentObject.AddComponent<LayoutElement>().minWidth = 1136;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            contentObject.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            contentObject.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            ScrollRect scroll = scrollObject.GetComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = true;
            scroll.vertical = false;
            scroll.scrollSensitivity = 74;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            manager.paletteUI.content = content;
            manager.paletteUI.colorItemPrefab = null;

            Image progress = WorkshopUI.Panel(root, "Progress", 1090, 24, 280, 106, "actionCream");
            progressText = WorkshopUI.Label(progress.transform, WorkshopUI.T("progress") + "  0%", 12, 4, 256, 48, 32);
            Image track = WorkshopUI.Panel(progress.transform, "Track", 26, 59, 228, 26, "meter");
            GameObject fillObject = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillObject.transform.SetParent(track.transform, false);
            RectTransform fillRect = fillObject.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = new Vector2(8, 6);
            fillRect.offsetMax = new Vector2(-8, -6);
            progressFill = fillObject.GetComponent<Image>();
            progressFill.color = new Color(.32f, .66f, .25f);
            progressFill.rectTransform.anchorMax = Vector2.up;

            rootRect = root;
            Canvas.ForceUpdateCanvases();
            UpdateViewport();
        }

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
            progressText.text = WorkshopUI.T("progress") + "  " + Mathf.FloorToInt(fraction * 100) + "%";
            progressFill.enabled = fraction > 0;
            progressFill.rectTransform.anchorMax = new Vector2(fraction, 1);
        }
    }
}
