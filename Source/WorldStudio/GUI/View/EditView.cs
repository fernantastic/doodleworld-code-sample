using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Lean.Transition;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class EditView : View
{
    System.Action<Tool> onToolChanged;

    internal enum Tool
    {
        None,
        Select, Pan,
        Eraser, Brush, 
        Place, Sticker, 
        Paint,
        Buildings, Props,
        Doodle,
        Dialog
    }
    Tool lastTool;
    Tool openTool;

    internal Tool CurrentTool { get { return openTool; } }

    Placement.Size _placingSize;
    internal Placement.Size placingSize { get {
        return _placingSize;
        // if (Animation != null)
            // return Animation.settings.placement.size;
    } set {
        _placingSize = value;
    }}

    string lastSelectedGUIDStickers;
    string lastSelectedGUIDPaint;
    internal string BrushGUID { get { 
        if (openTool == Tool.Paint)
            return lastSelectedGUIDPaint;
        return lastSelectedGUIDStickers;
    }}

    override internal void AssignListeners()
    {
        var r = references.edit;

        var undo = new UIButton( 
            root: r.undoButton,
            tooltipLabel: "Undo",
            onClicked: () => { Undo.World.PerformUndo(); }
        );
        var redo = new UIButton( 
            root: r.redoButton,
            tooltipLabel: "Redo",
            onClicked: () => { Undo.World.PerformRedo(); }
        );
        System.Action undoFunc = () => {
            undo.Button.interactable = Undo.World.HasUndo();
            redo.Button.interactable = Undo.World.HasRedo();
        };
        Undo.World.onUndoRedoStackChanged += undoFunc;
        undoFunc.Invoke();

        Room.OnLoaded += (room) => {
            Editing.Selection.Clear();
        };
        Room.OnModified += (room) => {
            if (Editing.Selection.HasSelection && !Editing.Selection.TryGetSelectedPlaceable(out var placeable))
                Editing.Selection.Clear();
        };
        
        
        var toolSelect = new UIButton(
            root: r.toolSelect, () => OpenTool(Tool.Select),
            tooltipLabel: "Tool: Select"
        );
        var toolPan = new UIButton(
            root: r.toolPan, () => OpenTool(Tool.Pan),
            tooltipLabel: "Tool: Pan"
        );
        var toolErase = new UIButton(
            root: r.toolErase, () => OpenTool(Tool.Eraser),
            tooltipLabel: "Tool: Erase"
        );
        r.toolErase.SetActive(false);
        
        var toolBrush = new UIButton(
            root: r.toolBrush, () => OpenTool(Tool.Brush),
            tooltipLabel: "Tool: Magic Brush"
        );
        var toolPlace = new UIButton(
            root: r.toolPlace, () => OpenTool(Tool.Place),
            tooltipLabel: "Tool: Add Standing"
        );
        var toolSticker = new UIButton(
            root: r.toolSticker, () => OpenTool(Tool.Sticker),
            tooltipLabel: "Tool: Add Sticker"
        );
        var toolPaint = new UIButton(
            root: r.toolPaint, () => OpenTool(Tool.Paint),
            tooltipLabel: "Tool: Paint"
        );

        var toolBuild = new UIButton(
            root: r.toolBuildings, () => OpenTool(Tool.Buildings),
            tooltipLabel: "Tool: Build"
        );
        var toolProps = new UIButton(
            root: r.toolProps, () => OpenTool(Tool.Props),
            tooltipLabel: "Tool: Props"
        );

        var toolDialog = new UIButton(
            root: r.toolDialog, () => OpenTool(Tool.Dialog),
            tooltipLabel: "Tool: Dialog"
        );
        r.toolDialog.SetActive(false);

        new UIButton(
            root: r.addDoodleStudio, () => {
                manager.GetView<MainView>().HideAnimationPalette();
                OpenTool(Tool.Doodle);
                var dm = DoodleStudio.DoodleStudioMain.instance.viewManager;
                var drawView = dm.GetView<DoodleStudio.DrawView>();
                switch(lastTool)
                {
                    // case EditView.Tool.Place:
                    //     drawView.NewFile(DoodleStudio.Template.GetTemplate(DoodleStudio.Template.TemplateType.StandingTool));
                    // break;
                    // case EditView.Tool.Sticker:
                    //     drawView.NewFile(DoodleStudio.Template.GetTemplate(DoodleStudio.Template.TemplateType.StickerTool));
                    // break;
                    // case EditView.Tool.Paint:
                    //     drawView.NewFile(DoodleStudio.Template.GetTemplate(DoodleStudio.Template.TemplateType.BucketTool));
                    // break;
                    default:
                        dm.OpenView<DoodleStudio.NewView>();
                    break;
                }
                if (!AnimationFactory.TryGet(drawView.CurrentAnimation.GUID, out var existingAsset))
                {
                    drawView.CurrentAnimation.settings.placement.placeMode = GetPlacementforTool(openTool);
                }

                onDoodleViewClosed += newAnimGUID => {
                    if (!string.IsNullOrEmpty(newAnimGUID))
                    {
                        manager.GetView<MainView>().HideAnimationPalette();
                        // references.edit.palette.Select(newAnimGUID);
                    }
                };
            },
            tooltipLabel: "New Doodle"
        );

        var editSelected = new UIButton(
            root: r.selected.editButton, () => {
                string path = r.palette.list.FirstSelected;
                if (!string.IsNullOrEmpty(path) && 
                    AnimationFactory.HasAsset(path))
                {
                    OpenTool(Tool.Doodle);
                    DoodleStudio.DoodleStudioMain.instance.viewManager.GetView<DoodleStudio.DrawView>().LoadFile(path);

                    onDoodleViewClosed += newAnimGUID => {
                        if (!string.IsNullOrEmpty(newAnimGUID))
                        {
                            manager.GetView<MainView>().HideAnimationPalette();
                            // references.edit.palette.list.Select(newAnimGUID);
                        }
                    };
                }
            },
            tooltipLabel: "Edit Drawing"
        );

        // Size
        System.Action<Placement.Size> SetBrushSize = (size) => {
            placingSize = size;
        };
        var sizeButs = new List<UIButton>();
        var c = r.sizeContainer;
        for(int i = 0; i < c.transform.childCount; i++)
        {
            var s = Placement.SIZE_GUI_ORDER[Mathf.Clamp(i, 0, Placement.SIZE_GUI_ORDER.Count - 1)];
            int index = i;
            var but = new UIButton(
                root: c.transform.GetChild(i).gameObject,
                tooltipLabel: "Size: " + s.ToString(),
                onClicked: () => {
                    SetBrushSize?.Invoke(s);
                }
            );
            sizeButs.Add(but);
        }
        SetBrushSize += (size) => {
            for (int i = 0; i < sizeButs.Count; i++)
            {
                sizeButs[i].SetOn(i == Placement.SIZE_GUI_ORDER.IndexOf(size));
            }
        };
        if (WorldStudioMain.IS_WORKSHOP)
            c.transform.GetChild(sizeButs.Count - 1).gameObject.SetActive(false);

        // Sidebar
        // new UIButton(
        //     root: r.sidebar.expandButton,
        //     () => {
        //         SetSidebarSize(sidebarSize == SidebarSize.Normal ? SidebarSize.Large : SidebarSize.Normal);
        //     }
        // );

        var sidebarEdit = new UIButton(
            root: r.sidebar.editButton, 
            onClicked: () => {
                string path = r.sidebar.animationsList.FirstSelected;
                if (!string.IsNullOrEmpty(path) && 
                    AnimationFactory.HasAsset(path))
                {
                    OpenTool(Tool.Doodle);
                    DoodleStudio.DoodleStudioMain.instance.viewManager.GetView<DoodleStudio.DrawView>().LoadFile(path);

                    onDoodleViewClosed += newAnimGUID => {
                        if (!string.IsNullOrEmpty(newAnimGUID))
                        {
                            manager.GetView<MainView>().HideAnimationPalette();
                            // references.edit.palette.list.Select(newAnimGUID);
                        }
                    };
                }
            },
            tooltipLabel: "Edit Selected"
        );
        var sidebarClone = new UIButton(
            root: r.sidebar.cloneButton, 
            onClicked: () => {
                string path = r.sidebar.animationsList.FirstSelected;
                if (AnimationFactory.TryGet(path, out var asset))
                {
                    var a = AnimationFactory.RuntimeAsset.LoadFromFile(asset);
                    a.Clone();
                    var newGUID = a.GUID;
                    a.SaveToFile(onComplete: (success) => {

                        a.Unload();
                        if (success)
                        {
                            manager.GetView<ConfirmPopupView>().ShowConfirm("Drawing cloned", "Cool");
                            r.sidebar.animationsList.Select(newGUID);
                        } else {
                            manager.GetView<ConfirmPopupView>().ShowConfirm("Error cloning drawing", "Ok");
                        }
                    });
                    
                }
            },
            tooltipLabel: "Clone Selected"
        );
        var sidebarDel = new UIButton(
            root: r.sidebar.delButton, 
            onClicked: () => {
                string path = r.sidebar.animationsList.FirstSelected;
                if (AnimationFactory.TryGet(path, out var asset))
                {
                    manager.GetView<ConfirmPopupView>().ShowConfirmOrCancel("Delete drawing forever?", "Forever", "Cancel",
                        onConfirm: () => {

                            AnimationFactory.Files.Remove(path);
                            FileIO.DeleteExistingAsset(FileIO.AssetType.Animation, path);
                            AnimationFactory.Refresh();
                            r.sidebar.animationsList.OnAnimationDeleted(path);
                            // r.sidebar.animationsList.Refresh();
                    });
                }
            },
            tooltipLabel: "Delete Selected"
        );

        System.Action<string> OnSelectAnimationOnSidebar = (guid) => {
            var valid = AnimationFactory.TryGet(guid, out var asset);
            
            // editSelected.Button.interactable = valid;
            
            if (valid)
            {
                if (CurrentTool == Tool.Paint)
                    lastSelectedGUIDPaint = guid;
                else
                    lastSelectedGUIDStickers = guid;

                r.selected.player.SetAnimation(guid);
                
                references.addSpline.editor.ChangeBrush(guid);
                references.addSticker.editor.ChangeBrush(guid);
            }
        };
        r.sidebar.animationsList.OnAnimationClicked += (guid) => {
            if (WorldStudioMain.IS_WORKSHOP && CurrentTool == Tool.Select)
            {
                lastSelectedGUIDStickers = guid;
                OpenTool(Tool.Brush);
            }
        };
        r.sidebar.animationsList.OnAnimationSelected += (guid) => {
            OnSelectAnimationOnSidebar?.Invoke(guid);
        };

        //First load
        r.sidebar.animationsList.OnAtLeastOnePopulated += () => {
            if (CurrentTool == Tool.Paint)
            {
                if (
                    string.IsNullOrEmpty(lastSelectedGUIDPaint) && 
                    r.sidebar.animationsList.TrySelectFirst()
                ) {
                    lastSelectedGUIDPaint = r.sidebar.animationsList.FirstSelected;
                    OnSelectAnimationOnSidebar?.Invoke(lastSelectedGUIDPaint);
                }
            } else {
                if (
                    string.IsNullOrEmpty(lastSelectedGUIDStickers) && 
                    r.sidebar.animationsList.TrySelectFirst()
                ) {
                    lastSelectedGUIDStickers = r.sidebar.animationsList.FirstSelected;
                    OnSelectAnimationOnSidebar?.Invoke(lastSelectedGUIDStickers);
                }
            }
        };

        System.Action ReplaceSelectionRequest = () => {
            
            if (r.selected.player.LoadedGUID == null)
                NudgeSidebarPalette();

            return;

            var gui = manager.GetView<MainView>();
            if(gui.IsAnimationListOpen)
            {
                gui.HideAnimationPalette();
            } else {
                gui.RequestAnimation((guid) => {
                    var valid = AnimationFactory.TryGet(guid, out var asset);
                    
                    editSelected.Button.interactable = valid;
                    
                    OnSelectAnimationOnSidebar?.Invoke(guid);

                    gui.HideAnimationPalette();
                });
            }
        };
        var replace = new UIButton(root: r.selected.replaceButton,
            () => ReplaceSelectionRequest()
        );

        onToolChanged += (tool) => {
            toolSelect.SetOn(tool == Tool.Select);
            toolPan.SetOn(tool == Tool.Pan);
            toolErase.SetOn(tool == Tool.Eraser);

            toolBrush.SetOn(tool == Tool.Brush);
            toolPlace.SetOn(tool == Tool.Place);
            toolSticker.SetOn(tool == Tool.Sticker);
            toolPaint.SetOn(tool == Tool.Paint);

            toolBuild.SetOn(tool == Tool.Buildings);
            toolProps.SetOn(tool == Tool.Props);

            toolDialog.SetOn(tool == Tool.Dialog);

            switch(tool)
            {
                case Tool.Brush:
                case Tool.Place:
                case Tool.Sticker:
                case Tool.Paint:
                    r.selected.container.SetActive(true);

                    r.sizeContainer.SetActive(true);
                    SetBrushSize?.Invoke(placingSize);
                break;
                default:
                    r.selected.container.SetActive(false);

                    // r.sidebar.listGroup.interactable = false;
                    // r.sidebar.listGroup.alpha = 0;

                    r.sidebar.listGroup.interactable = true;
                    r.sidebar.listGroup.alpha = 1;

                    r.sizeContainer.SetActive(false);
                break;
            }

            // Sidebar list

            var listFilter = references.edit.sidebar.animationsList.Filter.customFilter;
            string brushAnim = "";
            switch(tool)
            {
                case Tool.Brush:
                case Tool.Place:
                case Tool.Sticker:
                    brushAnim = lastSelectedGUIDStickers;
                    listFilter = AnimationsList.CustomFilter.StickersAndStandings;
                break;
                case Tool.Paint:
                    brushAnim = lastSelectedGUIDPaint;
                    listFilter = AnimationsList.CustomFilter.Patterns;
                break;
                default:
                    listFilter = AnimationsList.CustomFilter.StickersAndStandings;
                    brushAnim = "";
                break;
            }

            references.edit.sidebar.animationsList.SetFilterCustom(listFilter);
            
            if (string.IsNullOrEmpty(brushAnim))
                references.edit.sidebar.animationsList.ClearSelection();
            else
                references.edit.sidebar.animationsList.Select(brushAnim);

        };

        WorldStudioMain.OnUpdate += () => {
            if (!open)
                return;

            if (CurrentTool != Tool.Doodle)
            {
                if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.S))
                {
                    Debug.Log("Save");
                    RoomLoader.Instance.SaveRoom(onComplete: (success) => {
                        if(success)
                            manager.GetView<ConfirmPopupView>().ShowConfirm(Strings.CONFIRM_SAVED, Strings.CONFIRM_OK);
                        else
                            manager.GetView<ConfirmPopupView>().ShowConfirm(Strings.CONFIRM_ERROR, Strings.CONFIRM_OK);
                    });
                }
            }

            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.H))
            {
                var mv = manager.GetView<MainView>();
                mv.SetGUIVisibility(!mv.GUIVisible);
                Application.targetFrameRate = mv.GUIVisible ? -1 : 24;
            }
        };

        SetSidebarSize(SidebarSize.Normal);
        SetBrushSize?.Invoke(Placement.Size.Human);
    }

    override internal void OnOpen()
    {
        var r = references.edit;
        r.container.SetActive(true);
        // SetAddState(AddCycleState.Idle);
        CloseChildren();
        
        OpenTool(CurrentTool);
        // HideAnimationPalette(false);
        // if (isListOpen)
        //     references.edit.palette.list.OnShow();
        references.edit.sidebar.animationsList.OnShow();
    }

    override internal void OnClose()
    {
        var r = references.edit;
        // SetAddState(AddCycleState.Idle);
        r.container.SetActive(false);
        // HideAnimationPalette(false);
    }

    internal enum SidebarSize { Normal, Large, Closed }
    SidebarSize sidebarSize = SidebarSize.Normal;
    internal void SetSidebarSize(SidebarSize size = SidebarSize.Normal)
    {
        var r = references.edit;

        const float SIZE_DEFAULT = 390;
        const float SIZE_LARGE = 600;
        
        float s = SIZE_DEFAULT;
        if (size == SidebarSize.Large)
            s = SIZE_LARGE;

        r.mainRT.SetRight(s);
        r.sidebarRT.SetWidth(s);
        r.sidebarRT.gameObject.SetActive(size != SidebarSize.Closed);
        sidebarSize = size;
    }

    void NudgeSidebarPalette()
    {
        var r = references.edit;
        var rt = r.sidebar.animationsList.GetComponent<RectTransform>();
        var p = rt.anchoredPosition;
        rt.anchoredPosition = new Vector2(p.x + 30, p.y);
        rt.anchoredPositionTransition_x(
            value: p.x, duration: .8f, ease: LeanEase.ElasticOut
        );
    }
    
    Tool GetToolForPlacement(Placement.PlaceMode placeMode)
    {
        switch(placeMode)
        {
            case Placement.PlaceMode.Sticker:
                return Tool.Sticker;
            case Placement.PlaceMode.StandingSingle:
                return Tool.Place;
            case Placement.PlaceMode.Area:
            case Placement.PlaceMode.Fence:
            case Placement.PlaceMode.Road:
                return Tool.Paint;
            case Placement.PlaceMode.Texture:
                return Tool.Paint;
        }
        return Tool.None;
    }
    Placement.PlaceMode GetPlacementforTool(Tool tool)
    {
        switch(tool)
        {
            case Tool.Sticker:
                return Placement.PlaceMode.Sticker;
            case Tool.Place:
                return Placement.PlaceMode.StandingSingle;
            case Tool.Brush:
                return Placement.PlaceMode.Road;
            case Tool.Paint:
                return Placement.PlaceMode.Texture;
        }
        return Placement.PlaceMode.Sticker;
    }
    internal void OpenEditorForAnimation(string animGUID)
    {
        if (AnimationFactory.TryGet(animGUID, out var asset))
        {
            var placeMode = asset.Animation.settings.placement.placeMode;
            var tool = GetToolForPlacement(placeMode);
            OpenTool(tool, selectGUID: animGUID);
        }
    }
    internal void OpenTool(Tool tool, string selectGUID = null, string editGUID = null)
    {
        CloseChildren();

        
        
        switch(tool)
        {
            case Tool.Select:
                OpenAddView<ToolSelectView>();
                break;
            case Tool.Sticker:
                OpenAddView<AddStickerView>();
                references.addSticker.editor.placeMode = GetPlacementforTool(tool);
                // references.addSticker.editor.animationsList.ClearSelection();
                // if (!string.IsNullOrEmpty(selectGUID))
                //     references.addSticker.editor.animationsList.Select(selectGUID);
                // references.addSticker.editor.animationsList.SetFilterPlaceableSticker();
                break;
            case Tool.Place:
                OpenAddView<AddStickerView>();
                references.addSticker.editor.placeMode = GetPlacementforTool(tool);
                // references.addSticker.editor.animationsList.ClearSelection();
                // if (!string.IsNullOrEmpty(selectGUID))
                //     references.addSticker.editor.animationsList.Select(selectGUID);
                // references.addSticker.editor.animationsList.SetFilterPlaceableStanding();
                break;
            case Tool.Paint:
                OpenAddView<AddStickerView>();
                references.addSticker.editor.placeMode = Placement.PlaceMode.Texture;
                // references.addSticker.editor.animationsList.ClearSelection();
                // if (!string.IsNullOrEmpty(selectGUID))
                //     references.addSticker.editor.animationsList.Select(selectGUID);
                // references.addSticker.editor.animationsList.SetFilterPlaceableTexture();
                break;
            case Tool.Props:
                OpenAddView<AddPropView>();
                break;
            case Tool.Brush:
                OpenAddView<AddSplineView>();
                break;
            case Tool.Doodle:
                OpenAddView<DoodleStudioView>();
                // references.edit.addTools.SetActive(false);
                break;

            case Tool.Eraser:
                OpenAddView<ToolEraseView>();
                break;
            
            case Tool.Buildings:
                OpenAddView<ToolBuildingView>();
                break;
            case Tool.Dialog:
                OpenAddView<ToolDialogView>();
                break;
        }

        if (openTool != Tool.Doodle)
            lastTool = openTool;
        openTool = tool;
        onToolChanged?.Invoke(tool);
    }

    internal void OpenAddView<T>() where T : View {
        // SetAddState(AddCycleState.Adding);
        GetChildView<T>(out var view).Open();
    }

    internal void OnDoodleViewClosed(string newAnimGUID = null)
    {
        if (manager.GetView<MainView>().IsAnimationListOpen)
            references.edit.palette.list.OnShow();
        
        if (!string.IsNullOrEmpty(newAnimGUID))
        {
            if (lastTool == Tool.Select)
                lastTool = Tool.Brush;
            lastSelectedGUIDStickers = newAnimGUID;
            OpenTool(lastTool); // this selects on the sidebar
            // references.edit.sidebar.animationsList.Select(newAnimGUID);
        }

        onDoodleViewClosed?.Invoke(newAnimGUID);
        onDoodleViewClosed = null;
    }
    internal System.Action<string> onDoodleViewClosed;

    internal void EditPlaceable(string placeableGUID)
    {
        if (!RoomLoader.Instance.TryGetAny(placeableGUID, out var tag))
            return;
        
        if (tag is ScriptTag)
        {
            var t = (ScriptTag)tag;
            if (t.script.Type == ScriptingFactory.Script.ScriptType.Dialog)
            {
                EditDialogBubble(t.guid, 0);
            }
        }
        else if (tag is StickerTag)
        {
            EditSticker(placeableGUID);
        }
        else if (tag is SplineTag)
        {
            EditSpline(placeableGUID);
        }
    }

    void FocusOnSelectable(SelectableTag tag, Transform focusObject = null, bool hideTag = false)
    {
        if (focusObject == null)
            focusObject = tag.transform;

        WorldStudioMain.instance.cameraAndInput.SetDrawingEditCamera(bOn: true, focus: focusObject);

        var editor = ((ViewReferences)WorldStudioMain.instance.viewManager.references).doodlestudio.editor;
        editor.SetFocus(focusObject);

        if (hideTag)
            tag.gameObject.SetActive(false);

        onDoodleViewClosed = (newAnim) => {
            var ci = WorldStudioMain.instance.cameraAndInput;
            ci.SetDrawingEditCamera(bOn: false);
            ci.RequestEditCameraPosition(focusObject.position);
            ci.RequestEditCameraDistanceAndPitch(10, 45);

            editor.SetFocus(null);

            OpenTool(Tool.Select);
            Editing.Selection.Select(tag);

            tag.gameObject.SetActive(true);
        };
    }

    internal void EditSticker(string guid, bool editInWorld = false)
    {
        if (!RoomLoader.Instance.TryGetSticker(guid, out var tag) || !RoomFactory.CurrentEditable.Room.TryGetSticker(guid, out var placeable))
            return;
        
        if(string.IsNullOrEmpty(placeable.animationGUID))
        {
            Debug.LogWarning($"Sticker {guid} has no animation GUID");
            return;
        }

        OpenTool(Tool.Doodle);
        var dm = DoodleStudio.DoodleStudioMain.instance.viewManager;
        var drawView = dm.GetView<DoodleStudio.DrawView>();
        
        if (placeable.placeMode == Placement.PlaceMode.StandingSingle)
            FocusOnSelectable(tag, hideTag: true);

        drawView.EditAnimation(placeable.animationGUID, showIn3DWorld: editInWorld);
    }
    internal void EditSpline(string guid)
    {
        if (!RoomLoader.Instance.TryGetBrush(guid, out var tag))
            return;
        
        var dm = DoodleStudio.DoodleStudioMain.instance.viewManager;
        var drawView = dm.GetView<DoodleStudio.DrawView>();
        
        OpenTool(Tool.Doodle);
        drawView.EditAnimation(tag.runtimeBrush.descriptor.animationGUID);

        onDoodleViewClosed = (newAnim) => {

            OpenTool(Tool.Select);
            Editing.Selection.Select(tag);

        };
    }
    internal void EditDialogBubble(string dialogGUID, int timelinePosition)
    {
        if (!RoomLoader.Instance.TryGetScriptTrigger(dialogGUID, out var tag))
            return;
        
        if (timelinePosition >= tag.script.timeline.Count)
        {
            Debug.LogWarning("Timeline position is out of range");
            return;
        }
        ScriptingFactory.Dialog.GetBubble(ref tag.script, timelinePosition, out var bubbleAnimGUID, out var contentAnimGUID);

        var dm = DoodleStudio.DoodleStudioMain.instance.viewManager;
        var drawView = dm.GetView<DoodleStudio.DrawView>();

        tag.ShowBubble(bubbleAnimGUID, contentAnimGUID);

        FocusOnSelectable(tag, focusObject: tag.playerContent.transform, hideTag: false);
        onDoodleViewClosed += (newAnim) => {
            tag.Show(WorldStudioMain.RuntimeMode.Edit);
        };

        OpenTool(Tool.Doodle);
        drawView.EditDialogBubble(dialogGUID, timelinePosition, contentAnimGUID);


    }
    internal void SaveDialogBubble(string dialogGUID, int timelinePosition, string newContentAnimGUID)
    {
        if (!WorldStudio.RoomLoader.Instance.TryGetScriptTrigger(dialogGUID, out var trigger))
            return;
        
        if (!ScriptingFactory.Dialog.GetBubble(ref trigger.script, timelinePosition, out var bubbleAnimGUID, out var contentAnimGUID))
            return;
        
        if (contentAnimGUID != newContentAnimGUID)
        {
            ScriptingFactory.Dialog.SetBubbleContent(ref trigger.script, timelinePosition, newContentAnimGUID);
            RoomFactory.CurrentEditable.Room.UpdateScript(dialogGUID, trigger.script);
        }
    }

    // public enum AddCycleState {
    //     Idle,
    //     Add,
    //     Adding
    // }
    // public void SetAddState(AddCycleState state) {
    //     var r = references.edit;
    //     switch (state) {
    //         case AddCycleState.Idle:
    //             r.addCycleIdle.SetActive(true);
    //             r.addCycleAdd.SetActive(false);
    //             r.addCycleAdding.SetActive(false);
    //             break;
    //         case AddCycleState.Add:
    //             r.addCycleIdle.SetActive(false);
    //             r.addCycleAdd.SetActive(true);
    //             r.addCycleAdding.SetActive(false);
    //             break;
    //         case AddCycleState.Adding:
    //             r.addCycleIdle.SetActive(false);
    //             r.addCycleAdd.SetActive(false);
    //             r.addCycleAdding.SetActive(true);
    //             break;
    //     }

    //     r.addTools.SetActive(state != AddCycleState.Idle);
    //     r.addTools.transform.localScale = Vector3.one * (state == AddCycleState.Adding ? 0.75f : 1f);
    // }
}
}