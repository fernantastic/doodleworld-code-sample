using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DoodleStudioWorld
{
// A button for a color swatch

[System.Serializable]
public class UISwatchButton : UIElement
{
    public UnityAction<Color> OnClicked;

    Button button;
    bool valid;

    // IMGUI
    Image buttonBackground;

    internal Button Button { get { return button; } }
    internal Color Color { get { return valid ? buttonBackground.color : Color.clear; } }

    public UISwatchButton(GameObject root, Color color)
    {
        this.root = root;

        button = root.gameObject.GetComponentInChildren<Button>();
        button.onClick.AddListener(() => OnClicked.Invoke(Color));

        buttonBackground = root.transform.GetChild(0).GetComponent<Image>();

        AssignColor(color);
    }

    internal void AssignColor(Color color)
    {
        // valid = !Mathf.Approximately(color.a, 0);
        valid = true;
        buttonBackground.color = valid ? color : new Color(1,1,1,.2f);
        buttonBackground.fillCenter = valid;
    }


}
}
