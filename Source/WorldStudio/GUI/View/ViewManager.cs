using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
public class ViewManager : ViewManagerBase
{
    [SerializeField] private Image popupBlocker;

    override internal void Initialize()
    {
        base.Initialize();

        var r = references as ViewReferences;
        r.main.allGuiCanvas = r.main.allGUI.GetComponent<Canvas>();
        r.main.allGuiCanvasGroup = r.main.allGUI.GetComponent<CanvasGroup>();
        r.main.allGUiCanvasScaler = r.main.allGUI.GetComponent<CanvasScaler>();

        AddView(new TitleView());
        AddView(new ConfirmPopupView());
        var main = new MainView();
        AddView(main);
        main.AddView(new RoomNewView());
        main.AddView(new ProjectNewView());
        main.AddView(new ProjectEditView());
        main.AddView(new RoomLoadSaveView());
        main.AddView(new RoomSettingsView());
        var edit = new EditView();
        main.AddView(edit);
        edit.AddView(new AddPropView());
        edit.AddView(new AddSplineView());
        edit.AddView(new AddStickerView());
        edit.AddView(new DoodleStudioView());
        edit.AddView(new ToolSelectView());
        edit.AddView(new ToolEraseView());
        edit.AddView(new ToolBuildingView());
        edit.AddView(new ToolDialogView());
        edit.AddView(new BurgerPopupView());
        AddView(new ToolCameraView());

        CloseAll();

        GetView<EditView>().OpenTool(EditView.Tool.Select);

    }


    override internal void OnViewOpened(ViewBase view)
    {
        if (view.canBeClosed && popupBlocker)
            popupBlocker.enabled = true;
    }
    override internal void OnViewClosed(ViewBase view)
    {
        if (popupBlocker)
            popupBlocker.enabled = false;
    }

    internal void OnAnimationSaved(string animGUID, bool success)
    {
        OpenView<EditView>();
        // GetView<EditView>().OpenEditorForAnimation(animGUID);
        if (!success)
        {
            Debug.Log("hi");
            GetView<ConfirmPopupView>().ShowConfirm(Strings.CONFIRM_ERROR, Strings.CONFIRM_OK);
            // GetView<EditView>().ShowAnimationPalette();
        } else {
            GetView<EditView>().OnDoodleViewClosed(animGUID);
        }
    }

}
}