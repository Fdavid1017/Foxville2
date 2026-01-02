Shader "Custom/SpriteDirtUV"
{
    Properties
    {
        [MainTexture] _MainTex ("Sprite Texture", 2D) = "white" {}
        _DirtTex ("Dirt Texture", 2D) = "black" {}
        _DirtColor ("Dirt Color", Color) = (0.4, 0.25, 0.1, 1)
        _DirtAmount ("Dirt Amount", Range(0, 1)) = 0.5
        _DirtScale ("Dirt Scale", Float) = 1.0
        _DirtOffset ("Dirt Offset", Vector) = (0,0,0,0)
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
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
                float4 positionOS   : POSITION;
                float2 uv           : TEXCOORD0;
                float4 color        : COLOR;
            };

            struct Varyings
            {
                float4 positionCS   : SV_POSITION;
                float2 uv           : TEXCOORD0;
                float4 color        : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_DirtTex);
            SAMPLER(sampler_DirtTex);

            CBUFFER_START(UnityPerMaterial)
            float4 _DirtColor;
            float _DirtAmount;
            float _DirtScale;
            float4 _DirtOffset;
            CBUFFER_END

            Varyings vert (Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                OUT.color = IN.color;
                return OUT;
            }

            half4 frag (Varyings IN) : SV_Target
            {
                half4 mainCol = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);
                
                // Az UV koordinátákat skálázzuk és eltoljuk a sárnak
                float2 dirtUV = IN.uv * _DirtScale + _DirtOffset.xy;
                half4 dirtTex = SAMPLE_TEXTURE2D(_DirtTex, sampler_DirtTex, dirtUV);

                float dirtMask = dirtTex.r * _DirtAmount;
                
                // Csak ott színezzük, ahol a karakter látható (alpha > 0)
                mainCol.rgb = lerp(mainCol.rgb, _DirtColor.rgb, dirtMask * mainCol.a);

                return mainCol * IN.color;
            }
            ENDHLSL
        }
    }
}