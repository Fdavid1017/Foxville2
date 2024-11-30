using UnityEngine;
using UnityEngine.UIElements;

public class ScrollViewController : MonoBehaviour
{
    public string scrollViewName = "ScrollView";
    public bool snap = true;
    public  float itemWidth = 100f;
    public  float spacing = 0f; // Távolság az elemek között
    
    
    private ScrollView _scrollView;

    void Start()
    {
        VisualElement root = gameObject.GetComponent<UIDocument>().rootVisualElement;

        _scrollView = root.Query<ScrollView>(scrollViewName);
        _scrollView.RegisterCallback<MouseUpEvent>(OnMouseUp, TrickleDown.TrickleDown);
    }

    public void OnMouseUp(MouseUpEvent evt)
    {
        if (snap)
        {
            Debug.Log("Snap");
            
            float scrollPosition = _scrollView.horizontalScroller.value;
            float itemFullWidth = itemWidth + spacing;
            int nearestIndex = Mathf.RoundToInt(scrollPosition / itemFullWidth);
            float targetPosition = nearestIndex * itemFullWidth;

            SnapToItem(_scrollView, targetPosition);
        }
    }
    
    void SnapToItem(ScrollView scrollView, float targetPosition)
    {
        scrollView.schedule.Execute(() =>
        {
            scrollView.horizontalScroller.value = Mathf.Lerp(
                scrollView.horizontalScroller.value,
                targetPosition,
                0.1f
            );
        }).Until(() => Mathf.Abs(scrollView.horizontalScroller.value - targetPosition) < 0.1f);
    }
}
