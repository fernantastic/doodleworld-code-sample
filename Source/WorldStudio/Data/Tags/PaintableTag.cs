using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace DoodleStudioWorld.WorldStudio
{
// Tags an object as an object that can be painted
[ExecuteAlways()]
public class PaintableTag : MonoBehaviour
{
    #region Unity Editor
    [SerializeField] internal string guid;
    public bool ignoreMaterial = false;
    #endregion

    SimpleDoodlePlayer _player;
    SimpleDoodlePlayer Player { get { 
        if (!TryGetComponent<SimpleDoodlePlayer>(out _player))
            _player = gameObject.AddComponent<SimpleDoodlePlayer>();
        return _player; 
    } }

    string lastPaintGUID;
    float lastTextureSize;
    internal string LoadedGUID { get { return lastPaintGUID; }}
    internal float LoadedTextureSize { get { return lastTextureSize; }}

    void OnEnable()
    {
        if (string.IsNullOrEmpty(guid))
            guid = System.Guid.NewGuid().ToString();
        
        if (Application.isPlaying)
            ClearPreview();
    }

    internal string GetParentPropGUID()
    {
        PropTag prop = GetComponentInParent<PropTag>();
        if (prop)
            return prop.guid;
        return "";
    }

    internal void SetPaint(string animGUID, float tiledTextureSize, Material material = null)
    {
        Player.enabled = !string.IsNullOrEmpty(animGUID);
        Player.SetAnimation(animGUID);
        Player.SetTextureSize(tiledTextureSize);
        if (!ignoreMaterial && material)
            Player.SetMaterial(material);
        lastPaintGUID = animGUID;
        lastTextureSize = tiledTextureSize;
    }

    internal void PreviewAnimation(string previewGuid, float tiledTextureSize)
    {
        Player.enabled = !string.IsNullOrEmpty(previewGuid);
        Player.SetAnimation(previewGuid);
        Player.SetTextureSize(tiledTextureSize);
    }
    internal void ClearPreview()
    {
        Player.SetAnimation(lastPaintGUID);
        Player.SetTextureSize(lastTextureSize);
    }

    internal void Clear()
    {
        Player.Clear();
        Player.enabled = false;
    }
}
}