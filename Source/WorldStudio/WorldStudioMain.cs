using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Linq;
using UnityEngine.InputSystem.Utilities;

namespace DoodleStudioWorld.WorldStudio
{
public class WorldStudioMain : MonoBehaviour
{
    public static bool IS_WORKSHOP = false;

    internal static UnityAction OnUpdate;

    [SerializeField] internal ViewManager viewManager;
    [SerializeField] internal CameraAndInputManager cameraAndInput;
    internal Undo undo { get; private set; }

    internal static WorldStudioMain instance;

    internal static System.Action<RuntimeMode> OnPlayModeChanged;
    internal static System.Action OnEnterEditMode;
    internal static System.Action OnEnterPlayMode;

    public FileIO.InitialAssets initialAssets;
    
    public new Camera camera { get { return cameraAndInput.camera; } }

    public enum DebugOption { None, StartOnEditor, StartOnDoodleStudio, LastLevel }
    public DebugOption debugOption;

    [System.Serializable]
    public class Transition
    {
        public DoodleStudio95.DoodleAnimationFile curtainIn;
        public DoodleStudio95.DoodleAnimationFile curtainOut;
        public DoodleStudio95.DoodleAnimationFile texture;
        public bool flipOnOut = false;
        public bool useMask = false;

        public Transition(DoodleStudio95.DoodleAnimationFile curtain = null)
        {
            curtainIn = curtain;
            curtainOut = curtain;
            useMask = false;
            flipOnOut = false;
        }

    }
    [System.Serializable]
    public class TransitionInfo
    {
        public GameObject transitionObject;
        public DoodleStudio95.DoodleAnimator animator;
        public Mask mask;
        public DoodleStudio95.DoodleAnimator textureAnimator;

        public Transition title;
        public DoodleStudio95.DoodleAnimationFile[] curtains;
        public DoodleStudio95.DoodleAnimationFile[] textures;
        public float duration = 0.3f;

        public Transition GetRandom()
        {
            var t = new Transition();
            t.curtainIn = t.curtainOut = curtains[Random.Range(0, curtains.Length)];
            t.texture = textures[Random.Range(0, textures.Length)];
            t.useMask = false;
            t.flipOnOut = Random.value > 0.5f;
            return t;
        }
    }
    public TransitionInfo transitions;
    
    [System.Serializable]
    public class BuiltinAnimation
    {
        public string guid;
        public DoodleStudio95.DoodleAnimationFile d95file;

        [SerializeField] AnimationFactory.RuntimeAsset _runtimeAsset;
        public AnimationFactory.RuntimeAsset RuntimeAsset { get {
            if (!_loaded)
            {
                _runtimeAsset = AnimationFactory.RuntimeAsset.LoadFromDoodleFile(d95file);
                _loaded = true;
            }
            return _runtimeAsset;
        }}

        bool _loaded;
        public DoodleStudio.Animation Animation { get {
            return RuntimeAsset.Animation;
        }}

        public Texture2D _debugTexture;
    }
    public List<BuiltinAnimation> builtinAnimations;

    [System.Serializable]
    public class PropPrefab
    {
        public string guid;
        public bool showOnGUI;
        public GameObject prefab;
        public Texture2D icon;
        public bool snapPosition;
        public bool snapRotation;
        public bool isPortal;
        public bool isScript;
    }
    public List<PropPrefab> propPrefabs;

    [System.Serializable]
    public class BuildingPrefab
    {
        public BuildingFactory.PartType type;
        public BuildingFactory.RoofType roofType;
        public GameObject prefab;
    }
    public List<BuildingPrefab> buildingPrefabs;

    public enum RuntimeMode {
        Edit, Play
    }
    RuntimeMode _playMode;
    internal RuntimeMode PlayMode { get { return _playMode; } }
    

    void Awake()
    {
        instance = this;
        PreferencesManager.Load();

        AnimationFactory.Initialize();
        AnimationFactory.Refresh();
        
        RoomFactory.Initialize();
        RoomFactory.Refresh();

        ProjectFactory.Initialize();
        ProjectFactory.Refresh();
        Debug.Log("Loading Doodle Version " + Preferences.VERSION);
        if (
            !RoomFactory.HasAsset(RoomFactory.ROOM_DEFAULT_GUID) || 
            RoomFactory.Get(RoomFactory.ROOM_DEFAULT_GUID).Room.IsGameVersionNewer
        ){
            Debug.Log("Loading initial assets");
            FileIO.LoadInitialAssets(initialAssets);
            AnimationFactory.Refresh();
            RoomFactory.Refresh();
            ProjectFactory.Refresh();
        }

        undo = new Undo();

        cameraAndInput = FindObjectOfType<CameraAndInputManager>();
        viewManager = FindObjectOfType<ViewManager>();

        cameraAndInput.Initialize();
        viewManager.Initialize();
        
        UnityEngine.Rendering.DebugManager.instance.enableRuntimeUI = false;

    }

    IEnumerator Start()
    {
        yield return null;
            
        System.Action onStart = () => viewManager.GetView<TitleView>().Open();

        if (Application.isEditor)
        {
            switch(debugOption)
            {
                case DebugOption.StartOnEditor:
                OpenEditMode();
                SetPlayMode(RuntimeMode.Edit);
                break;
                case DebugOption.StartOnDoodleStudio:
                OpenEditMode();
                SetPlayMode(RuntimeMode.Edit);
                yield return null;
                viewManager.GetView<EditView>().OpenTool(EditView.Tool.Doodle);
                break;
                case DebugOption.LastLevel:
                OpenEditMode();
                SetPlayMode(RuntimeMode.Edit);
                if (RoomFactory.Files.LoadedFiles.Count > 0)
                    RoomLoader.Instance.LoadRoom(RoomFactory.Files.LoadedFiles[RoomFactory.Files.LoadedFiles.Count - 1].guid);
                break;
                default:
                onStart?.Invoke();
                break;
            }
        }
        else
        {
            onStart?.Invoke();
        }

        FileIO.CheckFileArgs();

        if (IS_WORKSHOP)
        {

            var wr = viewManager.references as ViewReferences;
            var dr = DoodleStudio.DoodleStudioMain.instance.viewManager.references as DoodleStudio.ViewReferences;

            var objs = new List<GameObject>() {
                wr.edit.toolProps,
                wr.edit.toolBuildings,
                wr.edit.toolPaint,

                wr.main.camButton,
                wr.main.rewind,

                wr.roomSettings.cameraType,
                wr.roomSettings.sunlight,

                wr.edit.selected.editButton,

                wr.edit.sidebar.gridSizeButton,
                wr.edit.sidebar.searchButton,
                // wr.edit.sidebar.cloneButton,
                
                // wr.edit.undoButton,
                // wr.edit.redoButton,

                wr.projectEdit.playButton,

                // doodle
                dr.draw.worldDrawing,
                dr.draw.footer.animSettings,
                dr.draw.footer.mobileCamera,
                dr.draw.footer.referenceImg,
                dr.draw.tools.drawToolMask,
                dr.draw.tools.toolboxContainer.transform.Find("Tool Draw").gameObject,

                // dr.draw.undoButton,
                // dr.draw.redoButton
            };

            foreach(var obj in objs)
            {
                if (obj != null)
                    obj.SetActive(false);
            }

        }
    }

    void Update()
    {
        OnUpdate?.Invoke();
    }

    internal void OpenEditMode()
    {
        viewManager.GetView<MainView>().Open();
        SetPlayMode(RuntimeMode.Edit);
        // RoomLoader.Instance.NewDefault();
    }

    internal void OpenPlayMode(string guid, System.Action onLoad = null)
    {
        RoomLoader.Instance.LoadRoom(guid, onComplete: () => {
            viewManager.GetView<MainView>().Open();
            SetPlayMode(RuntimeMode.Play);
        });
    }
    
    internal bool TryGetPropPrefab(string guid, out PropPrefab propPrefab)
    {
        propPrefab = propPrefabs.Where(pf => pf.guid == guid).FirstOrDefault();
        return propPrefab != null;
    }
    internal bool TryGetSplinePropPrefab(out PropPrefab propPrefab)
    {
        return TryGetPropPrefab("spline-prop", out propPrefab);
    }
    internal bool TryGetPortalPrefab(out PropPrefab propPrefab)
    {
        return TryGetPropPrefab("portal", out propPrefab);
    }
    internal bool TryGetScriptPrefab(out PropPrefab propPrefab)
    {
        return TryGetPropPrefab("script", out propPrefab);
    }
    internal bool TryGetBuildingPrefab(BuildingFactory.PartType type, out BuildingPrefab prefab, BuildingFactory.RoofType roofType = BuildingFactory.RoofType.None)
    {
        if (type == BuildingFactory.PartType.Roof)
            prefab = buildingPrefabs.Where(pf => pf.type == type && pf.roofType == roofType).FirstOrDefault();
        else
            prefab = buildingPrefabs.Where(pf => pf.type == type).FirstOrDefault();
        return prefab != null;
    }
    internal bool TryGetBuiltinAnimation(string guid, out BuiltinAnimation builtinAnimInfo)
    {
        builtinAnimInfo = builtinAnimations.Where(pf => pf.guid == guid).FirstOrDefault();
        return builtinAnimInfo != null;
    }

    internal void SetPlayMode(RuntimeMode mode)
    {
        _playMode = mode;
        if (!viewManager.GetView<MainView>().open)
            viewManager.OpenView<MainView>();
        viewManager.GetView<MainView>().CloseChildren();
        if (mode == RuntimeMode.Edit)
            viewManager.OpenView<EditView>();
        OnPlayModeChanged?.Invoke(mode);
    }

    internal void DoTransition(System.Action OnMiddle = null, System.Action OnEnd = null, System.Action TriggerEndAction = null, Transition transition = null)
    {
        if (transition == null)
            transition = transitions.GetRandom();
        
        StartCoroutine(DoTransitionCR(transition: transition, OnMiddle: OnMiddle, OnEnd: OnEnd, TriggerEndAction: TriggerEndAction));
    }
    IEnumerator DoTransitionCR(Transition transition, System.Action OnMiddle, System.Action OnEnd = null, System.Action TriggerEndAction = null)
    {
        var animator = transitions.animator;
        transitions.transitionObject.SetActive(true);
        animator.ChangeAnimation(transition.curtainIn);
		animator.Show();
        animator.SetDuration(transitions.duration);
        transitions.textureAnimator.gameObject.SetActive(transition.useMask);
        transitions.mask.enabled = transition.useMask;
        if (transition.useMask)
            transitions.textureAnimator.ChangeAnimation(transition.texture);

		yield return animator.PlayAndPauseAt();

        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        OnMiddle?.Invoke();

        System.Action endOp = () => StartCoroutine(DoTransitionEnd(transition, OnEnd));
        if (TriggerEndAction != null)
        {
            TriggerEndAction += endOp;
        } else {
		    endOp.Invoke();
        }
    }
    IEnumerator DoTransitionEnd(Transition transition, System.Action OnEnd = null)
    {
        var animator = transitions.animator;
        animator.ChangeAnimation(transition.curtainOut);
        
        // TODO: move to SimpleDoodlePlayer and use this
        // if (transition.flipOnOut)
        //     animator.flippedX = true;
        
        // Play the transition backwards
		yield return animator.PlayAndPauseAt(-1, 0); 
		
		animator.Hide();
        transitions.transitionObject.SetActive(false);

        OnEnd?.Invoke();
    }
}
}