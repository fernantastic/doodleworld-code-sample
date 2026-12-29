using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
// Tags an object as an object that can be placed
[ExecuteAlways()]
public class SplineTag : SelectableTag
{
    [SerializeField] internal SplineFactory.RuntimeAnimationBrush runtimeBrush;
}
}