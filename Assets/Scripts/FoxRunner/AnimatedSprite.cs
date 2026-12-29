using UnityEngine;

namespace FoxRunner
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class AnimatedSprite : MonoBehaviour
    {
        public Sprite[] sprites;
        private SpriteRenderer spriteRenderer;
        private int frame;
        private float frameTimer;
        public float framesPerSecond = 8f;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            frame = 0;
            frameTimer = 0f;
            ApplyFrame();
        }

        private void Update()
        {
            if (sprites == null || sprites.Length < 2)
                return;

            frameTimer += Time.deltaTime * Mathf.Max(1f, framesPerSecond);
            while (frameTimer >= 1f)
            {
                frameTimer -= 1f;
                frame = (frame + 1) % sprites.Length;
                ApplyFrame();
            }
        }

        private void ApplyFrame()
        {
            if (spriteRenderer != null && sprites != null && frame < sprites.Length && sprites[frame] != null)
                spriteRenderer.sprite = sprites[frame];
        }
    }
}
