using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class RoomFurnitureHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [System.Serializable]
        struct Magnet
        {
            public Transform layer;
            public Vector2 movement;
        }

        [SerializeField] Sprite closedSprite;
        [SerializeField] Sprite openSprite;
        [SerializeField] Vector2 closedSize, closedOffset, openSize, openOffset;
        [SerializeField] Magnet[] magnets;
        SpriteRenderer spriteRenderer;
        BoxCollider2D hitbox;
        Vector3[] magnetRestPositions;
        Coroutine shake;
        bool isOpen;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            hitbox = GetComponent<BoxCollider2D>();
            magnetRestPositions = new Vector3[magnets.Length];
            for (int i = 0; i < magnets.Length; i++)
                magnetRestPositions[i] = magnets[i].layer.localPosition;
            SetOpen(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            SetOpen(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SetOpen(false);
        }

        void OnDisable()
        {
            SetOpen(false);
        }

        void SetOpen(bool open)
        {
            if (spriteRenderer == null || hitbox == null) return;
            if (shake != null) StopCoroutine(shake);
            shake = null;

            bool closing = isOpen && !open;
            isOpen = open;
            spriteRenderer.sprite = open ? openSprite : closedSprite;
            hitbox.size = open ? openSize : closedSize;
            hitbox.offset = open ? openOffset : closedOffset;
            for (int i = 0; i < magnets.Length; i++)
            {
                magnets[i].layer.localPosition = magnetRestPositions[i];
                magnets[i].layer.gameObject.SetActive(!open);
            }
            if (closing && isActiveAndEnabled && magnets.Length > 0)
                shake = StartCoroutine(ShakeFridge());
        }

        IEnumerator ShakeFridge()
        {
            const float duration = .32f;
            Vector2 spriteSize = closedSprite.bounds.size;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
            {
                float amount = Mathf.Sin(elapsed * 65f) * .007f * (1 - elapsed / duration);
                for (int i = 0; i < magnets.Length; i++)
                    magnets[i].layer.localPosition = magnetRestPositions[i] +
                        (Vector3)(amount * Vector2.Scale(spriteSize, magnets[i].movement));
                yield return null;
            }
            for (int i = 0; i < magnets.Length; i++)
                magnets[i].layer.localPosition = magnetRestPositions[i];
            shake = null;
        }
    }
}
