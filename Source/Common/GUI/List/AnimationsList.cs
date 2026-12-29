using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Linq;

namespace DoodleStudioWorld.DoodleStudio
{
// Loads a list of animations from the doodle studio world format, and allows the user to select one.
public class AnimationsList : MonoBehaviour
{
    [System.Serializable]
    public class FilterInfo
    {
        public CustomFilter customFilter = CustomFilter.All;
        public Placement.PlaceMode placeMode = Placement.PlaceMode.None;
        public Placement.PlaceMode placeMode2 = Placement.PlaceMode.None;
        public Placement.PlaceMode placeMode3 = Placement.PlaceMode.None;
        public bool skipHiddenTags = true;

        public bool UseCustomFilter { get { return customFilter != CustomFilter.All; } }
        public bool UsePlaceMode { get { return placeMode != Placement.PlaceMode.None; } }
        public bool UseTags { get { return Tags.Count > 0; } }
        
        List<string> _tags;
        internal List<string> Tags { get { 
            if (_tags == null)
                _tags = new List<string>();
            return _tags; 
        } }

        // equals
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            FilterInfo other = (FilterInfo)obj;
            return customFilter == other.customFilter &&
                   placeMode == other.placeMode &&
                   placeMode2 == other.placeMode2 &&
                   placeMode3 == other.placeMode3 &&
                   skipHiddenTags == other.skipHiddenTags &&
                   Tags.SequenceEqual(other.Tags);
        }
        

        public FilterInfo()
        {
            Reset();
        }
        public void Reset()
        {
            customFilter = CustomFilter.All;
            placeMode = Placement.PlaceMode.None;
            Tags.Clear();
        }

        bool TestCustomFilter(Animation a)
        {
            switch(customFilter)
            {
                case CustomFilter.Patterns:
                    return a.state.patternMode != DrawViewState.PatternMode.Disabled;
                case CustomFilter.StickersAndStandings:
                    return a.state.patternMode == DrawViewState.PatternMode.Disabled;
                case CustomFilter.Square: return Mathf.Approximately(a.Aspect, 1);
                case CustomFilter.Landscape: return a.Aspect > 1;
                case CustomFilter.Portrait: return a.Aspect < 1;
                
                case CustomFilter.GUI: return a.SpriteBorder.magnitude > 0;
                case CustomFilter.Tagless: return a.settings.Tags.Count == 0;
                case CustomFilter.Placementless: return (int)a.settings.placement.size == 0;
            }
            return true;
        }
        bool TestTags(Animation a)
        {
            return a.settings.Tags.Any(t => Tags.Contains(t));
        }
        bool TestPlaceMode(Animation a)
        {
            if (placeMode2 != Placement.PlaceMode.None || placeMode3 != Placement.PlaceMode.None)
                return a.settings.placement.placeMode == placeMode || a.settings.placement.placeMode == placeMode2 || a.settings.placement.placeMode == placeMode3;
            
            return a.settings.placement.placeMode == placeMode;
        }
        
        public bool PassesFilter(AnimationFactory.AnimationFileAsset animation)
        {
            bool passes = true;
            var a = animation.Animation;
            if (a == null)
            {
                Debug.LogWarning("Animation is null: " + animation.fileInfo.guid);
                return false;
            }
            if (skipHiddenTags)
                passes &= !a.settings.Tags.Any(t => DoodleStudioWorld.Tags._hiddenTags.Contains(t));

            if (UseCustomFilter)
                passes &= TestCustomFilter(a);

            if (UseTags)
                passes &= TestTags(a);
            
            if (UsePlaceMode)
                passes &= TestPlaceMode(a);

            return passes;
        }
    }
    [System.Serializable]
    public enum CustomFilter
    {
        None,

        All,
        Patterns,
        StickersAndStandings,

        //Size
        Square,
        Landscape,
        Portrait,

        // Special
        GUI,
        Tagless,
        Placementless,
        HiddenTags
    }
    [System.Serializable]
    public enum Sorting
    {
        Modified,
        Name,
        LastUsed
    }
    public System.Action<string> OnAnimationClicked;
    public System.Action<string> OnAnimationSelected;
    public UnityAction<string, PointerEventData> OnAnimationDraggedOut;
    public UnityAction<string, PointerEventData> OnAnimationDraggedEnd;
    public UnityAction<string, PointerEventData> OnAnimationDragCancel;
    public System.Action OnClosed;
    public System.Action OnAtLeastOnePopulated;
    public System.Action OnFinishedLoading;

    public Transform buttonsHolder;
    public GameObject buttonPrefab;
    public Sorting sorting = Sorting.Modified;
    public enum SelectionType { None, Single, Multiple }
    public SelectionType selection = SelectionType.None;
    public bool loadFullAnimation = false;
    public bool addDragHandler = false;
    public RectTransform dragArea;
    public TagsList tagsList;

    [SerializeField] FilterInfo _filter;
    internal FilterInfo Filter { get { 
        if (_filter == null)
            _filter = new FilterInfo();
        return _filter;
    }}

    [System.Serializable]
    public class FilteredAnimation
    {
        public string animGUID;
        public GameObject button;

        public FilteredAnimation(string guid)
        {
            animGUID = guid;
        }

        public bool TryGetFile(out AnimationFactory.AnimationFileAsset file) 
        { 
            return AnimationFactory.TryGet(animGUID, out file);
        }

        public void ToggleSelectedButton(bool isSelected)
        {
            if (button)
                button.GetComponent<Image>().color = isSelected ? Colors.BUTTON_HIGHLIGHT.color : Colors.TEXTURE_INIT;
            if (button.transform.childCount > 1)
                button.transform.GetChild(1).gameObject.SetActive(isSelected);
        }
    }
    
    List<FilteredAnimation> _filteredAnimations;
    internal List<FilteredAnimation> FilteredAnimations { get { 
        if (_filteredAnimations == null)
            _filteredAnimations = new List<FilteredAnimation>();
        return _filteredAnimations; 
    }}
    
    Dictionary<string, int> _filteredAnimsByGUID;
    Dictionary<string, int> FilteredAnimsByGUID { get { 
        if (_filteredAnimsByGUID == null)
            _filteredAnimsByGUID = new Dictionary<string, int>();
        return _filteredAnimsByGUID; 
    }}

    bool TryGetFilteredAnimation(string guid, out FilteredAnimation anim)
    {
        anim = null;
        if (FilteredAnimsByGUID.TryGetValue(guid, out var index))
        {
            if (index >= FilteredAnimations.Count)
            {
                Debug.LogWarning("Index out of range: " + index);
                return false;
            }
            anim = FilteredAnimations[index];
            return true;
        }
        return false;
    }
    
    List<string> _selected;
    internal List<string> Selection { get { 
        if (_selected == null)
            _selected = new List<string>();
        return _selected;
    }}
    internal string FirstSelected { get { return Selection.Count > 0 ? Selection[0] : null; } }

    bool isListDirty = false;
    Coroutine _populateCR;
    Coroutine _refreshCR;

    void OnEnable()
    {
        buttonPrefab.SetActive(false);
        _filter = new FilterInfo();

        AnimationFactory.OnAnimationListChanged += OnAnimationListChanged;
    }

    void OnDestroy()
    {
        AnimationFactory.OnAnimationListChanged -= OnAnimationListChanged;
    }

    void Start()
    {
        if (tagsList)
        {
            tagsList.SetAnimationsList(this);
            tagsList.OnTagsSelected.AddListener( (tag) => {
                Filter.Tags.Clear();
                Filter.Tags.Add(tag);
                ApplyFilter(populate: true, updateTags:false);
                tagsList.SetButtonsInteractable(Filter.Tags);
            });
        }

        // ApplyFilter(true);

        if (loadFullAnimation && Application.isMobilePlatform)
        {
            Debug.LogWarning("AnimationsList: loadFullAnimation is not supported on mobile platforms.");
            loadFullAnimation = false;
        }
    }

    void OnAnimationListChanged()
    {
        isListDirty = true;
    }

    internal void OnShow()
    {
        if (FilteredAnimations.Count == 0 || isListDirty)
        {
            Refresh();
        } else {
            var main = WorldStudio.WorldStudioMain.instance;
            if (_refreshCR != null)
                main.StopCoroutine(_refreshCR);
            _refreshCR = main.StartCoroutine(RefreshButtonsCR());
        }

    }
    internal void OnHide()
    {
        StopAllCoroutines();

        foreach(var a in FilteredAnimations)
        {
            if (!a.TryGetFile(out var file))
                continue;
            file.UnloadThumbnail();
        }

        OnClosed?.Invoke();
    }

    new void StopAllCoroutines()
    {
        var main = WorldStudio.WorldStudioMain.instance;
        if (_populateCR != null)
            main.StopCoroutine(_populateCR);
        if (_refreshCR != null)
            main.StopCoroutine(_refreshCR);
    }

    IEnumerator RefreshButtonsCR()
    {
        Debug.Log("Refreshing existing buttons, " + FilteredAnimations.Count + " animations");
        if (FilteredAnimations.Count > 0)
        {
            int i = 0;
            foreach(var a in FilteredAnimations)
            {
                var but = a.button;
                if (but == null)
                {
                    // Debug.Log("No button for " + a.animGUID);
                    continue;
                }

                if (!a.TryGetFile(out var file))
                    continue;
                
                but.GetComponentInChildren<RawImage>().texture = file.Thumbnail;
                
                i++;
                if (i % 25 == 0)
                    yield return null;
            }
        }
    }

    IEnumerator PopulateButtons(string prevSelected = null, System.Action onFinishPopulate = null)
    {
        buttonsHolder.transform.DestroyAllChildren();

        AnimationFactory.Refresh();

        int i = 0;
        foreach(var a in FilteredAnimations)
        {
            if (!a.TryGetFile(out var file))
                continue;

            var anim = file.Animation;
            if (anim == null)
                continue;

            var but = Instantiate(buttonPrefab, buttonsHolder);
            a.button = but;

            if (loadFullAnimation)
            {
                var player = but.GetComponent<SimpleDoodlePlayer>();
                player.SetAnimation(anim.GUID);
            } else {
                but.GetComponentInChildren<RawImage>().texture = file.Thumbnail;
            }

            if(addDragHandler)
            {
                var rt = but.GetComponent<RectTransform>();
                var dh = but.GetComponent<Button>().gameObject.AddComponent<DragHandler>();
                dh.dragArea = dragArea;
                dh.OnDragStart += (ed) => {
                   ClearSelection();
                   AddSelected(a.animGUID);

                //    OnAnimationDraggedOut?.Invoke(a.animGUID, ed);
                };
                dh.OnDragging += (ed) => {
                   rt.anchoredPosition += ed.delta;
                };
                dh.OnDragEnd += (ed, originalPos) => {
                   rt.anchoredPosition = originalPos;
                   GetComponent<CanvasGroup>().alpha = 1;
                   GetComponent<CanvasGroup>().interactable = true;
                   GetComponent<CanvasGroup>().blocksRaycasts = true;
                    OnAnimationDraggedEnd?.Invoke(a.animGUID, ed);
                };
                dh.OnDragLeaveArea += (ed) => {
                    GetComponent<CanvasGroup>().alpha = 0.0f;
                    GetComponent<CanvasGroup>().interactable = false;
                    GetComponent<CanvasGroup>().blocksRaycasts = false;
                    OnAnimationDraggedOut?.Invoke(a.animGUID, ed);
                };
                dh.OnDragReenterArea += (ed) => {
                //    OnAnimationDragCancel?.Invoke(a.GUID, ed);
                };
            }

            but.GetComponentInChildren<AspectRatioFitter>().aspectRatio = anim.Aspect;

            but.SetActive(true);
            but.GetComponent<Button>().onClick.AddListener(
                () => {
                    HandleSelection(a.animGUID);
                    OnAnimationClicked?.Invoke(a.animGUID);
                }
            );

            a.ToggleSelectedButton(anim.GUID == prevSelected);

            if (i == 0)
                OnAtLeastOnePopulated?.Invoke();

            i++;
            if (i % 20 == 0)
                yield return null;
        }

        onFinishPopulate?.Invoke();
    }

    internal void ApplyFilter(bool populate = false, bool updateTags = true, string prevSelected = null, System.Action onFinishPopulate = null)
    {
        FilteredAnimations.Clear();
        foreach(AnimationFactory.AnimationFileAsset animSrc in AnimationFactory.Assets)
        {
            if (Filter.PassesFilter(animSrc))
            {
                FilteredAnimations.Add(new FilteredAnimation(animSrc.GUID));
            }
        }

        switch(sorting)
        {
            case Sorting.Modified:
            _filteredAnimations = FilteredAnimations.OrderByDescending(a => { a.TryGetFile(out var file); return file.fileInfo.lastModifiedTime; }).ToList();
            break;
            case Sorting.Name:
            _filteredAnimations = FilteredAnimations.OrderBy(a => { a.TryGetFile(out var file); return file.Animation.settings.name; }).ToList();
            break;
            case Sorting.LastUsed:
            _filteredAnimations = FilteredAnimations.OrderByDescending(a => { a.TryGetFile(out var file); return file.fileInfo.lastAccessTime; }).ToList();
            break;
        }

        if (tagsList && updateTags)
        {
            tagsList.Refresh();
        }

        FilteredAnimsByGUID.Clear();
        int i = 0;
        foreach(var a in FilteredAnimations)
        {
            FilteredAnimsByGUID[a.animGUID] = i;
            i++;
        }

        if(populate)
        {
            StopAllCoroutines();
            _populateCR = WorldStudio.WorldStudioMain.instance.StartCoroutine(PopulateButtons(prevSelected, () => {
                onFinishPopulate?.Invoke();
                OnFinishedLoading?.Invoke();
            }));
        }
        else
        {
            OnAtLeastOnePopulated?.Invoke();
            OnFinishedLoading?.Invoke();
        }
    }

    internal void Refresh(System.Action onFinishPopulate = null)
    {
        var prevSelected = FirstSelected;
        
        Selection.Clear();

        ApplyFilter(populate: true, prevSelected: prevSelected, onFinishPopulate: onFinishPopulate);

        isListDirty = false;
    }

    internal void OnAnimationDeleted(string guid)
    {
        int newIndex = -1;
        if (FilteredAnimsByGUID.TryGetValue(guid, out var index))
        {
            newIndex = index;
        }
        Refresh(onFinishPopulate: () => {
            if (newIndex >= 0)
            {
                newIndex = Mathf.Clamp(newIndex, 0, FilteredAnimations.Count - 1);
                Select(FilteredAnimations[newIndex].animGUID);
            }
        });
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
        if (Selection.Contains(guid))
            return;
        
        if (!TryGetFilteredAnimation(guid, out var fa))
        {
            Debug.Log("Animation isn't in filtered list, clearing filters.");
            
            SetFilterAll();
            
            if (!TryGetFilteredAnimation(guid, out fa))
            {
                Debug.LogWarning($"Animation isn't in unfiltered list, guid:{guid}");
                return;
            }
        }
        fa.ToggleSelectedButton(true);
        Selection.Add(guid);
        OnAnimationSelected?.Invoke(guid);
    }
    void RemoveSelected(string guid)
    {
        if (Selection.Contains(guid) && TryGetFilteredAnimation(guid, out var fa))
        {
            fa.ToggleSelectedButton(false);
            Selection.Remove(guid);
        }
    }
    internal void Select(string guid)
    {
        HandleSelection(guid);
    }
    internal void SelectNext(int delta = 1)
    {
        if (FirstSelected == null)
            return;
        int current = FilteredAnimations.FindIndex( fa => fa.animGUID == FirstSelected); 
        if (current < 0)
            return;
        int next = (current + delta) % AnimationFactory.Files.LoadedFiles.Count;
        if (current == 0 && delta < 0)
            next = AnimationFactory.Files.LoadedFiles.Count + delta;
        var guid = FilteredAnimations[next].animGUID;
        Select(guid);
    }
    internal bool TrySelectFirst()
    {
        if (FilteredAnimations.Count > 0)
        {
            Select(FilteredAnimations[0].animGUID);
            return true;
        }
        return false;
    }
    

    internal void ClearSelection()
    {
        foreach(var s in Selection)
        {
            if (TryGetFilteredAnimation(s, out var fa))
                fa.ToggleSelectedButton(false);
        }
        Selection.Clear();
    }

    internal void SetFilterCustom(CustomFilter customFilter)
    {
        if (Filter.customFilter == customFilter)
            return;

        Filter.Reset();
        Filter.customFilter = customFilter;
        ApplyFilter(true);
    }
    public void SetFilterTag(string tag, bool reset = true)
    {
        if (reset)
            Filter.Reset();
        
        Filter.Tags.Add(tag);
        ApplyFilter(true);
    }
    public void SetFilterPlaceable(
        Placement.PlaceMode mode, 
        Placement.PlaceMode mode2 = Placement.PlaceMode.None,
        Placement.PlaceMode mode3 = Placement.PlaceMode.None
    ){ 
        if (Filter.placeMode == mode && Filter.placeMode2 == mode2 && Filter.placeMode3 == mode3)
            return;
        Filter.Reset();
        Filter.placeMode = mode;
        Filter.placeMode2 = mode2;
        Filter.placeMode3 = mode3;
        ApplyFilter(true); 
    }

    public void SetFilterAll(){ SetFilterCustom(CustomFilter.All); }
    public void SetFilterPatterns(){ SetFilterCustom(CustomFilter.Patterns); }
    public void SetFilterLandscape(){ SetFilterCustom(CustomFilter.Landscape); }
    public void SetFilterPortrait(){ SetFilterCustom(CustomFilter.Portrait); }
    public void SetFilterSquare(){ SetFilterCustom(CustomFilter.Square); }
    public void SetFilterGUI(){ SetFilterCustom(CustomFilter.GUI); }
    public void SetFilterStickersAndStandings(){ SetFilterCustom(CustomFilter.StickersAndStandings); }

    public void SetFilterPlaceableSticker() { SetFilterPlaceable(Placement.PlaceMode.Sticker); }
    public void SetFilterPlaceableStanding() { SetFilterPlaceable(Placement.PlaceMode.StandingSingle); }
    public void SetFilterPlaceableRoad() { SetFilterPlaceable(Placement.PlaceMode.Road); }
    public void SetFilterPlaceableFence() { SetFilterPlaceable(Placement.PlaceMode.Fence); }
    public void SetFilterPlaceableTexture(){ SetFilterPlaceable(Placement.PlaceMode.Texture); }
    public void SetFilterPlaceableRoadAndFenceAndArea() { SetFilterPlaceable(Placement.PlaceMode.Road, Placement.PlaceMode.Fence, Placement.PlaceMode.Area); }


    public void SetFilterTagSingle(string tag){ SetFilterTag(tag, reset:true); }

}
}