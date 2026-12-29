using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixelColoring
{
    public class ColorItem : MonoBehaviour, IPointerClickHandler
    {
        public UnityEvent<Color32> OnSelect = new();
        public Color32 color;
        public GameObject selectedDisplay;
        [SerializeField] TextMeshProUGUI text;
        [SerializeField] Image image;
        public bool IsDisabled { get; private set; }

        public static GameObject Create(Transform parent)
        {
            GameObject item = new GameObject("Color", typeof(RectTransform), typeof(Image), typeof(ColorItem));
            item.transform.SetParent(parent, false);
            RectTransform rect = item.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(62, 62);
            ColorItem component = item.GetComponent<ColorItem>();
            component.image = item.GetComponent<Image>();
            var edge = item.AddComponent<Outline>();
            edge.effectColor = new Color(1f, .72f, .2f);
            edge.effectDistance = new Vector2(4, 4);
            GameObject caption = new GameObject("Number", typeof(RectTransform), typeof(TextMeshProUGUI));
            caption.transform.SetParent(item.transform, false);
            RectTransform label = caption.GetComponent<RectTransform>();
            label.anchorMin = Vector2.zero;
            label.anchorMax = Vector2.one;
            label.offsetMin = Vector2.zero;
            label.offsetMax = Vector2.zero;
            component.text = caption.GetComponent<TextMeshProUGUI>();
            component.text.alignment = TextAlignmentOptions.Center;
            component.text.fontSize = 30;
            if (WorkshopUI.Font) component.text.font = WorkshopUI.Font;
            component.text.raycastTarget = false;
            return item;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsDisabled) OnSelect.Invoke(color);
        }

        public void Setup(int index, Color32 color)
        {
            this.color = color;
            IsDisabled = false;
            text.gameObject.SetActive(true);
            text.text = index.ToString();
            text.color = (color.r * .299f + color.g * .587f + color.b * .114f) > 145f
                ? new Color(.15f, .10f, .08f) : Color.white;
            image.color = color;
            Deselect();
        }

        public void Select()
        {
            GetComponent<Outline>().enabled = true;
        }

        public void Deselect()
        {
            GetComponent<Outline>().enabled = false;
        }

        public void Disable()
        {
            IsDisabled = true;
            Deselect();
            text.text = "X";
        }
    }
}
