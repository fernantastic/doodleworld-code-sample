using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Threading;
using System.Linq;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
public static class ProjectFactory
{
    const FileIO.AssetType TYPE = FileIO.AssetType.Project;

    // internal const string ROOM_DEFAULT_GUID = "project-default";

    // Being drawn by the GUI
    static RuntimeAsset _currentEditable;
    internal static RuntimeAsset CurrentEditable { set { _currentEditable = value; } get {
        if (_currentEditable == null)
            _currentEditable = new RuntimeAsset(new Project());
        return _currentEditable;
    } }

    internal static AssetList Files;
    static Dictionary<string, ProjectFileAsset> assets;
    static internal IEnumerable<ProjectFileAsset> Assets { get { return assets.Values; }}

    public static void Initialize()
    {
        Files = new AssetList(TYPE);
        assets = new Dictionary<string, ProjectFileAsset>();

        // Animation.OnKeyframeAdded += RuntimeAsset.OnKeyframeAdded;
        // Animation.OnKeyframeRemoved += RuntimeAsset.OnKeyframeRemoved;
        // Animation.OnKeyframeDuplicated += RuntimeAsset.OnKeyframeDuplicated;

        Files.OnFileAdded += OnFileAdded;
        Files.OnFileRemoved += OnFileRemoved;    }

    static void OnFileAdded(string guid)
    {
        var asset = new ProjectFileAsset();
        asset.fileInfo = Files.GetFile(guid);
        assets.Add(guid, asset);
    }
    static void OnFileRemoved(string guid)
    {
        if (assets.ContainsKey(guid))
        {
            assets[guid].Unload();
            assets.Remove(guid);
        }
    }

    internal static bool HasAsset(string guid) { return !string.IsNullOrEmpty(guid) && assets.ContainsKey(guid); }
    internal static ProjectFileAsset Get(string guid)
    {
        if (HasAsset(guid))
            return assets[guid];
        return null;
    }
    internal static bool TryGet(string guid, out ProjectFileAsset asset)
    {
        if (HasAsset(guid))
        {
            asset = assets[guid];
            return true;
        }
        asset = null;
        return false;
    }
    internal static void New(System.Action onFinishLoading = null)
    {
        Load(guid: null, clone: false, onFinishLoading: onFinishLoading);
    }
    internal static void Load(string guid, bool clone = false, System.Action onFinishLoading = null)
    {
        if (!string.IsNullOrEmpty(guid) && !HasAsset(guid))
        {
            Debug.LogWarning("No project found with guid " + guid);
        }

        Project r = new Project();
        if (TryGet(guid, out var rAsset))
        {
            r = rAsset.Project;
            if (clone)
                r = Project.Clone(r);
        }

        CurrentEditable = new RuntimeAsset(r);
        CurrentEditable.Load(onFinishLoading);
    }

    internal static void Refresh()
    {
        Files.Refresh();
    }

    internal static void OnRoomSaved(string roomGUID)
    {
        if (CurrentEditable == null)
        {
            Debug.LogWarning("No current editable project");
            return;
        }
        CurrentEditable.OnRoomSaved(roomGUID);
    }

    // Container for an animation that can be edited, loaded from a file or empty. Keeps track of Render Textures
    [System.Serializable]
    public class RuntimeAsset
    {
        public Project Project { get; private set; }

        public string GUID { get { return Project.GUID; } }

        public RuntimeAsset(Project r)
        {
            Project = r;
        }

        public void Load(System.Action onFinishLoading = null)
        {
            Project.Instantiate(onFinishLoading);
        }

        public void SaveToFile(System.Action<bool> onComplete = null)
        {
            Debug.Log("Saving project " + GUID);
            WorldStudioMain.instance.StartCoroutine(SaveOp(onComplete));
        }

        public void OnRoomSaved(string roomGUID)
        {
            if (!Project.TryGetRoom(roomGUID, out var room))
                Project.AddRoom(new Project.RoomInfo(roomGUID));
            
            SaveToFile();
        }

        IEnumerator SaveOp(System.Action<bool> onComplete = null)
        {
            bool success = true;

            Files.Remove(GUID);

            if (FileIO.AssetExists(TYPE, GUID))
            {
                FileIO.DeleteExistingAsset(TYPE, GUID);
            }

            Project.descriptor.gameVersionOnSave = Preferences.VERSION;

            // Save serialized object
            success &= FileIO.SaveSerializedObject(TYPE, GUID, Project);

            // Save thumbnail
            var mv = WorldStudioMain.instance.viewManager.GetView<MainView>();
            bool guiWasVisible = mv.GUIVisible;
            mv.SetGUIVisibility(false);
            yield return null;
            yield return new WaitForEndOfFrame();
            var t = ScreenCapture.CaptureScreenshotAsTexture();
            success &= FileIO.SaveThumbnail(TYPE, GUID, t);
            Texture2D.Destroy(t);

            mv.SetGUIVisibility(guiWasVisible);
            yield return null;

            Files.Refresh();

            onComplete?.Invoke(success);
        }

        public void Unload()
        {
            
        }

    }

    public class ProjectFileAsset
    {
        public FileIO.FileDescriptor fileInfo;

        public string GUID { get { return fileInfo.guid; } }
        
        Project _project;
        public Project Project { get {
            if(_project == null)
            {
                var txt = File.ReadAllText(fileInfo.jsonPath);
                if (txt.Length < 3)
                {
                    Debug.LogWarning("Project file is empty: " + Path.GetFileName(fileInfo.jsonPath));
                    return null;
                }
                var project = FileIO.Deserialize<Project>(txt);

                if(project == null)
                {
                    Debug.LogWarning("Failed to load project from file: " + Path.GetFileName(fileInfo.jsonPath));
                    return null;
                }
                
                _project = project;
            }
            return _project;
        }}

        Texture2D _thumbnail;
        public Texture2D Thumbnail { get {
            if (_thumbnail == null)
            {
                LoadThumbnail();
            }
            // make a compressed texture
            // _thumbnail.Compress(false);
            return _thumbnail;
        }}

        public void Unload()
        {
            UnloadThumbnail();
        }

        public void LoadThumbnail()
        {
            if (_thumbnail != null)
                return;
            
            if (Project == null)
                return;
                
            FileIO.LoadThumbnail(fileInfo, ref _thumbnail, compress: true);
        }
        public void UnloadThumbnail()
        {
            if (_thumbnail != null)
            {
                Object.Destroy(_thumbnail);
                _thumbnail = null;
            }
        }
    }

}
}