using UnityEngine;
using UnityEngine.EventSystems;

namespace PixelColoring
{
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        public float zoomChange = 1f;
        public float smoothChange = 1f;
        public float minZoom = 1f;
        public float maxZoom = 5f;

        const float PanPadding = .12f;

        Camera viewCamera;
        Vector3 homePosition;
        Vector3 dragOrigin;
        float homeSize;
        bool dragging;

        public bool IsPointerInViewport => viewCamera != null && viewCamera.pixelRect.Contains(Input.mousePosition);

        void Awake()
        {
            viewCamera = GetComponent<Camera>();
            homePosition = transform.position;
            homeSize = viewCamera.orthographicSize;
        }

        public void ConfigureViewport(Rect normalizedRect)
        {
            if (viewCamera == null) viewCamera = GetComponent<Camera>();
            viewCamera.rect = normalizedRect;
            ResetView();
        }

        public void FitMap(Bounds bounds)
        {
            homePosition.x = bounds.center.x;
            homePosition.y = bounds.center.y;
            homeSize = Mathf.Max(bounds.extents.y, bounds.extents.x / viewCamera.aspect) * 1.04f;
            ResetView();
        }

        public void ResetView()
        {
            transform.position = homePosition;
            viewCamera.orthographicSize = homeSize;
            dragging = false;
        }

        void Update()
        {
            if (PauseMenu.Blocked) return;
            if (GameManager.Instance == null || GameManager.Instance.gameState != GameState.Game || !IsPointerInViewport)
            {
                dragging = false;
                return;
            }

            float scroll = Input.mouseScrollDelta.y;
            if (scroll != 0f && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
            {
                Vector3 before = viewCamera.ScreenToWorldPoint(Input.mousePosition);
                float minimum = Mathf.Max(.1f, homeSize / Mathf.Max(1f, maxZoom));
                float nextSize = viewCamera.orthographicSize * Mathf.Exp(-scroll * zoomChange * smoothChange * 0.01f);
                viewCamera.orthographicSize = Mathf.Clamp(nextSize, minimum, homeSize);
                Vector3 after = viewCamera.ScreenToWorldPoint(Input.mousePosition);
                transform.position += before - after;
                ClampPosition();
            }

            if (Input.GetMouseButtonDown(1))
            {
                dragging = true;
                dragOrigin = viewCamera.ScreenToWorldPoint(Input.mousePosition);
            }
            if (dragging && Input.GetMouseButton(1))
            {
                Vector3 current = viewCamera.ScreenToWorldPoint(Input.mousePosition);
                Vector3 offset = dragOrigin - current;
                transform.position += new Vector3(offset.x, offset.y, 0f);
                ClampPosition();
            }
            if (Input.GetMouseButtonUp(1)) dragging = false;
        }

        void ClampPosition()
        {
            if (PixelArtController.Instance == null) return;
            Bounds bounds = PixelArtController.Instance.mapBounds;
            float halfHeight = viewCamera.orthographicSize;
            float halfWidth = halfHeight * viewCamera.aspect;
            float travelX = Mathf.Max(0, bounds.extents.x - halfWidth) + 2 * halfWidth * PanPadding;
            float travelY = Mathf.Max(0, bounds.extents.y - halfHeight) + 2 * halfHeight * PanPadding;
            Vector3 position = transform.position;
            position.x = Mathf.Clamp(position.x, bounds.center.x - travelX, bounds.center.x + travelX);
            position.y = Mathf.Clamp(position.y, bounds.center.y - travelY, bounds.center.y + travelY);
            transform.position = position;
        }
    }
}
