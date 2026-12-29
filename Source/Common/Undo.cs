using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld
{
public class Undo
{
    public static Undo World { get { return WorldStudio.WorldStudioMain.instance?.undo; }}
    public static Undo Doodle { get { return DoodleStudio.DoodleStudioMain.instance?.undo; }}

    const int MAX_STACK_DESKTOP = 500;
    const int MAX_STACK_MOBILE = 50;
    
    static int MAX_STACK { get { return Application.isMobilePlatform ? MAX_STACK_MOBILE : MAX_STACK_DESKTOP; } }

    public event System.Action<UndoData> undoRedoPerformed;
    public event System.Action onUndoRedoStackChanged;

    private readonly Stack<UndoData> undoStack = new Stack<UndoData>();
    private readonly Stack<UndoData> redoStack = new Stack<UndoData>();

    public void WithUndo(object objectToPreserve, System.Action<UndoData> actionToPerform = null, System.Action<UndoData> onUndo = null, System.Action<UndoData> onRedo = null, string label = "", string targetGUID = "")
    {
        if (HasRedo())
            ClearRedo();

        var data = new UndoData();
        data.objectToPreserve = objectToPreserve;
        data.undoCallback = onUndo;
        data.redoCallback = onRedo;
        data.label = label;
        data.targetGUID = targetGUID;
        data.guid = System.Guid.NewGuid().ToString();

        undoStack.Push(data);

        if (undoStack.Count > MAX_STACK)
            undoStack.Pop(); // TODO: dispose objects?

        onUndoRedoStackChanged?.Invoke();

        actionToPerform?.Invoke(data);
    }

    public void AddToRedo(object objectToPreserve, System.Action<UndoData> onRedo = null, string label = "", string targetGUID = "")
    {
        var data = new UndoData();
        data.objectToPreserve = objectToPreserve;
        data.undoCallback = onRedo;
        data.label = label + " (redo)";
        data.targetGUID = targetGUID;
        data.guid = System.Guid.NewGuid().ToString();

        redoStack.Push(data);

        if (redoStack.Count > MAX_STACK)
            redoStack.Pop(); // TODO: dispose objects?

        onUndoRedoStackChanged?.Invoke();
    }

    public void PerformUndo()
    {
        if (undoStack.Count > 0)
        {
            var data = undoStack.Pop();
            data.Undo();
            redoStack.Push(data);
            onUndoRedoStackChanged?.Invoke();
            undoRedoPerformed?.Invoke(data);
        }
    }

    public void PerformRedo()
    {
        if (redoStack.Count > 0)
        {
            var data = redoStack.Pop();
            data.Redo();
            undoStack.Push(data);
            onUndoRedoStackChanged?.Invoke();
            undoRedoPerformed?.Invoke(data);
        }
    }

    public bool HasUndo()
    {
        return undoStack.Count > 0;
    }

    public bool HasRedo()
    {
        return redoStack.Count > 0;
    }

    public void Clear()
    {
        undoStack.Clear();
        redoStack.Clear();
        onUndoRedoStackChanged?.Invoke();
        System.GC.Collect();
    }

    public void ClearRedo()
    {
        redoStack.Clear();
        onUndoRedoStackChanged?.Invoke();
        System.GC.Collect();
    }

    internal void DebugStacks(ref List<UndoData> undoStackOut, ref List<UndoData> redoStackOut)
    {
        if (undoStackOut == null)
            undoStackOut = new List<UndoData>();
        if (redoStackOut == null)
            redoStackOut = new List<UndoData>();
        
        undoStackOut.Clear();
        redoStackOut.Clear();

        undoStackOut.AddRange(undoStack);
        redoStackOut.AddRange(redoStack);
    }

    [System.Serializable]
    public class UndoData
    {
        public object objectToPreserve;
        public string label;
        public System.Action<UndoData> undoCallback;
        public System.Action<UndoData> redoCallback;
        public bool objectWasJustCreated = false;
        public string targetGUID; // for Debugging
        public string guid;
        public bool isRedo;

        public void Undo()
        {
            isRedo = false;
            undoCallback?.Invoke(this);
            WorldStudio.Tooltip.Show($"Undo {label}");
        }

        public void Redo()
        {
            isRedo = true;
            if (redoCallback == null)
                undoCallback?.Invoke(this);
            else
                redoCallback?.Invoke(this);

            WorldStudio.Tooltip.Show($"Redo {label}");
        }
    }


}
}