using System.Collections;
using System.Collections.Generic;
using Lean.Transition;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class ToolSelectView : View
{
    override internal bool closesAllOthers { get { return false; }}

    override internal void AssignListeners()
    {
        var r = references.edit.selection;

        var del = new UIButton(r.deleteButton,
            tooltipLabel: "Delete",
            onClicked: () => {
                if (!Editing.Selection.TryGetSelectedPlaceable(out var placeable))
                    return;

                System.Action del = () => {
                    System.Action<Undo.UndoData>doOp = (data) => {
                        RoomFactory.CurrentEditable.Room.RemoveAny(placeable.guid);
                    };
                    System.Action<Undo.UndoData> undoOp = (data) => {
                        RoomFactory.CurrentEditable.Room.AddAny(placeable);
                    };

                    Undo.World.WithUndo(
                        objectToPreserve: placeable,
                        actionToPerform: doOp,
                        onUndo: undoOp,
                        onRedo: doOp,
                        "Delete"
                    );
                };

                // if (WorldStudioMain.IS_WORKSHOP)
                // {
                //     manager.GetView<WorldStudio.ConfirmPopupView>().ShowConfirmOrCancel(
                //         title: "There is no undo, sure you want to delete this?",
                //         confirm: "Very sure", cancel: "Cancel",
                //         onConfirm: () => {
                //             del();
                //         }
                //     );
                // }
                // else
                // {
                    del();
                // }

            
        });

        var edit = new UIButton(r.editButton,
            tooltipLabel: "Edit",
            onClicked: () => {
                if (!Editing.Selection.TryGetSelectedPlaceable(out var placeable))
                {
                    Debug.LogWarning("No placeable found for guid: " + Editing.Selection.GUID);
                    return;
                }

                manager.GetView<EditView>().EditPlaceable(placeable.guid);
            }
        );
        var flip = new UIButton(r.flipButton,
            tooltipLabel: "Flip",
            onClicked: () => {
                if (!Editing.Selection.TryGetSelectedPlaceable(out var placeable))
                    return;
                
                if (!(placeable is Room.StickerPlaceable))
                    return;
                
                var p = placeable as Room.StickerPlaceable;
                bool wasFlipped = p.FlippedX;

                System.Action<Undo.UndoData> addOp = (data) => {
                    p.Flip(!wasFlipped, p.FlippedY);
                };
                System.Action<Undo.UndoData> undoOp = (data) => {
                    p.Flip(wasFlipped, p.FlippedY);
                };

                Undo.World.WithUndo(
                    objectToPreserve: placeable,
                    actionToPerform: addOp,
                    onUndo: undoOp,
                    onRedo: addOp,
                    "Flip"
                );
            }
        );

        System.Action onLookAtChanged = () => {};
        var lookAt = new UIToggle(r.lookAtCamButton,
            tooltipLabel: "Look At Camera",
            onToggled: (on) => { onLookAtChanged(); }
        );
        onLookAtChanged += () => {
            if (!Editing.Selection.TryGetSelectedPlaceable(out var placeable))
                return;
            
            if (!(placeable is Room.StickerPlaceable))
                return;
            
            var p = placeable as Room.StickerPlaceable;
            bool prevValue = p.lookAtCamera;

            System.Action<Undo.UndoData> addOp = (data) => {
                p.SetLookAtCamera(!prevValue);
                lookAt.SetOn(p.lookAtCamera);
                WorldStudio.Tooltip.Show("Set Facing Camera " + (p.lookAtCamera ? "On" : "Off"));
            };
            System.Action<Undo.UndoData> undoOp = (data) => {
                p.SetLookAtCamera(prevValue);
                lookAt.SetOn(p.lookAtCamera);
            };

            Undo.World.WithUndo(
                objectToPreserve: placeable,
                actionToPerform: addOp,
                onUndo: undoOp,
                onRedo: addOp,
                "Set Facing Camera"
            );
        };

        // Size
        System.Action<Room.Placeable> updateSizeGUI = (placeable) => {
            r.sizeText.text = Placement.GetSize(placeable.scale).ToString();
        };
        System.Action<Room.Placeable, float> setSize = (placeable, increment) => {
            
            if (!(placeable is Room.StickerPlaceable))
                return;
            
            var p = placeable as Room.StickerPlaceable;
            var prevSize = p.scale;

            var s = Placement.GetSize(placeable.scale);
            int i = Placement.SIZE_GUI_ORDER.IndexOf(s);
            var newSize = Placement.GetSize(Placement.SIZE_GUI_ORDER[(int)Mathf.Clamp(i + increment, 0, Placement.SIZE_GUI_ORDER.Count - 1)]);

            System.Action<Undo.UndoData> addOp = (data) => {
                p.SetSize(newSize);
                updateSizeGUI(placeable);
            };
            System.Action<Undo.UndoData> undoOp = (data) => {
                p.SetSize(prevSize);
                updateSizeGUI(placeable);
            };

            Undo.World.WithUndo(
                objectToPreserve: placeable,
                actionToPerform: addOp,
                onUndo: undoOp,
                onRedo: addOp,
                "Change Size"
            );
        };
        var sizeDec = new UIButton(root: r.decreaseSizeButton,
            tooltipLabel: "Decrease Size",
            onClicked: () => {
                if (!Editing.Selection.TryGetSelectedPlaceable(out var placeable))
                    return;

                setSize(placeable, -1);
            }
        );
        var sizeInc = new UIButton(root: r.increaseSizeButton,
            tooltipLabel: "Increase Size",
            onClicked: () => {
                if (!Editing.Selection.TryGetSelectedPlaceable(out var placeable))
                    return;
                    
                setSize(placeable, 1);
            }
        );

        var replace = new UIButton(r.replaceButton,
            tooltipLabel: "Replace Doodle",
            onClicked: () => {
                if (!Editing.Selection.TryGetSelectedPlaceable(out var placeable))
                    return;

                string prevGUID = null;
                if (placeable is Room.StickerPlaceable)
                    prevGUID = (placeable as Room.StickerPlaceable).animationGUID;
                else if (placeable is Room.BrushPlaceable)
                    prevGUID = (placeable as Room.BrushPlaceable).descriptor.animationGUID;
                else
                    return;

                if (!RoomLoader.Instance.TryGetAny(placeable.guid, out var tag))
                    return;

                var gui = WorldStudioMain.instance.viewManager.GetView<MainView>();
                gui.RequestAnimationWithFocus( 
                    focus: tag.transform,
                    onSelected: (guid) => {
                        System.Action<Undo.UndoData> addOp = (data) => {
                            if (placeable is Room.StickerPlaceable)
                                (placeable as Room.StickerPlaceable).ReplaceAnimation(guid);
                            else if (placeable is Room.BrushPlaceable)
                                (placeable as Room.BrushPlaceable).ReplaceAnimation(guid);
                        };
                        System.Action<Undo.UndoData> undoOp = (data) => {
                            if (placeable is Room.StickerPlaceable)
                                (placeable as Room.StickerPlaceable).ReplaceAnimation(prevGUID);
                            else if (placeable is Room.BrushPlaceable)
                                (placeable as Room.BrushPlaceable).ReplaceAnimation(prevGUID);
                        };

                        Undo.World.WithUndo(
                            objectToPreserve: placeable,
                            actionToPerform: addOp,
                            onUndo: undoOp,
                            onRedo: addOp,
                            "Replace Doodle"
                        );
                    },
                    hideOnSelect: false
                );
            }
        );


        Editing.Selection.OnSelectionChanged += (guid, valid) => {
            var rl = RoomLoader.Instance;
            
            r.editToolsContainer.SetActive(valid);
            r.transform.container.SetActive(valid);
            r.transform3D.container.SetActive(valid);

            if (!valid)
                return;

            Editing.Selection.TryGetSelectedPlaceable(out var placeable);
            Editing.Selection.TryGetSelectedInstantiatedObject(out var tag);
            
            if (tag is BuildingTag && !RoomLoader.Instance.TryGetBuilding(guid, out var building))
            {
                Debug.LogWarning("Can't find building " + guid);
                return;
            }

            r.replaceButton.SetActive(tag is StickerTag || tag is SplineTag);
            r.editButton.SetActive(tag is StickerTag || tag is SplineTag || tag is ScriptTag || tag is PortalTag);
            r.deleteButton.SetActive(true);
            r.flipButton.SetActive(tag is StickerTag);
            if (WorldStudioMain.IS_WORKSHOP)
            {
                r.replaceButton.SetActive(false);
                r.editButton.SetActive(false);
            }

            if (placeable is Room.StickerPlaceable)
            {
                var isStanding = (placeable as Room.StickerPlaceable).placeMode == Placement.PlaceMode.StandingSingle;
                lookAt.root.SetActive(isStanding);
                lookAt.Button.interactable = isStanding;
                lookAt.SetOn((placeable as Room.StickerPlaceable).lookAtCamera);

            } else {
                lookAt.root.SetActive(false);
            }

            r.size.SetActive(tag is StickerTag || tag is BuildingTag);
            updateSizeGUI(placeable);

            // 3D gizmo

            r.transform.container.SetActive(tag is StickerTag);
            r.transform3D.container.SetActive(tag is StickerTag);

            bool is3D = true;
            if (placeable is Room.StickerPlaceable)
            {
                var p = placeable as Room.StickerPlaceable;
                is3D = p.placeMode == Placement.PlaceMode.StandingSingle;
            }
            r.transform3D.container.SetActive(true);
            r.transform.container.SetActive(true);

            const bool USE_3D_BORDER = true;
            r.transform.border.SetActive(USE_3D_BORDER ? !is3D : true);
            r.transform3D.border.gameObject.SetActive(USE_3D_BORDER ? is3D : false);

            r.transform.rotateButton.SetActive(!is3D && placeable is Room.StickerPlaceable);
            r.transform.moveYButton.SetActive(is3D && placeable is Room.StickerPlaceable);
            r.transform3D.grid.SetActive(false);
            r.transform.rotateStandingButton.SetActive(is3D && placeable is Room.StickerPlaceable);

            if (WorldStudioMain.IS_WORKSHOP)
            {
                if (tag is SplineTag)
                {
                    r.transform.border.SetActive(false);
                }

                if (placeable is Room.BrushPlaceable)
                {
                    r.transform.areaDrag.SetActive(false);
                    r.transform.border.SetActive(false);
                r.transform3D.border.gameObject.SetActive(false);
                } else {
                    r.transform.areaDrag.SetActive(true);
                    r.transform.border.SetActive(true);
                    r.transform3D.border.gameObject.SetActive(false);
                }
            }
        };

        WorldStudioMain.OnUpdate += () => {
            if (!open)
                return;

            HandleEditVisualsOnObject();
        };
    }

    void HandleEditVisualsOnObject()
    {
        var r = references.edit.selection;

        Editing.Selection.TryGetSelectedInstantiatedObject(out var tag);
        Editing.Selection.TryGetSelectedPlaceable(out var placeable);
    
        r.transform3D.grid.SetActive(r.editor.CurrentAction == EditorSelect.Action.MoveDrag || r.editor.CurrentAction == EditorSelect.Action.MoveY || r.editor.CurrentAction == EditorSelect.Action.RotateTurn);
        r.transform3D.rotateTurn.SetActive(r.editor.CurrentAction == EditorSelect.Action.RotateTurn);
    
        if (!tag)
            return;
        
        tag.RefreshBounds();
        // // TODO:get quad from object better
        // var renderer = tag.GetComponent<Renderer>();
        // if (renderer == null)
        //     renderer = tag.GetComponentInChildren<Renderer>();

        // if (!renderer)
        //     return;

        var cam = CameraAndInputManager.Instance.camera;
        // var bounds = renderer.bounds;
        var bounds = tag.Bounds;
        if (WorldStudioMain.IS_WORKSHOP)
        {
            var renderer = tag.GetComponent<Renderer>();
            if (renderer == null)
                renderer = tag.GetComponentInChildren<Renderer>();
            
            if (renderer)
                bounds = renderer.bounds;
        }
        // bounds.Expand(Vector3.one * .12f);
        var distance = Vector3.Distance(bounds.center, cam.transform.position);

        // 2D rect
        if (r.transform.container.activeSelf)
        {
            var res = references.main.allGUiCanvasScaler.referenceResolution;
            r.transform.rectTransform.ResizeToObject(bounds, 
                canvasScaler: references.main.allGUiCanvasScaler,//references.main.allGUiCanvasScaler.referenceResolution,
                camera: cam
            );
            // apply a minumum 
            r.transform.rectTransform.sizeDelta = new Vector2(
                Mathf.Max(r.transform.rectTransform.sizeDelta.x, res.x * .06f),
                Mathf.Max(r.transform.rectTransform.sizeDelta.y, res.x * .06f)
            );

            r.transform.rectTransform.anchoredPosition = new Vector2(references.main.allGUiCanvasScaler.referenceResolution.x * .4f, references.main.allGUiCanvasScaler.referenceResolution.y * .3f);
            r.transform.rectTransform.sizeDelta = new Vector2(
                150, 
                150
            );
            
        }
        
        // 3D rect
        if (r.transform3D.container.activeSelf)
        {
            r.transform3D.rectTransform.rotation = tag.transform.rotation;
            r.transform3D.rectTransform.position = bounds.center + Vector3.down * bounds.extents.y;
            r.transform3D.rectTransform.sizeDelta = new Vector2(
                Mathf.Max(bounds.size.x, 1f), 
                Mathf.Max(bounds.size.y, 1f)
            );

            // make 3D border screen size consistent, kinda
            var distRange = new Vector2(3, 15f);
            var ppuMul = Mathf.Lerp(.5f, 1.5f, 1 - Mathf.Clamp01((distance - distRange.x) / (distRange.y - distRange.x)));
            r.transform3D.border.pixelsPerUnitMultiplier = ppuMul;

            r.transform3D.grid.transform.position = 
                new Vector3(tag.Bounds.center.x, tag.Bounds.center.y + 0.1f, tag.Bounds.center.z);
            
            r.transform3D.rotateTurn.transform.position = 
                new Vector3(tag.Bounds.center.x, tag.Bounds.min.y + 0.1f, tag.Bounds.center.z);

            r.transform3D.grid.transform.forward = Vector3.up;
            if (r.editor.CurrentAction == EditorSelect.Action.MoveY)
            {
                r.transform3D.grid.transform.forward = tag.transform.forward;
            }
            if (r.editor.CurrentAction == EditorSelect.Action.RotateTurn)
                r.transform3D.grid.transform.position = r.transform3D.rotateTurn.transform.position;

        }
    }

    override internal void OnOpen()
    {
        var r = references.edit.selection;
        r.container.SetActive(true);  
        r.editor.gameObject.SetActive(true);
        r.editor.Show();
    }

    override internal void OnClose()
    {
        var r = references.edit.selection;
        r.container.SetActive(true);
        r.editor.gameObject.SetActive(false);
        r.editor.Hide();

        r.editToolsContainer.SetActive(false);

        Editing.Selection.Clear();
    }
}
}