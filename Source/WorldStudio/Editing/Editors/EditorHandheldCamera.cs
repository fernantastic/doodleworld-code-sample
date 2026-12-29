using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Animations;
using DoodleStudioWorld.DoodleStudio;
using Pix;

namespace DoodleStudioWorld.WorldStudio
{
public class EditorHandheldCamera : EditorBase
{
    new public Pix.CameraBase camera;
    
    void Start()
    {
        camera.saveFormat = CameraBase.SaveFormat.PNG;
    }

    override internal void Show()
    {
        
    }
    override internal void Hide()
    {
        
    }

    void Update()
    {
        var src = camera.transform.parent.GetComponent<ParentConstraint>().GetSource(0).sourceTransform;
        camera.transform.parent.position = src.position;
        camera.transform.parent.rotation = src.rotation;
    }

    internal void Capture(System.Action<bool, string> onComplete = null)
    {
        var guid = System.Guid.NewGuid().ToString();
        var path = System.IO.Path.Combine(FileIO.EnsureDirectory(FileIO.PATH_TEMP), guid + ".png");
        WorldStudioMain.instance.StartCoroutine(camera.TakePic(
            targetPath: path,
            waitForAnimation: true,
            onComplete: (success, info) => {

            var anim = new DoodleStudio.Animation(info.width, info.height, 1);
            var s = anim.settings;
            s.placement.placeMode = Placement.PlaceMode.Sticker;
            s.placement.size = Placement.Size.Dog;
            anim.settings = s;
            s.AddTag("Doodlecam");

            var rt = AnimationFactory.RuntimeAsset.GetEmpty(anim);
            if (rt.TryGetEditableFrame(0, out var frame))
                frame.Restore(info.pixels);
            rt.SaveToFile(
                onComplete: (success) => {
                    onComplete?.Invoke(true, anim.GUID);
                }
            );
        }));
        
    }

    internal void SetZoom(float value)
    {
        camera.SetZoom(value);
    }

}
}