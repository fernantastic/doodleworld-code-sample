using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Lean.Transition;

namespace DoodleStudioWorld.WorldStudio
{
using RuntimeMode = WorldStudioMain.RuntimeMode;
[System.Serializable]
public class MainView : View
{
    bool isListOpen;
    internal bool IsAnimationListOpen { get { return isListOpen; }}

    override internal void AssignListeners()
    {
        var r = references.main;

        var burger = new UIButton( 
            root: r.burgerButton,
            tooltipLabel: "Menu",
            onClicked: () => {
                if (manager.GetView<ToolCameraView>().open)
                    manager.CloseView<ToolCameraView>();
                manager.OpenView<BurgerPopupView>();
                // manager.GetView<EditView>().SetAddState(EditView.AddCycleState.Idle);
            }
        );

        var cam = new UIButton( 
            root: r.camButton,
            onClicked: () => {
                if (manager.GetView<ToolCameraView>().open)
                    return;
                WorldStudioMain.instance.cameraAndInput.CycleCameraOverride();
                Tooltip.Show(
                    $"{Tooltip.EnumLabel(WorldStudioMain.instance.cameraAndInput.CurrentCamera, WorldStudioMain.instance.cameraAndInput.CameraTypeLabels)} camera" 
                );
            }
        );
        var roomSettings = new UIButton( 
            root: r.roomSettingsButton,
            tooltipLabel: "Room Settings",
            onClicked: () => {
                manager.OpenView<RoomSettingsView>();
            }
        );

        var center = new UIButton(root: r.centerCameraToPlayerButton, WorldStudioMain.instance.cameraAndInput.CenterEditCameraToPlayer,
            tooltipLabel: "Center Camera"
        );
        CameraAndInputManager.OnEditorCameraChanged += (cam) => {
            center.Button.interactable = cam == CameraAndInputManager.CameraType.EditorDragMove;
        };

        var capture = new UIButton(
            root: r.captureButton,
            onClicked: () => {
                manager.GetView<EditView>().Close();
                if (!manager.GetView<ToolCameraView>().open)
                    manager.OpenView<ToolCameraView>();
            }
        );

        var rew = new UIButton(root: r.rewind, RoomLoader.Instance.RewindRoom,
            tooltipLabel: "Restart Level"
        );
        RoomLoader.OnPlayheadReset += () => {
            // TODO: I thought disabling rewind after the first time would be more clear
            // but then you move the player in edit mode and you can't reset position
            // If there is a 'reset player position' button in edit mode, then this can go back
            // rew.Button.interactable = false;
        };

        var play = new UIButton(root: r.play, () => WorldStudioMain.instance.SetPlayMode(RuntimeMode.Play),
            tooltipLabel: "Play"
         );
        var stop = new UIButton(root: r.stop, () => WorldStudioMain.instance.SetPlayMode(RuntimeMode.Edit),
            tooltipLabel: "Edit"
         );

        WorldStudioMain.OnPlayModeChanged += (mode) => {
            play.root.SetActive(mode == RuntimeMode.Edit);
            stop.root.SetActive(mode == RuntimeMode.Play);
            r.playModeGUI.SetActive(mode == RuntimeMode.Play);
            r.editModeGUI.SetActive(mode == RuntimeMode.Edit);
            r.allGUI.GetComponent<CanvasGroup>().alpha = mode == RuntimeMode.Play ? 0.75f : 1;

            r.playControls.SetActive(mode == RuntimeMode.Play);
            r.playControlsPC.SetActive(!Application.isMobilePlatform);
            r.playControlsMobile.SetActive(Application.isMobilePlatform);
            // rew.Button.interactable = mode == RuntimeMode.Edit && !RoomLoader.Instance.IsPlayheadAtStart;
        };

        var interact = new UIButton(root: r.interact,
            () => {
                Player.Instance.Interact();
            }
        );
        Player.OnInteractableCandidateChanged += (show, candidate) => {
            interact.root.SetActive(show);
            if (candidate == null)
                return;
            if (candidate.behavior == Player.InteractableBehavior.Portal)
                interact.buttonFace.sprite = r.interactPortal;
            else if (candidate.behavior == Player.InteractableBehavior.Vehicle)
                interact.buttonFace.sprite = r.interactVehicle;
            else
                interact.buttonFace.sprite = r.interactObject;
        };
        Room.OnLoaded += (room) => {
            interact.root.SetActive(false);
        };

        // List
        // r.palette.listDragger.onClick.AddListener(() => ReplaceSelectionRequest());
        // r.palette.listDraggerClose.onClick.AddListener(() => HideAnimationPalette());
        var palette = references.edit.palette;
        palette.listClose.onClick.AddListener(() => HideAnimationPalette());

        var filterPaint = new UISwitch(root: palette.filterPaint,
            (on) => {
                if (!palette.list.gameObject.activeInHierarchy)
                    return;
                if (on)
                    palette.list.SetFilterPlaceableTexture();
                else
                    palette.list.SetFilterAll();
                
                WorldStudio.Tooltip.Show(
                    on ? "Filter On" : "Filter Off"
                );
            }
        );

        r.cameraEditorContainer.SetActive(true);

        System.Action<bool> ZoomIn = (constant) => {
            WorldStudioMain.instance.cameraAndInput.ZoomEditCamera(1, constant);
        };
        System.Action<bool> ZoomOut = (constant) => {
            WorldStudioMain.instance.cameraAndInput.ZoomEditCamera(-1, constant);
        };
        System.Action<bool> RotateLeft = (constant) => {
            WorldStudioMain.instance.cameraAndInput.RotateEditCamera(1, constant);
        };
        System.Action<bool> RotateRight = (constant) => {
            WorldStudioMain.instance.cameraAndInput.RotateEditCamera(-1, constant);
        };
        var camRotLeft = new UIButton(root: r.cameraRotateLeft,
            tooltipLabel: "Rotate Camera",
            computeHeld: true,
            onClicked: () => RotateLeft(false)
        );
        var camRotRight = new UIButton(root: r.cameraRotateRight,
            tooltipLabel: "Rotate Camera",
            computeHeld: true,
            onClicked: () => RotateRight(false)
        );
        var butZoomIn = new UIButton(root: r.cameraZoomIn,
            tooltipLabel: "Zoom In",
            computeHeld: true,
            onClicked: () => ZoomIn(false)
        );
        var butZoomOut = new UIButton(root: r.cameraZoomOut,
            tooltipLabel: "Zoom Out",
            computeHeld: true,
            onClicked: () => ZoomOut(false)
        );
        WorldStudioMain.OnUpdate += () => {
            if (!open)
                return;
            
            if (butZoomIn.Held && butZoomIn.TimeSincePressed > 0.7f)
                ZoomIn(true);
            if (butZoomOut.Held && butZoomOut.TimeSincePressed > 0.7f)
                ZoomOut(true);
            // if (camRotLeft.Held && camRotLeft.TimeSincePressed > 0.7f)
            //     RotateLeft(true);
            // if (camRotRight.Held && camRotRight.TimeSincePressed > 0.7f)
            //     RotateRight(true);
        };


        r.transition.SetActive(false);
        r.playModeGUI.SetActive(false);
        r.editModeGUI.SetActive(false);
        r.tooltipTool.SetActive(false);

    }

    override internal void OnOpen()
    {
        var r = references.main;
        r.camera.enabled = true;
        r.environment.SetActive(true);
        r.playModeGUI.SetActive(WorldStudioMain.instance.PlayMode == RuntimeMode.Play);
        r.editModeGUI.SetActive(WorldStudioMain.instance.PlayMode == RuntimeMode.Edit);

        HideAnimationPalette();
    }

    override internal void OnClose()
    {
        var r = references.main;
        r.camera.enabled = false;
        r.environment.SetActive(false);
        r.playModeGUI.SetActive(false);
        r.editModeGUI.SetActive(false);

        HideAnimationPalette();
    }

    internal bool GUIVisible { get { return references.main.allGUI.GetComponent<Canvas>().enabled; } }
    internal void SetGUIVisibility(bool bOn)
    {
        var g = references.main.allGUI.GetComponent<Canvas>();
        g.enabled = bOn;
        g.GetComponent<GraphicRaycaster>().enabled = bOn;
    }

    Coroutine _lastTransition;
    internal void ShowTooltip(string text, bool withFade = true, float durationMultiplier = 1)
    {
        var r = references.main;
        r.tooltipToolText.text = text;

        var size = r.tooltipToolText.GetPreferredValues();
        var rt = r.tooltipTool.GetComponent<RectTransform>();
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
        rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);

        if (_lastTransition != null)
            WorldStudioMain.instance.StopCoroutine(_lastTransition);
        
        if (withFade)
        {
            _lastTransition = WorldStudioMain.instance.StartCoroutine(FadeTooltip(durationMultiplier));
        } else {
            r.tooltipTool.SetActive(true);
            var cg = r.tooltipTool.GetComponent<CanvasGroup>();
            cg.alpha = 1;
        }
    }

    internal void HideTooltip()
    {
        if (_lastTransition != null)
            return;
        var r = references.main;
        r.tooltipTool.SetActive(false);
    }

    IEnumerator FadeTooltip(float durationMultiplier)
    {
        var r = references.main;
        var cg = r.tooltipTool.GetComponent<CanvasGroup>();

        r.tooltipTool.SetActive(true);
        cg.alpha = 1;

        yield return new WaitForSeconds(1.5f * durationMultiplier);

        float t = .15f;
        while(t > 0)
        {
            t -= Time.deltaTime;
            cg.alpha = t / .15f;
            yield return null;
        }
        r.tooltipTool.SetActive(false);

        _lastTransition = null;
    }


    internal void RequestAnimation(System.Action<string> onSelected, bool hideOnSelect = true, string selectedGUID = null, System.Action onClosed = null)
    {
        ShowAnimationPalette( cb: (guid) => {
            onSelected?.Invoke(guid);
            if (hideOnSelect)
                HideAnimationPalette();
        }, selectedGUID: selectedGUID, onClosed: onClosed);
    }
    internal void RequestAnimationWithFocus(Transform focus, System.Action<string> onSelected, bool hideOnSelect = false, string selectedGUID = null, System.Action onClosed = null)
    {
        CameraAndInputManager.Instance.SetFocusCamera(bOn: true, focus: focus, distanceMultiplier: 2.0f, screenX: .3f );
        RequestAnimation(
            onSelected: onSelected,
            hideOnSelect: hideOnSelect,
            selectedGUID: selectedGUID,
            onClosed: () => {
                onClosed?.Invoke();
                CameraAndInputManager.Instance.CenterEditCameraToObject(focus);
                CameraAndInputManager.Instance.SetFocusCamera(bOn: false);  
            }
        );
    }
    void ShowAnimationPalette( System.Action<string> cb, bool animate = true, string selectedGUID = null, System.Action onClosed = null )
    {
        var r = references.edit.palette;

        var rt = r.listContainer.GetComponent<RectTransform>();
        // var y = 1197;
        // if (animate)
        //     rt.anchoredPositionTransition_y(y, 0.2f, LeanEase.CircOut);
        // else
        //     rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y);
        
        r.list.OnShow();

        if(!string.IsNullOrEmpty(selectedGUID))
            r.list.Select(selectedGUID);

        r.list.OnAnimationSelected += cb;
        r.list.OnClosed += onClosed;

        r.container.SetActive(true);
        r.listClose.gameObject.SetActive(true);
        r.listDragger.gameObject.SetActive(false);
        r.listDraggerClose.gameObject.SetActive(true);
        isListOpen = true;
    }
    internal void HideAnimationPalette( bool animate = true )
    {
        var r = references.edit.palette;

        var rt = r.listContainer.GetComponent<RectTransform>();
        // var y = 46;
        // if (animate)
        //     rt.anchoredPositionTransition_y(y, 0.2f, LeanEase.CircOut);
        // else
        //     rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, y);

        r.container.SetActive(false);
        r.listClose.gameObject.SetActive(false);
        r.listDragger.gameObject.SetActive(true);
        r.listDraggerClose.gameObject.SetActive(false);
        isListOpen = false;

        r.list.OnHide();

        r.list.OnAnimationSelected = null;
        r.list.OnClosed = null;
    }
}
}