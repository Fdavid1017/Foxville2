using System;
using MainGame.RoomControllers;
using UnityEngine;

namespace MainGame
{
    public class SoapController : MonoBehaviour
    {
        [Range(0f, 100f)]
        public float dragSpeed = 5f;

        public GameObject shineEffect;
        public float cleaningSpeed = 4f;
        public BathroomController bathroomController;
        DateTime? dragStartTime;

        Camera mainCamera;
        Vector3 originalPosition;
        float previousSecond;
        SpriteRenderer spriteRenderer;


        void Awake()
        {
            mainCamera = Camera.main;
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        void Start()
        {
            originalPosition = transform.position;
        }

        public void OnMouseDown()
        {
            if (!bathroomController.InBathtub)
                return;

            dragStartTime = DateTime.UtcNow;
            previousSecond = 0;

            if (spriteRenderer != null)
                spriteRenderer.sortingLayerName = "Foreground";

            shineEffect.SetActive(false);
        }

        public void OnMouseDrag()
        {
            if (!bathroomController.InBathtub)
                return;

            transform.position =
                Vector3.MoveTowards(transform.position, GetMousePosition(), dragSpeed * Time.deltaTime);

            if (dragStartTime == null) return;

            var ts = (TimeSpan)(DateTime.UtcNow - dragStartTime);
            var elapsedSeconds = ts.Seconds;

            if (Mathf.Approximately(elapsedSeconds, previousSecond)) return;

            previousSecond = elapsedSeconds;
            PetController.Instance.PetStats.Cleanliness =
                Mathf.Clamp(PetController.Instance.PetStats.Cleanliness + elapsedSeconds * cleaningSpeed, 0f,
                    100f);
        }

        public void OnMouseUp()
        {
            if (!bathroomController.InBathtub)
                return;

            transform.position = originalPosition;
            dragStartTime = null;

            if (spriteRenderer != null)
                spriteRenderer.sortingLayerName = "Background";

            shineEffect.SetActive(true);
        }

        Vector3 GetMousePosition()
        {
            var mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = -6;
            return mousePosition;
        }
    }
}