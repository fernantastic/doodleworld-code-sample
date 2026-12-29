using System.Collections;
using System.Collections.Generic;

namespace DoodleStudioWorld
{
[System.Serializable]
public class Preferences
{
    internal static int VERSION = 2024 * 10000 + 05 * 100 + 10;


    [System.Serializable]
    public enum Quality {
		Chunky = 0, // FilterMode.Point
		Smooth = 2 // FilterMode.Trilinear
	}

    [System.Serializable]
	public enum Compression {
		None,
		DXT5,
	}


	/// START USER-EDITABLE
	public int RadialSymmetryRepetitions;
	public bool ShowGrabTool;

	public float BrushSize1;
	public float BrushSize2;
	public float BrushSize3;
	public float BrushSize4;
	public float BrushSize5;

	public float GetSize(int slot)
    {
		switch(slot)
		{
			case 0: return BrushSize1;
			case 1: return BrushSize2;
			case 2: return BrushSize3;
			case 3: return BrushSize4;
			case 4: return BrushSize5;
		}
		return BrushSize3;
	}
    public int GetSizeSlot(float size)
    {
        if (size == BrushSize1) return 0;
        if (size == BrushSize2) return 1;
        if (size == BrushSize3) return 2;
        if (size == BrushSize4) return 3;
        if (size == BrushSize5) return 4;
        return 3;
    }

	// public List<ColorPalette> Palettes = new List<ColorPalette>();

	public bool ShowJumbleTool;
	// public Texture2D ReferenceImage;

	public bool SoundRecorder;
	// public Texture2D CustomBrush;
	// public UnityEngine.Texture2D CustomPattern;
	public Compression compression;

	/// END USER-EDITABLE

	internal const byte FLOOD_FILL_THRESHOLD = 160; // how far into a pixel's alpha value should we paint? (ie alpha value under which it's considered a transparent pixel)
	internal static float PATTERN_REPETITIONS = 10;
	internal static bool SHOW_DEBUG_INPUTRECTS = false;

	internal static bool CHECK_DRAW_FREQUENCY = true;
    internal static double DRAW_FREQUENCY = 0.002f;
	internal static float LINE_TO_FREQUENCY = 1.0f;

	// [System.Serializable]
	// public class ColorPalette {
	// 	public string name;
	// 	public List<Color> colors;
	// 	public ColorPalette(string name = "Palette", List<Color> colors = null) {
	// 		this.name = name;
	// 		this.colors = new List<Color>();
	// 		if (colors != null) {
	// 			foreach(var c in colors) {
	// 				this.colors.Add(c);
	// 			}
	// 		}
	// 	}
	// 	public static ColorPalette ColorPaletteStr(string name = "Palette", List<string> colors = null) {
	// 		var cp = new ColorPalette();
	// 		if (colors != null) {
	// 			foreach(var s in colors) {
	// 				cp.colors.Add(DrawUtils.ColorFromString(s));
	// 			}
	// 		}
	// 		return cp;
	// 	}
	// 	public void Add(Color color) { colors.Add(color); }
	// 	public void Remove(Color color) { if (colors.Contains(color)) colors.Remove(color); }
	// }

	public static Preferences GetDefaultPreferences()
    {
        return new Preferences()
        {
            // Palettes = new List<ColorPalette>(){
            //     // MSPAIN
            //     ColorPalette.ColorPaletteStr("mspain", new List<string>(){
            //     "000000","ffffff","c0c0c0","ea3f34","fff732","80f200","77fafc","0049fb",
            //     "e660ff","fff987","7df37e","a2fbfc","798dfc","e94887","ef8751","808080",
            //     "751b14","827c14","3d7900","387d7e","001f7e","722b80","817d43","183e3f",
            //     "208bfc","0d457e","6a4efc","784315"
            //     }),
            //     // Poop
            //     ColorPalette.ColorPaletteStr("poop", new List<string>() {
            //         "b18f62","786144","875b2f","6f4317","5b3b1c","5b442e","65584c","906c5a","926945"
            //     })
            // };

            // Preset_Character_Chunky = new NewImageParams(150, 200, (int)FramesPerSecond.Normal, FilterMode.Point);
            // Preset_Character_Smooth = new NewImageParams(384, 512, (int)FramesPerSecond.Normal, FilterMode.Trilinear);
            // Preset_Background_Chunky = new NewImageParams(400, 200, (int)FramesPerSecond.Normal, FilterMode.Point);
            // Preset_Background_Smooth = new NewImageParams(400 * 2, 200 * 2, (int)FramesPerSecond.Normal, FilterMode.Trilinear);
            // Preset_Square_Chunky = new NewImageParams(200, 200, (int)FramesPerSecond.Normal, FilterMode.Point);
            // Preset_Square_Smooth = new NewImageParams(200 * 2, 200 * 2, (int)FramesPerSecond.Normal, FilterMode.Trilinear);
            // Preset_PlayingCard_Chunky = new NewImageParams((int)(63.5f * 3), (int)(88.9f * 3), (int)FramesPerSecond.Normal, FilterMode.Point, Vector4.zero, DrawWindow.SymmetryMode.PlayingCard);
            // Preset_PlayingCard_Smooth = new NewImageParams((int)(63.5f * 8), (int)(88.9f * 8),(int)FramesPerSecond.Normal, FilterMode.Trilinear, Vector4.zero, DrawWindow.SymmetryMode.PlayingCard);
            // Preset_UI_Chunky = new NewImageParams(256, 256, (int)FramesPerSecond.Normal, FilterMode.Point, new Vector4(85, 85, 85, 85), DrawWindow.SymmetryMode.Fourways);
            // Preset_UI_Smooth = new NewImageParams(256 * 2, 256 * 2, (int)FramesPerSecond.Normal, FilterMode.Trilinear, new Vector4(85 *2, 85 * 2, 85 * 2, 85 * 2), DrawWindow.SymmetryMode.Fourways);

            BrushSize1 = 0,
            BrushSize2 = 0.003f,
            BrushSize3 = 0.007f,
            BrushSize4 = 0.016f,
            BrushSize5 = 0.045f,

            RadialSymmetryRepetitions = 4,

            compression = Compression.DXT5,

            SoundRecorder = false,
            ShowGrabTool = true,
            ShowJumbleTool = false
        };
    }
}
}