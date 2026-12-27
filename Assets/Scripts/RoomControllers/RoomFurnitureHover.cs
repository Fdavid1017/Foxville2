using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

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
        [SerializeField] Shader closeReactionShader;
        Material normalMaterial;
        Material reactionMaterial;
        Coroutine shake;
        bool isOpen;

        void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            hitbox = GetComponent<BoxCollider2D>();
            normalMaterial = spriteRenderer.sharedMaterial;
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
            if (shake != null) StopCoroutine(shake);
            shake = null;
            if (spriteRenderer != null) spriteRenderer.sharedMaterial = normalMaterial;
            SetOpen(false);
        }

        void OnDestroy()
        {
            if (reactionMaterial != null) Destroy(reactionMaterial);
        }

        void SetOpen(bool open)
        {
            if (spriteRenderer == null || hitbox == null) return;
            if (isOpen && !open && closeReactionShader != null && isActiveAndEnabled)
            {
                if (shake != null) StopCoroutine(shake);
                shake = StartCoroutine(ShakeFridge());
            }
            if (open && shake != null)
            {
                StopCoroutine(shake);
                shake = null;
                spriteRenderer.sharedMaterial = normalMaterial;
            }
            isOpen = open;
            spriteRenderer.sprite = open ? openSprite : closedSprite;
            hitbox.size = open ? openSize : closedSize;
            hitbox.offset = open ? openOffset : closedOffset;
        }

        IEnumerator ShakeFridge()
        {
            if (reactionMaterial == null) reactionMaterial = new Material(closeReactionShader);
            spriteRenderer.sharedMaterial = reactionMaterial;
            const float duration = .32f;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
            {
                float strength = 1 - elapsed / duration;
                reactionMaterial.SetFloat("_Shake", Mathf.Sin(elapsed * 65f) * .007f * strength);
                yield return null;
            }
            if (spriteRenderer != null) spriteRenderer.sharedMaterial = normalMaterial;
            shake = null;
        }
    }
}
