using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class Animation
{
    internal static UnityAction<Animation> OnAnimationLengthChanged;
    internal static UnityAction<Animation> OnAnimationSettingsChanged;
    internal static UnityAction<Animation, int> OnKeyframeAdded;
    internal static UnityAction<Animation, int> OnKeyframeRemoved;
    internal static UnityAction<Animation, int> OnKeyframeDuplicated;
    internal static UnityAction<Animation, int, int> OnKeyframeMoved;

    [System.Serializable]
    public struct AnimationSettings
    {
        public string name;
        public int framesPerSecond;
        public Playback.PlaybackMode playbackMode;
        public Vector4 spriteBorder;
        public FilterMode filterMode;

        public PlacementSettings placement;
        [SerializeField] List<string> tags;
        public List<string> Tags { get { 
            if (tags == null)
                tags = new List<string>();
            return tags; 
        } set {
            tags = value;   
        }}

        static public AnimationSettings DEFAULT { get { return new AnimationSettings() {
            framesPerSecond = (int)Playback.FramesPerSecond.Slow,
            playbackMode = Playback.PlaybackMode.Loop,
            spriteBorder = Vector4.zero,
            filterMode = FilterMode.Trilinear,
            placement = PlacementSettings.DEFAULT,
            tags = new List<string>()
        };}}

        public AnimationSettings(AnimationSettings other)
        {
            this = other;
            this.tags = new List<string>(other.tags);
        }

        public void AddTag(string tag)
        {
            if (!string.IsNullOrEmpty(tag) && !Tags.Contains(tag))
                Tags.Add(tag);
        }
        public void RemoveTag(string tag)
        {
            if (!string.IsNullOrEmpty(tag) && Tags.Contains(tag))
                Tags.Remove(tag);
        }
    }

    [System.Serializable]
    public struct PlacementSettings
    {
        public Placement.Size size;
        public Placement.PlaceMode placeMode;

        static public PlacementSettings DEFAULT { get { return new PlacementSettings() {
            size = Placement.Size.Human,
            placeMode = Placement.PlaceMode.StandingSingle
        };}}
    }

    [System.Serializable]
    public struct Keyframe
    {
        public int length;

        public Keyframe(int length)
        {
            this.length = length;
        }
    }

    // Serialized
    [System.Serializable]
    public struct AnimationDescriptor
    {
        public string guid;
        public int width;
        public int height;
    }

    internal int Width { get { return descriptor.width; } }
    internal int Height { get { return descriptor.height; } }
    internal string GUID { get { return descriptor.guid; } }
    internal string Name { get { return settings.name; } }

    [SerializeField] public DrawViewState state;
    [SerializeField] public AnimationDescriptor descriptor;
    [SerializeField] public AnimationSettings settings;
    [SerializeField] public List<Keyframe> keyframes;

    #region Getters

    public int LengthInFrames { get { 
        int length = 0;
        foreach (var f in keyframes) {
            length += f.length;
        }
        return length;
    } }
    public int LengthInKeyframes { get { return keyframes.Count; } }
	public Playback.PlaybackMode PlayBackMode { get { return settings.playbackMode; } }
	public int FramesPerSecond { get { return Mathf.Max(1, settings.framesPerSecond); } }
	public Vector4 SpriteBorder { get { return settings.spriteBorder; } }
	public FilterMode FilterMode { get { return settings.filterMode ; } }
    
    // TODO: better check
    internal bool HasValidImages { get { return keyframes != null; }}

    internal float Aspect { get { return Width / (float)Height; } }

    #endregion

    #region Init

    public Animation(int width, int height, int startingKeyframes = 0)
    {
        // TODO: enforce a size limit
        descriptor = new AnimationDescriptor() {
            guid = System.Guid.NewGuid().ToString(),
            width = Mathf.Clamp(width, 1, int.MaxValue),
            height = Mathf.Clamp(height, 1, int.MaxValue),
        };
        state = DrawViewState.DEFAULT;
        settings = AnimationSettings.DEFAULT;

        keyframes = new List<Keyframe>();
        for(int i = 0; i < startingKeyframes; i++)
            keyframes.Add(new Keyframe() { length = 1 });
    }

    internal static Animation GetEmpty(int width = 256, int height = 256)
    {
        return new Animation(width, height, 1);
    }

    internal static Animation FromTemplate(Template.TemplateDescriptor template)
    {
        var anim = new Animation(template.width, template.height, template.startingKeyframes);

        anim.state = template.state;
        anim.settings = template.settings;
        
        return anim;
    }

    internal static Animation Clone(Animation other, bool keepGUID = false)
    {
        var anim = new Animation(other.Width, other.Height, 0);
        if (keepGUID)
            anim.descriptor.guid = other.GUID;
        anim.state = other.state;
        anim.settings = other.settings;
        anim.keyframes = other.keyframes;

        return anim;
    }

    #endregion

    void OnKeyframesChanged()
    {
        OnAnimationLengthChanged?.Invoke(this);
    }

    internal Keyframe GetKeyframe(int index)
    {
        index = Mathf.Clamp(index, 0, keyframes.Count - 1);
        return keyframes[index];
    }

    public int AddKeyframe(int index = -1)
    {
        if (index < 0)
            keyframes.Add(new Keyframe(1));
        else
            keyframes.Insert(index, new Keyframe(1));

        OnKeyframeAdded?.Invoke(this, index);
        OnKeyframesChanged();

        return index < 0 ? keyframes.Count - 1 : index;
    }
    public void RemoveKeyframe(int index = -1)
    {
        if (index >= 0 && index >= keyframes.Count)
            return;

        // if (keyframes.Count == 0)
        //     return;
        
        if (index < 0) index = LengthInKeyframes - 1;

        keyframes.RemoveAt(index);
        OnKeyframeRemoved?.Invoke(this, index);

        if (keyframes.Count == 0)
            keyframes.Add(new Keyframe(1));

        OnKeyframesChanged();
    }
    public void DuplicateKeyframe(int index = -1)
    {
        if (index >= 0 && index >= keyframes.Count)
            return;

        if (keyframes.Count == 0)
            return;
        
        if (index < 0) index = LengthInKeyframes - 1;

        keyframes.Insert(index + 1, new Keyframe() { length = keyframes[index].length });

        OnKeyframeDuplicated?.Invoke(this, index);
        OnKeyframesChanged();
    }
    public void MoveKeyframe(int index, int delta)
    {
        if (index < 0 || index >= keyframes.Count)
            return;

        var k = keyframes[index];
        keyframes.RemoveAt(index);
        keyframes.Insert(Mathf.Clamp(index + delta, 0, keyframes.Count), k);

        OnKeyframeMoved?.Invoke(this, index, delta);
        OnKeyframesChanged();
    }

    public void SetFramesPerSecond(int framesPerSecond)
    {
        settings.framesPerSecond = framesPerSecond;
        OnAnimationSettingsChanged?.Invoke(this);
    }
    public void SetPlaybackMode(Playback.PlaybackMode mode)
    {
        settings.playbackMode = mode;
        OnAnimationSettingsChanged?.Invoke(this);
    }
    public void IncreaseKeyframeLength(int index = -1)
    {
        if (index < 0) index = LengthInKeyframes - 1;

        var k = keyframes[index];
        k.length = Mathf.Clamp(keyframes[index].length + 1, 1, int.MaxValue);
        keyframes[index] = k;

        OnKeyframesChanged();
    }
    public void DecreaseKeyframeLength(int index = -1)
    {
        if (index < 0) index = LengthInKeyframes - 1;

        var k = keyframes[index];
        k.length = Mathf.Clamp(keyframes[index].length - 1, 1, int.MaxValue);
        keyframes[index] = k;

        OnKeyframesChanged();
    }
}
}