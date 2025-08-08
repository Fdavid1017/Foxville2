using UnityEngine;
using UnityEngine.EventSystems;

public class ChangeCursor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public CursorType type;

    public void OnPointerEnter(PointerEventData eventData)
    {
        CursorController.Instance?.SetToMode(type);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CursorController.Instance?.ResetCursor();
    }
}