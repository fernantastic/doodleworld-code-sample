using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Linq;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class DebugMassAnimSettingsEditView : View
{
    public UnityAction UpdateSettingsVisuals;

    Animation.AnimationSettings settings = Animation.AnimationSettings.DEFAULT;

    override internal void AssignListeners()
    {
        var r = references.debugMassAnimEdit;

        var close = new UIButton( root: r.closeButton,
            onClicked: Close
        );

        var size = new UIListNavigatorWithIcons(
            root: r.size,
            labels: Placement.SIZE_LABELS.Values.ToArray(),
            icons: references.animSettings.icons.size,
            prevButton: r.sizePrevButton, nextButton: r.sizeNextButton,
            icon: r.sizeIcon,
            OnCycled: i => {
                settings.placement.size = Placement.SIZE_GUI_ORDER[i];
            }
        );
        UpdateSettingsVisuals += () => {
            size.SetToIndex(Placement.SIZE_GUI_ORDER.IndexOf(settings.placement.size));
        };

        var placementNav = new UIListNavigatorWithIcons(
            root: r.placement,
            labels: Placement.PLACEMODE_LABELS.Values.ToArray(),
            icons: references.animSettings.icons.placement,
            prevButton: r.placementPrevButton, nextButton: r.placementNextButton,
            icon: r.placementIcon,
            OnCycled: i => {
                settings.placement.placeMode = Placement.PLACEMODE_GUI_ORDER[i];
            }
        );
        UpdateSettingsVisuals += () => {
            placementNav.SetToIndex(Placement.PLACEMODE_GUI_ORDER.IndexOf(settings.placement.placeMode));
        };

        var multi = new UIToggle( root: r.toggleMultiple,
            onToggled: (b) => {
                r.list.selection = b ? AnimationsList.SelectionType.Multiple : AnimationsList.SelectionType.Single;
                r.list.ClearSelection();
            }
        );
        multi.SetOn(true);

        r.tagsList.OnPressTag += (tag) => {
            settings.AddTag(tag);
            UpdateTagVisuals();
        };

        r.tagsEditable.OnPressTagRemove += (tag) => {
            settings.RemoveTag(tag);
            UpdateTagVisuals();
        };

        r.tagsInput.onEndEdit.AddListener((tag) => {
            settings.AddTag(tag.ToLower());
            r.tagsInput.text = "";
            UpdateTagVisuals();
        });

        var clear = new UIButton( root: r.clearSelection,
            r.list.ClearSelection
        );
        var tagless = new UIButton( root: r.selectTagless,
            () => r.list.SetFilterCustom(AnimationsList.CustomFilter.Tagless)
        );
        var placementless = new UIButton( root: r.selectPlacementless,
            () => r.list.SetFilterCustom(AnimationsList.CustomFilter.Placementless)
        );
        var save = new UIButton( root: r.saveButton,
            () => {
                this.saveTags = true;
                this.replaceTags = false;
                this.savePlacement = true;
                DoodleStudioMain.instance.StartCoroutine(SaveCR());
            }
        );
        var replaceTags = new UIButton( root: r.replaceTags,
            () => {
                this.saveTags = true;
                this.replaceTags = true;
                this.savePlacement = false;
                DoodleStudioMain.instance.StartCoroutine(SaveCR());
            }
        );
        var saveTags = new UIButton( root: r.saveTags,
            () => {
                this.saveTags = true;
                this.replaceTags = false;
                this.savePlacement = false;
                DoodleStudioMain.instance.StartCoroutine(SaveCR());
            }
        );
        var savePlacement = new UIButton( root: r.savePlacement,
            () => {
                this.saveTags = false;
                this.replaceTags = false;
                this.savePlacement = true;
                DoodleStudioMain.instance.StartCoroutine(SaveCR());
            }
        );
        var load = new UIButton( root: r.loadFromSelectionButton,
            () => {
                if (r.list.FirstSelected != null)
                    Load(r.list.FirstSelected);
            }
        );
        var del = new UIButton( root: r.delete,
            () => {
                foreach(var guid in r.list.Selection)
                {
                    Debug.Log("Deleting animation " + guid);
                    AnimationFactory.Files.Remove(guid);
                    FileIO.DeleteExistingAsset(FileIO.AssetType.Animation, guid);
                }
                AnimationFactory.Refresh();
                r.list.Refresh();
            }
        );

        // Nuclear
        var refill = new UIButton( root: r.reloadInitialAssets,
            () => {
                FileIO.LoadInitialAssets(DoodleStudioWorld.WorldStudio.WorldStudioMain.instance.initialAssets, animations: true, rooms: false);
                AnimationFactory.Refresh();
                r.list.Refresh();
            }
        );
        var resaveall = new UIButton( root: r.resaveAll,
            () => {
                DoodleStudioMain.instance.StartCoroutine(ResaveAllCR());
            }
        );

        r.list.OnAnimationSelected += (guid) => {
            // _currentAnimation = guid;
            if (r.list.selection == AnimationsList.SelectionType.Single)
                Load(r.list.FirstSelected);
        };


        DoodleStudioMain.OnUpdate += () => {
            if (!open)
                return;
            
            if (r.list.selection == AnimationsList.SelectionType.Single)
            {
                if (Input.GetKeyDown(KeyCode.RightArrow))
                    r.list.SelectNext();
                if (Input.GetKeyDown(KeyCode.LeftArrow))
                    r.list.SelectNext(-1);
            }

            if(Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.S))
            {
                this.saveTags = true;
                this.replaceTags = false;
                this.savePlacement = true;
                DoodleStudioMain.instance.StartCoroutine(SaveCR());
            }

        };
    }

    override internal void OnOpen()
    {
        var r = references.debugMassAnimEdit;

        r.container.SetActive(true);
        r.list.OnShow();
        r.tagsList.OnShow();
        r.tagsEditable.OnShow();

        UpdateTagVisuals();
        UpdateSettingsVisuals?.Invoke();
    }

    override internal void OnClose()
    {
        var r = references.debugMassAnimEdit;

        if (r.container.activeSelf)
        {
            r.list.OnHide();
            r.tagsList.OnHide();
        }
        r.container.SetActive(false);
    }

    void UpdateTagVisuals()
    {
        var r = references.debugMassAnimEdit;

        r.tagsList.SetButtonsInteractable(settings.Tags);
        r.tagsEditable.Populate(settings);

    }

    void Load(string guid)
    {
        if(!AnimationFactory.HasAsset(guid))
            return;
        var anim = AnimationFactory.Get(guid);
        settings = new Animation.AnimationSettings(anim.Animation.settings);
        UpdateSettingsVisuals?.Invoke();
        UpdateTagVisuals();
    }

    bool saveTags = true;
    bool replaceTags = false;
    bool savePlacement = true;
    IEnumerator SaveCR()
    {
        var list = references.debugMassAnimEdit.list;
        foreach(var guid in list.Selection)
        {
            Debug.Log("Resaving animation " + guid);
            if (!AnimationFactory.HasAsset(guid))
            {
                Debug.Log("No asset for guid " + guid);
                continue;
            }
            var animSrc = AnimationFactory.Get(guid);
            var anim = AnimationFactory.RuntimeAsset.LoadFromFile(animSrc);
            if (saveTags)
            {
                if (replaceTags)
                {
                    anim.Animation.settings.Tags = new List<string>(settings.Tags);
                } else {
                    foreach(var tag in settings.Tags)
                    {
                        if (!anim.Animation.settings.Tags.Contains(tag))
                            anim.Animation.settings.Tags.Add(tag);
                    }
                }
            }
            if (savePlacement)
                anim.Animation.settings.placement = settings.placement;
            yield return anim.SaveToFile(saveTextures: false, refreshAfterSave: false);
            anim.Unload();
        }

        AnimationFactory.Refresh();
        list.Refresh();
        references.debugMassAnimEdit.tagsList.Refresh(false);
    }

    IEnumerator ResaveAllCR()
    {
        var all = new List<FileIO.FileDescriptor>(AnimationFactory.Files.LoadedFiles);
        foreach(var f in all)
        {
            var guid = f.guid;
            Debug.Log("Resaving animation " + guid);
            var animSrc = AnimationFactory.Get(guid);
            var anim = AnimationFactory.RuntimeAsset.LoadFromFile(animSrc);
            yield return anim.SaveToFile(saveTextures: false, refreshAfterSave: false);
            anim.Unload();
        }

        AnimationFactory.Refresh();
        references.debugMassAnimEdit.list.Refresh();
        references.debugMassAnimEdit.tagsList.Refresh(false);
    }


}
}