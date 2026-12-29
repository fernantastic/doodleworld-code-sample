using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class PreferencesView : View
{
    override internal void AssignListeners()
    {
        var r = references.preferences;

        var close = new UIButton( root: r.closeButton,
            onClicked: () => { Close(); }
        );

        var reset = new UIButton( root: r.resetButton,
            onClicked: () => {
                // Reset
        });
        
    }

    override internal void OnOpen()
    {
        references.preferences.container.SetActive(true);

    }

    override internal void OnClose()
    {
        references.preferences.container.SetActive(false);
    }

}
}