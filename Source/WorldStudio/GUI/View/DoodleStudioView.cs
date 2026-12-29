using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class DoodleStudioView : View
{
    override internal void AssignListeners()
    {
        var r = references.doodlestudio;
        
        

    }

    override internal void OnOpen()
    {
        var r = references.doodlestudio;
        r.editor.gameObject.SetActive(true);
        r.editor.Show();
        references.main.editModeGUI.SetActive(false);
    }

    override internal void OnClose()
    {
        var r = references.doodlestudio;
        r.editor.Hide();
        r.editor.gameObject.SetActive(false);
        references.main.editModeGUI.SetActive(true);
        // wManager.GetView<WorldStudio.EditView>().SetAddState(WorldStudio.EditView.AddCycleState.Adding);
        // manager.GetView<WorldStudio.EditView>().OpenLastTool();
    }
}
}