using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
// Tags an object as an object that can be placed
[ExecuteAlways()]
public class SelectableTag : MonoBehaviour
{
    [SerializeField] internal string guid;

    MaterialPropertyBlock mpr;
    Bounds bounds;
    internal Bounds Bounds { get { 
        return bounds;
    }}

    bool isPrefab()
    {
        #if UNITY_EDITOR
        return !string.IsNullOrEmpty(UnityEditor.AssetDatabase.GetAssetPath(gameObject));
        #else
        return false;
        #endif
    }

    void OnEnable()
    {
        SetSelected(false);
        RefreshBounds();
    }

    internal void SetSelected(bool selected)
    {
        if (mpr == null)
            mpr = new MaterialPropertyBlock();
        
        if (TryGetComponent<Renderer>(out var r))
        {
            r.GetPropertyBlock(mpr);
            mpr.SetFloat("_Selected", selected ? 1 : 0);
            r.SetPropertyBlock(mpr);
        }

        foreach(var sr in GetComponentsInChildren<Renderer>())
        {
            sr.GetPropertyBlock(mpr);
            mpr.SetFloat("_Selected", selected ? 1 : 0);
            sr.SetPropertyBlock(mpr);
        }

    }

    internal virtual void RefreshBounds()
    {
        bounds = new Bounds(transform.position, Vector3.zero);
        if (TryGetComponent<Renderer>(out var r))
            bounds.Encapsulate(r.bounds);
        foreach(var cr in GetComponentsInChildren<Renderer>())
        {
            bounds.Encapsulate(cr.bounds);
        }
    }
}
}