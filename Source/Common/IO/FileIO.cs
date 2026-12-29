using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Threading;
using System.Linq;
using System.Text.RegularExpressions;
// using Newtonsoft.Json;
using DoodleStudioWorld.WorldStudio;

namespace DoodleStudioWorld
{
public static class FileIO
{
    public static string PATH_SAVE_ROOT { get { 
        return Application.persistentDataPath;
    }}
    public static string PATH_SAVE_ANIMATIONS { get { 
        return EnsureDirectory(Path.Combine(PATH_SAVE_ROOT, "Animations"));
    }}
    public static string PATH_SAVE_ROOMS { get { 
        return EnsureDirectory(Path.Combine(PATH_SAVE_ROOT, "Rooms"));
    }}
    public static string PATH_SAVE_PROJECTS { get { 
        return EnsureDirectory(Path.Combine(PATH_SAVE_ROOT, "Projects"));
    }}
    public static string PATH_SAVE_BRUSHES { get { 
        return EnsureDirectory(Path.Combine(PATH_SAVE_ROOT, "Brushes"));
    }}
    public static string PATH_SAVE_PREFS { get { 
        return Path.Combine(PATH_SAVE_ROOT, "Preferences.save");
    }}

    public static string PATH_TEMP { get { 
        return Path.Combine(PATH_SAVE_ROOT, "_Temp");
    }}

    public const string PACKAGE_EXT_PROJECT = ".doodleproject";
    public const string PACKAGE_EXT_ANIM = ".doodleanimation";
    public const string PACKAGE_EXT_ROOM = ".doodleroom";

    public static string PATH(AssetType assetType)
    {
        switch(assetType)
        {
            case AssetType.Project: return PATH_SAVE_PROJECTS;
            case AssetType.Animation: return PATH_SAVE_ANIMATIONS;
            case AssetType.Room: return PATH_SAVE_ROOMS;
            case AssetType.Brush: return PATH_SAVE_BRUSHES;
        }
        return PATH_SAVE_ROOT;
    }

    public enum AssetType
    {
        Project,
        Animation,
        Room,
        Brush,

        ExternalImage,
        AnimationAsGIF,
        AnimationAsMP4,

        RoomAsFBX,


    }

        internal static string EnsureDirectory(string path)
    {
        if (!string.IsNullOrEmpty(Path.GetExtension(path)))
        {
            // Debug.LogError("Path has no extension " + path);
            return path;
        }
        // get the full path to the folder containing the path
        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);
        return path;
    }

    static internal bool AssetExists(AssetType type, string guid)
    {
        return File.Exists(Path.Combine(PATH(type), $"{guid}.json"));
    }

    static internal void DeleteExistingAsset(AssetType type, string guid)
    {
        foreach(var f in Directory.GetFiles(PATH(type), $"{guid}*", SearchOption.TopDirectoryOnly))
        {
            File.Delete(f);
        }
    }

    static Dictionary<string, FileDescriptor> _descriptorsDict;
    static List<FileDescriptor> _descriptors;

    public struct FileDescriptor
    {
        public string guid;
        public string jsonPath; // serializes to class
        public List<string> assetsPaths; // e.g. images
        public System.DateTime lastModifiedTime;
        public System.DateTime lastAccessTime; // TODO: Implement
        public string thumbnailPath;

        public bool Validate()
        {
            return File.Exists(jsonPath) && assetsPaths.All(File.Exists);
        }

        public void CopyTo(string path)
        {
            if (!string.IsNullOrEmpty(jsonPath))
                File.Copy(jsonPath, Path.Combine(path, Path.GetFileName(jsonPath)));
            if (assetsPaths != null)
            {
                foreach(var asset in assetsPaths)
                {
                    if (!string.IsNullOrEmpty(asset) && File.Exists(asset))
                        File.Copy(asset, Path.Combine(path, Path.GetFileName(asset)));
                }
            }
            if (!string.IsNullOrEmpty(thumbnailPath) && File.Exists(thumbnailPath))
            {
                File.Copy(thumbnailPath, Path.Combine(path, Path.GetFileName(thumbnailPath)));
            }
        }
    }

    internal static string GetThumbnailPath(string guid)
    {
        return $"{guid}_thumbnail.jpg";
    }

    public static List<FileDescriptor> GetAllAssetsOnDisk(AssetType type, bool validate = true)
    {
        if (_descriptorsDict != null) _descriptorsDict.Clear(); else _descriptorsDict = new Dictionary<string, FileDescriptor>();
        if (_descriptors != null) _descriptors.Clear(); else _descriptors = new List<FileDescriptor>();

        var path = PATH(type);
        
        switch(type)
        {
            
            case AssetType.Animation:
            {

            var files = Directory.GetFiles(path, "*.png", SearchOption.TopDirectoryOnly);
            files = files.OrderBy(f => File.GetLastWriteTime(f)).ToArray();
            foreach(var f in files)
            {
                var guid = Path.GetFileNameWithoutExtension(f).Split('_')[0];
                var frame = int.Parse(f.Split('_')[1].Split('.')[0]);
                var thumbnailPath = Path.Combine(path, GetThumbnailPath(guid));

                // TODO: A version of this that doesn't generate garbage
                if (!_descriptorsDict.ContainsKey(guid))
                {
                    _descriptorsDict[guid] = new FileDescriptor()
                    {
                        guid = guid,
                        assetsPaths = new List<string>(),
                        jsonPath = Path.Combine(path, $"{guid}.json"),
                        thumbnailPath = thumbnailPath,
                        lastModifiedTime = File.GetLastWriteTime(f),
                        lastAccessTime = File.GetLastAccessTime(f)
                    };
                }
                _descriptorsDict[guid].assetsPaths.Add(f);
            }
            }
            break;

            default:
            {
            var files = Directory.GetFiles(path, "*.json", SearchOption.TopDirectoryOnly);
            files = files.OrderBy(f => File.GetLastWriteTime(f)).ToArray();
            foreach(var f in files)
            {
                var guid = Path.GetFileNameWithoutExtension(f).Split('_')[0];
                var thumbnailPath = Path.Combine(path, GetThumbnailPath(guid));
                
                // TODO: A version of this that doesn't generate garbage
                if (!_descriptorsDict.ContainsKey(guid))
                {
                    _descriptorsDict[guid] = new FileDescriptor()
                    {
                        guid = guid,
                        assetsPaths = new List<string>(),
                        jsonPath = Path.GetFullPath(f),
                        thumbnailPath = thumbnailPath,
                        lastModifiedTime = File.GetLastWriteTime(f),
                        lastAccessTime = File.GetLastAccessTime(f)
                    };
                }
            }
            }
            break;

        }
        foreach(var i in _descriptorsDict)
        {
            if (validate && !i.Value.Validate())
                continue;
            _descriptors.Add(i.Value);
        }
        return _descriptors;
    }

    public static bool LoadThumbnail(FileDescriptor file, ref Texture2D tex, bool compress = false, bool useAssetPathIfThumbnailMissing = false)
    {
        if (string.IsNullOrEmpty(file.thumbnailPath))
        {
            Debug.Log("No thumbnail path for " + file.guid);
            return false;
        }
        var path = Path.GetFullPath(file.thumbnailPath);
        if (!File.Exists(path) && useAssetPathIfThumbnailMissing && file.assetsPaths.Count > 0)
            path = file.assetsPaths[0];
        
        if (!File.Exists(path))
        {
            Debug.Log("Thumbnail file does not exist: " + path);
            return false;
        }
        
        LoadTexture(path, ref tex, compress, maxCompressedWidth: 256);
        return true;
    }

    public static void LoadTexture(string path, ref Texture2D tex, bool compress = false, int maxCompressedWidth = -1)
    {
        tex = new Texture2D(2,2);
        tex.LoadImage(File.ReadAllBytes(Path.GetFullPath(path)));

        if (tex != null && compress)
        {
            // detect if not power of two
            var n2width = Mathf.NextPowerOfTwo(tex.width);
            if (maxCompressedWidth > 0)
                n2width = Mathf.Clamp(Mathf.NextPowerOfTwo(tex.width), 0, maxCompressedWidth);
            var n2height = Mathf.NextPowerOfTwo(n2width * tex.height / tex.width);
            if (n2width != tex.width || n2height != tex.height)
                TextureScale.Point(tex, n2width, n2height);
            
            tex.Compress(false);
        }
    }



    public static bool SaveSerializedObject(AssetType type, string guid, object serializedObject)
    {
        var json = Serialize(serializedObject);
        if (json.Length < 3)
        {
            Debug.LogError("Object serialization failed, file is empty. ");
        }
        var dir = PATH(type);
        EnsureDirectory(dir);
        var path = Path.Combine(
            dir, $"{guid}.json"
        );
        
        try 
        {
            File.WriteAllText(path, json);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save animation: " + e.Message);
            return false;
        }
        Debug.Log("Saved file (type " + type + ") to " + path);
        return true;
    }
    public static bool SaveThumbnail(AssetType type, string guid, Texture2D texture)
    {
        try 
        {
            byte[] bytes = ImageConversion.EncodeToJPG(texture);

            var path = Path.Combine(
                PATH(type), GetThumbnailPath(guid)
            );
            
            EnsureDirectory(path);
            File.WriteAllBytes(path, bytes);

            Debug.Log("Saved thumbnail (type " + type + ") to " + path);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save animation: " + e.Message);
            return false;
        }
        return true;
    }

    public static bool SaveTextureToPNG(AssetType type, string guid, Texture2D texture, int width, int height, int index = -1, string prefix = null)
    {
        var w = width;
        var h = height;

        byte[] bytes = ImageConversion.EncodeToPNG(texture);

        var filename = $"{guid}";
        if (!string.IsNullOrEmpty(prefix))
            filename += $"_{prefix}";
        if (index >= 0)
            filename += $"_{index}";
        filename += ".png";

        var path = Path.Combine( PATH(type), filename );

        try
        {
            EnsureDirectory(path);
            File.WriteAllBytes(path, bytes);
            Debug.Log("Saved texture to " + path);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save texture: " + e.Message);
            return false;
        }
        return true;
    }

    public static bool SaveRenderTextureToPNG(AssetType type, string guid, CustomRenderTexture texture, int width, int height, int index = -1, string prefix = null)
    {
        var w = width;
        var h = height;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        RenderTexture.active = texture;
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();

        byte[] bytes = ImageConversion.EncodeToPNG(tex);

        var filename = $"{guid}";
        if (!string.IsNullOrEmpty(prefix))
            filename += $"_{prefix}";
        if (index >= 0)
            filename += $"_{index}";
        filename += ".png";

        var path = Path.Combine( PATH(type), filename );
        bool success;
        try
        {
            EnsureDirectory(path);
            File.WriteAllBytes(path, bytes);
            Debug.Log("Saved frame to " + path);
            success = true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save frame: " + e.Message);
            success = false;
        }
        Texture.Destroy(tex);
        return success;
    }

    public static T Deserialize<T>(string txt)
    {
        return JsonUtility.FromJson<T>(txt);
        // return JsonConvert.DeserializeObject<T>(txt);
    }
    public static string Serialize<T>(T obj)
    {
        return JsonUtility.ToJson(obj, true);
        // return JsonConvert.SerializeObject(obj, Formatting.Indented);
    }

    [System.Serializable]
    public struct InitialAssets
    {
        public TextAsset assetAnimations;
        public TextAsset assetRooms;
        public TextAsset assetProjects;
    }
    internal static void LoadInitialAssets(InitialAssets assets, bool animations = true, bool rooms = true, bool projects = true)
    {
        Debug.Log("Decompressing initial assets");
        if (animations)
        {
            try {
                DecompressAndCopy(assets.assetAnimations, FileIO.PATH_SAVE_ANIMATIONS);
            } catch (System.Exception e) {
                Debug.LogError("Could not uncompress animations: " + e);
            }
        }
        if (rooms)
        {
            try {
                DecompressAndCopy(assets.assetRooms, FileIO.PATH_SAVE_ROOMS);
            } catch (System.Exception e) {
                Debug.LogError("Could not uncompress rooms: " + e);
            }
        }
        if (projects)
        {
            try {
                DecompressAndCopy(assets.assetProjects, FileIO.PATH_SAVE_PROJECTS);
            } catch (System.Exception e) {
                Debug.LogError("Could not uncompress projects: " + e);
            }
        }
        
    }

    internal static void CopyRecursive(string source, string destination, bool replaceExisting = true)
    {
        if (!Directory.Exists(source))
            return;

        EnsureDirectory(destination);

        // Debug.Log("Copying from "+source+" to "+destination);

        foreach (string file in Directory.GetFiles(source))
        {
            var fileName = Path.GetFileName(file);
            var destFile = Path.Combine(destination, fileName);
            // Debug.Log("Decompressing file " + fileName + " to " + destFile);
            if (File.Exists(destFile) && !replaceExisting)
                continue;
            File.Copy(file, destFile, true);
        }

        foreach (string dir in Directory.GetDirectories(source))
        {
            var dirName = Path.GetFileName(dir);
            var destDir = Path.Combine(destination, dirName);
            CopyRecursive(dir, destDir, replaceExisting);
        }
    }

    internal static bool DecompressAndCopy(TextAsset zip, string finalPath, bool replaceExisting = true, System.Action<bool, string> onComplete = null)
    {
        return DecompressAndCopy(zip.bytes, finalPath, replaceExisting, onComplete);
    }
    internal static bool DecompressAndCopy(string filePath, string finalPath, bool replaceExisting = true, System.Action<bool, string> onComplete = null)
    {
        return DecompressAndCopy(File.ReadAllBytes(filePath), finalPath, replaceExisting, onComplete);
    }
    internal static bool DecompressAndCopy(byte[] bytes, string finalPath, bool replaceExisting = true, System.Action<bool, string> onComplete = null)
    {
        var tempPath = PATH_TEMP;

        try
        {
            if (Directory.Exists(tempPath))
                Directory.Delete(tempPath, true);

            EnsureDirectory(tempPath);

            CompressionTools.DecompressZip(bytes, tempPath);

            // Copy all files and directories
            CopyRecursive(tempPath, finalPath, replaceExisting);

            // Delete temp directory
            Directory.Delete(tempPath, true);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Could not uncompress file: " + e);
            onComplete?.Invoke(false, "Could not uncompress file: " + e.Message);
            return false;
        }
        onComplete?.Invoke(true, "");
        return true;
    }

    internal static void GetDependencies(AssetType type, string guid, out List<string> dependencies)
    {
        dependencies = new List<string>();

        switch(type)
        {
            case AssetType.Room:
            if (!RoomFactory.TryGet(guid, out var roomAsset))
                break;
                
            roomAsset.Room.GetDependencies(out ListUtils._lStr);
            
            break;
        }
    }

    internal static bool PackageAsset(AssetType type, string guid, out string zipPath)
    {
        zipPath = "";
        // 
        var pathRoot = Path.Combine(PATH_TEMP, guid);
        try
        {
            if (Directory.Exists(pathRoot))
                Directory.Delete(pathRoot, true);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Could not delete directory " + pathRoot + ": " + e);
            return false;
        }

        EnsureDirectory(pathRoot);
        
        var pathAnimations = EnsureDirectory(
            Path.Combine(pathRoot, Path.GetRelativePath(PATH_SAVE_ROOT, PATH(AssetType.Animation))
        ));
        
        var pathRooms = EnsureDirectory(
            Path.Combine(pathRoot, Path.GetRelativePath(PATH_SAVE_ROOT, PATH(AssetType.Room))
        ));

        var pathProjects = EnsureDirectory(
            Path.Combine(pathRoot, Path.GetRelativePath(PATH_SAVE_ROOT, PATH(AssetType.Project))
        ));

        string ext = ".zip";
        switch(type)
        {
            case AssetType.Project:
            {
                ext = PACKAGE_EXT_PROJECT;

            // copy room files
            if (!ProjectFactory.TryGet(guid, out var projectAsset))
            {
                Debug.LogError("Could not find project " + guid);
                return false;
            }
            projectAsset.fileInfo.CopyTo(pathProjects);

            // copy anim files
            projectAsset.Project.GetDependencies(out ListUtils._lStr);
            for(int i = 0; i < ListUtils._lStr.Count; i++)
            {
                if (!AnimationFactory.TryGet(ListUtils._lStr[i], out var animAsset))
                    continue;
                animAsset.fileInfo.CopyTo(pathAnimations);
            }
            }
        break;
            case AssetType.Room:
            {
                ext = PACKAGE_EXT_ROOM;
            // get all room anim dependencies

            // copy room files
            if (!RoomFactory.TryGet(guid, out var roomAsset))
            {
                Debug.LogError("Could not find room " + guid);
                return false;
            }
            roomAsset.fileInfo.CopyTo(pathRooms);

            // copy anim files
            roomAsset.Room.GetDependencies(out ListUtils._lStr);
            for(int i = 0; i < ListUtils._lStr.Count; i++)
            {
                if (!AnimationFactory.TryGet(ListUtils._lStr[i], out var animAsset))
                    continue;
                animAsset.fileInfo.CopyTo(pathAnimations);
            }
            }
        break;

            case AssetType.Animation:
            {
                ext = PACKAGE_EXT_ANIM;

            if (!AnimationFactory.TryGet(guid, out var animAsset))
            {
                Debug.LogError("Could not find animation " + guid);
                return false;
            }
            animAsset.fileInfo.CopyTo(pathAnimations);

            }
        break;
        }

        ListUtils._lStr.Clear();

        zipPath = Path.Combine(pathRoot, guid + ext);
        try 
        {
            var zipBytes = CompressionTools.CompressFolder(pathRoot);
            File.WriteAllBytes(zipPath, zipBytes);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save animation: " + e.Message);
            return false;
        }

        Debug.Log("Saved file package (type " + type + ") to " + zipPath);
        return true;
    }

    
    static NativeShare share;
    public static bool ShareAsset(AssetType type, string guid, System.Action<bool, string> onComplete = null)
    {
        bool success = false;
        string packagePath = "";
        
        if (share == null)
            share = new NativeShare();
        share.Clear();

        switch(type)
        {
            case AssetType.Project:
            {
                if (!ProjectFactory.TryGet(guid, out var projectAsset))
                    break;
                success = PackageAsset(type, guid, out packagePath);

                share.AddFile(packagePath);

                // if (roomAsset.Thumbnail)
                //     share.AddFile( roomAsset.Thumbnail );
            }
            break;
            case AssetType.Room:
            {
                if (!RoomFactory.TryGet(guid, out var roomAsset))
                    break;
                success = PackageAsset(type, guid, out packagePath);

                share.AddFile(packagePath);

                // if (roomAsset.Thumbnail)
                //     share.AddFile( roomAsset.Thumbnail );
            }
            break;
            case AssetType.Animation:
            {
                if (!AnimationFactory.TryGet(guid, out var animAsset))
                    break;
                success = PackageAsset(type, guid, out packagePath);

                share.AddFile(packagePath);

                // if (animAsset.Thumbnail)
                //     share.AddFile( animAsset.Thumbnail );
            }
            break;
            case AssetType.AnimationAsGIF:
            {
                if (!AnimationFactory.TryGet(guid, out var animAsset))
                    break;
                success = PackageAsset(type, guid, out packagePath);

                share.AddFile(packagePath);

                // if (animAsset.Thumbnail)
                //     share.AddFile( animAsset.Thumbnail );
            }
            break;
            }

        // Use sharing lib
        if (!success)
        {
            onComplete?.Invoke(false, "Failed to package asset");
            return false;
        }
        
        share.SetCallback((result, shareTarget) => {
            Debug.Log("Share result: " + result + ", target=" + shareTarget);
            switch(result)
            {
                case NativeShare.ShareResult.Shared:
                onComplete?.Invoke(true, "Shared");
                break;
                case NativeShare.ShareResult.NotShared:
                onComplete?.Invoke(true, "Cancelled");
                break;
                case NativeShare.ShareResult.Unknown:
                onComplete?.Invoke(false, "Unkown");
                break;
            }
        });
        Debug.Log("Calling share");
        share.Share();

        return success;
    }

    public static bool ImportAssetAndLoad(AssetType type, string filePath, bool load = true, System.Action<bool, string> onComplete = null)
    {
        // Load room
        var guid = Path.GetFileNameWithoutExtension(filePath);
        if (!File.Exists(filePath))
        {
            Debug.LogWarning("File does not exist: " + filePath);
            onComplete?.Invoke(false, "File does not exist: " + filePath);
            return false;
        }

        if (!DecompressAndCopy(filePath, PATH_SAVE_ROOT, false, (success, msg) => onComplete?.Invoke(success, msg)))
            return false;

        AnimationFactory.Refresh();
        RoomFactory.Refresh();

        if (load)
        {
            switch(type)
            {
                case AssetType.Project:
                throw new System.NotImplementedException();
                break;
                case AssetType.Room:
                RoomLoader.Instance.LoadRoom(guid);
                break;
                case AssetType.Animation:
                WorldStudioMain.instance.viewManager.OpenView<DoodleStudioView>();
                DoodleStudio.DoodleStudioMain.instance.viewManager.GetView<DoodleStudio.DrawView>().LoadFile(guid);
                break;
            }
        }

        onComplete?.Invoke(true, "");
        return true;

    }

    public static void CheckFileArgs()
    {
        string[] args = System.Environment.GetCommandLineArgs();
        if (args.Length > 1) {
            string filePath = args[1];
            Debug.Log("Detected file arg: " + filePath);
            switch(Path.GetExtension(filePath))
            {
                case PACKAGE_EXT_PROJECT:
                {
                   ImportAssetAndLoad(AssetType.Project, filePath);
                }
                break;
                case PACKAGE_EXT_ROOM:
                {
                   ImportAssetAndLoad(AssetType.Room, filePath);
                }
                break;
                case PACKAGE_EXT_ANIM:
                {
                    ImportAssetAndLoad(AssetType.Animation, filePath);
                }
                break;
            }
        }
    }

    public static void OpenFilePicker(AssetType type, System.Action<string> cb)
    {
        string[] ext = null;
        var ext_rmv_ptn = @"^\.";
        switch(type)
        {
            case AssetType.Project:
            ext = new string[] { Regex.Replace(PACKAGE_EXT_PROJECT,ext_rmv_ptn,""), "com.fernantastic.doodlestudioworlds.project" };
            break;
            case AssetType.Room:
            ext = new string[] { Regex.Replace(PACKAGE_EXT_ROOM,ext_rmv_ptn,""), "com.fernantastic.doodlestudioworlds.room" };
            break;
            case AssetType.Animation:
            ext = new string[] { Regex.Replace(PACKAGE_EXT_ANIM,ext_rmv_ptn,""), "com.fernantastic.doodlestudioworlds.room" };
            break;
            case AssetType.ExternalImage:
            ext = new string[] { "png", "jpg", "jpeg" };
            break;
        }
        NativeFilePicker.PickFile((path) => cb?.Invoke(path), ext);
    }

    public static bool OpenPhotoPicker(System.Action<string> cb)
    {
        switch(NativeGallery.GetImageFromGallery((path) => cb?.Invoke(path), "Select an image", "image/*"))
        {
            case NativeGallery.Permission.Granted:
            return true;
            case NativeGallery.Permission.ShouldAsk:
            if (NativeGallery.RequestPermission(NativeGallery.PermissionType.Read, NativeGallery.MediaType.Image) == NativeGallery.Permission.Granted)
            {
                return OpenPhotoPicker(cb);
            }
            return false;
            case NativeGallery.Permission.Denied:
            Debug.LogWarning("Permission denied to read images");
            return false;
        }
        return false;
    }

}
}