using UnityEngine;
using UnityEngine.Events;

namespace MainGame
{
    public class MouthController : SingletonBehaviour<MouthController>
    {
        public UnityEvent OnMouseEnterMouth = new();
        public UnityEvent OnMouseLeaveMouth = new();
        public bool IsMouseOver { get; private set; }
        [SerializeField] SpriteRenderer smile;
        [SerializeField] SpriteRenderer feedingMouth;
        [SerializeField] SpriteRenderer yawnMouth;

        public bool IsFeeding { get; private set; }
        float yawnAmount;
        Vector3 yawnScale;
        bool yawnScaleInitialized;

        public void SetFeedingPose(bool feeding)
        {
            IsFeeding = feeding;
            if (feeding)
            {
                yawnAmount = 0f;
                var idle = GetComponentInParent<FoxIdleActionController>();
                if (idle != null) idle.InterruptForInteraction();
            }
            RefreshPose();
        }

        public void SetYawnPose(float amount)
        {
            yawnAmount = IsFeeding ? 0f : Mathf.Clamp01(amount);
            RefreshPose();
        }

        void RefreshPose()
        {
            var yawning = !IsFeeding && yawnMouth != null && yawnAmount > .02f;
            if (smile != null) smile.enabled = !IsFeeding && !yawning;
            if (feedingMouth != null) feedingMouth.enabled = IsFeeding;
            if (yawnMouth == null) return;
            if (!yawnScaleInitialized)
            {
                yawnScale = yawnMouth.transform.localScale;
                yawnScaleInitialized = true;
            }
            yawnMouth.enabled = yawning;
            yawnMouth.transform.localScale = yawning
                ? Vector3.Scale(yawnScale, new Vector3(Mathf.Lerp(.75f, 1f, yawnAmount), Mathf.Lerp(.35f, 1f, yawnAmount), 1f))
                : yawnScale;
        }

        public bool ContainsPointer(Camera camera, Vector3 screenPosition)
        {
            if (camera == null || !isActiveAndEnabled) return false;

            var ray = camera.ScreenPointToRay(screenPosition);
            var plane = new Plane(transform.forward, transform.position);
            if (!plane.Raycast(ray, out var distance)) return false;

            var point = ray.GetPoint(distance);
            foreach (var mouthCollider in GetComponents<Collider2D>())
                if (mouthCollider.enabled && mouthCollider.OverlapPoint(point)) return true;

            return false;
        }

        void OnDisable()
        {
            IsMouseOver = false;
            yawnAmount = 0f;
            SetFeedingPose(false);
        }

        void OnMouseEnter()
        {
            IsMouseOver = true;
            OnMouseEnterMouth?.Invoke();
        }

        void OnMouseExit()
        {
            IsMouseOver = false;
            OnMouseLeaveMouth?.Invoke();
        }
    }
}
