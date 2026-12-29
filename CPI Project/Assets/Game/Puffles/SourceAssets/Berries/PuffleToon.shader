Shader "Puffle Wild/Toon"
{
    Properties
    {
        [MainTexture] _MainTex ("Texture", 2D) = "white" {}
        _ToonTex ("Toon Ramp", 2D) = "white" {}
        [MainColor] _Color ("Color", Color) = (1,1,1,1)
        _Specular ("Shine Color", Color) = (0,0,0,1)
        _Shininess ("Shine Sharpness", Range(1,64)) = 8
        _LightFrom ("Light Comes From", Vector) = (0.4,0.1,-0.9,0)
        [Toggle] _Outlined ("Dark Edges", Float) = 0
        _EdgeColor ("Edge Outer Color", Color) = (1,1,1,1)
        _EdgeInner ("Edge Inner Color", Color) = (1,1,1,1)
        _EdgeStart ("Edge Blend Start", Range(0,1)) = 0.4
        _EdgeEnd ("Edge Width", Range(0,1)) = 0.6
        [HideInInspector] _Cull ("Cull", Float) = 0
        [HideInInspector] _Lit ("Lit", Float) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 3.5
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_ToonTex); SAMPLER(sampler_ToonTex);
            CBUFFER_START(UnityPerMaterial)
            float4 _MainTex_ST;
            float4 _ToonTex_ST;
            float4 _Color;
            float4 _Specular;
            float _Shininess;
            float4 _LightFrom;
            float4 _EdgeColor;
            float4 _EdgeInner;
            float _Outlined;
            float _EdgeStart;
            float _EdgeEnd;
            float _Cull;
            float _Lit;
            CBUFFER_END
            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; float3 normal : TEXCOORD1; float3 world : TEXCOORD2; UNITY_VERTEX_INPUT_INSTANCE_ID UNITY_VERTEX_OUTPUT_STEREO };
            Varyings Vert(Attributes i)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_TRANSFER_INSTANCE_ID(i, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.world = TransformObjectToWorld(i.position.xyz);
                o.position = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(i.normal);
                o.uv = i.uv * _MainTex_ST.xy + _MainTex_ST.zw;
                return o;
            }
            half4 Frag(Varyings i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 n = normalize(IS_FRONT_VFACE(face, i.normal, -i.normal));
                float3 cameraRight = UNITY_MATRIX_I_V._m00_m10_m20;
                float3 cameraUp = UNITY_MATRIX_I_V._m01_m11_m21;
                float3 cameraForward = -UNITY_MATRIX_I_V._m02_m12_m22;
                float3 l = normalize(cameraRight * _LightFrom.x + cameraUp * _LightFrom.y + cameraForward * _LightFrom.z);
                float3 v = normalize(_WorldSpaceCameraPos - i.world);
                float d = dot(l, n);
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                half3 ramp = SAMPLE_TEXTURE2D(_ToonTex, sampler_ToonTex, float2(saturate(d), 0.5)).rgb;
                float s = pow(max(dot(2 * d * n - l, v), 0), max(_Shininess, 1)) * step(0, d);
                half3 color = c.rgb * _Color.rgb * ramp + _Specular.rgb * s;
                float facing = dot(v, n);
                half3 edge = lerp(_EdgeColor.rgb, _EdgeInner.rgb, smoothstep(_EdgeStart, _EdgeEnd, facing));
                color *= _Outlined > 0.5 && facing <= _EdgeEnd ? edge : half3(1, 1, 1);
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
