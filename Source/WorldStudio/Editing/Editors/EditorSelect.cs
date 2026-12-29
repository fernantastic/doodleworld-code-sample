using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Animations;
using DoodleStudioWorld.DoodleStudio;
using System.Linq;
using UnityEditor;

namespace DoodleStudioWorld.WorldStudio
{
public class EditorSelect : EditorBase
{
    public enum Action
    {
        None,

        Select,
        MoveY,
        MoveDrag,
        Scale,
        RotateTurn,
        RotateTwist
    }

    [System.Serializable]
    struct DragData {
        public bool valid;

        public string placeableGUID;
        public Vector3 planePosOnDown;
        public Vector3 standingPlanePosOnDown; // for twist
        public Vector3 stickerPlanePosOnDown; // for twist
        public Vector3 deltaToStickerOrigin;

        public Vector3 originalPosition;
        public Vector3 originalAngles;
        public float originalZOffsetStanding;
        public float originalZOffsetSticker;
        public float originalAngle;
        public bool originalLookAtCamera;
    }
    DragData dragData;
    SelectableTag hitOnDown;
    Action currentAction; // set by gui

    internal Action CurrentAction { get { return currentAction; } }

    override internal void Show()
    {
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown += OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove += OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp += OnTouchUp;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onDrag += OnDrag;
    }
    override internal void Hide()
    {
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown -= OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove -= OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp -= OnTouchUp;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onDrag -= OnDrag;
    }


    void OnTouchDown(RectInputHandler.TouchData touchData)
    {
        // TODO: allow this for resizing
        if (touchData.fingersOnTouch > 1)
            return;

        var hit = touchData.eventData.pointerCurrentRaycast.gameObject;

        var r = ((ViewReferences)WorldStudioMain.instance.viewManager.references).edit.selection.transform;

        currentAction = Action.None;
        if (hit == r.areaMoveY)
        {
            currentAction = Action.MoveY;
        } 
        else if (hit == r.areaDrag)
        {
            currentAction = Action.MoveDrag;
        }
        else if (hit == r.areaRotate)
        {
            currentAction = Action.RotateTwist;
        }
        else if (hit == r.areaRotateStanding)
        {
            currentAction = Action.RotateTurn;
        }
        switch(currentAction)
        {
            // Regular selection
            case Action.None:
            if (touchData.eventData.dragging)
                return;

            TryGetSelectableFromTouch(touchData, out hitOnDown);


            break;

            case Action.MoveDrag:
            case Action.MoveY:
            case Action.RotateTwist:
            case Action.RotateTurn:
            
            StartDragSelected(touchData);

            break;
        }

    }

    void OnDrag(RectInputHandler.TouchData touchData)
    {
        if (touchData.fingersOnTouch > 1 || touchData.fingersLast > 1 )
            return;
        switch(currentAction)
        {
            case Action.MoveDrag:
                // Debug.Log("la la la moving " + touchData.eventData.delta);
                // DragSelectedOnPlane(touchData.posLast);
            break;

            case Action.MoveY:
                // Debug.Log("la la la moving " + touchData.eventData.delta.y);
                // Editing.Selection.TryGetSelectedPlaceable(out var placeable);
                // if ( placeable is Room.StickerPlaceable)
                // {
                //     (placeable as Room.StickerPlaceable).AddZOffset(touchData.eventData.delta.y);
                // }
            break;
        }
    }
    void OnTouchMove(RectInputHandler.TouchData touchData)
    {
        if (touchData.fingersOnTouch > 1 || touchData.fingersLast > 1 )
            return;

        switch(currentAction)
        {
            case Action.MoveDrag:
                DragSelected(touchData);
            break;

            case Action.MoveY:
                DragSelectedY(touchData);
            break;

            case Action.RotateTurn:
                TurnSelected(touchData);
            break;

            case Action.RotateTwist:
                TwistSelected(touchData);
            break;
        }
    }
    void OnTouchUp(RectInputHandler.TouchData touchData)
    {
        // TODO: allow this for resizing
        if (touchData.fingersOnTouch > 1)
            return;

        switch(currentAction)
        {
            case Action.MoveDrag:
                if (dragData.valid)
                {
                    RoomFactory.CurrentEditable.Room.TryGetSticker(dragData.placeableGUID, out var placeable);
                    var newPos = placeable.position;
                    var newAngles = placeable.rotation;

                    System.Action<Undo.UndoData> addOp = (data) => {
                        placeable.SetPositionAndRotation(newPos, newAngles);
                    };
                    System.Action<Undo.UndoData> undoOp = (data) => {
                        placeable.SetPositionAndRotation(dragData.originalPosition, dragData.originalAngles);
                    };

                    Undo.World.WithUndo(
                        objectToPreserve: placeable,
                        actionToPerform: addOp,
                        onUndo: undoOp,
                        onRedo: addOp,
                        "Move Sticker"
                    );
                }
            break;
            case Action.MoveY:
                if (dragData.valid)
                {
                    RoomFactory.CurrentEditable.Room.TryGetSticker(dragData.placeableGUID, out var placeable);
                    var newOffset = placeable.zOffsetStanding;

                    System.Action<Undo.UndoData> addOp = (data) => {
                        placeable.SetZOffset(newOffset);
                    };
                    System.Action<Undo.UndoData> undoOp = (data) => {
                        placeable.SetZOffset(dragData.originalZOffsetStanding);
                    };

                    Undo.World.WithUndo(
                        objectToPreserve: placeable,
                        actionToPerform: addOp,
                        onUndo: undoOp,
                        onRedo: addOp,
                        "Move Sticker Height"
                    );
                }
            break;
            case Action.RotateTurn:
                if (dragData.valid)
                {
                    RoomFactory.CurrentEditable.Room.TryGetSticker(dragData.placeableGUID, out var placeable);
                    var newAngles = placeable.rotation;
                    // var newAngle = placeable.GetAngle();
                    var lookAt = placeable.lookAtCamera;

                    System.Action<Undo.UndoData> addOp = (data) => {
                        placeable.SetLookAtCamera(lookAt);
                        // placeable.SetAngle(newAngle);
                        placeable.SetPositionAndRotation(dragData.originalPosition, newAngles);
                    };
                    System.Action<Undo.UndoData> undoOp = (data) => {
                        placeable.SetLookAtCamera(dragData.originalLookAtCamera);
                        // placeable.SetAngle(dragData.originalAngle);
                        placeable.SetPositionAndRotation(dragData.originalPosition, dragData.originalAngles);
                    };

                    Undo.World.WithUndo(
                        objectToPreserve: placeable,
                        actionToPerform: addOp,
                        onUndo: undoOp,
                        onRedo: addOp,
                        "Turn Sticker"
                    );
                }
            break;
        }
        currentAction = Action.None;


        // Selection
        if (!touchData.eventData.dragging)
        {

        bool hit = TryGetSelectableFromTouch(touchData, out var hitOnUp);
        if (Editing.Selection.HasSelection)
        {
            if (hitOnDown && hitOnUp == hitOnDown && hitOnDown.guid != Editing.Selection.GUID)
                Editing.Selection.Select(hitOnDown);
            else if (
                // hit nothing
                (!hitOnDown && !hitOnUp) || 
                // hit selected
                (hitOnUp && hitOnUp.guid == Editing.Selection.GUID)
            )
                Editing.Selection.Clear();
        }
        else
        {
            if (hitOnDown && hitOnUp == hitOnDown)
            {
                Editing.Selection.Select(hitOnDown);
            }
        }
        }

        // if touched something and not selected, select
        // if touched empty and selected, deselect
        // if touched selected, do nothing
        // if touched something and selected, deselect and select new
        // break;
        hitOnDown = null;
    }

    bool StartDragSelected(RectInputHandler.TouchData touchData)
    {
        Editing.Selection.TryGetSelectedPlaceable(out var placeable);
        Editing.Selection.TryGetSelectedInstantiatedObject(out var selectedTag);

        if (!(placeable is Room.StickerPlaceable))
        {
            currentAction = Action.None;
            return false;
        }
        // normal = Vector3.up;
        // if (placeable is Room.StickerPlaceable)
        // {
        //     if ((placeable as Room.StickerPlaceable).placeMode == Placement.PlaceMode.Sticker)
        //         normal = selectedTag.transform.forward;
        // }

        bool valid = false;
        // get point where we hit the sticker
        Vector3 stickerHitPointWorld = Vector3.zero;
        if (Editing.TryRaycastTouchToSticker(
            touchData.posLast,
            selectedTag.transform,
            out stickerHitPointWorld
        ))
            valid = true;
        else
            Debug.LogWarning("Failed to hit sticker");
        
        if (!valid)
            // fall back to hitting plane facing the sticker
            Editing.TryRaycastTouchToPlane(
                touchData.posLast, 
                out stickerHitPointWorld,
                height: selectedTag.transform.position.y
            );
        
        Editing.TryRaycastTouchToPlane(
            touchData.posLast, 
            out var planePos, 
            height: stickerHitPointWorld.y
            // normal: normal
        );
        Editing.TryRaycastTouchToPlane(
            touchData.posLast, 
            out var standingPlanePos,
            new Plane(Vector3.up, selectedTag.transform.position)
        );
        Editing.TryRaycastTouchToPlane(
            touchData.posLast, 
            out var stickerPlanePos,
            new Plane(selectedTag.transform.up, selectedTag.transform.position)
        );
        dragData = new DragData() {
            valid = valid,
            placeableGUID = placeable.guid,
            planePosOnDown = planePos,
            stickerPlanePosOnDown = stickerPlanePos,
            standingPlanePosOnDown = standingPlanePos,
            deltaToStickerOrigin = stickerHitPointWorld - selectedTag.transform.position,
            originalPosition = placeable.position,
            originalAngles = placeable.rotation,
            originalZOffsetStanding = (placeable as Room.StickerPlaceable).zOffsetStanding,
            originalZOffsetSticker = (placeable as Room.StickerPlaceable).zOffsetSticker,
            originalAngle = (placeable as Room.StickerPlaceable).GetAngle(),
            originalLookAtCamera = (placeable as Room.StickerPlaceable).lookAtCamera
        };
        return true;
    }

    void DragSelected(RectInputHandler.TouchData touchData, bool moveSelected = true)
    {
        if (!dragData.valid)
            return;

        Editing.Selection.TryGetSelectedPlaceable(out var placeable);
        Editing.Selection.TryGetSelectedInstantiatedObject(out var selectedTag);

        if (!(placeable is Room.StickerPlaceable))
            return;

        Editing.TryRaycastTouchToPlane(
            touchData.posLast, 
            out var planePos, 
            height: dragData.planePosOnDown.y
        );

        (placeable as Room.StickerPlaceable).SetPositionAndRotation(
            (dragData.planePosOnDown - dragData.deltaToStickerOrigin) + (planePos - dragData.planePosOnDown),
            placeable.rotation
        );

        return;

        // Editing.PlaceSticker(touchData, 
        //     placeable as Room.StickerPlaceable
        // );

        // var placeMode = (placeable as Room.StickerPlaceable).placeMode;

        // var placeValid = Editing.GetPlacePositionAndNormal(viewportPos, placeMode, out var position, out var normal, out var hitRenderer, out var hitScale);

        // if (!placeValid)
        //     return;

        // switch(placeMode)
        // {

        //     case Placement.PlaceMode.StandingSingle:
        //     {

        //     // Hit a surface at the bottom
        //     if (Editing.TryRaycastLevel(position + Vector3.up * 0.5f, Vector3.down, out var hit))
        //     {
        //         position = hit.point;
        //         normal = hit.normal;
        //     }
        //     var s = placeable.scale * hitScale;
        //     selectedTag.transform.position = position + normal * s *.5f;

        //     }
        //     break;

        //     case Placement.PlaceMode.Sticker:
        //     {
        //         selectedTag.transform.forward = -normal;
        //         selectedTag.transform.position = position;
        //     }
        //     break;
        // }
    }

    void DragSelectedY(RectInputHandler.TouchData touchData)
    {
        if (!dragData.valid)
            return;

        Editing.Selection.TryGetSelectedPlaceable(out var placeable);
        Editing.Selection.TryGetSelectedInstantiatedObject(out var selectedTag);

        if (!(placeable is Room.StickerPlaceable))
            return;

        Editing.TryRaycastTouchToPlane(
            touchData.posLast, 
            out var planePos, 
            new Plane(selectedTag.transform.forward, selectedTag.transform.position)
        );
        float sensitivity = .5f;
        
        (placeable as Room.StickerPlaceable).SetZOffset(
            dragData.originalZOffsetStanding + (planePos - dragData.planePosOnDown).y * sensitivity
        );
    }
    void TurnSelected(RectInputHandler.TouchData touchData)
    {
        if (!dragData.valid)
            return;

        Editing.Selection.TryGetSelectedPlaceable(out var placeable);
        Editing.Selection.TryGetSelectedInstantiatedObject(out var selectedTag);

        if (!(placeable is Room.StickerPlaceable))
            return;

        Editing.TryRaycastTouchToPlane(
            touchData.posLast, 
            out var planePos, 
            new Plane(Vector3.up, selectedTag.transform.position)
        );
        var vDown = (selectedTag.transform.position - dragData.standingPlanePosOnDown).normalized;
        vDown.y = 0;
        var v = (selectedTag.transform.position - planePos).normalized;
        v.y = 0;
        Debug.DrawLine(planePos, planePos + selectedTag.transform.up * .5f, Color.blue, .5f);
        Debug.DrawLine(selectedTag.transform.position, planePos, Color.blue, .5f);

        var diff = Vector3.SignedAngle(vDown, v, Vector3.up);

        // var angles = Quaternion.FromToRotation(Vector3.forward, new Vector3(v.x, 0, v.z).normalized).eulerAngles;

        var sticker = (placeable as Room.StickerPlaceable);
        
        if (sticker.lookAtCamera)
            sticker.SetLookAtCamera(false);

        // sticker.AddAngle(
        //     dragData.originalAngle + angle
        // );
        sticker.SetPositionAndRotation(dragData.originalPosition, dragData.originalAngles + new Vector3(0, diff, 0));
    }

    void TwistSelected(RectInputHandler.TouchData touchData)
    {
        // if (!dragData.valid)
        //     return;

        Editing.Selection.TryGetSelectedPlaceable(out var placeable);
        Editing.Selection.TryGetSelectedInstantiatedObject(out var selectedTag);

        if (!(placeable is Room.StickerPlaceable))
            return;

        Editing.TryRaycastTouchToPlane(
            touchData.posLast, 
            out var planePos,
            new Plane(selectedTag.transform.up, selectedTag.transform.position)
        );
        Debug.DrawLine(planePos, planePos + selectedTag.transform.up * .5f, Color.blue, .5f);
        var vDown = (selectedTag.transform.position - dragData.stickerPlanePosOnDown).normalized;
        vDown.y = 0;
        var v = (selectedTag.transform.position - planePos).normalized;
        v.y = 0;
        Debug.DrawLine(selectedTag.transform.position, planePos, Color.blue, .5f);
        var diff = Vector3.SignedAngle(vDown, v, Vector3.up);

        // var angles = Quaternion.FromToRotation(Vector3.forward, new Vector3(v.x, 0, v.z).normalized).eulerAngles;

        var sticker = (placeable as Room.StickerPlaceable);
        
        if (sticker.lookAtCamera)
            sticker.SetLookAtCamera(false);

        // sticker.AddAngle(
        //     dragData.originalAngle + angle
        // );
        sticker.SetPositionAndRotation(dragData.originalPosition, dragData.originalAngles + new Vector3(0, diff, 0));
    }

    List<SelectableTag> selectableCandidates = new List<SelectableTag>();

    bool TryGetSelectableFromTouch(RectInputHandler.TouchData touchData, out SelectableTag selectable)
    {
        selectable = null;
        selectableCandidates.Clear();
        if (Editing.TryRaycastTouchAll(touchData.posLast, out var hitCount))
        {
            var cam = WorldStudioMain.instance.camera;

            RaycastHit hit = new RaycastHit();
            for(int i = 0; i < hitCount; i++)
            {
                hit = Editing.Hits[i];
                if (hit.collider.tag == Editing.TAG_SKY) continue;
                if (hit.collider.tag == Editing.TAG_LEVEL) continue;

                if (WorldStudioMain.IS_WORKSHOP)
                {
                    if (hit.collider.tag == Editing.TAG_PROP) continue;
                    if (hit.collider.tag == Editing.TAG_LEVEL) continue;

                    var xz = new Vector3(hit.collider.transform.position.x, 0, hit.collider.transform.position.z);
                    if (xz.magnitude > CameraAndInputManager.CAMERA_CONSTRAINT_RADIUS_XZ * 1.1f)
                        continue;
                }

                if (!Editing.Selection.TryGetSelectableTag(hit.transform, out var s))
                    continue;
                
                selectableCandidates.Add(s);
                
            }

            selectableCandidates.Sort((selectable1, selectable2) => {
                float distance1 = Vector3.Distance(selectable1.transform.position, cam.transform.position);
                float distance2 = Vector3.Distance(selectable2.transform.position, cam.transform.position);
                return distance1.CompareTo(distance2);
            });

            if (selectableCandidates.Count > 0)
            {
                int candidateI = 0;

                int currentI = selectableCandidates.FindIndex((s) => {
                    return s.guid == Editing.Selection.GUID;
                });
                if (currentI != -1)
                {
                    candidateI = currentI + 1;
                    if (candidateI >= selectableCandidates.Count)
                        candidateI = 0;
                }
                selectable = selectableCandidates[candidateI];
            }

            // if (selectable is StickerTag)
            //     return Editing.ReadStickerAlpha(hit, (selectable as StickerTag));
            
            selectableCandidates.Clear();
            return selectable != null;
        }
        selectableCandidates.Clear();
        return false;
    }

    void OnDrawGizmos()
    {
        if (Editing.Selection.HasSelection)
            return;
        
        if (!Editing.Selection.TryGetSelectedInstantiatedObject(out var selectedObject))
            return;

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(selectedObject.transform.position, 2f);
        Debug.DrawLine(CameraAndInputManager.Instance.camera
        .transform.position, selectedObject.transform.position, Color.blue);

        Gizmos.DrawWireSphere(dragData.planePosOnDown, 0.1f);
        Gizmos.DrawLine(dragData.planePosOnDown, dragData.deltaToStickerOrigin);

        Gizmos.color = Color.white;
    }

}
}