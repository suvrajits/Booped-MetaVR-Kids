Shader "KI TEMP/Environment - Diffuse Vertex Blend Three Clamp - Worldspace (Light-Tint)"
{
	Properties
	{
		_worldUV1  ("UV Source 1 (UV <-> Worldspace)", Range (0, 1)) = 0.0
		_worldTile1  ("WorldSpace UV 1 Tiling", Float) = 1
		_MainTex ("Base Texture", 2D) = "white" {}
		_worldUV2  ("UV Source 2 (UV <-> Worldspace)", Range (0, 1)) = 0.0
		_worldTile2  ("Worldspace UV 2 Tiling", Float) = 1
		_MainTex2 ("Middle Texture", 2D) = "white" {}
		_worldUV3  ("UV Source 3 (UV <-> Worldspace)", Range (0, 1)) = 0.0
		_worldTile3  ("Worldspace UV 3 Tiling", Float) = 1
		_MainTex3 ("Top Texture", 2D) = "white" {}
		_AlphaBias("Alpha Bias", Float) = 0.5
		_AlphaClamp("Alpha Clamp", Float) = 0.5
		_LightMult("Light Multiplier", Float) = 1.0
		_AmbientMult("Ambient Multiplier", Float) = 1.0
	}
	
    Subshader
	{
		Tags { "Queue"="Geometry+20" "RenderType"="Opaque"}
       
        Pass
		{ 
			Tags {"LightMode" = "ForwardBase"}
			Cull Back
			Lighting Off
			ZWrite On
			Blend One Zero  
           
            CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			#include "AutoLight.cginc"
			#pragma multi_compile_fwdbase
			#pragma multi_compile_fog
			
			struct appdata_t
			{
				float4 vertex	: POSITION;
				half2 texcoord	: TEXCOORD0;
				half4 color		: COLOR;
			};

			struct v2f
			{
				float4 pos		: POSITION;
				half4 texcoord0	: TEXCOORD0;
				half4 texcoord1	: TEXCOORD1; // UV3, Smoothstep
				half4 blendCol	: TEXCOORD2;
				half3 lightCol	: TEXCOORD3; // Scaled for highlight
				LIGHTING_COORDS(4,5)
				UNITY_FOG_COORDS(6)
			};
			
			uniform half4 _MainTex_ST; // Unity texture scale/transform
			uniform half4 _MainTex2_ST; // Unity texture scale/transform
			uniform half4 _MainTex3_ST; // Unity texture scale/transform
			
			uniform half _worldUV1;
			uniform half _worldUV2;
			uniform half _worldUV3;
			
			half _worldTile1;
			half _worldTile2;
			half _worldTile3;
			
			uniform half _AlphaBias;
			uniform half _AlphaClamp;
			static const half2 _smoothStep = half2(_AlphaClamp * _AlphaBias, _AlphaBias + (_AlphaBias * (1.01 - _AlphaClamp)));

			// Lighting
			uniform half3 _LightColor0; // color of light source (from "Lighting.cginc")
			uniform float _LightMult;
			static const float3 _LightColorAdj = _LightColor0.rgb * _LightMult;
			uniform float _AmbientMult;
			static const float3 _AmbientColorAdj = UNITY_LIGHTMODEL_AMBIENT.rgb * _AmbientMult;

			
			v2f vert (appdata_t v)
			{
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				
				half4 UVs12 = half4(v.texcoord.xy, v.texcoord.xy) * half4(_MainTex_ST.xy, _MainTex2_ST.xy) + half4(_MainTex_ST.zw, _MainTex2_ST.zw);
				half2 UVs3 = v.texcoord.xy * _MainTex3_ST.xy + _MainTex3_ST.zw;
				float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				half4 worldPos12 = half4(worldPos.x, worldPos.z, worldPos.x, worldPos.z) * half4((half2)_worldTile1, (half2)_worldTile2);
				half2 worldPos3 = half2(worldPos.x, worldPos.z) * _worldTile3;
				o.texcoord0.xy = lerp(UVs12.xy, worldPos12.xy, _worldUV1); // worldspace/UV coord switch
				o.texcoord0.zw = lerp(UVs12.zw, worldPos12.zw, _worldUV2); // worldspace/UV coord switch
				o.texcoord1.xy = lerp(UVs3.xy,  worldPos3.xy,  _worldUV3); // worldspace/UV coord switch
				o.texcoord1.zw = _smoothStep;
				
				o.blendCol.xy = clamp(v.color.xy, 0.01, 0.99);
				o.blendCol.z = clamp(v.color.z * 2.0, 0.01, 1.99);
				o.blendCol.w = clamp(v.color.z, 0.51, 0.99) - 0.5;
				
				// Lighting
				o.lightCol = _LightColorAdj.rgb * v.color.a + _AmbientColorAdj.rgb; // Vert alpha is luminance
				
				TRANSFER_VERTEX_TO_FRAGMENT(o);
				UNITY_TRANSFER_FOG(o,o.pos);
				
				return o;
			}
			
			sampler2D _MainTex;
			sampler2D _MainTex2;
			sampler2D _MainTex3;
		   
			half4 frag (v2f i) : COLOR
			{
				half3 diff1 = tex2D(_MainTex, i.texcoord0.xy).rgb;
				half3 diff2 = tex2D(_MainTex2, i.texcoord0.zw).rgb;
				half4 diff3 = tex2D(_MainTex3, i.texcoord1.xy);
				
				half clampAlpha = i.blendCol.b * (diff3.a * 0.5 + i.blendCol.a);
				half lerp1to2 = i.blendCol.x / i.blendCol.y;
				half lerp12to3 = i.blendCol.b * smoothstep(i.texcoord1.z, i.texcoord1.w, saturate(clampAlpha));
				
				half atten = LIGHT_ATTENUATION(i);
				half3 outCol = (lerp(lerp(diff2, diff1, saturate(lerp1to2)), diff3.rgb, saturate(lerp12to3)) * i.lightCol.rgb) * atten;
				
				UNITY_APPLY_FOG(i.fogCoord, outCol);
				
				return half4(outCol, 1.0);
			}
            ENDCG
        }
    }
	Fallback "Mobile/VertexLit"
}
