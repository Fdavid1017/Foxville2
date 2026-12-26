using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class RoomFurnitureHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] Sprite closedSprite;
        [SerializeField] Sprite openSprite;
        [SerializeField] Vector2 closedSize, closedOffset, openSize, openOffset;
        SpriteRenderer spriteRenderer;
        BoxCollider2D hitbox;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            hitbox = GetComponent<BoxCollider2D>();
            SetOpen(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            SetOpen(true);
            CursorController.Instance?.SetToMode(CursorType.Interact);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SetOpen(false);
            CursorController.Instance?.ResetCursor();
        }

        void OnDisable()
        {
            SetOpen(false);
        }

        void SetOpen(bool open)
        {
            if (spriteRenderer == null || hitbox == null) return;
            spriteRenderer.sprite = open ? openSprite : closedSprite;
            hitbox.size = open ? openSize : closedSize;
            hitbox.offset = open ? openOffset : closedOffset;
        }
    }
}
