using System;
using UnityEngine;
using UnityEngine.UIElements;


namespace UI
{
    [RequireComponent(typeof(UIDocument))]
    public class ScrollViewController : MonoBehaviour
    {
        public string scrollViewName = "ScrollView";

        [Min(0)]
        public float scrollTime = 0.1f;

        [Min(0)]
        public float itemWidth = 100f;

        public float itemGapLeft = 0f;
        public float itemGapRight = 0f;

        ScrollView scrollView;
        float maxValue;
        bool isScrolling = false;
        VisualElement root;
        VisualElement contentContainer;
        float itemWidthWMargin;

        void OnEnable()
        {
            SetupElements();

            root.Q<VisualElement>("PreviousCategoryIcon")
                .RegisterCallback<ClickEvent>((ClickEvent evt) => { MoveToPreviousTab(); });
            root.Q<VisualElement>("NextCategoryIcon")
                .RegisterCallback<ClickEvent>((ClickEvent evt) => { MoveToNextTab(); });

            SetupScrollView();
        }

        void Update()
        {
            if (!isScrolling)
            {
                if (Input.GetKeyDown(KeyCode.LeftArrow))
                    MoveToPreviousTab();

                if (Input.GetKeyDown(KeyCode.RightArrow))
                    MoveToNextTab();
            }
        }

        public void SetupScrollView()
        {
            SetupElements();

            foreach (VisualElement child in contentContainer.Children())
            {
                child.style.marginRight = itemGapRight;
                child.style.marginLeft = itemGapLeft;
                child.style.maxWidth = itemWidth;
            }

            int itemCount = contentContainer.childCount;
            itemWidthWMargin = itemWidth + itemGapRight + itemGapLeft;
            maxValue = (itemCount - 1) * itemWidthWMargin;
        }

        void SetupElements()
        {
            root ??= gameObject.GetComponent<UIDocument>().rootVisualElement;

            if (root == null)
                throw new NullReferenceException(nameof(root) + " is not found in the UI document.");

            contentContainer ??= root.Q("unity-content-container");
            scrollView ??= root.Q<ScrollView>(scrollViewName);
        }

        void MoveToPreviousTab()
        {
            if (scrollView == null)
                throw new NullReferenceException(nameof(scrollView) + " is not assigned or found in the UI document.");

            float scrollPosition = scrollView.horizontalScroller.value;
            int nearestIndex = Mathf.RoundToInt(scrollPosition / itemWidthWMargin);
            float targetPosition = ConvertValueToValidPosition(nearestIndex * itemWidthWMargin - itemWidthWMargin);
            SnapToItem(scrollView, targetPosition);
        }

        void MoveToNextTab()
        {
            if (scrollView == null)
                throw new NullReferenceException(nameof(scrollView) + " is not assigned or found in the UI document.");

            float scrollPosition = scrollView.horizontalScroller.value;
            int nearestIndex = Mathf.RoundToInt(scrollPosition / itemWidthWMargin);
            float targetPosition = ConvertValueToValidPosition(nearestIndex * itemWidthWMargin + itemWidth);
            SnapToItem(scrollView, targetPosition);
        }

        float ConvertValueToValidPosition(float value)
        {
            var clampedPosition = Mathf.Clamp(value, 0, maxValue);
            float remainder = clampedPosition % itemWidthWMargin;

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
                    scrollTime
                );

                isScrolling = Mathf.Abs(scrollView.horizontalScroller.value - targetPosition) > 0.1f;
            }).Until(() => Mathf.Abs(scrollView.horizontalScroller.value - targetPosition) < 0.1f);
        }
    }
}