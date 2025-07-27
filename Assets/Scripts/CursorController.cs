using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class CursorController : SingletonBehaviour<CursorController>
{
    public static readonly string InteractableUssClassName = "interactable";

    public Texture2D defaultCursor;
    public Texture2D interactCursor;
    public Vector2 hotspot = Vector2.zero;
    public List<UIDocument> uiDocuments;

    void Start()
    {
        ResetCursor();

        SetupUIElements();
    }

    public void SetupUIElements()
    {
        ResetCursor();
        foreach (var uiDocument in uiDocuments)
        {
            SetupUIElements(uiDocument);
        }
    }

    public void SetupUIElements(UIDocument uiDocument)
    {
        var root = uiDocument.rootVisualElement;
        if (root == null) return;

        var elements = root.Query<VisualElement>(className: InteractableUssClassName).ToList();

        foreach (var element in elements)
        {
            SetupCallbacks(element);
        }
    }

    void SetupCallbacks(VisualElement element)
    {
        element.UnregisterCallback<PointerEnterEvent>(OnPointerInteractEnter);
        element.UnregisterCallback<PointerLeaveEvent>(OnPointerLeave);

        if (element.enabledSelf)
        {
            element.RegisterCallback<PointerEnterEvent>(OnPointerInteractEnter);
            element.RegisterCallback<PointerLeaveEvent>(OnPointerLeave);
        }
    }

    void OnPointerInteractEnter(PointerEnterEvent evt) => SetToMode(CursorType.Interact);
    void OnPointerLeave(PointerLeaveEvent evt) => SetToMode(CursorType.Default);

    public void SetToMode(CursorType type)
    {
        switch (type)
        {
            case CursorType.Interact:
                Cursor.SetCursor(interactCursor, hotspot, UnityEngine.CursorMode.Auto);
                break;
            default:
                ResetCursor();
                break;
        }
    }

    public void ResetCursor()
    {
        Cursor.SetCursor(defaultCursor, hotspot, UnityEngine.CursorMode.Auto);
    }
}