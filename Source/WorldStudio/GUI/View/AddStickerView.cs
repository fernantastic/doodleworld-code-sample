using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class AddStickerView : View
{
    override internal void AssignListeners()
    {
        var r = references.addSticker;
    }

    override internal void OnOpen()
    {
        var r = references.addSticker;
        r.container.SetActive(true);
        r.editor.gameObject.SetActive(true);
        r.editor.Show();
    }

    override internal void OnClose()
    {
        var r = references.addSticker;
        r.container.SetActive(false);
        r.editor.Hide();
        r.editor.gameObject.SetActive(false);
    }
}
}