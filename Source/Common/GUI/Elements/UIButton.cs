using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DoodleStudioWorld
{
[System.Serializable]
public class UIButton : UIElement
{
    internal Button button;

    // IMGUI
    internal Image buttonBackground;
    internal Image buttonFace;

    internal Button Button { get { return button; } }

    bool held;
    public bool Held { get { return held; } }
    float _pressTime;
    public float TimeSincePressed { get { return Time.time - _pressTime; } }

    public UIButton(GameObject root = null, UnityAction onClicked = null, string tooltipLabel = "", bool computeHeld = false)
    {
        this.root = root;

        button = root.gameObject.GetComponentInChildren<Button>();
        button.onClick.AddListener(OnClick);
        if (onClicked != null && !computeHeld)
            button.onClick.AddListener(onClicked);
        
        var t = button.gameObject.AddComponent<EventTrigger>();
        if (!string.IsNullOrEmpty(tooltipLabel))
        {
            // button.onClick.AddListener(() => WorldStudio.Tooltip.Show(tooltipLabel));

            var entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerEnter;
            entry.callback.AddListener((data) => { WorldStudio.Tooltip.Show(tooltipLabel, withFade: false, durationMultiplier: .25f); });
            t.triggers.Add(entry);

            // entry = new EventTrigger.Entry();
            // entry.eventID = EventTriggerType.PointerDown;
            // entry.callback.AddListener((data) => { WorldStudio.Tooltip.Show(tooltipLabel); });
            // t.triggers.Add(entry);

            entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerExit;
            entry.callback.AddListener((data) => { WorldStudio.Tooltip.Hide(); });
            t.triggers.Add(entry);
            entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerUp;
            entry.callback.AddListener((data) => { WorldStudio.Tooltip.Hide(); });
            t.triggers.Add(entry);
        }
        if (computeHeld) {
            var entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerDown;
            entry.callback.AddListener((data) => { held = true; _pressTime = Time.time; onClicked?.Invoke(); });
            t.triggers.Add(entry);
            entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerUp;
            entry.callback.AddListener((data) => { held = false; });
            t.triggers.Add(entry);
            entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.Cancel;
            entry.callback.AddListener((data) => { held = false; });
            t.triggers.Add(entry);
        }

        buttonBackground = root.transform.GetChild(0).GetComponent<Image>();
        buttonFace = root.transform.GetChild(1).GetComponent<Image>();
    }

    internal virtual void OnClick() { }

    override internal void UpdateVisuals()
    {
        buttonBackground.color = Colors.BUTTON_IDLE.color;
    }
    
    internal void SetOn(bool bOn)
    {
        buttonBackground.color = bOn ? Colors.BUTTON_HIGHLIGHT.color : Colors.BUTTON_IDLE.color;
    }

}
}
