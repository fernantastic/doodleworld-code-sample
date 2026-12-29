using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld
{
// Strings used in the GUI
public static class Strings
{
    static string[] BrushSizeTooltips = new string[] {
        "Tiny\nFor details",
        "Small\nFor most strokes",
        "Large\nFor thick lines",
        "Very Large\nEven bigger",
        "Excessive\nIt's not that big",
    };

    static string[] FillToolNames = new string[]{ "Instant", "Random", "Sideways", "Growing"};
    static string[] GrabModeNames = new string[]{ "None", "Smear"};//, "Blurry" };
    static string[] PatternModeNames = new string[]{ "Off", "Horizontal and Vertical", "Horizontal", "Vertical" };
    static string[] SymmetryModeNames = new string[]{ "Off", "Horizontal", "Vertical", "Four Ways", "Playing Card", "Radial" };
    static string[] OnionModeNames = new string[]{ "Off", "On" };
    static string[] ReferenceImageNames = new string[] { "off", "transparent", "on" };
    static string[] AlphaModeNames = new string[]{ "Off", "Paint Only Behind", "Paint Only Inside", "Ignore Strokes" };

    public static string CONFIRM_OK = "Cool";
    public static string CONFIRM_SAVED = "Saved!";
    public static string CONFIRM_ERROR = "Error saving! Ooops!";
    public static string CONFIRM_EXISTINGCHANGES = "There are unsaved changes, are you sure?";
    public static string CONFIRM_CONFIRM = "Confirm";
    public static string CONFIRM_CANCEL = "Cancel";

}
}