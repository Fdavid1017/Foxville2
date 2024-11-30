using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class ScrollViewController : MonoBehaviour
{
    public string scrollViewName = "ScrollView";
    public float itemWidth = 100f;

    ScrollView scrollView;
    float maxValue;
    bool isScrolling = false;

    void Start()
    {
        VisualElement root = gameObject.GetComponent<UIDocument>().rootVisualElement;
        int itemCount = root.Q("unity-content-container").childCount;
        maxValue = (itemCount - 1) * itemWidth;

        scrollView = root.Query<ScrollView>(scrollViewName);


        root.Q<VisualElement>("PreviousCategoryIcon")
            .RegisterCallback<ClickEvent>((ClickEvent evt) => { MoveToPreviousTab(); });
        root.Q<VisualElement>("NextCategoryIcon")
            .RegisterCallback<ClickEvent>((ClickEvent evt) => { MoveToNextTab(); });
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            MoveToPreviousTab();

        if (Input.GetKeyDown(KeyCode.RightArrow))
            MoveToNextTab();
    }

    void MoveToPreviousTab()
    {
        if (isScrolling) return;

        float scrollPosition = scrollView.horizontalScroller.value;
        int nearestIndex = Mathf.RoundToInt(scrollPosition / itemWidth);
        float targetPosition = ConvertValueToValidPosition(nearestIndex * itemWidth - itemWidth);

        SnapToItem(scrollView, targetPosition);
    }

    void MoveToNextTab()
    {
        if (isScrolling) return;

        float scrollPosition = scrollView.horizontalScroller.value;
        int nearestIndex = Mathf.RoundToInt(scrollPosition / itemWidth);
        float targetPosition = ConvertValueToValidPosition(nearestIndex * itemWidth + itemWidth);

        SnapToItem(scrollView, targetPosition);
    }

    float ConvertValueToValidPosition(float value)
    {
        if (itemWidth <= 0)
            throw new ArgumentException("itemWidth must be greater than 0");

        var clampedPosition = Mathf.Clamp(value, 0, maxValue);
        float remainder = clampedPosition % itemWidth;

        if (remainder == 0)
            return clampedPosition;

        float lower = clampedPosition - remainder;
        float higher = lower + itemWidth;

        return (clampedPosition - lower < higher - clampedPosition) ? lower : higher;
    }

    void SnapToItem(ScrollView scrollView, float targetPosition)
    {
        if (isScrolling) return;

        scrollView.schedule.Execute(() =>
        {
            scrollView.horizontalScroller.value = Mathf.Lerp(
                scrollView.horizontalScroller.value,
                targetPosition,
                0.1f
            );

            isScrolling = Mathf.Abs(scrollView.horizontalScroller.value - targetPosition) > 0.1f;
        }).Until(() => Mathf.Abs(scrollView.horizontalScroller.value - targetPosition) < 0.1f);
    }
}