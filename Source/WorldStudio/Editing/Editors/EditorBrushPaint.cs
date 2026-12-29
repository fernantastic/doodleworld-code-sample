using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Splines;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
using AnimationBrushDescriptor = SplineFactory.AnimationBrushDescriptor;
using RuntimeAnimationBrush = SplineFactory.RuntimeAnimationBrush;

public class EditorBrushPaint : EditorBase
{
    float Size { get { return Mathf.Lerp(sizeRange.x, sizeRange.y,size); }}

    [Range(0,1)] public float size = 1f;
    public Vector2 sizeRange = new Vector2(0.05f, 4);

    internal SplineFactory.SplineSettings.PlaceType PlaceType;
    internal SplineFactory.SplineSettings.SurfaceMode SurfaceMode;

    internal Placement.Size placingSize { get {
        return WorldStudioMain.instance.viewManager.GetView<EditView>().placingSize;
        // if (Animation != null)
            // return Animation.settings.placement.size;
    }}

    string brushGUID { get { 
        return WorldStudioMain.instance.viewManager.GetView<EditView>().BrushGUID;
    }}

    override internal void Show()
    {
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown += OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove += OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp += OnTouchUp;
    }
    override internal void Hide()
    {
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown -= OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove -= OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp -= OnTouchUp;
    }

    Drawing.DrawingState drawingState = new Drawing.DrawingState();
    Vector3 lastPosition;

    void OnTouchDown(RectInputHandler.TouchData touchData)
    {
        WorldStudio.ShowTouches.Drawing = true;

        if (string.IsNullOrEmpty(brushGUID))
            return;
        
        if (touchData.fingersOnTouch > 1)
        {
            return;
        }

        // if (!Editing.TryRaycastTouch(touchData.posLast, out var position, out var normal, out var renderer,
        //     Editing.Tags.Level //| Editing.Tags.Prop
        // ))
        //     return;

        Paint(PaintState.Start, touchData);
    }
    void OnTouchMove(RectInputHandler.TouchData touchData)
    {
        if (string.IsNullOrEmpty(brushGUID))
            return;

        if (touchData.fingersOnTouch > 1 || touchData.fingersLast > 1)
        {
            return;
        }

        // if (!Editing.TryRaycastTouch(touchData.posLast, out var position, out var normal, out var renderer,
        //     Editing.Tags.Level// | Editing.Tags.Prop
        // ))
        //     return;
        
        
        Paint(PaintState.Paint, touchData);

    }
    void OnTouchUp(RectInputHandler.TouchData touchData)
    {
        WorldStudio.ShowTouches.Drawing = false;

        if (string.IsNullOrEmpty(brushGUID))
            return;

        
        if (touchData.fingersOnTouch > 1 || touchData.fingersLast > 1)
        {
            return;
        }

        Paint(PaintState.Stop, touchData);
    }

    enum PaintState { Start, Paint, Stop }
    DrawViewState drawViewState = DrawViewState.DEFAULT;
    Vector2 posPrevious;
    
    void Paint(PaintState state, RectInputHandler.TouchData touchData)
    {
        var CurrentDrawableAnimation = RoomLoader.Instance.PaintableEnvironment;
        int CurrentKeyframe = 0;

        // inject touchdata pos from position
        var quad = RoomLoader.Instance.envRenderer.transform;
        var quadSize = quad.localScale.x / 2;
        Editing.TryRaycastTouchToPlane(touchData.posLast, out var position, quad.position.y);
        var p = quad.InverseTransformPoint(position);
        var quadPoint = new Vector2(p.x / quadSize + 0.5f, p.z / quadSize + 0.5f);
        quadPoint.x = 1 - quadPoint.x;
        quadPoint.y = 1 - quadPoint.y;

        drawViewState.primaryColor = Color.red;
        if (Input.GetKey(KeyCode.LeftShift))
            drawViewState.primaryColor = Color.clear;

        drawViewState.brushToolSettings.brushSize = System.Array.IndexOf(System.Enum.GetNames(typeof(Placement.Size)), placingSize.ToString());

        drawViewState.currentTool = DrawViewState.Tool.Brush;
        // drawViewState.bucketToolSettings.floodType = BucketTool.FloodType.Growing;


        if (state == PaintState.Start)
        {
            // CurrentDrawableAnimation.RegisterUndo(
            //     Undo.Doodle, 
            //     storeEntireAnimation: true,
            //     keyframeIndex: CurrentKeyframe, 
            //     label: "Draw"
            // );
            drawingState.OnStartedDrawing(
                fingerId: touchData.fingerId
            );
            posPrevious = quadPoint;
        }

        if (state == PaintState.Start || state == PaintState.Paint)
        {
            drawingState.Draw(
                fingerId: touchData.fingerId,

                posPrevious: posPrevious,
                posLast: quadPoint,

                state: drawViewState, 
                animSrc: CurrentDrawableAnimation, 
                keyframe: CurrentKeyframe, 
                mouseDown: true
            );
        }

        if (state == PaintState.Stop)
        {
            drawingState.OnStoppedDrawing(
                fingerId: touchData.fingerId,
                out var drewOnMultipleFrames
            );

            // CurrentDrawableAnimation.PushUndo();
        }

        posPrevious = quadPoint;
    }

    internal void ChangeBrush(string animGUID)
    {

    }
}
}