using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using DoodleStudioWorld.DoodleStudio.Legacy;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class DrawViewTimeline
{
    struct TimelineThumbnailInfo
    {
        public GameObject gameObject;
        public Image background;
        public RawImage rawImage;
        public RectTransform rectTransform;

        public static TimelineThumbnailInfo FromObject(GameObject obj)
        {
            return new TimelineThumbnailInfo() {
                gameObject = obj,
                rectTransform = (RectTransform)obj.transform,
                background = obj.transform.GetChild(0).GetComponent<Image>(),
                rawImage = obj.transform.GetChild(1).GetComponent<RawImage>(),
            };
        }
    }

    const int MAX_VISIBLE_FRAMES = 120;
    internal int GetTimelineVisibleFrames(int AnimationLengthInFrames) {
        var totalFrameLength = AnimationLengthInFrames;
        // var totalFrameLength = CurrentAnimation.LengthInFrames;

        int frames = 10;
        if (totalFrameLength > frames) frames = Mathf.FloorToInt(MAX_VISIBLE_FRAMES * .25f); // 30
        if (totalFrameLength > frames) frames = Mathf.FloorToInt(MAX_VISIBLE_FRAMES * .5f); // 60
        if (totalFrameLength > frames) frames = MAX_VISIBLE_FRAMES;
        return frames;
    }

    ViewReferences.DrawViewReferencesTimeline references;
    List<TimelineThumbnailInfo> timelineThumbnails;

    public DrawViewTimeline(ViewReferences.DrawViewReferencesTimeline references)
    {
        this.references = references;
        timelineThumbnails = new List<TimelineThumbnailInfo>();
    }

    internal void CreateTimelineThumbnails(DrawView view)
    {
        if (view.CurrentAnimation.LengthInKeyframes == 0)
        {
            Debug.LogError("Empty animation");
            return;
        }
        int frames = GetTimelineVisibleFrames(view.CurrentAnimation.LengthInFrames);
        
        var container = (RectTransform)references.framesContainer.transform;

        if (timelineThumbnails == null || timelineThumbnails.Count == 0)
        {
            var prefab = references.framePrefab;
            prefab.SetActive(false);
            
            container.DestroyAllChildren();

            timelineThumbnails = new List<TimelineThumbnailInfo>();
            for(int i = 0; i < MAX_VISIBLE_FRAMES; i++)
            {
                var thumbGUI = GameObject.Instantiate(prefab);
                thumbGUI.hideFlags = HideFlags.HideAndDontSave;
                thumbGUI.transform.SetParent(container);
                thumbGUI.transform.ResetTRS();

                thumbGUI.SetActive(false);

                timelineThumbnails.Add(TimelineThumbnailInfo.FromObject(thumbGUI));
            }
        }
        // TODO: extra thumbnails are being activated when keyframes are length>1 
        for(int i = 0; i < timelineThumbnails.Count; i++)
        {
            var thumb = timelineThumbnails[i];
            thumb.gameObject.SetActive(i < frames);

            Texture tex = null;
            AnimationFactory.RuntimeAsset.EditableFrame frame;
            if (i < view.CurrentDrawableAnimation.EditableFramesCount &&
                view.CurrentDrawableAnimation.TryGetEditableFrame(i, out frame)
            )
                tex = frame.Texture;

            thumb.rawImage.enabled = tex != null;
            thumb.rawImage.texture = tex;
            
        }
        LayoutRebuilder.MarkLayoutForRebuild(container);

        Update(view);
    }

    internal void Update(DrawView view)
    {
        int frames = GetTimelineVisibleFrames(view.CurrentAnimation.LengthInFrames);

        if (timelineThumbnails == null || timelineThumbnails.Count == 0)
            CreateTimelineThumbnails(view);

        // Thumbnails
        var container = (RectTransform)references.framesContainer.transform;
        var unitWidth = container.rect.width / (float)frames;
        // TODO: update sizes when screen size changes
        for(int i = 0; i < frames; i++)
        {
            var thumb = timelineThumbnails[i];

            var hasKeyframe = i < view.CurrentAnimation.LengthInKeyframes;
            
            var width = unitWidth;
            if (hasKeyframe)
            {
                thumb.background.color = i == view.Player.CurrentKeyframe ? Colors.TIMELINE_FRAME_BG_CURRENT.color : Colors.TIMELINE_FRAME_BG_ON.color;
                width = unitWidth * view.CurrentAnimation.keyframes[i].length;
            } else {
                thumb.background.color = Colors.TIMELINE_FRAME_BG_OFF.color;
            }

            thumb.rectTransform.sizeDelta = new Vector2(
                width, thumb.rectTransform.sizeDelta.y
            );
        }

        // Marker
        var marker = (RectTransform)references.frameMarker.transform;

        float t = view.Player.CurrentFrame / (float)frames;
        // Center on frame button
        t += (1 / (float)frames) * .5f;

        // TODO: make the marker centered on the thumbnail
        RectTransformUtils.SetPositionInParentNormalized(marker, container, t, 0);
    }

}
}