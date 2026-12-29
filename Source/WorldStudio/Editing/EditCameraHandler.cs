using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Lean;
using Lean.Touch;

namespace DoodleStudioWorld.WorldStudio
{
public class EditCameraHandler : MonoBehaviour
{

    void Update()
    {
        // if (fingers.Count > 1)
        // {
        //     var degrees = LeanGesture.GetTwistDegrees(fingers);
        // }

        // if (fingers.Count > 1)
        // {
        //     // Get twist
        //     var degrees = 0.0f;

        //     if (fingers.Count > 1)
        //     {
        //         degrees = LeanGesture.GetTwistDegrees(fingers);
        //     }
        //     else if (oneFinger != OneFingerType.None)
        //     {
        //         var firstFinger    = fingers[0];
        //         var referencePoint = oneFinger == OneFingerType.FingerStart ? firstFinger.StartScreenPosition : new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        //         degrees += firstFinger.GetDeltaDegrees(referencePoint, referencePoint);
        //     }

        //     // Ignore?
        //     if (ignoreIfStatic == true && degrees == 0.0f)
        //     {
        //         return;
        //     }

        //     // Call events
        //     if (onTwistDegrees != null)
        //     {
        //         onTwistDegrees.Invoke(degrees);
        //     }
        // }
    }


}
}