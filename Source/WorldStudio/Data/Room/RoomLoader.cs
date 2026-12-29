using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Threading;
using System.Linq;
using DoodleStudioWorld.DoodleStudio;
using System.Runtime.InteropServices;

namespace DoodleStudioWorld.WorldStudio
{
using StickerPlaceable = Room.StickerPlaceable;
using PropPlaceable = Room.PropPlaceable;
using BrushPlaceable = Room.BrushPlaceable;
using RuntimeAnimationBrush = SplineFactory.RuntimeAnimationBrush;
using PortalPlaceable = Room.PortalPlaceable;
using PaintObjectOperation = Room.PaintObjectOperation;
using BuildingPlaceable = Room.BuildingPlaceable;
using RuntimeBuilding = BuildingFactory.RuntimeBuilding;
using ScriptPlaceable = Room.ScriptPlaceable;
public class RoomLoader : MonoBehaviour
{
    public Transform roomParent;
    public Camera mainCamera;
    public Material stickerMaterial;
    public Material paintableMaterial;
    public GameObject splinePrefab;
    public Texture2D clearTexture;
    public Texture2D whiteTexture;
    public Texture2D checkerTexture;
    public Material buildingMaterial;
    public Material buildingGUIMaterial;

    public Light sun;
    public Light playerLight;

    public Renderer envRenderer;
    AnimationFactory.RuntimeAsset envAnimation;
    MaterialPropertyBlock envMpr;
    public AnimationFactory.RuntimeAsset PaintableEnvironment { get { return envAnimation; } }

    Dictionary<string, StickerTag> stickers;
    Dictionary<string, SplineTag> brushes;
    Dictionary<string, PaintableTag> paintables;
    Dictionary<string, PropTag> props;
    Dictionary<string, RuntimeBuilding> buildings;
    Dictionary<string, PortalTag> portals;
    Dictionary<string, ScriptTag> scriptTriggers;

    internal float _roomTime;
    internal bool IsPlayheadAtStart { get { return Mathf.Approximately(_roomTime,0); }}
    static internal System.Action OnPlayheadReset;

    static RoomLoader _instance;
    static public RoomLoader Instance { get {
        if (_instance == null)
            _instance = FindObjectOfType<RoomLoader>();
        return _instance;
    }}
    void OnEnable()
    {
        _instance = this;

        stickers = new Dictionary<string, StickerTag>();
        paintables = new Dictionary<string, PaintableTag>();
        props = new Dictionary<string, PropTag>();
        brushes = new Dictionary<string, SplineTag>();
        portals = new Dictionary<string, PortalTag>();
        buildings = new Dictionary<string, RuntimeBuilding>();
        scriptTriggers = new Dictionary<string, ScriptTag>();
    }

    void Update()
    {
        if (WorldStudioMain.instance.PlayMode == WorldStudioMain.RuntimeMode.Play)
            _roomTime += Time.deltaTime;
        
        // envAnimation.TryGetEditableFrame(0, out var frame);
        // envMpr.SetTexture("_MainTex", frame.Texture);
        // envRenderer.SetPropertyBlock(envMpr);

        if (Application.isEditor)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                LoadRoom("ed57ea29-41be-4120-9bab-33df1f393438");
            }
        }
    }
    
    internal void DebugDicts(out Dictionary<string, StickerTag> stickers, out Dictionary<string, SplineTag> brushes, out Dictionary<string, PaintableTag> paintables, out Dictionary<string, PropTag> props, out Dictionary<string, PortalTag> portals, out Dictionary<string, RuntimeBuilding> buildings, out Dictionary<string, ScriptTag> scriptTriggers)
    {
        stickers = this.stickers;
        brushes = this.brushes;
        paintables = this.paintables;
        props = this.props;
        portals = this.portals;
        buildings = this.buildings;
        scriptTriggers = this.scriptTriggers;
    }

    public void TransitionToRoom(string roomGUID)
    {
        System.Action onLoaded = () => {};
        WorldStudioMain.instance.DoTransition(
            OnMiddle: () => { LoadRoom(roomGUID, onComplete: () => onLoaded?.Invoke()); },
            TriggerEndAction: onLoaded
        );
    }

    void OnRoomSelected(string guid)
    {
        LoadRoom(guid);
    }

    public void ClearRoom()
    {
        roomParent.DestroyAllChildren();

        foreach(var p in FindObjectsOfType<PaintableTag>())
        {
            p.Clear();
        }

        stickers.Clear();
        paintables.Clear();
        props.Clear();
        brushes.Clear();
        portals.Clear();
        buildings.Clear();
        scriptTriggers.Clear();

        if (envAnimation != null)
        {
            envAnimation.Unload();
            envAnimation = null;
        }

        envAnimation = AnimationFactory.RuntimeAsset.GetEmpty(DoodleStudio.Animation.GetEmpty(512, 512));
        envMpr = new MaterialPropertyBlock();
        envAnimation.TryGetEditableFrame(0, out var frame);
        envMpr.SetTexture("_MainTex", frame.Texture);
        envRenderer.SetPropertyBlock(envMpr);

        Undo.World.Clear();
    }

    internal void LoadRoom(string guid = null, bool clone = false, System.Action onComplete = null)
    {
        ClearRoom();

        // TODO: load from room
        foreach(var p in FindObjectsOfType<PaintableTag>())
        {
            if (!paintables.ContainsKey(p.guid))
                paintables.Add(p.guid, p);
        }

        RoomFactory.Load(guid, clone: clone, 
            callbacks: new Room.LoadCallbacks(
                onLoadedPreInstantiate: () => {

                    RewindRoom();
                    WorldStudioMain.instance.cameraAndInput.CenterEditCameraToPlayer();

                },
                onLoadedPostInstantiate: () => {

                    onComplete?.Invoke();
                }
            )
        );
    }


    public void SaveRoom(System.Action<bool> onComplete = null)
    {
        // If the player start position is the default, set it to the current player position.
        if (Vector3.Distance(
            RoomFactory.CurrentEditable.Room.descriptor.playerStartPosition, 
            Room.RoomDescriptor.DEFAULT.playerStartPosition) < 0.1f)
        {
            SetPlayerPosition();
        }

        RoomFactory.CurrentEditable.SaveToFile(onComplete);
    }

    internal void RewindRoom()
    {
        var d = RoomFactory.CurrentEditable.Room.descriptor;
        Player.Instance.SetPositionAndRotation(
            d.playerStartPosition,
            d.playerStartRotation
        );
        ResetPlayerAnimation();
        _roomTime = 0;
        OnPlayheadReset?.Invoke();
    }

    internal void SetPlayerPosition()
    {
        RoomFactory.CurrentEditable.Room.descriptor.playerStartPosition = Player.Instance.GetWalkerPosition();
        RoomFactory.CurrentEditable.Room.descriptor.playerStartRotation = Player.Instance.GetWalkerRotation();
    }
    internal void SetPlayerAnimation(string guidIdle, string guidWalk)
    {
        if (string.IsNullOrEmpty(guidIdle))
            guidIdle = "649e0053-b8ff-43a2-8606-c301464de4a8"; // default
        if (string.IsNullOrEmpty(guidWalk))
            guidWalk = "1ab0cd3d-4371-4d92-be48-7c9fe568d1de"; // default
        Player.Instance.SetAnimation(guidIdle, guidWalk);
    }
    internal void PreviewPlayerAnimation(string guid)
    {
        if (string.IsNullOrEmpty(guid))
            return;
        Player.Instance.SetAnimation(guid, guid);
    }
    internal void ResetPlayerAnimation()
    {
        var d = RoomFactory.CurrentEditable.Room.descriptor;
        SetPlayerAnimation(d.playerAnimationGUIDidle, d.playerAnimationGUIDwalk);
    }

    internal void SetSunlight(bool on)
    {
        sun.enabled = on;
        RenderSettings.ambientLight = on ? new Color(224f/255f,224f/255f,224f/255f) : new Color(114f/255f,114f/255f,114f/255f);
    }
    internal void SetShadows(bool on)
    {
        sun.shadows = playerLight.shadows = on ? LightShadows.Hard : LightShadows.None;
    }
    internal void SetPlayerLight(bool on)
    {
        playerLight.enabled = on;
    }
    internal void SetTimeOfDay(float time01, float rotation)
    {
        sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(0, 190, time01), 180 + 360 * rotation, 0);
        sun.shadowStrength = Mathf.Lerp(1, 0, (Vector3.SignedAngle(Vector3.down, sun.transform.forward, Vector3.up) - 70) / 15f);
    }

    public bool TryGetAny(string guid, out SelectableTag selectable)
    {
        if (stickers.TryGetValue(guid, out var sticker))
        {
            selectable = sticker;
            return true;
        }
        // if (paintables.TryGetValue(guid, out var paintable))
        // {
        //     selectable = paintable;
        //     return true;
        // }
        if (props.TryGetValue(guid, out var prop))
        {
            selectable = prop;
            return true;
        }
        if (brushes.TryGetValue(guid, out var brush))
        {
            selectable = brush;
            return true;
        }
        if (portals.TryGetValue(guid, out var portal))
        {
            selectable = portal;
            return true;
        }
        // if (buildings.TryGetValue(guid, out var building))
        // {
        //     selectable = building;
        //     return true;
        // }
        if (scriptTriggers.TryGetValue(guid, out var script))
        {
            selectable = script;
            return true;
        }

        selectable = null;
        Debug.LogWarningFormat("Could not find selectable with guid {0}", guid);
        return false;
    }

    internal bool TryMakeStickerObject(out StickerTag tag)
    {
        tag = null;
        
        var go = Instantiate(splinePrefab);
        go.transform.SetParent(RoomLoader.Instance.roomParent);
        
        var bc = go.GetComponentInChildren<BoxCollider>();
        bc.size = new Vector3(1, 1, .1f);
        go.tag = Editing.TAG_STICKER;

        tag = go.AddComponent<StickerTag>();
        
        GameObject.Destroy(go.GetComponentInChildren<SimpleDoodlePlayer>());
        tag.player = go.AddComponent<SimpleDoodlePlayer>();;
        tag.player.SetMaterial(stickerMaterial);

        return true;
    }

    public void PlaceSticker(StickerPlaceable placeable)
    {
        if (!AnimationFactory.TryGet(placeable.animationGUID, out var file))
            return;

        if (!TryMakeStickerObject(out var stickerTag))
            return;

        stickerTag.transform.SetParent(RoomLoader.Instance.roomParent);
        
        stickerTag.guid = placeable.guid;

        stickers.Add(placeable.guid, stickerTag);
    }
    public bool TryGetSticker(string guid, out StickerTag sticker)
    {
        return stickers.TryGetValue(guid, out sticker);
    }
    public void RemoveSticker(
        string stickerGUID
    )
    {
        if (stickers.ContainsKey(stickerGUID))
        {
            var sticker = stickers[stickerGUID];
            stickers.Remove(stickerGUID);
            
            Destroy(sticker.gameObject);
        }
    }
    
    public void PaintObject(PaintObjectOperation paintOp)
    {
        PaintableTag paintable = null;
        if (string.IsNullOrEmpty(paintOp.paintableGUID))
        {
            Debug.LogWarning("Invalid paint operation, paintable GUID is null");
            return;
        }

        // If there is a prop value, the paintable is a child of a prop, we'll look there.
        if (!string.IsNullOrEmpty(paintOp.parentPropGUID))
        {
            if (!props.TryGetValue(paintOp.parentPropGUID, out var prop))
            {
                Debug.LogWarning("Can't find propID: " + paintOp.parentPropGUID + " for paintableID: " + paintOp.paintableGUID);
            }
            if (!prop || !prop.TryFindPaintable(paintOp.paintableGUID, out paintable))
            {
                Debug.LogWarning("Can't find child paintable " + paintOp.paintableGUID + " in propID: " + paintOp.parentPropGUID);
                return;
            }
        }
        // Otherwise we look for a paintable out in the wild (maybe in the unity scene)
        else if (!paintables.TryGetValue(paintOp.paintableGUID, out paintable))
        {
            Debug.LogWarning("Could not find paintable with id " + paintOp.paintableGUID);
            return;
        }

        paintable.SetPaint(paintOp.animationGUID, paintOp.tiledTextureSize, paintableMaterial);
    }

    internal bool TryMakeBrushObject(out SplineTag tag)
    {
        tag = null;

        var go = new GameObject("Brush");
        go.transform.SetParent(RoomLoader.Instance.roomParent);

        tag = go.AddComponent<SplineTag>();

        return true;
    }
    internal bool TryMakeBrushPartObject(out SplinePropTag tag)
    {
        tag = null;
        if (!WorldStudioMain.instance.TryGetSplinePropPrefab(out var prefabInfo))
        {
            Debug.LogWarning("No spline prefab");
            return false;
        }
        var go = Instantiate(prefabInfo.prefab);

        if (!go.TryGetComponent<SplinePropTag>(out tag))
        {
            tag = go.AddComponent<SplinePropTag>();
        }

        foreach(var c in tag.GetComponentsInChildren<Collider>())
        {
            c.tag = Editing.TAG_SPLINE;
        }
        
        go.transform.ResetTRS();

        return true;
    }
    public void PlaceBrush(BrushPlaceable placeable, SplineTag tag = null)
    {
        if (tag == null)
        {
            var b = new RuntimeAnimationBrush(placeable.descriptor);

            b.Instantiate(out tag);
            foreach(var k in placeable.knots)
            {
                b.AddKnot(
                    k.position, new Quaternion(
                    k.rotation.x, k.rotation.y, k.rotation.z, k.rotation.w)
                );
            }
            b.End();
            tag.runtimeBrush = b;

        }
        tag.guid = placeable.guid;
        tag.RefreshBounds();

        if (brushes.ContainsKey(placeable.guid))
        {
            Debug.LogWarning("Brush already exists with guid " + placeable.guid);
            return;
        }
        brushes.TryAdd(placeable.guid, tag);
    }
    public void RemoveBrush(
        string brushGUID
    )
    {
        if (brushes.ContainsKey(brushGUID))
        {
            var brush = brushes[brushGUID];
            brushes.Remove(brushGUID);
            
            Destroy(brush.gameObject);
        }
    }
    public bool TryGetBrush(string guid, out SplineTag brush)
    {
        return brushes.TryGetValue(guid, out brush);
    }

    // Also used by preview
    internal bool TryMakePropObject(string propPrefabGUID, out PropTag tag)
    {
        tag = null;
        if (!WorldStudioMain.instance.TryGetPropPrefab(propPrefabGUID, out var propInfo))
        {
            Debug.LogWarning("No prop prefab with GUID " + propPrefabGUID);
            return false;
        }
        var go = Instantiate(propInfo.prefab);
        if (!go.TryGetComponent<PropTag>(out tag))
        {
            Debug.LogWarning("Prop has no prop tag. Adding it, but this is undesirable");
            tag = go.AddComponent<PropTag>();
        }
        
        go.transform.ResetTRS();

        if (tag.TryGetComponent<InteractableTag>(out var interactable))
        {
            interactable.OnStartedPlacing();
        }

        return true;
    }

    public PropTag PlaceProp(PropPlaceable placeable)
    {
        if (!TryMakePropObject(placeable.propPrefabGUID, out var prop))
            return null;

        prop.transform.SetParent(RoomLoader.Instance.roomParent);
        
        prop.transform.position = placeable.position;
        prop.transform.rotation = Quaternion.Euler(placeable.rotation);
        prop.transform.localScale = Vector3.one
         * placeable.scale;

        prop.guid = placeable.guid;

        foreach(var p in prop.paintables)
        {
            if (p.TryGetComponent<Collider>(out var collider))
            {
                collider.tag = Editing.TAG_PROP;
            }
        }

        props.Add(placeable.guid, prop);

        if (prop.TryGetComponent<InteractableTag>(out var interactable))
        {
            interactable.OnPlaced();
        }

        return prop;
    }
    public bool TryGetProp(string guid, out PropTag prop)
    {
        return props.TryGetValue(guid, out prop);
    }
    public void RemoveProp(
        string guid
    )
    {
        if (props.ContainsKey(guid))
        {
            var prop = props[guid];
            props.Remove(guid);
            
            Destroy(prop.gameObject);
        }
    }

    // Also used by preview
    internal bool TryMakeBuildingPart(string buildingGUID, BuildingFactory.BuildingDescriptor.Part part, out PropTag tag, out BuildingPartTag buildingPart, BuildingFactory.RoofType roofType = BuildingFactory.RoofType.None)
    {
        buildingPart = null; tag = null;
        if (!WorldStudioMain.instance.TryGetBuildingPrefab(part.type, out var buildingPartInfo, roofType))
        {
            Debug.LogWarning("No building prefab with GUID " + part.type.ToString());
            return false;
        }
        var go = Instantiate(buildingPartInfo.prefab);
        if (!go.TryGetComponent<PropTag>(out tag))
        {
            // Debug.LogWarning("Building part has no prop tag. Adding it, but this is undesirable");
            tag = go.AddComponent<PropTag>();
        }
        if (!go.TryGetComponent<BuildingPartTag>(out buildingPart))
        {
            // Debug.LogWarning("Building part has no building tag. Adding it, but this is undesirable");
            buildingPart = go.AddComponent<BuildingPartTag>();
        }
        buildingPart.guid = part.guid;
        buildingPart.buildingGUID = buildingGUID;

        foreach(var p in tag.paintables)
        {
            if (p.TryGetComponent<Collider>(out var collider))
            {
                collider.tag = Editing.TAG_PROP;
            }
        }
        switch(part.type)
        {
            case BuildingFactory.PartType.Wall:
            buildingPart.gameObject.AddCornerEditTriggers(bl: true, tl: true, top: true);
            break;
            case BuildingFactory.PartType.Roof:
            case BuildingFactory.PartType.Floor:
            buildingPart.gameObject.AddCornerEditTriggers(bl: true, tl: true, tr: true, br: true, top: false);
            break;
            case BuildingFactory.PartType.Block:
            buildingPart.gameObject.AddCornerEditTriggers(bl: true, tl: true, tr: true, br: true, top: true);
            break;
        }

        buildingPart.RefreshBounds();
        
        go.transform.ResetTRS();

        return true;
    }

    public void PlaceBuilding(BuildingPlaceable placeable)
    {
        RuntimeBuilding b = null;
        
        b = new RuntimeBuilding(placeable.descriptor);
        b.Instantiate();

        b.gameObject.transform.position = placeable.position;
        b.gameObject.transform.rotation = Quaternion.Euler(placeable.rotation);
        b.gameObject.transform.localScale = placeable.scale * Vector3.one;
        
        for (int i = 0; i < b.descriptor.parts.Count; i++)
        {
            if (!b.TryGetPartObject(i, out var buildingPartTag))
            {
                Debug.LogWarning("Could not get part object for part " + i);
                continue;
            }
            buildingPartTag.buildingGUID = placeable.guid;

            PropTag prop = null;
            if (!buildingPartTag.TryGetComponent<PropTag>(out prop))
            {
                Debug.LogWarning("Building part has no prop tag. Adding it, but this is undesirable");
                prop = buildingPartTag.gameObject.AddComponent<PropTag>();
            }
            prop.guid = b.descriptor.parts[i].guid;
            
            props.Add(prop.guid, prop);

            foreach(var r in buildingPartTag.GetComponentsInChildren<Renderer>())
            {
                r.material = buildingMaterial;
            }
        }
        b.End();

        buildings.Add(placeable.guid, b);
    }
    public void RemoveBuilding(
        string buildingGUID
    )
    {
        if (buildings.ContainsKey(buildingGUID))
        {
            var building = buildings[buildingGUID];

            foreach(var p in building.gameObject.GetComponentsInChildren<PropTag>())
            {
                props.Remove(p.guid);
            }
            
            buildings.Remove(buildingGUID);
            
            Destroy(building.gameObject);
        }
    }
    internal bool TryGetBuilding(string buildingGUID, out RuntimeBuilding building)
    {
        building = null;

        if (string.IsNullOrEmpty(buildingGUID))
            return false;
        
        if (buildings.TryGetValue(buildingGUID, out building))
        {
            return true;
        }
        return false;
    }


    internal bool TryMakePortalObject(out PortalTag tag)
    {
        tag = null;
        if (!WorldStudioMain.instance.TryGetPortalPrefab(out var propInfo))
        {
            Debug.LogWarning("No portal prefab");
            return false;
        }
        var go = Instantiate(propInfo.prefab);
        if (!go.TryGetComponent<PortalTag>(out tag))
        {
            Debug.LogWarning("Prop has no prop tag. Adding it, but this is undesirable");
            tag = go.AddComponent<PortalTag>();
        }
        
        go.transform.ResetTRS();

        return true;
    }

    public PortalTag PlacePortal(PortalPlaceable placeable)
    {
        if (!TryMakePortalObject(out var portal))
            return null;

        portal.transform.SetParent(RoomLoader.Instance.roomParent);
        
        portal.transform.position = placeable.position;
        portal.transform.rotation = Quaternion.Euler(placeable.rotation);
        portal.transform.localScale = Vector3.one
         * placeable.scale;

        portal.guid = placeable.guid;

        var textureSetter = portal.GetComponentInChildren<QueerSpace.SetTexture>();
        if (textureSetter && RoomFactory.TryGet(placeable.roomGUID, out var room) && room.Thumbnail)
        {
            textureSetter.texture = room.Thumbnail;
            textureSetter.Apply();
        }

        if (portal.TryGetComponent<Collider>(out var c))
            c.tag = Editing.TAG_PORTAL;

        portals.Add(placeable.guid, portal);

        return portal;
    }
    public void TryGetPortal(string guid, out PortalTag portal)
    {
        portal = null;
        if (portals.TryGetValue(guid, out portal))
        {
            return;
        }
    }
    public void RemovePortal(
        string guid
    )
    {
        if (portals.ContainsKey(guid))
        {
            var portal = portals[guid];
            portals.Remove(guid);
            
            Destroy(portal.gameObject);
        }
    }
    public ScriptTag PlaceScriptTrigger(Room.ScriptPlaceable placeable)
    {
        if (!TryMakeScriptObject(out var trigger))
            return null;

        trigger.transform.SetParent(RoomLoader.Instance.roomParent);
        
        trigger.transform.position = placeable.position;
        trigger.transform.rotation = Quaternion.Euler(placeable.rotation);
        trigger.transform.localScale = Vector3.one
         * placeable.scale;

        trigger.guid = placeable.guid;
        trigger.scriptGUID = placeable.script.guid;
        trigger.script = placeable.script;
        trigger.SetType(trigger.script.Type);

        if (!trigger.TryGetComponent<InteractableTag>(out var interactable))
        {
            Debug.LogWarning("Script trigger has no interactable tag. Adding it, but this is undesirable");
            interactable = trigger.gameObject.AddComponent<InteractableTag>();
        }
        
        scriptTriggers.Add(placeable.guid, trigger);

        interactable.OnInteract.AddListener(() => {
            if (TryGetScriptTrigger(trigger.scriptGUID, out var script))
            {
                script.script.OnInteract();
            } else {
                Debug.LogWarning($"No script found {trigger.scriptGUID}");
            }
        });

        return trigger;
    }
    public void RemoveScriptTrigger(
        string guid
    )
    {
        if (scriptTriggers.ContainsKey(guid))
        {
            var script = scriptTriggers[guid];
            scriptTriggers.Remove(guid);

            Destroy(script.gameObject);
        }
        else
        {
            Debug.LogWarning($"No script trigger found {guid}");
        }
    }
    internal bool TryGetScriptTrigger(string scriptGUID, out ScriptTag tag)
    {
        tag = null;

        if (string.IsNullOrEmpty(scriptGUID))
        {
            Debug.LogWarning("Script GUID is null or empty");
            return false;
        }
        
        if (scriptTriggers.TryGetValue(scriptGUID, out tag))
            return true;
        
        Debug.LogWarning($"No script trigger found {scriptGUID}");
        return false;
    }
    internal bool TryMakeScriptObject(out ScriptTag scriptTrigger)
    {
        scriptTrigger = null;
        if (!WorldStudioMain.instance.TryGetScriptPrefab(out var propInfo))
        {
            Debug.LogWarning("No script prefab");
            return false;
        }
        var go = Instantiate(propInfo.prefab);
        if (!go.TryGetComponent<ScriptTag>(out scriptTrigger))
        {
            Debug.LogWarning("Script has no script tag. Adding it, but this is undesirable");
            scriptTrigger = go.AddComponent<ScriptTag>();
        }
        
        go.transform.ResetTRS();

        return true;
    }

    // GUI
    public void NewRoom() => LoadRoom();
    public void NewDefault() => LoadRoom(RoomFactory.ROOM_DEFAULT_GUID, clone: true);
}
}