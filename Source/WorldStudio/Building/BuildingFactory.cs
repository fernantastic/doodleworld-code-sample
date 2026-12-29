using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio {

public static class BuildingFactory
{
    public enum PartType
    {
        Wall, Floor, 
        Roof,
        Block
    }
    public enum RoofType
    {
        None, Flat, Slanted, Curved
    }
    // internal static GameObject ItemPrefab { get { return RoomLoader.Instance.splinePrefab; }}

    [System.Serializable]
    public class BuildingDescriptor
    {
        public string guid;
        public BuildingSettings settings;

        [System.Serializable]
        public class Part {
            public string guid;
            public BuildingFactory.PartType type;
            public Vector3 localPosition;
            public Vector4 localRotation;
            public Vector3 localScale;
            public Vector3 from;
            public Vector3 to;

            public Part(BuildingFactory.PartType type)
            {
                this.guid = System.Guid.NewGuid().ToString();
                this.type = type;
            }
        }
        public List<Part> parts;

        internal bool IsValid { get { return true; } }

        public BuildingDescriptor()
        {
            this.guid = System.Guid.NewGuid().ToString();
            this.settings = BuildingSettings.DEFAULT;
            this.parts = new List<Part>();
        }
        public BuildingDescriptor(BuildingDescriptor descriptor)
        {
            this.guid = System.Guid.NewGuid().ToString();
            this.settings = descriptor.settings;
            this.parts = new List<Part>(descriptor.parts);
        }
    }

    [System.Serializable]
    public struct BuildingSettings
    {
        public bool makeStatic;
        public float stories;
        public RoofType roofType;

        public const float MIN_STORIES = .125f;

        public static BuildingSettings DEFAULT { get {
            return new BuildingSettings() {
                makeStatic = true,
                stories = 2,
                roofType = RoofType.Slanted
            };
        }}
    }

    [System.Serializable]
    public class RuntimeBuilding
    {
        public BuildingDescriptor descriptor;

        internal GameObject gameObject;
        internal Transform partsContainer;

        Dictionary<string, BuildingPartTag> partObjects;
        internal Dictionary<string, BuildingPartTag>.ValueCollection PartObjects { get { return partObjects.Values; }}

        internal bool Valid { get { return gameObject != null; }}

        public RuntimeBuilding(BuildingDescriptor descriptor) {
            // this.descriptor = new BuildingDescriptor(descriptor);
            this.descriptor = descriptor;
        }

        internal void Instantiate(System.Action<GameObject> actionOnPrefab = null)
        {
            gameObject = new GameObject("Building");
            gameObject.transform.SetParent(RoomLoader.Instance.roomParent);
            gameObject.transform.ResetTRS();

            partsContainer = new GameObject("Parts Container").transform;
            partsContainer.SetParent(gameObject.transform);
            partsContainer.ResetTRS();

            partObjects = new Dictionary<string, BuildingPartTag>();
            for (int i = 0; i < descriptor.parts.Count; i++)
            {
                InstantiatePart(i);
                PlacePart(i);
            }
        }
        
        internal int AddPart(PartType type)
        {
            if (gameObject == null)
                Instantiate();
            
            var part = new BuildingDescriptor.Part(type);
            descriptor.parts.Add(part);
            InstantiatePart(descriptor.parts.Count - 1);
            return descriptor.parts.Count - 1;
        }

        internal void StartEditingPart(int index)
        {
            if (!TryGetPartObject(index, out var partObject))
            {
                Debug.LogWarning("Could not start editing part at index " + index + " because it does not exist");
                return;
            }
            foreach(var c in partObject.GetComponentsInChildren<Collider>())
            {
                c.enabled = false;
            }
        }
        internal void FinishEditingPart(int index)
        {
            if (!TryGetPartObject(index, out var partObject))
            {
                Debug.LogWarning("Could not finish editing part at index " + index + " because it does not exist");
                return;
            }
            foreach(var c in partObject.GetComponentsInChildren<Collider>())
            {
                c.enabled = true;
            }
        }
        internal void CancelPart(int index)
        {
            if (!TryGetPartObject(index, out var partObject))
            {
                Debug.LogWarning("Could not cancel part at index " + index + " because it does not exist");
                return;
            }
            Object.Destroy(partObject.gameObject);
            descriptor.parts.RemoveAt(index);
        }

        internal void End()
        {
            if (!Valid) return; 

            UpdateSeeThruState(false);
            
            if (gameObject && descriptor.settings.makeStatic)
                StaticBatchingUtility.Combine(gameObject);
        }

        internal void Destroy()
        {
            Object.Destroy(gameObject);
        }

        internal void Refresh(BuildingSettings settings)
        {
            this.descriptor.settings = settings;
            for (int i = 0; i < descriptor.parts.Count; i++)
            {
                PlacePart(i);
            }
        }

        internal void InstantiatePart(int index)
        {
            if (index >= descriptor.parts.Count)
            {
                Debug.LogWarning("Could not instantiate building part at index " + index + " because it is out of range");
                return;
            }
            var part = descriptor.parts[index];
            if (partObjects.ContainsKey(part.guid))
            {
                Debug.LogWarning("Could not instantiate building part at index " + index + " because it already exists");
                return;
            }

            if (!RoomLoader.Instance.TryMakeBuildingPart(descriptor.guid, part, out var propTag, out var buildingTag, descriptor.settings.roofType))
            {
                Debug.LogWarning("Could not create building part of type " + part.type.ToString());
                return;
            }
            buildingTag.transform.SetParent(partsContainer);
            buildingTag.transform.ResetTRS();

            foreach(var r in buildingTag.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterial = RoomLoader.Instance.buildingGUIMaterial;
            }

            partObjects.Add(part.guid, buildingTag);
        }
        internal void PlacePart(int index)
        {
            if (!TryGetPartObject(index, out var partObj))
            {
                Debug.LogWarning("Could not place building part at index " + index);
                return;
            }
            var part = descriptor.parts[index];

            partObj.transform.localPosition = part.localPosition;
            partObj.transform.localRotation = Quaternion.Euler(part.localRotation);
            partObj.transform.localScale = part.localScale;
        }

        internal bool TryGetPartObject(int index, out BuildingPartTag partObject, bool instantiate = true)
        {
            partObject = null;

            if (index >= descriptor.parts.Count)
            {
                Debug.LogWarning("Could not place building part at index " + index + " because it is out of range");
                return false;
            }

            var part = descriptor.parts[index];
            
            if (!partObjects.ContainsKey(part.guid))
                InstantiatePart(index);

            if (!partObjects.TryGetValue(part.guid, out partObject))
            {
                Debug.LogWarning("Could not place building part at index " + index + " because it does not exist");
                return false;
            }

            return true;
        }

        internal void SetWallFromTo(int index, Vector3 start, Vector3 end)
        {
            if (!TryGetPartObject(index, out var partObj))
            {
                Debug.LogWarning("Could not get building part at index " + index);
                return;
            }

            partObj.transform.localPosition = start;

            Vector3 localDirection = (end - start).normalized;
            float angle = Mathf.Atan2(localDirection.x, localDirection.z) * Mathf.Rad2Deg;
            partObj.transform.localRotation = Quaternion.Euler(0f, angle, 0f);

            partObj.transform.localScale = new Vector3(
                1,
                descriptor.settings.stories * Placement.GetSize(Placement.Size.Wall), 
                Vector3.Distance(end, start)
            );

            var part = descriptor.parts[index];
            part.localPosition = partObj.transform.localPosition;
            part.localRotation = partObj.transform.localRotation.eulerAngles;
            part.localScale = partObj.transform.localScale;
            part.from = start;
            part.to = end;
        }
        internal void SetFloor(int index, Vector3 localPosition, Vector3 localScale)
        {
            if (!TryGetPartObject(index, out var partObj))
            {
                Debug.LogWarning("Could not get building part at index " + index);
                return;
            }

            partObj.transform.localPosition = localPosition;
            partObj.transform.localScale = localScale;

            var part = descriptor.parts[index];
            part.localPosition = partObj.transform.localPosition;
            part.localRotation = partObj.transform.localRotation.eulerAngles;
            part.localScale = partObj.transform.localScale;
        }
        internal void SetRoof(int index, Vector3 localPosition, Vector3 localScale)
        {
            if (!TryGetPartObject(index, out var partObj))
            {
                Debug.LogWarning("Could not get building part at index " + index);
                return;
            }
            
            localPosition.y += descriptor.settings.stories * Placement.GetSize(Placement.Size.Wall);
            partObj.transform.localPosition = localPosition;
            if (descriptor.settings.roofType != RoofType.Flat)
            {
                var roofHeight = localScale.x;
                localScale.y = roofHeight;
            }
            partObj.transform.localScale = localScale;

            var part = descriptor.parts[index];
            part.localPosition = partObj.transform.localPosition;
            part.localRotation = partObj.transform.localRotation.eulerAngles;
            part.localScale = partObj.transform.localScale;
        }
        internal void SetBlock(int index, Vector3 localPosition, Vector3 localScale)
        {
            if (!TryGetPartObject(index, out var partObj))
            {
                Debug.LogWarning("Could not get building part at index " + index);
                return;
            }
            
            partObj.transform.localPosition = localPosition;
            localScale.y = descriptor.settings.stories * Placement.GetSize(Placement.Size.Wall);
            partObj.transform.localScale = localScale;

            var part = descriptor.parts[index];
            part.localPosition = partObj.transform.localPosition;
            part.localRotation = partObj.transform.localRotation.eulerAngles;
            part.localScale = partObj.transform.localScale;
        }

        // Sims style editor, hide walls that don't face the camera
        internal void UpdateSeeThruState(bool seeThru = false)
        {
            MaterialPropertyBlock mpr = new MaterialPropertyBlock();
            var cam = WorldStudioMain.instance.cameraAndInput.camera;
            for (int i = 0; i < descriptor.parts.Count; i++)
            {
                if (!TryGetPartObject(i, out var partObj, instantiate: false))
                    continue;
                var part = descriptor.parts[i];

                foreach (var r in partObj.GetComponentsInChildren<Renderer>())
                {
                    if (!seeThru)
                    {
                        r.sharedMaterial = RoomLoader.Instance.buildingMaterial;
                        r.SetPropertyBlock(null);
                        continue;
                    }
                    r.sharedMaterial = RoomLoader.Instance.buildingGUIMaterial;

                    Vector3 normal = Vector3.up;

                    if (part.type == PartType.Wall)
                    {
                        normal = -r.transform.right;
                    }
                    var facingCamera = Vector3.Dot(normal, cam.transform.forward) > 0;

                    var hide = facingCamera;

                    if (part.type == PartType.Roof)
                        hide = true;
                    else if (part.type == PartType.Floor)
                        hide = false;

                    r.GetPropertyBlock(mpr);
                    mpr.SetTexture("_MainTex", hide ? RoomLoader.Instance.whiteTexture: RoomLoader.Instance.checkerTexture);
                    mpr.SetColor("_Color", hide ? new Color(1,1,1,.5f) : Color.white);
                    r.SetPropertyBlock(mpr);

                    if (hide && r.TryGetComponent<Collider>(out var collider))
                        collider.enabled = false;
                    
                    Debug.DrawLine(r.bounds.center, r.bounds.center + normal * 2f, Color.red, 0.1f);

                }
            }
        }

        internal bool FindClosestWallPoint(Vector3 localPosition, out int wallIndex, out Vector3 point, float maxDistance = 1f, int maxPartIndex = int.MaxValue)
        {
            wallIndex = -1;
            point = Vector3.zero;
            float closestDist = float.MaxValue;
            for (int i = 0; i < descriptor.parts.Count; i++)
            {
                if (i >= maxPartIndex)
                    continue;
                var part = descriptor.parts[i];
                if (part.type != PartType.Wall)
                    continue;

                Vector3 a = part.from;
                Vector3 b = part.to;
                Vector3 closestPointOnWall = ClosestPointOnLineSegment(a, b, localPosition);
                float dist = Vector3.Distance(localPosition, closestPointOnWall);

                if (dist < maxDistance && dist < closestDist)
                {
                    closestDist = dist;
                    wallIndex = i;
                    point = closestPointOnWall;
                }
            }
            if (closestDist < maxDistance)
                return true;
            return false;
        }
        internal bool FindClosestWallCorner(Vector3 localPosition, out int wallIndex, out Vector3 corner, float maxDistance = 1f, int maxPartIndex = int.MaxValue)
        {
            wallIndex = -1;
            corner = Vector3.zero;
            float closestDist = float.MaxValue;
            for (int i = 0; i < descriptor.parts.Count; i++)
            {
                if (i >= maxPartIndex)
                    continue;
                var part = descriptor.parts[i];
                if (part.type != PartType.Wall)
                    continue;

                Vector3 a = part.from;
                Vector3 b = part.to;

                float distToA = Vector3.Distance(localPosition, a);
                float distToB = Vector3.Distance(localPosition, b);

                // Find the closest corner and its distance
                Vector3 closestCorner;
                float closestCornerDist;
                if (distToA < distToB)
                {
                    closestCorner = a;
                    closestCornerDist = distToA;
                }
                else
                {
                    closestCorner = b;
                    closestCornerDist = distToB;
                }

                if (closestCornerDist > 0 && closestCornerDist < maxDistance && closestCornerDist < closestDist)
                {
                    closestDist = closestCornerDist;
                    wallIndex = i;
                    corner = closestCorner;
                }
            }

            if (closestDist < maxDistance)
                return true;
            return false;
        }

        private Vector3 ClosestPointOnLineSegment(Vector3 a, Vector3 b, Vector3 point)
        {
            Vector3 ab = b - a;
            float t = Vector3.Dot(point - a, ab) / ab.sqrMagnitude;
            t = Mathf.Clamp01(t);
            return a + t * ab;
        }

    }

    internal static bool TryGetBuilding(string buildingGUID, out RuntimeBuilding building)
    {
        building = null;
        if (string.IsNullOrEmpty(buildingGUID))
            return false;
        
        if (RoomLoader.Instance == null)
            return false;
        
        return RoomLoader.Instance.TryGetBuilding(buildingGUID, out building);
    }

    internal static bool TryGetBuildingPart(string buildingGUID, string partGUID, out BuildingDescriptor.Part part)
    {
        part = null;
        if (!TryGetBuilding(buildingGUID, out var building))
        {
            Debug.LogWarning("Could not get building " + buildingGUID);
            return false;
        }
        foreach(var p in building.descriptor.parts)
        {
            if (p.guid == partGUID)
            {
                part = p;
                return true;
            }
        }
        Debug.LogWarning("Could not find part " + partGUID + " in building " + buildingGUID);
        return false;
    }
}
}