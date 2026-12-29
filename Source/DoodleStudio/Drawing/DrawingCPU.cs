// #define SUPPORT_CUSTOM_BRUSH
// #define SUPPORT_CUSTOM_PATTERN
// #define SUPPORT_TOOL_REPLASER
// #define SUPPORT_SIZE_BY_VELOCITY

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DoodleStudioWorld.DoodleStudio.Legacy;

namespace DoodleStudioWorld.DoodleStudio
{

using SymmetryMode = DrawViewState.SymmetryMode;

public static class DrawingCPU
{

    static bool m_UnsavedChangesPresent;

    static Texture2D m_GrabImage;
    static Texture2D m_GrabImageSmearCopy;
    
	// internal static void OnUndoRedoPerformed() {
	// 	m_NeedsUIRedraw = true;
	// 	foreach (var k in m_KeyFrames) {
	// 	Debug.Assert(k.Texture.texture != null);
	// 	if (k.Texture.texture == null) continue;
	// 	// Update local buffers to actual texture
	// 	k.Texture.pixels = k.Texture.texture.GetPixels32 ();
	// 	k.Texture.Apply (true);
	// 	}
    //     m_FloodFillOps.Clear();
    // }


    internal static void Stamp(DrawViewState state, SerializableTexture2D Layer, 
    float X, float Y, Texture2D Brush, bool ReplaceAlpha = true, float Size = 1, 
    Color? TintColor = null, float InsideRadius = -1, bool checkSymmetry = true
    ) {
    // get dest rect
    var destrect = new Rect (Vector2.zero, Vector2.one * Layer.texture.height * state.GetBrushSize() * Size);
    destrect.center = new Vector2 (X, Y);
    destrect.width = Mathf.Max (destrect.width, 1);
    destrect.height = Mathf.Max (destrect.height, 1);

    Color tint = TintColor.GetValueOrDefault();
    if (TintColor != null) {
      // Dilate: Avoid black borders by setting transparent pixels' color
      for (int xx = -3; xx < destrect.width + 3; xx++) {
        for (int yy = -3; yy < destrect.height + 3; yy++) {
          var destx = (int)destrect.x + xx;
          var desty = (int)destrect.y + yy;
          SetTransparentColor(state, Layer, destx, desty, tint);
        }
      }
    }
    
    var center = new Vector2(destrect.width * .5f, destrect.height * .5f);
    for (int xx = 0; xx < destrect.width; xx++) {
      for (int yy = 0; yy < destrect.height; yy++) {
        if (InsideRadius > 0) {
          var pt = new Vector2(xx, yy);
          if (Vector2.Distance(pt, center) > InsideRadius)
            continue;
        }
        var destx = (int)destrect.x + xx;
        var desty = (int)destrect.y + yy;
        if (!IsPixelDrawable(state, Layer, ref destx, ref desty))
          continue;
        var brushColor = Brush.GetPixelBilinear ((float)xx / destrect.width, (float)yy / destrect.height);

        var targetColor = TintColor != null ? tint : brushColor;
        var prevColor = Layer.GetPixelFastNoBuffer (destx, desty);
        var newColor = ReplaceAlpha ? targetColor : Color.Lerp (prevColor, targetColor, brushColor.a);
        SetPixel (state, Layer, destx, desty, newColor, checkSymmetry);
      }
    }
  }

  /// <summary>
  /// Draw into the texture
  /// </summary>
  internal static void DrawAt(DrawViewState state, SerializableTexture2D Layer, Vector4[] reflectedPoints, float X, float Y, Color BrushColor, float Size = 1) {
    var texture = Layer.texture;
    if (texture == null)
      return;
    if (Mathf.Approximately (Size, 0))
    {
        Debug.Log("Brush is zero size");
      return;
    }
    int x = Mathf.FloorToInt (X);
    int y = Mathf.FloorToInt (Y);
    Layer.EnsurePixelsArray();

    #if SUPPORT_CUSTOM_BRUSH
    if (state.currentTool == DrawViewState.Tool.Brush && DrawPrefs.Instance.m_CustomBrush) {
      Stamp(Layer, X, Y, DrawPrefs.Instance.m_CustomBrush, false, Size, BrushColor, -1, false);
      foreach(var p in reflectedPoints)
        Stamp(Layer, p.x, p.y, DrawPrefs.Instance.m_CustomBrush, false, Size, BrushColor, -1, false);
    } else 
    #endif
    {
      if (state.currentTool != DrawViewState.Tool.Eraser) {
        // Dilate: Avoid black borders by setting transparent pixels' color   // TODO: only do it for pixels outside the circle
        var dilateSize = Vector2.one * Mathf.Ceil(texture.height * state.GetBrushSize() * Size + 5);
        SetTransparentColor(state, Layer, new Rect(x - dilateSize.x * .5f, y - dilateSize.y * .5f, dilateSize.x, dilateSize.y), BrushColor);
        foreach(var p in reflectedPoints)
          SetTransparentColor(state, Layer, new Rect(p.x - dilateSize.x * .5f, p.y - dilateSize.y * .5f, dilateSize.x, dilateSize.y), BrushColor);
      }

      DrawCircle (state, Layer, x, y, texture.height * 0.5f * state.GetBrushSize() * Size, BrushColor);
    }
    //texture.Apply();  // moved to Layer.Apply()
  }

  internal static void SetTransparentColor(DrawViewState state, SerializableTexture2D Layer, int x, int y, Color color) {
    if (!IsPixelDrawable(state, Layer, ref x, ref y))
      return;
    var prevColor = Layer.GetPixelFastNoBuffer (x, y);
    if (prevColor.a < 1) {
      SetPixel (state, Layer, x, y, 
        new Color(color.r, color.g, color.b, prevColor.a),
        false // don't do this on the symmetry points, so the previous color check is correct
      );
    }
  }

  // Sets the color of a rect's pixels while keeping the alpha value intact, to avoid black borders
  internal static void SetTransparentColor(DrawViewState state, SerializableTexture2D Layer, Rect destrect, Color color) {
    destrect.width = Mathf.Max (destrect.width, 1);
    destrect.height = Mathf.Max (destrect.height, 1);
    for (int xx = 0; xx < destrect.width; xx++) {
      for (int yy = 0; yy < destrect.height; yy++) {
        var destx = (int)destrect.x + xx;
        var desty = (int)destrect.y + yy;
        SetTransparentColor(state, Layer, destx, desty, color);
      }
    }
  }

  internal static void DrawCircle(DrawViewState state, SerializableTexture2D Layer, int centerx, int centery, float radius, Color BrushColor) {
    int x, y, px, nx, py, ny, d;
    Layer.EnsurePixelsArray();
    for (x = 0; x <= radius; x++) {
      d = (int)Mathf.Ceil (Mathf.Sqrt (radius * radius - x * x));
      for (y = 0; y <= d; y++) {
        px = centerx + x;
        nx = centerx - x;
        py = centery + y;
        ny = centery - y;

        SetPixel (state, Layer, px, py, BrushColor);
        SetPixel (state, Layer, nx, py, BrushColor);

        SetPixel (state, Layer, px, ny, BrushColor);
        SetPixel (state, Layer, nx, ny, BrushColor);

      }
    }
    Layer.UpdateTextureFromBuffer ();
  }

  internal static bool IsPixelDrawable(DrawViewState state, SerializableTexture2D Layer, ref int x, ref int y) {
    if (state.patternMode != DrawViewState.PatternMode.Disabled) {
      x = (int)Mathf.Repeat(x, Layer.width);
      if (state.patternMode == DrawViewState.PatternMode.Horizontal && !Layer.rect.Contains(x, y))
        return false;
      y = (int)Mathf.Repeat(y, Layer.height);
      return true;
    }
    if (!Layer.rect.Contains(x, y))
      return false;
    return true;
  }

  // this'll get called thousands of times!
  internal static void SetPixel(DrawViewState state, SerializableTexture2D Layer, int x, int y, Color32 color, bool checkSymmetry = true) {
    if (!IsPixelDrawable(state, Layer, ref x, ref y))
      return;
    
    if (state.currentTool == DrawViewState.Tool.Eraser) {
      color = Layer.GetPixelFastNoBuffer(x, y);
      color.a = 0;
    }
    if (checkSymmetry) {
        var sm = state.symmetryMode;
      if (sm == SymmetryMode.Horizontal || sm == SymmetryMode.Fourways)
        SetPixel (state, Layer, Mathf.Abs (Layer.width - 1 - x), y, color, false);
      if (sm == SymmetryMode.Vertical || sm == SymmetryMode.Fourways || sm == SymmetryMode.PlayingCard)
        SetPixel (state, Layer, sm == SymmetryMode.PlayingCard ? Mathf.Abs(x - Layer.width) : x, Mathf.Abs (Layer.height - 1 - y), color, false);
      if (sm == SymmetryMode.Fourways)
        SetPixel (state, Layer, Mathf.Abs (Layer.width - 1 - x), Mathf.Abs (Layer.height - 1 - y), color, false);
      if (sm == SymmetryMode.Radial) {
        int s = PreferencesManager.Preferences.RadialSymmetryRepetitions;
        for(int i = 1; i < s; i++) {
          var v = new Vector2(x, y);
          v -= new Vector2(Layer.width * .5f, Layer.height * .5f);
          v = v.Rotate(((float)i / (float)s) * 360f);
          v += new Vector2(Layer.width * .5f, Layer.height * .5f);
          var xx = Mathf.RoundToInt(v.x);
          var yy = Mathf.RoundToInt(v.y);
          // Now we make sure the resulting point is repeated if in pattern mode to avoid clipping
          IsPixelDrawable(state, Layer, ref xx, ref yy);
          SetPixel(state, Layer, xx, yy, color, false);
        }
      }
    }

    if(state.currentTool == DrawViewState.Tool.Brush)
    {
      bool skip = false;
      switch (state.brushToolSettings.alphaMode)
      {
        case BrushTool.AlphaMode.PaintOnlyBehind:
          if (Layer.GetPixelFastNoBuffer(x, y).a > 0)
            skip = true;;
        break;
        case BrushTool.AlphaMode.PaintOnlyInside:
          if (Layer.GetPixelFastNoBuffer(x, y).a < 0.01f)
            skip = true;;
        break;
        case BrushTool.AlphaMode.IgnoreStrokes:
          var col = Layer.GetPixelFastNoBuffer(x, y);
          if (col.a > 0.5 && col.r * col.g * col.b < 0.025f)
            skip = true;
        break;
      }
      if (skip)
        return;
    }

    #if SUPPORT_CUSTOM_PATTERN
    if ((state.currentTool == DrawViewState.Tool.Brush || state.currentTool == DrawViewState.Tool.Bucket) && Main.instance.preferences.CustomPattern) {
      int w = Main.instance.preferences.CustomPattern.width;
      int h = Main.instance.preferences.CustomPattern.height;
      float a = (float)w / (float)h;
      var pc = Main.instance.preferences.CustomPattern.GetPixel(
        (int)Mathf.Repeat(((float)x / (float)Layer.width) * w * a * Preferences.PATTERN_REPETITIONS, w),
        (int)Mathf.Repeat(((float)y / (float)Layer.height) * h * Preferences.PATTERN_REPETITIONS, h)
      );
      if (pc.a > 0 && new Color(pc.r, pc.g, pc.b, pc.a).grayscale < 1) // TODO: optimize
        color = pc;
    }
    #endif

    Layer.SetPixelFastNoBuffer (x, y, color);
    
    m_UnsavedChangesPresent = true;
  }

  internal static void LineTo(DrawViewState state, SerializableTexture2D Layer, Vector4[] reflectedPoints, float fromX, float fromY, float toX, float toY, Color BrushColor, float Size = 1) {
    Layer.EnsurePixelsArray();
    
    var from = new Vector2(fromX, fromY);
    var to = new Vector2 (toX, toY);
    if ((to - from).magnitude >= 1) {
      #if USE_OPTIMIZED_LINE_DRAWING
      PlotLineWidth(Layer, (int)fromX, (int)fromY, (int)toX, (int)toY, Size * BrushSize * Layer.height, BrushColor);
      #else
      var dir = (to - from).normalized;
      while ((to - from).magnitude > Preferences.LINE_TO_FREQUENCY) {
        from += dir * 1.0f;
        DrawAt (state, Layer, reflectedPoints, from.x, from.y, BrushColor, Size);
      }
      #endif
    }
    DrawAt (state, Layer, reflectedPoints, toX, toY, BrushColor, Size);
    Layer.UpdateTextureFromBuffer();
  }

  internal static void setPixelColor(DrawViewState state, SerializableTexture2D Layer, Color color, int x, int y, float alpha)
  {
    color.a *= 1.0f-alpha/255f;
    SetPixel(state, Layer, x, y, color);
  }

  /////

  internal static void PlotLineWidth(DrawViewState state, SerializableTexture2D Layer, int x0, int y0, int x1, int y1, float wd, Color color)
  { 
    int dx = Mathf.Abs(x1-x0), sx = x0 < x1 ? 1 : -1; 
    int dy = Mathf.Abs(y1-y0), sy = y0 < y1 ? 1 : -1; 
    int err = dx-dy, e2, x2, y2;
    float ed = dx+dy == 0 ? 1 : Mathf.Sqrt((float)dx*dx+(float)dy*dy);
    
    for (wd = (wd+1)/2; ; ) {
        setPixelColor(state, Layer, color, x0,y0, Mathf.Max(0,255*(Mathf.Abs(err-dx+dy)/ed-wd+1)));
        e2 = err; x2 = x0;
        if (2*e2 >= -dx) {
          for (e2 += dy, y2 = y0; e2 < ed*wd && (y1 != y2 || dx > dy); e2 += dx)
              setPixelColor(state, Layer, color, x0, y2 += sy, Mathf.Max(0,255*(Mathf.Abs(e2)/ed-wd+1)));
          if (x0 == x1) break;
          e2 = err; err -= dy; x0 += sx; 
        } 
        if (2*e2 <= dy) {
          for (e2 = dx-e2; e2 < ed*wd && (x1 != x2 || dx < dy); e2 += dy)
              setPixelColor(state, Layer, color, x2 += sx, y0, Mathf.Max(0,255*(Mathf.Abs(e2)/ed-wd+1)));
          if (y0 == y1) break;
          err += dx; y0 += sy; 
        }
    }
  }


  internal static void JumbleAt(DrawViewState state, SerializableTexture2D Layer, float X, float Y, float Size = 1) {
    bool RANDOMLY_ERASE = false;
    // get dest rect
    var destrect = new Rect (Vector2.zero, Vector2.one * Layer.height * state.GetBrushSize() * Size);
    destrect.center = new Vector2 (X, Y);
    destrect.width = Mathf.Max (destrect.width, 1);
    destrect.height = Mathf.Max (destrect.height, 1);
    float intensity = state.jumbleToolSettings.jumbleALot ? 4 : 1;
    var patternModeOn = state.patternMode != DrawViewState.PatternMode.Disabled;
    Layer.EnsurePixelsArray();
    for(int i = 0; i < 20 * intensity; i++) {
      float fromSize = 1.0f * intensity;
      var targetFrom = destrect.center + Random.insideUnitCircle * destrect.width * .5f * fromSize;
      if (!patternModeOn && !Layer.rect.Contains(targetFrom.x, targetFrom.y))
        continue;
      float toSize = 0.15f * intensity;
      var targetTo = targetFrom + Random.insideUnitCircle * destrect.width * .5f * fromSize * toSize;
      if (!patternModeOn && !Layer.rect.Contains(targetTo.x, targetTo.y))
        continue;
      
      if (patternModeOn) { 
        targetFrom = targetFrom.Repeat(Layer.size); 
        targetTo = targetTo.Repeat(Layer.size); 
      }
      var colorTo = Layer.GetPixelFastNoBuffer ((int)targetTo.x, (int)targetTo.y);
      if (RANDOMLY_ERASE && Random.value < 0.2f) {
        Layer.SetPixelFastNoBuffer((int)targetTo.x, (int)targetTo.y, DrawUtils.TRANSPARENCY_COLOR);
      } else {
        Layer.SetPixelFastNoBuffer((int)targetTo.x, (int)targetTo.y, Layer.GetPixelFastNoBuffer((int)targetFrom.x, (int)targetFrom.y));
      }
      Layer.SetPixelFastNoBuffer((int)targetFrom.x, (int)targetFrom.y, colorTo);
      
    }
    Layer.UpdateTextureFromBuffer();
  }

  internal static void UpdateGrabImage(DrawViewState state, SerializableTexture2D Layer, float X, float Y, float Size = 1) {
    float radius = Layer.height * 0.5f * state.GetBrushSize() * Size;
    int size = Mathf.Clamp(Mathf.CeilToInt(radius * 2), 1, 2048);
    var r = new Rect(0,0, size, size);
    r.center = new Vector2(X, Y);
    var patternModeOn = state.patternMode != DrawViewState.PatternMode.Disabled;
    if (!patternModeOn)
      r = r.CropToFit(Layer.rect);
    // Debug.Log(r);
    if (m_GrabImage != null)
        UnityEngine.Object.DestroyImmediate(m_GrabImage);
    m_GrabImage = DrawUtils.GetTextureCopy(Layer.texture, r, patternModeOn, false);
    var center = new Vector2(radius, radius);
    for(int x = 0; x < m_GrabImage.width; x++) {
      for(int y = 0; y < m_GrabImage.height; y++) {
        var pt = new Vector2(x, y);
        if (Vector2.Distance(pt, center) > (radius + 2))
          m_GrabImage.SetPixel(x, y, Color.clear);
      }
    }
    m_GrabImage.Apply();
  }

  internal static void Grab(DrawViewState state, SerializableTexture2D Layer, float FromX, float FromY, float ToX, float ToY, float Size = 1) {
    int deltax = Mathf.RoundToInt(ToX - FromX);
    int deltay = Mathf.RoundToInt(ToY - FromY);
    if (deltax == 0 && deltay == 0)
      return;

    float radius = Layer.height * 0.5f * state.GetBrushSize() * Size;
    Layer.EnsurePixelsArray();

    if (m_GrabImage == null)
      UpdateGrabImage(state, Layer, FromX, FromY, Size);

    var from = new Vector2(FromX, FromY);
    var to = new Vector2(ToX, ToY);
    var dir = (to - from).normalized;
      int x, y, px, py;
    switch(state.grabToolSettings.grabMode) {
      case GrabTool.GrabMode.Normal:
        while ((to - from).magnitude > 2) {
          from += dir * 1.0f;
          Stamp(state, Layer, from.x, from.y, m_GrabImage, true, Size, null, radius, false);
        }
        Stamp(state, Layer, ToX, ToY, m_GrabImage, true, Size, null, radius, false);
      break;

      case GrabTool.GrabMode.Smear:
      case GrabTool.GrabMode.Blurry:
      if(m_GrabImageSmearCopy != null)
        UnityEngine.Object.DestroyImmediate(m_GrabImageSmearCopy);
      m_GrabImageSmearCopy = DrawUtils.GetTextureCopy(Layer.texture, null, false);//PatternModeOn);
      for(x = 0; x < radius * 2; x++) {
        for(y = 0; y < radius * 2; y++) {
          var p = new Vector2(x - radius, y - radius);
          float d = Vector2.Distance(Vector2.zero, p) / radius;
          if (d > 1)
            continue;
          px = Mathf.RoundToInt(from.x + p.x);
          py = Mathf.RoundToInt(from.y + p.y);
          int tx = px + deltax;
          int ty = py + deltay;
          if (state.patternMode != DrawViewState.PatternMode.Disabled) {
            px = (int)Mathf.Repeat(px, Layer.width);
            py = (int)Mathf.Repeat(py, Layer.height);
            tx = (int)Mathf.Repeat(tx, Layer.width);
            ty = (int)Mathf.Repeat(ty, Layer.height);
          } else if (!Layer.rect.Contains(px, py) || !Layer.rect.Contains(tx, ty)) {
            continue;
          }
          
          Layer.SetPixelFastNoBuffer(tx, ty,
            // m_GrabImage.GetPixel(x, y) // Linear
            state.grabToolSettings.grabMode == GrabTool.GrabMode.Blurry ? 
              m_GrabImageSmearCopy.GetPixelBilinear(
                Mathf.Repeat((tx - Mathf.SmoothStep(0, (ToX - FromX), 1-d)) / (float)Layer.width, Layer.width),
                Mathf.Repeat((ty - Mathf.SmoothStep(0, (ToY - FromY), 1-d)) / (float)Layer.height, Layer.height)
              )
            :
            m_GrabImageSmearCopy.GetPixel(
              (int)Mathf.Repeat(Mathf.RoundToInt(tx - Mathf.Lerp(0, (ToX - FromX), (1-d)*(1-d))), Layer.width),
              (int)Mathf.Repeat(Mathf.RoundToInt(ty - Mathf.Lerp(0, (ToY - FromY), (1-d)*(1-d))), Layer.height)
            )
            // Color.Lerp(Color.black, Color.white, 1-d) // visualize intensity
          );
        }
      }
      break;
    }

    Layer.UpdateTextureFromBuffer();
  }

  internal static void Fill(DrawViewState state, SerializableTexture2D Layer, float X, float Y, Color BrushColor) {
    Layer.EnsurePixelsArray();
    bool repeatX = state.patternMode != DrawViewState.PatternMode.Disabled && state.patternMode != DrawViewState.PatternMode.Vertical;
    bool repeatY = state.patternMode != DrawViewState.PatternMode.Disabled && state.patternMode != DrawViewState.PatternMode.Horizontal;
    if (state.patternMode != DrawViewState.PatternMode.Disabled) {
      if (repeatX)
        X = (int)Mathf.Repeat(X, Layer.width);
      if (repeatY)
        Y = (int)Mathf.Repeat(Y, Layer.height);
    } else if (!Layer.rect.Contains(X, Y)) {
      return;
    }
    int x = Mathf.FloorToInt (X);
    int y = Mathf.FloorToInt (Y);
  
    var col = Layer.GetPixelFastNoBuffer (x, y);
    if (BrushColor.Equals(col))
      return;
  
    //RecursiveFloodFill(Layer, x, y, col, BrushColor);
    //Layer.Apply(true);
    FloodFillManager.Add (new FloodFillOperation (Layer, x, y, col, BrushColor, state.bucketToolSettings.floodType, repeatX, repeatY, rainbow: state.bucketToolSettings.rainbow));
  }


  // Returns if drawing is allowed 
//   internal static bool ProcessInput(SerializableTexture2D layer, InputRect input) {
//     if (Event.current.type == EventType.Layout)
//       return false;

//     bool draw = false;
    
//     switch(input.State) {
//       case InputRect.MouseState.StartedPressing:
//         OnStartedDrawing(layer);
//       break;
//       case InputRect.MouseState.StoppedPressing:
//       case InputRect.MouseState.Idle:
//         if (m_Drawing)
//           OnStoppedDrawing();
//       break;
//     }
//     draw = m_Drawing && input.MousePressing;
    
//     if (DrawPrefs.CHECK_DRAW_FREQUENCY && EditorApplication.timeSinceStartup < _drawCounter)
//       return false;

//     draw = draw && (Event.current.isMouse || Event.current.type == EventType.Repaint);
    
//     return draw;
//   }

internal static void Flip(DrawViewState state, AnimationFactory.RuntimeAsset asset,
SerializableTexture2D layer, bool bAll = false, bool bVertical = false) {
    int cols = layer.width;
    int rows = layer.height;
    var scratch = new Color32[cols];

    var border = asset.Animation.SpriteBorder;
    if (bVertical) {
      border.y = asset.Animation.Height - border.y;
      border.w = asset.Animation.Height - border.w;
    } else {
      border.x = asset.Animation.Width - border.x;
      border.z = asset.Animation.Width - border.z;
    }
    asset.Animation.settings.spriteBorder = border;
    
    layer.EnsurePixelsArray();
    Debug.Assert(layer.width == cols && layer.height == rows);
    if (!bVertical) {
    for (int ri = 0; ri < rows; ++ri) {
        System.Array.Copy (layer.pixels, ri * cols, scratch, 0, cols);
        System.Array.Reverse (scratch);
        System.Array.Copy (scratch, 0, layer.pixels, ri * cols, cols);
    }
    layer.Apply (true);
    } else {
    // vertical flip
    for (int ci = 0; ci < cols; ++ci) {
        for (int ri = 0; ri < rows / 2; ++ri) {
        var mirroredIndex = rows - 1 - ri;
        //Color32 temp = l.pixels[ci * l.width + mirroredIndex]; //l.GetPixelFast(ci, mirroredIndex);
        Color32 temp = layer.GetPixelFastNoBuffer (ci, mirroredIndex);
        layer.SetPixelFastNoBuffer (ci, mirroredIndex, layer.GetPixelFastNoBuffer (ci, ri));
        layer.SetPixelFastNoBuffer (ci, ri, temp);
        }
    }
    layer.UpdateTextureFromBuffer();
    layer.Apply ();
    }

    m_UnsavedChangesPresent = true;
  }

//   internal static void OnStartedDrawing(SerializableTexture2D layer) {
//     m_Drawing = true;
//     //Debug.Log("mouse hit on " + Event.current.mousePosition + ", screen " + Screen.width + ", " + Screen.height);
//     if (DrawOnAllKeyframes) {
//       foreach(var k in m_KeyFrames)
//         Undo.RegisterCompleteObjectUndo (k.Texture.texture, "Draw");
        
//     } else {
//       Undo.RegisterCompleteObjectUndo (layer.texture, "Draw");
//     }
//     m_LastDrawnPoint = null;
//     m_VelocityDelta = 0;
//     // REC
//     if (m_RecordingModeOn && m_CurrentTool != Tool.Fill) {
//       m_MakeNewFrames = true;
//       if (!m_Playing) SetPlayback(true);
//       m_PlayTime = Mathf.Repeat (m_PlayTime, GetAnimationLength ());
//       m_LastPlayEditorTime = EditorApplication.timeSinceStartup;
//     }
//   }
//   internal static void OnStoppedDrawing() {
//     //Debug.Log("mouse hit on " + Event.current.mousePosition + ", screen " + Screen.width + ", " + Screen.height);
//     m_LastDrawnPoint = null;
//     m_RecordingModeOn = m_MakeNewFrames = false;
//     if (!Event.current.shift && m_FloodFillOps.Count > 0 && m_FloodFillType != FloodFillOperation.Type.Normal) {
//       m_FloodFillOps.Clear ();
//     }
//     if (m_GrabImage != null) {
//       DestroyImmediate(m_GrabImage);
//       m_GrabImage = null;
//     }
//     m_Drawing = false;
//   }

  internal static void DrawLine(DrawViewState state, SerializableTexture2D layer, Vector4[] reflectedPoints, Vector2 from, Vector2 to, bool isTouchDown) {
    
    #if SUPPORT_SIZE_BY_VELOCITY
    var brushSize = state.brushToolSettings.sizeByVelocity ? m_VelocityDelta * 2 : 1.0f;
    #else
    var brushSize = 1.0f;
    #endif
    
    if (state.currentTool == DrawViewState.Tool.Brush) {
        LineTo (state, layer, reflectedPoints, from.x, from.y, to.x, to.y, state.GetBrushColor(), brushSize);
        layer.Apply ();
    } else if (state.currentTool == DrawViewState.Tool.Eraser) {
        LineTo (state, layer, reflectedPoints, from.x, from.y, to.x, to.y, DrawUtils.TRANSPARENCY_COLOR);            
        layer.Apply ();
    } else if (state.currentTool == DrawViewState.Tool.Bucket && isTouchDown) {
        Fill (state, layer, to.x, to.y, state.GetBrushColor());
        if (state.bucketToolSettings.floodType != BucketTool.FloodType.Normal) {
            foreach (var p in reflectedPoints)
                Fill (state, layer, p.x, p.y, state.GetBrushColor());
        }
        //layer.Apply();
#if SUPPORT_TOOL_REPLASER
    } else if (state.currentTool == DrawViewState.Tool.Replaser) {
        LineTo (layer, from.x, from.y, to.x, to.y, new Color(0,0,0,0), m_Replaser_BorderSize); // TODO: integrate this into DrawAt to avoid double drawing
        LineTo (layer, from.x, from.y, to.x, to.y, m_BrushColor, brushSize);
        layer.Apply ();
#endif
    } else if (state.currentTool == DrawViewState.Tool.Jumble) {
        JumbleAt(state, layer, to.x, to.y, brushSize);
    foreach (var p in reflectedPoints)
        JumbleAt(state, layer, p.x, p.y, brushSize);
        layer.Apply();
    } else if (state.currentTool == DrawViewState.Tool.Grab) {
        Grab(state, layer, from.x, from.y, to.x, to.y, brushSize * 10);
        layer.Apply();
    }
    
  }

  internal static void ClearGrabImage()
  {
    DrawUtils.SafeDestroy(m_GrabImage);
  }

}
}