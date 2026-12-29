using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Linq;
using DoodleStudioWorld.DoodleStudio;
using TMPro;

namespace DoodleStudioWorld.WorldStudio
{
// Loads a list of rooms from the doodle studio world format, and allows the user to select one.
public class ProjectsList : MonoBehaviour
{
    internal System.Action<string> OnProjectButtonClicked;

    [System.Serializable]
    public enum Filter
    {
        All,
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
    List<ProjectFactory.ProjectFileAsset> filtered = new List<ProjectFactory.ProjectFileAsset>();

    void OnEnable()
    {
        buttonPrefab.SetActive(false);
        filtered = new List<ProjectFactory.ProjectFileAsset>();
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

        ProjectFactory.Refresh();

        foreach(var r in filtered)
        {
            var project = r.Project;
            if (project == null)
                continue;

            var but = Instantiate(buttonPrefab, buttonsHolder);
            var img = but.transform.Find("Image").GetComponentInChildren<RawImage>();
            img.texture = r.Thumbnail;

            var txt = but.transform.Find("Text").GetComponentInChildren<TextMeshProUGUI>();
            txt.text = project.descriptor.name;
            
            but.SetActive(true);
            but.GetComponent<Button>().onClick.AddListener(
                () => OnProjectButtonClicked?.Invoke(r.fileInfo.guid)
            );
            yield return null;
        }
    }

    internal void Refresh()
    {
        ProjectFactory.Refresh();

        ApplyFilter(filter, true);
    }

    internal void ApplyFilter(Filter filter, bool populate = false)
    {
        filtered = new List<ProjectFactory.ProjectFileAsset>();
        foreach(ProjectFactory.ProjectFileAsset animSrc in ProjectFactory.Assets)
        {
            if (PassesFilter(filter, animSrc))
                filtered.Add(animSrc);
        }

        switch(sorting)
        {
            case Sorting.Modified:
            filtered = filtered.OrderByDescending(a => a.fileInfo.lastModifiedTime).ToList();
            break;
            case Sorting.Name:
            filtered = filtered.OrderBy(a => a.Project.descriptor.name).ToList();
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

    bool PassesFilter(Filter filter, ProjectFactory.ProjectFileAsset project)
    {
        var r = project.Project;

        // Skip default template
        // if (r.GUID == ProjectFactory.ROOM_DEFAULT_GUID)
        //     return false;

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

    public void SetFilterAll(){ ApplyFilter(Filter.All, true); }
    // public void SetFilterPatterns(){ ApplyFilter(Filter.Patterns, true); }
    // public void SetFilterLandscape(){ ApplyFilter(Filter.Landscape, true); }
    // public void SetFilterPortrait(){ ApplyFilter(Filter.Portrait, true); }
    // public void SetFilterSquare(){ ApplyFilter(Filter.Square, true); }
    // public void SetFilterGUI(){ ApplyFilter(Filter.GUI, true); }

}
}