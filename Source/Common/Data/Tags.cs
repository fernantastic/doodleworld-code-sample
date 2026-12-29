using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Linq;

namespace DoodleStudioWorld
{
public static class Tags
{
    public delegate void OnTagsChanged();
    public static OnTagsChanged onTagsChanged;

    public static string TAGS_BUILT_IN_STR = @"
        furniture, decoration, art, wall, floor, ceiling, window, door, fence, road, nature, plant, sky, character, landscape, building, 
        face,
    ";


    // use regex on TAGS_BUILT_IN_STR to removes whitespace and newlines and get values separated by comma, then turn into a list
    public static List<string> _builtinTags;
    public static List<string> TAGS_BUILT_IN { get {
        if (_builtinTags == null)
        {
            _builtinTags = new List<string>();
            _builtinTags.AddRange(Regex.Split(TAGS_BUILT_IN_STR.Trim(), @"[\s,]+"));
            _builtinTags.RemoveAll(s => s == "");
            // remove duplicates
            _builtinTags = _builtinTags.Distinct().ToList();
        }
        return _builtinTags;
    }}
    public static string TAG_BUBBLECONTENT = @"_BUBBLE-CONTENT";
    public static List<string> _hiddenTags = new List<string> {
        TAG_BUBBLECONTENT
    };

    public static bool TagExists(string tag)
    {
        return !string.IsNullOrEmpty(tag) && ALL_TAGS.Contains(tag);
    }
    public static bool TagIsHidden(string tag)
    {
        return _hiddenTags.Contains(tag);
    }
    public static void TryAddTag(string tag)
    {
        if (TagIsHidden(tag))
            return;

        if (!TagExists(tag.ToLower()))
        {
            ALL_TAGS.Add(tag.ToLower());
            onTagsChanged?.Invoke();
        }
    }

    public static List<string> _allTags;
    public static List<string> ALL_TAGS { get {
        if (_allTags == null)
        {
            _allTags = new List<string>();
            _allTags.AddRange(TAGS_BUILT_IN);
        }
        return _allTags;
    }}
}
}