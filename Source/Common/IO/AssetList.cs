using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using System.IO;
using System.Threading;
using System.Linq;

namespace DoodleStudioWorld
{
using FileDescriptor = FileIO.FileDescriptor;

// A list of assets that get loaded from disk, and can be refreshed 
public class AssetList
{
    internal UnityAction<string> OnFileAdded;
    internal UnityAction<string> OnFileRemoved;

    internal FileIO.AssetType assetType;

    public List<FileDescriptor> LoadedFiles { get { return files; }}
    public int Count { get { return LoadedFiles.Count; }}
    
    public AssetList(FileIO.AssetType type)
    {
        this.assetType = type;

        files = new List<FileDescriptor>();
        filesDict = new Dictionary<string, FileDescriptor>();
    }

    List<FileDescriptor> files;
    Dictionary<string, FileDescriptor> filesDict;

    public void Refresh()
    {
        // Animations to add
        ListUtils._lFileDescriptors = FileIO.GetAllAssetsOnDisk(assetType).Where(x => !filesDict.ContainsKey(x.guid)).ToList();
        foreach(var f in ListUtils._lFileDescriptors)
        {
            Add(f);
        }

        if (ListUtils._lFileDescriptors.Count > 0)
            Debug.Log("Added " + ListUtils._lFileDescriptors.Count + " assets of type " + assetType + " to list.");

        ListUtils._lStr = new List<string>();
        foreach(var f in files)
        {
            if (
                // File is missing
                !f.Validate()
            )
            {
                ListUtils._lStr.Add(f.guid);
            }
        }
        
        foreach(var k in ListUtils._lStr)
        {
            Remove(k);
        }

        if (ListUtils._lStr.Count > 0)
            Debug.Log("Removed " + ListUtils._lStr.Count + " assets of type " + assetType + " from list.");
    }

    public FileDescriptor GetFile(string guid, bool refreshFromDisk = false)
    {
        if (refreshFromDisk || filesDict.Count == 0)
            Refresh();
        
        if (filesDict.ContainsKey(guid))
            return filesDict[guid];
        
        return new FileDescriptor();
    }

    void Add(FileDescriptor f)
    {
        files.Add(f);
        filesDict.Add(f.guid, f);
        OnFileAdded?.Invoke(f.guid);
    }
    internal void Remove(string guid)
    {
        if(!FileIsLoadedAndExists(guid))
            return;

        files.Remove(filesDict[guid]);
        OnFileRemoved?.Invoke(guid);
        filesDict.Remove(guid);
    }

    public bool FileIsLoadedAndExists(string guid)
    {
        return GetFile(guid).Validate();
    }

    internal void OnShow()
    {
        Refresh();
    }
    
}
}