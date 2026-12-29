using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DoodleStudio95;
using System.IO;
using System.Linq;

namespace DoodleStudioWorld.DoodleStudio
{
// Tools to convert to/from old Doodle Studio 95 files
public static class LegacyUtils
{
    
    public static void ProcessDoodleFileForDrawable(DoodleStudio95.DoodleAnimationFile file, out Animation animation, out List<AnimationFactory.RuntimeAsset.EditableFrame> frames)
    {
        animation = new Animation(file.width, file.height, 0);

        var existing = AnimationFactory.Assets.Where(a => a.Animation.Name == file.name).FirstOrDefault();
        if(existing != null)
        {
            Debug.Log("Found existing animation by name, using same GUID");
            FileIO.DeleteExistingAsset(FileIO.AssetType.Animation, existing.GUID);
            animation.descriptor.guid = existing.GUID;
        }

        // Settings
        {
            var settings = Animation.AnimationSettings.DEFAULT;

            settings.name = file.name;

            switch(file.playbackMode)
            {
                case DoodleAnimationFile.PlaybackMode.Loop:
                    settings.playbackMode = Playback.PlaybackMode.Loop;
                    break;
                case DoodleAnimationFile.PlaybackMode.LoopBackAndForth:
                    settings.playbackMode = Playback.PlaybackMode.LoopBackAndForth;
                    break;
                case DoodleAnimationFile.PlaybackMode.Once:
                    settings.playbackMode = Playback.PlaybackMode.Once;
                    break;
                case DoodleAnimationFile.PlaybackMode.SingleFrame:
                    settings.playbackMode = Playback.PlaybackMode.SingleFrame;
                    break;
            }

            switch(file.framesPerSecond)
            {
                case DoodleAnimationFile.FramesPerSecond.Slow:
                    settings.framesPerSecond = (int)Playback.FramesPerSecond.Slow;
                    break;
                case DoodleAnimationFile.FramesPerSecond.Normal:
                    settings.framesPerSecond = (int)Playback.FramesPerSecond.Normal;
                    break;
                case DoodleAnimationFile.FramesPerSecond.Fast:
                    settings.framesPerSecond = (int)Playback.FramesPerSecond.Fast;
                    break;
            }

            settings.spriteBorder = file.spriteBorder;
            settings.filterMode = file.filterMode;

            animation.settings = settings;
        }

        // Window State
        {
            var state = DrawViewState.DEFAULT;
            
            switch(file.patternMode)
            {
                case DoodleAnimationFile.PatternMode.Disabled:
                    state.patternMode = DrawViewState.PatternMode.Disabled;
                break;
                case DoodleAnimationFile.PatternMode.HorizontalAndVertical:
                    state.patternMode = DrawViewState.PatternMode.HorizontalAndVertical;
                    break;
                case DoodleAnimationFile.PatternMode.Horizontal:
                    state.patternMode = DrawViewState.PatternMode.Horizontal;
                    break;
                case DoodleAnimationFile.PatternMode.Vertical:
                    state.patternMode = DrawViewState.PatternMode.Vertical;
                    break;
            }
            state.darkCheckerboard = file.darkCheckerboard;
            
            animation.state = state;
        }

        // Frames
        frames = new List<AnimationFactory.RuntimeAsset.EditableFrame>();
        for(int i = 0; i <file.frames.Count; i++)
        {
            animation.keyframes.Add(new Animation.Keyframe(file.frames[i].m_Length));
            
            frames.Add(AnimationFactory.RuntimeAsset.EditableFrame.LoadFromFile(file.width, file.height, file.frames[i].Texture));
        }


    }
}
}