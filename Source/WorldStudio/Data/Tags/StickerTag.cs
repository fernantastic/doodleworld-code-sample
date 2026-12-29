using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

namespace DoodleStudioWorld.WorldStudio
{
    // Tags an object as a sticker that can be moved or erased
public class StickerTag : SelectableTag
{
    // internal string guid;
    internal SimpleDoodlePlayer player;

    internal Transform Quad { get { return player.MeshRenderer.transform; } }

    internal void PlaceQuad(Placement.PlaceMode placeMode, float zOffset)
    {
        if(placeMode == Placement.PlaceMode.StandingSingle)
        {
            Quad.localPosition = Vector3.up * (.5f + zOffset);
            Quad.localEulerAngles = Vector3.zero;
        } else {
            // sticker
            Quad.localPosition = Vector3.forward * zOffset;
            Quad.localEulerAngles = new Vector3(-90,0,0);
        }
    }

    internal void SetAnimation(string animationGUID)
    {
        player.SetAnimation(animationGUID);
    }

    internal void SetTRS(Vector3 position, Vector3 angles, float size)
    {
        transform.position = position;
        transform.rotation = Quaternion.Euler(angles);
        SetSize(size);
    }
    internal void SetSize(float size)
    {
        transform.localScale = Vector3.one * size;
    }
    internal void SetFlipped(Placement.FlipMode flipMode)
    {
        player.flippedX = flipMode == Placement.FlipMode.Horizontal || flipMode == Placement.FlipMode.Both;
        player.flippedY = flipMode == Placement.FlipMode.Vertical || flipMode == Placement.FlipMode.Both;
    }
    internal void SetLookAt(bool lookAt, Placement.PlaceMode placeMode)
    {
        player.lookAtCamera = lookAt;
    }

}
}