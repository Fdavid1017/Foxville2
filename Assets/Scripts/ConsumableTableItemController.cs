using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MainGame
{
    public class ConsumableTableItemController : MonoBehaviour
    {
        static bool isDraggingItem = false;

        public static bool IsDraggingItem => isDraggingItem;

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
            if (instatiatedIcon != null) Destroy(instatiatedIcon);

            scrollController.horizontal = false;
            icon.gameObject.SetActive(false);
            SpawnDragItem();
            isDraggingItem = true;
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
            scrollController.horizontal = true;
            icon.gameObject.SetActive(true);
            Destroy(instatiatedIcon);
            isDraggingItem = false;
            ConsumabeleItemDragEnded?.Invoke();

            if (!MouthController.Instance.IsMouseOver) return;

            PetController.Instance.PetStats.UpdateByConsumable(consumable);

            var remainingItem = ConsumablesInventoryManager.Instance.AddItem(consumable.ID, -1);
            if (remainingItem > 0) return;

            Destroy(gameObject);
            ConsumableItemEatenEvent?.Invoke(consumable);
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