Shader "Hidden/Hangman/ForestIdle"
{
    Properties { _MainTex ("Forest", 2D) = "white" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _Blink;
            float _Fox;
            float _Seconds;

            // Masks use top-left pixel coordinates of the original forest artwork.
            float mask(float2 p, float2 center, float2 radius)
            {
                float2 d = (p - center) / radius;
                return 1 - smoothstep(0.25, 1, dot(d, d));
            }

            float4 frag(v2f_img input) : SV_Target
            {
                float2 uv = input.uv;
                if (_Fox == 0 && uv.x > 0.45) return tex2D(_MainTex, uv);
                float2 size = float2(1672, 941);
                float2 p = float2(uv.x, 1 - uv.y) * size;
                float t = _Seconds;
                float wind = sin(t * 1.6) + 0.4 * sin(t * 2.7);
                if (_Fox == 0)
                {
                    p.x += wind * 4 * mask(p, float2(75, 845), float2(110, 75));
                    p.x += sin(t * 1.8 + 1) * 3 * mask(p, float2(179, 728), float2(70, 80));
                    p.x += wind * 2 * mask(p, float2(622, 91), float2(105, 78));

                    float4 forest = tex2D(_MainTex, float2(p.x / size.x, 1 - p.y / size.y));
                    forest.rgb *= 1 - 0.56 * mask(p, float2(437, 832), float2(216, 28));
                    return forest;
                }

                // Fox coordinates are independent of its position on the stage.
                size = float2(550, 550);
                p = float2(uv.x, 1 - uv.y) * size;
                float tail = mask(p, float2(435, 252), float2(140, 230));
                p.xy += tail * float2(8 * sin(t * 1.55), 5 * cos(t * 1.55));
                float breath = sin(t * 2.15);
                p.y += 3 * breath * mask(p, float2(226, 186), float2(235, 290));
                p.x -= (p.x - 226) * 0.022 * breath * mask(p, float2(226, 358), float2(116, 100));

                float side = p.x < 226 ? -1 : 1;
                float twitch = pow(saturate(cos(1.42 * t + side)), 24);
                float ear = mask(p, float2(226 + side * 115, 56), float2(90, 94));
                p.x += side * ear * (7 * twitch + wind);
                p.y -= ear * 4 * twitch;

                float2 eye = p - float2(226 + side * 50, 195);
                float gaze = clamp(sin(t * 0.93) * 3, -1, 1);
                p.x -= 2.5 * gaze * mask(eye, float2(-side * 6, 0), float2(27, 24));
                float2 sampleUV = float2(p.x / size.x, 1 - p.y / size.y);
                bool blink = abs(frac(t / 4.7) - 0.54) < 0.018;

                if (!blink) return tex2D(_MainTex, sampleUV);
                return tex2D(_Blink, sampleUV);
            }
            ENDCG
        }
    }
}
