using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace DoodleStudioWorld
{
// A GUI element cycles through a list of options (length=n)
[System.Serializable]
public class UIListNavigatorWithIcons : UIElement
{
    public UnityAction<int> OnCycled;

    int optionIndex;
    string[] labels;
    Sprite[] icons;

    TextMeshProUGUI text;
    Button buttonPrev;
    Button buttonNext;
    Image image;

    internal bool On { get { return optionIndex > 0; } }

    public UIListNavigatorWithIcons( GameObject root, 
        Sprite[] icons, string[] labels, 
        GameObject prevButton, GameObject nextButton, GameObject icon,
        UnityAction<int> OnCycled = null) : base(root)
    {
        this.labels = labels;
        this.text = root.GetComponentInChildren<TextMeshProUGUI>();
        this.icons = icons;
        
        if (OnCycled != null)
            this.OnCycled += OnCycled;
        
        buttonPrev = prevButton.GetComponentInChildren<Button>();
        buttonPrev.onClick.AddListener(() => Move(-1));
        buttonNext = nextButton.GetComponentInChildren<Button>();
        buttonNext.onClick.AddListener(() => Move(1));
        image = icon.GetComponent<Image>();
        
        SetToIndex(0, invokeCallbacks: false);
    }
    
    internal void SetToIndex(int index, bool invokeCallbacks = true)
    {
        optionIndex = Mathf.Clamp(index, 0, labels.Length - 1);

        if(invokeCallbacks)
            OnCycled?.Invoke(optionIndex);

        UpdateVisuals();
    }
    internal void Move(int delta)
    {
        optionIndex = Mathf.Clamp(optionIndex + delta, 0, labels.Length - 1);

        SetToIndex(optionIndex);
    }

    override internal void UpdateVisuals()
    {
        text.text = labels[optionIndex];
        image.sprite = icons[optionIndex];
        int l = labels.Length;
        buttonPrev.interactable = l > 0 && optionIndex > 0;
        buttonNext.interactable = l > 0 && optionIndex < l - 1;

    }
}
}
