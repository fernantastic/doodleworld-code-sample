using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.DoodleStudio
{
public class Tool
{
    internal virtual void Apply(DrawViewState settings, Keyframe keyframe) { }
}
}