using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Linq;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class AnimSettingsView : View
{
    public UnityAction UpdateSettingsVisuals;

    override internal void AssignListeners()
    {
        var r = references.animSettings;
        var d = manager.GetView<DrawView>();

        var close = new UIButton( root: r.closeButton,
            onClicked: Close
        );

        var size = new UIListNavigatorWithIcons(
            root: r.size,
            labels: Placement.SIZE_LABELS.Values.ToArray(),
            icons: r.icons.size,
            prevButton: r.sizePrevButton, nextButton: r.sizeNextButton,
            icon: r.sizeIcon,
            OnCycled: i => {
                if (d.CurrentAnimation != null)
                    d.CurrentAnimation.settings.placement.size = Placement.SIZE_GUI_ORDER[i];
            }
        );
        UpdateSettingsVisuals += () => {
            if (d.CurrentAnimation != null)
                size.SetToIndex(Placement.SIZE_GUI_ORDER.IndexOf(d.CurrentAnimation.settings.placement.size));
        };

        var placement = new UIListNavigatorWithIcons(
            root: r.placement,
            labels: Placement.PLACEMODE_LABELS.Values.ToArray(),
            icons: r.icons.placement,
            prevButton: r.placementPrevButton, nextButton: r.placementNextButton,
            icon: r.placementIcon,
            OnCycled: i => {
                if (d.CurrentAnimation != null)
                    d.CurrentAnimation.settings.placement.placeMode = Placement.PLACEMODE_GUI_ORDER[i];
            }
        );
        UpdateSettingsVisuals += () => {
            if (d.CurrentAnimation != null)
                placement.SetToIndex(Placement.PLACEMODE_GUI_ORDER.IndexOf(d.CurrentAnimation.settings.placement.placeMode));
        };

        r.tagsList.OnPressTag += (tag) => {
            if (d.CurrentAnimation != null)
                d.CurrentAnimation.settings.AddTag(tag);
            UpdateTagVisuals(d.CurrentAnimation);
        };

        r.tagsEditable.OnPressTagRemove += (tag) => {
            if (d.CurrentAnimation != null)
                d.CurrentAnimation.settings.RemoveTag(tag);
            UpdateTagVisuals(d.CurrentAnimation);
        };

        r.tagsInput.onEndEdit.AddListener((tag) => {
            if (d.CurrentAnimation != null)
                d.CurrentAnimation.settings.AddTag(tag.ToLower());
            r.tagsInput.text = "";
            UpdateTagVisuals(d.CurrentAnimation);
        });

        var massEdit = new UIButton(r.massEditButton,
            () => {
                Close();
                manager.OpenView<DebugMassAnimSettingsEditView>();
            }
        );

        var exportVideo = new UIButton(r.exportVideo,
            () => {
                FileIO
                .ShareAsset(
                    FileIO.AssetType.AnimationAsMP4, 
                    guid: d.CurrentAnimation.GUID,
                    onComplete: (success, msg) => {
                        if(success)
                            Debug.Log("Shared Animation as Video");
                        // else
                        //     ConfirmPopupView.Show(msg, Strings.CONFIRM_OK);
                    }
                );
            }
        );
        exportVideo.Button.interactable = false;

        var exportGif = new UIButton(r.exportGif,
            () => {
                FileIO
                .ShareAsset(
                    FileIO.AssetType.AnimationAsGIF, 
                    guid: d.CurrentAnimation.GUID,
                    onComplete: (success, msg) => {
                        if(success)
                            Debug.Log("Shared Animation as Video");
                        // else
                        //     ConfirmPopupView.Show(msg, Strings.CONFIRM_OK);
                    }
                );
            }
        );
        exportGif.Button.interactable = false;

        DoodleStudioMain.OnUpdate += () => {
            if (!open)
                return;

            if (d.Player.Playing)
            {
                AnimationFactory.RuntimeAsset.EditableFrame frame;
                if (d.CurrentDrawableAnimation.TryGetEditableFrame(d.Player.CurrentKeyframe, out frame))
                    r.previewImage.texture = frame.Texture;
            }
        };
    }

    override internal void OnOpen()
    {
        var r = references.animSettings;
        var d = manager.GetView<DrawView>();

        r.container.SetActive(true);

        r.tagsList.OnShow();
        r.tagsEditable.OnShow();
        
        d.Player.Play();

        UpdateTagVisuals(d.CurrentAnimation);
        UpdateSettingsVisuals.Invoke();
    }

    override internal void OnClose()
    {
        var r = references.animSettings;
        var d = manager.GetView<DrawView>();
        r.container.SetActive(false);

        r.tagsList.OnHide();
        
        d.Player.Stop();
        r.previewImage.texture = null;

        GameObject.Destroy(r.previewImage.GetComponent<SimpleDoodlePlayer>());
    }

    void UpdateTagVisuals(DoodleStudio.Animation animation)
    {
        var r = references.animSettings;

        if (animation != null)
            r.tagsList.SetButtonsInteractable(animation.settings.Tags);

        r.tagsEditable.Populate(animation.settings);

    }
}
}