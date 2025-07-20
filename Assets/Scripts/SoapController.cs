using System;
using UnityEngine;

namespace MainGame
{
    public class SoapController : MonoBehaviour
    {
        [Range(0f, 100f)]
        public float dragSpeed = 5f;

        public GameObject shineEffect;
        public float cleaningSpeed = 4f;

        private Camera mainCamera;
        private Vector3 originalPosition;
        private DateTime? dragStartTime = null;
        private SpriteRenderer spriteRenderer;
        private float previousSecond = 0;


        private void Awake()
        {
            mainCamera = Camera.main;
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Start()
        {
            originalPosition = transform.position;
        }

        public void OnMouseUp()
        {
            transform.position = originalPosition;
            dragStartTime = null;

            if (spriteRenderer != null)
                spriteRenderer.sortingLayerName = "Background";

            shineEffect.SetActive(true);
        }

        public void OnMouseDown()
        {
            dragStartTime = DateTime.UtcNow;
            previousSecond = 0;

            if (spriteRenderer != null)
                spriteRenderer.sortingLayerName = "Foreground";

            shineEffect.SetActive(false);
        }

        public void OnMouseDrag()
        {
            transform.position =
                Vector3.MoveTowards(transform.position, GetMousePosition(), dragSpeed * Time.deltaTime);

            if (dragStartTime != null)
            {
                TimeSpan ts = (TimeSpan)(DateTime.UtcNow - dragStartTime);
                int elapsedSeconds = ts.Seconds;
                if (!Mathf.Approximately(elapsedSeconds, previousSecond))
                {
                    previousSecond = elapsedSeconds;
                    PetController.Instance.PetStats.Cleanliness =
                        Mathf.Clamp(PetController.Instance.PetStats.Cleanliness + (elapsedSeconds * cleaningSpeed), 0f, 100f);
                }
            }
        }

        private Vector3 GetMousePosition()
        {
            var mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = -6;
            return mousePosition;
        }
    }
}