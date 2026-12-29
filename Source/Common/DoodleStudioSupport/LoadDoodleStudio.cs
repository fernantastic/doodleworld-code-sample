using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DoodleStudioWorld.DoodleStudio;
using System.Linq;

namespace DoodleStudioWorld
{
public class LoadDoodleStudio : MonoBehaviour
{
    void OnEnable()
    {
        var name = "Doodle Studio 95";
        for(int i = 0; i < SceneManager.sceneCount; i++)
        {
             if (SceneManager.GetSceneAt(i).name == "Doodle Studio 95")
                return;
        }
        SceneManager.LoadScene(name, LoadSceneMode.Additive);

        // // TODO: improve
        // var noinclude = SceneManager.GetSceneByName(name).GetRootGameObjects().Where((go, b) => go.name.ToLower().Contains("no include")).FirstOrDefault();
        // // Debug.Assert(Main.instance.transform.parent.GetChild(2).name.ToLower().Contains("no include"));
        // Destroy(noinclude);


    }
    IEnumerator Start()
    {
        yield return null;
        
        DoodleStudioMain.instance.SetCanvasVisible(false);
    }
}
}