using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Splines;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
using AnimationBrushDescriptor = SplineFactory.AnimationBrushDescriptor;
using RuntimeAnimationBrush = SplineFactory.RuntimeAnimationBrush;

public class EditorBrush : EditorBase
{
    [SerializeField]
    RuntimeAnimationBrush _currentBrush;
    RuntimeAnimationBrush CurrentBrush { get { return _currentBrush; } }

    float Size { get { return Mathf.Lerp(sizeRange.x, sizeRange.y,size); }}

    [Range(0,1)] public float size = 1f;
    public Vector2 sizeRange = new Vector2(0.05f, 4);

    public Transform cursor;
    public Slider sliderSize;
    // public AnimationsList animationsList;

    internal SplineFactory.SplineSettings.PlaceType PlaceType;
    internal SplineFactory.SplineSettings.SurfaceMode SurfaceMode;

    internal Placement.Size placingSize { get {
        return WorldStudioMain.instance.viewManager.GetView<EditView>().placingSize;
        // if (Animation != null)
            // return Animation.settings.placement.size;
    }}

    float KnotDistance { get { return _currentBrush != null ? _currentBrush.descriptor.splineSettings.minKnotDistance : 0; }}

    string brushGUID;

    static public EditorBrush Instance;
    void OnEnable()
    {
        Instance = this;
    }

    void Start()
    {
        sliderSize.value = size;

        // animationsList.SetFilterAll();
        // animationsList.OnAnimationSelected += (guid) => {
        //     Debug.Log("Selected animation " + guid);
        //     ChangeBrush(guid);
        // };
    }

    override internal void Show()
    {
        // animationsList.OnShow();

        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown += OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove += OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp += OnTouchUp;
    }
    override internal void Hide()
    {
        // animationsList.OnHide();

        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown -= OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove -= OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp -= OnTouchUp;
    }

    RaycastHit[] raycastHits;
    void OnTouchDown(RectInputHandler.TouchData touchData)
    {
        WorldStudio.ShowTouches.Drawing = true;

        if (string.IsNullOrEmpty(brushGUID))
            return;
        
        if (touchData.fingersOnTouch > 1)
        {
            if (_currentBrush != null)
            {
                _currentBrush.Destroy();
                _currentBrush = null;
            }
            return;
        }

        if (!Editing.TryRaycastTouch(touchData.posLast, out var position, out var normal, out var renderer,
            Editing.Tags.Level //| Editing.Tags.Prop
        ))
            return;

        cursor.gameObject.SetActive(true);

        cursor.position = position;
        cursor.up = normal;
        
        _currentBrush = CreateBrush();

        CurrentBrush.Instantiate(out var tag);
        CurrentBrush.AddKnot(cursor.position, cursor.rotation);
    }
    void OnTouchMove(RectInputHandler.TouchData touchData)
    {
        if (string.IsNullOrEmpty(brushGUID))
            return;

        if (touchData.fingersOnTouch > 1 || touchData.fingersLast > 1)
        {
            if (_currentBrush != null)
            {
                _currentBrush.Destroy();
                _currentBrush = null;
            }
            return;
        }

        if (_currentBrush == null)
            return;
            
        if (!Editing.TryRaycastTouch(touchData.posLast, out var position, out var normal, out var renderer,
            Editing.Tags.Level// | Editing.Tags.Prop
        ))
            return;

        cursor.position = position;
        cursor.up = normal;

        var lastPos = CurrentBrush.GetLastKnotPositionInWorld();
        
        // maybe place next point
        var d = Vector3.Distance(lastPos, position);
        if (d > KnotDistance)
        {
            CurrentBrush.AddKnot(cursor.position, cursor.rotation);
        } 
    }
    void OnTouchUp(RectInputHandler.TouchData touchData)
    {
        WorldStudio.ShowTouches.Drawing = false;

        cursor.gameObject.SetActive(false);

        if (string.IsNullOrEmpty(brushGUID))
            return;

        if (CurrentBrush == null)
            return;
        
        if (touchData.fingersOnTouch > 1 || touchData.fingersLast > 1)
        {
            _currentBrush.Destroy();
            _currentBrush = null;
            return;
        }

        CurrentBrush.End();

        if (CurrentBrush.Knots < 2)
        {
            // force sticker
            if (WorldStudioMain.IS_WORKSHOP)
            {
                var placeMode = SurfaceMode == SplineFactory.SplineSettings.SurfaceMode.Standing ? Placement.PlaceMode.StandingSingle : Placement.PlaceMode.Sticker;

                var mgr = WorldStudioMain.instance.viewManager as ViewManager;
                (mgr.references as ViewReferences).addSticker.editor.ForceSticker(touchData, brushGUID, placeMode);
            }
            CurrentBrush.Destroy();
            return;
        }

        var placeable = Room.BrushPlaceable.FromBrush(CurrentBrush);
        var instantiated = _currentBrush;

        System.Action<Undo.UndoData>doOp = (data) => {
            RoomFactory.CurrentEditable.Room.AddBrush(placeable);
        };
        System.Action<Undo.UndoData> undoOp = (data) => {
            RoomFactory.CurrentEditable.Room.RemoveBrush(placeable.guid);
        };

        Undo.World.WithUndo(
            objectToPreserve: placeable,
            actionToPerform: doOp,
            onUndo: undoOp,
            onRedo: doOp,
            label: "Draw", targetGUID: placeable.guid
        );

        CurrentBrush.Destroy();
        _currentBrush = null;
    }

    internal void ChangeBrush(string animGUID)
    {
        if (string.IsNullOrEmpty(animGUID))
        {
            Debug.Log("Empty anim guid");
            return;
        }
        brushGUID = animGUID;
    }

    internal RuntimeAnimationBrush CreateBrush()
    {
        var descriptor = new AnimationBrushDescriptor(brushGUID);
        descriptor.splineSettings.placeType = PlaceType;
        descriptor.splineSettings.surfaceMode = SurfaceMode;
        descriptor.splineSettings.size = Placement.GetSize(placingSize);
        return new RuntimeAnimationBrush(descriptor);
    }

    // GUI
    // public void SetSize(float d) => size = d;
    // public void SetPlaceTypeStanding() => CurrentAnimationBrushDescriptor.splineSettings.splineType = SplineFactory.SplineSettings.SplineType.StandingSpline;
    // public void SetPlaceTypeOnSurface() => CurrentAnimationBrushDescriptor.splineSettings.splineType = SplineFactory.SplineSettings.SplineType.OnSurfaceSpline;

}
}