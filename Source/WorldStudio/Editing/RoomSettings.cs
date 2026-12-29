using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using DoodleStudio95;

namespace DoodleStudioWorld.WorldStudio
{
public class RoomSettings : EditorBase
{
    public void SetPlayerStart()
    {
        RoomFactory.CurrentEditable.Room.descriptor.playerStartPosition = Player.Instance.GetWalkerPosition();
        RoomFactory.CurrentEditable.Room.descriptor.playerStartRotation = Player.Instance.GetWalkerRotation();
    }

}
}