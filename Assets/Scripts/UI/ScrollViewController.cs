using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

public class ScrollViewController : MonoBehaviour
{
    public string scrollViewName = "ScrollView";
    public float itemWidth = 100f;

    private ScrollView scrollView;


    void Start()
    {
        VisualElement root = gameObject.GetComponent<UIDocument>().rootVisualElement;

        scrollView = root.Query<ScrollView>(scrollViewName);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            float scrollPosition = scrollView.horizontalScroller.value;
            int nearestIndex = Mathf.RoundToInt(scrollPosition / itemWidth);
            float targetPosition = nearestIndex * itemWidth + itemWidth;
            Debug.Log(targetPosition);
            SnapToItem(scrollView, targetPosition);
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            float scrollPosition = scrollView.horizontalScroller.value;
            int nearestIndex = Mathf.RoundToInt(scrollPosition / itemWidth);
            float targetPosition = nearestIndex * itemWidth - itemWidth;
            Debug.Log(targetPosition);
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