using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.DoodleStudio
{
public class BrushTool : Tool
{
    [System.Serializable]
    public enum AlphaMode { None, PaintOnlyBehind, PaintOnlyInside, IgnoreStrokes }
    public static string[] AlphaModeLabels = new string[] { "Off", "Behind Existing Drawing", "Only Inside Existing Drawing", "Ignore Black Lines" };

    [System.Serializable]
    public struct Settings {
        public int brushSize;
        public bool sizeByVelocity;
        public AlphaMode alphaMode;
    }

    override internal void Apply(DrawViewState settings, Keyframe keyframe)
    {
        var brushSize = settings.brushToolSettings.brushSize;
        var sizeByVelocity = settings.brushToolSettings.sizeByVelocity;
        var alphaMode = settings.brushToolSettings.alphaMode;
    }

}
}