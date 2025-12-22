using System;
using AYellowpaper.SerializedCollections;
using UI;
using UnityEngine;

public class BookController : MonoBehaviour
{
    static readonly int Appear = Animator.StringToHash("Appear");
    static readonly int Disappear = Animator.StringToHash("Disappear");

    [SerializedDictionary("Category Name", "Objects")]
    public SerializedDictionary<string, PageItem[]> categories = new();

    public AppearAnimController leftAppearAnimController;

    public AppearAnimController rightAppearAnimController;

    string currentCategory;
    Animator leftPageAnimator;
    string oldCategory;
    Animator rightPageAnimator;

    void Awake()
    {
        leftPageAnimator = leftAppearAnimController.GetComponent<Animator>();
        rightPageAnimator = rightAppearAnimController.GetComponent<Animator>();

        BookCategoryController.OnSelected.AddListener(categoryName =>
        {
            oldCategory = currentCategory;
            currentCategory = categoryName;

            rightPageAnimator.SetTrigger(Disappear);
            leftPageAnimator.SetTrigger(Disappear);
        });

        rightAppearAnimController.onDisappear.AddListener(() =>
        {
            if (oldCategory != null)
            {
                TogglePage(PageItem.PageSide.Right, false, oldCategory);
            }

            TogglePage(PageItem.PageSide.Right, true, currentCategory);
            rightPageAnimator.SetTrigger(Appear);
        });

        leftAppearAnimController.onDisappear.AddListener(() =>
        {
            if (oldCategory != null)
            {
                TogglePage(PageItem.PageSide.Left, false, oldCategory);
            }

            TogglePage(PageItem.PageSide.Left, true, currentCategory);
            leftPageAnimator.SetTrigger(Appear);
        });
    }

    void TogglePage(PageItem.PageSide side, bool active, string categoryName)
    {
        foreach (PageItem item in categories[categoryName])
        {
            if (item.side == side)
            {
                foreach (GameObject go in item.items)
                {
                    go.SetActive(active);
                }
            }
        }
    }

    [Serializable]
    public class PageItem
    {
        public enum PageSide
        {
            Left,
            Right
        }

        public PageSide side;
        public GameObject[] items;
    }
}