using UnityEngine;
using UnityEngine.EventSystems;

public class ChangeCursor : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public CursorMode mode;

    public void OnPointerEnter(PointerEventData eventData)
    {
        CursorController.Instance.SetToMode(mode);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CursorController.Instance.ResetCursor();
    }
}