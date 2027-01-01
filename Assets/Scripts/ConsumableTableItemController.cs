using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MainGame
{
    public class ConsumableTableItemController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler,
        IPointerEnterHandler, IPointerExitHandler
    {
        public Image icon;

        KitchenConsumablesController kitchen;
        RectTransform rect;
        CanvasGroup group;

        internal ConsumableItem Item { get; private set; }
        internal Vector3 IconPosition => icon.rectTransform.position;
        public static bool IsDraggingItem => KitchenConsumablesController.Instance != null &&
                                             KitchenConsumablesController.Instance.HasDraggedItem;

        internal void Initialize(KitchenConsumablesController owner, ConsumableItem item, Sprite shadow)
        {
            kitchen = owner;
            Item = item;
            rect = (RectTransform)transform;
            group = gameObject.AddComponent<CanvasGroup>();

            var plate = icon.transform.parent;
            plate.GetComponent<Image>().enabled = false;
            foreach (Transform child in plate)
            {
                if (child != icon.transform) child.gameObject.SetActive(false);
            }

            GetComponent<Collider2D>().enabled = false;
            icon.sprite = item.Icon;
            icon.preserveAspect = true;
            icon.raycastTarget = true;
            bool smoothie = item is SmoothieItem;
            icon.rectTransform.sizeDelta = smoothie ? new Vector2(22f, 24f) : new Vector2(29f, 32f);
            icon.rectTransform.anchoredPosition = new Vector2(0f, smoothie ? 5.5f : 9.5f);

            var contact = KitchenConsumablesController.CreateImage("Contact shadow", plate,
                new Vector2(0f, -2.5f), new Vector2(27f, 6f), shadow,
                new Color(.3f, .17f, .08f, .24f));
            contact.transform.SetAsFirstSibling();
        }

        internal void SetPlacement(Vector2 position, float scale, float visibility, bool selectable)
        {
            rect.anchoredPosition = position;
            rect.localScale = Vector3.one * scale;
            group.alpha = visibility;
            group.blocksRaycasts = selectable;
        }

        internal void SetLifted(bool lifted) => icon.enabled = !lifted;

        public void OnBeginDrag(PointerEventData eventData) => kitchen?.BeginItemDrag(this, eventData);
        public void OnDrag(PointerEventData eventData) => kitchen?.MoveItemDrag(this, eventData);
        public void OnEndDrag(PointerEventData eventData) => kitchen?.ReleaseItemDrag(this, eventData);
        public void OnPointerEnter(PointerEventData eventData) => kitchen?.DescribeItem(this);
        public void OnPointerExit(PointerEventData eventData) => kitchen?.ClearItemDescription(this);
    }
}
