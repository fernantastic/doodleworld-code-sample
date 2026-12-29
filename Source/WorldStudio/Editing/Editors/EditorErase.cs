using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Animations;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
public class EditorErase : EditorBase
{
    string hitStickerGUID;
    string hitPropGUID;

    void Start()
    {
        hitStickerGUID = null;
        hitPropGUID= null;
    }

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

    void OnTouchDown(RectInputHandler.TouchData touchData)
    {
        HandleHitGUIDs(touchData.posLast);
    }
    void OnTouchMove(RectInputHandler.TouchData touchData)
    {
        HandleHitGUIDs(touchData.posLast);
    }
    void OnTouchUp(RectInputHandler.TouchData pointerData)
    {
        Erase();
    }

    void HandleHitGUIDs(Vector2 viewportPos)
    {
        hitStickerGUID = null;
        hitPropGUID = null;

        if (Editing.TryRaycastTouch(viewportPos, 
            (hit) => {
                return
                    (hit.collider.tag == Editing.TAG_STICKER
                    && hit.transform.TryGetComponent<StickerTag>(out var sticker) &&
                    Editing.ReadStickerAlpha(hit, sticker)
                    )

                    ||

                    (hit.collider.tag == Editing.TAG_PROP)
                ;
            }, out RaycastHit hit))
        {
            if (hit.transform.TryGetComponent<StickerTag>(out var sticker))
            {
                hitStickerGUID = sticker.guid;
                return;
            }
            if (hit.transform.TryGetComponent<PaintableTag>(out var p))
            {
                hitPropGUID = p.GetParentPropGUID();
                return;
            }
        }
    }

    void Erase()
    {
        if (!string.IsNullOrEmpty(hitStickerGUID))
        {
            // Erase sticker

            if (!RoomFactory.CurrentEditable.Room.TryGetSticker(hitStickerGUID, out var placeable))
                return;

            System.Action<Undo.UndoData>doOp = (data) => {
                RoomFactory.CurrentEditable.Room.RemoveSticker(placeable.guid);
            };
            System.Action<Undo.UndoData> undoOp = (data) => {
                RoomFactory.CurrentEditable.Room.AddSticker(placeable);
            };

            Undo.World.WithUndo(
                objectToPreserve: placeable,
                actionToPerform: doOp,
                onUndo: undoOp,
                onRedo: doOp,
                "Erase Sticker"
            );

        }
        else if (!string.IsNullOrEmpty(hitPropGUID))
        {
            // Erase prop

            if (!RoomFactory.CurrentEditable.Room.TryGetProp(hitPropGUID, out var placeable))
                return;

            System.Action<Undo.UndoData>doOp = (data) => {
                RoomFactory.CurrentEditable.Room.RemoveProp(placeable.guid);
            };
            System.Action<Undo.UndoData> undoOp = (data) => {
                RoomFactory.CurrentEditable.Room.AddProp(placeable);
            };

            Undo.World.WithUndo(
                objectToPreserve: placeable,
                actionToPerform: doOp,
                onUndo: undoOp,
                onRedo: doOp,
                "Erase Prop"
            );
        }

        hitStickerGUID = null;
        hitPropGUID = null;
    }

}
}