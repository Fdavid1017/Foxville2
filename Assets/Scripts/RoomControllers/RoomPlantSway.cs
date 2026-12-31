using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class RoomPlantSway : MonoBehaviour, IPointerMoveHandler
    {
        static readonly int Bend = Shader.PropertyToID("_Bend");
        static readonly int Anchor = Shader.PropertyToID("_Anchor");
        static readonly int Geometry = Shader.PropertyToID("_Geometry");
        static readonly int PlantTint = Shader.PropertyToID("_PlantTint");

        [SerializeField] Material swayMaterial;
        [SerializeField] float idleAngle = 1.45f;
        [SerializeField] float idleSpeed = 1.6f;
        [SerializeField] float impulseScale = 0.9f;
        [SerializeField] float maxImpulse = 52f;
        [SerializeField] float spring = 17f;
        [SerializeField] float damping = 4.5f;

        SpriteRenderer plant;
        Material restingMaterial;
        MaterialPropertyBlock properties;
        float bendScale;
        float angle;
        float velocity;
        float phase;

        void Awake()
        {
            plant = GetComponent<SpriteRenderer>();
            restingMaterial = plant.sharedMaterial;
            Sprite sprite = plant.sprite;
            if (sprite == null || swayMaterial == null) return;

            float anchor = Mathf.Max(.05f, sprite.pivot.y / sprite.rect.height - .04f);
            Vector3 size = sprite.bounds.size;
            Vector3 worldSize = plant.bounds.size;
            bendScale = anchor * worldSize.y / worldSize.x;
            phase = Random.value * Mathf.PI * 2f;

            properties = new MaterialPropertyBlock();
            plant.GetPropertyBlock(properties);
            properties.SetFloat(Anchor, anchor);
            properties.SetVector(Geometry, new Vector4(size.x, sprite.pivot.x / sprite.rect.width, 0f, 0f));
            properties.SetColor(PlantTint, plant.color);
        }

        void OnEnable()
        {
            if (properties == null) return;
            plant.sharedMaterial = swayMaterial;
            ApplyBend(0f);
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            if (Mathf.Abs(eventData.delta.x) > 4f) FoxAudio.Play(FoxAudio.Cue.Cloth, .14f, .32f);
            velocity = Mathf.Clamp(velocity + eventData.delta.x * impulseScale, -maxImpulse, maxImpulse);
        }

        void Update()
        {
            if (properties == null) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            velocity += (-spring * angle - damping * velocity) * dt;
            angle += velocity * dt;
            float idle = Mathf.Sin(Time.time * idleSpeed + phase) * idleAngle;
            ApplyBend(Mathf.Clamp(Mathf.Tan((angle + idle) * Mathf.Deg2Rad) * bendScale, -.085f, .085f));
        }

        void ApplyBend(float value)
        {
            properties.SetFloat(Bend, value);
            plant.SetPropertyBlock(properties);
        }

        void OnDisable()
        {
            if (properties != null)
            {
                ApplyBend(0f);
                plant.sharedMaterial = restingMaterial;
            }

            angle = 0f;
            velocity = 0f;
        }
    }
}
