using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    public class RoomPlantSway : MonoBehaviour, IPointerMoveHandler
    {
        [SerializeField] float idleAngle = 2.9f;
        [SerializeField] float idleSpeed = 1.6f;
        [SerializeField] float impulseScale = 0.9f;
        [SerializeField] float maxImpulse = 52f;
        [SerializeField] float spring = 17f;
        [SerializeField] float damping = 4.5f;

        Quaternion restRotation;
        float angle;
        float velocity;
        float phase;

        void Awake()
        {
            restRotation = transform.localRotation;
            phase = Random.value * Mathf.PI * 2f;
        }

        public void OnPointerMove(PointerEventData eventData)
        {
            velocity = Mathf.Clamp(velocity + eventData.delta.x * impulseScale, -maxImpulse, maxImpulse);
        }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            velocity += (-spring * angle - damping * velocity) * dt;
            angle += velocity * dt;
            float idle = Mathf.Sin(Time.time * idleSpeed + phase) * idleAngle;
            transform.localRotation = restRotation * Quaternion.Euler(0f, 0f, angle + idle);
        }

        void OnDisable()
        {
            transform.localRotation = restRotation;
            angle = 0f;
            velocity = 0f;
        }
    }
}
