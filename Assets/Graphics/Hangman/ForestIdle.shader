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
                if (uv.x > 0.45) return tex2D(_MainTex, uv);
                float2 size = float2(1672, 941);
                float2 p = float2(uv.x, 1 - uv.y) * size;
                float t = _Seconds;
                float wind = sin(t * 1.6) + 0.4 * sin(t * 2.7);
                p.x += wind * 4 * mask(p, float2(75, 845), float2(110, 75));
                p.x += sin(t * 1.8 + 1) * 3 * mask(p, float2(179, 728), float2(70, 80));
                p.x += wind * 2 * mask(p, float2(622, 91), float2(105, 78));

                float4 forest = tex2D(_MainTex, float2(p.x / size.x, 1 - p.y / size.y));
                forest.rgb *= 1 - 0.56 * mask(p, float2(437, 832), float2(216, 28));
                return forest;
            }

            ENDCG
        }
    }
}
