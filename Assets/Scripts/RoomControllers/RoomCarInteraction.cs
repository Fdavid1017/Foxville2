using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class RoomCarInteraction : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] SpriteRenderer headlights;

        float flashStart;
        bool flashing;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            FoxAudio.Play(FoxAudio.Cue.Horn, .36f);
            flashStart = Time.unscaledTime;
            flashing = true;
            headlights.enabled = true;
        }

        void Update()
        {
            if (!flashing) return;
            float elapsed = Time.unscaledTime - flashStart;
            headlights.enabled = elapsed < .14f || (elapsed >= .26f && elapsed < .40f);
            flashing = elapsed < .40f;
        }

        void OnDisable()
        {
            flashing = false;
            if (headlights != null) headlights.enabled = false;
        }
    }
}
