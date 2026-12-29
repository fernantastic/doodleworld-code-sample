using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using DoodleStudioWorld.DoodleStudio.Legacy;

namespace DoodleStudioWorld.DoodleStudio
{
using TouchData = RectInputHandler.TouchData;
public static class Drawing
{

    public class DrawingState
    {
        public class DrawingData
        {
            public bool _drawing = false;
            public double _drawCounter;
            // public Vector2 lastpos;
            public Vector4[] _pointsTo;
            public Vector4[] _pointsFrom;
            public float m_VelocityDelta;

            internal bool _isMultipleFramesOp;
            internal int _lastDrawFrame = -1;
            internal bool DrewOnMultipleFrames { get { return _isMultipleFramesOp; }}
        }

        Dictionary<int, DrawingData> drawingList = new Dictionary<int, DrawingData>();

        bool CPU { get { return AnimationFactory.USE_CPU_DRAWING; }}
        
        public DrawingState()
        {
            
        }

        public void OnStartedDrawing(int fingerId)
        {
            var drawData = new DrawingData();
            
            if (CPU)
            {
                drawData.m_VelocityDelta = 0;
            }
            drawData._drawing = true;

            drawingList[fingerId] = drawData;

            WorldStudio.ShowTouches.Drawing = true;
        }
        internal void Draw(
            int fingerId, Vector2 posPrevious, Vector2 posLast,
            DrawViewState state, 
            AnimationFactory.RuntimeAsset animSrc,
            int keyframe, bool mouseDown)
        {
            if (!drawingList.ContainsKey(fingerId))
                return;

            var drawData = drawingList[fingerId];

            if (CPU)
            {
                var frameWidth = animSrc.Animation.Width;
                var frameHeight = animSrc.Animation.Height;

                bool skip = Preferences.CHECK_DRAW_FREQUENCY && Time.unscaledTime < drawData._drawCounter;
                if (!skip)
                {
                    // DrawWindow.OnDrawPointHit
                    drawData._drawCounter = Time.unscaledTime + Preferences.DRAW_FREQUENCY;

                    // CPU drawing expects pixel sizes
                    var lastPosPixels = new Vector2( posPrevious.x * frameWidth, posPrevious.y * frameHeight );
                    var posPixels = new Vector2( posLast.x * frameWidth, posLast.y * frameHeight );

                    int pointsCount = 0;
                    Drawing.GetReflectedPoints(ref drawData._pointsTo, posPixels, state, frameWidth * .5f, frameHeight * .5f, out pointsCount);

                    bool allFrames = state.editAllFrames;
                    AnimationFactory.RuntimeAsset.EditableFrame frame;
                    if (allFrames)
                    {
                        for(int i = 0; i < animSrc.Animation.LengthInKeyframes; i++)
                        {
                            if (!animSrc.TryGetEditableFrame(i, out frame))
                                continue;
                            DrawingCPU.DrawLine(state,  frame.textureCPU, drawData._pointsTo, lastPosPixels, posPixels, mouseDown);
                        }
                    } else {
                        if (animSrc.TryGetEditableFrame(keyframe, out frame))
                            DrawingCPU.DrawLine(state, frame.textureCPU, drawData._pointsTo, lastPosPixels, posPixels, mouseDown);
                    }
                }

            } else {
                int pointsCount = 0;
                Drawing.GetReflectedPoints(ref drawData._pointsFrom, posPrevious, state, .5f, .5f, out pointsCount);
                Drawing.GetReflectedPoints(ref drawData._pointsTo, posLast, state, .5f, .5f, out pointsCount);

                bool allFrames = state.editAllFrames;
                AnimationFactory.RuntimeAsset.EditableFrame frame;
                if (allFrames)
                {
                    for(int i = 0; i < animSrc.Animation.LengthInKeyframes; i++)
                    {
                        if (!animSrc.TryGetEditableFrame(i, out frame))
                            continue;
                        DrawingGPU.Draw(state, frame, animSrc.Animation.Aspect, pointsCount, ref drawData._pointsFrom, ref drawData._pointsTo);
                    }
                } else {
                    if (animSrc.TryGetEditableFrame(keyframe, out frame))
                        DrawingGPU.Draw(state, frame, animSrc.Animation.Aspect, pointsCount, ref drawData._pointsFrom, ref drawData._pointsTo);
                }

            }

            // Keep track of keyframe drawing, for Undo operations
            if (drawData._lastDrawFrame > 0 && keyframe != drawData._lastDrawFrame || state.editAllFrames)
                drawData._isMultipleFramesOp = true;
            drawData._lastDrawFrame = keyframe;
        }
        internal void OnStoppedDrawing(int fingerId, out bool drewOnMultipleFrames)
        {
            drewOnMultipleFrames = false;
            
            if (!drawingList.ContainsKey(fingerId))
                return;

            var drawData = drawingList[fingerId];


            if (CPU)
            {
                // TODO:have one grab image per finger
                if (drawingList.Count == 1)
                    DrawingCPU.ClearGrabImage();
                // if (drawingList.Count == 1)
                //     FloodFillManager.Clear();
            }

            // drawData._drawCounter = 0;
            // drawData._drawing = false;

            drewOnMultipleFrames = drawData.DrewOnMultipleFrames;

            drawingList.Remove(fingerId);

            WorldStudio.ShowTouches.Drawing = false;
        }
    }
    
    public const int MAX_POINTS = 64;

	public static void GetReflectedPoints(ref Vector4[] points, Vector2 point, DrawViewState state, float pivotx, float pivoty, out int pointsCount)
	{
		if (points == null)
			points = new Vector4[MAX_POINTS];

		pointsCount = 0;

		points[pointsCount] = point;
		pointsCount++;

		var mode = state.symmetryMode;
		
		if (mode == DrawViewState.SymmetryMode.None)
			return;
		
		var hs = new Vector2 (pivotx, pivoty);
		var p = point;
		p -= hs;

		bool addHorizontal = mode == DrawViewState.SymmetryMode.Horizontal || mode == DrawViewState.SymmetryMode.Fourways;
		bool addVertical = mode == DrawViewState.SymmetryMode.Vertical || mode == DrawViewState.SymmetryMode.Fourways || mode == DrawViewState.SymmetryMode.PlayingCard;
		bool radial = mode == DrawViewState.SymmetryMode.Radial;
		if (addHorizontal)
		{
			points[pointsCount] = new Vector2 (-p.x, p.y) + hs;
			pointsCount++;
		}
		if (addVertical) {
			points[pointsCount] = new Vector2 (p.x * (mode == DrawViewState.SymmetryMode.PlayingCard ? -1 : 1), -p.y) + hs;
			pointsCount++;
		}
		if (addHorizontal && addVertical)
		{
			points[pointsCount] = new Vector2 (-p.x, -p.y) + hs;
			pointsCount++;
		}
		if (radial) {
			int s = PreferencesManager.Preferences.RadialSymmetryRepetitions;
			for(int i = 1; i < s; i++) {
				var v = new Vector2(p.x, p.y);
				v = v.Rotate(((float)i / (float)s) * 360f);
				v += hs;
				// Now we make sure the resulting point is repeated if in pattern mode to avoid clipping
				points[pointsCount] = v;
				pointsCount++;
			}
		}
	}


}
}