using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DoodleStudioWorld.DoodleStudio
{
// Holds Unity references for use in the UI
public class ViewReferences : ViewReferencesBase
{
    public GameObject canvas;
    
    [System.Serializable]
    public struct DrawViewReferences {
        public DrawViewReferencesFile file;
        public DrawViewReferencesTimeline timeline;
        public DrawViewReferencesToolbox tools;
        public DrawViewReferencesColor color;
        public DrawViewReferencesFooter footer;
        public DrawViewReferencesDrawing drawing;

        public GameObject undoButton;
        public GameObject redoButton;

        public GameObject closeButton;

        public CanvasGroup brushSizeGroup;
        public GameObject[] brushSizeButtons;

        public GameObject slider;
        public GameObject finishDrawing;
        public GameObject placeDrawing;
        public GameObject worldDrawing;
    }
    [System.Serializable]
    public struct DrawViewReferencesFile {
        public GameObject newFile;
        public GameObject load;
        public GameObject save;
    }
    [System.Serializable]
    public struct DrawViewReferencesTimeline {
        [System.Serializable]
        public struct Icons
        {
            public Sprite play;
            public Sprite pause;
            
            public Sprite[] playbackMode;
            public Sprite[] speed;
        }
        public Icons icons;

        public GameObject framesContainer;
        public GameObject framePrefab;
        public GameObject frameMarker;

        public GameObject rec;
        public GameObject play;
        public GameObject advance;
        public GameObject loop;
        public GameObject speed;
        public GameObject addFrame;
        public GameObject removeFrame;
        public GameObject longerFrame;
        public GameObject shorterFrame;
        public GameObject duplicateFrame;
        public GameObject moveFrameLeft;
        public GameObject moveFrameRight;

        public RectTransform scrub;

        public GameObject multiframe;
    }
    [System.Serializable]
    public struct DrawViewReferencesToolbox {
        public GameObject toolboxContainer;

        public GameObject drawTool;
        public GameObject drawToolInk;
        public GameObject drawToolMask;
        public Sprite[] drawToolMaskIcons;

        public GameObject eraseTool;

        public GameObject bucketTool;
        public GameObject bucketToolEffect;
        public Sprite[] bucketToolEffectIcons;
        public GameObject bucketToolRainbow;

        public GameObject grabTool;
        public GameObject grabToolEffect;
        public Sprite[] grabToolEffectIcons;
    }
    [System.Serializable]
    public struct DrawViewReferencesColor {
        public CanvasGroup containerGroup;
        public GameObject picker;
        public GameObject darkCheckerboard;
        public GameObject turtleBackground;
        public GameObject turtleForeground;
        public GameObject[] grid;
        
        public GameObject pickerPopup;
        public ColorPicker pickerScript;
        public GameObject pickerCloseButton;
        
    }
    [System.Serializable]
    public struct DrawViewReferencesFooter {
        public GameObject onionSkin;
        public GameObject symmetry;
        public Sprite[] symmetryIcons;
        public GameObject pattern;
        public Sprite[] patternIcons;
        public GameObject referenceImg;
        public GameObject flip;
        public GameObject settings;
        public GameObject animSettings;
        public GameObject mobileCamera;
    }
    [System.Serializable]
    public struct DrawViewReferencesDrawing {
        public GameObject drawingArea;
        public AspectRatioFitter drawingAreaFitter;
        public GameObject drawablePrefab;
        public Transform drawablesContainer;

        public RawImage checkerboard;
        public RectInputHandler inputHandler;

        public GameObject canvasBackground;
        public Mask canvasMask;
    }
    public DrawViewReferences draw;

    [System.Serializable]
    public struct LoadViewReferences {
        public GameObject container;
        public GameObject closeButton;
    }
    public LoadViewReferences load;

    [System.Serializable]
    public struct NewViewReferences {
        public GameObject container;
        public GameObject newSquare;
        public GameObject newLandscape;
        public GameObject newCharacter;
        public GameObject newCard;
        public GameObject newGUI;
        public GameObject closeButton;
    }
    public NewViewReferences newDialog;

    [System.Serializable]
    public struct PreferencesViewReferences {
        public GameObject container;
        public GameObject closeButton;
        public GameObject saveButton;
        public GameObject resetButton;
    }
    public PreferencesViewReferences preferences;

    [System.Serializable]
    public struct AnimSettingsViewReferences {
        [System.Serializable]
        public struct Icons
        {
            public Sprite[] size;
            public Sprite[] placement;
        }
        public Icons icons;

        public GameObject container;
        public GameObject closeButton;

        public GameObject size;
        public GameObject sizeIcon;
        public GameObject sizePrevButton;
        public GameObject sizeNextButton;

        public GameObject placement;
        public GameObject placementIcon;
        public GameObject placementPrevButton;
        public GameObject placementNextButton;

        public TagsList tagsList;
        public TagsEditableList tagsEditable;
        public TMP_InputField tagsInput;

        public RawImage previewImage;

        public GameObject massEditButton;

        public GameObject exportVideo;
        public GameObject exportGif;
        
    }
    public AnimSettingsViewReferences animSettings;

    [System.Serializable]
    public struct DebugMassAnimSettingssEditReferences {

        public GameObject container;
        public GameObject closeButton;

        public AnimationsList list;
        public TagsList tagsList;
        public TagsEditableList tagsEditable;
        public TMP_InputField tagsInput;

        public GameObject toggleMultiple;

        public GameObject size;
        public GameObject sizeIcon;
        public GameObject sizePrevButton;
        public GameObject sizeNextButton;

        public GameObject placement;
        public GameObject placementIcon;
        public GameObject placementPrevButton;
        public GameObject placementNextButton;

        public GameObject loadFromSelectionButton;
        public GameObject saveButton;
        public GameObject replaceTags;
        public GameObject saveTags;
        public GameObject savePlacement;
        public GameObject clearSelection;
        public GameObject selectTagless;
        public GameObject selectPlacementless;
        public GameObject delete;
        // Nuclear
        public GameObject reloadInitialAssets;
        public GameObject resaveAll;
        
    }
    public DebugMassAnimSettingssEditReferences debugMassAnimEdit;

    public Canvas canvasMain;
    public GraphicRaycaster canvasMainCaster;
}
}