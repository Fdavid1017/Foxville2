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

        int index;

        public void Setup(int index, Color32 color)
        {
            this.index = index;
            this.color = color;

            text.SetText(this.index.ToString());
            image.color = color;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            OnSelect?.Invoke(color);
            selectedDisplay.SetActive(true);
        }

        public void Deselect()
        {
            selectedDisplay.SetActive(false);
        }
    }
}