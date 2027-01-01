using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class RoomShelfFigure : MonoBehaviour, IPointerClickHandler
    {
        const float Duration = .64f;
        Vector3 restPosition;
        float hopStart;
        bool hopping;

        void Awake()
        {
            restPosition = transform.localPosition;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || hopping) return;
            FoxAudio.Play(FoxAudio.Cue.Bounce);
            hopStart = Time.unscaledTime;
            hopping = true;
        }

        void Update()
        {
            if (!hopping) return;
            float progress = (Time.unscaledTime - hopStart) / Duration;
            if (progress >= 1f)
            {
                Restore();
                return;
            }

            float lift = Mathf.Sin(progress * Mathf.PI);
            transform.localPosition = restPosition + Vector3.up * (.22f * lift);
        }

        void OnDisable()
        {
            if (hopping) Restore();
        }

        void Restore()
        {
            hopping = false;
            transform.localPosition = restPosition;
        }
    }
}
