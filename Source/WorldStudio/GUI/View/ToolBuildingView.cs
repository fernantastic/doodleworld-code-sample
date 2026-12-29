using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class ToolBuildingView : View
{

    override internal void AssignListeners()
    {
        var r = references.addBuilding;

        System.Action<BuildingFactory.BuildingSettings> onSettingsChanged = (settings) => {};
        var storiesDec = new UIButton(root: r.decreaseStoriesButton,
            onClicked: () => {
                r.editor.ChangeStories(-1);
            },
            tooltipLabel: "Decrease Building Height"
        );
        onSettingsChanged += (settings) => storiesDec.button.interactable = settings.stories > BuildingFactory.BuildingSettings.MIN_STORIES;

        var storiesInc = new UIButton(root: r.increaseStoriesButton,
            onClicked: () => {
                r.editor.ChangeStories(1);
            }
            , tooltipLabel: "Increase Building Height"
        );

        onSettingsChanged += (settings) => r.storiesText.text = settings.stories.ToString();

        var roofTypes = new List<BuildingFactory.RoofType>() {
            BuildingFactory.RoofType.None,
            BuildingFactory.RoofType.Flat,
            BuildingFactory.RoofType.Slanted,
            BuildingFactory.RoofType.Curved
        };
        var roofTypesLabels = new string[] {
            "No Roof",
            "Flat",
            "Slanted",
            "Curved"
        };
        var roofType = new UIListButton(
            root: r.roofButton,
            options: roofTypes.Count,
            new Sprite[]{
                r.icons.roofDisabled,
                r.icons.roofFlat,
                r.icons.roofSlanted,
                r.icons.roofCurved
            },
            onCycled: (index) => {
                r.editor.SetRoof(roofTypes[index]);
                Tooltip.Show($"Roof Type: {Tooltip.EnumLabel(roofTypes[index], roofTypesLabels)}");
            }
        );
        onSettingsChanged += (settings) => roofType.SetToIndex(roofTypes.IndexOf(settings.roofType));

        var snap = new UIButton(root: r.snapButton,
            onClicked: () => {
                r.editor.ToggleSnap();
                Tooltip.Show($"Snap to Grid: {(r.editor.Snap ? "on" : "off")}");
            }
        );
        r.editor.OnEditSettingsChanged += () => snap.SetOn(r.editor.Snap);

        var snapWall = new UIButton(root: r.snapWallsButton,
            onClicked: () => {
                r.editor.ToggleSnapToWall();
                Tooltip.Show($"Snap to Walls: {(r.editor.SnapToWall ? "on" : "off")}");
            }
        );
        r.editor.OnEditSettingsChanged += () => snapWall.SetOn(r.editor.SnapToWall);

        var toolRoom = new UIButton( root: r.toolRoomButton,
            onClicked: () => r.editor.Tool = EditorBuild.BuildingTool.Room,
            tooltipLabel: "Build Rooms"
        );
        var toolWall = new UIButton( root: r.toolWallButton,
            onClicked: () => r.editor.Tool = EditorBuild.BuildingTool.Wall,
            tooltipLabel: "Build Walls"
        ); 
        var toolBlock = new UIButton( root: r.toolBlockButton,
            onClicked: () => r.editor.Tool = EditorBuild.BuildingTool.Block,
            tooltipLabel: "Build Blocks"
        ); 
        var toolFloor = new UIButton( root: r.toolFloorButton,
            onClicked: () => r.editor.Tool = EditorBuild.BuildingTool.Floor,
            tooltipLabel: "Build Floor"
        ); 
        r.editor.OnToolChanged += (tool) => {
            toolRoom.SetOn(tool == EditorBuild.BuildingTool.Room);
            toolWall.SetOn(tool == EditorBuild.BuildingTool.Wall);
            toolBlock.SetOn(tool == EditorBuild.BuildingTool.Block);
            toolFloor.SetOn(tool == EditorBuild.BuildingTool.Floor);

            roofType.Button.interactable = tool == EditorBuild.BuildingTool.Room;
        };

        var confirm = new UIButton(root: r.confirmButton,
            onClicked: () => {
                r.editor.FinishBuilding();
            }
        );
        r.confirmButton.SetActive(false);

        r.editor.OnBuildingSettingsChanged += onSettingsChanged;
    }

    override internal void OnOpen()
    {
        var r = references.addBuilding;
        r.container.SetActive(true);
        r.editor.gameObject.SetActive(true);
        r.editor.Show();
    }

    override internal void OnClose()
    {
        var r = references.addBuilding;

        r.container.SetActive(false);
        r.editor.Hide();
        r.editor.gameObject.SetActive(false);
    }
}
}