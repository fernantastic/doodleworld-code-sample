using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.DoodleStudio
{
public class BucketTool : Tool
{
    [System.Serializable]
    public enum FloodType {
        Normal,
        Random,
        RightToLeftSlow,
        Growing
    }
    public static string[] FloodTypeLabels = new string[] { "Regular", "Random", "Right to Left", "Growing" };

    [System.Serializable]
    public struct Settings {
        public FloodType floodType;
        public bool rainbow;
    }

    override internal void Apply(DrawViewState settings, Keyframe keyframe)
    {
        var floodType = settings.bucketToolSettings.floodType;
    }
}
}