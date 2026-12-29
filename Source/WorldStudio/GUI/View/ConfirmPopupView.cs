using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class ConfirmPopupView : View
{
    System.Action OnConfirm;
    System.Action OnCancel;
    static ConfirmPopupView Instance { get { return WorldStudio.WorldStudioMain.instance?.viewManager.GetView<ConfirmPopupView>(); } }

    override internal bool closesAllOthers { get { return false; }}

    override internal void AssignListeners()
    {
        var r = references.confirmPopup;

        new UIButton(
            root: r.button1, 
            onClicked: () => { OnConfirm?.Invoke(); Close(); }
        );
        new UIButton(
            root: r.button2, 
            onClicked: () => { OnCancel?.Invoke(); Close(); }
        );

        // r.popup.SetActive(false);
    }

    override internal void OnClose()
    {
        var r = references.confirmPopup;
        r.popup.SetActive(false);

        OnConfirm = null;
        OnCancel = null;
    }
    internal void ShowConfirm(string title, string confirm, System.Action onConfirm = null)
    {
        var r = references.confirmPopup;

        r.text.text = title;
        r.button1Text.text = confirm;
        r.button1.SetActive(true);
        r.button2.SetActive(false);
        r.popup.SetActive(true);

        OnConfirm = onConfirm;

        manager.OpenView<ConfirmPopupView>();
    }
    internal void ShowConfirmOrCancel(string title, string confirm, string cancel, System.Action onConfirm, System.Action onCancel = null)
    {
        var r = references.confirmPopup;

        r.text.text = title;
        r.button1Text.text = confirm;
        r.button2Text.text = cancel;
        r.button1.SetActive(true);
        r.button2.SetActive(true);
        r.popup.SetActive(true);

        OnConfirm = onConfirm;
        OnCancel = onCancel;
        
        manager.OpenView<ConfirmPopupView>();
    }
}
}