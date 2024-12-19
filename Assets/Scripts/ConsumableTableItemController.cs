using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MainGame
{
    public class ConsumableTableItemController : MonoBehaviour
    {
        public UnityEvent<ConsumableItem> ConsumableItemEatenEvent = new UnityEvent<ConsumableItem>();
        public ConsumableItem consumable;
        public Image icon;

        [Range(0f, 100f)]
        public float dragSpeed = 5f;

        [HideInInspector]
        public Transform mainKitchenTransform;

        public ScrollRect scrollController;

        private Camera mainCamera;
        private GameObject instatiatedIcon;

        private void Awake()
        {
            mainCamera = Camera.main;
        }

        // Start is called before the first frame update
        void Start()
        {
            icon.sprite = consumable.Icon;
        }

        private void OnMouseDown()
        {
            if (instatiatedIcon != null)
            {
                Destroy(instatiatedIcon);
            }

            scrollController.horizontal = false;
            icon.gameObject.SetActive(false);
            SpawnDragItem();
        }

        private void SpawnDragItem()
        {
            instatiatedIcon = new GameObject("DragAndDropIcon");
            instatiatedIcon.transform.parent = mainKitchenTransform;
            instatiatedIcon.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
            instatiatedIcon.transform.position = transform.position;
            SpriteRenderer sprite = instatiatedIcon.AddComponent<SpriteRenderer>();
            sprite.sprite = consumable.Icon;
            sprite.sortingOrder = 10;
            sprite.sortingLayerName = "Foreground";
        }

        private void OnMouseUp()
        {
            scrollController.horizontal = true;
            icon.gameObject.SetActive(true);
            Destroy(instatiatedIcon);

            if (MouthController.Instance.IsMouseOver)
            {
                PetController.Instance.PetStats.Mood += consumable.MoodModifier;
                PetController.Instance.PetStats.Hunger += consumable.HungerModifier;
                PetController.Instance.PetStats.Fatigue += consumable.FatigueModifier;
                PetController.Instance.PetStats.Cleanliness += 0.05f;

                int remainingItem = ConsumablesInventoryManager.Instance.AddItem(consumable.ID, -1);
                if (remainingItem <= 0)
                {
                    Destroy(gameObject);
                    ConsumableItemEatenEvent?.Invoke(consumable);
                }
            }
        }

        private void OnMouseDrag()
        {
            if (instatiatedIcon != null)
            {
                instatiatedIcon.transform.position = Vector3.MoveTowards(instatiatedIcon.transform.position,
                    GetMousePosition(), dragSpeed * Time.deltaTime);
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