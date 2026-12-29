using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using DoodleStudio95;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
public class EditorDraw : EditorBase
{
    public RaycastCursor cursor;
    public Renderer quad;

    public float size = 1f;
    [Range(0,1)] public float distance = 1;
    public Vector2 distanceRange = new Vector2(1, 100);
    public AnimationCurve distanceCurve = AnimationCurve.Linear(0,0,1,1);

    MaterialPropertyBlock mpr;
    Transform focusObject;
    
    Drawing.DrawingState drawingState = new Drawing.DrawingState();

    void Start()
    {
        mpr = new MaterialPropertyBlock();
    }

    override internal void Show()
    {
        if (!DoodleStudio.DoodleStudioMain.instance)
            return;
        DoodleStudio.DoodleStudioMain.instance.SetCanvasVisible(true);
        WorldStudio.WorldStudioMain.instance.cameraAndInput.ShowTouchControls(false);

        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown += OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove += OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp += OnTouchUp;
    }
    override internal void Hide()
    {
         if (!DoodleStudio.DoodleStudioMain.instance)
            return;
        DoodleStudio.DoodleStudioMain.instance.SetCanvasVisible(false);
        DoodleStudio.DoodleStudioMain.instance.viewManager.GetView<DrawView>().SetGUIDrawingVisible(true);

        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown -= OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove -= OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp -= OnTouchUp;
    }

    RaycastHit[] raycastHits;
    Vector2 posPrevious;
    void OnTouchDown(RectInputHandler.TouchData touchData)
    {
        if (!quad.gameObject.activeSelf)
            return;
        
        if (RaycastQuad(touchData, out var pos))
        {
            var view = DoodleStudioMain.instance.viewManager.GetView<DrawView>();
            var keyframe = view.Player.CurrentKeyframe;
            
            view.CurrentDrawableAnimation.RegisterUndo(
                Undo.Doodle, 
                storeEntireAnimation: true,
                keyframeIndex: keyframe, 
                label: "Draw"
            );

            drawingState = new Drawing.DrawingState();
            
            touchData.posLast = touchData.posPrevious = pos;

            drawingState.OnStartedDrawing(fingerId: touchData.fingerId);
            drawingState.Draw(
                fingerId: touchData.fingerId,
                posPrevious: pos, posLast: pos,
                state: view.State, animSrc: view.CurrentDrawableAnimation,
                keyframe: keyframe, 
                mouseDown: true
            );

            posPrevious = pos;
        }
    }
    void OnTouchMove(RectInputHandler.TouchData touchData)
    {
        if (!quad.gameObject.activeSelf || drawingState == null)
            return;

        if (RaycastQuad(touchData, out var pos))
        {
            var view = DoodleStudioMain.instance.viewManager.GetView<DrawView>();
            var keyframe = view.Player.CurrentKeyframe;
            
            touchData.posPrevious = posPrevious;
            touchData.posLast = pos;

            drawingState.Draw(
                fingerId: touchData.fingerId,
                posPrevious: posPrevious, posLast: pos,
                state: view.State, animSrc: view.CurrentDrawableAnimation,
                keyframe: keyframe, 
                mouseDown: true
            );

            posPrevious = pos;
        }
    }
    void OnTouchUp(RectInputHandler.TouchData touchData)
    {
        if (!quad.gameObject.activeSelf)
            return;

        touchData.posLast = touchData.posPrevious = posPrevious;

        drawingState.OnStoppedDrawing(
            fingerId: touchData.fingerId,
            out var drewOnMultipleFrames
        );

    }

    bool RaycastQuad(RectInputHandler.TouchData touchData, out Vector2 pos)
    {
        pos = Vector2.zero;

        var cam = WorldStudio.WorldStudioMain.instance.camera;
        var ray = cam.ViewportPointToRay(touchData.posLast);

        var plane = new Plane(quad.transform.forward, quad.transform.position);

        if (plane.Raycast(ray, out var enter))
        {
            var p = ray.GetPoint(enter);
            var lp = quad.transform.InverseTransformPoint(p);
            pos = new Vector2(
                (lp.x + .5f),
                (lp.y + .5f)
            );
            return true;
        }
        
        if (quad.GetComponent<Collider>().Raycast(ray, out var hitInfo, float.MaxValue))
        {
            pos = hitInfo.textureCoord;
            return true;
        }
        return false;
        
        // for(int i = 0; i < Physics.RaycastNonAlloc(ray, raycastHits, float.MaxValue); i++)
        // {
        //     var hit = raycastHits[i];
        //     var go = hit.collider.gameObject;
        //     if (go != quad)
        //         continue;
            
        //     pos = hit.textureCoord;
        //     return true;
        // }
    }

    void Update()
    {
        var view = DoodleStudio.DoodleStudioMain.instance.viewManager.GetView<DrawView>();

        // Texture
        AnimationFactory.RuntimeAsset.EditableFrame frame;
        if (view.CurrentDrawableAnimation.TryGetEditableFrame(view.Player.CurrentKeyframe, out frame))
        {
            var texture = frame.Texture;
            if (texture)
            {
                quad.GetPropertyBlock(mpr);
                mpr.SetTexture("_MainTex", texture);
                quad.SetPropertyBlock(mpr);
            }
        }

        // Position drawing quad
        if (focusObject != null)
        {
            quad.transform.position = focusObject.transform.position;
            quad.transform.rotation = focusObject.transform.rotation;
            quad.transform.localScale = focusObject.transform.localScale;
        } 
        else 
        {
            var d = Mathf.Lerp(distanceRange.x, distanceRange.y, distanceCurve.Evaluate(distance));
            
            var cam = CameraAndInputManager.Instance.camera;
            quad.transform.position = cam.ViewportPointToRay(view.GetViewportCenter()).GetPoint(d);
            var frustumHeight = 2.0f * d * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            quad.transform.localScale = new Vector3(view.GetViewportAspect(), 1, 1) * frustumHeight * size;
            quad.transform.forward = cam.transform.forward;
        }

    }

    internal void SetWorldDrawing(bool on)
    {
        quad.gameObject.SetActive(on);
    }

    public void SetDistance(float d) => distance = d;
    public void SetToMinimumDistance() => distance = 0;

    public void SetFocus(Transform focusObject)
    {
        this.focusObject = focusObject;
    }

    public void PlaceDrawing()
    {
        var drawable = AnimationFactory.CurrentDrawableAnimation;

        if (drawable == null)
        {
            Debug.LogWarning("Tried to place an animation but no drawable animation assigned", this);
            return;
        }

        var placeMode = Placement.PlaceMode.StandingSingle;
        drawable.Animation.settings.placement.placeMode = placeMode;

        var guid = drawable.GUID;

        System.Action placeOp = () => {
            var placeable = Room.StickerPlaceable.FromObject(guid, quad.transform, placeMode, Placement.FlipMode.None);

            System.Action<Undo.UndoData>doOp = (data) => {
                RoomFactory.CurrentEditable.Room.AddSticker(placeable);
            };
            System.Action<Undo.UndoData> undoOp = (data) => {
                RoomFactory.CurrentEditable.Room.RemoveSticker(placeable.guid);
            };

            Undo.World.WithUndo(
                objectToPreserve: placeable,
                actionToPerform: doOp,
                onUndo: undoOp,
                onRedo: doOp,
                "Add Sticker"
            );
        };

        if (!AnimationFactory.Files.FileIsLoadedAndExists(drawable.GUID))
        {
            Debug.Log("Not saved, saving");
            // We need to wait for assets to refresh after we save before we place it
            drawable.SaveToFile(refreshAfterSave: true, onComplete: success => {
                if (success)
                    placeOp.Invoke();
            });
        } else {
            placeOp.Invoke();
        }
        
    }

    
}
}