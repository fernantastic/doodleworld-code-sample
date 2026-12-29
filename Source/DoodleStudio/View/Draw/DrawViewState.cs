using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.DoodleStudio
{
// state of tools used in the drawing window. 
// Modified by GUI and also stored in the animation file
[System.Serializable]
public struct DrawViewState
{
    [System.Serializable]
    public enum Tool 
    {
        Brush, Eraser, Bucket, Grab, Jumble
    }
    
    [System.Serializable]
    public enum SymmetryMode {
        None,
        Horizontal,
        Vertical,
        Fourways,
        PlayingCard,
        Radial
    }
    public static string[] SymmetryModeLabels = new string[] { "Off", "Horizontal", "Vertical", "Fourways", "Playing Card", "Radial" };

    [System.Serializable]
    public enum OnionSkinMode {
        None,
        ThreeFramesForwardBack,
        Previous,
        PreviousAndNext
    }

    [System.Serializable]
    public enum PatternMode { 
		Disabled = 0,
		HorizontalAndVertical,
		Horizontal,
		Vertical
	}
    public static string[] PatternModeLabels = new string[] { "Off", "Horizontal and Vertical", "Horizontal", "Vertical" };

    [System.Serializable]
    public enum ReferenceImageMode { Off, Transparent, Opaque }

    public Color primaryColor;
    public Color secondaryColor;

    public Tool currentTool;
    public OnionSkinMode onionSkinMode;
    public SymmetryMode symmetryMode;
    public PatternMode patternMode;
    public int currentPalette;
    public bool darkCheckerboard;
    public ReferenceImageMode referenceImageMode;
    public bool editAllFrames;
    public bool show3Dworld;

    // Tools
    public BrushTool.Settings brushToolSettings;
    public EraserTool.Settings eraserToolSettings;
    public BucketTool.Settings bucketToolSettings;
    public GrabTool.Settings grabToolSettings;
    public JumbleTool.Settings jumbleToolSettings;


    internal struct DialogEditing
    {
        internal string dialogGUID;
        internal int timelinePosition;

        internal void Clear()
        {
            dialogGUID = null;
            timelinePosition = 0;
        }
    }
    internal DialogEditing dialogEditing;
    internal bool isDialogEditing { 
        get { 
            return !string.IsNullOrEmpty(dialogEditing.dialogGUID);
        }
    }

    static public DrawViewState DEFAULT { get { 
        int brushSize = 3;
        return new DrawViewState() {
            currentTool = Tool.Brush,
            onionSkinMode = OnionSkinMode.ThreeFramesForwardBack,
            symmetryMode = SymmetryMode.None,
            patternMode = PatternMode.Disabled,
            currentPalette = 0,
            primaryColor = Color.black,
            secondaryColor = Color.white,
            darkCheckerboard = false,
            editAllFrames = false,
            show3Dworld = false,
            referenceImageMode = ReferenceImageMode.Off,
            brushToolSettings = new BrushTool.Settings() {
                brushSize = brushSize,
                sizeByVelocity = false,
                alphaMode = BrushTool.AlphaMode.None
            },
            eraserToolSettings = new EraserTool.Settings() {
                brushSize = brushSize
            },
            grabToolSettings = new GrabTool.Settings() {
                brushSize = 3,
                grabMode = GrabTool.GrabMode.Normal
            },
            bucketToolSettings = new BucketTool.Settings() {
                floodType = BucketTool.FloodType.Normal,
                rainbow = false
            },
            jumbleToolSettings = new JumbleTool.Settings() {
                jumbleALot = false
            },

            dialogEditing = new DialogEditing() {
                dialogGUID = "",
                timelinePosition = 0
            }
        };
    } }

    public int GetBrushSizeIndex()
    {
        switch(currentTool)
        {
            case Tool.Brush:
            return brushToolSettings.brushSize;
            case Tool.Eraser:
            return eraserToolSettings.brushSize;
            case Tool.Grab:
            return grabToolSettings.brushSize;
        }
        Debug.LogWarning("No proper brush size found");
        return 3;
    }
    public float GetBrushSize()
    {
        return PreferencesManager.Preferences.GetSize(GetBrushSizeIndex());
    }

    public Color32 GetBrushColor()
    {
        switch(currentTool)
        {
            case Tool.Eraser:
            var c = primaryColor;
            c.a = 0;
            return c;
        }
        return primaryColor;
    }

    // Sometimes there's issues deserializing,
    // Let's just make sure certain thigns work how we
    // expect
    public void MakeSafe()
    {
        if (Mathf.Approximately(GetBrushSize(), 0))
            Debug.LogWarning("State loading error: Brush size was 0");
        {
            var brushSize = 3;
            switch(currentTool)
            {
                case Tool.Brush:
                brushToolSettings.brushSize = brushSize;
                break;
                case Tool.Eraser:
                eraserToolSettings.brushSize = brushSize;
                break;
                case Tool.Grab:
                grabToolSettings.brushSize = brushSize;
                break;
            }
        }
        if (
            Mathf.Approximately(primaryColor.r, 0) &&
            Mathf.Approximately(primaryColor.g, 0) &&
            Mathf.Approximately(primaryColor.b, 0) &&
            Mathf.Approximately(primaryColor.a, 0)
        )
        {
            Debug.LogWarning("State loading error: Brush color was clear");
            primaryColor = Colors.GetColorSafe(0, Colors.SWATCHES_DEFAULT);
        }
    }

    // 
    //  Methods for raising OnChanged when a variable is set
    //

    public static UnityEngine.Events.UnityAction OnChanged;
    public delegate void ChangeFunc();
    
    public void ChangeAndNotify(ChangeFunc change)
    {
        change.Invoke();
        OnChanged?.Invoke();
    }
    
}
}