using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DoodleStudioWorld
{
public static class PreferencesManager
{
    public static Preferences Preferences { get; private set;}

    static string prefsSavePath { get { return FileIO.PATH_SAVE_PREFS; }}

    private static bool DeviceHasStoredPreferences()
    {
        return File.Exists(prefsSavePath);
    }

    private static string RetrievePreferencesFromDevice()
    {
        return File.ReadAllText(prefsSavePath);
    }

    private static void StorePreferencesOnDevice(string serializedPrefs)
    {
        FileIO.EnsureDirectory(Path.GetDirectoryName(prefsSavePath));

        if (!File.Exists(prefsSavePath))
            File.Create(prefsSavePath);

        File.WriteAllText(prefsSavePath, serializedPrefs);
    }


    // Load preferences from device storage
    public static void Load()
    {
        // Check if preferences are stored on device
        if (DeviceHasStoredPreferences())
        {
            // Retrieve serialized preferences object from device storage
            string serializedPrefs = RetrievePreferencesFromDevice();
            // Deserialize the object and return it
            Preferences = FileIO.Deserialize<Preferences>(serializedPrefs);
        }
        else
        {
            // Return default preferences
            Preferences = Preferences.GetDefaultPreferences();
        }
    }

    public static void Store(Preferences prefs)
    {
        string serializedPrefs = FileIO.Serialize(prefs);
        StorePreferencesOnDevice(serializedPrefs);
    }

    public static void ResetToDefaults()
    {
        Preferences = Preferences.GetDefaultPreferences();
        Store(Preferences);
    }
    
}
}