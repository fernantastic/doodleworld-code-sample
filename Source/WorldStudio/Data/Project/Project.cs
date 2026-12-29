using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Splines;
using UnityEngine.Events;
using DoodleStudioWorld.DoodleStudio;
using System.Linq;

namespace DoodleStudioWorld.WorldStudio
{
[System.Serializable]
public class Project
{
    internal static UnityAction<Project> OnLoadingStart;
    internal static UnityAction<Project> OnLoaded;
    internal static UnityAction<Project> OnModified;

    internal string GUID { get { return descriptor.guid; } }

    // Serialized
    [System.Serializable]
    public struct ProjectDescriptor
    {
        public string guid;
        [SerializeField] int descriptorVersion;
        public static int LATEST_VERSION = 0;
        
        // v0
        public int gameVersionOnSave;
        public string name;
        public string startingRoom;
        public List<string> palette;

        static public ProjectDescriptor DEFAULT { get { return new ProjectDescriptor() {
            descriptorVersion = LATEST_VERSION,
            guid = System.Guid.NewGuid().ToString(),
            name = "My Project",
            startingRoom = "",
            palette = Colors.GetSwatches()
        };}}

        public void Upgrade()
        {
            if (descriptorVersion >= LATEST_VERSION)
                return;
            
            // if (descriptorVersion < 1)
            // {
                
            // }
            // descriptorVersion = 1;

            if (palette == null || palette.Count == 0)
                palette = Colors.GetSwatches();
        }
    }

    public ProjectDescriptor descriptor;
    
    [System.Serializable]
    public class Data
    {
        public string guid;
        internal static string GetNewGUID()
        {
            return System.Guid.NewGuid().ToString();
        }

        public Vector2 guiPosition;
    }
    [System.Serializable]
    public class RoomInfo : Data
    {
        public string roomGUID;

        public RoomInfo(string roomGUID)
        {
            guid = GetNewGUID();
            this.roomGUID = roomGUID;
        }
    }

    public List<RoomInfo> rooms;

    public Project(string guid = null)
    {
        descriptor = ProjectDescriptor.DEFAULT;
        if (!string.IsNullOrEmpty(guid))
            descriptor.guid = guid;
        
        descriptor.name = GenerateName();

        rooms = new List<RoomInfo>();
        
    }

    static string[] NAMES_FIRST = new string[] { 
        "activity",
        "business",
        "deal",
        "design",
        "enterprise",
        "plan",
        "program",
        "proposal",
        "scheme",
        "strategy",
        "task",
        "venture",
        "adventure",
        "affair",
        "aim",
        "assignment",
        "blueprint",
        "exploit",
        "feat",
        "intention",
        "matter",
        "outline",
        "proposition",
        "thing",
        "arrangement",
        "configuration",
        "construction",
        "depiction",
        "device",
        "doodle",
        "drawing",
        "figure",
        "form",
        "illustration",
        "motif",
        "motive",
        "organization",
        "painting",
        "pattern",
        "picture",
        "portrait",
        "shape",
        "sketch",
        "adventure",
        "amusement",
        "distraction",
        "diversion",
        "joke",
        "merriment",
        "occupation",
        "undertaking"
    };
    // make a static array of strings of 80 words related to world:

    
    string GenerateName()
    {
        return $"My {NAMES_FIRST[Random.Range(0, NAMES_FIRST.Length)]}";
    }

    internal bool IsGameVersionNewer { get { return Preferences.VERSION > descriptor.gameVersionOnSave; } }

    List<Data> _lOp;
    bool FindAllNonAlloc<T>(List<T> list, System.Predicate<T> predicate, out List<Data> outList) where T : Data
    {
        if (_lOp == null)
            _lOp = new List<Data>();
        _lOp.Clear();
        _lOp.AddRange(list.FindAll(predicate));
        outList = _lOp;
        return _lOp.Count > 0;
    }

    internal void AddAny(Data op)
    {
        if (op is RoomInfo)
            rooms.Add(op as RoomInfo);
    }

    internal RoomInfo AddRoom(RoomInfo placeable)
    {
        rooms.Add(placeable);

        if (rooms.Count == 1)
            descriptor.startingRoom = placeable.roomGUID;

        OnModified?.Invoke(this);
        
        return placeable;
    }
    internal bool TryGetRoom(string placeableGUID, out RoomInfo placeable)
    {
        placeable = null;

        if (rooms == null)
            return false;
        
        placeable = rooms.Find(o => o.guid == placeableGUID);
        return placeable != null;
    }
    internal void RemoveRoom(string guid)
    {
        if (!FindAllNonAlloc<RoomInfo>(rooms, o => o.guid == guid, out var all))
        {
            Debug.LogWarning("no rooms found with guid " + guid);
            return;
        }
        foreach(RoomInfo r in all)
        {
            rooms.Remove(r);
        }

        OnModified?.Invoke(this);
    }

    internal bool HasRoomByRoomGUID(string roomGUID)
    {
        return rooms.Find(o => o.roomGUID == roomGUID) != null;
    }

    internal void Instantiate(System.Action onComplete = null)
    {
        descriptor.Upgrade();
        // ProjectLoader.Instance.StartCoroutine(InstantiateCR(onComplete));
        onComplete?.Invoke();
    }

    // IEnumerator InstantiateCR(System.Action onComplete = null)
    // {
    //     OnLoadingStart?.Invoke(this);

    //     // any loading

    //     onComplete?.Invoke();
    //     OnLoaded?.Invoke(this);

    //     Debug.Log("Loaded project " + GUID);
    //     yield return null;
    // }

    public void GetDependencies(out List<string> animGUIDs)
    {
        // TODO: get rooms and its dependencies and also store those projects
        throw new System.NotImplementedException();
    }

    public bool GetSwatchSafe(int i, out Color color)
    {
        if (descriptor.palette != null && i < descriptor.palette.Count)
        {
            ColorUtility.TryParseHtmlString(descriptor.palette[i], out color);
            return true;
        }
        color = Color.white;
        return false;
    }
    public void SetSwatch(int i, Color color)
    {
        if (descriptor.palette == null)
            descriptor.palette = Colors.GetSwatches();
        
        if(i < descriptor.palette.Count)
            descriptor.palette[i] = "#"+ColorUtility.ToHtmlStringRGBA(color);
    }

    public static Project GetEmpty()
    {
        var r = new Project(System.Guid.NewGuid().ToString());

        return r;
    }
    public static Project Clone(Project project)
    {
        var guid = System.Guid.NewGuid().ToString();
        var r = new Project();
        r.descriptor = project.descriptor;
        r.descriptor.guid = guid;

        // r.stickers = new List<StickerPlaceable>(project.stickers);

        return r;
    }

}
}