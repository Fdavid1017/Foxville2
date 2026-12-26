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

        public void SetFeedingPose(bool feeding)
        {
            if (smile != null) smile.enabled = !feeding;
            if (feedingMouth != null) feedingMouth.enabled = feeding;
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
