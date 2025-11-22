using System;
using AYellowpaper.SerializedCollections;
using UI;
using UnityEngine;

public class BookController : MonoBehaviour
{
    static readonly int Appear = Animator.StringToHash("Appear");
    static readonly int Disappear = Animator.StringToHash("Disappear");

    [SerializedDictionary("Category Name", "Objects")]
    public SerializedDictionary<string, GameObject[]> categories = new();

    public AppearAnimController appearAnimController;
    public Animator rightPageAnimator;

    string currentCategory = null;
    string oldCategory = null;

    void Awake()
    {
        BookCategoryController.OnSelected.AddListener(categoryName =>
        {
            oldCategory = currentCategory;
            currentCategory = categoryName;

            rightPageAnimator.SetTrigger(Disappear);
        });

        appearAnimController.onDisappear.AddListener(() =>
        {
            if (oldCategory != null)
            {
                foreach (GameObject go in categories[oldCategory])
                {
                    go.SetActive(false);
                }
            }

            foreach (GameObject go in categories[currentCategory])
            {
                go.SetActive(true);
            }

            rightPageAnimator.SetTrigger(Appear);
        });
    }
}