Shader "Hidden/Doodle Studio World/Drawable"
{
Properties
{
_Color("Color", Color) = (1,1,1,1)
}

SubShader
{
Lighting Off
Blend One Zero

Pass
{
	CGPROGRAM
// Upgrade NOTE: excluded shader from DX11, OpenGL ES 2.0 because it uses unsized arrays
#pragma exclude_renderers d3d11 gles
	#include "UnityCustomRenderTexture.cginc"
	#pragma vertex CustomRenderTextureVertexShader
	#pragma fragment frag
	#pragma target 3.0

	float4      _Color;
	sampler2D   _Tex;
	fixed4 _startpos;
	fixed4 _endpos;
	float _thickness;
	float _flow;
	float _heightRatio;
	float _width;
	float _height;


	int _points;
	float4 _pointsFrom[64]; // Size should match Drawing.cs MAX_POINTS
	float4 _pointsTo[64]; // Size should match Drawing.cs MAX_POINTS

	void SetPixel(int x, int y)
	{

	}

	void DrawCircle(float2 p, float radius) {
		int centerx = p.x;
		int centery = p.y;
		int x, y, px, nx, py, ny, d;
		
		for (x = 0; x <= radius; x++) {
			d = (int)ceil (sqrt (radius * radius - x * x));
			for (y = 0; y <= d; y++) {
				px = centerx + x;
				nx = centerx - x;
				py = centery + y;
				ny = centery - y;

				SetPixel (px, py);
				SetPixel (nx, py);

				SetPixel (px, ny);
				SetPixel (nx, ny);

			}
		}
	}

	// Distance from a point p to a line a-b, with smoothstepping acting as the brush's width
	float DistanceToLine(float2 p, float2 a, float2 b) {

		float2 pa = p - a;
		float2 ba = b - a;

		ba.y *= _heightRatio;
		pa.y *= _heightRatio;

		float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
		float d = length(pa - ba * h);

		return smoothstep(0.0, _thickness, d);
	}

	float4 addLine(float4 color, float2 uv, float2 from, float2 to)
	{
		float4 newcol = _Color;

		// if (color.a > 0.02)
		// 	return color;

		// get the raw smoothstepped distance of the line at this pixel
		float distance = 1 - DistanceToLine(uv, from, to);

		// multiply by the flow/strength
		distance = clamp(distance * _flow, 0.0, 1.0);
		newcol *= distance;

		// overlay 
		return (1.0f - distance) * color + newcol;
	}

	float4 frag(v2f_customrendertexture IN) : COLOR
	{
		float4 col = tex2D(_Tex, IN.localTexcoord.xy);

		// _points = 1;
		// _pointsFrom[0].xy = float2(0.5, 0.5);
		// _pointsTo[0].xy = float2(1, 0.5);
		
		for(int i = 0; i < _points; i++)
		{
			col = addLine(col, IN.localTexcoord.xy, _pointsFrom[i].xy, _pointsTo[i].xy);
		}
		
		return col;
	}
	ENDCG
}
}
}