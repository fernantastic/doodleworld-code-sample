using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DoodleStudioWorld
{
[System.Serializable]
public class ViewBase
{
    internal virtual bool canBeClosed { get { return true; }}
    internal virtual bool closesAllOthers { get { return true; }}

    ViewManagerBase _manager;
    internal void SetManager(ViewManagerBase manager) { _manager = manager; }
    internal T GetManager<T>() where T : ViewManagerBase { return (T)_manager; }

    internal bool open { get; private set; }

    internal class ChildView {
        public ViewBase view;
        public bool open;
        public ChildView(ViewBase view)
        {
            this.view = view;
            this.open = false;
        }

        internal void Open()
        {
            view.Open();
            open = true;
        }
        internal void Close()
        {
            view.Close();
            open = false;
        }
    }
    List<ChildView> views = new List<ChildView>();
    internal List<ChildView> Views { get { return views; } }

    public void Open() {
        if (open)
            return;
        OnOpen();
        open = true;
        foreach(var v in views)
        {
            if (v.open)
                v.view.Open();
        }
        _manager.OnViewOpened(this);
    }
    public void Close() {
        OnClose();
        open = false;
        foreach(var v in views)
        {
            if (v.open)
                v.view.Close();
        }
        _manager.OnViewClosed(this);
    }
    internal virtual void AssignListeners() { }
    internal virtual void OnOpen() { }
    internal virtual void OnClose() { }

    internal void AddView(ViewBase view)
    {
        if (views == null)
            views = new List<ChildView>();
        view.SetManager(_manager);
        var c = new ChildView(view);
        views.Add(c);
        view.AssignListeners();
        c.Close();
        
    }
    internal ChildView GetChildView<T>(out T view) where T : ViewBase
    {
        view = null;
        var cv = views.Where(v => v.view is T).FirstOrDefault();
        if (cv != null)
            view = cv.view as T;
        return cv;
    }
    internal void CloseChildren()
    {
        foreach(var v in views)
        {
            v.Close();
        }
    }
}
}