using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DoodleStudioWorld
{
[System.Serializable]
public class UIElement
{
    internal GameObject root;

    public UIElement(GameObject root = null)
    {
        this.root = root;
    }

    internal virtual void UpdateVisuals() { }

}
}
