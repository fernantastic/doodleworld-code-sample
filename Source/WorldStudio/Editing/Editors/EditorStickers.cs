using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Animations;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
using Animation = DoodleStudio.Animation;
public class EditorStickers : EditorBase
{
    [Range(0,1)] public float size = 1f;
    public Vector2 sizeRange = new Vector2(0.05f, 4);
    [Range(0,1)] public float distance = 1;
    public Vector2 distanceRange = new Vector2(1, 100);
    public AnimationCurve distanceCurve = AnimationCurve.Linear(0,0,1,1);
    public AnimationCurve textureTilingCurve = AnimationCurve.Linear(0,0,1,1);

    public Slider sliderDistance;
    public Slider sliderSize;

    PaintableTag targetPaintable;

    bool BrushAllowed {get { return !string.IsNullOrEmpty(brushGUID) && placeMode != Placement.PlaceMode.Texture; } }
        
    string brushGUID;
    // Animation Animation { get { 
    //     if (!string.IsNullOrEmpty(brushGUID) && AnimationFactory.HasAsset(brushGUID))
    //         return AnimationFactory.Get(brushGUID).Animation;
    //     return null;
    // }}

    internal Placement.PlaceMode placeMode = Placement.PlaceMode.StandingSingle;
    // Placement.PlaceMode placing { get {
    //     if (Animation != null)
    //         return Animation.settings.placement.placeMode;
    //     return Placement.PlaceMode.None;
    // }}
    internal Placement.Size placingSize { get {
        return WorldStudioMain.instance.viewManager.GetView<EditView>().placingSize;
        // if (Animation != null)
            // return Animation.settings.placement.size;
    }}

    Room.StickerPlaceable placeable;
    Vector3 dragStart;
    bool dragging;

    void Start()
    {
        sliderDistance.value = distance;
        sliderSize.value = size;
    }

    override internal void Show()
    {
        // animationsList.OnAnimationSelected += ChangeBrush;
        // animationsList.OnAnimationDraggedOut += OnAnimationDraggedOut;
        // animationsList.OnAnimationDraggedEnd += OnAnimationDraggedEnd;
        // animationsList.OnAnimationDragCancel += OnAnimationDragCancel;

        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown += OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove += OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp += OnTouchUp;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onBeginDrag += OnBeginDrag;
    }
    override internal void Hide()
    {
        // StickerBrush.gameObject.SetActive(false);

        // animationsList.OnAnimationSelected -= ChangeBrush;
        // animationsList.OnAnimationDraggedOut -= OnAnimationDraggedOut;
        // animationsList.OnAnimationDraggedEnd -= OnAnimationDraggedEnd;
        // animationsList.OnAnimationDragCancel-= OnAnimationDragCancel;

        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown -= OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove -= OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp -= OnTouchUp;
    }

    RaycastHit[] raycastHits;
    void OnTouchDown(RectInputHandler.TouchData touchData)
    {
        if (touchData.fingersOnTouch > 1)
        {
            // StickerBrush.gameObject.SetActive(false);
            return;
        }

        NewPlaceable();

        dragging = false;

        HandlePreview(touchData);

        if (BrushAllowed)
            dragStart = placeable.position;
        
    }
    void OnBeginDrag(RectInputHandler.TouchData touchData)
    {
        dragging = true;
    }
    void OnTouchMove(RectInputHandler.TouchData touchData)
    {
        if (touchData.fingersOnTouch > 1 || touchData.fingersLast > 1)
        {
            return;
        }

        HandlePreview(touchData);
    }
    void OnTouchUp(RectInputHandler.TouchData touchData)
    {
        if (touchData.fingersOnTouch > 1)
        {
            return;
        }
        if (targetPaintable)
            targetPaintable.ClearPreview();

        Place();

        targetPaintable = null;
        // StickerBrush.gameObject.SetActive(false);
        placeable = null;
    }

    void HandlePreview(RectInputHandler.TouchData touchData)
    {
        switch(placeMode)
        {
            // case PlaceType.FromCamera:
            // _brush.transform.position = position;
            // _brush.transform.forward = cam.transform.forward;
            // _brush.transform.localScale = new Vector3(_brushAspect, 1, 1) * frustumHeight * size;

            // break;

            case Placement.PlaceMode.StandingSingle:
            
            Editing.PlaceSticker(touchData, placeable, alignToCamera: true, rotateFromCursor: dragging, prevPos: dragStart);

            break;
            case Placement.PlaceMode.Sticker:

            Editing.PlaceSticker(touchData, placeable, alignToCamera: false);

            break;
            case Placement.PlaceMode.Texture:
            {
            
            if (Editing.TryRaycastTouch(touchData.posLast, out var pos, out var renderer, mask: Editing.Tags.Level | Editing.Tags.Prop) &&
                renderer.TryGetComponent<PaintableTag>(out var paintable))
            {
                if (paintable != targetPaintable)
                {
                    OnPaintableChanged(paintable);
                }
            }
            }

            break;
        }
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

        // StickerBrush.gameObject.SetActive(false);
        OnPaintableChanged(null);
    }

    internal void ChangeBrush(string guid)
    {
        if (string.IsNullOrEmpty(guid))
        {
            brushGUID = null;
            return;
        }
        brushGUID = guid;
        // StickerBrush.SetAnimation(guid);

    }

    void OnPaintableChanged(PaintableTag paintable)
    {
        if (targetPaintable && targetPaintable != paintable)
            targetPaintable.ClearPreview();

        if (paintable)
            paintable.PreviewAnimation(brushGUID, Placement.GetTiledTextureSize(placingSize));

        targetPaintable = paintable;
    }

    void NewPlaceable()
    {
        if (BrushAllowed)
        {
            placeable = Room.StickerPlaceable.DEFAULT;
            placeable.flipMode = Placement.FlipMode.None;
            placeable.lookAtCamera = false;
            placeable.animationGUID = brushGUID;

            placeable.placeMode = placeMode;
            placeable.scale = Placement.GetSize(placingSize);
            placeable.Instantiate();
        }
    }

    internal void ForceSticker(RectInputHandler.TouchData touchData, string guid, Placement.PlaceMode placeMode)
    {
        var prevPlaceMode = this.placeMode;
        ChangeBrush(guid);
        this.placeMode = placeMode;
        NewPlaceable();
        HandlePreview(touchData);
        Place();
        targetPaintable = null;
        placeable = null;
        this.placeMode = prevPlaceMode;
    }

    void Place()
    {
        if (string.IsNullOrEmpty(brushGUID))
            return;

        if (placeMode == Placement.PlaceMode.Texture)
        {
            if (targetPaintable)
            {
                var doPaintOp = new Room.PaintObjectOperation(
                    animGUID: brushGUID, 
                    paintableGUID: targetPaintable.guid, 
                    tiledTextureSize: Placement.GetTiledTextureSize(placingSize),
                    parentPropGUID: targetPaintable.GetParentPropGUID()
                );
                System.Action<Undo.UndoData>doOp = (data) => {
                    RoomFactory.CurrentEditable.Room.AddPaintObjectOp(doPaintOp);
                };
                var undoPaintOp = new Room.PaintObjectOperation(
                    animGUID: targetPaintable.LoadedGUID, 
                    paintableGUID: targetPaintable.guid, 
                    tiledTextureSize: targetPaintable.LoadedTextureSize,
                    parentPropGUID: targetPaintable.GetParentPropGUID()
                );
                System.Action<Undo.UndoData> undoOp = (data) => {
                    RoomFactory.CurrentEditable.Room.AddPaintObjectOp(undoPaintOp);
                };

                Undo.World.WithUndo(
                    objectToPreserve: null,
                    actionToPerform: doOp,
                    onUndo: undoOp,
                    onRedo: doOp,
                    label: "Paint Object"
                );
            }
        } else {

            var p = new Room.StickerPlaceable(placeable);

            System.Action<Undo.UndoData> doOp = (data) => {
                RoomFactory.CurrentEditable.Room.AddSticker(p, instantiate: data.isRedo);
            };
            System.Action<Undo.UndoData> undoOp = (data) => {
                RoomFactory.CurrentEditable.Room.RemoveSticker(p.guid);
            };

            Undo.World.WithUndo(
                objectToPreserve: p,
                actionToPerform: doOp,
                onUndo: undoOp,
                onRedo: doOp,
                label: "Add Sticker"
            );

        }
    }

    // GUI
    public void SetSize(float d) => size = d;
    public void SetDistance(float d) => distance = d;

    // public void SetPlaceTypeFromCamera() => placing = PlaceType.FromCamera;
    // public void SetPlaceTypeStanding() => placing = PlaceType.Standing;
    // public void SetPlaceTypeOnSurface() => placing = PlaceType.OnSurface;
    // public void SetPlaceTypeAsTexture() => placing = PlaceType.AsTexture;

    
}
}