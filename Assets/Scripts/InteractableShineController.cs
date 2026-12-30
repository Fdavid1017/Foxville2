using UnityEngine;
using MainGame.RoomControllers;

namespace MainGame
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class InteractableShineController : MonoBehaviour
    {
        [SerializeField] Sprite shineSprite;
        [SerializeField] BathroomController bathroomController;
        [SerializeField] Vector2 randomDelayRange = new(1.5f, 3f);
        [SerializeField, Min(.1f)] float animationTime = 1f;
        [SerializeField, Range(0f, 1f)] float opacity = .24f;
        [SerializeField] int sortingOrder = 10;

        SpriteRenderer target, shine;
        SpriteMask mask;
        float delay, progress;
        bool sweeping;

        internal void ConfigureFrom(InteractableShineController source, int order)
        {
            shineSprite = source.shineSprite;
            sortingOrder = order;
        }

        void OnEnable()
        {
            target = GetComponent<SpriteRenderer>();
            if (shineSprite == null) return;

            if (mask == null)
            {
                var maskObject = new GameObject("ShineMask");
                maskObject.transform.SetParent(transform, false);
                mask = maskObject.AddComponent<SpriteMask>();
                mask.isCustomRangeActive = true;
                mask.alphaCutoff = .35f;
            }

            if (shine == null)
            {
                var shineObject = new GameObject("ShineSweep");
                shineObject.transform.SetParent(transform, false);
                shine = shineObject.AddComponent<SpriteRenderer>();
                shine.sharedMaterial = target.sharedMaterial;
                shine.sprite = shineSprite;
                shine.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
                shine.transform.localRotation = Quaternion.Euler(0, 0, -25f);
            }

            shine.sortingLayerID = target.sortingLayerID;
            shine.sortingOrder = sortingOrder;
            mask.backSortingLayerID = target.sortingLayerID;
            mask.frontSortingLayerID = target.sortingLayerID;
            mask.backSortingOrder = sortingOrder - 1;
            mask.frontSortingOrder = sortingOrder + 1;
            RestartDelay();
        }

        void LateUpdate()
        {
            if (shine == null || mask == null) return;
            if (target.sprite == null || !target.enabled ||
                (bathroomController != null && bathroomController.InBathtub))
            {
                RestartDelay();
                return;
            }

            if (mask.sprite != target.sprite) mask.sprite = target.sprite;
            if (!sweeping)
            {
                delay -= Time.deltaTime;
                if (delay > 0) return;
                sweeping = true;
                progress = 0;
            }

            progress += Time.deltaTime / Mathf.Max(.1f, animationTime);
            var t = Mathf.Clamp01(progress);
            var bounds = target.sprite.bounds;
            var bandWidth = bounds.size.x * .2f;
            var bandHeight = bounds.size.y * 1.7f + bounds.size.x * .5f;
            var margin = bandWidth + bandHeight * .25f;

            shine.transform.localScale = new Vector3(
                bandWidth / shineSprite.bounds.size.x,
                bandHeight / shineSprite.bounds.size.y, 1);
            shine.transform.localPosition = new Vector3(
                Mathf.Lerp(bounds.min.x - margin, bounds.max.x + margin, t),
                bounds.center.y, 0);
            shine.color = new Color(1, 1, 1, opacity * Mathf.Sin(Mathf.PI * t));
            mask.enabled = shine.enabled = true;

            if (t >= 1f) RestartDelay();
        }

        void RestartDelay()
        {
            sweeping = false;
            progress = 0;
            delay = Random.Range(randomDelayRange.x, randomDelayRange.y);
            if (shine != null) shine.enabled = false;
            if (mask != null) mask.enabled = false;
        }

        void OnDisable()
        {
            if (shine != null) shine.enabled = false;
            if (mask != null) mask.enabled = false;
        }

        void OnDestroy()
        {
            if (shine != null) Destroy(shine.gameObject);
            if (mask != null) Destroy(mask.gameObject);
        }
    }
}
