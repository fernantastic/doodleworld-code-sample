using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class NewView : View
{
    UIButton closeButton;

    override internal void AssignListeners()
    {
        var r = references.newDialog;

        var close = new UIButton( root: r.closeButton,
            onClicked: () => { 
                Close();
                var wManager = WorldStudio.WorldStudioMain.instance?.viewManager;
                if (wManager)
                {
                    wManager.CloseView<WorldStudio.DoodleStudioView>(); 
                    // wManager.GetView<WorldStudio.EditView>().SetAddState(WorldStudio.EditView.AddCycleState.Adding);
                    wManager.GetView<WorldStudio.EditView>().OnDoodleViewClosed();
                }
            }
        );

        var newSquare = new UIButton( root: r.newSquare,
            onClicked: () => {
                Close();
                var drawView = manager.GetView<DrawView>();
                drawView.Open();
                drawView.NewFile(Template.GetTemplate(Template.TemplateType.Square));
            }
        );

        var newCharacter = new UIButton( root: r.newCharacter,
            onClicked: () => {
                Close();
                var drawView = manager.GetView<DrawView>();
                drawView.Open();
                drawView.NewFile(Template.GetTemplate(Template.TemplateType.Character));
            }
        );

        var newLandscape = new UIButton( root: r.newLandscape,
            onClicked: () => {
                Close();
                var drawView = manager.GetView<DrawView>();
                drawView.Open();
                drawView.NewFile(Template.GetTemplate(Template.TemplateType.Landscape));
            }
        );

        var newCard = new UIButton( root: r.newCard,
            onClicked: () => {
                Close();
                var drawView = manager.GetView<DrawView>();
                drawView.Open();
                drawView.NewFile(Template.GetTemplate(Template.TemplateType.Card));
            }
        );

        var newGUI = new UIButton( root: r.newGUI,
            onClicked: () => {
                Close();
                var drawView = manager.GetView<DrawView>();
                drawView.Open();
                drawView.NewFile(Template.GetTemplate(Template.TemplateType.NineSlice));
            }
        );

    }

    override internal void OnOpen()
    {
        references.newDialog.container.SetActive(true);
    }

    override internal void OnClose()
    {
        references.newDialog.container.SetActive(false);
    }
}
}