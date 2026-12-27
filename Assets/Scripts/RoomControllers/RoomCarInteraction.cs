using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class RoomCarInteraction : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] SpriteRenderer headlights;
        [SerializeField] SpriteRenderer figure;
        [SerializeField] SpriteRenderer wallBehindFigure;
        [SerializeField] RoomNeonFlicker neon;

        const float Duration = .64f;
        Vector3 figureRest;
        float startTime;
        bool playing;

        void Awake()
        {
            figureRest = figure.transform.localPosition;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || playing) return;

            startTime = Time.unscaledTime;
            playing = true;
            headlights.enabled = true;
            figure.enabled = true;
            wallBehindFigure.enabled = true;
            neon.Flash();
        }

        void Update()
        {
            if (!playing) return;
            float elapsed = Time.unscaledTime - startTime;
            if (elapsed >= Duration)
            {
                Restore();
                return;
            }

            headlights.enabled = elapsed < .14f || (elapsed >= .26f && elapsed < .40f);
            float progress = elapsed / Duration;
            float hop = Mathf.Sin(progress * Mathf.PI);
            figure.transform.localPosition = figureRest + new Vector3(.075f * hop, .13f * hop, 0f);
        }

        void OnDisable()
        {
            if (playing) Restore();
        }

        void Restore()
        {
            playing = false;
            headlights.enabled = false;
            figure.enabled = false;
            wallBehindFigure.enabled = false;
            figure.transform.localPosition = figureRest;
        }
    }
}
