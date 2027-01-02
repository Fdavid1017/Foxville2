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
        internal bool IsOpen => IsFeeding || (yawnMouth != null && yawnAmount > .02f);
        float yawnAmount;
        Vector3 yawnScale;
        bool yawnScaleInitialized;
        Vector3 feedingPosition;
        Vector3 feedingScale;
        bool feedingPoseInitialized;
        bool sadPose;
        [SerializeField] SpriteRenderer sadMouth;
        [SerializeField] SickFoxVisuals sickFoxVisuals;

        new void Awake()
        {
            base.Awake();
            if (sickFoxVisuals != null) sickFoxVisuals.Initialize(this, smile);
        }

        public Vector3 FeedingAnchor
        {
            get
            {
                if (feedingMouth == null) return transform.position;
                var mouth = feedingMouth.transform;
                return feedingPoseInitialized && mouth.parent != null
                    ? mouth.parent.TransformPoint(feedingPosition)
                    : mouth.position;
            }
        }

        public void SetFeedingPose(bool feeding)
        {
            if (IsFeeding == feeding) return;
            IsFeeding = feeding;
            if (feeding)
            {
                yawnAmount = 0f;
                var idle = GetComponentInParent<FoxIdleActionController>();
                if (idle != null) idle.InterruptForInteraction();
            }
            else
            {
                SetFeedingMotion(Vector3.zero, 1f);
            }
            RefreshPose();
        }

        public void SetFeedingMotion(Vector3 worldOffset, float height, float width = 1f)
        {
            if (feedingMouth == null) return;
            var mouth = feedingMouth.transform;
            if (!feedingPoseInitialized)
            {
                feedingPosition = mouth.localPosition;
                feedingScale = mouth.localScale;
                feedingPoseInitialized = true;
            }

            var localOffset = mouth.parent != null ? mouth.parent.InverseTransformVector(worldOffset) : worldOffset;
            mouth.localPosition = feedingPosition + localOffset;
            mouth.localScale = Vector3.Scale(feedingScale, new Vector3(width, height, 1f));
        }

        public void SetYawnPose(float amount)
        {
            yawnAmount = IsFeeding ? 0f : Mathf.Clamp01(amount);
            RefreshPose();
        }

        public void SetSadPose(bool sad)
        {
            if (sadPose == sad) return;
            sadPose = sad;
            RefreshPose();
        }

        void RefreshPose()
        {
            var yawning = !IsFeeding && yawnMouth != null && yawnAmount > .02f;
            var showSad = sadPose && sadMouth != null && !IsFeeding && !yawning;
            if (smile != null) smile.enabled = !IsFeeding && !yawning && !showSad;
            if (sadMouth != null) sadMouth.enabled = showSad;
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
            RefreshPose();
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
