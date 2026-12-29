using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DoodleStudioWorld
{
// A GUI element that either turns on or off

[System.Serializable]
public class UIToggle : UIListButton
{
    public UnityAction<bool> OnToggled;

    public UIToggle(GameObject root, UnityAction onAssign = null, UnityAction<bool> onToggled = null, string tooltipLabel = "") : base(root, 2, tooltipLabel: tooltipLabel)
    {
        OnCycled += (index) => {
            OnToggled?.Invoke(On);
        };
        if (onToggled != null)
            this.OnToggled += onToggled;
    }

    new internal virtual void SetOn(bool bOn)
    {
        SetToIndex(bOn ? 1 : 0);
    }
    
}
}
