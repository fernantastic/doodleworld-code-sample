using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.DoodleStudio
{
public class GrabTool : Tool
{
    [System.Serializable]
    public enum GrabMode { Normal, Smear, Blurry/*, Glitch*/ }
    public static string[] GrabModeLabels = new string[] { "Normal", "Smear", "Blurry"/*, "Glitch"*/ };

    [System.Serializable]
    public struct Settings {
        public int brushSize;
        public GrabMode grabMode;
    }
}
}