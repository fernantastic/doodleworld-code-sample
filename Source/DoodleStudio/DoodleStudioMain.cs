using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace DoodleStudioWorld.DoodleStudio
{
public class DoodleStudioMain : MonoBehaviour
{
    internal static UnityAction OnUpdate;

    internal ViewManager viewManager { get; private set; }
    internal Undo undo { get; private set; }

    internal static DoodleStudioMain instance;

    public enum DebugMode { None, MassEditor }
    [SerializeField] internal DebugMode debugMode = DebugMode.None;

    public DoodleStudio.Legacy.SerializableTexture2D debugTex;

    void Awake()
    {
        instance = this;
        PreferencesManager.Load();

        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Doodle Studio 95")
        {
            AnimationFactory.Initialize();
            AnimationFactory.Refresh();
        }

        undo = new Undo();

        viewManager = GetComponentInChildren<ViewManager>();
        viewManager.Initialize();
    }

    void Start()
    {
        viewManager.OpenView<DrawView>();
        
        if (Application.isEditor && debugMode == DebugMode.MassEditor)
            viewManager.GetView<DebugMassAnimSettingsEditView>().Open();
    }

    void Update()
    {
        OnUpdate?.Invoke();

        if (Application.isEditor && debugMode == DebugMode.MassEditor)
            return;

        if (Application.isEditor && viewManager.GetView<DrawView>().open)
        {
            if (Input.GetKeyDown(KeyCode.N))
            {
                StartCoroutine(DebugSaveAndLoadNextSettings());
            }
            var v = viewManager.GetView<DrawView>();
            if (AnimationFactory.CurrentDrawableAnimation.TryGetEditableFrame(v.Player.CurrentKeyframe, out var frame))
                debugTex = frame.textureCPU;
        }
    }

    IEnumerator DebugSaveAndLoadNextSettings()
    {
        int current = AnimationFactory.Files.LoadedFiles.FindIndex( fd => fd.guid == AnimationFactory.CurrentDrawableAnimation.GUID); 
        yield return AnimationFactory.CurrentDrawableAnimation.SaveToFile();

        viewManager.GetView<DrawView>().LoadFile(AnimationFactory.Files.LoadedFiles[current + 1].guid);
        yield return null;
        viewManager.GetView<AnimSettingsView>().Open();
    }

    // TODO: Move somewhere
    internal void SetCanvasVisible(bool visible)
    {
        var refs = viewManager.GetComponent<ViewReferences>();
        refs.canvasMain.enabled = visible;
        refs.canvasMainCaster.enabled = visible;

        if (visible)
            viewManager.GetView<DrawView>().Open();
        else
            viewManager.GetView<DrawView>().Close();

    }

}
}