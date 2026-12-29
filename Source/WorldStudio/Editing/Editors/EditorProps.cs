using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Animations;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
using PropPrefab = WorldStudioMain.PropPrefab;
public class EditorProps : EditorBase
{
    static float GRID_SIZE_XZ = Placement.GetSize(Placement.Size.Wall) / 2f;
    static float GRID_SIZE_Y = Placement.GetSize(Placement.Size.Wall);

    public GameObject _brush;
    public PropsList propsList;

    GameObject previewObj;

    string brushGUID;
    bool snapPosition;
    bool snapRotation;

    void Start()
    {
        propsList.OnAnimationSelected += (guid) => {
            ChangeBrush(guid);
        };

        ChangeBrush(null);
    }

    override internal void Show()
    {
        propsList.OnShow();

        propsList.OnAnimationSelected += ChangeBrush;
        propsList.OnAnimationDraggedOut += OnAnimationDraggedOut;
        propsList.OnAnimationDraggedEnd += OnAnimationDraggedEnd;
        propsList.OnAnimationDragCancel += OnAnimationDragCancel;

        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown += OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove += OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp += OnTouchUp;
    }
    override internal void Hide()
    {
        propsList.OnHide();

        _brush.gameObject.SetActive(false);

        propsList.OnAnimationSelected -= ChangeBrush;
        propsList.OnAnimationDraggedOut -= OnAnimationDraggedOut;
        propsList.OnAnimationDraggedEnd -= OnAnimationDraggedEnd;
        propsList.OnAnimationDragCancel-= OnAnimationDragCancel;

        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown -= OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove -= OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp -= OnTouchUp;
    }

    RaycastHit[] raycastHits;
    void OnTouchDown(RectInputHandler.TouchData touchData)
    {
        if (touchData.fingersOnTouch > 1)
        {
            _brush.SetActive(false);
            return;
        } 
        HandlePreview(touchData.posLast);
    }
    void OnTouchMove(RectInputHandler.TouchData touchData)
    {
        if (touchData.fingersOnTouch > 1 || touchData.fingersLast > 1)
        {
            return;
        }
        HandlePreview(touchData.posLast);
        
        var cam = WorldStudio.WorldStudioMain.instance.camera;
        var ray = cam.ViewportPointToRay(touchData.posLast);
        for(int i = 0; i < Physics.RaycastNonAlloc(ray, raycastHits, float.MaxValue); i++)
        {
            var hit = raycastHits[i];
            var go = hit.collider.gameObject;

            if (go.gameObject.tag == "Player")
                continue;
            

        }
    }
    void OnTouchUp(RectInputHandler.TouchData touchData)
    {
        if (touchData.fingersOnTouch > 1)
        {
            return;
        }   
        Place();
        _brush.SetActive(false);
    }

    void HandlePreview(Vector2 viewportPos)
    {
        _brush.SetActive(!string.IsNullOrEmpty(brushGUID));

        var cam = WorldStudioMain.instance.camera;

        var placeValid = Editing.TryRaycastTouch(viewportPos, out var position, out var normal, out var hitIndex, 
            Editing.TagMaskAllBut(Editing.Tags.Sticker | Editing.Tags.Sky | Editing.Tags.Prop)// props are level elements
        );

        // Hit a surface at the bottom
        if (Editing.TryRaycastLevel(position + Vector3.up * 0.5f, Vector3.down, out var hit))
        {
            position = hit.point;
            normal = hit.normal;
        }

        _brush.transform.forward = -new Vector3(cam.transform.forward.x, 0, cam.transform.forward.z).normalized;
        if (snapRotation)
        {
            // Snap to 90 degree increments in Y
            float angle = Mathf.Round(Quaternion.LookRotation(_brush.transform.forward).eulerAngles.y / 45f) * 45f;
            _brush.transform.forward = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
        }

        if (snapPosition)
        {
            position.x = Mathf.Round(position.x / GRID_SIZE_XZ) * GRID_SIZE_XZ;
            position.y = Mathf.Round(position.y / GRID_SIZE_Y) * GRID_SIZE_Y;
            position.z = Mathf.Round(position.z / GRID_SIZE_XZ) * GRID_SIZE_XZ;
        }
        _brush.transform.position = position + normal * 0;

        _brush.transform.localScale = Vector3.one;
    }

    void OnAnimationDraggedOut(string guid, PointerEventData eventData)
    {
        ChangeBrush(guid);
        WorldStudioMain.instance.cameraAndInput.inputHandler.ForceOnPointerDown(eventData);

        // HandleTouchDown(cam.ScreenToViewportPoint(eventData.position));
    }
    void OnAnimationDraggedEnd(string guid, PointerEventData eventData)
    {
        WorldStudioMain.instance.cameraAndInput.inputHandler.ForceOnPointerUp(eventData);
        // HandleTouchUp();
    }
    void OnAnimationDragCancel(string guid, PointerEventData eventData)
    {
        WorldStudioMain.instance.cameraAndInput.inputHandler.ForceOnPointerUp(eventData, invokeTouchUp: false);
        // HandleTouchUp();

        _brush.gameObject.SetActive(false);
    }

    void ChangeBrush(string guid)
    {
        if (string.IsNullOrEmpty(guid))
        {
            brushGUID = null;
            _brush.gameObject.SetActive(false);

            return;
        }
        _brush.transform.DestroyAllChildren();


        if (!RoomLoader.Instance.TryMakePropObject(guid, out var propObj))
            return;

        if (!WorldStudioMain.instance.TryGetPropPrefab(guid, out var info))
            return;

        brushGUID = guid;

        snapPosition = info.snapPosition;
        snapRotation = info.snapRotation;

        propObj.transform.SetParent(_brush.transform);
        propObj.transform.ResetTRS();

        if (propObj.TryGetComponent<Collider>(out var c))
            c.enabled = false;
        foreach(var cc in propObj.GetComponentsInChildren<Collider>())
        {
            cc.enabled = false;
        }
    }

    void Place()
    {
        if (!_brush.activeSelf)
            return;

        if (string.IsNullOrEmpty(brushGUID))
            return;

        if (!WorldStudioMain.instance.TryGetPropPrefab(brushGUID, out var prefab))
            return;

        if (prefab.isPortal)
        {
            var placeable = Room.PortalPlaceable.FromObject(brushGUID, _brush.transform);
            var gui = WorldStudioMain.instance.viewManager.GetView<AddPropView>();

            System.Action<string> op = (roomGUID) => {
                if (string.IsNullOrEmpty(roomGUID) || !RoomFactory.HasAsset(roomGUID))
                {
                    // Cancelled
                    // _brush.transform.DestroyAllChildren();
                    return;
                }
                
                placeable.roomGUID = roomGUID;

                System.Action<Undo.UndoData> addOp = (data) => {
                    RoomFactory.CurrentEditable.Room.AddPortal(placeable);
                };
                System.Action<Undo.UndoData> undoOp = (data) => {
                    RoomFactory.CurrentEditable.Room.RemovePortal(placeable.guid);
                };

                Undo.World.WithUndo(
                    objectToPreserve: placeable,
                    actionToPerform: addOp,
                    onUndo: undoOp,
                    onRedo: addOp,
                    "Add Portal"
                );
            };

            gui.RequestPortalRoom( op );

        }
        else if (prefab.isScript)
        {
            var placeable = Room.ScriptPlaceable.FromObject(_brush.transform, ScriptingFactory.Script.ScriptType.Dialog);

            System.Action<Undo.UndoData> addOp = (data) => {
                RoomFactory.CurrentEditable.Room.AddScript(placeable);
            };
            System.Action<Undo.UndoData> undoOp = (data) => {
                RoomFactory.CurrentEditable.Room.RemoveScript(placeable.guid);
            };

            Undo.World.WithUndo(
                objectToPreserve: placeable,
                actionToPerform: addOp,
                onUndo: undoOp,
                onRedo: addOp,
                "Add Script"
            );

            var gui = WorldStudioMain.instance.viewManager.GetView<EditView>();
            gui.EditDialogBubble(placeable.guid, 0);

        }
         else {
            var placeable = Room.PropPlaceable.FromObject(brushGUID, _brush.transform);

            System.Action<Undo.UndoData> addOp = (data) => {
                RoomFactory.CurrentEditable.Room.AddProp(placeable);
            };
            System.Action<Undo.UndoData> undoOp = (data) => {
                RoomFactory.CurrentEditable.Room.RemoveProp(placeable.guid);
            };

            Undo.World.WithUndo(
                objectToPreserve: placeable,
                actionToPerform: addOp,
                onUndo: undoOp,
                onRedo: addOp,
                "Add Prop"
            );
        }
        

        
    }

}
}