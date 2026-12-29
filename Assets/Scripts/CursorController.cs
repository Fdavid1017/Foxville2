using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class CursorController : SingletonBehaviour<CursorController>
{
    public const string InteractableUssClassName = "interactable";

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
        foreach (var uiDocument in uiDocuments) SetupUIElements(uiDocument);
    }

    public void SetupUIElements(UIDocument uiDocument)
    {
        var root = uiDocument.rootVisualElement;
        if (root == null) return;

        var elements = root.Query<VisualElement>(className: InteractableUssClassName).ToList();

        foreach (var element in elements) SetupCallbacks(element);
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

    void OnPointerInteractEnter(PointerEnterEvent evt)
    {
        SetToMode(CursorType.Interact);
    }

    void OnPointerLeave(PointerLeaveEvent evt)
    {
        SetToMode(CursorType.Default);
    }

    public void SetToMode(CursorType type)
    {
        switch (type)
        {
            case CursorType.Interact:
                Cursor.SetCursor(interactCursor, hotspot, CursorMode.Auto);
                break;
            default:
                ResetCursor();
                break;
        }
    }

    public void ResetCursor()
    {
        Cursor.SetCursor(defaultCursor, hotspot, CursorMode.Auto);
    }

    static Texture2D pencil;

    public static void SetPencil(Color32 color)
    {
        if (pencil != null) Destroy(pencil);
        Texture2D source = Resources.Load<Texture2D>("Workshop/Pencil");
        if (source == null || !source.isReadable) return;
        pencil = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
        Color32[] pixels = source.GetPixels32();
        for (int i = 0; i < pixels.Length; i++)
        {
            Color32 pixel = pixels[i];
            pixel.r = (byte)(pixel.r * color.r / 255);
            pixel.g = (byte)(pixel.g * color.g / 255);
            pixel.b = (byte)(pixel.b * color.b / 255);
            pixels[i] = pixel;
        }
        pencil.SetPixels32(pixels);
        pencil.Apply();
        Cursor.SetCursor(pencil, new Vector2(1, pencil.height - 2), CursorMode.Auto);
    }

    public static void ResetPencil()
    {
        if (Instance != null) Instance.ResetCursor();
        else Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        if (pencil != null) Destroy(pencil);
        pencil = null;
    }
}
