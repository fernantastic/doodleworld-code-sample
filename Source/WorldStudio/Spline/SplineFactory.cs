using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio {

public static class SplineFactory
{
    const int FACTORY_VERSION = 2;

    internal static GameObject ItemPrefab { get { return RoomLoader.Instance.splinePrefab; }}

    [System.Serializable]
    public class SplineSettings
    {
        [System.Serializable]
        public enum PlaceType { 
            Spline, Scatter
        }

        [System.Serializable]
        public enum SurfaceMode { 
            Standing, OnSurface, AlongSpline
        }

        public float size;
        public float minKnotDistance;
        public bool followSurfaceNormal;
        public PlaceType placeType;
        public SurfaceMode surfaceMode;

        public static SplineSettings DEFAULT { get {
            return new SplineSettings() {
                minKnotDistance = .5f,
                followSurfaceNormal = false,
                size = 1,
                placeType = PlaceType.Scatter,
                surfaceMode = SurfaceMode.Standing
            };
        }}

        public bool HackForPlacingFences { get { return surfaceMode == SurfaceMode.Standing && placeType == PlaceType.Spline; }}

        public bool UseInstancing { get { return HackForPlacingFences || placeType == PlaceType.Scatter; }}

        public bool LookAtCamera { get { 
            if (HackForPlacingFences)
                return false;
            return surfaceMode == SurfaceMode.Standing; }}
        public bool MakeStatic { get { return !LookAtCamera; } }

        public static PlaceType GetBrushPlaceType(Placement.PlaceMode placeMode)
        {
            switch(placeMode)
            {
                case Placement.PlaceMode.Fence:
                case Placement.PlaceMode.Road:
                case Placement.PlaceMode.Texture:
                    return PlaceType.Spline;
                case Placement.PlaceMode.StandingSingle:
                case Placement.PlaceMode.Area:
                case Placement.PlaceMode.Sticker:
                    return PlaceType.Scatter;
            }
            return PlaceType.Spline;
        }
        public static SurfaceMode GetBrushSurfaceMode(Placement.PlaceMode placeMode)
        {
            switch(placeMode)
            {
                case Placement.PlaceMode.Fence:
                case Placement.PlaceMode.StandingSingle:
                case Placement.PlaceMode.Area:
                    return SurfaceMode.Standing;
                case Placement.PlaceMode.Road:
                case Placement.PlaceMode.Sticker:
                case Placement.PlaceMode.Texture:
                    return SurfaceMode.OnSurface;
            }
            return SurfaceMode.OnSurface;
        }
    }

    [System.Serializable]
    public class BrushDescriptorBase
    {
        // public string guid;
        public SplineSettings splineSettings;
        public int factoryVersion;

        public BrushDescriptorBase()
        {
            // guid = System.Guid.NewGuid().ToString();
            splineSettings = SplineSettings.DEFAULT;
            factoryVersion = FACTORY_VERSION;
        }

    }
    [System.Serializable]
    public class AnimationBrushDescriptor : BrushDescriptorBase
    {
        public string animationGUID;

        internal bool IsValid { get { return !string.IsNullOrEmpty(animationGUID); } }

        public AnimationBrushDescriptor(string animationGUID)
        {
            // this.guid = System.Guid.NewGuid().ToString();

            this.splineSettings = SplineSettings.DEFAULT;

            this.animationGUID = animationGUID;
            if (AnimationFactory.TryGet(this.animationGUID, out var asset))
            {
                this.splineSettings.placeType = SplineSettings.GetBrushPlaceType(asset.Animation.settings.placement.placeMode);
                this.splineSettings.surfaceMode = SplineSettings.GetBrushSurfaceMode(asset.Animation.settings.placement.placeMode);
                this.splineSettings.size = Placement.GetSize(asset.Animation.settings.placement.size);
            }
        }

    }

    [System.Serializable]
    public class RuntimeAnimationBrush
    {
        public AnimationBrushDescriptor descriptor;
        internal SimpleDoodlePlayer player;

        internal GameObject gameObject;
        internal SplineInstantiateCustom si;
        internal UnityEngine.Splines.SplineContainer splineContainer;
        internal SplineStripBehaviourCustom strip;

        public RuntimeAnimationBrush(AnimationBrushDescriptor descriptor) {
            this.descriptor = descriptor;
            TryUpgrade();
        }

        internal SplineSettings settings { get { return descriptor.splineSettings; }}

        internal UnityEngine.Splines.Spline Spline { get { return splineContainer.Spline; } }

        internal int Knots { get { return Spline.Count; } }

        internal Vector3 GetKnotPositionInWorld(int i)
        {
            return gameObject.transform.TransformPoint(Spline[i].Position);
        }
        internal Vector4 GetKnotRotation(int i)
        {
            return Spline[i].Rotation.value;
        }
        internal Vector3 GetLastKnotPositionInWorld()
        {
            return GetKnotPositionInWorld(Spline.Count -1);
        }

        public void TryUpgrade()
        {
            if (descriptor.factoryVersion == FACTORY_VERSION)
                return;
            
            if (!AnimationFactory.TryGet(descriptor.animationGUID, out var asset))
                return;

            // v1 to v2
            if (descriptor.factoryVersion < 2)
            {
                descriptor.splineSettings.placeType = SplineSettings.GetBrushPlaceType(asset.Animation.settings.placement.placeMode);
                descriptor.splineSettings.surfaceMode = SplineSettings.GetBrushSurfaceMode(asset.Animation.settings.placement.placeMode);
                descriptor.splineSettings.size = Placement.GetSize(asset.Animation.settings.placement.size);
            }
        }

        internal void Instantiate(out SplineTag tag)
        {   
            tag = null;
            if (!AnimationFactory.TryGet(descriptor.animationGUID, out var animation))
                return;
            
            RoomLoader.Instance.TryMakeBrushObject(out tag);
            tag.runtimeBrush = this;
            gameObject = tag.gameObject;

            CreateObjects(aspect: animation.Animation.Aspect);

            if (player != null)
            {
                player.SetAnimation(descriptor.animationGUID);
                player.lookAtCamera = descriptor.splineSettings.LookAtCamera;
            } else {
                Debug.LogWarning("No player on spline.", gameObject);
            }

        }

        internal void CreateObjects(float aspect = 1)
        {
            var spline = new GameObject("Spline");
            spline.transform.SetParent(gameObject.transform);
            spline.transform.ResetTRS();
            
            splineContainer = spline.AddComponent<UnityEngine.Splines.SplineContainer>();
            Spline.Closed = false;
            Spline.Clear();

            var size = settings.size;

            if (settings.UseInstancing)
            {

                si = gameObject.AddComponent<SplineInstantiateCustom>();
                si.Container = splineContainer;
                si.seed = 0;

                var item = new SplineInstantiateCustom.InstantiableItem();
                RoomLoader.Instance.TryMakeBrushPartObject(out var tag);

                item.Prefab = tag.gameObject;
                item.Prefab.transform.SetParent(gameObject.transform.parent);
                item.Prefab.transform.position = Vector3.up * -999;
                item.Prefab.SetActive(true);

                player = item.Prefab.GetComponentInChildren<SimpleDoodlePlayer>();

                si.itemsToInstantiate = new SplineInstantiateCustom.InstantiableItem[]{item};

                si.UpAxis = UnityEngine.Splines.SplineComponent.AlignAxis.YAxis;
                si.ForwardAxis = UnityEngine.Splines.SplineComponent.AlignAxis.ZAxis;
                si.InstantiateMethod = SplineInstantiateCustom.Method.SpacingDistance;
                si.MinSpacing = si.MaxSpacing = size * 0.75f;
                
                si.MinScaleOffset = Vector3.one * size * .96f;
                si.MaxScaleOffset = Vector3.one * size;
                si.ScaleSpace = SplineInstantiateCustom.OffsetSpace.Object;

                if (settings.surfaceMode == SplineSettings.SurfaceMode.OnSurface)
                {
                    // Randomize Position
                    si.m_PositionOffset.randomX = si.m_PositionOffset.randomZ = true;
                    // z fighting
                    si.m_PositionOffset.randomY = true;

                    si.MinPositionOffset = Vector3.zero;
                    si.MaxPositionOffset = new Vector3(size, 0.03f, size) * .5f;

                    // Randomize Rotation
                    si.m_RotationOffset.randomY = true;
                    si.MinRotationOffset = Vector3.zero;
                    si.MaxRotationOffset = new Vector3(0, 360, 0);
                    si.RotationSpace = SplineInstantiateCustom.OffsetSpace.Local;
                
                    // Center pivot
                    for(int i = 0; i < item.Prefab.transform.childCount; i++)
                    {
                        item.Prefab.transform.GetChild(i).localPosition = Vector3.zero;
                        item.Prefab.transform.GetChild(i).localEulerAngles = new Vector3(90,0,0);
                    }

                }
                else if (settings.surfaceMode == SplineSettings.SurfaceMode.Standing)
                {
                    if (settings.HackForPlacingFences)
                    {
                        // An exception for standing mode, where we make a fence instead of a quad strip
                        si.UpAxis = UnityEngine.Splines.SplineComponent.AlignAxis.YAxis;
                        si.ForwardAxis = UnityEngine.Splines.SplineComponent.AlignAxis.XAxis;
                    }
                    else
                    {
                        // Randomize Position
                        si.m_PositionOffset.randomX = si.m_PositionOffset.randomZ = true;
                        si.MinPositionOffset = Vector3.zero;
                        si.MaxPositionOffset = new Vector3(size, 0, size) * .5f;
                    }

                    si.m_RotationOffset.setup = SplineInstantiateCustom.Vector3Offset.Setup.HasOffset;
                    si.MinRotationOffset = new Vector3(0, 90, 0);
                    si.MaxRotationOffset = new Vector3(0, 90, 0);
                    // si.RotationSpace = SplineInstantiateCustom.OffsetSpace.Spline;

                    // pivot is up half size, but zero on z
                    for(int i = 0; i < item.Prefab.transform.childCount; i++)
                    {
                        item.Prefab.transform.GetChild(i).localPosition = new Vector3(0, 0.5f, 0);
                    }
                }
            } else {

                var stripSize = size * 1f;

                strip = gameObject.AddComponent<SplineStripBehaviourCustom>();
                strip.GetComponent<MeshRenderer>().sharedMaterial = ItemPrefab.GetComponentInChildren<MeshRenderer>().sharedMaterial;
                strip.m_ScaleToLength = true;
                strip.m_TextureScale = 1f / stripSize;
                strip.m_SegmentsPerMeter = 4;

                player = strip.gameObject.AddComponent<SimpleDoodlePlayer>();

                WidthSplineData widths = strip.GetComponent<WidthSplineData>();
                widths.m_DefaultWidth = stripSize;
                widths.m_Width = new UnityEngine.Splines.SplineData<float>();
                widths.m_Width.Add(0, stripSize);

                strip.m_TextureScale = (1f / stripSize) * (1f/ aspect);
                // strip.stripOrientation = SplineStripBehaviourCustom.StripOrientation.Fence;
            }
        }

        internal void AddKnot(Vector3 cursorPos, Quaternion cursorRotation)
        {
            if (Knots == 0)
            {
                gameObject.transform.position = cursorPos;
                gameObject.transform.rotation = cursorRotation;
                gameObject.transform.localScale = Vector3.one;
            }
        
            var knot = new UnityEngine.Splines.BezierKnot(gameObject.transform.InverseTransformPoint(cursorPos));

            if (settings.followSurfaceNormal)
                knot.Rotation = cursorRotation;

            Spline.Add(knot);
            
            if (Spline.Count > 2)
            {
                if (si)
                    si.UpdateInstances();
                
                if (strip)
                    strip.Loft();
            }
            
            if (gameObject && settings.MakeStatic)
                StaticBatchingUtility.Combine(gameObject);
        }

        internal void End()
        {
            if (si != null)
            {
                foreach(var i in si.itemsToInstantiate)
                    i.Prefab?.SetActive(false);
            }
            if (gameObject && settings.MakeStatic)
                StaticBatchingUtility.Combine(gameObject);
        }

        internal void Destroy()
        {
            Object.Destroy(gameObject);
        }

    }
}
}