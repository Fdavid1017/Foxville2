Shader "Custom/SpriteDirtOverlay"
{
    Properties
    {
        [MainTexture] _MainTex ("Sprite Texture", 2D) = "white" {}
        _DirtTex ("Dirt Texture (Grayscale)", 2D) = "white" {}
        _DirtColor ("Dirt Color", Color) = (0.4, 0.25, 0.1, 1)
        _DirtAmount ("Dirt Amount", Range(0, 1)) = 0.5
        _DirtScale ("Dirt Scale", Float) = 2.0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 worldUV : TEXCOORD1;
                float4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_DirtTex);
            SAMPLER(sampler_DirtTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _DirtColor;
                float _DirtAmount;
                float _DirtScale;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;

                // worldPos helyett positionOS-t használunk (Object Space)
                // Így a minta a karakterhez rögzül
                OUT.worldUV = IN.positionOS.xy * _DirtScale;

                OUT.color = IN.color;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 mainCol = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);

                // A minta most már követi az objektumot
                half4 dirtTex = SAMPLE_TEXTURE2D(_DirtTex, sampler_DirtTex, IN.worldUV);

                float dirtMask = dirtTex.r * _DirtAmount;
                mainCol.rgb = lerp(mainCol.rgb, _DirtColor.rgb, dirtMask * mainCol.a);

                return mainCol * IN.color;
            }
            ENDHLSL
        }
    }
}