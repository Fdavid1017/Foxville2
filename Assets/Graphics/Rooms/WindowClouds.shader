Shader "Foxville/Window Clouds"
{
    Properties
    {
        [PerRendererData] _MainTex ("Room sprite", 2D) = "white" {}
        _Window ("Window region (left, bottom, right, top)", Vector) = (0,0,1,1)
        _SpriteSize ("Sprite size", Vector) = (1,1,0,0)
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
                float4 _Window;
                float4 _SpriteSize;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings Vert(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.uv = lerp(_Window.xy, _Window.zw, uv);
                position.xy += (output.uv - uv) * _SpriteSize.xy;
                output.position = TransformObjectToHClip(position);
                return output;
            }

            half Puff(float2 samplePosition, float2 center, float2 radii)
            {
                return 1.0 - smoothstep(0.55, 1.0, length((samplePosition - center) / radii));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 pane = (input.uv - _Window.xy) / (_Window.zw - _Window.xy);
                clip(min(min(pane.x, pane.y), min(1.0 - pane.x, 1.0 - pane.y)));

                half3 background = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).rgb;
                half sky = smoothstep(0.015, 0.1, background.b - background.r)
                         * smoothstep(0.0, 0.045, background.b - background.g);

                float2 samplePosition = pane - float2(frac(_Time.y / 45.0 + 0.29) * 1.68 - 0.34, 0.68);
                half cloud = max(Puff(samplePosition, float2(0, 0), float2(0.23, 0.085)),
                             max(Puff(samplePosition, float2(-0.075, 0.038), float2(0.105, 0.115)),
                                 Puff(samplePosition, float2(0.065, 0.025), float2(0.089, 0.09))));
                return half4(1.0, 0.98, 0.94, sky * cloud * 0.46);
            }
            ENDHLSL
        }
    }
}
