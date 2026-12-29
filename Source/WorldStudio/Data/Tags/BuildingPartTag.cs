using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
// Tags an object as an object that can be placed
[ExecuteAlways()]
public class BuildingPartTag : SelectableTag
{
    // [SerializeField] internal string guid;
    [SerializeField] internal string buildingGUID;

    void OnEnable()
    {
        if (string.IsNullOrEmpty(guid))
            guid = System.Guid.NewGuid().ToString();
    }

    internal bool TryGetParentGUID(out string guid)
    {
        guid = null;
        BuildingTag parent = GetComponentInParent<BuildingTag>();
        if (parent)
            guid = parent.guid;
        return parent;
    }
}
}