using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class BedroomWardrobe : MonoBehaviour, IPointerClickHandler
    {
        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            var camera = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
            if (camera == null) return;
            FoxAudio.Play(FoxAudio.Cue.Latch);
            var position = camera.WorldToScreenPoint(transform.position);
            MainGame.WardrobeUI.Instance?.Open(new Vector2(position.x, position.y));
        }
    }
}
