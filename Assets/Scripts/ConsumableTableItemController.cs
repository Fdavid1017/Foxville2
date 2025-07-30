using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MainGame
{
    public class ConsumableTableItemController : MonoBehaviour
    {
        public UnityEvent<ConsumableItem> ConsumableItemEatenEvent = new();
        public ConsumableItem consumable;
        public Image icon;

        [Range(0f, 100f)]
        public float dragSpeed = 5f;

        [HideInInspector]
        public Transform mainKitchenTransform;

        public ScrollRect scrollController;

        Camera mainCamera;
        GameObject instatiatedIcon;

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
        }

        void SpawnDragItem()
        {
            instatiatedIcon = new GameObject("DragAndDropIcon");
            instatiatedIcon.transform.parent = mainKitchenTransform;
            instatiatedIcon.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
            instatiatedIcon.transform.position = transform.position;
            var sprite = instatiatedIcon.AddComponent<SpriteRenderer>();
            sprite.sprite = consumable.Icon;
            sprite.sortingOrder = 10;
            sprite.sortingLayerName = "Foreground";
        }

        void OnMouseUp()
        {
            scrollController.horizontal = true;
            icon.gameObject.SetActive(true);
            Destroy(instatiatedIcon);

            if (MouthController.Instance.IsMouseOver)
            {
                PetController.Instance.PetStats.UpdateByConsumable(consumable);

                var remainingItem = ConsumablesInventoryManager.Instance.AddItem(consumable.ID, -1);
                if (remainingItem <= 0)
                {
                    Destroy(gameObject);
                    ConsumableItemEatenEvent?.Invoke(consumable);
                }
            }
        }

        void OnMouseDrag()
        {
            if (instatiatedIcon != null)
                instatiatedIcon.transform.position = Vector3.MoveTowards(instatiatedIcon.transform.position,
                    GetMousePosition(), dragSpeed * Time.deltaTime);
        }

        Vector3 GetMousePosition()
        {
            var mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = -6;
            return mousePosition;
        }
    }
}