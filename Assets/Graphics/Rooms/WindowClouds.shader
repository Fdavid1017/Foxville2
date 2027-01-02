Shader "Foxville/Window Clouds"
{
    Properties
    {
        [PerRendererData] _MainTex ("Window mask", 2D) = "white" {}
        _CloudTex ("Cloud", 2D) = "black" {}
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Cull Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_CloudTex);
            SAMPLER(sampler_CloudTex);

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

            half4 Cloud(float2 pane, float2 center, float size)
            {
                float2 uv = (pane - center) / (size * float2(0.52, 0.26)) + 0.5;
                if (any(uv < 0) || any(uv > 1)) return 0;
                return SAMPLE_TEXTURE2D(_CloudTex, sampler_CloudTex, uv);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float firstX = frac(_Time.y / 29.0 + 0.46) * 1.65 - 0.32;
                float secondX = 0.50 + sin(_Time.y * 0.27) * 0.26;
                half4 first = Cloud(input.uv, float2(firstX, 0.73), 1.0);
                half4 second = Cloud(input.uv, float2(secondX, 0.56), 0.80);
                half4 cloud = first.a >= second.a ? first : second;
                cloud.a *= SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).a * 0.86;
                return cloud;
            }
            ENDHLSL
        }
    }
}
