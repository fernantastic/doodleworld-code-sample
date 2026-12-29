using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DoodleStudioWorld
{
// A GUI element cycles through a list of options (length=n)
[System.Serializable]
public class UIListButton : UIButton
{
    public UnityAction<int> OnCycled;

    int totalOptions = 0;
    int optionIndex;
    Sprite[] icons;

    internal bool alwaysOn = false;

    internal bool On { get { return alwaysOn || optionIndex > 0; } }

    bool HasValidIcon(int index) { return icons != null && icons.Length > index && icons[index]; }

    public UIListButton(GameObject root, int options, Sprite[] icons = null, UnityAction<int> onCycled = null, string tooltipLabel = "") : base(root, tooltipLabel: tooltipLabel)
    {
        this.totalOptions = options;
        this.icons = icons;
        
        if (onCycled != null)
            this.OnCycled += onCycled;

        optionIndex = 0;
    }
    
    override internal void OnClick()
    {
        optionIndex = (optionIndex + 1) % totalOptions;
        
        OnCycled?.Invoke(optionIndex);

        UpdateVisuals();
    }

    internal void SetToIndex(int index)
    {
        optionIndex = index;
        UpdateVisuals();
    }

    override internal void UpdateVisuals()
    {
        buttonBackground.color = On ? Colors.BUTTON_HIGHLIGHT.color : Colors.BUTTON_IDLE.color;
        if (HasValidIcon(optionIndex))
            buttonFace.sprite = icons[optionIndex];
    }
}
}
