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
                return 1.0 - smoothstep(0.73, 1.0, length((samplePosition - center) / radii));
            }

            half Cloud(float2 position, float2 center, float size)
            {
                float2 offset = (position - center) / size;
                return max(Puff(offset, float2(0, -0.02), float2(0.24, 0.071)),
                       max(Puff(offset, float2(-0.075, 0.033), float2(0.128, 0.105)),
                           Puff(offset, float2(0.075, 0.019), float2(0.115, 0.087))));
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 pane = (input.uv - _Window.xy) / (_Window.zw - _Window.xy);
                half3 background = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv).rgb;
                half sky = smoothstep(0.014, 0.073, background.b - background.r)
                         * smoothstep(-0.006, 0.014, background.b - background.g);

                float cycle = _Time.y / 29.0;
                float firstX = frac(cycle + 0.46) * 1.65 - 0.32;
                float secondX = 0.50 + sin(_Time.y * 0.27) * 0.26;
                half cloud = max(Cloud(pane, float2(firstX, 0.73), 1.0),
                                 Cloud(pane, float2(secondX, 0.56), 0.80));
                half height = smoothstep(0.49, 0.82, pane.y);
                half3 cloudColor = lerp(half3(0.58, 0.73, 0.90), half3(1.0, 0.99, 0.96), height);
                return half4(cloudColor, sky * cloud * 0.86);
            }
            ENDHLSL
        }
    }
}
