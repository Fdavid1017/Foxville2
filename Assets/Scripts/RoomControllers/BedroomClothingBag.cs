using UnityEngine;
using UnityEngine.EventSystems;

namespace MainGame.RoomControllers
{
    public sealed class BedroomClothingBag : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        SpriteRenderer bag;
        Sprite closed, open;
        Vector3 restingPosition;
        Quaternion restingRotation;
        float bounceTime = -1;

        void Awake()
        {
            bag = GetComponent<SpriteRenderer>();
            closed = bag.sprite;
            open = Resources.Load<Sprite>("ClothingShop/BagOpen");
            restingPosition = transform.localPosition;
            restingRotation = transform.localRotation;
        }

        public void OnPointerEnter(PointerEventData eventData) => bag.sprite = open;
        public void OnPointerExit(PointerEventData eventData) => bag.sprite = closed;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            var camera = eventData.pressEventCamera != null ? eventData.pressEventCamera : Camera.main;
            if (camera == null) return;
            FoxAudio.Play(FoxAudio.Cue.Cloth);
            bounceTime = 0;
            var screenPosition = camera.WorldToScreenPoint(transform.position);
            MainGame.ClothingUI.Instance?.Open(new Vector2(screenPosition.x, screenPosition.y));
        }

        void Update()
        {
            if (bounceTime < 0) return;
            bounceTime += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(bounceTime / .45f);
            float arc = Mathf.Sin(t * Mathf.PI);
            transform.localPosition = restingPosition + Vector3.up * (.35f * arc);
            transform.localRotation = restingRotation * Quaternion.Euler(0, 0, 9f * arc * Mathf.Cos(t * Mathf.PI));
            if (t >= 1) bounceTime = -1;
        }

        void OnDisable()
        {
            bag.sprite = closed;
            transform.localPosition = restingPosition;
            transform.localRotation = restingRotation;
            bounceTime = -1;
        }
    }
}
