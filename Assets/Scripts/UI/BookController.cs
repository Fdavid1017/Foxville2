using System;
using AYellowpaper.SerializedCollections;
using UI;
using UnityEngine;

public class BookController : MonoBehaviour
{
    [SerializedDictionary("Category Name", "Objects")]
    public SerializedDictionary<string, GameObject[]> categories = new();

    void Awake()
    {
        BookCategoryController.OnSelected.AddListener(categoryName => { Debug.Log("Category Name: " + categoryName); });
    }
}