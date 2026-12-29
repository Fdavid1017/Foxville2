using UnityEngine;

namespace FoxRunner
{
    public class Spawner : MonoBehaviour
    {
        public Transform obstaclesParent;
        public float minSpawnInterval = 1.1f;
        public float maxSpawnInterval = 1.85f;
        readonly Sprite[] obstacles = new Sprite[14];
        readonly Sprite[] birds = new Sprite[3];

        void Awake()
        {
            for (int i = 0; i < obstacles.Length; i++)
                obstacles[i] = Load("obstacle" + i, i < 9 ? .9f : 1.05f);
            for (int i = 0; i < birds.Length; i++)
                birds[i] = Load("bird" + i, 1f);
        }

        static Sprite Load(string key, float width)
        {
            var texture = Resources.Load<Texture2D>("Orchard/" + key);
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(.5f, 0), texture.width / width);
        }

        void OnEnable() => Schedule();
        void OnDisable() => CancelInvoke();
        void Schedule() => Invoke(nameof(Spawn), Random.Range(minSpawnInterval, maxSpawnInterval));

        void Spawn()
        {
            var camera = Camera.main;
            Place(camera.orthographicSize * camera.aspect + 1, Random.Range(0, 15));
            Schedule();
        }

        public void Preview()
        {
            float edge = Camera.main.orthographicSize * Camera.main.aspect;
            Place(-.24f * edge, Random.Range(0, 9));
            Place(.24f * edge, Random.Range(9, 14));
            Place(.73f * edge, 14);
        }

        void Place(float x, int index)
        {
            bool flying = index == obstacles.Length;
            var sprite = flying ? birds[0] : obstacles[index];
            var item = new GameObject(sprite.name, typeof(SpriteRenderer), typeof(BoxCollider), typeof(Obstacle));
            item.tag = "Obstacle";
            item.transform.SetParent(obstaclesParent, false);
            item.transform.position = new Vector3(x, flying ? 1.38f : .05f, 0);
            var view = item.GetComponent<SpriteRenderer>();
            view.sprite = sprite;
            view.sortingOrder = 5;
            if (flying)
                item.AddComponent<AnimatedSprite>().sprites = birds;
            var hit = item.GetComponent<BoxCollider>();
            hit.isTrigger = true;
            hit.size = new Vector3(sprite.bounds.size.x * .72f, flying ? .38f : sprite.bounds.size.y * .84f, .75f);
            hit.center = Vector3.up * hit.size.y * .5f;
        }

        void OnDestroy()
        {
            foreach (var sprite in obstacles) Destroy(sprite);
            foreach (var sprite in birds) Destroy(sprite);
        }
    }
}
