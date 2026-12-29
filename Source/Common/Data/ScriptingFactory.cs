using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;

namespace DoodleStudioWorld
{
public static class ScriptingFactory
{
    [System.Serializable]
    public class ScriptEvent
    {
        public enum ScriptEventType { None, Action, Check }
        public ScriptEventType Type { 
            get { return (ScriptEventType)data.v_eventType; }
            set { data.v_eventType = (int)value; }
        }

        public ScriptData data;

        [System.Serializable]
        public struct ScriptData
        {
            public int v_eventType;
            public string v_str1;
            public string v_str2;
            public string v_str3;
            public string v_str4;
            public string v_str5;
            public string v_str6;
            public string v_str7;
            public string v_str8;
            public string v_str9;
            public string v_str10;
            public bool v_bool1;
            public float v_float1;
            public int v_int1;
            public int v_int2;
        }

        public ScriptEvent()
        {
            Type = ScriptEventType.None;
        }

        public void Perform(Script parent, out bool result) {

            switch(Type)
            {
                case ScriptEventType.Action:
                    ScriptAction.Perform(this, parent, out result);
                break;
                case ScriptEventType.Check:
                    ScriptCheck.Perform(this, parent, out result);
                break;
            }
            result = false;
        }
    }

    public class ScriptAction
    {
        public static ScriptEvent New()
        {
            var e = new ScriptEvent();
            e.Type = ScriptEvent.ScriptEventType.Action;
            return e;
        }

        public enum ActionType { None, 
            ShowDialogBubble, 
            CloseDialogBubble, 
            TriggerScript, 
            ChangeSticker, 
            ChangeCharacter
        }
        public struct ShowDialogBubble
        {
            [System.Serializable]
            public enum Position { Undefined, Left, Right, Center }
            [System.Serializable]
            public enum Type { Drawing, Text }

            public static ScriptEvent New(
                string dialogGUID, Type type, Position position, string bubbleGUID, string contentGUID, string contentText, string characterGUID)
            {
                var a = ScriptAction.New();
                a.data.v_int1 = (int)ActionType.ShowDialogBubble;
                a.data.v_int2 = (int)position;
                a.data.v_str1 = dialogGUID;
                a.data.v_str2 = bubbleGUID;
                a.data.v_str3 = contentGUID;
                a.data.v_str4 = contentText;
                a.data.v_str5 = characterGUID;
                return a;
            }
            public static void Get(ScriptEvent a, out string dialogGUID, out Position position, out string bubbleGUID, out string contentGUID, out string contentText, out string characterGUID)
            {
                dialogGUID =    a.data.v_str1;
                position =      (Position)a.data.v_int2;
                bubbleGUID =    a.data.v_str2;
                contentGUID =   a.data.v_str3;
                contentText =   a.data.v_str4;
                characterGUID = a.data.v_str5;
            }

            public static ScriptEvent NewDrawing(string dialogGUID, string bubbleGUID, string contentGUID, string characterGUID)
            {
                return New(dialogGUID: dialogGUID, type: Type.Drawing, position: Position.Left, bubbleGUID: bubbleGUID, contentGUID: contentGUID, contentText: "", characterGUID: characterGUID);
            }
            public static ScriptEvent NewText(string dialogGUID, string bubbleGUID, string content, string characterGUID)
            {
                return New(dialogGUID: dialogGUID, type: Type.Text, position: Position.Left, bubbleGUID: bubbleGUID, contentGUID: "", contentText: content, characterGUID: characterGUID);
            }
        }

        public struct CloseDialogBubble
        {
            public static ScriptEvent New(string dialogGUID)
            {
                var a = ScriptAction.New();
                a.data.v_int1 = (int)ActionType.CloseDialogBubble;
                a.data.v_str1 = dialogGUID;
                return a;
            }
            public static void Get(ScriptEvent a, out string dialogGUID)
            {
                dialogGUID = a.data.v_str1;
            }
        }

        public struct TriggerScript
        {
            public static ScriptEvent New(string dialogGUID)
            {
                var a = ScriptAction.New();
                a.data.v_int1 = (int)ActionType.TriggerScript;
                a.data.v_str1 = dialogGUID;
                return a;
            }
            public static void Get(ScriptEvent a, out string dialogGUID)
            {
                dialogGUID = a.data.v_str1;
            }
        }

        public struct ChangeSticker
        {
            public static ScriptEvent New(string stickerGUID, string animGUID)
            {
                var a = ScriptAction.New();
                a.data.v_int1 = (int)ActionType.ChangeSticker;
                a.data.v_str1 = animGUID;
                a.data.v_str2 = stickerGUID;
                return a;
            }
            public static void Get(ScriptEvent a, out string stickerGUID, out string animGUID)
            {
                stickerGUID = a.data.v_str2;
                animGUID = a.data.v_str1;
            }
        }

        public struct ChangeCharacter
        {
            public static ScriptEvent New(string stickerGUID, string characterGUID)
            {
                var a = ScriptAction.New();
                a.data.v_int1 = (int)ActionType.ChangeCharacter;
                a.data.v_str1 = characterGUID;
                a.data.v_str2 = stickerGUID;
                return a;
            }
            public static void Get(ScriptEvent a, out string stickerGUID, out string characterGUID)
            {
                stickerGUID = a.data.v_str2;
                characterGUID = a.data.v_str1;
            }
        }

        public static void Perform(ScriptEvent scriptEvent, Script parent, out bool result)
        {
            var actionType = (ActionType)scriptEvent.data.v_int1;
            switch (actionType)
            {
                case ActionType.None:
                    break;
                case ActionType.ShowDialogBubble:
                {
                    ShowDialogBubble.Get(scriptEvent, out var dialogGUID, out var position, out var bubbleGUID, out var contentGUID, out var contentText, out var characterGUID);
                    // Room.Current.GetDialog(dialog_guid).Close();
                    // TODO: have a bubble manager
                    if (WorldStudio.RoomLoader.Instance.TryGetScriptTrigger(dialogGUID, out var trigger))
                    {
                        trigger.ShowBubble(bubbleGUID, contentGUID);
                        WorldStudio.WorldStudioMain.instance.cameraAndInput.SetDrawingEditCamera(bOn: true, focus: trigger.playerBubble.transform);
                    }
                    Debug.Log($"[Script Action] Showing dialog {dialogGUID} with bubble {bubbleGUID} and content {contentGUID} in position {position}");
                    break;
                }
                case ActionType.CloseDialogBubble:
                {
                    CloseDialogBubble.Get(scriptEvent, out var dialogGUID);
                    // Room.Current.GetDialog(dialog_guid).Close();
                    // TODO: have a bubble manager
                    if (WorldStudio.RoomLoader.Instance.TryGetScriptTrigger(dialogGUID, out var trigger))
                    {
                        trigger.HideBubble();
                        WorldStudio.WorldStudioMain.instance.cameraAndInput.SetDrawingEditCamera(bOn: false);
                    }
                    Debug.Log($"[Script Action] Closing dialog {dialogGUID}");
                    break;
                }
                case ActionType.TriggerScript:
                {
                    TriggerScript.Get(scriptEvent, out var dialogGUID);
                    if (WorldStudio.RoomLoader.Instance.TryGetScriptTrigger(dialogGUID, out var trigger))
                        trigger.script.OnInteract();
                    Debug.Log($"[Script Action] Playing dialog {dialogGUID}");
                    break;
                }
                case ActionType.ChangeSticker:
                {
                    ChangeSticker.Get(scriptEvent, out var stickerGUID, out var animGUID);
                    // Room.Current.GetSticker(sticker_guid).ChangeAnimation(anim_guid);
                    Debug.Log($"[Script Action], changing sticker {animGUID} to {stickerGUID}");
                    break;
                }
                case ActionType.ChangeCharacter:
                {
                    ChangeCharacter.Get(scriptEvent, out var stickerGUID, out var characterGUID);
                    // Room.Current.GetSticker(sticker_guid).ChangeCharacter(character_guid);
                    Debug.Log($"[Script Action], changing character {characterGUID} to {stickerGUID}");
                    break;
                }
                default:
                    break;
            }
            result = true;
        }
    }

    public static class ScriptCheck
    {
        public static ScriptEvent New()
        {
            var e = new ScriptEvent();
            e.Type = ScriptEvent.ScriptEventType.Check;
            return e;
        }
        
        public enum CheckType { None, IsDialogSeen, IsVariableValue }

        public static ScriptEvent NewIsDialogSeenCheck(string dialogGUID)
        {
            var e = ScriptCheck.New();
            e.data.v_int1 = (int)CheckType.IsDialogSeen;
            e.data.v_str1 = dialogGUID;
            return e;
        }
        public static ScriptEvent NewIsVariableValueCheck(string variableGUID)
        {
            var e = ScriptCheck.New();
            e.data.v_int1 = (int)CheckType.IsVariableValue;
            e.data.v_str1 = variableGUID;
            return e;
        }

        public static void Perform(ScriptEvent scriptEvent, Script parent, out bool result)
        {
            result = false;
            var checkType = (CheckType)scriptEvent.data.v_int1;
            switch (checkType)
            {
                case CheckType.None:
                    break;
                case CheckType.IsDialogSeen:
                    var dialog_guid = scriptEvent.data.v_str1;
                    if (WorldStudio.RoomLoader.Instance.TryGetScriptTrigger(dialog_guid, out var trigger))
                        result = trigger.script.IsSeen;
                    break;
                case CheckType.IsVariableValue:
                    var var_guid = scriptEvent.data.v_str1;
                    // return Room.Current.GetVariable(var_guid).value == true;
                    result = true;
                    break;
                default:
                    result = false;
                    break;
            }
        }
    }


    [System.Serializable]
    public class Script
    {
        public enum ScriptType { Script, Dialog }

        public ScriptType Type = ScriptType.Script;
        public string guid;
        public string attachedToGUID;
        public List<ScriptEvent> timeline;
        public ScriptSettings scriptSettings;
        public ScriptEvent actionOnStart;
        public ScriptEvent actionOnEnd;

        [System.NonSerialized] internal int executions = 0;
        [System.NonSerialized] internal int timelinePosition = -1;

        public bool IsSeen { get { return executions > 0; } }

        public Script()
        {
            guid = System.Guid.NewGuid().ToString();
            timeline = new List<ScriptEvent>();
            scriptSettings = ScriptSettings.DEFAULT;
        }
        public Script(Script script)
        {
            this.guid = System.Guid.NewGuid().ToString();
            this.timeline = new List<ScriptEvent>(script.timeline);
            this.scriptSettings = script.scriptSettings;
        }

        [System.Serializable]
        public struct ScriptSettings
        {
            public bool repeat;

            public static ScriptSettings DEFAULT { get {
                return new ScriptSettings() {
                    repeat = false,
                };
            }}
        }
        

        public void AttachTo(string stickerGUID)
        {
            attachedToGUID = stickerGUID;
        }

        public void OnInteract()
        {
            Advance();
        }

        public virtual void Advance()
        {
            if (timelinePosition < 0)
            {
                Debug.Log($"[Script] Script {guid} started.");
                executions++;
            }
            Debug.Log("Advancing, timelinePosition: " + timelinePosition);
            timelinePosition++;

            if (timelinePosition < timeline.Count)
                timeline[timelinePosition]?.Perform(this, out var result);
            
            if (timelinePosition == 0)
            {
                actionOnStart?.Perform(this, out var result);
            } else if (timelinePosition == timeline.Count) {
            }
            
            if (timelinePosition == timeline.Count - 1)
            {
                actionOnEnd?.Perform(this, out var result);
                OnEnd();
            }
        }
        void OnEnd()
        {
            timelinePosition = -1;
            if (scriptSettings.repeat)
                Advance();
        }
        public void Stop()
        {
            timelinePosition = -1;
        }
        public void Reset()
        {
            executions = 0;
            timelinePosition = -1;
        }
    }

    public static class Dialog
    {

        public static Script NewDrawing()
        {
            var s = new Script();
            s.Type = Script.ScriptType.Dialog;

            s.actionOnStart = ScriptAction.New();
            s.actionOnEnd = ScriptAction.New();
            s.timeline.Clear();
            // timeline.Add(ScriptCheck.NewIsDialogSeenCheck(this.guid));
            s.timeline.Add(ScriptAction.ShowDialogBubble.NewDrawing(
                s.guid, 
                bubbleGUID: "bubble_charactertalk", 
                contentGUID: "content_drawing", 
                characterGUID: "character"
            ));
            s.timeline.Add(ScriptAction.CloseDialogBubble.New(s.guid));

            return s;
        }
        public static Script NewText()
        {
            var s = new Script();
            s.Type = Script.ScriptType.Dialog;

            s.actionOnStart = ScriptAction.New();
            s.actionOnEnd = ScriptAction.New();
            s.timeline.Clear();
            // timeline.Add(ScriptCheck.NewIsDialogSeenCheck(this.guid));
            s.timeline.Add(ScriptAction.ShowDialogBubble.NewText(
                s.guid, 
                bubbleGUID: "bubble_charactertalk", 
                content: "Hello, world!", 
                characterGUID: "character"
            ));
            s.timeline.Add(ScriptAction.CloseDialogBubble.New(s.guid));

            return s;
        }

        public static bool GetBubble(ref Script script, int index, out string bubbleAnimGUID, out string contentAnimGUID)
        {
            bubbleAnimGUID = contentAnimGUID = null;
            if (script.timeline == null || index >= script.timeline.Count)
                return false;
            var ev = script.timeline[index];
            ScriptAction.ShowDialogBubble.Get(ev, out var dialogGUID, out var position, out bubbleAnimGUID, out contentAnimGUID, out var contentText, out var characterGUID);
            return true;
        }
        public static void SetBubbleContent(ref Script script, int index, string newContentAnimGUID)
        {
            var ev = script.timeline[index];
            ScriptAction.ShowDialogBubble.Get(ev, out var dialogGUID, out var position, out var bubbleAnimGUID, out var contentAnimGUID, out var contentText, out var characterGUID);
            script.timeline[index] = ScriptAction.ShowDialogBubble.New(
                dialogGUID: dialogGUID, 
                type: ScriptAction.ShowDialogBubble.Type.Drawing, 
                position: position, 
                bubbleGUID: bubbleAnimGUID, 
                contentGUID: newContentAnimGUID, 
                contentText: "", 
                characterGUID: characterGUID
            );
        }
    }
}
}