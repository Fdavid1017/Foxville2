using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

[RequireComponent(typeof(RectTransform))]
public class RectClickDetector : MonoBehaviour, IPointerClickHandler
{
    public UnityEvent<float> onClick;

    RectTransform _target;

    void Awake()
    {
        _target = GetComponent<RectTransform>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Vector2 localPoint;

        // Képernyő pozíció → helyi pozíció a recten belül
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _target,
                eventData.position,
                eventData.pressEventCamera,
                out localPoint))
        {
            // 0 pont a rect középpontja → átváltás 0..1 tartományra
            float halfWidth = _target.rect.width * 0.5f;
            float x0To1 = Mathf.Clamp01((localPoint.x + halfWidth) / _target.rect.width);

            onClick?.Invoke(x0To1);
        }
    }
}