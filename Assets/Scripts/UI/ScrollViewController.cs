using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class ScrollViewController : MonoBehaviour
{
    public string scrollViewName = "ScrollView";
    public bool snap = true;
    public float itemWidth = 100f;

    private ScrollView scrollView;
    private VisualElement scrollContentContainer;


    void Start()
    {
        VisualElement root = gameObject.GetComponent<UIDocument>().rootVisualElement;

        scrollView = root.Query<ScrollView>(scrollViewName);
        scrollContentContainer = scrollView.Q("unity-content-container");

        scrollView.RegisterCallback<MouseUpEvent>(OnMouseUp, TrickleDown.TrickleDown);
    }

    void OnMouseUp(MouseUpEvent evt)
    {
        if (snap)
        {
            Debug.Log("Snap");

            float scrollPosition = scrollView.horizontalScroller.value;
            int nearestIndex = Mathf.RoundToInt(scrollPosition / itemWidth);
            float targetPosition = nearestIndex * itemWidth;

            SnapToItem(scrollView, targetPosition);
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