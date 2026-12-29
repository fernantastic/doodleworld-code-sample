using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DoodleStudioWorld.DoodleStudio.Legacy;

namespace DoodleStudioWorld.DoodleStudio
{
using Animation = DoodleStudio.Animation;
public static class DrawingGPU
{

    const float m_flow = 5;

    static Material m_drawingMaterial;
    public static Material DrawingMaterial { get {
        if (m_drawingMaterial)
        {
            m_drawingMaterial = new Material(Shader.Find("Hidden/Doodle Studio World/Drawable"));
            m_drawingMaterial.hideFlags = HideFlags.DontSave;
        }
        return m_drawingMaterial;
    }}

    internal static void Draw(
        DrawViewState state,
        AnimationFactory.RuntimeAsset.EditableFrame editableFrame,
        float animAspect,
        int pointsCount,
        ref Vector4[] _pointsFrom,
        ref Vector4[] _pointsTo
    )
    {
        if (!(state.currentTool == DrawViewState.Tool.Brush || state.currentTool == DrawViewState.Tool.Eraser))
            return;

        var thickness = state.GetBrushSize();
        var color = state.GetBrushColor();
        
        editableFrame.textureGPU.material = DrawingMaterial;

        DrawingMaterial.SetFloat("_heightRatio", animAspect);
        DrawingMaterial.SetTexture("_Tex", editableFrame.Texture);
        DrawingMaterial.SetFloat("_thickness", thickness);
        DrawingMaterial.SetColor("_Color", color);
        DrawingMaterial.SetFloat("_flow", m_flow);

        DrawingMaterial.SetInt("_points", pointsCount);
        DrawingMaterial.SetVectorArray("_pointsFrom", _pointsFrom);
        DrawingMaterial.SetVectorArray("_pointsTo", _pointsTo);
        
        editableFrame.textureGPU.Update();
    }

}
}