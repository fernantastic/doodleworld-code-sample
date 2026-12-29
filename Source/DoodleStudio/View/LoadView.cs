using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class LoadView : View
{
    override internal void AssignListeners()
    {
        var r = references.load;

        var close = new UIButton( root: r.closeButton,
            onClicked: () => { Close(); }
        );

        foreach(var l in r.container.GetComponentsInChildren<AnimationsList>())
        {
            l.OnAnimationSelected += (guid) => {
                Close();
                var drawView = manager.GetView<DrawView>();
                drawView.Open();
                drawView.LoadFile(guid);
            };
        }
    }

    override internal void OnOpen()
    {
        references.load.container.SetActive(true);

        foreach(var l in references.load.container.GetComponentsInChildren<AnimationsList>())
        {
            l.OnShow();
        }
    }

    override internal void OnClose()
    {
        references.load.container.SetActive(false);

        foreach(var l in references.load.container.GetComponentsInChildren<AnimationsList>())
        {
            l.OnHide();
        }
    }
}
}