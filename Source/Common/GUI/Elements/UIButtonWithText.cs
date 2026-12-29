using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

namespace DoodleStudioWorld
{
[System.Serializable]
public class UIButtonWithText : UIButton
{
    internal TextMeshProUGUI text;

    public UIButtonWithText(GameObject root = null, UnityAction<TextMeshProUGUI> onClicked = null, string tooltipLabel = "") : base(root: root, tooltipLabel: tooltipLabel)
    {
        text = root.GetComponentInChildren<TextMeshProUGUI>();

        if (onClicked != null)
            button.onClick.AddListener(() => onClicked(text));

    }


}
}
