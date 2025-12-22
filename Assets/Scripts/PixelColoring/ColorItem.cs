using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelColoring
{
    public class ColorItem : MonoBehaviour, IPointerClickHandler
    {
        public UnityEvent<Color32> OnSelect;

        public Color32 color;
        public GameObject selectedDisplay;

        [SerializeField]
        TextMeshProUGUI text;

        [SerializeField]
        Image image;

        bool disabled;

        int index;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (disabled) return;

            OnSelect?.Invoke(color);
            selectedDisplay.SetActive(true);
        }

        public void Setup(int index, Color32 color)
        {
            this.index = index;
            this.color = color;

            text.SetText(this.index.ToString());
            image.color = color;
        }

        public void Deselect()
        {
            selectedDisplay.SetActive(false);
        }

        public void Disable()
        {
            disabled = true;
            text.gameObject.SetActive(false);
            image.GetComponent<RectTransform>().localScale = new Vector3(.75f, .75f, 1);
        }
    }
}