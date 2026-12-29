using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using System.Linq;

namespace DoodleStudioWorld.DoodleStudio
{
public class TagsList : MonoBehaviour
{
    public UnityAction<string> OnPressTag;

    public Transform buttonsHolder;
    public GameObject buttonPrefab;
    public bool includeFilesTags = false;
    public bool includeHiddenTags = false;
    public bool includeOnlyTagsWithAssets = false;

    public UnityEvent<string> OnTagsSelected;

    Dictionary<Button, string> _buttonsToTag = new Dictionary<Button, string>();

    AnimationsList _animationsList;
    List<string> _tags;
    List<string> tags { get {
        if (_tags == null)
            _tags = new List<string>();
        return _tags;
    } set {
        _tags = value;
    }}

    void OnEnable()
    {
        buttonPrefab.SetActive(false);
        _buttonsToTag = new Dictionary<Button, string>();
        Tags.onTagsChanged += OnTagsChanged;
    }
    void OnDisable()
    {
        Tags.onTagsChanged -= OnTagsChanged;
    }

    void Start()
    {
        OnShow();
    }

    internal void OnShow()
    {
        Refresh();

    }
    internal void OnHide()
    {
        
    }

    void PopulateButtons(bool destroyAll)
    {
        if(destroyAll)
        {
            buttonsHolder.transform.DestroyAllChildren();
            _buttonsToTag.Clear();
        }
        tags.Clear();
        
        if (_animationsList)
        {
            foreach(var a in _animationsList.FilteredAnimations)
            {
                if(!a.TryGetFile(out var file))
                    continue;
                foreach(var t in file.Animation.settings.Tags)
                {
                    if (!Tags.TagIsHidden(t) && !tags.Contains(t))
                        tags.Add(t);
                }
            }
        } else {
            if (includeOnlyTagsWithAssets)
            {
                foreach(var a in AnimationFactory.Assets)
                {
                    foreach(var t in a.Animation.settings.Tags)
                    {
                        if (!tags.Contains(t))
                            tags.Add(t);
                    }
                }
            } else {
                tags.AddRange(includeFilesTags ? Tags.ALL_TAGS : Tags.TAGS_BUILT_IN);
                if (includeHiddenTags)
                    tags.AddRange(Tags._hiddenTags);
            }
        }
        foreach(var t in tags)
        {
            if (_buttonsToTag.Values.Contains(t))
                continue;

            var but = Instantiate(buttonPrefab, buttonsHolder);
            but.SetActive(true);

            but.GetComponentInChildren<TextMeshProUGUI>().text = t;

            var b = but.GetComponentInChildren<Button>();
            b.onClick.AddListener(
                () => {
                    OnPressTag?.Invoke(t);
                    OnTagsSelected?.Invoke(t);
                }
            );
            
            _buttonsToTag.Add(b, t);
        }
    }

    void OnTagsChanged()
    {
        Refresh(false);
    }

    internal void Refresh(bool destroyAll = true)
    {
        StopAllCoroutines();

        PopulateButtons(destroyAll);
    }

    internal void SetAnimationsList(AnimationsList list)
    {
        _animationsList = list;
    }

    internal void SetButtonsInteractable(List<string> tags)
    {
        if (tags == null)
            return;
        foreach(var b in _buttonsToTag.Keys)
        {
            b.interactable = !tags.Contains(_buttonsToTag[b]);
        }
    }

}
}