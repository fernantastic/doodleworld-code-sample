using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
public class PropsList : MonoBehaviour
{
    public UnityAction<string> OnAnimationSelected;
    public UnityAction<string, PointerEventData> OnAnimationDraggedOut;
    public UnityAction<string, PointerEventData> OnAnimationDraggedEnd;
    public UnityAction<string, PointerEventData> OnAnimationDragCancel;

    public Transform buttonsHolder;
    public GameObject buttonPrefab;
    public enum SelectionType { None, Single, Multiple }
    public SelectionType selection = SelectionType.None;
    public bool addDragHandler = false;
    public RectTransform dragArea;

    Dictionary<string, GameObject> _buttons;
    
    List<string> _selected;
    internal List<string> Selection { get { 
        if (_selected == null)
            _selected = new List<string>();
        return _selected;
    }}
    internal string FirstSelected { get { return Selection.Count > 0 ? Selection[0] : null; } }

    void OnEnable()
    {
        buttonPrefab.SetActive(false);
        _buttons = new Dictionary<string, GameObject>();
    }

    void Start()
    {
        ApplyFilter(true);
    }

    internal void OnShow()
    {
        Refresh();

    }

    internal void OnHide()
    {

    }

    IEnumerator PopulateButtons(string prevSelected = null, System.Action onFinishPopulate = null)
    {
        buttonsHolder.transform.DestroyAllChildren();

        _buttons.Clear();
        foreach(var a in WorldStudioMain.instance.propPrefabs)
        {
            if (!a.showOnGUI)
                continue;
                
            var but = Instantiate(buttonPrefab, buttonsHolder);

            but.GetComponentInChildren<RawImage>().texture = a.icon;

            if(addDragHandler)
            {
                var rt = but.GetComponent<RectTransform>();
                var dh = but.GetComponent<Button>().gameObject.AddComponent<DragHandler>();
                dh.dragArea = dragArea;
                dh.OnDragStart += (ed) => {
                   ClearSelection();
                   AddSelected(a.guid);
                };
                dh.OnDragging += (ed) => {
                   rt.anchoredPosition += ed.delta;
                };
                dh.OnDragEnd += (ed, originalPos) => {
                   rt.anchoredPosition = originalPos;
                    OnAnimationDraggedEnd?.Invoke(a.guid, ed);
                };
                dh.OnDragLeaveArea += (ed) => {
                   OnAnimationDraggedOut?.Invoke(a.guid, ed);
                };
                dh.OnDragReenterArea += (ed) => {
                   OnAnimationDragCancel?.Invoke(a.guid, ed);
                };
            }

            but.SetActive(true);
            but.GetComponent<Button>().onClick.AddListener(
                () => {
                    HandleSelection(a.guid);
                }
            );
            _buttons[a.guid] = but;
            ToggleSelectedButton(a.guid, a.guid == prevSelected);
        }

        onFinishPopulate?.Invoke();

        yield return null;
    }

    internal void ApplyFilter(bool populate = false, bool updateTags = true, string prevSelected = null, System.Action onFinishPopulate = null)
    {
        if(populate)
        {
            StopAllCoroutines();
            StartCoroutine(PopulateButtons(prevSelected, onFinishPopulate));
        }
    }

    internal void Refresh()
    {
        var prevSelected = FirstSelected;
        
        Selection.Clear();

        ApplyFilter(populate: true, prevSelected: prevSelected);
    }

    void HandleSelection(string guid)
    {
        switch(selection)
        {
            case SelectionType.None:
                OnAnimationSelected?.Invoke(guid);
            break;
            case SelectionType.Single:
                ClearSelection();
                AddSelected(guid);
            break;
                case SelectionType.Multiple:
                if (Selection.Contains(guid))
                    RemoveSelected(guid);
                else
                    AddSelected(guid);
            break;
        }
    }

    void AddSelected(string guid)
    {
        if (!Selection.Contains(guid))
        {
            ToggleSelectedButton(guid, true);
            Selection.Add(guid);
            OnAnimationSelected?.Invoke(guid);
        }
    }
    void RemoveSelected(string guid)
    {
        if (Selection.Contains(guid))
        {
            ToggleSelectedButton(guid, false);
            Selection.Remove(guid);
        }
    }
    internal void Select(string guid)
    {
        HandleSelection(guid);
    }

    void ToggleSelectedButton(string guid, bool isSelected)
    {
        if (!_buttons.ContainsKey(guid))
            return;
        var obj = _buttons[guid];
        obj.GetComponent<Image>().color = isSelected ? Colors.BUTTON_HIGHLIGHT.color : Colors.TEXTURE_INIT;
    }

    internal void ClearSelection()
    {
        foreach(var s in Selection)
        {
            ToggleSelectedButton(s, false);
        }
        Selection.Clear();
    }

}
}