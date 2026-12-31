using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class RoomShelfFigure : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] SpriteRenderer wallBehindFigure;

        const float Duration = .64f;
        SpriteRenderer figure;
        Vector3 restPosition;
        float hopStart;
        bool hopping;

        void Awake()
        {
            figure = GetComponent<SpriteRenderer>();
            restPosition = transform.localPosition;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || hopping) return;
            FoxAudio.Play(FoxAudio.Cue.Bounce);
            hopStart = Time.unscaledTime;
            hopping = true;
            figure.enabled = true;
            wallBehindFigure.enabled = true;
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
            transform.localPosition = restPosition + new Vector3(.075f * lift, .26f * lift, 0f);
        }

        void OnDisable()
        {
            if (hopping) Restore();
        }

        void Restore()
        {
            hopping = false;
            figure.enabled = false;
            wallBehindFigure.enabled = false;
            transform.localPosition = restPosition;
        }
    }
}
