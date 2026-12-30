using System.Collections.Generic;
using UnityEngine;

namespace FoxRunner
{
    public class Ground : MonoBehaviour
    {
        readonly List<(Transform strip, float width, float speed, Sprite sprite)> layers = new();

        void Awake()
        {
            AddLayer("sky", -1.65f, 8.6f, 0.035f, -40);
            AddLayer("trees", 0.12f, 3.25f, 0.32f, -30);
            AddLayer("fence", 0.08f, 1.36f, 0.65f, -20);
            AddLayer("ground", -1.6f, 2.6f, 1f, -10);
        }

        void AddLayer(string key, float bottom, float height, float speed, int order)
        {
            var texture = Resources.Load<Texture2D>("Orchard/" + key);
            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(.5f, 0), texture.height / height, 0, SpriteMeshType.FullRect);
            var strip = new GameObject(key).transform;
            strip.position = new Vector3(key == "sky" ? sprite.bounds.size.x * .25f : 0, bottom, 0);
            strip.SetParent(transform, true);
            float width = sprite.bounds.size.x;
            for (int i = -1; i <= 1; i++)
            {
                var tile = new GameObject(key, typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
                tile.transform.SetParent(strip, false);
                tile.transform.localPosition = Vector3.right * (i * width);
                tile.sprite = sprite;
                tile.sortingOrder = order;
            }
            layers.Add((strip, width, speed, sprite));
        }

        void LateUpdate()
        {
            float distance = GameManager.Instance.GameSpeed * Time.deltaTime;
            foreach (var layer in layers)
            {
                var position = layer.strip.position;
                position.x -= distance * layer.speed;
                if (position.x < -layer.width * .5f)
                    position.x += layer.width;
                layer.strip.position = position;
            }
        }

        void OnDestroy()
        {
            foreach (var layer in layers)
                Destroy(layer.sprite);
        }
    }
}
