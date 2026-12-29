using System.Collections;
using System.Collections.Generic;

namespace DoodleStudioWorld
{
public static class Placement
{
    public const float SKY_STICKER_SIZE_MULTIPLIER = 60;

    [System.Serializable]
    public enum Size
    {
        Unit = 1,
        
        Flower = 10,
        Dog = 20,
        Human = 40,
        
        Wall = 45,
        Tree = 50,

        Building = 80,

        Stadium = 100
    }
    public static Dictionary<Size, string> SIZE_LABELS = new Dictionary<Size, string>() {
        { Size.Flower,      "Flower" },
        { Size.Dog,         "Dog, Plant" },
        { Size.Human,       "Human, Furniture" },
        { Size.Wall,        "Wall" },
        { Size.Tree,        "Tree" },
        { Size.Building,    "Building" },
        { Size.Stadium,     "Stadium" },
    };
    public static List<Size> SIZE_GUI_ORDER = new List<Size>() {
        Size.Flower, Size.Dog, Size.Human, Size.Wall, Size.Tree, Size.Building, Size.Stadium
    };


    [System.Serializable]
    public enum PlaceMode
    {
        None,

        StandingSingle, // Quad, standing
        Road,           // Line strip, on mesh surface
        Fence,          // Line strip, standing
        Sticker,        // Quad, on mesh surface
        Area,           // Spawned on brushed area (spline for now)
        Texture         // As texture on surface hit

    }
    public static Dictionary<PlaceMode, string> PLACEMODE_LABELS = new Dictionary<PlaceMode, string>() {
        { PlaceMode.StandingSingle,         "Standing" },
        { PlaceMode.Road,                   "Road/Vine" },
        { PlaceMode.Fence,                  "Fence" },
        { PlaceMode.Sticker,                "Sticker" },
        { PlaceMode.Area,                   "Grass" },
        { PlaceMode.Texture,                "Wallpaper" },
    };
    public static List<PlaceMode> PLACEMODE_GUI_ORDER = new List<PlaceMode>() {
        PlaceMode.StandingSingle,
        PlaceMode.Road,
        PlaceMode.Fence,
        PlaceMode.Sticker,
        PlaceMode.Area,
        PlaceMode.Texture,
    };
    [System.Serializable]
    public enum FlipMode
    {
        None,
        Horizontal,
        Vertical,
        Both
    }

    // Backwards Compatibility
    internal static bool IsDeprecatedSize(Size size) { return (int)size != 1 && (int)size < 10; }
    internal static void UpgradeSize(Size size, out Size newsize)
    {
        newsize = Size.Human;
        switch((int)size)
        {
            case 2: newsize = Size.Flower; break; // Ant
            case 3: newsize = Size.Dog; break; // Dog
            case 4: newsize = Size.Dog; break; // Mario
            case 5: newsize = Size.Human; break; // Human
            case 6: newsize = Size.Building; break; // Building
            case 7: newsize = Size.Stadium; break; // Stadium
        }
    }
    public static float GetSize(Size size)
    {
        if (IsDeprecatedSize(size))
            UpgradeSize(size, out size);

        float s = 1;
        switch(size)
        {
            case Placement.Size.Flower:     s = 0.5f; break;
            case Placement.Size.Dog:        s = 1f; break;
            case Placement.Size.Human:      s = 2f; break;
            case Placement.Size.Wall:       s = 4f; break;

            case Placement.Size.Tree:       s = 6f; break;
            case Placement.Size.Building:   s = GetSize(Size.Wall) * 3f; break;
            case Placement.Size.Stadium:    s = GetSize(Size.Wall) * 6f; break;
        }
        return s;
    }
    // parse size from number to enum, get the closest one
    public static Size GetSize(float size)
    {
        if (size < GetSize(Size.Flower) + 0.5f)
            return Size.Flower;
        if (size < GetSize(Size.Dog) + 0.5f)
            return Size.Dog;
        if (size < GetSize(Size.Human) + 0.5f)
            return Size.Human;
        if (size < GetSize(Size.Wall) + 0.5f)
            return Size.Wall;
        if (size < GetSize(Size.Tree) + 0.5f)
            return Size.Tree;
        if (size < GetSize(Size.Building) + 0.5f)
            return Size.Building;
        return Size.Stadium;
    }


    public static float GetTiledTextureSize(Size size)
    {
        return 1f / GetSize(size);
    }
}
}
