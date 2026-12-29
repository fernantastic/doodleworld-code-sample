using System.Collections;
using Lean.Transition;
using UnityEngine;

namespace DoodleStudioWorld.WorldStudio
{
public static class Editing
{
    public const string TAG_PLAYER =    "Player";
    public const string TAG_LEVEL =     "Level";
    public const string TAG_SKY =       "Sky";
    public const string TAG_PROP =      "Prop";
    public const string TAG_SPLINE =    "Spline";
    public const string TAG_STICKER =   "Sticker";
    public const string TAG_PORTAL =    "Portal";
    public const string TAG_SCRIPT =    "Script";
    public const string TAG_EDITTRIGGER =      "EditTrigger";

    public const float SKY_TEXTURE_SCALE = 50;

    [System.Flags]
    public enum Tags
    {
        Untagged = 0,
        Player = 1 << 0,
        Level = 1 << 1,
        Sky = 1 << 2,
        Prop = 1 << 3,
        Spline = 1 << 4,
        Sticker = 1 << 5,
        Portal = 1 << 6,
        Script = 1 << 7,
        EditTrigger = 1 << 8,
        All = ~0
    }
    // make a constant that turns tags into strings
    public static bool TestTagMask(string tag, Tags tags)
    {
        var b = (tags & (Tags)System.Enum.Parse(typeof(Tags), tag)) != 0;
        return (tags & (Tags)System.Enum.Parse(typeof(Tags), tag)) != 0;
    }
    public static Tags TagMaskAllBut(Tags tags)
    {
        return Tags.All & ~tags;
    }
    public static bool TagMaskContains(Tags mask, Tags tag)
    {
        return (tag & mask) != 0;
    }
    const Tags MASK_DEFAULT = Tags.Level | Tags.Sky | Tags.Prop | Tags.Spline | Tags.Sticker | Tags.EditTrigger;
    

    [System.Serializable]
    public static class Selection
    {
        public static System.Action<string, bool> OnSelectionChanged;
        public static System.Action OnSelectionCleared;

        static string guid;
        static public string GUID { get { return guid; } }
        static public bool HasSelection { get { return !string.IsNullOrEmpty(GUID); } }

        static string GetSelectableGUID(SelectableTag tag)
        {
            if (tag is SplinePropTag)
            {
                if ((tag as SplinePropTag).TryGetParentGUID(out var splineGUID))
                {
                    return splineGUID;
                }
                else
                {
                    Debug.LogError("SplinePropTag has no parent spline");
                    return null;
                }
            }
            
            if (tag is BuildingPartTag)
                return (tag as BuildingPartTag).buildingGUID;

            return tag.guid;
        }

        static public bool Select(SelectableTag tag)
        {
            return AssignSelection(GetSelectableGUID(tag));
        }


        static bool AssignSelection(string newGUID)
        {
            if (guid == newGUID) return false;
            if (TryGetSelectedInstantiatedObject(out var selectable))
                selectable.SetSelected(false);
            guid = newGUID;
            var valid = !string.IsNullOrEmpty(newGUID);
            if (TryGetSelectedInstantiatedObject(out selectable))
                selectable.SetSelected(true);
            OnSelectionChanged?.Invoke(guid, valid);
            return valid;
        }
        static public void Clear()
        {
            if (TryGetSelectedInstantiatedObject(out var selectable))
                selectable.SetSelected(false);
            guid = null;
            OnSelectionChanged.Invoke(guid, false);
            OnSelectionCleared?.Invoke();
        }

        static public bool TryGetSelectedPlaceable(out Room.Placeable placeable)
        {
            placeable = null;
            if (!HasSelection || RoomFactory.CurrentEditable == null)
                return false;
            
            return RoomFactory.CurrentEditable.Room.TryGetAny(guid, out placeable);
        }

        static public bool TryGetSelectedInstantiatedObject(out SelectableTag selectable)
        {
            selectable = null;
            if (!HasSelection)
                return false;
            return 
                RoomLoader.Instance.TryGetAny(GUID, out selectable);
        }

        static public bool TryGetSelectableTag(Transform transform, out SelectableTag tag)
        {
            return transform.TryGetComponent<SelectableTag>(out tag) ||
                ( transform.parent && transform.parent.TryGetComponent<SelectableTag>(out tag)) ||
                ( transform.parent.parent && transform.parent.parent.TryGetComponent<SelectableTag>(out tag)
            );
        }

    }

    static RaycastHit[] _hits;
    static internal RaycastHit[] Hits { get { 
        if (_hits == null)
            _hits = new RaycastHit[64];
        return _hits;
    }}

    // internal static bool TryRaycastTouch(Vector2 viewportPos, out int hitCount)
    // {
    //     var cam = WorldStudioMain.instance.camera;
    //     Ray ray = new Ray();
    //     ray = cam.ViewportPointToRay(viewportPos);

    //     hitCount = Physics.RaycastNonAlloc(ray, Hits, float.MaxValue);
    //     return hitCount > 0;
    // }

    internal static Vector3 FarCameraPoint { get {
        return WorldStudioMain.instance.camera.ViewportToWorldPoint(new Vector3(0.5f,0.5f,15000));
    }}

    internal static bool Raycast(Camera cam, Ray ray, out Vector3 position, out Vector3 normal, out int hitIndex, Tags mask = MASK_DEFAULT)
    {
        position = normal = Vector3.zero;
        hitIndex = -1;
        var hitCount = Physics.RaycastNonAlloc(ray, Hits, float.MaxValue, -1, TagMaskContains(mask, Tags.EditTrigger) ? QueryTriggerInteraction.Collide : QueryTriggerInteraction.Ignore);
        if (hitCount > 0)
        {
            Vector3 bestPos = FarCameraPoint;
            Vector3 bestNormal = Vector3.zero;
            int bestI = 0;
            for(int i = 0; i < hitCount; i++)
            {
                var hit = Hits[i];
                if (!TestTagMask(hit.collider.gameObject.tag, mask))
                    continue;
                if (Vector3.Distance(cam.transform.position, bestPos) < Vector3.Distance(cam.transform.position, hit.point))
                    continue;

                bestPos = hit.point + hit.normal * 0.02f;
                bestNormal = hit.normal;
                bestI = i;
            }
            position = bestPos;
            normal = bestNormal;   
            hitIndex = bestI;
            return true;
        }
        // Did not hit anything
        return false;
    }

    internal static bool TryRaycastTouchAll(Vector2 viewportPos, out int hitCount)
    {
        var cam = WorldStudioMain.instance.camera;

        Ray ray = new Ray();
        ray = cam.ViewportPointToRay(viewportPos);

        hitCount = Physics.RaycastNonAlloc(ray, Hits, float.MaxValue, -1, QueryTriggerInteraction.Collide);
        return hitCount > 0;
    }

    internal static bool TryRaycastTouch(Vector2 viewportPos, System.Func<RaycastHit, bool> comparison, out RaycastHit hitOut, Tags mask = MASK_DEFAULT)
    {
        var cam = WorldStudioMain.instance.camera;

        var hitIndex = -1;

        Ray ray = new Ray();
        hitOut = new RaycastHit();
        ray = cam.ViewportPointToRay(viewportPos);

        var hitCount = Physics.RaycastNonAlloc(ray, Hits, float.MaxValue, -1, TagMaskContains(mask, Tags.EditTrigger) ? QueryTriggerInteraction.Collide : QueryTriggerInteraction.Ignore);
        if (hitCount > 0)
        {
            Vector3 bestPos = FarCameraPoint;
            Vector3 bestNormal = Vector3.zero;
            int bestI = 0;
            for(int i = 0; i < hitCount; i++)
            {
                var hit = Hits[i];
                if (!comparison(hit))
                    continue;
                if (!TestTagMask(hit.collider.gameObject.tag, mask))
                    continue;
                if (Vector3.Distance(cam.transform.position, bestPos) < Vector3.Distance(cam.transform.position, hit.point))
                    continue;

                bestPos = hit.point;
                bestNormal = hit.normal;
                bestI = i;
            }
            hitIndex = bestI;
            hitOut = Hits[hitIndex];
            return true;
        }
        // Did not hit anything
        return false;
    }

    internal static bool TryRaycastTouch(Vector2 viewportPos, out Vector3 position, out Vector3 normal, out int hitIndex, Tags mask = Tags.All)
    {
        var cam = WorldStudioMain.instance.camera;

        position = normal = Vector3.zero;
        hitIndex = -1;

        Ray ray = cam.ViewportPointToRay(viewportPos);
        return Raycast(cam, ray, out position, out normal, out hitIndex, mask);
    }
    internal static bool TryRaycastTouch(Vector2 viewportPos, out Vector3 position, out MeshRenderer renderer, Tags mask = Tags.All)
    {
        renderer = null;
        if(TryRaycastTouch(viewportPos, out position, out var normal, out int hitIndex, mask: mask))
        {
            Hits[hitIndex].transform.TryGetComponent<MeshRenderer>(out renderer);
            return true;
        }
        return false;
    }
    internal static bool TryRaycastTouch(Vector2 viewportPos, out RaycastHit hit, Tags mask = Tags.All)
    {
        hit = new RaycastHit();
        if(
            TryRaycastTouch(viewportPos, out var position, out var normal, out int hitIndex, mask: mask)
        ) {
            hit = Hits[hitIndex];
            return true;
        }
        return false;
    }

    internal static bool TryRaycastLevel(Vector3 origin, Vector3 forward, out RaycastHit hit)
    {
        var cam = WorldStudioMain.instance.camera;
        hit = new RaycastHit();
        if(Raycast(cam, new Ray(origin, forward), out var position, out var normal, out var hitIndex, mask: Tags.Level))
        {
            hit = Hits[hitIndex];
            return true;
        }
        return false;

    }

    internal static bool ReadStickerAlpha(RaycastHit hit, StickerTag sticker, float alphaThreshold = 0.1f )
    {
        if (
            !sticker.TryGetComponent<Renderer>(out var r) &&
            !sticker.TryGetComponent<SimpleDoodlePlayer>(out var player))
            return false;

        // Try read alpha
        MaterialPropertyBlock mpr = new MaterialPropertyBlock();
        r.GetPropertyBlock(mpr);
        Texture2D tex = (Texture2D)mpr.GetTexture("_MainTex");
        if (tex)
        {
            var texcoord = new Vector2();
            if (hit.collider.GetType() == typeof(BoxCollider))
            {
                texcoord = (Vector2)sticker.transform.InverseTransformPoint(hit.point) + Vector2.one * .5f;
            } else if (hit.collider.GetType() == typeof(MeshCollider))
            {
                texcoord = hit.textureCoord;
            }
            var a = tex.GetPixel(Mathf.FloorToInt(texcoord.x * tex.width), Mathf.FloorToInt(texcoord.y * tex.height)).a;
            if (a > alphaThreshold)
                return true;
        }
        return false;
    }


    internal static bool RaycastSphere(Vector3 worldPosition, float radius, out int hitIndex, Tags mask = MASK_DEFAULT)
    {
        hitIndex = -1;
        // a layer mask that includes everything
        var layerMask = ~0;
        var hitCount = Physics.SphereCastNonAlloc(worldPosition, radius, Vector3.up, Hits, float.MaxValue, layerMask, QueryTriggerInteraction.Collide);
        if (hitCount > 0)
        {
            Vector3 bestPos = Vector3.one * float.MaxValue;
            int bestI = 0;
            for(int i = 0; i < hitCount; i++)
            {
                var hit = Hits[i];
                if (!TestTagMask(hit.collider.gameObject.tag, mask))
                    continue;
                if (Vector3.Distance(worldPosition, bestPos) < Vector3.Distance(worldPosition, hit.point))
                    continue;

                bestPos = hit.point;
                bestI = i;
            }
            hitIndex = bestI;
            return true;
        }
        // Did not hit anything
        return false;
    }
    internal static bool TryRaycastSphereEditTriggers(Vector3 worldPosition, float radius, out int hitIndex, out Vector3 hitPosition, string ignoreBuildingGUID = null)
    {
        hitIndex = -1;
        hitPosition = Vector3.zero;
        // a layer mask that includes everything
        var layerMask = ~0;
        var hitCount = Physics.SphereCastNonAlloc(worldPosition, radius, Vector3.up, Hits, radius, layerMask, QueryTriggerInteraction.Collide);

        if (hitCount > 0)
        {
            bool found = false;
            Vector3 bestPos = Vector3.one * float.MaxValue;
            int bestI = 0;
            for(int i = 0; i < hitCount; i++)
            {
                var hit = Hits[i];

                var t = hit.collider.gameObject.tag;
                if (t != TAG_EDITTRIGGER)
                    continue;

                // only triggers in the same plane
                // if (Mathf.Abs(hit.transform.position.y - worldPosition.y) > .1f)
                //     continue;

                
                var buildPart = hit.collider.gameObject.GetComponentInParent<BuildingPartTag>();

                if (buildPart == null)
                    continue;
                
                if (!string.IsNullOrEmpty(ignoreBuildingGUID) && buildPart.buildingGUID == ignoreBuildingGUID)
                    continue;

                if (!BuildingFactory.TryGetBuildingPart(buildPart.buildingGUID, buildPart.guid, out var part))
                    continue;
                
                switch(part.type)
                {
                    case BuildingFactory.PartType.Floor:
                    // Debug.Log("Ignoring floor");
                    continue;
                }

                if (Vector3.Distance(worldPosition, bestPos) < Vector3.Distance(worldPosition, hit.transform.position))
                    continue;

                bestPos = hit.transform.position;
                bestI = i;
                found = true;
            }
            hitIndex = bestI;
            hitPosition = bestPos;
            return found;
        }
        // Did not hit anything
        return false;
    }

    // on XZ plane
    internal static bool TryRaycastTouchToPlane(Vector2 viewportPos, out Vector3 point, float height = 0)
    {
        var cam = WorldStudioMain.instance.camera;

        point = Vector3.zero;
        return TryRaycastTouchToPlane(viewportPos, out point, new Plane(Vector3.up, Vector3.up * height));
    }

    internal static bool TryRaycastTouchToPlane(Vector2 viewportPos, out Vector3 point, Plane plane)
    {
        var cam = WorldStudioMain.instance.camera;

        point = Vector3.zero;
        Ray ray = cam.ViewportPointToRay(viewportPos);
        if (plane.Raycast(ray, out var enter))
        {
            point = ray.GetPoint(enter);
            return true;
        }
        return false;
    }

    internal static bool TryRaycastTouchToSticker(Vector2 viewportPos, Transform sticker, out Vector3 pointWorld)
    {

        return TryRaycastTouchToPlane(viewportPos, out pointWorld, new Plane(sticker.forward, sticker.position));

        var c = sticker.GetComponentInChildren<Collider>();
        bool r = c.Raycast(WorldStudioMain.instance.camera.ViewportPointToRay(viewportPos), out var hit, float.MaxValue);
        pointWorld = hit.point;
        return r;
    }

    internal static bool GetPlacePositionAndNormal(Vector2 viewportPos, Placement.PlaceMode placeMode, out Vector3 position, out Vector3 normal, out MeshRenderer renderer, out float size)
    {
        position = normal = Vector3.zero;
        renderer = null;

        var mask = Editing.Tags.Level | Editing.Tags.Sky | Editing.Tags.Prop;

        if (placeMode == Placement.PlaceMode.StandingSingle)
            mask = Editing.Tags.Level; // TODO: allow for building floors, but not walls

        size = 1;
        if (Editing.TryRaycastTouch(viewportPos, out var hit, mask))
        {
            position = hit.point + hit.normal * 0.05f;
            normal = hit.normal;

            hit.collider.TryGetComponent<MeshRenderer>(out renderer);

            if (hit.collider.gameObject.tag == Editing.TAG_SKY)
            {
                size = Placement.SKY_STICKER_SIZE_MULTIPLIER;
                position = hit.point + hit.normal * 250;
            }

            return true;
        }
        // Did not hit anything
        return false;
    }

    internal static void PlaceSticker(RectInputHandler.TouchData touchData, Room.StickerPlaceable placeable, 
        bool alignToCamera = false, bool rotateFromCursor = false, Vector3 prevPos = default)
    {
        var mask = Editing.Tags.Level | Editing.Tags.Sky | Editing.Tags.Prop;
        var cam = WorldStudioMain.instance.camera;

        if (placeable.placeMode == Placement.PlaceMode.StandingSingle)
            mask = Editing.Tags.Level; // TODO: allow for building floors, but not walls
        
        if (!Editing.TryRaycastTouch(touchData.posLast, out var hit, mask))
            return;
        
        var position = hit.point + hit.normal * 0.05f;
        var normal = hit.normal;
        
        var angles = Quaternion.FromToRotation(Vector3.up, normal).eulerAngles;

        if (rotateFromCursor)
        {
            var d = prevPos - position;
            d.y = 0;
            angles = Quaternion.FromToRotation(Vector3.forward, d.normalized).eulerAngles;
            position = prevPos;
        } else if (alignToCamera)
        {
            var p = cam.transform.position;
            p.y = position.y;
            angles = Quaternion.FromToRotation(Vector3.forward, (position - p).normalized).eulerAngles;
        }

        if (placeable.placeMode == Placement.PlaceMode.Sticker)
        {
            var p = cam.transform.position;
            p.y = position.y;
            // angles = Quaternion.FromToRotation(Vector3.forward, -(position - p).normalized).eulerAngles;
            angles = Quaternion.FromToRotation(Vector3.down, normal).eulerAngles;
            // Debug.DrawLine(hit.point, hit.point + hit.normal * .5f, Color.red, .2f);
            // Debug.DrawLine(hit.point, hit.point + (angles) * .5f, Color.blue, .2f);
        }

        placeable.SetPositionAndRotation(position, angles);
        // if (hit.collider.gameObject.tag == Editing.TAG_SKY)
        // {
        //     size = Placement.SKY_STICKER_SIZE_MULTIPLIER;
        //     position = hit.point + hit.normal * 250;
        // }
        // stickerTag.SetSize(size);

        // stickerTag.transform.position = position;
        // stickerTag.transform.up = normal;

        // stickerTag.PlaceQuad(placeMode);
    }
}
}