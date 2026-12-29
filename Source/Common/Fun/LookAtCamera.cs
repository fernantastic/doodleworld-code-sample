using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DoodleStudioWorld.DoodleStudio;
using DoodleStudioWorld.WorldStudio;
using System.Linq;

namespace DoodleStudioWorld
{
public class LookAtCamera : MonoBehaviour
{
    public bool includeZ = true;
    void Update()
    {
        var cam = WorldStudio.WorldStudioMain.instance.camera;
        var fwd = -cam.transform.forward;
        if (includeZ)
        {
            transform.forward = fwd;
            transform.Rotate(0, 180, 0, Space.Self);
        }
        else
        {
            transform.forward = -new Vector3(cam.transform.forward.x, 0, cam.transform.forward.z).normalized;
            // transform.forward = fwd;
            transform.Rotate(0, 180, 0, Space.Self);
        }
    }
}
}