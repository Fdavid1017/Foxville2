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
        RectTransform checkmark;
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
            component.checkmark = WorkshopUI.Group(item.transform, "Checkmark");
            WorkshopUI.Place(component.checkmark, 0, 0, 62, 62);
            component.checkmark.anchoredPosition = new Vector2(3, -6);
            CheckStroke(component.checkmark, 21, 28, 13, -45);
            CheckStroke(component.checkmark, 33, 24, 23, 45);
            component.checkmark.gameObject.SetActive(false);
            return item;
        }

        static void CheckStroke(RectTransform parent, float x, float y, float width, float angle)
        {
            var stroke = WorkshopUI.Group(parent, "Stroke");
            WorkshopUI.Place(stroke, x, y, width, 5);
            stroke.pivot = new Vector2(.5f, .5f);
            stroke.localRotation = Quaternion.Euler(0, 0, angle);
            stroke.gameObject.AddComponent<Image>().raycastTarget = false;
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
            checkmark.gameObject.SetActive(false);
            foreach (Image stroke in checkmark.GetComponentsInChildren<Image>(true)) stroke.color = text.color;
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
            text.gameObject.SetActive(false);
            checkmark.gameObject.SetActive(true);
        }
    }
}
