using UnityEngine;

namespace MainGame
{
    public class FoxEyeController : MonoBehaviour
    {
        public Transform reference;
        public float factor = 0.25f;
        public float limit = 0.24f;
        [SerializeField] float followSpeed = 14f;

        Vector3 center;
        Vector2 currentOffset;
        bool initialized;
        Camera mainCamera;
        public float VerticalGazeBias { get; set; }

        void OnEnable()
        {
            if (reference == null)
            {
                enabled = false;
                return;
            }

            if (!initialized)
            {
                center = reference.InverseTransformPoint(transform.position);
                initialized = true;
            }
            currentOffset = Vector2.zero;
            transform.position = reference.TransformPoint(center);
            mainCamera = Camera.main;
        }

        void LateUpdate()
        {
            var kitchen = KitchenConsumablesController.Instance;
            var target = kitchen != null ? kitchen.LookTarget : null;
            UpdateLook(target.HasValue ? (Vector3)target.Value : Input.mousePosition, Time.deltaTime);
        }

        internal void UpdateLook(Vector3 screenPosition, float deltaTime)
        {
            if (mainCamera == null) mainCamera = Camera.main;
            if (mainCamera == null || reference == null) return;

            var ray = mainCamera.ScreenPointToRay(screenPosition);
            var plane = new Plane(reference.forward, reference.position);
            if (!plane.Raycast(ray, out var distance)) return;

            var target = reference.InverseTransformPoint(ray.GetPoint(distance));
            var direction = new Vector2(target.x - center.x, target.y - center.y) * factor;
            direction.y += VerticalGazeBias;
            var offset = Vector2.ClampMagnitude(direction, limit);
            currentOffset = Vector2.Lerp(currentOffset, offset, 1f - Mathf.Exp(-followSpeed * deltaTime));
            transform.position = reference.TransformPoint(center + new Vector3(currentOffset.x, currentOffset.y, 0f));
        }
    }
}
