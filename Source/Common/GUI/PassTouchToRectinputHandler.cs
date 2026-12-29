using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
// Intercepts a touch, calls a function, passes touch to RectInputHandler so it's used in Editors
public class PassTouchToRectinputHandler : MonoBehaviour, IPointerDownHandler, IPointerMoveHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    
    public void OnPointerDown(PointerEventData data)
    {
        CameraAndInputManager.Instance.inputHandler.ForceOnPointerDown(data);
    }
    public void OnPointerMove(PointerEventData data)
    {
        CameraAndInputManager.Instance.inputHandler.ForceOnPointerMove(data);
    }
    public void OnPointerUp(PointerEventData data)
    {
        CameraAndInputManager.Instance.inputHandler.ForceOnPointerUp(data);
    }
    public void OnBeginDrag(PointerEventData data)
    {
        CameraAndInputManager.Instance.inputHandler.ForceOnBeginDrag(data);
    }
    public void OnDrag(PointerEventData data)
    {
        CameraAndInputManager.Instance.inputHandler.ForceOnDrag(data);
    }
    public void OnEndDrag(PointerEventData data)
    {
        CameraAndInputManager.Instance.inputHandler.ForceOnEndDrag(data);
    }


}
}