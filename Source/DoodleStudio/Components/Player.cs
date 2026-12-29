using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class Player
{
    internal UnityAction<int> OnFrameChanged;
    internal UnityAction<bool> OnPlaybackChanged;

	[Range(0,4)] public float speed = 1;
	internal Playback.Settings overrideSettings = Playback.Settings.DEFAULT;

	[SerializeField] private Animation animation;

	[System.NonSerialized] internal List<int> _timeline;
	public List<int> Timeline { get {
		if (_timeline == null || _timeline.Count == 0 || _timeline.Count != animation.keyframes.Count) {
			_timeline = new List<int>();
			int i = 0;
			foreach (var f in animation.keyframes) {
				for (var j = 0; j < f.length; ++j)  {
					_timeline.Add(i);
				}
				i++;
			}
		}
		return _timeline;
	}}

	#region Getters
	public Animation Animation { get { return animation; } }
    public int CurrentFrame { get { return Mathf.FloorToInt(currentFrame); }  set { currentFrame = value; } }
    public int CurrentKeyframe { get { return GetKeyFrameAt(CurrentFrame); } }
	public float CurrentTimeInSeconds { get { 
		return (currentFrame * speed) / FramesPerSecond;
	} }
	public float CurrentTimeNormalized { get { 
		return CurrentTimeInSeconds / CurrentAnimationLengthInSeconds;
	} }
	public float CurrentAnimationLengthInSeconds { get { 
		return ((Timeline.Count - 1) * speed) / FramesPerSecond; 
	} }
    public bool Playing { get { return playing; } }

    public Animation File { get { return animation; } set { ChangeAnimation(value); } }
	public int FramesPerSecond { get { return overrideSettings.overrideFileSettings ? overrideSettings.customFramesPerSecond : (int)animation.FramesPerSecond; } }
	public Playback.PlaybackMode PlaybackMode { get { return overrideSettings.overrideFileSettings ? overrideSettings.customPlaybackMode : animation.PlayBackMode; } }
	public bool HasBorder { get { return SpriteBorder.magnitude != 0; } }
	public Vector4 SpriteBorder { get { return overrideSettings.overrideFileSettings ? overrideSettings.customBorder : animation.SpriteBorder; } }
	public float PixelsPerUnit { get { 
		// TODO: figure out
		// if (!overrideSettings.overrideFileSettings && Sprites != null && Sprites.Count > 0)
		// 	return Sprites[0].pixelsPerUnit;
		
		return overrideSettings.customPixelsPerUnit;
	}}

	public Player()
	{
		Animation.OnAnimationLengthChanged += OnAnimationLengthChanged;
	}

	#endregion

	#region Private
	
	float currentFrame = 0;
	int _debugCurrentKeyframe;
	int _startFrame = 0;
	bool _playing;
	bool playing { get { return _playing; } set {
		if (_playing != value)
		{
			_playing = value;
			OnPlaybackChanged?.Invoke(_playing);
		}
	}}
	int playbackDirection = 1;

	void OnAnimationLengthChanged(Animation animation)
	{
		if (animation == this.animation)
			_timeline = null;
	}

	#endregion

    public int GetFrameAt(double time, bool reverse = false)
	{
		if (!File.HasValidImages)
			return 0;
		if (this.PlaybackMode == Playback.PlaybackMode.SingleFrame) {
			return overrideSettings.startFrame;
		}

		// From DoodleAnimationFile.GetFrameAt()
		int f = 0;
		// TODO: refactor, maybe move to Playback
		float t = (float)time * (int)FramesPerSecond * speed;
		float doubleT = Mathf.Floor(t % (Timeline.Count * 2));
		// if loop, repeat i by number of frames
		if (PlaybackMode == Playback.PlaybackMode.Loop) {
			f = (int)Mathf.Repeat(t, Timeline.Count);
		} else if (PlaybackMode == Playback.PlaybackMode.Once) {
			f = (int)Mathf.Clamp(doubleT, 0, Timeline.Count);
		} else if (PlaybackMode == Playback.PlaybackMode.LoopBackAndForth) {
			if (doubleT < Timeline.Count) {
				f = (int)Mathf.Clamp(doubleT, 0, Timeline.Count);
				//Debug.Log(t + " newT: " + doubleT + ", direction: " + 1 + " frameI " + frameI);
			} else {
				f = Mathf.Abs(Timeline.Count * 2 - (int)doubleT);
				//Debug.Log(t + " newT: " + doubleT + ", direction: " + (-1) + " frameI " + frameI);
			}
		}
		f = Mathf.Clamp(f, 0, Timeline.Count - 1);

		// animation.GetFrameAt(out f, time, speed, PlaybackMode, FramesPerSecond);
		if (reverse)
			f = Mathf.Abs(Timeline.Count - f);
		return f;
	}

	public int GetTimelineFrameForKeyframe(int keyframeIndex)
	{
		for(int i =0; i < animation.LengthInFrames; i++)
		{
			if (Timeline[i] == keyframeIndex)
				return i;
		}
		return animation.LengthInFrames-1;
	}

	int GetKeyFrameAt(int Position, bool Repeat = false) { 
		if (Repeat)
			Position = (int)Mathf.Repeat (Position, animation.LengthInFrames);
		int keyframe = 0;
		int p = 0;
		for (int i = 0; i < animation.keyframes.Count; i++) {
			if (p + animation.keyframes [i].length > Position)
			{
				keyframe = i;
				break;
			}
			p += animation.keyframes[i].length;
		}
		return keyframe; 
	}

    #region Update

    internal void Update(float deltaTime, float time) 
    {
		if (!File.HasValidImages)
			return;
		if (playing) {
			currentFrame += Playback.GetSafeDeltaTime(deltaTime) * FramesPerSecond * speed * playbackDirection;
			bool playheadPassedLength = currentFrame >= Timeline.Count - 1;
			if (PlaybackMode == Playback.PlaybackMode.Loop) {
				if (playheadPassedLength) {
					while(currentFrame >= Timeline.Count - 1) {
						currentFrame -= Timeline.Count;
					}
					// if (m_File.GetSound(0) && audioSource) {
					// 	audioSource.time = Mathf.Clamp(CurrentTimeInSeconds, 0, audioSource.clip.length);
					// 	audioSource.pitch = speed;
					// 	audioSource.Play();
					// }
				}
			} else if (PlaybackMode == Playback.PlaybackMode.LoopBackAndForth) {
				if (playheadPassedLength || CurrentFrame < 0) {
					int prevFrame = CurrentFrame;
					playbackDirection *= -1;
					currentFrame += playbackDirection;
					while(currentFrame > Timeline.Count) {
						currentFrame -= Timeline.Count;
					}
					// if (m_File.GetSound(0) && audioSource) {
					// 	audioSource.time = Mathf.Clamp(CurrentTimeInSeconds, 0, audioSource.clip.length);
					// 	audioSource.pitch = speed * (float)m_PlaybackDirection;
					// 	audioSource.Play();
					// }
				}
			} else if (PlaybackMode == Playback.PlaybackMode.Once) {
				if (playheadPassedLength) {
						Stop();
				}
			}
			currentFrame = Mathf.Clamp(currentFrame, 0, Timeline.Count - 1);
			currentFrame = GetFrameAt(_startFrame + time);
			_debugCurrentKeyframe = CurrentKeyframe;
			SetFrame();

		}
	}

    #endregion


	#region Loading

	public void ChangeAnimation(string animGUID) { 
		if (!AnimationFactory.TryGet(animGUID, out var asset))
            return;
        ChangeAnimation(asset.Animation, Playback.Settings.FromFile(asset.Animation, overrideSettings));   // TODO: should there be a version of this that doesn't reset settings?
	}
	public void ChangeAnimation(Animation File) {
        ChangeAnimation(File, Playback.Settings.FromFile(File, overrideSettings));
    }
	public void ChangeAnimation(Animation File, Playback.Settings settings/*, bool EnsureAudioSource = false*/) {
		// UnloadResources();
		animation = File;
		overrideSettings = settings;

		if (_timeline != null)
			_timeline.Clear();

		// if (File == null) {
		// 	UpdateRenderers();
		// 	return;
		// }

		// if (EnsureAudioSource && File && File.GetSound(0) && !audioSource) {
		// 	audioSource = gameObject.GetComponent<AudioSource>();
		// 	if (!audioSource) audioSource = gameObject.AddComponent<AudioSource>();
		// 	audioSource.clip = File.GetSound(0);
		// 	audioSource.playOnAwake = false;
		// 	audioSource.loop = false;
		// }
		if (overrideSettings.playOnStart)
			GoToAndPlay(0);
		else
			GoToAndPause(overrideSettings.startFrame);
		
		OnPlaybackChanged?.Invoke(playing);
	}

	#endregion


    #region Playback

	public void TogglePlay()
	{
		if (playing)
			Pause();
		else
			Play();
	}

    public void Play(bool Reverse = false)
	{
		playbackDirection = 1;
		if (PlaybackMode == Playback.PlaybackMode.SingleFrame) {
			GoToAndPause(overrideSettings.startFrame);
			return;
		}
		playing = true;
		_startFrame = overrideSettings.randomizeOnStart ? 
      Random.Range(overrideSettings.startFrame, Timeline.Count - 1) :
      0;
		currentFrame = _startFrame;
		if (Reverse)
		currentFrame = Timeline.Count - 1;
		
		// if (audioSource && animation.GetSound(0)) {
		// 	audioSource.clip = animation.GetSound(0);
		// 	audioSource.pitch = speed;
		// 	audioSource.loop = false;
		// 	audioSource.time = Mathf.Clamp(CurrentTimeInSeconds, 0, audioSource.clip.length);
		// 	Debug.Log("Time " + audioSource.time + " time in secs " + CurrentTimeInSeconds + " lengtrh " + audioSource.clip.length);
		// 	audioSource.Play();
		// }
		
		SetFrame();
	}
	public void Pause()
	{
		playing = false;
	}
	public void Stop()
	{
		playing = false;
		// Hide();
	}
	public void GoToAndPlay(int Frame = 0)
	{
		currentFrame = Frame;
		Play();
	}
	public void GoToAndPause(int Frame = 0)
	{
		currentFrame = Mathf.Clamp(Frame, 0, animation.LengthInFrames - 1);
		// Show();
		Pause();
		SetFrame();
	}
    public void PreviousFrame()
	{
		Pause();
		currentFrame = currentFrame - 1;
        if (currentFrame < 0)
            currentFrame = animation.LengthInFrames - 1;
		_debugCurrentKeyframe = CurrentKeyframe;
		SetFrame();
	}
	public void AdvanceFrame()
	{
		Pause();
		currentFrame = Mathf.Repeat(currentFrame + 1, animation.LengthInFrames);
		_debugCurrentKeyframe = CurrentKeyframe;
		SetFrame();
	}

    public System.Collections.IEnumerator PlayAndPauseAt(int StartFrame = 0, int EndFrame = -1) 
    {
        Stop();
        // Show();
        if (StartFrame < 0)
        StartFrame += Timeline.Count;
        if (EndFrame < 0)
        EndFrame += Timeline.Count;
        currentFrame = StartFrame;
        playbackDirection = EndFrame > StartFrame ? 1 : -1;
        SetFrame();
        while ((int)currentFrame != (int)EndFrame) {
			// TODO: remove ref to unity deltatime
			currentFrame += Playback.GetSafeDeltaTime(Time.deltaTime) * FramesPerSecond * speed * playbackDirection;
			SetFrame();
        yield return null;
        }
        yield break;
    }

    #endregion


	#region Rendering

	public void SetFrame(int Frame = -1) {
		// if (!enabled)
		// 	return;
		if (!File.HasValidImages)
			return;
		if (Frame < 0) 
			Frame = CurrentFrame;
		if (Frame > Timeline.Count) {
			Debug.LogErrorFormat("Can't find frame {0}", Frame);
			return;
		}
		Frame = Mathf.Clamp(Frame, 0, Timeline.Count - 1);

		// TODO: update renderers
		OnFrameChanged?.Invoke(Frame);

	// 	if (!Application.isPlaying) {
	// 		spriteRenderer = GetComponent<SpriteRenderer>();
	// 		uiImageRenderer = GetComponent<Image>();//
	// 		uiRawImageRenderer = GetComponent<RawImage>();//
    //   genericRenderer = GetComponent<Renderer>();
	// 	}

	// 	Sprite sprite = null;
	// 	Texture2D texture = null;

	// 	if (enabled && HasValidImages) { // Not sure if hiding the sprite when animator is disabled is what we want
	// 		if (Frame < 0) 
	// 			Frame = CurrentFrame;
	// 		if (Frame > Timeline.Count) {
	// 			Debug.LogErrorFormat(this, "Can't find frame {0}", Frame);
	// 			return;//
	// 		}
	// 		Frame = Mathf.Clamp(Frame, 0, Timeline.Count - 1);

	// 		// Only get sprites if we need to (They might get generated and make things slower)
	// 		if (spriteRenderer || uiImageRenderer)
	// 			sprite = Sprites[Timeline[Frame]];

	// 		// Only get textures if we need to (They might get generated and make things slower)
	// 		if (uiImageRenderer || uiRawImageRenderer || (genericRenderer != null && genericRenderer != pRenderer))
	// 			texture = Textures[Timeline[Frame]];
	// 	}

    // if (genericRenderer != null && genericRenderer != pRenderer) {
    //   genericRenderer.GetPropertyBlock(_propBlock);
    //   if (spriteRenderer) {
    //     Sprite prevSprite = spriteRenderer.sprite;
	// 			var prevSize = spriteRenderer.size;
	// 			// Change sprite
    //     spriteRenderer.sprite = sprite;
	// 			// size got reset, assign back the user-edited value
    //     spriteRenderer.size = prevSize;
    //     _propBlock.SetColor("_Color", spriteRenderer.color);
    //   }
	// 		if (texture) {
	// 			_propBlock.SetTexture("_MainTex", texture);
	// 			_propBlock.SetTexture("_EmissionMap", texture);
	// 		}
    //   genericRenderer.SetPropertyBlock(_propBlock);
	// 	}

	// 	if (uiImageRenderer != null) {
	// 		// uiImageRenderer.sprite = File.FirstFrame != null ? File.FirstFrame.Sprite : null;
	// 		uiImageRenderer.sprite = sprite;
	// 		uiImageRenderer.SetAllDirty();
	// 	}
	// 	if (uiRawImageRenderer != null) {
	// 		uiRawImageRenderer.texture = texture;
	// 	}
	}

	#endregion
}
}