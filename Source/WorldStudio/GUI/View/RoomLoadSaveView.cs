using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class RoomLoadSaveView : View
{

    override internal void AssignListeners()
    {
        var r = references.roomLoadSave;

        r.popup.GetComponentInChildren<RoomsList>().OnRoomButtonClicked += (guid) => {
            RoomLoader.Instance.LoadRoom(guid);
            CloseTemp();
        };

        var close = new UIButton( 
            root: r.closeButton,
            onClicked: CloseTemp
        );

        var newBut = new UIButton( 
            root: r.newRoom,
            onClicked: () => {
                RoomLoader.Instance.NewRoom();
                CloseTemp();
            }
        );

        var saveBut = new UIButton( 
            root: r.saveRoom,
            onClicked: () => {
                RoomLoader.Instance.SaveRoom(onComplete: (success) => {
                    if(success)
                        manager.GetView<ConfirmPopupView>().ShowConfirm(Strings.CONFIRM_SAVED, Strings.CONFIRM_OK);
                    else
                        manager.GetView<ConfirmPopupView>().ShowConfirm(Strings.CONFIRM_ERROR, Strings.CONFIRM_OK);
                });
                CloseTemp();
            }
        );

        var shareBut = new UIButton(
            root: r.share,
            onClicked: () => {
                FileIO
                .ShareAsset(
                    FileIO.AssetType.Room, 
                    guid: RoomFactory.CurrentEditable.Room.GUID,
                    onComplete: (success, msg) => {
                        if(success)
                            Debug.Log("Shared room");
                        else
                            manager.GetView<ConfirmPopupView>().ShowConfirm(msg, Strings.CONFIRM_OK);
                    }
                );
            }
        );
        var shareFBXBut = new UIButton(
            root: r.exportFBX,
            onClicked: () => {
                FileIO
                .ShareAsset(
                    FileIO.AssetType.RoomAsFBX, 
                    guid: RoomFactory.CurrentEditable.Room.GUID,
                    onComplete: (success, msg) => {
                        if(!success)
                        //     Debug.Log("Shared room");
                        // else
                            manager.GetView<ConfirmPopupView>().ShowConfirm(msg, Strings.CONFIRM_OK);
                    }
                );
            }
        );
        shareFBXBut.Button.interactable = false;

        var openBut = new UIButton(
            root: r.open,
            onClicked: () => {
                FileIO.OpenFilePicker(FileIO.AssetType.Room, 
                    (path) => {
                        if (string.IsNullOrEmpty(path))
                        {
                            // cancelled op
                            return;
                        }
                        Debug.Log("Attempting to import room from " + path);
                        FileIO.ImportAssetAndLoad(FileIO.AssetType.Room, path,
                            onComplete: (success, msg) => {
                                if(success)
                                    CloseTemp();
                                else
                                    manager.GetView<ConfirmPopupView>().ShowConfirm(msg, Strings.CONFIRM_OK);
                            }
                        );
                    }
                );
            }
        );

        var newDefBut = new UIButton( 
            root: r.newFromTemplate,
            onClicked: () => {
                RoomLoader.Instance.NewDefault();
                CloseTemp();
            }
        );

        new UIButton(
            root: r.updatePlayerPos,
            () => RoomLoader.Instance.SetPlayerPosition()
        );
        var sunlight = new UIToggle(
            root: r.sunlight,
            onToggled: (on) => {
                RoomFactory.CurrentEditable.Room.descriptor.sunlightDisabled = !on;
                RoomLoader.Instance.SetSunlight(on);
                Tooltip.Show(on ? "Sunlight On" : "Sunlight Off");
            }
        );
        Room.OnLoaded += (room) => {
            sunlight.SetOn(!room.descriptor.sunlightDisabled);
        };

        r.fullscreen.SetActive(!Application.isMobilePlatform && !Application.isConsolePlatform);
        new UIButton(
            root: r.fullscreen, 
            () => {
                if(Screen.fullScreen)
                    Screen.fullScreen = false;
                else
                    Screen.SetResolution(1280, 800, true);
            }
        );

        new UIButton(
            root: r.quitButton,
            () => {
                // Application.Quit();
                WorldStudioMain.instance.DoTransition(
                OnMiddle: () => {
                        Close();
                        manager.CloseView<MainView>();
                        manager.OpenView<ProjectEditView>();
                    }
                );
            }
        );
    }

    override internal void OnOpen()
    {
        var r = references.roomLoadSave;

        r.popup.SetActive(true);
        
        r.popup.GetComponentInChildren<RoomsList>().OnShow();

        r.share.GetComponentInChildren<Button>().interactable = RoomFactory.HasAsset(RoomFactory.CurrentEditable.Room.GUID);
    }

    override internal void OnClose()
    {
        var r = references.roomLoadSave;
        r.popup.SetActive(false);
        r.popup.GetComponentInChildren<RoomsList>().OnHide();
    }

    void CloseTemp()
    {
        Close();
        manager.OpenView<EditView>();
    }

    
}
}