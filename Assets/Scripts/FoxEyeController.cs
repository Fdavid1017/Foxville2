using UnityEngine;

namespace MainGame
{
    public class FoxEyeController : MonoBehaviour
    {
        public Transform reference;
        public float factor = 0.25f;
        public float limit = 0.025f;

        Vector3 center => reference.position + distance;

        Vector3 distance;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            distance = transform.position - reference.position;
        }

        // Update is called once per frame
        void Update()
        {
            var mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0.0f;
            var dir = (mousePosition - reference.position) * factor;
            dir = Vector3.ClampMagnitude(dir, limit);
            transform.position = center + dir;
        }
    }
}