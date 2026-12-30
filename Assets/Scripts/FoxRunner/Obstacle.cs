using UnityEngine;

namespace FoxRunner
{
    public class Obstacle : MonoBehaviour
    {
        float _leftEdge;
        Collider hitbox;

        void Start()
        {
            hitbox = GetComponent<Collider>();
            var camera = Camera.main;
            _leftEdge = camera != null ? camera.ScreenToWorldPoint(Vector3.zero).x - 2f : -10f;
        }

        void Update()
        {
            var game = GameManager.Instance;
            if (game == null || game.GameSpeed <= 0f)
                return;

            transform.position += Vector3.left * (game.GameSpeed * Time.deltaTime);
            if (!game.ClearedObstacle && hitbox.bounds.max.x < game.player.LeftEdge)
                game.ClearedObstacle = true;

            if (transform.position.x < _leftEdge)
                Destroy(gameObject);
        }
    }
}
