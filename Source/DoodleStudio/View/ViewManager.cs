using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

namespace DoodleStudioWorld.DoodleStudio
{
public class ViewManager : ViewManagerBase
{
    [SerializeField] private Image popupBlocker;

    override internal void Initialize()
    {
        base.Initialize();

        var canvas = ((ViewReferences)references).canvas;
        var canvasWasActive = canvas.activeSelf;
        canvas.SetActive(true);

        AddView(new DrawView());
        AddView(new NewView());
        AddView(new LoadView());
        AddView(new PreferencesView());
        AddView(new AnimSettingsView());
        AddView(new DebugMassAnimSettingsEditView());
        
        canvas.SetActive(canvasWasActive);
    }


    override internal void OnViewOpened(ViewBase view)
    {
        ((ViewReferences)references).canvas.SetActive(true);

        if (view.GetType() != typeof(DrawView))
            popupBlocker.enabled = true;
    }
    override internal void OnViewClosed(ViewBase view)
    {
        popupBlocker.enabled = false;
    }

}
}