using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MainGame
{
    public class ConsumableTableItemController : MonoBehaviour
    {
        static bool isDraggingItem = false;

        public UnityEvent<ConsumableItem> ConsumableItemEatenEvent = new();
        public UnityEvent<ConsumableItem> ConsumabeleItemDragStarted = new();
        public UnityEvent ConsumabeleItemDragEnded = new();

        public ConsumableItem consumable;
        public Image icon;

        [Range(0f, 100f)]
        public float dragSpeed = 5f;

        [HideInInspector]
        public Transform mainKitchenTransform;

        public ScrollRect scrollController;

        GameObject instatiatedIcon;
        Camera mainCamera;
        bool ownsDrag;

        public static bool IsDraggingItem => isDraggingItem;

        void Awake()
        {
            mainCamera = Camera.main;
        }

        // Start is called before the first frame update
        void Start()
        {
            icon.sprite = consumable.Icon;
        }

        void OnMouseDown()
        {
            if (isDraggingItem) return;
            if (instatiatedIcon != null) Destroy(instatiatedIcon);

            scrollController.horizontal = false;
            icon.gameObject.SetActive(false);
            SpawnDragItem();
            isDraggingItem = true;
            ownsDrag = true;
            ConsumabeleItemDragStarted?.Invoke(consumable);
        }

        void OnMouseDrag()
        {
            if (instatiatedIcon != null)
                instatiatedIcon.transform.position = Vector3.MoveTowards(instatiatedIcon.transform.position,
                    GetMousePosition(), dragSpeed * Time.deltaTime);
        }

        void OnMouseUp()
        {
            if (!ownsDrag) return;
            var mouth = MouthController.Instance;
            var isOverMouth = mouth != null && mouth.ContainsPointer(mainCamera, Input.mousePosition);
            EndDrag();

            if (!isOverMouth) return;

            PetController.Instance.PetStats.UpdateByConsumable(consumable);

            var remainingItem = ConsumablesInventoryManager.Instance.AddItem(consumable.ID, -1);
            if (remainingItem > 0) return;

            Destroy(gameObject);
            ConsumableItemEatenEvent?.Invoke(consumable);
        }

        void OnDisable()
        {
            if (ownsDrag) EndDrag();
        }

        void EndDrag()
        {
            ownsDrag = false;
            isDraggingItem = false;
            if (scrollController != null) scrollController.horizontal = true;
            if (icon != null) icon.gameObject.SetActive(true);
            if (instatiatedIcon != null) Destroy(instatiatedIcon);
            instatiatedIcon = null;
            ConsumabeleItemDragEnded?.Invoke();
        }

        void SpawnDragItem()
        {
            instatiatedIcon = new GameObject("DragAndDropIcon")
            {
                transform =
                {
                    parent = mainKitchenTransform,
                    localScale = new Vector3(0.25f, 0.25f, 0.25f),
                    position = transform.position
                }
            };
            var sprite = instatiatedIcon.AddComponent<SpriteRenderer>();
            sprite.sprite = consumable.Icon;
            sprite.sortingOrder = 10;
            sprite.sortingLayerName = "Foreground";
        }

        Vector3 GetMousePosition()
        {
            var mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = -6;
            return mousePosition;
        }
    }
}
