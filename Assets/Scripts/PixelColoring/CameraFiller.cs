using UnityEngine;

namespace PixelColoring
{
    public class CameraFiller : MonoBehaviour
    {
        Camera _camera;
        SpriteRenderer _sprite;

        void Start()
        {
            _camera = Camera.main;
            _sprite = GetComponent<SpriteRenderer>();
        }

        void LateUpdate()
        {
            float camHeight = _camera.orthographicSize * 2f;
            float camWidth = camHeight * _camera.aspect;

            Vector2 spriteSize = _sprite.sprite.bounds.size;

            float scaleX = camWidth / spriteSize.x;
            float scaleY = camHeight / spriteSize.y;

            float finalScale = Mathf.Max(scaleX, scaleY);

            transform.localScale = new Vector3(finalScale, finalScale, 1f);
            transform.localPosition = new Vector3(0, 0, transform.localPosition.z);
        }
    }
}