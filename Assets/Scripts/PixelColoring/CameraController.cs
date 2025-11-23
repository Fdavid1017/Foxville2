using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace PixelColoring
{
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        public float zoomChange;
        public float smoothChange;
        public float minZoom;
        public float maxZoom;

        Vector3 origin;
        Vector3 difference;
        bool drag = false;
        Camera _camera;
        float zPosition;

        void Start()
        {
            _camera = GetComponent<Camera>();
            _camera.backgroundColor = new Color(5, 5, 5);
            zPosition = transform.position.z;
        }

        void Update()
        {
            // Zoom
            if (!IsCameraMovementLocked)
            {
                float desiredSize = _camera.orthographicSize;
                if (Input.mouseScrollDelta.y > 0)
                    desiredSize -= zoomChange * Time.deltaTime * smoothChange;

                if (Input.mouseScrollDelta.y < 0)
                    desiredSize += zoomChange * Time.deltaTime * smoothChange;

                _camera.orthographicSize = Mathf.Clamp(desiredSize, minZoom, maxZoom);
            }
        }

        void LateUpdate()
        {
            if (Input.GetMouseButton(1))
            {
                difference = _camera.ScreenToWorldPoint(Input.mousePosition) - transform.position;

                if (!drag)
                {
                    drag = true;
                    origin = _camera.ScreenToWorldPoint(Input.mousePosition);
                }
            }
            else
            {
                drag = false;
            }

            if (drag && !IsCameraMovementLocked)
            {
                var desiredPosition = origin - difference;
                transform.position = new Vector3(
                    Mathf.Clamp(desiredPosition.x, PixelArtController.Instance.mapBounds.min.x,
                        PixelArtController.Instance.mapBounds.max.x),
                    Mathf.Clamp(desiredPosition.y, PixelArtController.Instance.mapBounds.min.y,
                        PixelArtController.Instance.mapBounds.max.y),
                    zPosition
                );
            }
        }

        bool IsCameraMovementLocked => GameManager.Instance.gameState != GameState.Game;
    }
}