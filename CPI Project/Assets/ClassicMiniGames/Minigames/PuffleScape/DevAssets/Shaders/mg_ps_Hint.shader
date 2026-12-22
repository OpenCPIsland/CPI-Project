Shader "PuffleScape/Hint"
{
	Properties
	{
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
	}
	SubShader
	{
		Tags
		{
			"Queue" = "Transparent"
			"IgnoreProjector" = "True"
			"RenderType" = "Transparent"
			"PreviewType" = "Plane"
			"CanUseSpriteAtlas" = "True"
		}
		Cull Off
		Lighting Off
		ZWrite Off
		Blend One OneMinusSrcAlpha
		Pass
		{
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#pragma multi_compile_instancing
			#include "UnitySprites.cginc"

			float4 _mg_ps_HintWipe;

			struct hint_v2f
			{
				float4 vertex : SV_POSITION;
				fixed4 color : COLOR;
				float2 texcoord : TEXCOORD0;
				float edge : TEXCOORD1;
				UNITY_VERTEX_OUTPUT_STEREO
			};

			hint_v2f vert(appdata_t v)
			{
				hint_v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				float4 local = UnityFlipSprite(v.vertex.xyz, _Flip);
				float3 world = mul(unity_ObjectToWorld, local).xyz;
				o.vertex = UnityObjectToClipPos(local);
				o.texcoord = v.texcoord;
				o.color = v.color * _Color * _RendererColor;
				o.edge = _mg_ps_HintWipe.x + _mg_ps_HintWipe.y * world.y - world.x;
				return o;
			}

			fixed4 frag(hint_v2f i) : SV_Target
			{
				clip(i.edge);
				fixed4 c = SampleSpriteTexture(i.texcoord) * i.color;
				c.rgb *= c.a;
				return c;
			}
			ENDCG
		}
	}
}
