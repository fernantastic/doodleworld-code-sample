using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class ToolCameraView : View
{
    CameraAndInputManager.CameraType _currentCamType;

    bool captured;

    override internal void AssignListeners()
    {
        var r = references.toolCamera;

        var capture = new UIButton(r.captureButton,
            () => {
                r.editor.Capture((success, animGUID) => 
                {
                    captured = true;
                    // if (success)
                    // {
                    //     manager.OpenView<EditView>();
                    //     manager.GetView<EditView>().OpenEditorForAnimation(animGUID);
                    // }
                    Tooltip.Show("Captured a picture");
                });

            }
        );

        var cancel = new UIButton(r.closeButton,
            () => {
                Close();
                if (captured)
                    manager.GetView<EditView>().OpenAddView<AddStickerView>();
            }
        );

        // slider
        var zoomSlider = r.sliderZoom.GetComponent<Slider>();
        zoomSlider.onValueChanged.AddListener((float value) => {
            r.editor.SetZoom(value);
        });
        r.editor.SetZoom(zoomSlider.value);

        // fps view
        new UIButton(r.view,
            () => {
                var t = WorldStudioMain.instance.cameraAndInput.CurrentCamera;
                if (_currentCamType == CameraAndInputManager.CameraType.FPS)
                    _currentCamType = CameraAndInputManager.CameraType.Floating;
                else
                    _currentCamType = CameraAndInputManager.CameraType.FPS;
                WorldStudioMain.instance.cameraAndInput.SetEditorCameraOverride(_currentCamType);
                Tooltip.Show(
                    $"{Tooltip.EnumLabel(WorldStudioMain.instance.cameraAndInput.CurrentCamera, WorldStudioMain.instance.cameraAndInput.CameraTypeLabels)} camera" 
                );
            }
        );

    }
    override internal void OnOpen()
    {
        var r = references.toolCamera;
        r.container.SetActive(true);
        r.editor.gameObject.SetActive(true);
        r.editor.Show();

        WorldStudioMain.instance.cameraAndInput.SetEditorCameraOverride(CameraAndInputManager.CameraType.FPS);

        references.main.postFXDof.SetActive(false);

        captured = false;
    }

    override internal void OnClose()
    {
        var r = references.toolCamera;
        r.container.SetActive(false);
        r.editor.Hide();
        r.editor.gameObject.SetActive(false);

        references.main.postFXDof.SetActive(true);

        WorldStudioMain.instance.cameraAndInput.SetEditorCameraOverride(CameraAndInputManager.CameraType.None);
    }
}
}