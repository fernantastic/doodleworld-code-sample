using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Lean.Transition;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class RoomNewView : View
{
    public System.Action OnPressBack;

    override internal void AssignListeners()
    {
        var r = references.roomNew;

        if (r.templatesList)
            r.templatesList.OnRoomButtonClicked += (guid) => {
                TransitionTo(() => NewRoom(guid));
            };

        var back = new UIButton( 
            root: r.backButton,
            onClicked: () => TransitionTo(() => {
                Close();
                if (OnPressBack != null)
                    OnPressBack?.Invoke();
                else
                    manager.GetView<ProjectNewView>().Open();
                OnPressBack = null;
            })
        );

        var newBlankBut = new UIButton( 
            root: r.newBlank,
            onClicked: () => TransitionTo(() => 
                NewRoom(null)
            )
        );
        var newDefBut = new UIButton( 
            root: r.newGrass,
            onClicked: () => TransitionTo(() => 
                NewRoom(RoomFactory.ROOM_GRASSLAND_WORKSHOP)
            )
        );

    }

    override internal void OnOpen()
    {
        var r = references.roomNew;
        r.container.SetActive(true);
        if (r.templatesList) r.templatesList.OnShow();
    }

    override internal void OnClose()
    {
        var r = references.roomNew;
        r.container.SetActive(false);
        if (r.templatesList) r.templatesList.OnHide();
    }

    void CloseTemp()
    {
        Close();
        OnPressBack = null;
    }

    void NewRoom(string templateGUID)
    {
        WorldStudioMain.instance.OpenEditMode();
        RoomLoader.Instance.LoadRoom(templateGUID, clone: true);
        CloseTemp();
    }

    internal void OpenFromView(View view)
    {
        OnPressBack = () => {
            view.Open();
        };
        Open();
    }

    
}
}