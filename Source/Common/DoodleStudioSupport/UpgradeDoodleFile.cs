using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Animations;
using DoodleStudio95;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld
{
public class UpgradeDoodleFile : MonoBehaviour
{
    
    public DoodleAnimationFile[] files;
    public List<AnimationFactory.RuntimeAsset> drawables;
    void Start()
    {
        drawables = new List<AnimationFactory.RuntimeAsset>();
        foreach(var f in files)
        {
            drawables.Add(AnimationFactory.RuntimeAsset.LoadFromDoodleFile(f));
        }

        foreach(var f in drawables)
        {
            f.SaveToFile();
        }
    }


}
}