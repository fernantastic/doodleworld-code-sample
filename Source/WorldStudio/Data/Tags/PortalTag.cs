using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
// Tags an object as an object that can be placed
[ExecuteAlways()]
public class PortalTag : SelectableTag
{
    void OnEnable()
    {
        if (string.IsNullOrEmpty(guid))
            guid = System.Guid.NewGuid().ToString();
        
        if (Application.isPlaying && !isPrefab())
        {
            WorldStudioMain.OnPlayModeChanged += Show;
            Room.OnLoaded += (room) => Show(WorldStudioMain.instance.PlayMode);
            Show(WorldStudioMain.instance.PlayMode);
        }
    }

    void OnDisable()
    {
        if (Application.isPlaying && !isPrefab())
        {
            WorldStudioMain.OnPlayModeChanged -= Show;
            Room.OnLoaded -= (room) => Show(WorldStudioMain.instance.PlayMode);
        }
    }

    void Show(WorldStudioMain.RuntimeMode mode)
    {
        GetComponentInChildren<Renderer>().enabled = mode == WorldStudioMain.RuntimeMode.Edit;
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