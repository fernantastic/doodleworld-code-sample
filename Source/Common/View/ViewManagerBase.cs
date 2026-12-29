using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

namespace DoodleStudioWorld
{
public class ViewManagerBase : MonoBehaviour
{
    List<ViewBase> views = new List<ViewBase>();

    // ViewReferencesBase _references;
    // internal ViewReferencesBase references { get { 
    //     if (_references == null)
    //         _references = GetComponent<ViewReferencesBase>();
    //     return _references; 
    // }}
    internal ViewReferencesBase references;

    internal virtual void Initialize()
    {
        references = GetComponent<ViewReferencesBase>();
    }

    internal void AddView(ViewBase view)
    {
        if (views == null)
            views = new List<ViewBase>();
        view.SetManager(this);
        views.Add(view);
        view.AssignListeners();
    }

    internal virtual void CloseAll()
    {
        foreach(var v in views)
        {
            CloseView(v);
        }
    }

    internal T GetView<T>() where T : ViewBase
    {
        var v = views.OfType<T>().FirstOrDefault();
        if (v == null)
        {
            foreach(var v1 in views)
            {
                var c1 = v1.GetChildView<T>(out v);
                if (c1 != null)
                    return v;
                
                foreach(var v2 in v1.Views)
                {
                    var c2 = v2.view.GetChildView<T>(out v);
                    if (c2 != null)
                        return v;
                }
            }
        }
        if (v == null)
            Debug.LogError("View not found: " + typeof(T).Name);
        return v;
    }

    internal virtual void OnViewOpened(ViewBase view) { }
    internal virtual void OnViewClosed(ViewBase view) { }

    public virtual void OpenView<T>() where T : ViewBase
    {
        var v = GetView<T>();
        if (v != null)
            v.Open();
    }
    public virtual void CloseView(ViewBase view)
    {
        if (view != null && view.canBeClosed)
            view.Close();
    }
    public virtual void CloseView<T>() where T : ViewBase
    {
        CloseView(GetView<T>());
    }

}
}