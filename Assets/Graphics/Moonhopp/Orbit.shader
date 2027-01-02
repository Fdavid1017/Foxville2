Shader "Moonhopp/Orbit"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sky", 2D) = "white" {}
        _Surface ("Lunar surface", 2D) = "black" {}
        _Clock ("Time", Float) = 0
        _Drop ("Surface offset", Float) = 0
    }

    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Opaque" }
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex, _Surface;
            float _Clock, _Drop;
            static const float2 size = float2(1672, 941);

            struct Interpolators
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Interpolators vert(appdata_base input)
            {
                Interpolators o;
                o.position = UnityObjectToClipPos(input.vertex);
                o.uv = input.texcoord.xy;
                return o;
            }

            float4 frag(Interpolators input) : SV_Target
            {
                float2 uv = input.uv;
                float2 p = float2(uv.x, 1 - uv.y) * size;
                float3 color = tex2D(_MainTex, uv).rgb;
                bool moon = distance(p, float2(1400, 120)) < 106;
                if (p.y < 580 && !moon && color.r > .075)
                {
                    float phase = floor(p.x / 34) * 1.12 + floor(p.y / 30) * 2.71;
                    float glow = .5 + .5 * sin(phase + _Clock * (2 + sin(phase)));
                    color *= .42 + 1.48 * glow * glow;
                }

                float drop = round(_Drop);
                float2 surfaceUv = uv + float2(0, drop / size.y);
                if (surfaceUv.y <= 1)
                {
                    float4 surface = tex2D(_Surface, surfaceUv);
                    float y = p.y - drop;
                    if (y > 750 && surface.r > surface.b * 1.15)
                    {
                        float wave = sin(_Clock * 4 + p.x * .035 + y * .08);
                        surface.rgb *= .9 + .24 * wave + .16 * sin(_Clock * 10 + p.x * .09);
                        surface.g += .085 * saturate(wave + .4);
                    }
                    color = lerp(color, surface.rgb, surface.a);
                }
                return float4(color, 1);
            }
            ENDCG
        }
    }
}
