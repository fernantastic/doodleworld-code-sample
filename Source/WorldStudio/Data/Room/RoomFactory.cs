using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Threading;
using System.Linq;
using DoodleStudioWorld.DoodleStudio;

namespace DoodleStudioWorld.WorldStudio
{
public static class RoomFactory
{
    const FileIO.AssetType TYPE = FileIO.AssetType.Room;

    internal const string ROOM_DEFAULT_GUID = "room-default";
    internal const string ROOM_GRASSLAND_WORKSHOP = "room-grassland-workshop";

    // Being drawn by the GUI
    internal static RuntimeAsset CurrentEditable { set; get; }

    internal static AssetList Files;
    static Dictionary<string, RoomFileAsset> assets;
    static internal IEnumerable<RoomFileAsset> Assets { get { if (!_isInitialized) { Initialize(); } return assets.Values; }}

    static bool _isInitialized = false;

    public static void Initialize()
    {
        if (_isInitialized)
            return;
        Files = new AssetList(TYPE);
        assets = new Dictionary<string, RoomFileAsset>();

        // Animation.OnKeyframeAdded += RuntimeAsset.OnKeyframeAdded;
        // Animation.OnKeyframeRemoved += RuntimeAsset.OnKeyframeRemoved;
        // Animation.OnKeyframeDuplicated += RuntimeAsset.OnKeyframeDuplicated;

        Files.OnFileAdded += OnFileAdded;
        Files.OnFileRemoved += OnFileRemoved;

        _isInitialized = true;
    }

    static void OnFileAdded(string guid)
    {
        var asset = new RoomFileAsset();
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
    internal static RoomFileAsset Get(string guid)
    {
        if (HasAsset(guid))
            return assets[guid];
        return null;
    }
    internal static bool TryGet(string guid, out RoomFileAsset asset)
    {
        if (HasAsset(guid))
        {
            asset = assets[guid];
            return true;
        }
        asset = null;
        return false;
    }
    internal static void New(Room.LoadCallbacks callbacks = default(Room.LoadCallbacks))
    {
        Load(guid: null, clone: false, callbacks);
    }
    internal static void Load(string guid, bool clone = false, Room.LoadCallbacks callbacks = default(Room.LoadCallbacks))
    {
        if (!string.IsNullOrEmpty(guid) && !HasAsset(guid))
        {
            Debug.LogWarning("No room found with guid " + guid);
        }

        Room r = new Room();
        if (TryGet(guid, out var rAsset))
        {
            r = rAsset.Room;
            if (clone)
                r = Room.Clone(r);
        }

        CurrentEditable = new RuntimeAsset(r);
        CurrentEditable.Load(callbacks);
    }

    internal static void Refresh()
    {
        if(!_isInitialized)
            Initialize();
            
        Files.Refresh();
    }

    // Container for an animation that can be edited, loaded from a file or empty. Keeps track of Render Textures
    [System.Serializable]
    public class RuntimeAsset
    {
        public Room Room { get; private set; }

        public string GUID { get { return Room.GUID; } }

        public RuntimeAsset(Room r)
        {
            Room = r;
        }

        public void Load(Room.LoadCallbacks callbacks = default(Room.LoadCallbacks))
        {
            Room.Instantiate(callbacks);
        }

        public void SaveToFile(System.Action<bool> onComplete = null)
        {
            Debug.Log("Saving room " + GUID);
            WorldStudioMain.instance.StartCoroutine(SaveOp((success) => {
                onComplete?.Invoke(success);
                if (success)
                    ProjectFactory.OnRoomSaved(GUID);
            }));
        }

        IEnumerator SaveOp(System.Action<bool> onComplete = null)
        {
            bool success = true;

            Files.Remove(GUID);

            if (FileIO.AssetExists(TYPE, GUID))
            {
                FileIO.DeleteExistingAsset(TYPE, GUID);
            }

            Room.descriptor.gameVersionOnSave = Preferences.VERSION;

            // Save serialized object
            success &= FileIO.SaveSerializedObject(TYPE, GUID, Room);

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

    // Container for an animation that has been loaded from disk. Its files are loaded and created when needed.
    public class RoomFileAsset
    {
        public FileIO.FileDescriptor fileInfo;

        public string GUID { get { return fileInfo.guid; } }
        
        Room _room;
        public Room Room { get {
            if(_room == null)
            {
                var txt = File.ReadAllText(fileInfo.jsonPath);
                if (txt.Length < 3)
                {
                    Debug.LogWarning("Animation file is empty: " + Path.GetFileName(fileInfo.jsonPath));
                    return null;
                }
                var room = FileIO.Deserialize<Room>(txt);

                if(room == null)
                {
                    Debug.LogWarning("Failed to load animation from file: " + Path.GetFileName(fileInfo.jsonPath));
                    return null;
                }
                
                _room = room;
            }
            return _room;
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
            
            if (Room == null)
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