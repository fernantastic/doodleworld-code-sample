using System;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld.WorldStudio
{
public static class Tooltip
{
    public static void Show(string text, bool withFade = true, float durationMultiplier = 1f)
    {
        WorldStudioMain.instance.viewManager.GetView<MainView>().ShowTooltip(text, withFade, durationMultiplier);
    }
    public static void Hide()
    {
        WorldStudioMain.instance.viewManager.GetView<MainView>().HideTooltip();
    }

    public static void ShowOnOff(string text, bool value)
    {
        Show(text + ": " + (value ? "On" : "Off"));
    }

    public static string EnumLabel(Enum value, string[] labels)
    {
        if (labels == null || labels.Length == 0)
        {
            return string.Empty;
        }

        int index = Convert.ToInt32(value);

        if (index >= 0 && index < labels.Length)
        {
            return labels[index];
        }

        return string.Empty;
    }
    public static string EnumLabel<T>(T value, Dictionary<T, string> labels)
    {
        if (labels == null || labels.Count == 0)
        {
            return string.Empty;
        }

        if (labels.ContainsKey(value))
        {
            return labels[value];
        }

        return string.Empty;
    }
}
}