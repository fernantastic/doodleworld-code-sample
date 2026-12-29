using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace DoodleStudioWorld.DoodleStudio
{
public static class Playback
{
    public enum PlaybackMode {
		Once,
		Loop,
		LoopBackAndForth,
		SingleFrame
	}
    public static Dictionary<PlaybackMode, string> PlaybackModeLabels = new Dictionary<PlaybackMode, string>() {
		{ PlaybackMode.Once, "Once" },
		{ PlaybackMode.Loop, "Loop" },
		{ PlaybackMode.LoopBackAndForth, "Loop Back and Forth" },
		{ PlaybackMode.SingleFrame, "Single Frame" }
	};

    public enum FramesPerSecond {
		Slow = 6,
		Normal = 8,
		Fast = 16,
	}
    public static Dictionary<FramesPerSecond, string> FramesPerSecondLabels = new Dictionary<FramesPerSecond, string>() {
		{ FramesPerSecond.Slow, "Slow" }, 
		{ FramesPerSecond.Normal, "Normal"}, 
		{ FramesPerSecond.Fast, "Fast" }
	};

    [System.Serializable]
	public struct Settings {
		public bool randomizeOnStart;
		public bool playOnStart;

		public bool overrideFileSettings;
		public PlaybackMode customPlaybackMode;
		public int customFramesPerSecond;
		public Vector4 customBorder;
        public float customPixelsPerUnit;
        public FilterMode customFilterMode;
        public TextureWrapMode wrapMode;
		public int startFrame; // Range of animation start 

		public static Settings DEFAULT { get { return new Settings() {
				randomizeOnStart = true,
				playOnStart = true,
				overrideFileSettings = false,
				customPlaybackMode = PlaybackMode.Loop,
				customFramesPerSecond = (int)FramesPerSecond.Normal,
				customBorder = Vector4.zero,
				customPixelsPerUnit = 100,
				customFilterMode = FilterMode.Trilinear,
				wrapMode = TextureWrapMode.Clamp,
				startFrame = 0,
			};
		}}

		internal static Settings FromFile(Animation file) {
			var s = DEFAULT;
			if (file != null) {
				s.customFramesPerSecond = (int)file.settings.framesPerSecond;
				s.customPlaybackMode = file.settings.playbackMode;
				s.customBorder = file.settings.spriteBorder;
                s.customFilterMode = file.settings.filterMode;
			}
			return s;
		}
		internal static Settings FromFile(Animation file, Settings existing) {
			var s = existing;
			if (file != null) {
				s.customFramesPerSecond = (int)file.settings.framesPerSecond;
				s.customPlaybackMode = file.settings.playbackMode;
				s.customBorder = file.settings.spriteBorder;
                s.customFilterMode = file.settings.filterMode;
			}
			return s;
		}
	}

    // To make sure playback doesn't get screwed up when there's a long delta time
	// eg. a big scene got loaded, we limit how slow the animations can run
	public static float GetSafeDeltaTime(float delta) {
		float minFps = 10;
		return Mathf.Min(1f / minFps, delta);
	}


}
}