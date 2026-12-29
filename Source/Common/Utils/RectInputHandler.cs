using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DoodleStudioWorld
{
public class RectInputHandler : MonoBehaviour, IPointerDownHandler, IDragHandler, IBeginDragHandler, IEndDragHandler, IPointerUpHandler, IPointerMoveHandler, IPointerExitHandler, IPointerEnterHandler
{
    public class TouchData
    {
        public PointerEventData eventData;

        public int fingerId;
        public Vector2 posOnStart;
        public Vector2 posPrevious;
        public Vector2 posLast; // normalized
        public bool dragging;
        public int fingersOnTouch;
        public int fingersLast;
        public bool isLeftMouse { get { return eventData.button == PointerEventData.InputButton.Left; }}
        public bool isMiddleMouse { get { return eventData.button == PointerEventData.InputButton.Middle; }}
        public bool isRightMouse { get { return eventData.button == PointerEventData.InputButton.Right; }}
        
        public TouchData(PointerEventData eventData)
        {
            this.eventData = eventData;
        }
    }

    public Action<TouchData> onTouchDown;
    public Action<TouchData> onTouchUp;
    public Action<TouchData> onTouchMove;
    public Action<TouchData> onTouchLeftBounds;
    public Action<TouchData> onTouchReenteredBounds;
    public Action<TouchData> onBeginDrag;
    public Action<TouchData> onDrag;
    // public Action<TouchData> onEndDrag;

    Canvas canvas;
    RectTransform targetRectTransform; // Child rect transform to normalize positions to
    public RectTransform childRectTransform; // Child rect transform to normalize positions to

    private Dictionary<int, TouchData> touchList = new Dictionary<int, TouchData>();

    void OnEnable()
    {
        targetRectTransform = GetComponent<RectTransform>();
        canvas = targetRectTransform.GetComponentInParent<Canvas>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        TouchData touchData = new TouchData(eventData);
        if (touchData.isMiddleMouse || touchData.isRightMouse)
            return;
        touchData.fingerId = eventData.pointerId;
        touchData.posOnStart = GetRelativePosition(eventData.position);
        touchData.posLast = touchData.posPrevious = touchData.posOnStart;
        touchData.fingersOnTouch = touchData.fingersLast = Input.touchCount;

        touchList[touchData.fingerId] = touchData;

        onTouchDown?.Invoke(touchData);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (touchList.ContainsKey(eventData.pointerId))
        {
            TouchData touchData = touchList[eventData.pointerId];
            touchData.eventData = eventData;
            touchData.posLast = GetRelativePosition(eventData.position);
            touchData.fingersLast = Input.touchCount;

            if (touchData.isMiddleMouse || touchData.isRightMouse)
                return;

            onTouchMove?.Invoke(touchData);

            touchData.posPrevious = touchData.posLast;
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (touchList.ContainsKey(eventData.pointerId))
        {
            TouchData touchData = touchList[eventData.pointerId];
            touchData.eventData = eventData;
            touchData.posLast = GetRelativePosition(eventData.position);

            if (touchData.isMiddleMouse || touchData.isRightMouse)
                return;

            onTouchLeftBounds?.Invoke(touchData);

            touchData.posPrevious = touchData.posLast;
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (touchList.ContainsKey(eventData.pointerId))
        {
            TouchData touchData = touchList[eventData.pointerId];
            touchData.eventData = eventData;
            touchData.posLast = GetRelativePosition(eventData.position);

            if (touchData.isMiddleMouse || touchData.isRightMouse)
                return;
            
            onTouchReenteredBounds?.Invoke(touchData);

            touchData.posPrevious = touchData.posLast;
        }
    }


    public void OnBeginDrag(PointerEventData eventData)
    {
        if (touchList.ContainsKey(eventData.pointerId))
        {
            TouchData touchData = touchList[eventData.pointerId];
            touchData.eventData = eventData;
            touchData.posLast = GetRelativePosition(eventData.position);

            if (touchData.isMiddleMouse || touchData.isRightMouse)
                return;
            
            onBeginDrag?.Invoke(touchData);

            touchData.posPrevious = touchData.posLast;
        }
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (touchList.ContainsKey(eventData.pointerId))
        {
            TouchData touchData = touchList[eventData.pointerId];
            touchData.eventData = eventData;
            touchData.posLast = GetRelativePosition(eventData.position);

            if (touchData.isMiddleMouse || touchData.isRightMouse)
                return;
            
            onDrag?.Invoke(touchData);

            touchData.posPrevious = touchData.posLast;
        }
    }
    public void OnEndDrag(PointerEventData eventData)
    {
        OnPointerUp(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (touchList.ContainsKey(eventData.pointerId))
        {
            TouchData touchData = touchList[eventData.pointerId];
            touchList.Remove(eventData.pointerId);

            onTouchUp?.Invoke(touchData);
        }
    }

    public void ForceOnPointerDown(PointerEventData eventData) { OnPointerDown(eventData); }
    public void ForceOnPointerMove(PointerEventData eventData) { OnPointerMove(eventData); }
    public void ForceOnPointerUp(PointerEventData eventData, bool invokeTouchUp = true)
    {
        if (invokeTouchUp)
        {
            OnPointerUp(eventData);
        } else {
            if (touchList.ContainsKey(eventData.pointerId))
                touchList.Remove(eventData.pointerId);
        }

    }
    public void ForceOnBeginDrag(PointerEventData eventData) { OnBeginDrag(eventData); }
    public void ForceOnDrag(PointerEventData eventData) { OnDrag(eventData); }
    public void ForceOnEndDrag(PointerEventData eventData) { OnEndDrag(eventData); }

    private Vector2 GetRelativePosition(Vector2 position)
    {
        Camera cam = null;
        if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
            cam = canvas.worldCamera;
        Vector2 localPoint, normalizedPosition;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(targetRectTransform, position, cam, out localPoint);

        if (childRectTransform)
        {
            Vector2 localPointChild;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(childRectTransform, targetRectTransform.TransformPoint(localPoint), cam, out localPointChild);

            normalizedPosition = new Vector2(
                localPointChild.x / childRectTransform.rect.width,
                localPointChild.y / childRectTransform.rect.height
            );
            normalizedPosition += Vector2.one * .5f;

            return normalizedPosition;

        }
        normalizedPosition = new Vector2(
            localPoint.x / targetRectTransform.rect.width,
            localPoint.y / targetRectTransform.rect.height
        );
        normalizedPosition += Vector2.one * .5f;

        return normalizedPosition;
    }



}
}
