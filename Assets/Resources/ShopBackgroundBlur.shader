Shader "Foxville/Shop Background Blur"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="Universal2D" }
            Cull Off
            ZWrite Off
            ZTest Always
            Blend SrcAlpha OneMinusSrcAlpha, Zero One

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_CameraSortingLayerTexture);

            float4 Vert(float3 positionOS : POSITION) : SV_POSITION
            {
                return TransformObjectToHClip(positionOS);
            }

            half4 Frag(float4 positionCS : SV_POSITION) : SV_Target
            {
                float2 screenSize = GetScaledScreenParams().xy;
                float2 uv = positionCS.xy / screenSize;
                float height = uv.y;
                #if UNITY_UV_STARTS_AT_TOP
                    height = 1.0 - height;
                #endif

                float strength = smoothstep(0.17, 0.53, height);
                clip(strength - 0.001);
                float2 radius = (0.0045 * strength * screenSize.y) / screenSize;
                half3 color = SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_LinearClamp, uv).rgb * 0.25h;
                color += (SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_LinearClamp, uv + float2(radius.x, 0)).rgb
                        + SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_LinearClamp, uv - float2(radius.x, 0)).rgb
                        + SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_LinearClamp, uv + float2(0, radius.y)).rgb
                        + SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_LinearClamp, uv - float2(0, radius.y)).rgb) * 0.125h;
                color += (SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_LinearClamp, uv + radius).rgb
                        + SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_LinearClamp, uv - radius).rgb
                        + SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_LinearClamp, uv + float2(radius.x, -radius.y)).rgb
                        + SAMPLE_TEXTURE2D(_CameraSortingLayerTexture, sampler_LinearClamp, uv + float2(-radius.x, radius.y)).rgb) * 0.0625h;
                return half4(color, strength);
            }
            ENDHLSL
        }
    }
}
