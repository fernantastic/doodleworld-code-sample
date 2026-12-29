using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class ToolEraseView : View
{
    override internal bool closesAllOthers { get { return false; }}

    override internal void AssignListeners()
    {
        var r = references.toolErase;

    }

    override internal void OnOpen()
    {
        var r = references.toolErase;
        r.editor.gameObject.SetActive(true);
        r.editor.Show();
    }

    override internal void OnClose()
    {
        var r = references.toolErase;
        r.editor.Hide();
        r.editor.gameObject.SetActive(false);
    }
}
}