using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class TimelineScrubArea : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    
    internal UnityAction<float> OnScrubStart; // x
    internal UnityAction<float, float> OnScrub; // x, delta
    internal UnityAction OnScrubEnd;


    RectTransform rectTransform;
    bool _dragging;
    float _lastX;

    public void OnPointerDown(PointerEventData data)
    {
        _lastX = GetScrubPosition(data);
        OnScrubStart?.Invoke(_lastX);
    }
    public void OnBeginDrag(PointerEventData data)
    {
        _dragging = true;

        _lastX = GetScrubPosition(data);
    }

    public void OnDrag(PointerEventData data)
    {
        var x = GetScrubPosition(data);
        var delta = x - _lastX;
        _lastX = x;
        OnScrub?.Invoke(_lastX, delta);
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        _dragging = false;
        OnScrubEnd?.Invoke();
    }


    float GetScrubPosition(PointerEventData data)
    {
        rectTransform = transform as RectTransform;

        float x = 0;
        Vector2 point;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, data.position, data.pressEventCamera, out point))
        {
            x = rectTransform.GetLocalPointNormalized(point).x;
        }
        return x;
    }

    

}
}