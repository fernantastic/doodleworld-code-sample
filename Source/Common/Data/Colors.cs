using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DoodleStudioWorld
{
// Colors used in the GUI
public class Colors
{
    
    public static readonly ColorEx BUTTON_IDLE =        new ColorEx( "#FFFFFF" );
    public static readonly ColorEx BUTTON_HIGHLIGHT =   new ColorEx( "#EDED40" );
    
    public static readonly ColorEx TIMELINE_FRAME_BG_ON =   new ColorEx( "#FFFFFF", .62f );
    public static readonly ColorEx TIMELINE_FRAME_BG_CURRENT =   new ColorEx( "#B7B7B7", .62f );
    public static readonly ColorEx TIMELINE_FRAME_BG_OFF =   new ColorEx( "#BFBBA7", .22f );

    public static readonly ColorEx DRAWING_CHECKERBOARD_LIGHT =   new ColorEx( "#FFFFFF" );
    public static readonly ColorEx DRAWING_CHECKERBOARD_DARK =   new ColorEx( "#383838" );

    public static readonly Color TEXTURE_INIT =           new Color( 0,0,0, 0.0f );


    const string INIT_HEX = "init";

    public static readonly ColorEx[] SWATCHES_DEFAULT = ColorEx.FromStrings(new string[] {
        "000000","ffffff","c0c0c0","ea3f34","fff732","80f200","77fafc","0049fb",
        "e660ff","fff987","7df37e","a2fbfc","798dfc","e94887","ef8751","808080",
        "751b14","827c14","3d7900","387d7e","001f7e","722b80","817d43","183e3f",
        "208bfc","0d457e","6a4efc","784315", INIT_HEX
    });

    internal static List<string> GetSwatches()
    {
        var l = new List<string>();
        foreach(var c in SWATCHES_DEFAULT)
        {
            l.Add(c.hex);
        }
        return l;
    }

    internal static Color GetColorSafe(int index, ColorEx[] colors)
    {
        var c = Color.clear;
        if (index < colors.Length - 1)
            c = colors[index].color;
        return c;
    }

    public class ColorEx {
        internal string hex { private set; get; }
        public readonly Color color;
        public ColorEx(string hex, float a = 1.0f)
        {
            if (hex == INIT_HEX)
            {
                this.hex = "#00000000";
                color = TEXTURE_INIT;
                return;
            }
            if (!hex.StartsWith("#"))
                hex = "#" + hex;
            this.hex = hex;
            ColorUtility.TryParseHtmlString(hex, out color);
            color.a = a;
        }
        public ColorEx(Color color)
        {
            this.color = color;
            hex = ColorUtility.ToHtmlStringRGBA(color);
        }

        internal static ColorEx[] FromStrings(string[] colors)
        {
            var l = new ColorEx[colors.Length];
            for(int i = 0; i < colors.Length; i++)
            {
                l[i] = new ColorEx(colors[i]);
            }
            return l;
        }
    }
}
}