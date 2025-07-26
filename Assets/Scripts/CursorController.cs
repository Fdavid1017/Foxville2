using UnityEngine;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

public class CursorController : SingletonBehaviour<CursorController>
{
    public Texture2D defaultCursor;
    public Texture2D interactCursor;
    public Vector2 hotspot = Vector2.zero;

    new void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        ResetCursor();
    }

    public void SetToMode(CursorMode mode)
    {
        switch (mode)
        {
            case CursorMode.Interact:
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