using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
using CameraType = Room.RoomDescriptor.CameraType;

[System.Serializable]
public class RoomSettingsView : View
{
    System.Action OnViewOpen;

    override internal void AssignListeners()
    {
        var r = references.roomSettings;

        r.closeArea.GetComponent<Button>().onClick.AddListener(CloseTemp);

        var close = new UIButton( 
            root: r.closeButton,
            tooltipLabel: "Close",
            onClicked: CloseTemp
        );

        new UIButton(
            root: r.updatePlayerPos,
            () => {
                RoomLoader.Instance.SetPlayerPosition();
            }
        );
        var sunlight = new UIToggle(
            root: r.sunlight,
            tooltipLabel: "Toggle Sunlight",
            onToggled: (on) => {
                RoomFactory.CurrentEditable.Room.descriptor.sunlightDisabled = !on;
                RoomLoader.Instance.SetSunlight(on);
                Tooltip.Show(on ? "Sunlight On" : "Sunlight Off");
            }
        );
        OnViewOpen += () => {
            var room = RoomFactory.CurrentEditable.Room;
            sunlight.SetOn(!room.descriptor.sunlightDisabled);
        };
        var playerLight = new UIToggle(
            root: r.playerLight,
            tooltipLabel: "Toggle Sunlight",
            onToggled: (on) => {
                RoomFactory.CurrentEditable.Room.descriptor.playerLightEnabled = on;
                RoomLoader.Instance.SetPlayerLight(on);
                Tooltip.Show(on ? "Flashlight On" : "Flashlight Off");
            }
        );
        OnViewOpen += () => {
            var room = RoomFactory.CurrentEditable.Room;
            playerLight.SetOn(room.descriptor.playerLightEnabled);
        };

        var cam = new UIButtonWithText(
            root: r.cameraType,
            tooltipLabel: "Cycle Camera",
            onClicked: (text) => {
                
            RoomFactory.CurrentEditable.Room.descriptor.cameraType = CycleCameraType(RoomFactory.CurrentEditable.Room.descriptor.cameraType);

            WorldStudioMain.instance.cameraAndInput.SetMode(CameraAndInputManager.Mode.Player);
            
            var label = Tooltip.EnumLabel(RoomFactory.CurrentEditable.Room.descriptor.cameraType, WorldStudioMain.instance.cameraAndInput.CameraTypeLabels);
            Tooltip.Show($"{label} camera");

            text.text = $"Play Camera: {label}";
            }
        );
        OnViewOpen += () => {
            var room = RoomFactory.CurrentEditable.Room;
            var label = Tooltip.EnumLabel(room.descriptor.cameraType, WorldStudioMain.instance.cameraAndInput.CameraTypeLabels);
            cam.text.text = $"Play Camera: {label}";
        };

        var shadows = new UIToggle(
            root: r.shadows,
            tooltipLabel: "Toggle Shadows",
            onToggled: (on) => {
                RoomFactory.CurrentEditable.Room.descriptor.shadowsDisabled = !on;
                RoomLoader.Instance.SetShadows(on);
                Tooltip.Show(on ? "Shadows On" : "Shadows Off");
            }
        );
        OnViewOpen += () => {
            var room = RoomFactory.CurrentEditable.Room;
            shadows.SetOn(!room.descriptor.shadowsDisabled);
        };

        var time = new UISlider(
            root: r.sliderTime,
            tooltipLabel: "Time of Day",
            onChanged: (value) => {
                if (RoomFactory.CurrentEditable == null)
                    return;
                RoomFactory.CurrentEditable.Room.descriptor.timeOfDay = value;
                RoomLoader.Instance.SetTimeOfDay(
                    RoomFactory.CurrentEditable.Room.descriptor.timeOfDay, 
                    RoomFactory.CurrentEditable.Room.descriptor.sunRotation
                );
            }
        );
        var sunRotation = new UISlider(
            root: r.sliderSunRotation,
            tooltipLabel: "Sun Rotation",
            onChanged: (value) => {
                if (RoomFactory.CurrentEditable == null)
                    return;
                RoomFactory.CurrentEditable.Room.descriptor.sunRotation = value;
                RoomLoader.Instance.SetTimeOfDay(
                    RoomFactory.CurrentEditable.Room.descriptor.timeOfDay, 
                    RoomFactory.CurrentEditable.Room.descriptor.sunRotation
                );
            }
        );
        OnViewOpen += () => {
            var room = RoomFactory.CurrentEditable.Room;
            time.SetValue(room.descriptor.timeOfDay);
            sunRotation.SetValue(room.descriptor.sunRotation);
        };

        var playerAnimIdle = new UIButton(
            root: r.playerAnimationIdle,
            tooltipLabel: "Set Player Idle Animation",
            onClicked: () => {
                Close();

                var gui = manager.GetView<MainView>();
                gui.RequestAnimationWithFocus( 
                    focus: Player.Instance.walkerTransform,
                    onSelected: (guid) => {
                        RoomFactory.CurrentEditable.Room.descriptor.playerAnimationGUIDidle = guid;
                        RoomLoader.Instance.PreviewPlayerAnimation(guid);
                    }, 
                    hideOnSelect: false, 
                    selectedGUID: RoomFactory.CurrentEditable.Room.descriptor.playerAnimationGUIDidle, 
                    onClosed: () => {
                        RoomLoader.Instance.ResetPlayerAnimation();
                        manager.GetView<RoomSettingsView>().Open();
                    }
                );
            }
        );
        var playerAnimWalk = new UIButton(
            root: r.playerAnimationWalk,
            tooltipLabel: "Set Player Walk Animation",
            onClicked: () => {
                Close();

                var gui = manager.GetView<MainView>();
                gui.RequestAnimationWithFocus( 
                    focus: Player.Instance.walkerTransform,
                    onSelected: (guid) => {
                        RoomFactory.CurrentEditable.Room.descriptor.playerAnimationGUIDwalk = guid;
                        RoomLoader.Instance.PreviewPlayerAnimation(guid);
                    }, 
                    hideOnSelect: false, 
                    selectedGUID: RoomFactory.CurrentEditable.Room.descriptor.playerAnimationGUIDwalk, 
                    onClosed: () => { 
                        RoomLoader.Instance.ResetPlayerAnimation();
                        manager.GetView<RoomSettingsView>().Open();
                    }
                );
            }
        );
    }

    internal CameraType CycleCameraType(CameraType type)
    {
        switch(type)
        {
            case CameraType.Undefined:
                return CameraType.ThirdPerson;
            case CameraType.ThirdPerson:
                return CameraType.FPS;
            case CameraType.FPS:
                return CameraType.ThirdPerson;
        }
        return type;
    }

    override internal void OnOpen()
    {
        var r = references.roomSettings;
        r.popup.SetActive(true);
        
        manager.CloseView<EditView>();
        
        OnViewOpen?.Invoke();
    }

    override internal void OnClose()
    {
        var r = references.roomSettings;
        r.popup.SetActive(false);

        
    }

    void CloseTemp()
    {
        Close();
        manager.OpenView<EditView>();
        WorldStudioMain.instance.cameraAndInput.SetMode(CameraAndInputManager.Mode.EditXZ);
    }

    
}
}