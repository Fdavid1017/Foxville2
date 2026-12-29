using UnityEngine;

namespace FoxRunner
{
    public class Obstacle : MonoBehaviour
    {
        float _leftEdge;

        void Start()
        {
            var camera = Camera.main;
            _leftEdge = camera != null ? camera.ScreenToWorldPoint(Vector3.zero).x - 2f : -10f;
        }

        void Update()
        {
            if (GameManager.Instance == null)
                return;

            transform.position += Vector3.left * (GameManager.Instance.GameSpeed * Time.deltaTime);

            if (transform.position.x < _leftEdge)
                Destroy(gameObject);
        }
    }
}
