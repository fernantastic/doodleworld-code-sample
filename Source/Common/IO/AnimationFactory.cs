using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Threading;
using System.Linq;
using DoodleStudioWorld.DoodleStudio.Legacy;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld
{
using Animation = DoodleStudio.Animation;
// Kev works here
public static class AnimationFactory
{
    internal static System.Action OnAnimationListChanged;

    const FileIO.AssetType TYPE = FileIO.AssetType.Animation;
    
    internal static bool USE_CPU_DRAWING = true;

    // Being drawn by the GUI
    internal static RuntimeAsset CurrentDrawableAnimation;

    internal static AssetList Files;
    static Dictionary<string, AnimationFileAsset> assets;
    static internal IEnumerable<AnimationFileAsset> Assets { get { return assets.Values; }}

    public static void Initialize()
    {
        Files = new AssetList(TYPE);
        assets = new Dictionary<string, AnimationFileAsset>();

        Animation.OnKeyframeAdded += RuntimeAsset.OnKeyframeAdded;
        Animation.OnKeyframeRemoved += RuntimeAsset.OnKeyframeRemoved;
        Animation.OnKeyframeDuplicated += RuntimeAsset.OnKeyframeDuplicated;
        Animation.OnKeyframeMoved += RuntimeAsset.OnKeyframeMoved;

        Files.OnFileAdded += OnFileAdded;
        Files.OnFileRemoved += OnFileRemoved;
    }

    static void OnFileAdded(string guid)
    {
        var asset = new AnimationFileAsset();
        asset.fileInfo = Files.GetFile(guid);
        if (asset.Animation != null)
        {
            assets.Add(guid, asset);
            OnAnimationListChanged?.Invoke();
        }
    }
    static void OnFileRemoved(string guid)
    {
        if (assets.ContainsKey(guid))
        {
            assets[guid].Unload();
            assets.Remove(guid);
            OnAnimationListChanged?.Invoke();
        }
    }

    internal static bool HasAsset(string guid) { return !string.IsNullOrEmpty(guid) && assets.ContainsKey(guid); }
    internal static AnimationFileAsset Get(string guid)
    {
        if (HasAsset(guid))
            return assets[guid];
        return null;
    }

    internal static bool TryGet(string guid, out AnimationFileAsset asset)
    {
        if (HasAsset(guid))
        {
            asset = assets[guid];
            return true;
        }
        asset = null;
        return false;
    }

    internal static void Refresh()
    {
        Files.Refresh();
    }

    // Container for an animation that can be edited, loaded from a file or empty. Keeps track of Render Textures
    [System.Serializable]
    public class RuntimeAsset
    {
        public Animation Animation { get; private set; }

        [System.Serializable]
        public class EditableFrame
        {
            public SerializableTexture2D textureCPU;
            public CustomRenderTexture textureGPU;

            public Texture Texture { get {
                if (USE_CPU_DRAWING)
                    return textureCPU.texture;
                return textureGPU;
            }}

            public void Unload()
            {
                if(textureGPU)
                    textureGPU.Release();
                if (textureCPU != null)
                    textureCPU.OnDestroy();
            }

            public void Restore(Color32[] pixels)
            {
                if (AnimationFactory.USE_CPU_DRAWING)
                {
                    textureCPU.pixels = pixels;
                    textureCPU.texture.SetPixels32(pixels);
                    textureCPU.texture.Apply(true);
                } else {
                    // if (frame.textureGPU)
                    //     frame.textureGPU.Release();
                    // frame.textureGPU = renderTexture;
                    Debug.LogWarning("UndoOperationOnAnimation not implemented for GPU");
                }
            }

            static CustomRenderTexture GetRenderTexture(int width, int height)
            {
                var t = new CustomRenderTexture(width, height, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
                t.updateZoneSpace = CustomRenderTextureUpdateZoneSpace.Pixel;
                t.doubleBuffered = false;
                t.depth = 0;
                t.initializationMode = CustomRenderTextureUpdateMode.OnDemand;
                t.initializationColor = Colors.TEXTURE_INIT;
                t.updateMode = CustomRenderTextureUpdateMode.OnDemand;

                t.filterMode = FilterMode.Point;

                return t;
            }
            internal static EditableFrame GetEmpty(int width, int height)
            {
                Debug.Assert(width > 0 && height > 0);

                if (width == 1 && height == 1)
                    Debug.LogWarning("Animation is 1x1, sure this is correct?");

                var f = new EditableFrame();

                if (USE_CPU_DRAWING)
                {
                    f.textureCPU = SerializableTexture2D.New(width, height);
                } else {
                    var t = GetRenderTexture(width, height);
                    t.Create();
                    t.Initialize();

                    f.textureGPU = t;
                }

                return f;
            }

            internal static EditableFrame Clone(EditableFrame frame)
            {
                var f = new EditableFrame();
                if (USE_CPU_DRAWING)
                {
                    f.textureCPU = SerializableTexture2D.New(frame.textureCPU);
                } else {
                    var t = GetRenderTexture(frame.textureGPU.width, frame.textureGPU.height);
                    t.Create();
                    Graphics.Blit(frame.textureGPU, t);
                    f.textureGPU = t;
                }
                return f;
            }

            internal static EditableFrame LoadFromFile(int width, int height, Texture2D texture)
            {
                var f = new EditableFrame();
                
                if (USE_CPU_DRAWING)
                {
                    f.textureCPU = SerializableTexture2D.New(texture);
                } else {
                    var rt = GetRenderTexture(width, height);
                    rt.Create();
                    // rt.initializationTexture = texture;
                    // rt.Initialize();
                    // TODO: don't do this
                    Graphics.Blit(texture, rt);
                    f.textureGPU = rt;
                }
                
                return f;
            }

        }
        
        List<EditableFrame> _editableFrames;
        public List<EditableFrame> EditableFrames { get { return _editableFrames; } }

        public string GUID { get { return Animation.GUID; } }

        public static RuntimeAsset GetEmpty(Animation animation)
        {
            var a = new RuntimeAsset();
            
            a.Animation = animation;
            a._editableFrames = new List<EditableFrame>();
            for(int i = 0; i < a.Animation.keyframes.Count; i++)
            {
                a._editableFrames.Add(EditableFrame.GetEmpty(a.Animation.Width, a.Animation.Height));
            }

            return a;
        }

        public static RuntimeAsset LoadFromFile(AnimationFileAsset loadedAnimation)
        {
            var a = new RuntimeAsset();

            a.Animation = loadedAnimation.Animation;
            a._editableFrames = new List<EditableFrame>();
            for(int i = 0; i < loadedAnimation.Frames.Count; i++)
            {
                a._editableFrames.Add(EditableFrame.LoadFromFile(a.Animation.Width, a.Animation.Height, loadedAnimation.Frames[i]));
            }

            return a;
        }

        public static RuntimeAsset LoadFromDoodleFile(DoodleStudio95.DoodleAnimationFile file)
        {
            List<EditableFrame> frames;
            var animation = new Animation(file.width, file.height, 0);

            LegacyUtils.ProcessDoodleFileForDrawable(file, out animation, out frames);
            
            var drawableAnim = new RuntimeAsset();
            drawableAnim.Animation = animation;
            drawableAnim._editableFrames = frames;
            
            return drawableAnim;
        }

        public void Clone()
        {
            this.Animation = Animation.Clone(this.Animation);
        }

        public Coroutine SaveToFile(bool saveAnim = true, bool saveTextures = true, bool refreshAfterSave = true, System.Action<bool> onComplete = null)
        {
            Debug.Log("Saving animation " + GUID);
            return DoodleStudioMain.instance.StartCoroutine(SaveOp(saveAnim: saveAnim, saveTextures: saveTextures, refreshAfterSave: refreshAfterSave, onComplete: onComplete));
        }

        // static Unity.Collections.NativeArray<byte>[] tex_bytes;
        IEnumerator SaveOp(bool saveAnim, bool saveTextures, bool refreshAfterSave, System.Action<bool> onComplete = null)
        {
            // TODO: use https://docs.unity3d.com/ScriptReference/Rendering.AsyncGPUReadback.RequestIntoNativeArray.html

            bool success = true;
            
            Files.Remove(GUID);

            // if (FileIO.AssetExists(TYPE, GUID))
            // {
            //     FileIO.DeleteExistingAsset(TYPE, GUID);
            // }

            int i = 0;

            // Save serialized object
            if (saveAnim)
                success &= FileIO.SaveSerializedObject(TYPE, GUID, Animation);

            // Save keyframes
            if (saveTextures)
            {
                var w = Animation.Width;
                var h = Animation.Height;
                EditableFrame frame;
                for(int k = 0; k < Animation.LengthInKeyframes; k++)
                {
                    if (!TryGetEditableFrame(k, out frame))
                        continue;
                    if (USE_CPU_DRAWING)
                        success &= FileIO.SaveTextureToPNG(TYPE, GUID, frame.textureCPU.texture, w, h, i);
                    else
                        success &= FileIO.SaveRenderTextureToPNG(TYPE, GUID, frame.textureGPU, w, h, i);
                    i++;
                }
                yield return null;
            }

            if (refreshAfterSave)
                Files.Refresh();
            
            onComplete?.Invoke(success);

        }

        // int _uses = 0;
        // public void Use()
        // {
        //     _uses++;
        // }
        // public void Unuse()
        // {
        //     _uses--;
        //     if (_uses <= 0)
        //         Unload();
        // }

        public void Unload()
        {
            if (_editableFrames != null)
            {
                foreach(var t in _editableFrames)
                {
                    t.Unload();
                }
                _editableFrames = null;
            }
        }

        public static void OnKeyframeAdded(Animation animation, int index)
        {
            if (CurrentDrawableAnimation == null)
                return;

            if (animation != CurrentDrawableAnimation.Animation)
                return;
            CurrentDrawableAnimation._editableFrames.Insert(index, EditableFrame.GetEmpty(animation.Width, animation.Height));
        }
        public static void OnKeyframeRemoved(Animation animation, int index)
        {
            if (CurrentDrawableAnimation == null)
                return;

            if (animation != CurrentDrawableAnimation.Animation)
                return;
            
            if (index < CurrentDrawableAnimation._editableFrames.Count - 1)
            {
                CurrentDrawableAnimation._editableFrames[index].Unload();

                CurrentDrawableAnimation._editableFrames.RemoveAt(index);
            }
        }
        public static void OnKeyframeDuplicated(Animation animation, int index)
        {
            if (CurrentDrawableAnimation == null)
                return;

            if (animation != CurrentDrawableAnimation.Animation)
                return;
            
            CurrentDrawableAnimation._editableFrames.Insert(index, EditableFrame.Clone(CurrentDrawableAnimation._editableFrames[index]));
        }
        public static void OnKeyframeMoved(Animation animation, int index, int delta)
        {
            if (CurrentDrawableAnimation == null)
                return;

            if (animation != CurrentDrawableAnimation.Animation)
                return;
            
            if (index < 0 || index >= CurrentDrawableAnimation._editableFrames.Count)
                return;

            var k = CurrentDrawableAnimation._editableFrames[index];
            CurrentDrawableAnimation._editableFrames.RemoveAt(index);
            CurrentDrawableAnimation._editableFrames.Insert(Mathf.Clamp(index + delta, 0, CurrentDrawableAnimation._editableFrames.Count), k);
        }

        internal int EditableFramesCount { get { return _editableFrames.Count; }}

        internal bool TryGetEditableFrame(int index, out EditableFrame frame)
        {
            if (index >= EditableFramesCount)
            {
                Debug.LogWarning("No editable texture at index " + index);
                frame = null;
                return false;
            }
            frame = _editableFrames[index];
            return true;
        }

        class DrawingUndoOperation
        {
            internal List<Color32[]> allPixels = new List<Color32[]>();
            internal int keyframeIndex = -1;
            internal bool allFrames = false;
            internal Undo undo;

            internal void Push()
            {
                if (allFrames)
                {
                    undo.WithUndo(
                        objectToPreserve: allPixels,
                        onUndo: (data) => {
                            var pixelsBeforeUndo = (List<Color32[]>)data.objectToPreserve;
                            for(int i = 0; i < AnimationFactory.CurrentDrawableAnimation.EditableFramesCount; i++)
                            {
                                if (!AnimationFactory.CurrentDrawableAnimation.TryGetEditableFrame(i, out var frame))
                                    continue;
                                frame.Restore(pixelsBeforeUndo[i]);
                            }
                        },
                        label: "Draw" + (allFrames ? " on all frames" : "")
                    );
                } else {
                    undo.WithUndo(
                        objectToPreserve: allPixels,
                        onUndo: (data) => {
                            var pixelsBeforeUndo = (List<Color32[]>)data.objectToPreserve;
                            if (!AnimationFactory.CurrentDrawableAnimation.TryGetEditableFrame(keyframeIndex, out var frame))
                            {
                                Debug.LogWarning("Could not find frame " + keyframeIndex);
                                return;
                            }
                            frame.Restore(pixelsBeforeUndo[0]);
                        },
                        label: "Draw" + (allFrames ? " on all frames" : "")
                    );
                }
            }
        }
        DrawingUndoOperation _lastUndoOp;

        internal void RegisterUndo(Undo undo, int keyframeIndex = -1, string label = "Draw", bool storeEntireAnimation = false)
        {
            storeEntireAnimation = true;

            _lastUndoOp = new DrawingUndoOperation();
            _lastUndoOp.undo = undo;
            _lastUndoOp.keyframeIndex = keyframeIndex;
            _lastUndoOp.allFrames = storeEntireAnimation;

            if (USE_CPU_DRAWING)
            {
                if (storeEntireAnimation || keyframeIndex < 0)
                {
                    foreach( var f in EditableFrames)
                        _lastUndoOp.allPixels.Add(f.textureCPU.texture.GetPixels32());
                } else if (TryGetEditableFrame(keyframeIndex, out var frame)) {
                    _lastUndoOp.allPixels.Add(frame.textureCPU.texture.GetPixels32());
                }
            }
            else
            {
                Debug.LogWarning("UndoOperationOnAnimation not implemented for GPU");
            }
        }

        internal void PushUndo()
        {
            _lastUndoOp.Push();
        }
        
    }

    // Container for an animation that has been loaded from disk. Its files are loaded and created when needed.
    [System.Serializable]
    public class AnimationFileAsset
    {
        public FileIO.FileDescriptor fileInfo;

        public string GUID { get { return fileInfo.guid; } }
        
        Animation _animation;
        public Animation Animation { get {
            if(_animation == null)
            {
                var txt = File.ReadAllText(fileInfo.jsonPath);
                if (txt.Length < 3)
                {
                    Debug.LogWarning("Animation file is empty: " + Path.GetFileName(fileInfo.jsonPath));
                    return null;
                }
                Animation anim = null;
                try {
                    anim = FileIO.Deserialize<Animation>(txt);
                } catch (System.Exception e)
                {
                    Debug.LogError("Error parsing animation file : " + fileInfo.guid);
                    Debug.LogException(e);
                    return null;
                }

                if (anim.GUID!= fileInfo.guid)
                {
                    Debug.LogWarning("Animation GUID mismatch from file: " + Path.GetFileName(fileInfo.jsonPath));
                    return null;
                }

                if(anim == null)
                {
                    Debug.LogWarning("Failed to load animation from file: " + Path.GetFileName(fileInfo.jsonPath));
                    return null;
                }

                foreach(var t in anim.settings.Tags)
                    Tags.TryAddTag(t);

                if (anim.keyframes == null)
                {
                    Debug.LogWarning("Animation has no keyframes: " + Path.GetFileName(fileInfo.jsonPath));
                    return null;
                }
                if (fileInfo.assetsPaths.Count != anim.keyframes.Count)
                {
                    Debug.LogWarning("Frame count mismatch from file: " + Path.GetFileName(fileInfo.jsonPath));
                    return null;
                }
                _animation = anim;
            }
            return _animation;
        }}
        List<Texture2D> _frames;
        public List<Texture2D> Frames { get { 
            if (_frames == null)
            {
                if (Animation == null)
                    return null;
                _frames = new List<Texture2D>();
                for (int i = 0; i < fileInfo.assetsPaths.Count; i++)
                {
                    var frame = new Texture2D(Animation.Width, Animation.Height);
                    frame.filterMode = FilterMode.Trilinear;
                    frame.wrapMode = Animation.state.patternMode == DrawViewState.PatternMode.Disabled ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                    frame.anisoLevel = 16;
                    frame.LoadImage(File.ReadAllBytes(fileInfo.assetsPaths[i]));
                    _frames.Add(frame);
                }
            }
            return _frames;
        }}
        internal bool TryGetFrame(int keyframe, out Texture2D texture)
        {
            texture = null;
            if (keyframe < Frames.Count)
            {
                texture = Frames[keyframe];
                return texture;
            }
            return false;
        }
        Texture2D _thumbnail;
        public Texture2D Thumbnail { get {
            if (_thumbnail == null)
            {
                LoadThumbnail();
            }
            // make a compressed texture
            // _thumbnail.Compress(false);
            return _thumbnail;
        }}

        public void Unload()
        {
            if (_frames != null)
            {
                foreach(var t in _frames)
                {
                    Object.Destroy(t);
                }
                _frames = null;
            }
            UnloadThumbnail();
        }
        public void LoadThumbnail()
        {
            if (_thumbnail != null)
                return;

            FileIO.LoadThumbnail(fileInfo, ref _thumbnail,
                useAssetPathIfThumbnailMissing: true,
                compress: true
            );
        }
        public void UnloadThumbnail()
        {
            if (_thumbnail != null)
            {
                Object.Destroy(_thumbnail);
                _thumbnail = null;
            }
        }
    }

}
}