using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Linq;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
// Loads a list of rooms from the doodle studio world format, and allows the user to select one.
public class RoomsList : MonoBehaviour
{
    internal System.Action<string> OnRoomButtonClicked;

    [System.Serializable]
    public enum Filter
    {
        All,
        Project
    }
    [System.Serializable]
    public enum Sorting
    {
        Modified,
        Name
    }
    public Transform buttonsHolder;
    public GameObject buttonPrefab;
    public Filter filter = Filter.All;
    public Sorting sorting = Sorting.Modified;
    List<RoomFactory.RoomFileAsset> filtered = new List<RoomFactory.RoomFileAsset>();
    string projectGUID;

    void OnEnable()
    {
        buttonPrefab.SetActive(false);
        filtered = new List<RoomFactory.RoomFileAsset>();
    }

    void Start()
    {
        ApplyFilter(filter, true);
    }

    internal void OnShow()
    {
        // if (filtered.Count == 0)
        // {
            Refresh();
        // }
    }
    internal void OnHide()
    {
        foreach(var a in filtered)
        {
            a.UnloadThumbnail();
        }
    }

    Coroutine _populateCR;

    IEnumerator PopulateButtons()
    {
        buttonsHolder.DestroyAllChildren();

        RoomFactory.Refresh();

        foreach(var r in filtered)
        {
            var room = r.Room;
            if (room == null)
                continue;

            var but = Instantiate(buttonPrefab, buttonsHolder);

            var img = but.GetComponentInChildren<RawImage>();

            var imgParent = but.transform.Find("Image");
            if (imgParent)
                img = imgParent.GetComponentInChildren<RawImage>();

            img.texture = r.Thumbnail;

            if (r.Thumbnail && img.TryGetComponent<AspectRatioFitter>(out var f))
                f.aspectRatio = r.Thumbnail.width / (float)r.Thumbnail.height;
            
            but.SetActive(true);
            but.GetComponent<Button>().onClick.AddListener(
                () => OnRoomButtonClicked?.Invoke(r.fileInfo.guid)
            );
            yield return null;
        }
    }

    internal void Refresh()
    {
        RoomFactory.Refresh();

        ApplyFilter(filter, true);
    }

    internal void ApplyFilter(Filter filter, bool populate = false, System.Func<Room, bool> comparison = null)
    {
        filtered = new List<RoomFactory.RoomFileAsset>();
        foreach(RoomFactory.RoomFileAsset animSrc in RoomFactory.Assets)
        {
            if (PassesFilter(filter, animSrc) || (comparison != null && comparison(animSrc.Room)))
                filtered.Add(animSrc);
        }

        switch(sorting)
        {
            case Sorting.Modified:
            filtered = filtered.OrderByDescending(a => a.fileInfo.lastModifiedTime).ToList();
            break;
            case Sorting.Name:
            filtered = filtered.OrderBy(a => a.Room.descriptor.name).ToList();
            break;
        }
        if(populate)
        {
            var main = WorldStudio.WorldStudioMain.instance;
            if (_populateCR != null)
                main.StopCoroutine(_populateCR);
            _populateCR = main.StartCoroutine(PopulateButtons());
        }
    }

    bool PassesFilter(Filter filter, RoomFactory.RoomFileAsset room, System.Func<Room, bool> comparison = null)
    {
        var r = room.Room;

        // Skip default template
        if (r.GUID == RoomFactory.ROOM_DEFAULT_GUID)
            return false;
        
        if (filter == Filter.Project)
        {
            if (string.IsNullOrEmpty(projectGUID))
            {
                Debug.LogWarning("No project GUID set for room filter");
                return false;
            }
            if (!ProjectFactory.TryGet(projectGUID, out var projectAsset))
                return false;
        
            return projectAsset.Project.HasRoomByRoomGUID(r.GUID);
        }

        switch(filter)
        {
            // case Filter.Patterns:
            //     return r.state.patternMode != DrawViewState.PatternMode.Disabled;
            
            // case Filter.Square: return Mathf.Approximately(r.Aspect, 1);
            // case Filter.Landscape: return r.Aspect > 1;
            // case Filter.Portrait: return r.Aspect < 1;
            
            // case Filter.GUI: return r.SpriteBorder.magnitude > 0;
        }
        return true;
    }

    public void SetFilterAll(){ 
        filter = Filter.All;
        ApplyFilter(Filter.All, true); 
    }
    // public void SetFilterPatterns(){ ApplyFilter(Filter.Patterns, true); }
    // public void SetFilterLandscape(){ ApplyFilter(Filter.Landscape, true); }
    // public void SetFilterPortrait(){ ApplyFilter(Filter.Portrait, true); }
    // public void SetFilterSquare(){ ApplyFilter(Filter.Square, true); }
    // public void SetFilterGUI(){ ApplyFilter(Filter.GUI, true); }
    public void SetFilterProject(string projectGUID){ 
        this.projectGUID = projectGUID;
        filter = Filter.Project;
        ApplyFilter(Filter.Project, populate:true);
    }
}
}