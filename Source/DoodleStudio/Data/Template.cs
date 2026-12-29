using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.DoodleStudio
{
public static class Template
{
    [System.Serializable]
	public enum TemplateType {
		Default,

		Square,
		Character,
		Landscape,
		Card,
		NineSlice,

        StandingTool,
        StickerTool,
        BucketTool,

        DialogBubble
	}

    [System.Serializable]
	public struct TemplateDescriptor
	{
		public int width;
		public int height;
		public int startingKeyframes;
		public Animation.AnimationSettings settings;
		public DrawViewState state;
	}

	public static TemplateDescriptor GetTemplate(TemplateType type)
	{
		int width = 200;
		int height = 200;
		int startingKeyframes = 1;
		var settings = Animation.AnimationSettings.DEFAULT;
		var state = DrawViewState.DEFAULT;

		switch (type) {
			
		case TemplateType.Default:
			width = 300;
			height = 300;
			break;
        case TemplateType.Square:
			width = 300;
			height = 300;
			break;
		case TemplateType.Character:
			width = 384;
			height = 512;
			break;
		case TemplateType.Landscape:
			width = 512;
			height = 384;
			break;
		case TemplateType.Card:
			width = 256;
			height = 356;
			state.symmetryMode = DrawViewState.SymmetryMode.PlayingCard;
			break;
		case TemplateType.NineSlice:
			width = 256;
			height = 256;
			settings.spriteBorder = new Vector4(.33f, .33f, .33f, .33f);
			state.symmetryMode = DrawViewState.SymmetryMode.Fourways;
			state.patternMode = DrawViewState.PatternMode.HorizontalAndVertical;
			break;

        case TemplateType.StandingTool:
			width = 300;
			height = 300;
            state.show3Dworld = true;
			break;
        case TemplateType.StickerTool:
			width = 300;
			height = 300;
            state.show3Dworld = false;
			break;
        case TemplateType.BucketTool:
			width = 300;
			height = 300;
            state.patternMode = DrawViewState.PatternMode.HorizontalAndVertical;
            state.show3Dworld = false;
			break;
        
        case TemplateType.DialogBubble:
			width = 300;
			height = 300;
            state.show3Dworld = true;
			break;

		}


		return new TemplateDescriptor() {
			width = width,
			height = height,
			startingKeyframes = startingKeyframes,
			settings = settings,
			state = state
		};
	}
}
}