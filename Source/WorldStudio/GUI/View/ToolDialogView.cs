using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class ToolDialogView : View
{

    override internal void AssignListeners()
    {
        var r = references.dialog;

        r.framePrefab.SetActive(false);
        r.minimapFramePrefabBubble.SetActive(false);
        r.minimapFramePrefabIcon.SetActive(false);
        
        r.framesContainer.DestroyAllChildren();
        r.minimapFramesContainer.DestroyAllChildren();

        var th = GameObject.Instantiate(r.framePrefab, r.framesContainer.transform);
        th.transform.ResetTRS();
        th.SetActive(true);
        th.transform.GetChild(1).gameObject.SetActive(false);
        th.transform.GetChild(2).gameObject.SetActive(true);
        th.GetComponent<Button>().onClick.AddListener(() => {
            AddFrame();
        });

        r.minimapVisor.gameObject.SetActive(false);

        new UIButton(
            root: r.closeButton, 
            onClicked: () => Close()
        );

        WorldStudioMain.OnUpdate += () => {
            if (!open)
                return;

            // set minimapVisor anchoredPosition x to r.framesContainer parent scrollview position
            var x = r.framesContainer.GetComponentInParent<ScrollRect>().normalizedPosition.x;
            r.minimapVisor.anchoredPosition = new Vector2(
                x * r.minimapFramesContainer.GetComponent<RectTransform>().rect.width,
                r.minimapVisor.anchoredPosition.y
            );
        };
    }

    override internal void OnOpen()
    {
        var r = references.dialog;
        r.popup.SetActive(true);
    }

    override internal void OnClose()
    {
        var r = references.dialog;
        r.popup.SetActive(false);
    }

    void AddFrame()
    {
        var r = references.dialog;
        var th = GameObject.Instantiate(r.framePrefab, r.framesContainer.transform);
        th.transform.ResetTRS();
        th.SetActive(true);
        th.transform.GetChild(1).gameObject.SetActive(true);
        th.transform.GetChild(2).gameObject.SetActive(false);
        th.GetComponent<Button>().onClick.AddListener(() => {
            // Edit
        });
        th.transform.SetSiblingIndex(r.framesContainer.transform.childCount - 2);

        var mth = GameObject.Instantiate(r.minimapFramePrefabBubble, r.minimapFramesContainer.transform);
        mth.transform.ResetTRS();
        mth.SetActive(true);

    }
}
}