using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using DoodleStudioWorld.DoodleStudio.Legacy;
using UnityEngine.InputSystem;
using DoodleStudioWorld.WorldStudio;

namespace DoodleStudioWorld.DoodleStudio
{
[System.Serializable]
public class DrawView : View
{
    public UnityAction OnStateChanged;

    override internal bool canBeClosed { get { return false; }}

    DrawViewState state = new DrawViewState();
    Player player;
    DrawViewTimeline timeline;
    Drawing.DrawingState drawingState = new Drawing.DrawingState();

    internal Animation CurrentAnimation { get { return CurrentDrawableAnimation != null ? CurrentDrawableAnimation.Animation : null; }}
    internal DrawViewState State { get { return state; } }
    internal Player Player { get { return player; } }

    internal AnimationFactory.RuntimeAsset CurrentDrawableAnimation { get { return AnimationFactory.CurrentDrawableAnimation; } set { AnimationFactory.CurrentDrawableAnimation = value; } }

    UIToggle temp;
    [SerializeField] Animation debugAnimation;
    int _frameWhenHitPlay;

    #region Listeners/Init

    override internal void OnOpen()
    {
        if (CurrentAnimation == null)
        {
            state = DrawViewState.DEFAULT;
            state.MakeSafe();

            CreateDrawingScripts();
            NewFile(Template.GetTemplate(Template.TemplateType.Default));
            SetCurrentTool(state.currentTool);
        }
    }

    internal void NewFile(Template.TemplateDescriptor template)
    {
        state = template.state;
        state.MakeSafe();

        var anim = Animation.FromTemplate(template);

        FloodFillManager.Clear();

        if (CurrentDrawableAnimation != null)
            CurrentDrawableAnimation.Unload();

        CurrentDrawableAnimation = AnimationFactory.RuntimeAsset.GetEmpty(anim);

        player.ChangeAnimation(CurrentAnimation);
        OnAnimationChanged();
        player.GoToAndPause(0);

        state.ChangeAndNotify(() => {
            state.show3Dworld = false;
        });

        OnStateChanged?.Invoke();

        SetCurrentTool(state.currentTool);
    }

    internal void LoadFile(string guid)
    {
        var animSrc = AnimationFactory.Get(guid);
        Debug.Assert(animSrc != null);

        Debug.Log("Loading animation: " + animSrc.GUID);
        
        var animation = DoodleStudio.Animation.Clone(animSrc.Animation, keepGUID:true);

        if (CurrentDrawableAnimation != null)
            CurrentDrawableAnimation.Unload();
        
        var prevColor = state.primaryColor;
        
        CurrentDrawableAnimation = AnimationFactory.RuntimeAsset.LoadFromFile(animSrc);

        state = animation.state;
        state.MakeSafe();

        player.ChangeAnimation(CurrentAnimation);
        OnAnimationChanged();
        player.GoToAndPause(0);

        state.ChangeAndNotify(() => state.primaryColor = prevColor );
        
        OnStateChanged?.Invoke();
    }  

    override internal void AssignListeners()
    {
        state = new DrawViewState();
        state.MakeSafe();

        timeline = new DrawViewTimeline(references.draw.timeline);

        var r = references.draw;

        // Player
        player = new Player();
        player.OnPlaybackChanged += OnPlayerPlaybackChanged;
        player.OnFrameChanged += OnPlayerFrameChanged;

        Animation.OnAnimationLengthChanged += OnAnimationLengthChanged;
        Animation.OnKeyframeAdded += OnKeyframeAdded;
        Animation.OnKeyframeRemoved += OnKeyframeRemoved;

        // Undo
        var undo = new UIButton( 
            root: r.undoButton,
            tooltipLabel: "Undo",
            onClicked: () => { Undo.Doodle.PerformUndo(); }
        );
        var redo = new UIButton( 
            root: r.redoButton,
            tooltipLabel: "Redo",
            onClicked: () => { Undo.Doodle.PerformRedo(); }
        );
        System.Action undoFunc = () => {
            undo.Button.interactable = Undo.Doodle.HasUndo();
            redo.Button.interactable = Undo.Doodle.HasRedo();
        };
        Undo.Doodle.onUndoRedoStackChanged += undoFunc;
        undoFunc.Invoke();

        // Close
        var close = new UIButton( 
            root: r.closeButton,
            tooltipLabel: "Close",
            onClicked: () => { 
                var wManager = WorldStudio.WorldStudioMain.instance?.viewManager;
                if (wManager != null)
                {
                    wManager?.GetView<WorldStudio.ConfirmPopupView>().ShowConfirmOrCancel(
                        title: "Discard your animation without saving? You'll lose changes",
                        confirm: "Very sure", cancel: "Cancel",
                        onConfirm: () => {
                            wManager.CloseView<WorldStudio.DoodleStudioView>(); 
                            // wManager.GetView<WorldStudio.EditView>().SetAddState(WorldStudio.EditView.AddCycleState.Adding);
                            // this needs to be here and not in DoodleStudioView otherwise stackoverflow   
                            wManager.GetView<WorldStudio.EditView>().OnDoodleViewClosed();
                        }
                    );
                    //  wManager.CloseView<WorldStudio.DoodleStudioView>(); 
                    // // wManager.GetView<WorldStudio.EditView>().SetAddState(WorldStudio.EditView.AddCycleState.Adding);
                    // // this needs to be here and not in DoodleStudioView otherwise stackoverflow   
                    // wManager.GetView<WorldStudio.EditView>().OnDoodleViewClosed();
                }
            }
        );

        // Header
        {
            var newFile = new UIButton( root: r.file.newFile, onClicked: () => { 
                manager.OpenView<NewView>();
            });

            var loadFile = new UIButton( root: r.file.load, onClicked: () => { 
                manager.OpenView<LoadView>();
            });

            var saveFile = new UIButton( root: r.file.save, onClicked: () => {
                Debug.Assert(CurrentDrawableAnimation != null);
                if(CurrentDrawableAnimation.Animation == CurrentAnimation)
                {
                    Debug.LogWarning("Animation in drawable and player are different, is this intender?");
                }
                CurrentDrawableAnimation.SaveToFile(onComplete: (success) => {
                    if (WorldStudio.WorldStudioMain.instance)
                        WorldStudio.WorldStudioMain.instance.viewManager.OnAnimationSaved(CurrentDrawableAnimation.Animation.GUID, success);
                });
            });
        }

        // Tool
        {
        var drawTool = new UIButton(r.tools.drawTool, () => SetCurrentTool(DrawViewState.Tool.Brush), tooltipLabel: "Tool: Brush");
        var eraseTool = new UIButton(r.tools.eraseTool, () => SetCurrentTool(DrawViewState.Tool.Eraser), tooltipLabel: "Tool: Erase");
        var bucketTool = new UIButton(r.tools.bucketTool, () => SetCurrentTool(DrawViewState.Tool.Bucket), tooltipLabel: "Tool: Paint");
        var grabTool = new UIButton(r.tools.grabTool, () => SetCurrentTool(DrawViewState.Tool.Grab), tooltipLabel: "Tool: Grab");

        OnStateChanged += () =>
        {
            drawTool.SetOn(state.currentTool == DrawViewState.Tool.Brush);
            eraseTool.SetOn(state.currentTool == DrawViewState.Tool.Eraser);
            bucketTool.SetOn(state.currentTool == DrawViewState.Tool.Bucket);
            grabTool.SetOn(state.currentTool == DrawViewState.Tool.Grab);

            for(int i = 0; i < r.tools.toolboxContainer.transform.childCount; i++)
                r.tools.toolboxContainer.transform.GetChild(i).gameObject.SetActive(i == (int)(state.currentTool));
        };

        // Brush size
        for(int i = 0; i < r.brushSizeButtons.Length; i++)
        {
            int index = r.brushSizeButtons[i].transform.GetSiblingIndex();
            var but = new UIToggle(r.brushSizeButtons[i], tooltipLabel: "Brush Size");
            but.OnToggled += on => SetBrushSize(index);
            OnStateChanged += () => but.SetOn( state.GetBrushSizeIndex() == index );
        }
        OnStateChanged += () =>
        {
            var tool = state.currentTool;
            r.brushSizeGroup.interactable = tool == DrawViewState.Tool.Brush || tool == DrawViewState.Tool.Eraser || tool == DrawViewState.Tool.Grab;
        };

        // Draw Tool
        {
            var brushInk = new UIToggle(r.tools.drawToolInk,
                onToggled: on => {
                    state.ChangeAndNotify(() => state.brushToolSettings.sizeByVelocity = on);
                    WorldStudio.Tooltip.ShowOnOff("Brush Ink Mode", on);
                }
            );
            OnStateChanged += () => brushInk.SetOn( state.brushToolSettings.sizeByVelocity );

            var brushAlpha = new UIListButton(r.tools.drawToolMask,
                tooltipLabel: "Mask Type",
                options: Utils.GetEnumAmount(typeof(BrushTool.AlphaMode)),
                icons: r.tools.drawToolMaskIcons,
                onCycled: i => state.ChangeAndNotify(() => {
                    state.brushToolSettings.alphaMode = (BrushTool.AlphaMode)i;
                    WorldStudio.Tooltip.Show($"Mask Type: {WorldStudio.Tooltip.EnumLabel(state.brushToolSettings.alphaMode, BrushTool.AlphaModeLabels)}");
                })
            );
            OnStateChanged += () => brushAlpha.SetToIndex((int)state.brushToolSettings.alphaMode);
        }

        // Eraser Tool
        {
            
        }
        // Bucket Tool
        {

            var floodType = new UIListButton(r.tools.bucketToolEffect,
                tooltipLabel: "Paint Mode",
                options: Utils.GetEnumAmount(typeof(BucketTool.FloodType)),
                icons: r.tools.bucketToolEffectIcons,
                onCycled: i => state.ChangeAndNotify(() => {
                    state.bucketToolSettings.floodType = (BucketTool.FloodType)i;
                    WorldStudio.Tooltip.Show($"Paint Mode: {WorldStudio.Tooltip.EnumLabel(state.bucketToolSettings.floodType, BucketTool.FloodTypeLabels)}");
                })
            );
            OnStateChanged += () => floodType.SetToIndex((int)state.bucketToolSettings.floodType);

            var rainbow = new UIToggle(r.tools.bucketToolRainbow,
                tooltipLabel: "Paint Rainbows",
                onToggled: on => state.ChangeAndNotify(() => {
                    state.bucketToolSettings.rainbow = on;
                    WorldStudio.Tooltip.ShowOnOff("Paint Rainbows", on);
                })
            );
            OnStateChanged += () => rainbow.SetOn( state.bucketToolSettings.rainbow );
        }
        // Grab Tool
        {
            var grabMode = new UIListButton(r.tools.grabToolEffect,
                tooltipLabel: "Grab Effect",
                options: Utils.GetEnumAmount(typeof(GrabTool.GrabMode)),
                icons: r.tools.grabToolEffectIcons,
                onCycled: i => state.ChangeAndNotify(() => {
                    state.grabToolSettings.grabMode = (GrabTool.GrabMode)i;
                    WorldStudio.Tooltip.Show($"Grab Mode: {WorldStudio.Tooltip.EnumLabel(state.grabToolSettings.grabMode, GrabTool.GrabModeLabels)}");
                })
            );
            OnStateChanged += () => grabMode.SetToIndex((int)state.grabToolSettings.grabMode);

        }
        }

        // Color
        {
            OnStateChanged += () => {
                r.color.containerGroup.interactable = state.currentTool == DrawViewState.Tool.Brush || state.currentTool == DrawViewState.Tool.Bucket;
                r.color.containerGroup.alpha = r.color.containerGroup.interactable ? 1 : .45f;
            };
            // Picker
            OnStateChanged += () => {
                r.color.picker.GetComponent<Image>().color = state.primaryColor;
                r.color.pickerScript.SetColorWithoutNotify(state.primaryColor);
            };
            r.color.pickerScript.onColorChanged += (col) => {
                state.ChangeAndNotify(() => state.primaryColor = col);
            };
            var pickerOpen = new UIButton(
                root: r.color.picker, 
                tooltipLabel: "Open Color Picker",
                onClicked: () => {
                    r.color.pickerPopup.SetActive(!r.color.pickerPopup.activeSelf);
            });
            var pickerClose = new UIButton(
                root: r.color.pickerCloseButton, 
                tooltipLabel: "Close Color Picker",
                onClicked: () => {
                    r.color.pickerPopup.SetActive(false);
            });
            r.color.pickerPopup.SetActive(false);

            // Swatches
            var swatchButtons = new List<UISwatchButton>();
            for(int i = 0; i < r.color.grid.Length; i++)
            {
                DoodleStudioWorld.WorldStudio.ProjectFactory.CurrentEditable.Project.GetSwatchSafe(i, out var c);
                
                var swatchBut = new UISwatchButton(r.color.grid[i], c);
                int si = i;
                swatchBut.OnClicked += col => {
                    state.ChangeAndNotify(() => {
                    if (!r.color.pickerPopup.activeSelf)
                    {
                        state.primaryColor = col;
                    } else {
                        ProjectFactory.CurrentEditable.Project.SetSwatch(si, r.color.pickerScript.color);
                    }
                    });
                };
                swatchButtons.Add(swatchBut);
            }
            OnStateChanged += () => {
                for(int i = 0; i < swatchButtons.Count; i++)
                {
                    var b = ProjectFactory.CurrentEditable.Project.GetSwatchSafe(i, out var c);
                    swatchButtons[i].AssignColor(c);
                }
            };

            // Checkerboard button
            var checkerboard = new UIToggle(r.color.darkCheckerboard,
                tooltipLabel: "Background Color",
                onToggled: on => state.ChangeAndNotify(() => { state.darkCheckerboard = on; WorldStudio.Tooltip.ShowOnOff("Dark Checkerboard", on);})
            );
            OnStateChanged += () => {
                checkerboard.SetOn( state.darkCheckerboard );
                r.drawing.checkerboard.color = state.darkCheckerboard ? Colors.DRAWING_CHECKERBOARD_DARK.color : Colors.DRAWING_CHECKERBOARD_LIGHT.color;
            };

            // Turtle
            OnStateChanged += () => {
                r.color.turtleBackground.GetComponent<Image>().color = state.darkCheckerboard ? Color.black : Color.white;
                r.color.turtleForeground.GetComponent<Image>().color = state.primaryColor;
            };
        }

        // Footer
        {
            var onionSkin = new UIToggle(r.footer.onionSkin,
                tooltipLabel: "Onion Skin",
                // options: Utils.GetEnumAmount(typeof(DrawViewState.OnionSkinMode)),
                // icons: null,
                // onCycled: i => state.ChangeAndNotify(() => state.onionSkinMode = (DrawViewState.OnionSkinMode)i)
                onToggled: on => state.ChangeAndNotify(() => {
                    state.onionSkinMode = on ? DrawViewState.OnionSkinMode.ThreeFramesForwardBack : DrawViewState.OnionSkinMode.None;
                    WorldStudio.Tooltip.ShowOnOff("Onion Skin", on);
                })
            );
            OnStateChanged += () => {
                onionSkin.SetToIndex((int)state.onionSkinMode);
                // OnSetOnionSkin();
                UpdateDrawingScripts();
            };

            var symmetry = new UIListButton(r.footer.symmetry,
                tooltipLabel: "Symmetry",
                options: Utils.GetEnumAmount(typeof(DrawViewState.SymmetryMode)),
                icons: r.footer.symmetryIcons,
                onCycled: i => state.ChangeAndNotify(() => {
                    state.symmetryMode = (DrawViewState.SymmetryMode)i;
                    WorldStudio.Tooltip.Show($"Symmetry: {WorldStudio.Tooltip.EnumLabel(state.symmetryMode, DrawViewState.SymmetryModeLabels)}");
                })
            );
            OnStateChanged += () => symmetry.SetToIndex((int)state.symmetryMode);

            var pattern = new UIListButton(r.footer.pattern,
                tooltipLabel: "Pattern Mode",
                options: Utils.GetEnumAmount(typeof(DrawViewState.PatternMode)),
                icons: r.footer.patternIcons,
                onCycled: i => state.ChangeAndNotify(() => {
                    state.patternMode = (DrawViewState.PatternMode)i;
                    WorldStudio.Tooltip.Show($"Pattern Mode: {WorldStudio.Tooltip.EnumLabel(state.patternMode, DrawViewState.PatternModeLabels)}");
                })
            );
            OnStateChanged += () => {
                pattern.SetToIndex((int)state.patternMode);
                OnPatternModeChanged();
            };

            // var refImg = new UIListButton(r.footer.referenceImg,
            //     options: Utils.GetEnumAmount(typeof(DrawViewState.ReferenceImageMode)),
            //     icons: null,
            //     onCycled: i => state.ChangeAndNotify(() => state.referenceImageMode = (DrawViewState.ReferenceImageMode)i)
            // );
            // OnStateChanged += () => refImg.SetToIndex((int)state.referenceImageMode);
            var refImg = new UIButton(r.footer.referenceImg,
                tooltipLabel: "Add Image",
                onClicked: () => {
                    // FileIO.OpenFilePicker(FileIO.AssetType.ExternalImage, 
                    System.Action<string> imgOp = (path) => {
                        if (string.IsNullOrEmpty(path))
                        {
                            // cancelled op
                            return;
                        }
                        if (CurrentDrawableAnimation.TryGetEditableFrame(player.CurrentKeyframe, out var frame))
                        {
                            CurrentDrawableAnimation.RegisterUndo(Undo.Doodle, player.CurrentKeyframe, label: "Load Reference Image");
                            
                            var tex = new Texture2D(2,2);
                            FileIO.LoadTexture(path, ref tex);
                            frame.textureCPU.Stamp(tex);
                            Texture2D.Destroy(tex);
                        }
                    };
                    if (Application.isMobilePlatform)
                        FileIO.OpenPhotoPicker(imgOp);
                    else
                        FileIO.OpenFilePicker(FileIO.AssetType.ExternalImage, imgOp);

                }
            );

            var camAvailable = NativeCamera.DeviceHasCamera();
            r.footer.mobileCamera.SetActive(camAvailable);
            if (camAvailable)
            {
                var cam = new UIButton(r.footer.mobileCamera,
                    onClicked: () => {
                        if (NativeCamera.IsCameraBusy())
                            return;
                        
                        NativeCamera.TakePicture(
                            callback: (path) => {
                                if (string.IsNullOrEmpty(path))
                                {
                                    // Cancelled
                                    return;
                                }
                                var tex = NativeCamera.LoadImageAtPath(path,
                                    maxSize: CurrentAnimation.Height, 
                                    generateMipmaps: false,
                                    markTextureNonReadable: false,
                                    linearColorSpace: false
                                );
                                if (tex && CurrentDrawableAnimation.TryGetEditableFrame(player.CurrentKeyframe, out var frame))
                                {
                                    CurrentDrawableAnimation.RegisterUndo(Undo.Doodle, player.CurrentKeyframe, label: "Add camera image");
                                    frame.textureCPU.Stamp(tex);
                                    Texture2D.Destroy(tex);
                                }

                            }, CurrentAnimation.Height,
                            saveAsJPEG: false,
                            preferredCamera: NativeCamera.PreferredCamera.Rear
                        );
                    }
                );
            }

            var flip = new UIButton(r.footer.flip, 
                tooltipLabel: "Flip",
                onClicked: () => { 
                AnimationFactory.RuntimeAsset.EditableFrame frame;
                if (AnimationFactory.USE_CPU_DRAWING)
                {
                    if (CurrentDrawableAnimation.TryGetEditableFrame(player.CurrentKeyframe, out frame))
                    {
                        DrawingCPU.Flip(state, CurrentDrawableAnimation, frame.textureCPU, bAll: false, bVertical: false);
                        CurrentDrawableAnimation.RegisterUndo(Undo.Doodle, player.CurrentKeyframe, label: "Flip");
                        WorldStudio.Tooltip.Show("Flipped Image");
                    }
                }
                else
                {
                    Debug.LogWarning("Flip not implemented on GPU textures");
                }
            });
            // var settings = new UIButton(r.footer.settings, 
            //     onClicked: () => manager.OpenView<PreferencesView>()
            // );
            var animSettings = new UIButton(r.footer.animSettings, 
                tooltipLabel: "Animation Settings",
                onClicked: () => manager.OpenView<AnimSettingsView>()
            );
        }


        // Timeline
        {
            // var rec = new UIButton(r.timeline.rec,
            //     onClicked: () => player.ToggleRecMode();
            // );
            var play = new UIButton(r.timeline.play,
                tooltipLabel: "Play/Pause",
                onClicked: () => TogglePlay()
            );
            player.OnPlaybackChanged += playing => {
                play.buttonFace.sprite = !playing ? r.timeline.icons.play : r.timeline.icons.pause;
            };
            var adv = new UIButton(r.timeline.advance,
                tooltipLabel: "Advance Frame",
                onClicked: () => player.AdvanceFrame()
            );

            var speedOptions = new Playback.FramesPerSecond[]{
                Playback.FramesPerSecond.Slow,
                Playback.FramesPerSecond.Normal,
                Playback.FramesPerSecond.Fast
            };
            Debug.Assert(speedOptions.Length == r.timeline.icons.speed.Length);
            var speed = new UIListButton(r.timeline.speed,
                tooltipLabel: "Animation Speed",
                options: speedOptions.Length,
                icons: r.timeline.icons.speed,
                onCycled: i => state.ChangeAndNotify(() => {
                    CurrentAnimation.SetFramesPerSecond((int)speedOptions[i]);
                    WorldStudio.Tooltip.Show($"Speed: {WorldStudio.Tooltip.EnumLabel((Playback.FramesPerSecond)CurrentAnimation.FramesPerSecond, Playback.FramesPerSecondLabels)}");
                })
            );
            speed.alwaysOn = true;
            OnStateChanged += () => speed.SetToIndex(System.Array.IndexOf(speedOptions, (Playback.FramesPerSecond)CurrentAnimation.FramesPerSecond));

            var playbackOptions = new Playback.PlaybackMode[]{
                Playback.PlaybackMode.Loop,
                Playback.PlaybackMode.LoopBackAndForth
            };
            Debug.Assert(playbackOptions.Length == r.timeline.icons.playbackMode.Length);
            var playbackMode = new UIListButton(r.timeline.loop,
                tooltipLabel: "Loop Type",
                options: playbackOptions.Length,
                icons: r.timeline.icons.playbackMode,
                onCycled: i => state.ChangeAndNotify(() => {
                    CurrentAnimation.SetPlaybackMode(playbackOptions[i]);
                    WorldStudio.Tooltip.Show($"Loop: {WorldStudio.Tooltip.EnumLabel(playbackOptions[i], Playback.PlaybackModeLabels)}");
                })
            );
            playbackMode.alwaysOn = true;
            OnStateChanged += () => playbackMode.SetToIndex(System.Array.IndexOf(playbackOptions, CurrentAnimation.PlayBackMode));

            // TODO: move animation editing somewhere else
            var add = new UIButton(r.timeline.addFrame,
                onClicked: AddKeyframe,
                tooltipLabel: "Add Keyframe"
            );

            var remove = new UIButton(r.timeline.removeFrame,
                onClicked: () => {
                    var prevFrame = player.CurrentFrame;
                    CurrentAnimation.RemoveKeyframe(player.CurrentKeyframe);
                    // TODO: maybe if we're at the end of a long keyframe, and next to a short keyframe and when we delete the new playhead at the same position means we moved more than one keyframe, we should clamp to the kf right of the original
                    // player.GoToAndPause(Mathf.Clamp(prevFrame, 0, player.Animation.LengthInFrames - 1));
                    player.CurrentFrame = Mathf.Clamp(prevFrame, 0, player.Animation.LengthInFrames - 1);
                },
                tooltipLabel: "Remove Keyframe"
            );

            var addLength = new UIButton(r.timeline.longerFrame,
                onClicked: () => CurrentAnimation.IncreaseKeyframeLength(player.CurrentKeyframe),
                tooltipLabel: "Make Keyframe Longer"
            );
            var removeLength = new UIButton(r.timeline.shorterFrame,
                onClicked: () => CurrentAnimation.DecreaseKeyframeLength(player.CurrentKeyframe),
                tooltipLabel: "Make Keyframe Shorter"
            );
            var duplicate = new UIButton(r.timeline.duplicateFrame,
                onClicked: () => {
                    var prevKeyframe = player.CurrentKeyframe;
                    CurrentAnimation.DuplicateKeyframe(player.CurrentKeyframe);
                    player.GoToAndPause(prevKeyframe + 1);
                },
                tooltipLabel: "Duplicate Keyframe"
            );
            var moveLeft = new UIButton(r.timeline.moveFrameLeft,
                onClicked: () => {
                    var prevKeyframe = player.CurrentKeyframe;
                    CurrentAnimation.MoveKeyframe(player.CurrentKeyframe, -1);
                    if (prevKeyframe > 0)
                        player.GoToAndPause(prevKeyframe - 1);
                },
                tooltipLabel: "Move Keyframe Left"
            );
            var moveRight = new UIButton(r.timeline.moveFrameRight,
                onClicked: () => {
                    var prevKeyframe = player.CurrentKeyframe;
                    CurrentAnimation.MoveKeyframe(player.CurrentKeyframe, 1);
                    if (prevKeyframe < CurrentAnimation.LengthInKeyframes - 1)
                        player.GoToAndPause(prevKeyframe + 1);
                },
                tooltipLabel: "Move Keyframe Right"
            );

            var multiframe = new UIToggle(r.timeline.multiframe,
                tooltipLabel: "Edit All Frames at Once",
                onToggled: b => {
                    state.ChangeAndNotify(() => {
                        state.editAllFrames = b;
                        WorldStudio.Tooltip.ShowOnOff("Edit All Frames", b);
                    });
                    UpdateDrawingScripts();
                }
            );
            OnStateChanged += () => multiframe.SetOn(state.editAllFrames);

            var scrub = r.timeline.scrub.GetComponent<TimelineScrubArea>();
            scrub.OnScrubStart += x => {
                var frames = timeline.GetTimelineVisibleFrames(CurrentAnimation.LengthInFrames);
                int i = Mathf.FloorToInt(x * frames);
                i = Mathf.Clamp(i, 0, CurrentAnimation.LengthInFrames - 1);
                player.GoToAndPause(i);

                // OnSetOnionSkin(scrubbingTimeline: true);
                UpdateDrawingScripts();

            };
            scrub.OnScrub += (x, delta) => {
                var frames = timeline.GetTimelineVisibleFrames(CurrentAnimation.LengthInFrames);
                int i = Mathf.FloorToInt(x * frames);
                i = Mathf.Clamp(i, 0, CurrentAnimation.LengthInFrames - 1);
                player.GoToAndPause(i);
            };
            scrub.OnScrubEnd += () => {
                // OnSetOnionSkin(scrubbingTimeline: false);
                UpdateDrawingScripts();
            };
        }

        references.draw.drawing.inputHandler.onTouchDown += (touch) => {

            CurrentDrawableAnimation.RegisterUndo(
                Undo.Doodle, 
                storeEntireAnimation: true,
                keyframeIndex: Player.CurrentKeyframe, 
                label: "Draw"
            );

            drawingState.OnStartedDrawing(fingerId: touch.fingerId);
            drawingState.Draw(
                fingerId: touch.fingerId, posPrevious: touch.posPrevious, posLast: touch.posLast,
                state: State, animSrc: CurrentDrawableAnimation,
                keyframe: Player.CurrentKeyframe, 
                mouseDown: true
            );
        };
        references.draw.drawing.inputHandler.onTouchMove += (touch) => {
            drawingState.Draw(
                fingerId: touch.fingerId, posPrevious: touch.posPrevious, posLast: touch.posLast,
                state: State, animSrc: CurrentDrawableAnimation,
                keyframe: Player.CurrentKeyframe, 
                mouseDown: true
            );
        };
        references.draw.drawing.inputHandler.onTouchUp += (touch) => {
            drawingState.OnStoppedDrawing(
                fingerId: touch.fingerId,
                out var drewOnMultipleFrames
            );

            CurrentDrawableAnimation.PushUndo();
        };

        // World editing
        if (WorldStudio.WorldStudioMain.instance)
        {
            var editor = ((WorldStudio.ViewReferences)WorldStudio.WorldStudioMain.instance.viewManager.references).doodlestudio.editor;
            var finish = new UIButton( root: r.finishDrawing,
                tooltipLabel: "Finish Drawing",
                onClicked: () => {
                    if (CurrentDrawableAnimation == null)
                        return;
                    
                    CurrentDrawableAnimation.SaveToFile(onComplete: (success) => {
                        
                        var wm = WorldStudio.WorldStudioMain.instance;
                        wm.viewManager.OnAnimationSaved(CurrentDrawableAnimation.Animation.GUID, success);

                        if (state.isDialogEditing)
                        {
                            wm.viewManager.GetView<WorldStudio.EditView>().SaveDialogBubble(
                                state.dialogEditing.dialogGUID, state.dialogEditing.timelinePosition, CurrentDrawableAnimation.GUID
                            );
                        }
                        
                    });
                }
            );
            var place = new UIButton( root: r.placeDrawing,
                tooltipLabel: "Place Drawing",
                onClicked: () => {
                    // editor.PlaceDrawing();
                    // manager.CloseView<WorldStudio.DoodleStudioView>();
                    // manager.OpenView<WorldStudio.EditView>();
                    if (CurrentDrawableAnimation == null)
                        return;
                    CurrentDrawableAnimation.SaveToFile(onComplete: (success) => {
                        editor.PlaceDrawing();
                        var m = WorldStudio.WorldStudioMain.instance.viewManager;
                        m.CloseView<WorldStudio.DoodleStudioView>();
                        m.OpenView<WorldStudio.EditView>();
                        m.GetView<WorldStudio.EditView>().OnDoodleViewClosed(CurrentDrawableAnimation.GUID);
                        WorldStudio.Tooltip.Show("Drawing Placed in the World");
                    });
                }
            );
            OnStateChanged += () => {
                r.placeDrawing.SetActive(state.show3Dworld && !state.isDialogEditing);
            };

            var slider = r.slider.GetComponent<Slider>();
            slider.value = editor.distance;
            slider.onValueChanged.AddListener(v => editor.SetDistance(v));

            slider.gameObject.SetActive(false);

            var worldDrawing = new UIToggle( root: r.worldDrawing,
                tooltipLabel: "Preview",
                onToggled: (bool on) => {
                    state.ChangeAndNotify(() => state.show3Dworld = on);
                    WorldStudio.Tooltip.ShowOnOff("Draw in the world", on);
                }
            );
            OnStateChanged += () => {
                SetGUIDrawingVisible(!state.show3Dworld);
                worldDrawing.SetOn(state.show3Dworld);
                r.slider.SetActive(state.show3Dworld && !state.isDialogEditing);
                r.color.darkCheckerboard.GetComponentInChildren<Button>().interactable = !state.show3Dworld;

                editor.SetWorldDrawing(state.show3Dworld);
                // if (state.isDialogEditing)
                editor.SetToMinimumDistance();
                // else
                //     editor.SetDistance(slider.value);

                r.drawing.drawingArea.gameObject.SetActive(!state.show3Dworld);

                r.drawing.inputHandler.gameObject.SetActive(!state.show3Dworld);
            };
        }

        DoodleStudioMain.OnUpdate += () => {
            if (!open)
                return;

            if (player.Playing)
            {
                player.Update(Time.deltaTime, Time.time);
                UpdateTimeline();

            }
            
            if (!Application.isMobilePlatform)
            {

                // clone
                if (Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.D))
                {
                    CurrentDrawableAnimation.Clone();
                    CurrentDrawableAnimation.SaveToFile(onComplete: (success) => {
                        if (WorldStudio.WorldStudioMain.instance)
                            WorldStudio.WorldStudioMain.instance.viewManager.OnAnimationSaved(CurrentDrawableAnimation.Animation.GUID, success);
                    });
                    return;
                }

                if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.Comma))
                    player.PreviousFrame();
                if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.Period))
                    player.AdvanceFrame();
                
                if (Input.GetKeyDown(KeyCode.Space))
                    TogglePlay();
                    
                if (!player.Playing)
                {
                    if (Input.GetKeyDown(KeyCode.F6))
                    {
                        AddKeyframe();
                    }
                    if (Input.GetKeyDown(KeyCode.F5))
                    {
                        CurrentAnimation.IncreaseKeyframeLength(player.CurrentKeyframe);
                    }
                    if (Input.GetKeyDown(KeyCode.B))
                        SetCurrentTool(DrawViewState.Tool.Brush);
                    if (Input.GetKeyDown(KeyCode.G))
                        SetCurrentTool(DrawViewState.Tool.Bucket);
                    if (Input.GetKeyDown(KeyCode.E))
                        SetCurrentTool(DrawViewState.Tool.Eraser);
                    if (Input.GetKeyDown(KeyCode.S))
                        SetCurrentTool(DrawViewState.Tool.Grab);
                    
                    if (Input.GetKeyDown(KeyCode.Alpha1))
                        SetBrushSize(0);
                    if (Input.GetKeyDown(KeyCode.Alpha2))
                        SetBrushSize(1);
                    if (Input.GetKeyDown(KeyCode.Alpha3))
                        SetBrushSize(2);
                    if (Input.GetKeyDown(KeyCode.Alpha4))
                        SetBrushSize(3);
                    if (Input.GetKeyDown(KeyCode.Alpha5))
                        SetBrushSize(4);
                }

                
                if (Input.GetKey(KeyCode.LeftControl) && Input.GetKey(KeyCode.LeftShift) && Input.GetKeyDown(KeyCode.Z))
                {
                    Undo.Doodle.PerformRedo();
                }
                else if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.Z))
                {
                    Undo.Doodle.PerformUndo();
                }

            }
            UpdateDrawingScripts();

            FloodFillManager.Update();

            debugAnimation = CurrentAnimation;
        };

        DrawViewState.OnChanged += () => { OnStateChanged?.Invoke(); };
    }

    override internal void OnClose()
    {
        manager.CloseView<DebugMassAnimSettingsEditView>();
    }

    #endregion

    #region Callbacks
    
    // Player
    void OnPlayerPlaybackChanged(bool bPlaying)
    {
        UpdateTimeline();
    }
    void OnPlayerFrameChanged(int frame)
    {
        UpdateTimeline();
        UpdateDrawingScripts();
        
        FloodFillManager.Clear();
    }
    void OnKeyframeAdded(Animation animation, int i)
    {
        if( animation != CurrentAnimation )
            return;

        player.GoToAndPause(player.GetTimelineFrameForKeyframe(i));
    }
    void OnKeyframeRemoved(Animation animation, int i)
    {
        if( animation != CurrentAnimation )
            return;

        FloodFillManager.OnKeyframeRemoved();

        if (animation.LengthInKeyframes > 0)
            player.GoToAndPause(player.GetTimelineFrameForKeyframe(Mathf.Clamp(i, 0, animation.LengthInKeyframes - 1)));
    }
    void OnAnimationLengthChanged(Animation animation)
    {
        if( animation != CurrentAnimation )
            return;
        
        OnAnimationChanged();
    }
    void OnAnimationChanged()
    {
        Undo.Doodle.Clear();

        timeline.CreateTimelineThumbnails(this);

        EnsureDrawingScripts();
        UpdateDrawingScripts();

        references.draw.drawing.drawingAreaFitter.aspectRatio = CurrentAnimation.Aspect;
    }

    #endregion

    #region Timeline

    void UpdateTimeline()
    {
        timeline.Update(this);
    }

    void AddKeyframe()
    {
        var newIndex = CurrentAnimation.AddKeyframe(player.CurrentKeyframe + 1);
        player.CurrentFrame = player.GetTimelineFrameForKeyframe(newIndex);
    }

    void TogglePlay()
    {
        if (!player.Playing)
        {
            _frameWhenHitPlay = player.CurrentFrame;
            player.Play();
        } else {
            player.GoToAndPause(_frameWhenHitPlay);
        }
    }

    #endregion

    #region Drawing

    List<DrawingInfo> drawingScripts;
    struct DrawingInfo
    {
        // public UIDrawable drawable;
        public GameObject gameObject;
        public RawImage image;
        public CanvasGroup canvasGroup;

        public bool IsValid { get { return gameObject != null; }}

        public static DrawingInfo  FromObject(GameObject obj)
        {
            return new DrawingInfo() 
            {
                gameObject = obj,
                // drawable = obj.GetComponentInChildren<UIDrawable>(),
                canvasGroup = obj.GetComponent<CanvasGroup>(),
                image = obj.GetComponentInChildren<RawImage>(),
            };
        }

        public void OnDestroy()
        {
            GameObject.Destroy(gameObject);
        }
    }

    void RegisterUndo()
    {
        
    }

    // TODO: wrote high
    void CreateDrawingScripts()
    {
        var prefab = references.draw.drawing.drawablePrefab;
        var container = references.draw.drawing.drawablesContainer;

        container.transform.DestroyAllChildren();

        prefab.gameObject.SetActive(false);

        drawingScripts = new List<DrawingInfo>();

        for(int i = 0; i < 10; i++)
        {
            SpawnDrawingScript();
        }
    }

    void EnsureDrawingScripts()
    {
        // Ensure there are enough scripts to fit the new timeline
        while (drawingScripts.Count < CurrentAnimation.keyframes.Count)
        {
            SpawnDrawingScript();
        }
    }

    // TODO: wrote high
    void SpawnDrawingScript(int insertAt = -1)
    {
        var prefab = references.draw.drawing.drawablePrefab;
        var container = references.draw.drawing.drawablesContainer;
        
        var script = GameObject.Instantiate(prefab, container);
        script.hideFlags = HideFlags.DontSave;
        script.transform.transform.ResetTRS();

        if (insertAt < 0)
            drawingScripts.Add(DrawingInfo.FromObject(script.gameObject));
        else
            drawingScripts.Insert
            (insertAt, DrawingInfo.FromObject(script.gameObject));
    }

    void UpdateDrawingScripts()
    {
        if (drawingScripts == null) return;

        if (
            !open || 
            manager.GetView<AnimSettingsView>().open ||
            manager.GetView<PreferencesView>().open
        )
            return;

        // pattern mode
        bool repeatX = state.patternMode == DrawViewState.PatternMode.HorizontalAndVertical || state.patternMode == DrawViewState.PatternMode.Horizontal;
        bool repeatY = state.patternMode == DrawViewState.PatternMode.HorizontalAndVertical || state.patternMode == DrawViewState.PatternMode.Vertical;

        var uvRect = new Rect(
            repeatX ? 0.5f : 0,
            repeatY ? 0.5f : 0,
            repeatX ? PATTERN_REPETITIONS : 1,
            repeatY ? PATTERN_REPETITIONS : 1
        );
        var localScale =  new Vector3(
            repeatX ? PATTERN_REPETITIONS : 1,
            repeatY ? PATTERN_REPETITIONS : 1,
            1
        );

        for(int i = 0; i < drawingScripts.Count; i++)
        {
            if (!drawingScripts[i].IsValid)
                continue;

            var alpha = GetKeyframeAlpha(i);
            var active = alpha > 0 && i < CurrentDrawableAnimation.EditableFramesCount;

            drawingScripts[i].gameObject.SetActive(active);
            
            if (active)
            {
                drawingScripts[i].canvasGroup.alpha = alpha;
                drawingScripts[i].canvasGroup.interactable = i == player.CurrentKeyframe;

                drawingScripts[i].image.uvRect = uvRect;
                drawingScripts[i].image.transform.localScale = localScale;

                if (CurrentDrawableAnimation.TryGetEditableFrame(i, out var frame))
                    drawingScripts[i].image.texture = frame.Texture;

            }

        } 
    }
    
    float GetKeyframeAlpha( int keyframe, bool scrubbingTimeline = false )
    {
        if (player.Playing)
            return keyframe == player.CurrentKeyframe ? 1 : 0;

        var onionModeOn = state.onionSkinMode != DrawViewState.OnionSkinMode.None || state.editAllFrames;
        var keyframes = CurrentAnimation.keyframes.Count;
        
        var drawOnionSkin = onionModeOn && !scrubbingTimeline && keyframes > 1;

        float alpha = 0;
        if (keyframe == player.CurrentKeyframe)
            alpha = 1;
        
        if (drawOnionSkin)
        {
            if ( keyframes > 2 && keyframe == GetOnionSkinFrameAt(-2) )
                alpha = .05f;
            else if ( keyframe == GetOnionSkinFrameAt(-1) )
                alpha = .4f;
            else if ( keyframe == GetOnionSkinFrameAt(1) )
                alpha = .2f;
        }
        if (keyframe != player.CurrentKeyframe && state.editAllFrames)
            alpha = 0.5f;

        return alpha;
    }

    int GetOnionSkinFrameAt(int delta)
    {
        int pos = player.CurrentFrame + delta;
        if (pos < 0) pos += CurrentAnimation.LengthInKeyframes;
        if (pos > CurrentAnimation.LengthInKeyframes) pos -= CurrentAnimation.LengthInKeyframes;
        return pos;
    }

    #endregion

    // TODO: could be moved to DrawViewState
    void SetBrushSize(int index)
    {
        var size = index;
        switch(state.currentTool)
        {
            case DrawViewState.Tool.Brush:
            state.ChangeAndNotify(() => state.brushToolSettings.brushSize = size);
            break;
            case DrawViewState.Tool.Eraser:
            state.ChangeAndNotify(() => state.eraserToolSettings.brushSize = size);
            break;
            case DrawViewState.Tool.Grab:
            state.ChangeAndNotify(() => state.grabToolSettings.brushSize = size);
            break;
        }
    }

    void SetCurrentTool(DrawViewState.Tool tool)
    {
        state.ChangeAndNotify(() => state.currentTool = tool);
    }

    // TODO: move somewhere
    internal void SetGUIDrawingVisible(bool visible)
    {
        references.draw.drawing.drawablesContainer.GetComponent<CanvasGroup>().alpha = visible ? 1 : 0;
        references.draw.drawing.checkerboard.enabled = visible;
        // references.draw.drawing.canvasBackground.SetActive(visible);
    }

    const int PATTERN_REPETITIONS = 4;

    void OnPatternModeChanged()
    {
        DrawViewState.PatternMode patternMode = state.patternMode;
        var patternModeOn = patternMode != DrawViewState.PatternMode.Disabled;

        var r = references.draw.drawing;
        r.canvasMask.enabled = !patternModeOn;

        bool repeatX = patternMode == DrawViewState.PatternMode.HorizontalAndVertical || patternMode == DrawViewState.PatternMode.Horizontal;
        bool repeatY = patternMode == DrawViewState.PatternMode.HorizontalAndVertical || patternMode == DrawViewState.PatternMode.Vertical;
        
        var aspect = CurrentDrawableAnimation.Animation.Aspect;

        float zoom = 1;
        if (repeatX && !repeatY)
            zoom = 0.8f;
        else if (repeatY)
            zoom = 0.6f;

        r.drawingArea.transform.localScale = Vector3.one * zoom;

        r.checkerboard.uvRect = new Rect(
            repeatX ? 0.5f : 0,
            repeatY ? 0.5f : 0,
            (repeatX ? PATTERN_REPETITIONS : 1) * 8 * aspect,
            (repeatY ? PATTERN_REPETITIONS : 1) * 8
        );
        r.checkerboard.transform.localScale = new Vector3(
            repeatX ? PATTERN_REPETITIONS : 1,
            repeatY ? PATTERN_REPETITIONS : 1,
            1
        );

        UpdateDrawingScripts();
    }
    
    /// <summary>
    /// Returns the position of the drawing window in viewport coordinates.
    /// </summary>    
    internal Vector2 GetViewportCenter()
    {
        var corners = ViewUtils.v3corners;
        var rt = references.draw.drawing.drawingArea.GetComponent<RectTransform>();
        rt.GetWorldCorners(corners);
        Vector3 center = (corners[0] + corners[2]) / 2f;
        var p = RectTransformUtility.WorldToScreenPoint(null, center);
        // TODO: account for portrait mode
        p.x /= Screen.width;
        p.y /= Screen.height;
        // p.y = 1-p.y;
        return p;
    }
    /// <summary>
    /// Returns the height of the drawing window.
    /// </summary> 
    internal float GetViewportHeight()
    {
        var corners = ViewUtils.v3corners;
        var rt = references.draw.drawing.drawingArea.GetComponent<RectTransform>();
        rt.GetWorldCorners(corners);
        float height = Vector3.Distance(corners[0], corners[1]);
        float screenHeight = Screen.height;
        float viewportHeight = height / screenHeight;
        return viewportHeight;
    }

    /// <summary>
    /// Returns the aspect ratio of the drawing window.
    /// </summary>    
    internal float GetViewportAspect()
    {
        return CurrentAnimation.Aspect;
    }

    // TODO: Temporary
    // internal void GetDrawables(ref List<UIDrawable> drawables)
    // {
    //     if( drawables == null )
    //         drawables = new List<UIDrawable>();
    //     drawables.Clear();

    //     for(int i = 0; i < CurrentAnimation.LengthInKeyframes; i++)
    //     {
    //         if (drawingScripts[i].IsValid)
    //             drawables.Add(drawingScripts[i].drawable);
    //     }
    // }

    internal void EditAnimation(string animGUID, bool showIn3DWorld = false)
    {
        LoadFile(animGUID);

        state.ChangeAndNotify(() => {
            state.show3Dworld = showIn3DWorld;
        });
    }
    internal void EditDialogBubble(string dialogGUID, int timelinePosition, string contentAnimGUID)
    {
        if (string.IsNullOrEmpty(contentAnimGUID))
        {
            NewFile(DoodleStudio.Template.GetTemplate(DoodleStudio.Template.TemplateType.DialogBubble));
            CurrentDrawableAnimation.Animation.settings.AddTag(Tags.TAG_BUBBLECONTENT);
        }
        else
        {
            LoadFile(contentAnimGUID);
        }
        state.ChangeAndNotify(() => {
            state.dialogEditing = new DrawViewState.DialogEditing() {
                dialogGUID = dialogGUID,
                timelinePosition = timelinePosition
            };
            state.show3Dworld = true;
        });
    }

}
}