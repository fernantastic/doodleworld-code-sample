using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld
{
public class DragHandler : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    public delegate void DragEvent(PointerEventData eventData);
    public delegate void DragEndEvent(PointerEventData eventData, Vector2 originalPosition);
    public DragEvent OnDragStart;
    public DragEvent OnDragging;
    public DragEndEvent OnDragEnd;
    public DragEvent OnDragEndInArea;
    public DragEvent OnDragLeaveArea;
    public DragEvent OnDragReenterArea;

    RectTransform rectTransform;
    Vector2 originalPosition;
    public RectTransform dragArea;
    bool outOfDragArea;

    void OnEnable()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalPosition = rectTransform.anchoredPosition;
        if (dragArea)
        {
            outOfDragArea = !RectTransformUtility.RectangleContainsScreenPoint(dragArea, eventData.position);
        }
        OnDragStart?.Invoke(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        OnDragging?.Invoke(eventData);
        if (dragArea)
        {
            bool inDragArea = RectTransformUtility.RectangleContainsScreenPoint(dragArea, eventData.position);
            if (outOfDragArea && !inDragArea)
                OnDragLeaveArea?.Invoke(eventData);
            else if (!outOfDragArea && inDragArea)
                OnDragReenterArea?.Invoke(eventData);
            outOfDragArea = !inDragArea;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition = originalPosition;
        OnDragEnd?.Invoke(eventData, originalPosition);

        if (dragArea)
        {
            if (outOfDragArea)
                OnDragEndInArea?.Invoke(eventData);
        }
    }

}
}