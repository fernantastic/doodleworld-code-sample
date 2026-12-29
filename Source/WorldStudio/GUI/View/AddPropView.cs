using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class AddPropView : View
{
    System.Action<string> onConfirmPortalRoom;

    override internal void AssignListeners()
    {
        var r = references.addProp;

        new UIButton(r.portalAdd.closeButton,
            () => {
                // clear callback
                onConfirmPortalRoom?.Invoke(null);
                onConfirmPortalRoom = null;
                r.portalAdd.popup.SetActive(false);
            }
        );
        // TODO: rooms list has selection
        // new UIButton(r.portalAdd.confirmButton,
        //     () => {
        //         r.portalAdd.popup.SetActive(false);
        //         onConfirmPortalRoom?.Invoke(r.portalAdd.roomsList.Selection);
        //         // clear callback
        //         onConfirmPortalRoom = null;
        //     }
        // );
        r.portalAdd.roomsList.OnRoomButtonClicked += (room) => {
            if (!r.portalAdd.popup.activeSelf)
                return;
            if (onConfirmPortalRoom == null)
                return;
            
            onConfirmPortalRoom.Invoke(room);
            onConfirmPortalRoom = null;
            r.portalAdd.popup.SetActive(false);
            r.portalAdd.roomsList.OnHide();
        };
    }

    override internal void OnOpen()
    {
        var r = references.addProp;
        r.container.SetActive(true);
        r.editor.gameObject.SetActive(true);
        r.editor.Show();

        // Set filter
        r.portalAdd.popup.SetActive(false);
    }

    override internal void OnClose()
    {
        var r = references.addProp;
        r.container.SetActive(false);
        r.editor.Hide();
        r.editor.gameObject.SetActive(false);
        r.portalAdd.popup.SetActive(false);
    }

    internal void RequestPortalRoom(System.Action<string> onComplete)
    {
        var r = references.addProp;
        r.portalAdd.popup.SetActive(true);
        r.portalAdd.roomsList.OnShow();
        onConfirmPortalRoom += onComplete;
    }
}
}