using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Animations;
using DoodleStudioWorld.DoodleStudio;
using System.Linq;

namespace DoodleStudioWorld
{
// TODO: A temporary player for custom render textures, to be replaced with doodle studio world format.
public class SimpleDoodlePlayer : MonoBehaviour
{
    public bool lookAtCamera = false;

    Renderer meshRenderer;
    RawImage guiRenderer;

    MaterialPropertyBlock mpr;
    DoodleStudio.Player _player;
    DoodleStudio.Player Player { get {
        if (_player == null)
            _player = new Player();
        return _player;
    }}
    
    [SerializeField] string loadedGuid;
    [SerializeField] float textureSize = -1;
    [SerializeField] bool emissive = false;
    [SerializeField] internal bool flippedX = false;
    [SerializeField] internal bool flippedY = false;

    public string LoadedGUID { get {return loadedGuid; }}
    public Renderer MeshRenderer { get { 
        if (!meshRenderer)
            meshRenderer = GetComponent<Renderer>();
        if (!meshRenderer)
            meshRenderer = GetComponentInChildren<Renderer>();
        return meshRenderer;
    }}
    
    void Start()
    {
        mpr = new MaterialPropertyBlock();
        guiRenderer = GetComponentInChildren<RawImage>();
        
        if (MeshRenderer)
        {
            if (WorldStudio.WorldStudioMain.IS_WORKSHOP)
            {
                var xz = new Vector3(transform.position.x, 0, transform.position.z);
                if (xz.magnitude > WorldStudio.CameraAndInputManager.CAMERA_CONSTRAINT_RADIUS_XZ * 1.1f)
                    MeshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }
    }

    void OnEnable()
    {
        if (!string.IsNullOrEmpty(loadedGuid))
            SetAnimation(loadedGuid);
    }

    void OnDisable()
    {
        Clear();
    }

    internal void Clear()
    {
        mpr = new MaterialPropertyBlock();
        if (MeshRenderer)
        {
            MeshRenderer.SetPropertyBlock(mpr);
        }
        if (guiRenderer)
            guiRenderer.texture = null;
    }

    internal void OnDestroy()
    {
        Clear();
    }

    void Update()
    {
        if (MeshRenderer && lookAtCamera)
        {
            var p = MeshRenderer.transform.position;
            p.y = 0;
            // var ppos = WorldStudio.Player.Instance.walkerTransform.position;
            var ppos = WorldStudio.WorldStudioMain.instance.camera.transform.position;
            ppos.y = 0;
            MeshRenderer.transform.forward = (p - ppos);
        }

        if (string.IsNullOrEmpty(loadedGuid))
            return;

        int frameCount = 0;
        Texture2D texture = null;
        float aspect;
        if (WorldStudio.WorldStudioMain.instance.TryGetBuiltinAnimation(loadedGuid, out var info))
        {
            frameCount = info.Animation.LengthInFrames;
            if (!info.RuntimeAsset.TryGetEditableFrame(Player.CurrentKeyframe, out var frame))
                return;
            texture = frame.textureCPU.texture;
            aspect = info.Animation.Aspect;
        }
        else 
        if (AnimationFactory.TryGet(loadedGuid, out var asset))
        {
            frameCount = asset.Frames.Count;
            if (!asset.TryGetFrame(Player.CurrentKeyframe, out texture))
                return;
            aspect = asset.Animation.Aspect;
        }
        else
        {
            return;
        }

        if (Player.CurrentKeyframe >= frameCount)
        {
            Debug.LogWarning("Player outside textures bounds");
            Player.GoToAndPlay(0);
            return;
        }

        Player.Update(Time.deltaTime, Time.time);
        Player.GetFrameAt(Time.time);
        if (MeshRenderer)
        {
            MeshRenderer.GetPropertyBlock(mpr);
            mpr.SetTexture("_MainTex", texture);
            mpr.SetTexture("_BaseMap", texture);
            if (textureSize > 0)
            {
                mpr.SetFloat("_Aspect", aspect);
                mpr.SetFloat("_MapSize", textureSize);
            }
            mpr.SetColor("_EmissionColor", emissive ? Color.white : Color.black);
            mpr.SetFloat("_FlippedX", flippedX ? 1 : 0);
            mpr.SetFloat("_FlippedY", flippedY ? 1 : 0);
            MeshRenderer.SetPropertyBlock(mpr);
        }
        if (guiRenderer)
        {
            guiRenderer.texture = texture;
            var r = new Rect(0,0,1,1);
            if (flippedX)
            {
                r.x = 1;
                r.width = -1;
            }
            if (flippedY)
            {
                r.y = 1;
                r.height = -1;
            }
            guiRenderer.uvRect = r;
        }

    }

    public void SetMaterial(Material sharedMaterial)
    {
        if (MeshRenderer)
            MeshRenderer.sharedMaterial = sharedMaterial;
    }

    public void SetTextureSize(float size)
    {
        textureSize = size;
    }

    public void SetAnimation(string guid)
    {
        if (string.IsNullOrEmpty(guid))
        {
            Clear();
            return;
        }
        loadedGuid = guid;

        DoodleStudio.Animation anim = null;
        if (WorldStudio.WorldStudioMain.instance.TryGetBuiltinAnimation(loadedGuid, out var info))
        {
            anim = info.Animation;
        }
        else 
        if (AnimationFactory.TryGet(loadedGuid, out var asset))
        {
            anim = asset.Animation;
        }
        else
        {
            Debug.LogWarning($"Could not find animation {loadedGuid}");
            return;
        }
        Player.ChangeAnimation(anim);

        if (anim.settings.placement.placeMode != Placement.PlaceMode.Texture)
        {
        if (guiRenderer)
        {
            guiRenderer.GetComponentInChildren<AspectRatioFitter>().aspectRatio = anim.Aspect;
        } else if (meshRenderer)
        {
            var s = meshRenderer.transform.localScale.y;
            meshRenderer.transform.localScale = new Vector3(anim.Aspect, 1, 1) * s;
        }
        }
    }
}
}