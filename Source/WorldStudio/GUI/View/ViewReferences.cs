using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
// Holds Unity references for use in the UI
public class ViewReferences : ViewReferencesBase
{
    [System.Serializable]
    public struct TransitionReferences {
        [System.Serializable]
        public struct Curtains
        {
            public DoodleStudio95.DoodleAnimationFile curtain;
            public DoodleStudio95.DoodleAnimationFile circle;
            public DoodleStudio95.DoodleAnimationFile noise;
            public DoodleStudio95.DoodleAnimationFile side;
        }
        
        public DoodleStudio95.DoodleAnimationFile[] textures;
    }
    public TransitionReferences transition;

    [System.Serializable]
    public struct TitleViewReferences {
        public GameObject container;

        public Renderer background;
        public TextMeshProUGUI version;

        public Transform stickersParent;
        public Material stickersMaterial;

        public GameObject logoButton;
        public GameObject discordButton;
        public GameObject makeButton;
        public GameObject playButton;

        public GameObject exitButton;
    }
    public TitleViewReferences title;

    [System.Serializable]
    public struct MainViewReferences {
        public GameObject allGUI;
        public GameObject editModeGUI;
        public GameObject playModeGUI;

        internal CanvasGroup allGuiCanvasGroup;
        internal Canvas allGuiCanvas;
        internal CanvasScaler allGUiCanvasScaler;

        [System.Serializable]
        public struct Icons
        {
        }
        public Icons icons;

        public GameObject burgerButton;

        public Camera camera;
        public GameObject postFXLevel;
        public GameObject postFXDof;
        public GameObject environment;

        public GameObject camButton;
        public GameObject captureButton;
        public GameObject roomSettingsButton;
        public GameObject fullscreenButton;
        public GameObject centerCameraToPlayerButton;

        
        public GameObject rewind;
        public GameObject play;
        public GameObject stop;

        public GameObject interact;
        public Sprite interactPortal;
        public Sprite interactVehicle;
        public Sprite interactObject;

        public GameObject transition;
        public DoodleStudio95.DoodleAnimationFile transitionAnimation;

        public GameObject tooltipTool;
        public TextMeshProUGUI tooltipToolText;

        public TextMeshProUGUI bottomText;

        public GameObject cameraEditorContainer;
        public GameObject cameraRotateLeft;
        public GameObject cameraRotateRight;
        public GameObject cameraZoomIn;
        public GameObject cameraZoomOut;

        public GameObject playControls;
        public GameObject playControlsPC;
        public GameObject playControlsMobile;
    }
    public MainViewReferences main;

    [System.Serializable]
    public struct ConfirmPopupReferences {
        public GameObject popup;
        public TextMeshProUGUI text;
        public TextMeshProUGUI button1Text;
        public TextMeshProUGUI button2Text;
        public GameObject button1;
        public GameObject button2;
    }
    public ConfirmPopupReferences confirmPopup;

    [System.Serializable]
    public struct EditViewReferences {
        public GameObject container;
        [System.Serializable]
        public struct Icons
        {
            
        }
        public Icons icons;

        public GameObject undoButton;
        public GameObject redoButton;


        // public GameObject addTools;

        // public GameObject addCycleIdle;
        // public GameObject addCycleIdleAddButton;
        // public GameObject addCycleAdd;
        // public GameObject addCycleAddCloseButton;
        // public GameObject addCycleAdding;
        // public GameObject addCycleAddingCloseButton;

        // public GameObject addPaint;
        // public GameObject addObject;
        // public GameObject addSticker;
        // public GameObject addSpline;
        // public GameObject addProps;

        public GameObject addDoodleStudio;

        public RectTransform mainRT;
        public RectTransform sidebarRT;

        [System.Serializable]
        public struct SidebarReferences
        {
            public GameObject expandButton;

            public RectTransform container;
            public AnimationsList animationsList;
            public CanvasGroup listGroup;
            

            public GameObject editButton;
            public GameObject cloneButton;
            public GameObject delButton;
            public GameObject searchButton;

            public GameObject gridSizeButton;
        }
        public SidebarReferences sidebar;

        public GameObject toolSelect;
        public GameObject toolPan;
        public GameObject toolErase;
        public GameObject toolBrush;
        public GameObject toolPlace;
        public GameObject toolSticker;
        public GameObject toolPaint;
        public GameObject toolBuildings;
        public GameObject toolProps;
        public GameObject toolSky;
        public GameObject toolDialog;

        [System.Serializable]
        public struct AnimationPaletteReferences
        {
            public GameObject container;
            public GameObject listContainer;
            public Button listClose;
            public AnimationsList list;
            public Button listDragger;
            public Button listDraggerClose;
            public GameObject selectedAnimationButton;
            public SimpleDoodlePlayer selectedAnimationPlayer;
            public GameObject filterPaint;
        }
        public AnimationPaletteReferences palette;

        [System.Serializable]
        public struct SelectedDoodleReferences
        {
            public GameObject container;
            public GameObject replaceButton;
            public SimpleDoodlePlayer player;
            public GameObject editButton;
        }
        public SelectedDoodleReferences selected;

        [System.Serializable]
        public struct SelectionReferences
        {
            public GameObject container;
            public EditorSelect editor;

            public GameObject replaceButton;
            public GameObject editToolsContainer;
            public GameObject deleteButton;
            public GameObject editButton;
            public GameObject flipButton;

            public GameObject lookAtCamButton;

            public GameObject size;
            public GameObject increaseSizeButton;
            public GameObject decreaseSizeButton;
            public TextMeshProUGUI sizeText;

            [System.Serializable]
            public struct ObjectTransformReferences
            {
                public GameObject container;
                public RectTransform rectTransform;
                
                public GameObject border;
                
                public GameObject moveButton;
                public GameObject rotateButton;
                public GameObject moveYButton;
                public GameObject rotateStandingButton;

                public GameObject areaMoveY;
                public GameObject areaDrag;
                public GameObject areaRotate;
                public GameObject areaRotateStanding;

            }
            public ObjectTransformReferences transform;

            [System.Serializable]
            public struct ObjectTransform3DReferences
            {
                public GameObject container;
                public RectTransform rectTransform;
                public Image border;
                public GameObject grid;
                public GameObject rotateTurn;
            }
            public ObjectTransform3DReferences transform3D;
        }
        public SelectionReferences selection;

        public GameObject sizeContainer;
        
    }
    public EditViewReferences edit;


    [System.Serializable]
    public struct AddStickerViewReferences {

        public GameObject container;
        public EditorStickers editor;
        
    }
    public AddStickerViewReferences addSticker;

    [System.Serializable]
    public struct AddPropReferences {
        public GameObject container;
        public EditorProps editor;

        [System.Serializable]
        public struct PortalAddPopup {
            public GameObject popup;
            public RoomsList roomsList;
            public GameObject closeButton;
            public GameObject confirmButton;
            
        }
        public PortalAddPopup portalAdd;
        
    }
    public AddPropReferences addProp;

    [System.Serializable]
    public struct AddSplineReferences {
        public GameObject container;
        public EditorBrush editor;
        
        public GameObject tools;
        public GameObject splineSwitch;
        public GameObject surfaceSwitch;
        
    }
    public AddSplineReferences addSpline;

    [System.Serializable]
    public struct AddPaintEnvironmentReferences {
        public GameObject container;
        public EditorBrushPaint editor;
    }
    public AddPaintEnvironmentReferences addPaintEnvironment;

    [System.Serializable]
    public struct AddBuildingViewReferences {
        public GameObject container;
        
        [System.Serializable]
        public struct Icons
        {
            public Sprite roofDisabled;
            public Sprite roofFlat;
            public Sprite roofSlanted;
            public Sprite roofCurved;
        }
        public Icons icons;
        
        public EditorBuild editor;
        
        public GameObject tools;
        public GameObject toolWallButton;
        public GameObject toolRoomButton;
        public GameObject toolBlockButton;
        public GameObject toolFloorButton;

        public GameObject snapButton;
        public GameObject snapWallsButton;

        public GameObject roofButton;
        public GameObject decreaseStoriesButton;
        public GameObject increaseStoriesButton;
        public TextMeshProUGUI storiesText;

        public GameObject confirmButton;

    }
    public AddBuildingViewReferences addBuilding;

    [System.Serializable]
    public struct DoodleStudioViewReferences {

        public EditorDraw editor;
        
    }
    public DoodleStudioViewReferences doodlestudio;

    [System.Serializable]
    public struct ToolEraseReferences {

        public EditorErase editor;
        
    }
    public ToolEraseReferences toolErase;

    [System.Serializable]
    public struct ToolCameraReferences {

        public GameObject container;
        public EditorHandheldCamera editor;

        public GameObject closeButton;
        public GameObject sliderZoom;
        public GameObject captureButton;
        public GameObject view;
        
    }
    public ToolCameraReferences toolCamera;

    [System.Serializable]
    public struct RoomLoadSaveViewReferences {
        [System.Serializable]
        public struct Icons
        {
            
        }
        public Icons icons;
        public GameObject popup;
        public GameObject closeButton;

        public GameObject newRoom;
        public GameObject saveRoom;
        public GameObject newFromTemplate;

        public GameObject updatePlayerPos;
        public GameObject sunlight;
        
        public GameObject share;
        public GameObject exportFBX;
        public GameObject open;

        public GameObject pcContainer;
        public GameObject fullscreen;
        public GameObject quitButton;
        
    }
    public RoomLoadSaveViewReferences roomLoadSave;

    [System.Serializable]
    public struct RoomNewViewReferences {
        [System.Serializable]
        public struct Icons
        {
            
        }
        public Icons icons;
        public GameObject container;
        public GameObject backButton;

        public RoomsList templatesList;

        public GameObject newBlank;
        public GameObject newGrass;
        
    }
    public RoomNewViewReferences roomNew;

    [System.Serializable]
    public struct BurgerPopupReferences {
        [System.Serializable]
        public struct Icons
        {
            
        }
        public Icons icons;
        public GameObject container;
        public GameObject closeArea;
        public GameObject closeButton;

        public GameObject saveButton;
        public GameObject quitButton;
        
    }
    public BurgerPopupReferences burger;

    [System.Serializable]
    public struct ProjectsViewReferences {
        [System.Serializable]
        public struct Icons
        {
            
        }
        public Icons icons;
        public GameObject container;
        public GameObject backButton;

        public ProjectsList list;

        public GameObject newBlank;
        
    }
    public ProjectsViewReferences projects;

    [System.Serializable]
    public struct ProjectEditReferences {
        [System.Serializable]
        public struct Icons
        {
            
        }
        public Icons icons;
        public GameObject container;
        public GameObject backButton;

        public GameObject playButton;
        public GameObject deleteButton;

        public RoomsList roomsList;
        
        public TextMeshProUGUI projectName;
        public RawImage thumbnail;

        public GameObject addRoomButton;
        
    }
    public ProjectEditReferences projectEdit;

    [System.Serializable]
    public struct RoomSettingsViewReferences {
        [System.Serializable]
        public struct Icons
        {
            
        }
        public Icons icons;
        public GameObject popup;
        public GameObject closeButton;
        public GameObject closeArea;

        public GameObject updatePlayerPos;

        public GameObject playerPosition;
        public GameObject playerAnimationIdle;
        public GameObject playerAnimationWalk;
        public GameObject sunlight;
        public GameObject cameraType;
        public GameObject shadows;
        public GameObject playerLight;

        public GameObject sliderTime;
        public GameObject sliderSunRotation;
        
    }
    public RoomSettingsViewReferences roomSettings;

    [System.Serializable]
    public struct ToolDialogViewReferences {
        [System.Serializable]
        public struct Icons
        {
            
        }
        public Icons icons;
        public GameObject popup;
        public GameObject closeButton;

        public GameObject framePrefab;
        public GameObject minimapFramePrefabBubble;
        public GameObject minimapFramePrefabIcon;

        public Transform framesContainer;
        public Transform minimapFramesContainer;

        public RectTransform minimapVisor;
        
    }
    public ToolDialogViewReferences dialog;
    
}
}