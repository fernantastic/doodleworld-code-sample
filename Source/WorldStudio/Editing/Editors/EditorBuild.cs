using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Animations;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
using BuildingSettings = BuildingFactory.BuildingSettings;
using BuildingDescriptor = BuildingFactory.BuildingDescriptor;
using RuntimeBuilding = BuildingFactory.RuntimeBuilding;
public class EditorBuild : EditorBase
{
    static float GRID_SIZE_XZ = Placement.GetSize(Placement.Size.Wall) / 2f;
    static float GRID_SIZE_Y = Placement.GetSize(Placement.Size.Wall);

    internal System.Action<BuildingFactory.BuildingSettings> OnBuildingSettingsChanged;
    internal System.Action OnEditSettingsChanged;
    internal System.Action<BuildingTool> OnToolChanged;

    [SerializeField]
    BuildingSettings CurrentBuildingSettings = BuildingSettings.DEFAULT;
    RuntimeBuilding _currentBuilding;
    RuntimeBuilding CurrentBuilding { get { return _currentBuilding; } }


    public Transform cursor;
    public float snapDistance = 1f;

    internal enum BuildingTool {
        Room, Wall, Block, Floor
    }
    BuildingTool lastTool = BuildingTool.Room;
    internal BuildingTool Tool { get { return lastTool; } set { lastTool = value; OnToolChanged?.Invoke(value); } }

    class BuildingBrush
    {
        public BuildingTool type;
        public Vector3 startPosition;
        public Vector3 lastPlacePosition;
        public Vector3 startPositionWorld;

        internal int floor;
        internal int wall1;
        internal int wall2;
        internal int wall3;
        internal int wall4;
        internal int roof;

        internal bool Valid { get { return Vector3.Distance(startPosition, lastPlacePosition) > 0; }}

        internal BuildingBrush(BuildingTool type)
        {
            this.type = type;
        }

        internal void Start(Vector3 worldPosition, EditorBuild editor)
        {
            if (editor.CurrentBuilding == null)
                return;
            
            var localPosition = editor.CurrentBuilding.gameObject.transform.InverseTransformPoint(worldPosition);

            // bool snappedToWall = false;
            // if (editor.SnapToWall)
            // {
            //     Vector3 wallPoint = Vector3.zero;
            //     int wallIndex = -1;
            //     snappedToWall = editor.CurrentBuilding.FindClosestWallCorner(localPosition, out wallIndex, out wallPoint, maxDistance: editor.snapDistance);
            //     if (!snappedToWall)
            //         snappedToWall = editor.CurrentBuilding.FindClosestWallPoint(localPosition, out wallIndex, out wallPoint, maxDistance: editor.snapDistance);
                
            //     if (snappedToWall)
            //         localPosition = wallPoint;
            // }

            // if (!snappedToWall && editor.Snap)
            // {
            //     localPosition.x = Mathf.Round(localPosition.x / GRID_SIZE_XZ) * GRID_SIZE_XZ;
            //     localPosition.z = Mathf.Round(localPosition.z / GRID_SIZE_XZ) * GRID_SIZE_XZ;
            // }

            startPositionWorld = worldPosition;
            startPosition = lastPlacePosition = localPosition;

            CreateParts(editor.CurrentBuilding);
            Update(worldPosition, editor);
        }

        internal void Update(Vector3 worldPosition, EditorBuild editor)
        {
            if (editor.CurrentBuilding == null)
                return;
            
            if (editor.Snap)
            {
                worldPosition.x = Mathf.Round(worldPosition.x / GRID_SIZE_XZ) * GRID_SIZE_XZ;
                worldPosition.z = Mathf.Round(worldPosition.z / GRID_SIZE_XZ) * GRID_SIZE_XZ;
            }
            var localPosition = editor.CurrentBuilding.gameObject.transform.InverseTransformPoint(worldPosition);

            localPosition.y = startPosition.y;

            // maybe place next point
            // var d = Vector3.Distance(lastPlacePosition, worldPosition);
            // if (d > KnotDistance)
            // {
            //     if (snapPosition)
            //     {
            //         worldPosition.x = Mathf.Round(worldPosition.x / GRID_SIZE_XZ) * GRID_SIZE_XZ;
            //         worldPosition.z = Mathf.Round(worldPosition.z / GRID_SIZE_XZ) * GRID_SIZE_XZ;
            //     }
            //     lastPlacePosition = worldPosition;
            // }
            // bool snappedToWall = false;
            // if (editor.SnapToWall)
            // {
            //     Vector3 wallPoint = Vector3.zero;
            //     int wallIndex = -1;
            //     snappedToWall = editor.CurrentBuilding.FindClosestWallCorner(localPosition, out wallIndex, out wallPoint, maxDistance: editor.snapDistance, maxPartIndex: wall1);
            //     if (!snappedToWall)
            //         snappedToWall = editor.CurrentBuilding.FindClosestWallPoint(localPosition, out wallIndex, out wallPoint, maxDistance: editor.snapDistance, maxPartIndex: wall1);
                
            //     if (snappedToWall)
            //         localPosition = wallPoint;
            // }
            
            lastPlacePosition = localPosition;
            
            var stories = editor.CurrentBuilding.descriptor.settings.stories;
            switch(type)
            {
                case BuildingTool.Wall:
                {
                    editor.CurrentBuilding.SetWallFromTo(wall1, startPosition, lastPlacePosition);
                }
                break;
                case BuildingTool.Room:
                {
                    var xMin = Mathf.Min(startPosition.x, lastPlacePosition.x);
                    var xMax = Mathf.Max(startPosition.x, lastPlacePosition.x);
                    var zMin = Mathf.Min(startPosition.z, lastPlacePosition.z);
                    var zMax = Mathf.Max(startPosition.z, lastPlacePosition.z);
                    
                    float y = startPosition.y;
                    
                    editor.CurrentBuilding.SetWallFromTo(wall1,
                        start: new Vector3(xMin, y, zMin),
                        end: new Vector3(xMax, y, zMin)
                    );
                    editor.CurrentBuilding.SetWallFromTo(wall2,
                        start: new Vector3(xMax, y, zMin),
                        end: new Vector3(xMax, y, zMax)
                    );
                    editor.CurrentBuilding.SetWallFromTo(wall3,
                        start: new Vector3(xMax, y, zMax),
                        end: new Vector3(xMin, y, zMax)
                    );
                    editor.CurrentBuilding.SetWallFromTo(wall4,
                        start: new Vector3(xMin, y, zMax),
                        end: new Vector3(xMin, y, zMin)
                    );

                    editor.CurrentBuilding.SetFloor(floor, 
                        localPosition: new Vector3(xMin, y, zMin),
                        localScale: new Vector3(xMax - xMin, 1, zMax - zMin)
                    );

                    editor.CurrentBuilding.SetRoof(roof, 
                        localPosition: new Vector3(xMin, y, zMin),
                        localScale: new Vector3(xMax - xMin, 1, zMax - zMin)
                    );
                }
                break;
                case BuildingTool.Block:
                {
                    var xMin = Mathf.Min(startPosition.x, lastPlacePosition.x);
                    var xMax = Mathf.Max(startPosition.x, lastPlacePosition.x);
                    var zMin = Mathf.Min(startPosition.z, lastPlacePosition.z);
                    var zMax = Mathf.Max(startPosition.z, lastPlacePosition.z);

                    float y = startPosition.y;

                    editor.CurrentBuilding.SetBlock(wall1, 
                        localPosition: new Vector3(xMin, y, zMin),
                        localScale: new Vector3(xMax - xMin, 1, zMax - zMin)
                    );
                }
                break;
                case BuildingTool.Floor:
                {
                    var xMin = Mathf.Min(startPosition.x, lastPlacePosition.x);
                    var xMax = Mathf.Max(startPosition.x, lastPlacePosition.x);
                    var zMin = Mathf.Min(startPosition.z, lastPlacePosition.z);
                    var zMax = Mathf.Max(startPosition.z, lastPlacePosition.z);

                    float y = startPosition.y;

                    editor.CurrentBuilding.SetFloor(floor, 
                        localPosition: new Vector3(xMin, y + 0.01f, zMin),
                        localScale: new Vector3(xMax - xMin, 1, zMax - zMin)
                    );
                }
                break;
            }
        }

        internal void End(RuntimeBuilding building)
        {
            switch(type)
            {
                case BuildingTool.Wall:
                {
                    building.FinishEditingPart(wall1);
                }
                break;
                case BuildingTool.Room:
                {
                    building.FinishEditingPart(wall1);
                    building.FinishEditingPart(wall2);
                    building.FinishEditingPart(wall3);
                    building.FinishEditingPart(wall4);
                    building.FinishEditingPart(floor);
                    building.FinishEditingPart(roof);
                }
                break;
                case BuildingTool.Block:
                {
                    building.FinishEditingPart(wall1);
                }
                break;
                case BuildingTool.Floor:
                {
                    building.FinishEditingPart(floor);
                }
                break;
            }
        }
        internal void Cancel(RuntimeBuilding building)
        {
            switch(type)
            {
                case BuildingTool.Wall:
                {
                    building.CancelPart(wall1);
                }
                break;
                case BuildingTool.Room:
                {
                    building.CancelPart(wall1);
                    building.CancelPart(wall2);
                    building.CancelPart(wall3);
                    building.CancelPart(wall4);
                    building.CancelPart(floor);
                    building.CancelPart(roof);
                }
                break;
                case BuildingTool.Block:
                {
                    building.CancelPart(wall1);
                }
                break;
                case BuildingTool.Floor:
                {
                    building.CancelPart(floor);
                }
                break;
            }
        }

        internal void CreateParts(RuntimeBuilding building)
        {
            DestroyParts();
            switch(type)
            {
                case BuildingTool.Wall:
                {
                    wall1 = building.AddPart(BuildingFactory.PartType.Wall);
                    building.StartEditingPart(wall1);
                }
                break;
                case BuildingTool.Room:
                {
                    wall1 = building.AddPart(BuildingFactory.PartType.Wall);
                    wall2 = building.AddPart(BuildingFactory.PartType.Wall);
                    wall3 = building.AddPart(BuildingFactory.PartType.Wall);
                    wall4 = building.AddPart(BuildingFactory.PartType.Wall);
                    floor = building.AddPart(BuildingFactory.PartType.Floor);
                    roof = building.AddPart(BuildingFactory.PartType.Roof);

                    building.StartEditingPart(wall1);
                    building.StartEditingPart(wall2);
                    building.StartEditingPart(wall3);
                    building.StartEditingPart(wall4);
                    building.StartEditingPart(floor);
                    building.StartEditingPart(roof);
                }
                break;
                case BuildingTool.Block:
                {
                    wall1 = building.AddPart(BuildingFactory.PartType.Block);
                    building.StartEditingPart(wall1);
                }
                break;
                case BuildingTool.Floor:
                {
                    floor = building.AddPart(BuildingFactory.PartType.Floor);
                    building.StartEditingPart(floor);
                }
                break;
            }
        }
        internal void DestroyParts()
        {
            // if (wall1) Destroy(wall1.gameObject);
            // if (wall2) Destroy(wall2.gameObject);
            // if (wall3) Destroy(wall3.gameObject);
            // if (wall4) Destroy(wall4.gameObject);
            // if (floor) Destroy(floor.gameObject);
            // if (roof) Destroy(roof.gameObject);
        }

        internal void RefreshParts(RuntimeBuilding building)
        {
            DestroyParts();
            CreateParts(building);
        }
        
    }
    BuildingBrush currentBrush;


    override internal void Show()
    {
        OnBuildingSettingsChanged.Invoke(CurrentBuildingSettings);

        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown += OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove += OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp += OnTouchUp;

        WorldStudioMain.instance.cameraAndInput.RequestEditCameraDistanceAndPitch(
            distance: 42, pitch: 40
        );

        OnToolChanged?.Invoke(lastTool);
        OnEditSettingsChanged?.Invoke();
    }
    override internal void Hide()
    {
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchDown -= OnTouchDown;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchMove -= OnTouchMove;
        WorldStudioMain.instance.cameraAndInput.inputHandler.onTouchUp -= OnTouchUp;

        if (CurrentBuilding != null && CurrentBuilding.Valid)
            FinishBuilding();
    }

    RaycastHit[] raycastHits;
    void OnTouchDown(RectInputHandler.TouchData touchData)
    {
        if (touchData.fingersOnTouch > 1)
        {
            if (currentBrush != null)
            {
                currentBrush.DestroyParts();
                currentBrush = null;
            }
            if (CurrentBuilding != null)
                CancelBuilding();
            return;
        }

        if (!Editing.TryRaycastTouch(touchData.posLast, out var position, out var normal, out var renderer,
            Editing.Tags.Level | Editing.Tags.Prop
        ))
            return;

        if (SnapToWall && Editing.TryRaycastSphereEditTriggers(position, snapDistance * .5f, out var bestHit, out var bestPos))
        {
            position = Editing.Hits[bestHit].transform.position;
        }
        else
        {
            if (Snap)
            {
                position.x = Mathf.Round(position.x / GRID_SIZE_XZ) * GRID_SIZE_XZ;
                position.z = Mathf.Round(position.z / GRID_SIZE_XZ) * GRID_SIZE_XZ;
            }
        }
        cursor.gameObject.SetActive(true);

        cursor.position = position;
        cursor.up = Vector3.up;

        if (_currentBuilding == null || !_currentBuilding.Valid)
            StartBuilding(position);

        currentBrush = new BuildingBrush(Tool);
        currentBrush.Start(position, this);

    }
    void OnTouchMove(RectInputHandler.TouchData touchData)
    {
        if (touchData.fingersOnTouch > 1 || touchData.fingersLast > 1)
        {
            if (currentBrush != null)
            {
                currentBrush.DestroyParts();
                currentBrush = null;
            }
            if (CurrentBuilding != null)
                CancelBuilding();
            return;
        }

        if (currentBrush == null)
            return;
        if (Application.isEditor)
        {
            foreach(var obj in GameObject.FindGameObjectsWithTag(Editing.TAG_EDITTRIGGER))
            {
                EditUtils.DebugDrawTrigger(obj);
            }
        }
        Editing.TryRaycastTouchToPlane(touchData.posLast, out var planePoint, height: currentBrush.startPositionWorld.y);
        
        var position = planePoint;
        
        if (SnapToWall && Editing.TryRaycastSphereEditTriggers(planePoint, snapDistance * .5f, out var bestHit, out var bestPos))
        {
            position = Editing.Hits[bestHit].transform.position;

            if (Application.isEditor)
            {
                Debug.DrawLine(planePoint, Editing.Hits[bestHit].transform.position, Color.red, .2f);
            }
        }
        else
        {
            if (Snap)
            {
                position.x = Mathf.Round(position.x / GRID_SIZE_XZ) * GRID_SIZE_XZ;
                position.z = Mathf.Round(position.z / GRID_SIZE_XZ) * GRID_SIZE_XZ;
            }
        }

        cursor.position = position;

        // if (!Editing.TryRaycastTouch(touchData.posLast, out var position, out var normal, out var renderer,
        //     hitStickers:false,
        //     hitSky: false,
        //     hitProps: true
        // ))
        //     return;

        if (currentBrush != null)
        {
            currentBrush.Update(position, this);
        }
    }
    void OnTouchUp(RectInputHandler.TouchData touchData)
    {
        cursor.gameObject.SetActive(false);

        if (currentBrush == null)
            return;
        
        if (touchData.fingersOnTouch > 1 || touchData.fingersLast > 1)
        {
            currentBrush.DestroyParts();
            currentBrush = null;
            CancelBuilding();
            return;
        }

        // currentBrush.CommitParts(CurrentBuilding);
        if (currentBrush.Valid)
            currentBrush.End(CurrentBuilding);
        else
            currentBrush.Cancel(CurrentBuilding);
            
        currentBrush = null;

        // TODO: do this on GUI
        FinishBuilding();
    }

    void OnDrawGizmos()
    {
        if (currentBrush != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(cursor.position, snapDistance);
            Gizmos.color = Color.white;
        }
    }

    void StartBuilding(Vector3 positionInWorld)
    {
        if (_currentBuilding != null)
        {
            // TODO: what happens?
            // _currentBuilding.Destroy();
        }
        
        // CurrentBuildingDescriptor = new BuildingDescriptor();
        var descriptor = new BuildingDescriptor();
        descriptor.settings = CurrentBuildingSettings;

        _currentBuilding = new RuntimeBuilding(descriptor);
        OnBuildingSettingsChanged?.Invoke(CurrentBuildingSettings);

        CurrentBuilding.Instantiate();

        CurrentBuilding.gameObject.transform.position = positionInWorld;

        CurrentBuilding.gameObject.transform.forward = WorldStudioMain.instance.cameraAndInput.CameraForwardXZ;
        
        if (Snap)
        {
            // snap the forward angle to 90 degrees
            var angle = CurrentBuilding.gameObject.transform.eulerAngles.y;
            angle = Mathf.Round(angle / 90) * 90;
            CurrentBuilding.gameObject.transform.eulerAngles = new Vector3(0, angle, 0);
        }

    }

    internal void CancelBuilding()
    {
        if (CurrentBuilding == null)
            return;
        
        CurrentBuilding.End();

        CurrentBuilding.Destroy();
        _currentBuilding = null;
    }
    internal void FinishBuilding()
    {
        if (CurrentBuilding == null)
            return;
        
        CurrentBuilding.End();

        if (CurrentBuilding.descriptor.parts.Count < 1)
        {
            CurrentBuilding.Destroy();
            return;
        }

        var placeable = Room.BuildingPlaceable.FromBuilding(CurrentBuilding);
        var instantiated = CurrentBuilding;

        System.Action<Undo.UndoData>doOp = (data) => {
            RoomFactory.CurrentEditable.Room.AddBuilding(placeable);
        };
        System.Action<Undo.UndoData> undoOp = (data) => {
            RoomFactory.CurrentEditable.Room.RemoveBuilding(placeable.guid);
        };

        Undo.World.WithUndo(
            objectToPreserve: placeable,
            actionToPerform: doOp,
            onUndo: undoOp,
            onRedo: doOp,
            label: "Add Building", targetGUID: placeable.guid
        );

        CurrentBuilding.Destroy();
        _currentBuilding = null;
    }

    void Update()
    {
        if (CurrentBuilding != null)
            CurrentBuilding.UpdateSeeThruState(true);
    }

    // GUI
    internal float Stories { get { return CurrentBuildingSettings.stories; }}
    internal void ChangeStories(int delta)
    {
        var s = CurrentBuildingSettings.stories;
        if (delta > 0)
        {
            if (s < 1)
                s *= 2;
            else
                s++;
        }
        else if (delta < 0)
        {
            if (s <= 1)
                s = Mathf.Max(s / 2, BuildingFactory.BuildingSettings.MIN_STORIES);
            else if (s > 1)
                s--;
        }

        s = Mathf.Clamp(s, BuildingFactory.BuildingSettings.MIN_STORIES, int.MaxValue);
        CurrentBuildingSettings.stories = s;
        
        OnBuildingSettingsChanged?.Invoke(CurrentBuildingSettings);
        if (CurrentBuilding != null)
            CurrentBuilding.Refresh(CurrentBuildingSettings);
    }

    internal void SetRoof(BuildingFactory.RoofType type)
    {
        CurrentBuildingSettings.roofType = type;

        OnBuildingSettingsChanged?.Invoke(CurrentBuildingSettings);
        CurrentBuilding.Refresh(CurrentBuildingSettings);
    }

    bool snap = true;
    internal bool Snap { get { return snap; }}
    internal void ToggleSnap()
    {
        snap = !snap;
        OnEditSettingsChanged?.Invoke();
    }

    bool snapToWall = true;
    internal bool SnapToWall { get { return snapToWall; }}
    internal void ToggleSnapToWall()
    {
        snapToWall = !snapToWall;
        OnEditSettingsChanged?.Invoke();
    }

}
}