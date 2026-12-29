using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.WorldStudio
{
public static class ExportUtils
{
    
    internal static bool ExportRoomAsFBX(string guid, out string fbxPath)
    {
        fbxPath = "";
        // 
        var pathRoot = Path.Combine(FileIO.PATH_TEMP, guid);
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

        FileIO.EnsureDirectory(pathRoot);
        
        var pathRooms = FileIO.EnsureDirectory(
            Path.Combine(pathRoot, Path.GetRelativePath(FileIO.PATH_SAVE_ROOT, FileIO.PATH(FileIO.AssetType.Room))
        ));

        string ext = ".zip";

        // copy room files
        if (!RoomFactory.TryGet(guid, out var roomAsset))
        {
            Debug.LogError("Could not find room " + guid);
            return false;
        }
        roomAsset.fileInfo.CopyTo(pathRooms);

        ListUtils._lStr.Clear();

        fbxPath = Path.Combine(pathRoot, guid + ext);
        try 
        {
            var bytes = new byte[0];
            File.WriteAllBytes(fbxPath, bytes);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to export room: " + e.Message);
            return false;
        }

        Debug.Log($"Exported room {guid} to {fbxPath}");
        return true;
    }

}
}