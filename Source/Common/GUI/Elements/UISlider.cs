using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace DoodleStudioWorld
{
[System.Serializable]
public class UISlider : UIElement
{
    internal Slider slider;

    // IMGUI
    // internal Image buttonBackground;
    // internal Image buttonFace;
    internal TextMeshProUGUI text;

    internal Slider Slider { get { return slider; } }
    internal TextMeshProUGUI Text { get { return text; } }

    public UISlider(GameObject root = null, UnityAction<float> onChanged = null, string label = "", string tooltipLabel = "")
    {
        this.root = root;

        slider = root.gameObject.GetComponentInChildren<Slider>();
        slider.onValueChanged.AddListener(OnValueChanged);
        if (onChanged != null)
            slider.onValueChanged.AddListener(onChanged);
        
        if (!string.IsNullOrEmpty(tooltipLabel))
        {
            slider.onValueChanged.AddListener((value) => WorldStudio.Tooltip.Show(tooltipLabel));
        }

        // buttonBackground = root.transform.GetChild(0).GetComponent<Image>();
        text = root.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        if (!string.IsNullOrEmpty(label))
            text.text = label;
    }

    internal virtual void OnValueChanged(float value) { }

    override internal void UpdateVisuals()
    {
        // buttonBackground.color = Colors.BUTTON_IDLE.color;
    }
    
    internal void SetValue(float value)
    {
        // buttonBackground.color = bOn ? Colors.BUTTON_HIGHLIGHT.color : Colors.BUTTON_IDLE.color;
        slider.value = value;
    }


}
}
