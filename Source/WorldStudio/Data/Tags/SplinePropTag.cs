using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
// Tags an object as an object that can be placed
[ExecuteAlways()]
public class SplinePropTag : SelectableTag
{
    // [SerializeField] internal string guid;

    internal bool TryGetParentGUID(out string guid)
    {
        guid = null;
        SplineTag spline = GetComponentInParent<SplineTag>();
        if (spline)
            guid = spline.guid;
        return spline;
    }

}
}