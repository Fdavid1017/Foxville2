Shader "Foxville/Trailing Plant Sway"
{
    Properties
    {
        [PerRendererData] _MainTex ("Plant sprite", 2D) = "white" {}
        _PlantTint ("Tint", Color) = (1, 1, 1, 1)
        _Bend ("Tip displacement", Float) = 0
        _Anchor ("Stem anchor height", Float) = 0.5
        _Geometry ("Sprite width and normalized pivot", Vector) = (1, 0.5, 0, 0)
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _PlantTint;
                float _Bend;
                float _Anchor;
                float4 _Geometry;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                float padding = lerp(-0.09, 0.09, saturate(position.x / _Geometry.x + _Geometry.y));
                position.x += padding * _Geometry.x;
                uv.x += padding;
                output.position = TransformObjectToHClip(position);
                output.uv = uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float distanceFromAnchor = saturate(1.0 - uv.y / _Anchor);
                uv.x -= _Bend * distanceFromAnchor * distanceFromAnchor;
                clip(min(uv.x, 1.0 - uv.x));
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv) * _PlantTint;
            }
            ENDHLSL
        }
    }
}
