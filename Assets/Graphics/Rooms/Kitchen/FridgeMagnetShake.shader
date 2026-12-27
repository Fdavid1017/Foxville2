Shader "Foxville/Fridge Magnet Shake"
{
    Properties
    {
        [PerRendererData] _MainTex ("Room sprite", 2D) = "white" {}
        _Shake ("Magnet displacement", Float) = 0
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
                float _Shake;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.uv = uv;
                return output;
            }

            float MagnetArea(float2 uv, float2 center, float2 size)
            {
                float2 edge = abs(uv - center) / size;
                return 1.0 - smoothstep(0.82, 1.0, max(edge.x, edge.y));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                float first = MagnetArea(uv, float2(0.344, 0.763), float2(0.128, 0.069));
                float second = MagnetArea(uv, float2(0.444, 0.636), float2(0.123, 0.07));
                float third = MagnetArea(uv, float2(0.334, 0.489), float2(0.09, 0.075));
                uv += _Shake * float2(first - second * 0.75 + third * 0.5, (first + second - third) * 0.35);
                return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
            }
            ENDHLSL
        }
    }
}
