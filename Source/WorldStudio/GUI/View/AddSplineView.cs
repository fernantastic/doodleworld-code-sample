using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
using PlaceType = SplineFactory.SplineSettings.PlaceType;
using SurfaceMode = SplineFactory.SplineSettings.SurfaceMode;
[System.Serializable]
public class AddSplineView : View
{
    System.Action<PlaceType> setPlaceTypeOp = (placeType) => {};
    System.Action<SurfaceMode> setSurfaceModeOp = (surfaceMode) => {};

    override internal void AssignListeners()
    {
        var r = references.addSpline;

        var placeSwitch = new UISwitch( root: r.splineSwitch,
            onToggled: (on) => {
                setPlaceTypeOp?.Invoke(on ? PlaceType.Scatter : PlaceType.Spline);
                Tooltip.Show("Draw style: " + (on ? "Scatter" : "Line"));
            }
        );
        var surfSwitch = new UISwitch( root: r.surfaceSwitch,
            onToggled: (on) => {
                setSurfaceModeOp?.Invoke(on ? SurfaceMode.Standing : SurfaceMode.OnSurface);
                Tooltip.Show("Surface mode: " + (on ? "Standing" : "Sticker"));
            }
        ); 

        setPlaceTypeOp += (type) => {
            r.editor.PlaceType = type;
            placeSwitch.SetOn(type == PlaceType.Scatter);
            // r.surfaceSwitch.GetComponent<CanvasGroup>().interactable = type != PlaceType.Spline;
            // r.surfaceSwitch.GetComponent<CanvasGroup>().alpha = type != PlaceType.Spline? 1 : 0.5f;
        };
       
        setSurfaceModeOp += (mode) => {
            r.editor.SurfaceMode = mode;
            surfSwitch.SetOn(mode == SurfaceMode.Standing);
        };
        
        r.editor.PlaceType = SplineFactory.SplineSettings.PlaceType.Scatter;
        r.editor.SurfaceMode = SplineFactory.SplineSettings.SurfaceMode.Standing;
    }

    override internal void OnOpen()
    {
        var r = references.addSpline;
        r.container.SetActive(true);
        r.editor.gameObject.SetActive(true);
        r.editor.Show();

        r.tools.SetActive(true);

        setSurfaceModeOp?.Invoke(r.editor.SurfaceMode);
        setPlaceTypeOp?.Invoke(r.editor.PlaceType);
    }

    // IEnumerator SplineOpenHack(string animGUID = null)
    // {
    //     var r = references.addSpline;

    //     if(!string.IsNullOrEmpty(animGUID))
    //         r.editor.animationsList.Select(animGUID);
        
    //     System.Action filterOp = () => {
    //         // use lastTool
    //         switch(lastTool)
    //         {
    //             case Tool.Lines:
    //             r.editor.animationsList.SetFilterPlaceable(
    //                 Placement.PlaceMode.Fence,
    //                 Placement.PlaceMode.Road
    //             );
    //             break;
    //             case Tool.Splats:
    //             r.editor.animationsList.SetFilterPlaceable(
    //                 Placement.PlaceMode.Sticker
    //             );
    //             break;
    //             case Tool.Standing:
    //             r.editor.animationsList.SetFilterPlaceable(
    //                 Placement.PlaceMode.StandingSingle,
    //                 Placement.PlaceMode.Area
    //             );
    //             break;
    //         }
    //     };

    //     filterOp.Invoke();

    //     yield return null;

    //     filterOp.Invoke();

        
    // }

    override internal void OnClose()
    {
        var r = references.addSpline;

        r.container.SetActive(false);
        r.editor.Hide();
        r.editor.gameObject.SetActive(false);
        
        r.tools.SetActive(false);
    }
}
}