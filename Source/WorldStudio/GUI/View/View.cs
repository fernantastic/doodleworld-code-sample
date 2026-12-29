using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lean.Transition;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class View : ViewBase
{
    internal ViewManager manager { get { return GetManager<ViewManager>(); }}
    internal ViewReferences references { get { return (ViewReferences)manager.references; }}

    internal void TransitionTo(System.Action cb)
    {
        WorldStudioMain.instance.DoTransition(
            OnMiddle: cb
        );
    }

//     internal void MoveTo(System.Action cb, GameObject viewContainer)
//     {
//         var rt = r.container.GetComponent<RectTransform>();
//         var p = rt.anchoredPosition;
//         p.x = Screen.width;
//         rt.anchoredPosition = p;
//         r.container.GetComponent<RectTransform>().anchoredPositionTransition_x(0, 3, LeanEase.BounceOut);
//     }
}
}