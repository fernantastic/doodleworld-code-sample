using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class BurgerPopupView : View
{

    override internal void AssignListeners()
    {
        var r = references.burger;

        var close = new UIButton( 
            root: r.closeButton,
            tooltipLabel: "Close",
            onClicked: CloseTemp
        );
        r.closeArea.GetComponent<Button>().onClick.AddListener(CloseTemp);

        System.Action Save = () => {
            RoomLoader.Instance.SaveRoom(onComplete: (success) => {
                if(success)
                    manager.GetView<ConfirmPopupView>().ShowConfirm(Strings.CONFIRM_SAVED, Strings.CONFIRM_OK);
                else
                    manager.GetView<ConfirmPopupView>().ShowConfirm(Strings.CONFIRM_ERROR, Strings.CONFIRM_OK);
            });
            CloseTemp();
        };

        var saveBut = new UIButton( 
            root: r.saveButton,
            tooltipLabel: "Save Room",
            onClicked: () => {
                bool unsaved = true;
                if (unsaved)
                {
                    manager?.GetView<WorldStudio.ConfirmPopupView>().ShowConfirmOrCancel(
                        title: "Save your room?",
                        confirm: "Yes", cancel: "Cancel",
                        onConfirm: Save
                    );
                } else {
                    Save?.Invoke();
                }
            }
        );

        // r.fullscreen.SetActive(!Application.isMobilePlatform && !Application.isConsolePlatform);
        // new UIButton(
        //     root: r.fullscreen, 
        //     () => {
        //         if(Screen.fullScreen)
        //             Screen.fullScreen = false;
        //         else
        //             Screen.SetResolution(1280, 800, true);
        //     }
        // );

        System.Action Quit = () => {
            // Application.Quit();
            WorldStudioMain.instance.DoTransition(
                OnMiddle: () => {
                    Close();
                    manager.CloseView<MainView>();
                    manager.OpenView<ProjectEditView>();
                }
            );
        };
        new UIButton(
            root: r.quitButton,
            tooltipLabel: "Quit Editing",
            onClicked: () => {
                
                bool unsaved = true;

                if (unsaved)
                {
                    manager?.GetView<WorldStudio.ConfirmPopupView>().ShowConfirmOrCancel(
                            title: "Quit editing? Unsaved changes will be lost forever",
                            confirm: "Very sure", cancel: "Cancel",
                            onConfirm: Quit
                        );
                } else {
                    Quit?.Invoke();
                }
            }
        );
    }

    override internal void OnOpen()
    {
        var r = references.burger;
        r.container.SetActive(true);
    }

    override internal void OnClose()
    {
        var r = references.burger;
        r.container.SetActive(false);
    }

    void CloseTemp()
    {
        Close();
        manager.OpenView<EditView>();
    }
    
}
}