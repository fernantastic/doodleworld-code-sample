using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DoodleStudioWorld
{
[System.Serializable]
public class UISwitch : UIElement
{
    internal Button button;

    internal GameObject circleOff;
    internal GameObject circleOn;

    internal Button Button { get { return button; } }

    internal System.Action<bool> onToggled;

    bool on;

    public UISwitch(GameObject root = null, System.Action<bool> onToggled = null)
    {
        this.root = root;

        button = root.gameObject.GetComponentInChildren<Button>(true);

        System.Action OnClick = () => {
            SetOn(!on);
            onToggled?.Invoke(on);
        };
        button.onClick.AddListener(() => OnClick());
        if (onToggled != null)
            this.onToggled += onToggled;

        circleOff = root.transform.GetChild(1).transform.GetChild(1).gameObject;
        circleOn = root.transform.GetChild(1).transform.GetChild(2).gameObject;

        SetOn(on);
    }

    internal virtual void OnClick() { }

    internal void SetOn(bool bOn)
    {
        on = bOn;
        circleOff.SetActive(!bOn);
        circleOn.SetActive(bOn);
    }


}
}
