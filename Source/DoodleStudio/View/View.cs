using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class View : ViewBase
{
    internal ViewManager manager { get { return GetManager<ViewManager>(); }}
    internal ViewReferences references { get { return (ViewReferences)manager.references; }}
}
}