using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using DoodleStudio95;
using Lean;
using Lean.Touch;
using CW.Common;
using Cinemachine;

namespace DoodleStudioWorld.WorldStudio
{
public class CameraAndInputManager : MonoBehaviour
{
    internal const float CAMERA_CONSTRAINT_RADIUS_XZ = 50;

    public static CameraAndInputManager Instance { get { return WorldStudioMain.instance.cameraAndInput; }}

    public static System.Action<CameraType> OnEditorCameraChanged;
    
    public enum Mode
    {
        Disabled,
        Player,

        EditXZ,
        FocusOnObject,
    }

    public enum CameraType
    {
        None, FPS, ThirdPerson, Isometric, Topdown, Floating, EditorDragMove, EditDialog, Focus
    }
    public string[] CameraTypeLabels = new string[]
    {
        "None", "First Person", "Third Person", "Isometric", "Topdown", "Floating", "Editor", "Edit Dialog", "Focus"
    };
    
    new public Camera camera;
    public Transform cameraNavigator;
    public RectInputHandler inputHandler;

    [System.Serializable]
    public struct GUIReferences
    {
        public GameObject controlsContainer;
        public GameObject controlsPlay;
        public GameObject controlsEdit;
    }
    public GUIReferences guiReferences;

    [System.Serializable]
    public struct CameraReferences
    {
        public GameObject fpsRoot;
        public GameObject thirdpersonRoot;
        public GameObject editxzRoot;

        [System.Serializable]
        public struct DialogCameraReferences
        {
            public CinemachineVirtualCamera vcam;
        }
        public DialogCameraReferences dialog;

        [System.Serializable]
        public struct FocusCameraReferences
        {
            public CinemachineVirtualCamera vcam;
        }
        public FocusCameraReferences focus;
    }
    public CameraReferences cameraReferences;

    [System.Serializable]
    public struct InputReferences
    {
        public Lean.Gui.LeanJoystick joystickCameraEdit;
        public Lean.Gui.LeanJoystick joystickCameraPlay;
        public Lean.Gui.LeanJoystick joystickMove;

        [System.Serializable]
        public struct ThirdPersonCameraReferences
        {
            public CameraCustomInput input;
        }
        public ThirdPersonCameraReferences thirdperson;

        [System.Serializable]
        public struct FirstPersonCameraReferences
        {
            public CameraCustomInput input;
        }
        public FirstPersonCameraReferences fps;

        [System.Serializable]
        public struct EditCameraReferences
        {
            public Lean.Common.LeanPitchYaw yaw;
            public Lean.Common.LeanMaintainDistance distance;

            public Lean.Touch.LeanDragCameraPlus drag;
            public Lean.Touch.LeanMultiTwist twist;
            public Lean.Touch.LeanMultiPinch pinch;
            public Lean.Touch.LeanMultiDirection direction;
        }
        public EditCameraReferences editxz;

        [System.Serializable]
        public struct TopdownCameraReferences
        {
            public CwCameraMove move;
        }
        public TopdownCameraReferences topdown;
        [System.Serializable]
        public struct FloatingCameraReferences
        {
            public CwCameraMove move;
            public CameraCustomInput input;
            public CMF.CameraController controller;
        }
        public FloatingCameraReferences floating;
    }
    public InputReferences inputReferences;

    public CameraType CurrentCamera { get { 
        var type = CameraType.ThirdPerson;
        switch(mode)
        {
            case Mode.Player:
                type = GetCameraTypeFromRoom(RoomFactory.CurrentEditable.Room.descriptor.cameraType);
                if (type == CameraType.None)
                    type = CameraType.ThirdPerson;
                break;
            case Mode.EditXZ:
                type = CameraType.EditorDragMove;
                if (editCameraOverride != CameraType.None)
                    type = editCameraOverride;
                break;
        }
        return type;
    }}

    public Vector3 CameraForwardXZ { get {
        return new Vector3(camera.transform.forward.x, 0, camera.transform.forward.z);
    } }
    internal int FingerCount { get; private set; }

    Mode mode;
    CameraType editCameraOverride;

    List<LeanFinger> _fingers = new List<LeanFinger>();

    void OnEnable()
    {
        WorldStudioMain.OnPlayModeChanged += OnPlayModeChanged;
    }
    void OnDisable()
    {
        WorldStudioMain.OnPlayModeChanged -= OnPlayModeChanged;
    }

    void Update()
    {
        _fingers = LeanTouch.GetFingers(
            ignoreIfStartedOverGui: true, ignoreIfOverGui: true,
            requiredFingerCount: 0, ignoreHoverFinger: true
        );
        FingerCount = _fingers.Count;

        bool dragWithOneFinger = false;
        var editView = WorldStudioMain.instance.viewManager.GetView<EditView>();
        if (editView.open && (
            editView.CurrentTool == EditView.Tool.None || editView.CurrentTool == EditView.Tool.Select || editView.CurrentTool == EditView.Tool.Pan
        ))
        {
            // if (editView.CurrentTool == EditView.Tool.Select)
                // dragWithOneFinger = !Editing.Selection.HasSelection;
            // else
                dragWithOneFinger = true;
        }

        if (CurrentCamera == CameraType.EditorDragMove)
        {
            var p = camera.ScreenToViewportPoint(Input.mousePosition);
            var inScreen = p.x >= 0 && p.x <= 1 && p.y >= 0 && p.y <= 1;

            if (editView.open && editView.CurrentTool != EditView.Tool.Doodle)
            {
                if (inScreen && Input.mouseScrollDelta.y > 0)
                    ZoomEditCamera(1, false);
                else if (inScreen && Input.mouseScrollDelta.y < 0)
                    ZoomEditCamera(-1, false);

                if (Input.GetMouseButtonDown(1))
                {
                    inputReferences.editxz.drag.AddFinger(LeanTouch.Fingers[0]);
                } else if (Input.GetMouseButtonUp(1))
                {
                    inputReferences.editxz.drag.RemoveFinger(LeanTouch.Fingers[0]);
                }
                if (Input.GetMouseButtonDown(2))
                {
                    inputReferences.editxz.direction.AddFinger(LeanTouch.Fingers[0]);
                } else if (Input.GetMouseButtonUp(2))
                {
                    inputReferences.editxz.direction.RemoveFinger(LeanTouch.Fingers[0]);
                }

                if (!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.LeftAlt))
                {
                    if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
                        MoveEditCamera(-1, 0);
                    else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
                        MoveEditCamera(1, 0);
                    if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
                        MoveEditCamera(0, 1);
                    else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
                        MoveEditCamera(0, -1);
                }
            }

            foreach(var f in  _fingers)
            {
                if ((dragWithOneFinger && _fingers.Count > 0) || (!dragWithOneFinger && _fingers.Count > 1))
                    inputReferences.editxz.drag.AddFinger(f);
                if (_fingers.Count > 1)
                {
                    inputReferences.editxz.direction.AddFinger(f);
                    inputReferences.editxz.twist.AddFinger(f);
                    inputReferences.editxz.pinch.AddFinger(f);
                }
            }
        }
        else if (CurrentCamera == CameraType.Floating)
        {
            float s = 15;
            // if (Input.GetKey(KeyCode.Alpha1))
            //     s *= .1f;
            // else if (Input.GetKey(KeyCode.Alpha2))
            //     s *= .5f;
            // else if (Input.GetKey(KeyCode.Alpha3))
            //     s *= 2;
            
            inputReferences.floating.move.Sensitivity = s;
            
        }
    }

    void LateUpdate()
    {
    //     if (CurrentCamera == CameraType.EditorDragMove)
    //     {
    //         // if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D)
    //         var delta = new Vector2(0,0);
    //         if (Input.GetKey(KeyCode.A))
    //             delta.x = -1;
    //         if (Input.GetKey(KeyCode.D))
    //             delta.x = 1;
    //         if (Input.GetKey(KeyCode.W))    
    //             delta.y = 1;
    //         if (Input.GetKey(KeyCode.S))
    //             delta.y = -1;
            
    //         var d = inputReferences.editxz.distance;
    //         var d01 = (d.Distance - d.ClampMin) / (d.ClampMax - d.ClampMin);
    //         cameraReferences.editxzRoot.transform.position += new Vector3(delta.x, 0, delta.y) * Mathf.Lerp(7, 31, d01) * Time.deltaTime;
    //     }

        // constrain
        var p = new Vector2(cameraReferences.editxzRoot.transform.position.x, cameraReferences.editxzRoot.transform.position.z);
        float r = CAMERA_CONSTRAINT_RADIUS_XZ;

        if (p.magnitude > r)
            p = p.normalized * r;
        cameraReferences.editxzRoot.transform.position = new Vector3(p.x, cameraReferences.editxzRoot.transform.position.y, p.y);
    }

    internal void Initialize()
    {
        SetMode(Mode.Disabled);

        inputReferences.joystickCameraEdit.OnSet.AddListener(OnRightJoystickMove);
        inputReferences.joystickCameraPlay.OnSet.AddListener(OnRightJoystickMove);
        inputReferences.joystickMove.OnSet.AddListener(OnLeftJoystickMove);
    }

    void RefreshActiveCamera()
    {
        for(int i = 0; i < cameraNavigator.childCount; i++)
        {
            cameraNavigator.GetChild(i).gameObject.SetActive(i== ((int)(CurrentCamera) - 1));
        }

        cameraReferences.fpsRoot.SetActive(CurrentCamera == CameraType.FPS);
        cameraReferences.thirdpersonRoot.SetActive(CurrentCamera == CameraType.ThirdPerson);

        cameraReferences.focus.vcam.gameObject.SetActive(CurrentCamera == CameraType.Focus);

        UpdateRectInput();
        RefreshTouchControls();
    }
    void UpdateRectInput()
    {
        var on = true;
        // switch(CurrentCamera)
        // {
        //     case CameraType.EditorDragMove:
        //         on = false;
        //         break;
        // }
        // if (editInputOverride)
        //     on = true;

        inputHandler.gameObject.SetActive(on);
    }

    internal void SetMode(Mode mode)
    {
        this.mode = mode;
        RefreshActiveCamera();
        OnEditorCameraChanged?.Invoke(CurrentCamera);
    }
    public void SetEditorCameraOverride(CameraType type)
    {
        if (mode == Mode.Disabled)
            return;
        editCameraOverride = type;
        RefreshActiveCamera();
        OnEditorCameraChanged?.Invoke(CurrentCamera);
    }
    internal void CycleCameraOverride()
    {
        switch(editCameraOverride)
        {
            case CameraAndInputManager.CameraType.None:
            //     SetEditorCameraOverride(CameraAndInputManager.CameraType.FPS);
            //     break;
            // case CameraAndInputManager.CameraType.FPS:
                SetEditorCameraOverride(CameraAndInputManager.CameraType.Floating);
                break;
            case CameraAndInputManager.CameraType.Floating:
                // SetEditorCameraOverride(CameraAndInputManager.CameraType.ThirdPerson);
                // break;
            // case CameraAndInputManager.CameraType.ThirdPerson:
                SetEditorCameraOverride(CameraAndInputManager.CameraType.FPS);
                break;
            case CameraAndInputManager.CameraType.FPS
            :
                SetEditorCameraOverride(CameraAndInputManager.CameraType.None);
                break;
        }
    }
    internal void ShowTouchControls(bool on)
    {
        guiReferences.controlsContainer.SetActive(on);
    }

    internal void RefreshTouchControls()
    {
        if (Application.isMobilePlatform)
            ShowTouchControls(mode == Mode.Player || (mode == Mode.EditXZ && CurrentCamera != CameraType.EditorDragMove));
        else
            ShowTouchControls(false);

        var playMode = WorldStudioMain.instance.PlayMode;
        guiReferences.controlsEdit.SetActive(playMode == WorldStudioMain.RuntimeMode.Edit);
        guiReferences.controlsPlay.SetActive(playMode == WorldStudioMain.RuntimeMode.Play);
    }

    internal void RequestEditCameraDistanceAndPitch(float distance = -1, float pitch = -1)
    {
        if (distance >= 0 && inputReferences.editxz.distance.Distance > distance)
            return;
            
        if (distance >= 0)
            inputReferences.editxz.distance.Distance = distance;
        if (pitch >= 0)
            inputReferences.editxz.yaw.SetPitch(pitch);
    }
    internal void RequestEditCameraPosition(Vector3 position)
    {
        inputReferences.editxz.drag.transform.position = position;
    }


    void OnPlayModeChanged(WorldStudioMain.RuntimeMode mode)
    {
        switch(mode)
        {
            case WorldStudioMain.RuntimeMode.Edit:
                editCameraOverride = CameraType.None;
                SetMode(Mode.EditXZ);
                CenterEditCameraToPlayer();
                break;
            case WorldStudioMain.RuntimeMode.Play:
                SetMode(Mode.Player);
                break;
        }

        RefreshTouchControls();
    }

    internal void OnRightJoystickMove(Vector2 delta)
    {
        switch(CurrentCamera)
        {
            case CameraType.ThirdPerson:
                Player.Instance.Turn(delta);
            break;
            case CameraType.FPS:
                inputReferences.fps.input.Set(new Vector2(delta.x, delta.y));
                Player.Instance.Turn(delta);
            break;
            case CameraType.EditorDragMove:

            break;
            case CameraType.Topdown:
            inputReferences.topdown.move.SetManualZ(delta);
            break;
            case CameraType.Floating:
            inputReferences.floating.input.Set(delta);
            break;
        }
    }
    internal void OnLeftJoystickMove(Vector2 delta)
    {
        switch(CurrentCamera)
        {
            case CameraType.ThirdPerson:
                Player.Instance.Move(delta);
            break;
            case CameraType.FPS:
                Player.Instance.Move(delta);
            break;
            case CameraType.EditorDragMove:

            break;
            case CameraType.Topdown:
            inputReferences.topdown.move.SetManualXY(delta);
            break;
            case CameraType.Floating:
            inputReferences.floating.move.SetManualXZ(delta);
            break;
        }
    }

    internal void SetDrawingEditCamera(bool bOn, Transform focus = null, float distanceMultiplier = 1)
    {
        var cam = cameraReferences.dialog.vcam;
        cam.gameObject.SetActive(bOn);
        if (bOn && focus != null)
        {
            cam.Follow = cam.LookAt = focus;
            var l = cam.m_Lens;
            // var viewportHeight = DoodleStudio.DoodleStudioMain.instance.viewManager.GetView<DoodleStudio.DrawView>().GetViewportHeight();
            // Debug.Log(viewportHeight);
            // if (Screen.width < Screen.height)
            //     viewportHeight = 1 / viewportHeight;
            float quadAspect = focus.lossyScale.x / focus.lossyScale.y;
            float frustumHeight = 1;
            if (quadAspect >= camera.aspect)
            {
                frustumHeight = focus.lossyScale.x / camera.aspect;
            } else {
                frustumHeight = focus.lossyScale.y;
            }
            // Add a margin
            if (quadAspect > 1)
                frustumHeight *= 1.45f; // wide
            else
                frustumHeight *= 1.35f;

            var distance = frustumHeight * 0.5f / Mathf.Tan(l.FieldOfView * 0.5f * Mathf.Deg2Rad) * distanceMultiplier;
            SetStickerCameraDistance(distance);
        }
    }
    void SetStickerCameraDistance(float distance)
    {
        var cam = cameraReferences.dialog.vcam;
        float offset = distance;
        var transposer = cam.GetCinemachineComponent<Cinemachine.CinemachineTransposer>();
        transposer.m_FollowOffset = Vector3.forward * -offset;
        var l = cam.m_Lens;
        l.NearClipPlane = offset - 0.25f;
        cam.m_Lens = l;
    }

    internal void SetFocusCamera(bool bOn, Transform focus = null, float distanceMultiplier = 1, float screenX = 0.5f, float screenY = 0.4f)
    {
        var cam = cameraReferences.focus.vcam;
        cam.gameObject.SetActive(bOn);

        if (!focus || !bOn)
            return;

        cam.Follow = cam.LookAt = focus;
        var l = cam.m_Lens;
        float quadAspect = focus.lossyScale.x / focus.lossyScale.y;
        float frustumHeight = 1;
        if (quadAspect >= camera.aspect)
            frustumHeight = focus.lossyScale.x / camera.aspect;
        else
            frustumHeight = focus.lossyScale.y;

        // Add a margin
        if (quadAspect > 1)
            frustumHeight *= 1.45f; // wide
        else
            frustumHeight *= 1.35f;

        var distance = frustumHeight * 0.5f / Mathf.Tan(l.FieldOfView * 0.5f * Mathf.Deg2Rad) * distanceMultiplier;

        // distance apply
        var transposer = cam.GetCinemachineComponent<Cinemachine.CinemachineTransposer>();
        transposer.m_FollowOffset = Vector3.forward * -distance + Vector3.up * 1f;
        var composer = cam.GetCinemachineComponent<Cinemachine.CinemachineComposer>();
        composer.m_ScreenX = screenX;
        composer.m_ScreenY = screenY;
        // transposer.m_CameraDistance = distance;

    }

    CameraType GetCameraTypeFromRoom(Room.RoomDescriptor.CameraType roomType)
    {
        switch(roomType)
        {
            case Room.RoomDescriptor.CameraType.FPS: return CameraType.FPS;
            case Room.RoomDescriptor.CameraType.ThirdPerson: return CameraType.ThirdPerson;
            case Room.RoomDescriptor.CameraType.Floating: return CameraType.Floating;
            case Room.RoomDescriptor.CameraType.Isometric: return CameraType.Isometric;
            case Room.RoomDescriptor.CameraType.Topdown: return CameraType.Topdown;
        }
        return CameraType.None;
    }

    internal void CenterEditCameraToPlayer()
    {
        inputReferences.editxz.drag.transform.position = Player.Instance.GetWalkerPosition();
        if (WorldStudioMain.IS_WORKSHOP)
        {
            inputReferences.editxz.drag.transform.position += Vector3.right * 2.1f; // to account for the sidebar
            inputReferences.editxz.drag.transform.position += Vector3.forward * -.8f;
        }

        var mid = Mathf.Lerp(
            inputReferences.editxz.distance.ClampMin,
            inputReferences.editxz.distance.ClampMax,
            0.15f
        );
        inputReferences.editxz.distance.Distance = mid;
    }

    internal void CenterEditCameraToObject(Transform t)
    {
        inputReferences.editxz.drag.transform.position = t.position;
    }

    internal void MoveEditCamera(float x, float z)
    {
        if (WorldStudioMain.IS_WORKSHOP)
            return;
            
        var d = inputReferences.editxz.distance;
        var d01 = (d.Distance - d.ClampMin) / (d.ClampMax - d.ClampMin);
        var s = Time.deltaTime * Mathf.Lerp(7, 31, d01);
        inputReferences.editxz.drag.transform.Translate(new Vector3(x * s, 0, z * s), Space.Self);
    }
    internal void RotateEditCamera(int direction, bool constant = false)
    {
        float newRot = inputReferences.editxz.yaw.Yaw + direction * -45 * (constant ? 5 * Time.deltaTime : 1);
        inputReferences.editxz.yaw.SetYaw(newRot);
    }
    internal void ZoomEditCamera(int direction, bool constant = false)
    {
        inputReferences.editxz.distance.Distance += direction * -3 * (constant ? 24f * Time.deltaTime : 1);
    }
}
}