using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Splines;
using UnityEngine.Events;
using DoodleStudioWorld.DoodleStudio;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class Room
{
    internal static UnityAction<Room> OnLoadingStart;
    internal static UnityAction<Room> OnLoaded;
    internal static UnityAction<Room> OnModified;

    internal string GUID { get { return descriptor.guid; } }

    // Serialized
    [System.Serializable]
    public struct RoomDescriptor
    {
        [System.Serializable]
        public enum CameraType
        {
            Undefined, FPS, ThirdPerson, Isometric, Topdown, Floating
        }
        public string guid;
        [SerializeField] int descriptorVersion;
        
        // v0
        public int gameVersionOnSave;
        public string name;
        public Vector3 playerStartPosition;
        public Vector3 playerStartRotation;
        public bool sunlightDisabled;
        // v1
        public CameraType cameraType;
        // v2
        public bool shadowsDisabled;
        public bool playerLightEnabled;
        public string playerAnimationGUIDidle;
        public string playerAnimationGUIDwalk;
        public float timeOfDay;
        public float sunRotation;
        //////////
        public static int LATEST_VERSION = 2;
        //////////

        static public RoomDescriptor DEFAULT { get { return new RoomDescriptor() {
            descriptorVersion = LATEST_VERSION,
            guid = System.Guid.NewGuid().ToString(),
            name = "New Room",
            playerStartPosition = new Vector3(0f, 0, 0f),
            playerStartRotation = Vector3.forward,
            sunlightDisabled = false,
            //v1
            cameraType = CameraType.ThirdPerson,
            //v2
            shadowsDisabled = false,
            playerLightEnabled = false,
            playerAnimationGUIDidle = "",
            playerAnimationGUIDwalk = "",
            timeOfDay = 0.74f,
            sunRotation = 0.093f
        };}}

        static public RoomDescriptor TEMPLATE_FPS { get { 
            var d = RoomDescriptor.DEFAULT;
            d.sunlightDisabled = false;
            d.cameraType = CameraType.FPS;
            return d;
        }}

        public void Upgrade()
        {
            var d = DEFAULT;
            if (descriptorVersion < 1)
            {
                cameraType = d.cameraType;
                descriptorVersion = 1;
            }
            if (descriptorVersion < 2)
            {
                shadowsDisabled = d.shadowsDisabled;
                playerLightEnabled = d.playerLightEnabled;
                playerAnimationGUIDidle = d.playerAnimationGUIDidle;
                playerAnimationGUIDwalk = d.playerAnimationGUIDwalk;
                timeOfDay = d.timeOfDay;
                sunRotation = d.sunRotation;
                descriptorVersion = 2;
            }
            Debug.Assert(descriptorVersion == LATEST_VERSION, "RoomDescriptor version is not up to date");
        }
    }

    [System.Serializable]
    public class Operation
    {
        public string guid;
        [SerializeField] internal int version;

        internal static string GetNewGUID()
        {
            return System.Guid.NewGuid().ToString();
        }

        internal virtual void Upgrade() {}
        internal virtual void Instantiate() {}
        internal virtual void Destroy() {}
    }
    [System.Serializable]
    public class Placeable : Operation
    {
        public Vector3 position;
        public Vector3 rotation;
        public float scale;
    }

    [System.Serializable]
    public class StickerPlaceable : Placeable
    {
        // v0
        public string animationGUID;
        public Placement.PlaceMode placeMode;
        public Placement.FlipMode flipMode;
        // v1
        public bool lookAtCamera;
        public float zOffsetSticker;
        public float zOffsetStanding;
        //////////
        static int LATEST_VERSION = 1;
        //////////

        public bool FlippedX { get { return flipMode == Placement.FlipMode.Horizontal || flipMode == Placement.FlipMode.Both; } }
        public bool FlippedY { get { return flipMode == Placement.FlipMode.Vertical || flipMode == Placement.FlipMode.Both; } }

        internal static StickerPlaceable DEFAULT { get { return new StickerPlaceable() {
            guid = GetNewGUID(),
            version = LATEST_VERSION,
            animationGUID = "",
            position = Vector3.zero,
            rotation = Vector3.zero,
            scale = 1f,
            placeMode = Placement.PlaceMode.StandingSingle,
            flipMode = Placement.FlipMode.None,
            lookAtCamera = false,
            zOffsetStanding = 0,
            zOffsetSticker = 0
        };}}

        override internal void Upgrade()
        {
            if (version < 1)
            {
                lookAtCamera = false;
                if (placeMode == Placement.PlaceMode.StandingSingle)
                    lookAtCamera = true;
                zOffsetStanding = zOffsetSticker = 0;
                version = 1;
            }
            Debug.Assert(version == LATEST_VERSION, "Sticker version is not up to date");
        }

        internal static StickerPlaceable FromObject(string animGUID, Transform transform, Placement.PlaceMode placeMode, Placement.FlipMode flipMode)
        {
            var s = StickerPlaceable.DEFAULT;
            s.animationGUID = animGUID;
            s.position = transform.position;
            s.rotation = transform.rotation.eulerAngles;
            s.scale = transform.localScale.y;
            s.placeMode = placeMode;
            s.flipMode = flipMode;
            s.lookAtCamera = false;
            s.zOffsetStanding = 0;
            s.zOffsetSticker = 0;
            return s;
        }

        internal StickerPlaceable()
        {
            guid = GetNewGUID();
            version = LATEST_VERSION;
        }
        internal StickerPlaceable(StickerPlaceable placeable)
        {
            guid = placeable.guid;
            version = placeable.version;
            animationGUID = placeable.animationGUID;
            position = placeable.position;
            rotation = placeable.rotation;
            scale = placeable.scale;
            placeMode = placeable.placeMode;
            flipMode = placeable.flipMode;
            lookAtCamera = placeable.lookAtCamera;
            zOffsetStanding = placeable.zOffsetStanding;
            zOffsetSticker = placeable.zOffsetSticker;
        }

        override internal void Instantiate()
        {
            Upgrade();
            RoomLoader.Instance.PlaceSticker(this);
            if (RoomLoader.Instance.TryGetSticker(guid, out var sticker))
            {
                sticker.SetAnimation(animationGUID);
                sticker.SetFlipped(flipMode);
                sticker.SetLookAt(lookAtCamera, placeMode);
                sticker.SetTRS(position, rotation, scale);
                sticker.PlaceQuad(placeMode, ZOffset);
                sticker.RefreshBounds();
            }
        }
        override internal void Destroy()
        {
            RoomLoader.Instance.RemoveSticker(guid);
        }

        internal void Flip(bool horizontal, bool vertical)
        {
            if (horizontal && vertical)
                flipMode = Placement.FlipMode.Both;
            else if (horizontal)
                flipMode = Placement.FlipMode.Horizontal;
            else if (vertical)
                flipMode = Placement.FlipMode.Vertical;
            else
                flipMode = Placement.FlipMode.None;
            
            if (RoomLoader.Instance.TryGetSticker(guid, out var sticker))
                sticker.SetFlipped(flipMode);
        }

        internal void SetPositionAndRotation(Vector3 position, Vector3 rotation)
        {
            this.position = position;
            this.rotation = rotation;
            if (RoomLoader.Instance.TryGetSticker(guid, out var sticker))
                sticker.SetTRS(position, rotation, scale);
        }

        internal float GetAngle() { return rotation.y; }
        internal void SetAngle(float angle)
        {
            rotation.y = angle;
            if (RoomLoader.Instance.TryGetSticker(guid, out var sticker))
                sticker.SetTRS(position, rotation, scale);
        }
        internal void AddAngle(float delta)
        {
            SetAngle(GetAngle() + delta);
        }

        float ZOffset { 
            get 
            {
                if (placeMode == Placement.PlaceMode.StandingSingle)
                    return zOffsetStanding;
                return zOffsetSticker;
            }
            set
            {
                if (placeMode == Placement.PlaceMode.StandingSingle)
                    zOffsetStanding = value;
                else
                    zOffsetSticker = value;
            }
        }
        internal void SetZOffset(float v)
        {
            ZOffset = v;
            if (RoomLoader.Instance.TryGetSticker(guid, out var sticker))
                sticker.PlaceQuad(placeMode, ZOffset);
        }
        internal void AddZOffset(float delta)
        {
            SetZOffset(ZOffset + delta);
        }

        

        internal void SetSize(float size)
        {
            float diff = size - scale;
            scale = size;
            
            if (RoomLoader.Instance.TryGetSticker(guid, out var sticker))
                sticker.SetTRS(position, rotation, scale);
        }
        internal void ReplaceAnimation(string newGUID)
        {
            animationGUID = newGUID;
            if (RoomLoader.Instance.TryGetSticker(guid, out var sticker))
                sticker.SetAnimation(animationGUID);
        }
        internal void SetLookAtCamera(bool bOn)
        {
            lookAtCamera = bOn;
            // if (!bOn && RoomLoader.Instance.TryGetSticker(this.guid, out var sticker))
            //     rotation = sticker.transform.rotation.eulerAngles;
            if (RoomLoader.Instance.TryGetSticker(guid, out var sticker))
                sticker.SetLookAt(lookAtCamera, placeMode);
        }
        internal void SetPlaceMode(Placement.PlaceMode placeMode)
        {
            this.placeMode = placeMode;
            if (RoomLoader.Instance.TryGetSticker(guid, out var sticker))
                sticker.PlaceQuad(placeMode, ZOffset);
        }
    }
    [System.Serializable]
    public class PaintObjectOperation : Operation
    {
        public string animationGUID;
        public string paintableGUID;
        public string parentPropGUID; // if paintable is part of a prop
        public float tiledTextureSize;

        public PaintObjectOperation(string animGUID, string paintableGUID, float tiledTextureSize, string parentPropGUID = null)
        {
            this.guid = GetNewGUID();
            this.paintableGUID = paintableGUID;
            this.parentPropGUID = parentPropGUID;
            this.animationGUID = animGUID;
            this.tiledTextureSize = tiledTextureSize;
        }

        override internal void Instantiate()
        {
            RoomLoader.Instance.PaintObject(this);
        }
        override internal void Destroy()
        {
            // RoomLoader.Instance.RemovePaint(guid);
        }
    }
    [System.Serializable]
    public class BrushPlaceable : Placeable
    {
        public SplineFactory.AnimationBrushDescriptor descriptor;

        [System.Serializable]
        public struct Knot {
            public Vector3 position;
            public Vector4 rotation;
        }
        public List<Knot> knots;

        public BrushPlaceable(string guid, SplineFactory.AnimationBrushDescriptor brushDescriptor)
        {
            this.guid = guid;
            this.descriptor = brushDescriptor;
            knots = new List<Knot>();
        }

        internal static BrushPlaceable FromBrush(SplineFactory.RuntimeAnimationBrush brush)
        {
            var b = new BrushPlaceable(
                guid: GetNewGUID(),
                brushDescriptor: brush.descriptor
            );
            for(int i = 0; i < brush.Knots; i++)
            {
                b.knots.Add(new Knot() {
                    position = brush.GetKnotPositionInWorld(i),
                    rotation = brush.GetKnotRotation(i),
                });
            }
            return b;
        }

        override internal void Instantiate()
        {
            RoomLoader.Instance.PlaceBrush(this);
        }
        override internal void Destroy()
        {
            RoomLoader.Instance.RemoveBrush(guid);
        }
        internal void ReplaceAnimation(string newGUID)
        {
            throw new System.NotImplementedException("ReplaceAnimation not implemented for BrushPlaceable");
        }
    }

    // Props are special objects like portals and vehicles
    [System.Serializable]
    public class PropPlaceable : Placeable
    {
        public string propPrefabGUID;

        public PropPlaceable()
        {
            guid = GetNewGUID();
        }

        internal static PropPlaceable FromObject(string propPrefabGUID, Transform transform)
        {
            var p = new PropPlaceable();
            p.propPrefabGUID = propPrefabGUID;
            p.position = transform.transform.position;
            p.rotation = transform.transform.rotation.eulerAngles;
            p.scale = transform.transform.localScale.x;
            return p;
        }

        new internal PropTag Instantiate()
        {
            return RoomLoader.Instance.PlaceProp(this);
        }
        override internal void Destroy()
        {
            RoomLoader.Instance.RemoveProp(guid);
        }
    }

    [System.Serializable]
    public class PortalPlaceable : Placeable
    {
        public string roomGUID;

        public PortalPlaceable()
        {
            guid = GetNewGUID();
        }

        internal static PortalPlaceable FromObject(string roomGUID, Transform transform)
        {
            var p = new PortalPlaceable();
            p.roomGUID = roomGUID;
            p.position = transform.transform.position;
            p.rotation = transform.transform.rotation.eulerAngles;
            p.scale = transform.transform.localScale.x;
            return p;
        }

        new internal PortalTag Instantiate()
        {
            return RoomLoader.Instance.PlacePortal(this);
        }
        override internal void Destroy()
        {
            RoomLoader.Instance.RemovePortal(guid);
        }
    }

    [System.Serializable]
    public class BuildingPlaceable : Placeable
    {
        public BuildingFactory.BuildingDescriptor descriptor; 

        public BuildingPlaceable(string guid, BuildingFactory.BuildingDescriptor descriptor)
        {
            this.guid = guid;
            this.descriptor = new BuildingFactory.BuildingDescriptor(descriptor);
        }

        internal static BuildingPlaceable FromBuilding(BuildingFactory.RuntimeBuilding building)
        {
            var b = new BuildingPlaceable(
                guid: GetNewGUID(),
                descriptor: new BuildingFactory.BuildingDescriptor(building.descriptor)
            );
            b.position = building.gameObject.transform.position;
            b.rotation = building.gameObject.transform.rotation.eulerAngles;
            b.scale = building.gameObject.transform.localScale.x;
            return b;
        }

        new internal void Instantiate()
        {
            RoomLoader.Instance.PlaceBuilding(this);
        }
        override internal void Destroy()
        {
            RoomLoader.Instance.RemoveBuilding(guid);
        }
    }
    [System.Serializable]
    public class ScriptPlaceable : Placeable
    {
        public ScriptingFactory.Script script;

        public ScriptPlaceable(ScriptingFactory.Script script)
        {
            this.guid = script.guid;
            this.script = script;
        }
        internal static ScriptPlaceable FromObject(Transform transform, ScriptingFactory.Script.ScriptType type)
        {
            ScriptingFactory.Script scr = new ScriptingFactory.Script();
            
            if (type == ScriptingFactory.Script.ScriptType.Dialog)
                scr = ScriptingFactory.Dialog.NewDrawing();

            var s = new ScriptPlaceable(scr);
            s.position = transform.transform.position;
            s.rotation = transform.transform.rotation.eulerAngles;
            s.scale = transform.transform.localScale.x;
            return s;
        }
        internal static ScriptPlaceable FromScript(ScriptingFactory.Script script)
        {
            return new ScriptPlaceable(
                script: new ScriptingFactory.Script(script)
            );
        }
        internal void Update(ScriptingFactory.Script newScript)
        {
            this.script = newScript;
        }

        new internal void Instantiate()
        {
            RoomLoader.Instance.PlaceScriptTrigger(this);
        }
        override internal void Destroy()
        {
            RoomLoader.Instance.RemoveScriptTrigger(guid);
        }
    }

    [System.Serializable]
    public struct GrassLayer
    {
        public string animationGUID;
        public float density;
        public float scale;
        public float rotation;
        public float offset;
        public float scaleRandom;
        public float rotationRandom;
        public float offsetRandom;
        public float densityRandom;

         static public GrassLayer DEFAULT { get { return new GrassLayer() {
            animationGUID = "",
            density = .25f,
            scale = 1,
            rotation = 0,
            offset = 0,
            scaleRandom = 0,
            rotationRandom = 0,
            offsetRandom = 0,
            densityRandom = 0
        };}}
    }

    public RoomDescriptor descriptor;

    public List<StickerPlaceable> stickers;
    public List<BrushPlaceable> brushes;
    public List<PaintObjectOperation> paintOperations;
    public List<PropPlaceable> props;
    public List<PortalPlaceable> portals;
    public List<BuildingPlaceable> buildings;
    public List<ScriptPlaceable> scripts;

    public List<GrassLayer> grassLayers;

    List<Operation> _lOp;

    public Room(string guid = null)
    {
        descriptor = RoomDescriptor.DEFAULT;
        if (!string.IsNullOrEmpty(guid))
            descriptor.guid = guid;

        stickers = new List<StickerPlaceable>();
        brushes = new List<BrushPlaceable>();
        paintOperations = new List<PaintObjectOperation>();
        props = new List<PropPlaceable>();
        portals = new List<PortalPlaceable>();
        buildings = new List<BuildingPlaceable>();
        scripts = new List<ScriptPlaceable>();
        grassLayers = new List<GrassLayer>();
    }

    internal bool IsGameVersionNewer { get { return Preferences.VERSION > descriptor.gameVersionOnSave; } }

    bool FindAllNonAlloc<T>(List<T> list, System.Predicate<T> predicate, out List<Operation> outList) where T : Operation
    {
        if (_lOp == null)
            _lOp = new List<Operation>();
        _lOp.Clear();
        _lOp.AddRange(list.FindAll(predicate));
        outList = _lOp;
        return _lOp.Count > 0;
    }

    internal void AddAny(Operation op)
    {
        if (op is StickerPlaceable)
            stickers.Add(op as StickerPlaceable);
        else if (op is BrushPlaceable)
            brushes.Add(op as BrushPlaceable);
        else if (op is PaintObjectOperation)
            paintOperations.Add(op as PaintObjectOperation);
        else if (op is PropPlaceable)
            props.Add(op as PropPlaceable);
        else if (op is PortalPlaceable)
            portals.Add(op as PortalPlaceable);
        else if (op is BuildingPlaceable)
            buildings.Add(op as BuildingPlaceable);
        else if (op is ScriptPlaceable)
            scripts.Add(op as ScriptPlaceable);
    }
    internal bool TryGetAny(string placeableGUID, out Placeable placeable)
    {
        if (TryGetSticker(placeableGUID, out var sticker))
        {
            placeable = sticker;
            return true;
        }
        if (TryGetBrush(placeableGUID, out var brush))
        {
            placeable = brush;
            return true;
        }
        if (TryGetProp(placeableGUID, out var prop))
        {
            placeable = prop;
            return true;
        }
        if (TryGetPortal(placeableGUID, out var portal))
        {
            placeable = portal;
            return true;
        }

        if (TryGetBuilding(placeableGUID, out var building))
        {
            placeable = building;
            return true;
        }
        if (TryGetBuildingPart(placeableGUID, out var buildingPart))
        {
            placeable = buildingPart;
            return true;
        }

        if (TryGetScript(placeableGUID, out var script))
        {
            placeable = script;
            return true;
        }
        placeable = null;
        Debug.LogWarning("no placeable found with guid " + placeableGUID);
        return false;
    }
    internal void RemoveAny(string guid)
    {
        if (TryGetSticker(guid, out var sticker))
        {
            RemoveSticker(guid);
            return;
        }
        if (TryGetBrush(guid, out var brush))
        {
            RemoveBrush(guid);
            return;
        }
        if (TryGetProp(guid, out var prop))
        {
            RemoveProp(guid);
            return;
        }
        if (TryGetPortal(guid, out var portal))
        {
            RemovePortal(guid);
            return;
        }
        if (TryGetBuilding(guid, out var building))
        {
            RemoveBuilding(guid);
            return;
        }
        if (TryGetScript(guid, out var script))
        {
            RemoveScript(guid);
            return;
        }
        Debug.LogWarning("no placeable found with guid " + guid);
    }

    internal StickerPlaceable AddSticker(StickerPlaceable placeable, bool instantiate = true)
    {
        stickers.Add(placeable);
        OnModified?.Invoke(this);
        
        if (instantiate)
            placeable.Instantiate();

        return placeable;
    }
    internal bool TryGetSticker(string placeableGUID, out StickerPlaceable placeable)
    {
        placeable = null;

        if (stickers == null)
            return false;
        
        placeable = stickers.Find(o => o.guid == placeableGUID);
        return placeable != null;
    }
    internal void RemoveSticker(string guid)
    {
        if (!FindAllNonAlloc<StickerPlaceable>(stickers, o => o.guid == guid, out var all))
        {
            Debug.LogWarning("no stickers found with guid " + guid);
            return;
        }
        foreach(StickerPlaceable s in all)
        {
            s.Destroy();
            stickers.Remove(s);
        }

        OnModified?.Invoke(this);
    }
    internal BrushPlaceable AddBrush(BrushPlaceable placeable)
    {
        brushes.Add(placeable);

        OnModified?.Invoke(this);
        
        placeable.Instantiate();

        return placeable;
    }
    internal bool TryGetBrush(string placeableGUID, out BrushPlaceable placeable)
    {
        placeable = null;

        if (stickers == null)
            return false;
        
        placeable = brushes.Find(o => o.guid == placeableGUID);
        return placeable != null;
    }
    internal void RemoveBrush(string guid)
    {
        bool modified = false;
        if (!FindAllNonAlloc<BrushPlaceable>(brushes, o => o.guid == guid, out var all))
        {
            Debug.LogWarning("no brushes found with guid " + guid);
            return;
        }
        foreach(BrushPlaceable b in all)
        {
            b.Destroy();
            brushes.Remove(b);
            modified = true;
        }
        if (modified)
            OnModified?.Invoke(this);
    }
    internal void AddPaintObjectOp(PaintObjectOperation op)
    {
        if (FindAllNonAlloc<PaintObjectOperation>(paintOperations, o => o.guid == op.guid, out var all))
            TryRemovePaintObjectOp(op.guid);
        
        paintOperations.Add(op);
        
        OnModified?.Invoke(this);

        op.Instantiate();
    }
    internal void TryRemovePaintObjectOp(string guid)
    {
        bool modified = false;
        if (!FindAllNonAlloc<PaintObjectOperation>(paintOperations, o => o.guid == guid, out var all))
        {
            Debug.LogWarning("no paint found with guid " + guid);
            return;
        }
        foreach(PaintObjectOperation po in all)
        {
            po.Destroy();
            paintOperations.Remove(po);
            modified = true;
        }
        if (modified)
            OnModified?.Invoke(this);
    }
    internal PropPlaceable AddProp(PropPlaceable placeable)
    {
        props.Add(placeable);
        
        OnModified?.Invoke(this);
        
        placeable.Instantiate();

        return placeable;
    }
    internal bool TryGetProp(string placeableGUID, out PropPlaceable placeable)
    {
        placeable = null;

        if (props == null)
            return false;
        
        placeable = props.Find(o => o.guid == placeableGUID);
        return placeable != null;
    }
    internal void RemoveProp(string guid)
    {
        var modified = false;
        if (!FindAllNonAlloc<PropPlaceable>(props, o => o.guid == guid, out var all))
        {
            Debug.LogWarning("no prop found with guid " + guid);
            return;
        }
        foreach(PropPlaceable p in all)
        {
            p.Destroy();
            props.Remove(p);
            modified = true;
        }
        if (modified)
            OnModified?.Invoke(this);
    }
    internal PortalPlaceable AddPortal(PortalPlaceable placeable, bool instantiate = true)
    {
        portals.Add(placeable);
        OnModified?.Invoke(this);
        
        if (instantiate)
            placeable.Instantiate();

        return placeable;
    }
    internal bool TryGetPortal(string placeableGUID, out PortalPlaceable placeable)
    {
        placeable = null;

        if (portals == null)
            return false;
        
        placeable = portals.Find(o => o.guid == placeableGUID);
        return placeable != null;
    }
    internal void RemovePortal(string guid)
    {
        if (!FindAllNonAlloc<PortalPlaceable>(portals, o => o.guid == guid, out var all))
        {
            Debug.LogWarning("no stickers found with guid " + guid);
            return;
        }
        foreach(PortalPlaceable p in all)
        {
            p.Destroy();
            portals.Remove(p);
        }

        OnModified?.Invoke(this);
    }
    internal BuildingPlaceable AddBuilding(BuildingPlaceable placeable)
    {
        buildings.Add(placeable);

        OnModified?.Invoke(this);

        placeable.Instantiate();
        
        return placeable;
    }
    internal bool TryGetBuilding(string placeableGUID, out BuildingPlaceable placeable)
    {
        placeable = null;

        if (buildings == null)
            return false;
        
        placeable = buildings.Find(o => o.guid == placeableGUID);
        return placeable != null;
    }
    internal bool TryGetBuildingPart(string placeableGUID, out BuildingPlaceable placeable)
    {
        placeable = null;

        if (buildings == null)
            return false;
        
        foreach(var b in buildings)
        {
            foreach(var p in b.descriptor.parts)
            {
                if (p.guid == placeableGUID)
                {
                    placeable = b;
                    return true;
                }
            }
        }
        return placeable != null;
    }
    internal void RemoveBuilding(string guid)
    {
        bool modified = false;
        if (!FindAllNonAlloc<BuildingPlaceable>(buildings, o => o.guid == guid, out var all))
        {
            Debug.LogWarning("no building found with guid " + guid);
            return;
        }
        foreach(BuildingPlaceable b in all)
        {
            b.Destroy();
            buildings.Remove(b);
            modified = true;
        }
        if (modified)
            OnModified?.Invoke(this);
    }
    internal ScriptPlaceable AddScript(ScriptPlaceable placeable)
    {
        scripts.Add(placeable);

        OnModified?.Invoke(this);

        placeable.Instantiate();
        placeable.script.Reset();
        
        return placeable;
    }
    internal bool TryGetScript(string scriptGUID, out ScriptPlaceable placeable)
    {
        placeable = null;

        if (scripts == null)
            return false;
        
        placeable = scripts.Find(o => o.script.guid == scriptGUID);
        return placeable != null;
    }
    internal void RemoveScript(string guid)
    {
        bool modified = false;
        if (!FindAllNonAlloc<ScriptPlaceable>(scripts, o => o.guid == guid, out var all))
        {
            Debug.LogWarning("no script found with guid " + guid);
            return;
        }
        foreach(ScriptPlaceable d in all)
        {
            d.Destroy();
            scripts.Remove(d);
            modified = true;
        }
        if (modified)
            OnModified?.Invoke(this);
    }
    internal void UpdateScript(string guid, ScriptingFactory.Script newScript)
    {
        if (!TryGetScript(guid, out var placeable))
            return;
        placeable.script = newScript;

        OnModified?.Invoke(this);
    }

    public struct LoadCallbacks
    {
        public System.Action onLoadedPreInstantiate;
        public System.Action onLoadedPostInstantiate;

        public LoadCallbacks(System.Action onLoadedPreInstantiate = null, System.Action onLoadedPostInstantiate = null)
        {
            this.onLoadedPreInstantiate = onLoadedPreInstantiate;
            this.onLoadedPostInstantiate = onLoadedPostInstantiate;
        }
    }
    internal void Instantiate(LoadCallbacks callbacks = default(LoadCallbacks))
    {
        descriptor.Upgrade();
        RoomLoader.Instance.StartCoroutine(InstantiateCR(callbacks));
    }

    IEnumerator InstantiateCR(LoadCallbacks callbacks = default(LoadCallbacks))
    {
        OnLoadingStart?.Invoke(this);
        callbacks.onLoadedPreInstantiate?.Invoke();

        RoomLoader.Instance.SetSunlight(!descriptor.sunlightDisabled);
        RoomLoader.Instance.SetShadows(!descriptor.shadowsDisabled);
        RoomLoader.Instance.SetPlayerLight(descriptor.playerLightEnabled);
        RoomLoader.Instance.SetTimeOfDay(descriptor.timeOfDay, descriptor.sunRotation);

        int i = 0;
        foreach(var p in props)
        {
            p.Instantiate();
        }

        foreach(var b in buildings)
        {
            b.Instantiate();
        }

        i = 0;
        foreach(var p in paintOperations)
        {
            p.Instantiate();
            // if (i++ == 5)
            // {
            //     i = 0;
            //     yield return null;
            // }
        }

        foreach(var p in portals)
        {
            p.Instantiate();
        }
        foreach(var s in scripts)
        {
            s.Instantiate();
        }

        i = 0;
        foreach(var s in stickers)
        {
            s.Instantiate();
            // if (i++ == 5)
            // {
            //     i = 0;
            //     yield return null;
            // }
        }
        
        i = 0;
        foreach(var b in brushes)
        {
            b.Instantiate();
            if (i++ == 10)
            {
                i = 0;
                yield return null;
            }
        }
        callbacks.onLoadedPostInstantiate?.Invoke();
        OnLoaded?.Invoke(this);

        Debug.Log("Loaded room " + GUID);
        yield return null;
    }

    public void GetDependencies(out List<string> animGUIDs)
    {
        animGUIDs = new List<string>();
        foreach(var p in paintOperations)
        {
            if(!animGUIDs.Contains(p.animationGUID))
                animGUIDs.Add(p.animationGUID);
        }

        foreach(var s in stickers)
        {
            if(!animGUIDs.Contains(s.animationGUID))
                animGUIDs.Add(s.animationGUID);
        }
        
        foreach(var b in brushes)
        {
            if(!animGUIDs.Contains(b.descriptor.animationGUID))
                animGUIDs.Add(b.descriptor.animationGUID);
        }

        // TODO: get portals and also store those rooms
    }

    public static Room GetEmpty()
    {
        var r = new Room(System.Guid.NewGuid().ToString());

        return r;
    }
    public static Room Clone(Room room)
    {
        var guid = System.Guid.NewGuid().ToString();
        var r = new Room();
        r.descriptor = room.descriptor;
        r.descriptor.guid = guid;

        r.stickers = new List<StickerPlaceable>(room.stickers);
        r.brushes = new List<BrushPlaceable>(room.brushes);
        r.paintOperations = new List<PaintObjectOperation>(room.paintOperations);
        r.props = new List<PropPlaceable>(room.props);
        r.portals = new List<PortalPlaceable>(room.portals);
        r.buildings = new List<BuildingPlaceable>(room.buildings);
        r.scripts = new List<ScriptPlaceable>(room.scripts);

        return r;
    }

}
}