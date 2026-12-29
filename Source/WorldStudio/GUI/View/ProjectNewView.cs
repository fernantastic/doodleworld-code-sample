using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class ProjectNewView : View
{
    public System.Action OnPressBack;

    override internal void AssignListeners()
    {
        var r = references.projects;

        if (r.list)
            r.list.OnProjectButtonClicked += (guid) => {
                TransitionTo(() => LoadProject(guid));
            };

        var back = new UIButton( 
            root: r.backButton,
            onClicked: () => TransitionTo(() => {
                Close();
                if (OnPressBack != null)
                    OnPressBack?.Invoke();
                else
                    manager.GetView<TitleView>().Open();
                OnPressBack = null;
            })
        );

        var newBlankBut = new UIButton( 
            root: r.newBlank,
            onClicked: () => TransitionTo(() => 
                NewProject(null)
            )
        );

    }

    override internal void OnOpen()
    {
        var r = references.projects;
        r.container.SetActive(true);
        if (r.list) r.list.OnShow();
    }

    override internal void OnClose()
    {
        var r = references.projects;
        r.container.SetActive(false);
        if (r.list) r.list.OnHide();
    }

    void CloseTemp()
    {
        Close();
        OnPressBack = null;
    }

    void NewProject(string templateGUID)
    {
        ProjectFactory.Load(templateGUID, clone: true, onFinishLoading: () => {
            
            WorldStudioMain.instance.OpenEditMode();
            // manager.GetView<RoomNewView>().OpenFromView(this);
            manager.GetView<ProjectEditView>().OpenFromView(this);
            CloseTemp();
        });

    }
    void LoadProject(string guid)
    {
        ProjectFactory.Load(guid, clone: false, onFinishLoading: () => {
            Debug.Log("Project loaded " + ProjectFactory.CurrentEditable.Project.GUID);
            manager.GetView<ProjectEditView>().OpenFromView(this);
            CloseTemp();

        });   
        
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