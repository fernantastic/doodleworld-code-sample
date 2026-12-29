using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
// Tags an object as an object that can be placed
[ExecuteAlways()]
public class PropTag : SelectableTag
{
    // [SerializeField] internal string guid;
    [SerializeField] internal PaintableTag[] paintables;

    void OnEnable()
    {
        if (string.IsNullOrEmpty(guid))
            guid = System.Guid.NewGuid().ToString();
        
        paintables = GetComponentsInChildren<PaintableTag>();
        RefreshBounds();
    }

    internal bool TryFindPaintable(string paintableGUID, out PaintableTag paintable)
    {
        paintable = paintables.Where(p => p.guid == paintableGUID).First();
        return paintable != null;
    }

    bool isPrefab()
    {
        #if UNITY_EDITOR
        return !string.IsNullOrEmpty(UnityEditor.AssetDatabase.GetAssetPath(gameObject));
        #else
        return false;
        #endif
    }

}
}