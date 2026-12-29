using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class ProjectEditView : View
{
    public System.Action OnPressBack;

    override internal void AssignListeners()
    {
        var r = references.projectEdit;

        if (r.roomsList)
            r.roomsList.OnRoomButtonClicked += (guid) => {
                
                // for transition to close
                System.Action onLoaded = () => {
                };
                
                WorldStudioMain.instance.DoTransition(
                    OnMiddle: () => {
                        WorldStudioMain.instance.OpenEditMode();
                        RoomLoader.Instance.LoadRoom(guid, clone: true, onComplete: onLoaded);

                        CloseTemp();
                    },
                    TriggerEndAction: onLoaded
                );
                TransitionTo(() => LoadRoom(guid));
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

        var addRoomButton = new UIButton( 
            root: r.addRoomButton,
            onClicked: () => TransitionTo(() => {
                Close();
                manager.GetView<RoomNewView>().OpenFromView(this);
            })
        );

        var play = new UIButton(
            root: r.playButton,
            onClicked: () => {
                if (
                    ProjectFactory.CurrentEditable.Project.rooms.Count > 0 && 
                    !string.IsNullOrEmpty(ProjectFactory.CurrentEditable.Project.descriptor.startingRoom)
                )
                {
                    TransitionTo(() => {
                        Close();
                        WorldStudioMain.instance.OpenPlayMode(ProjectFactory.CurrentEditable.GUID);
                    });
                } else {
                    manager.GetView<ConfirmPopupView>().ShowConfirm(title: "Add a room to your project first", "Cool");
                }
            }
        );

        System.Action onDel = () => {
            FileIO.DeleteExistingAsset(FileIO.AssetType.Project, ProjectFactory.CurrentEditable.GUID);
            ProjectFactory.Refresh();
            TransitionTo(() => {
                Close();
                manager.GetView<ProjectNewView>().Open();
            });
        };
        var del = new UIButton(
            root: r.deleteButton,
            onClicked: () => {
                manager.GetView<ConfirmPopupView>().ShowConfirmOrCancel(
                    title: "Are you sure you want to delete this project?",
                    confirm: "Very sure", cancel: "Cancel",
                    onConfirm: onDel
                    // onConfirm: () => {
                    //     Debug.Log("Hi");
                    //     manager.GetView<ConfirmPopupView>().ShowConfirmOrCancel(
                    //         title: "Are you VERY sure?",
                    //         confirm: "Extremely sure", cancel: "Cancel",
                    //         onConfirm: () =>{
                    //             Debug.Log("Hi");
                                
                    //         }
                    //     );
                    // }
                );
        });
    }

    override internal void OnOpen()
    {
        var r = references.projectEdit;
        r.container.SetActive(true);

        if (string.IsNullOrEmpty(ProjectFactory.CurrentEditable.Project.GUID))
        {
            Debug.LogWarning("ProjectEditView: Project GUID is null");
        }

        r.projectName.text = ProjectFactory.CurrentEditable.Project.descriptor.name;

        if (ProjectFactory.TryGet(ProjectFactory.CurrentEditable.Project.GUID, out var fileAsset))
        {
            r.thumbnail.texture = fileAsset.Thumbnail;
        } else {
            Debug.LogWarning("ProjectEditView: Project not found");
        }

        if (r.roomsList) {
            r.roomsList.SetFilterProject(ProjectFactory.CurrentEditable.Project.GUID);
            r.roomsList.OnShow();
        }
    }

    override internal void OnClose()
    {
        var r = references.projectEdit;
        r.container.SetActive(false);
        if (r.roomsList) r.roomsList.OnHide();
    }

    void CloseTemp()
    {
        Close();
        OnPressBack = null;
    }

    void LoadRoom(string guid, System.Action onComplete = null)
    {
        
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