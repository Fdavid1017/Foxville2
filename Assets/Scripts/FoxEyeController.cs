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
        Camera mainCamera;

        void Start()
        {
            if (reference == null)
            {
                enabled = false;
                return;
            }

            center = reference.InverseTransformPoint(transform.position);
            mainCamera = Camera.main;
        }

        void LateUpdate()
        {
            if (mainCamera == null) mainCamera = Camera.main;
            if (mainCamera == null || reference == null) return;

            var ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            var plane = new Plane(reference.forward, reference.position);
            if (!plane.Raycast(ray, out var distance)) return;

            var target = reference.InverseTransformPoint(ray.GetPoint(distance));
            var direction = new Vector2(target.x - center.x, target.y - center.y) * factor;
            var offset = Vector2.ClampMagnitude(direction, limit);
            var desired = reference.TransformPoint(center + new Vector3(offset.x, offset.y, 0f));
            transform.position = Vector3.Lerp(transform.position, desired,
                1f - Mathf.Exp(-followSpeed * Time.deltaTime));
        }
    }
}
