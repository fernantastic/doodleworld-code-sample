using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
[ExecuteAlways()]
public class ScriptTag : SelectableTag
{
    // [SerializeField] internal string guid;
    [SerializeField] internal string scriptGUID;
    [SerializeField] internal ScriptingFactory.Script script;
    [SerializeField] internal ScriptingFactory.Script.ScriptType _debug_scriptType;

    [SerializeField] internal GameObject editor;
    [SerializeField] internal GameObject icon;

    [SerializeField] internal GameObject iconScript;
    [SerializeField] internal GameObject iconDialog;
    [SerializeField] internal GameObject iconPortal;

    [SerializeField] internal DoodleStudioWorld.SimpleDoodlePlayer playerBubble;
    [SerializeField] internal DoodleStudioWorld.SimpleDoodlePlayer playerContent;

    void OnEnable()
    {
        if (string.IsNullOrEmpty(guid))
            guid = System.Guid.NewGuid().ToString();
        
        if (Application.isPlaying && !isPrefab())
        {
            WorldStudioMain.OnPlayModeChanged += Show;
            HideBubble();
            Show(WorldStudioMain.instance.PlayMode);
        }
    }

    void OnDisable()
    {
        if (Application.isPlaying && !isPrefab())
        {
            WorldStudioMain.OnPlayModeChanged -= Show;
        }
    }

    internal void Show(WorldStudioMain.RuntimeMode mode)
    {
        editor.SetActive(mode == WorldStudioMain.RuntimeMode.Edit);
        icon.SetActive(true);

        playerBubble.enabled = false;
        playerContent.enabled = false;
    }
    internal void SetType(ScriptingFactory.Script.ScriptType type)
    {
        _debug_scriptType = type;
        iconScript.SetActive(type == ScriptingFactory.Script.ScriptType.Script);
        iconDialog.SetActive(type == ScriptingFactory.Script.ScriptType.Dialog);
        iconPortal.SetActive(false);
        // iconPortal.SetActive(type == ScriptingFactory.Script.ScriptType.Portal);
    }
    internal void ShowBubble(string bubbleAnimGUID, string contentAnimGUID)
    {
        // Debug.Log("Showing script bubble " + bubbleAnimGUID + " " + contentAnimGUID);
        playerBubble.enabled = true;
        playerContent.enabled = !string.IsNullOrEmpty(contentAnimGUID);
        playerBubble.SetAnimation(bubbleAnimGUID);
        if (!string.IsNullOrEmpty(contentAnimGUID))
            playerContent.SetAnimation(contentAnimGUID);
        icon.SetActive(false);
        editor.SetActive(false);
    }
    internal void HideBubble()
    {
        // Debug.Log("Hiding script bubble");
        playerBubble.enabled = false;
        playerContent.enabled = false;
        icon.SetActive(true);
        editor.SetActive(WorldStudioMain.instance.PlayMode == WorldStudioMain.RuntimeMode.Edit);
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