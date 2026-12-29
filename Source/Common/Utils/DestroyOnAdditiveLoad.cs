using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DoodleStudioWorld
{
public class DestroyOnAdditiveLoad : MonoBehaviour
{
    void OnEnable()
    {
        // TODO: actually check if this gameobject is not in the active scene?
        if (SceneManager.sceneCount > 1)
            Destroy(gameObject);
    }
}
}