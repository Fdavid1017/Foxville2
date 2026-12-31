Shader "Moonhopp/Orbit"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sky", 2D) = "white" {}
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

            sampler2D _MainTex;
            float _Clock, _Drop;
            static const float2 size = float2(1672, 941);

            struct Interpolators
            {
                float4 position : SV_POSITION;
                float2 pixel : TEXCOORD0;
            };

            Interpolators vert(appdata_base input)
            {
                Interpolators o;
                o.position = UnityObjectToClipPos(input.vertex);
                o.pixel = float2(input.texcoord.x, 1 - input.texcoord.y) * size;
                return o;
            }

            float3 sky(float2 p)
            {
                return tex2D(_MainTex, float2(p.x / size.x, 1 - p.y / size.y)).rgb;
            }

            // The central strip of the sky texture is clear at every cloud height.
            float3 cloud(float2 p, float4 bounds, float travel, float phase, float3 color)
            {
                if (p.y < bounds.y || p.y > bounds.w) return color;
                float3 base = sky(float2(800, p.y));
                if (p.x >= bounds.x && p.x <= bounds.z) color = base;
                float shift = round(travel * (.4 + .6 * sin(phase + _Clock * .23)));
                float x = p.x - shift;
                if (x < bounds.x || x > bounds.z) return color;
                float edge = min(p.x, size.x - p.x);
                float fade = (1 - smoothstep(285, 483, edge)) * smoothstep(0, 40, min(x, size.x - x));
                float3 vapor = max(0, sky(float2(x, p.y)) - base);
                return color + vapor * fade;
            }

            float4 frag(Interpolators input) : SV_Target
            {
                float2 p = input.pixel;
                float drop = round(_Drop);
                float2 source = p;
                if (p.y > 580)
                {
                    source.y = max(580, p.y - drop);
                    if (p.y < 580 + drop) source.x = 800;
                }
                float3 color = sky(source);
                if (source.y > 750 && color.r > color.b * 1.15)
                {
                    float wave = sin(_Clock * 4 + source.x * .035 + source.y * .08);
                    float pulse = .9 + .24 * wave + .16 * sin(_Clock * 10 + source.x * .09);
                    color *= pulse;
                    color.g += .085 * saturate(wave + .4);
                }
                bool moon = distance(p, float2(1400, 120)) < 106;
                if (p.y < 580 && !moon && color.r > .075)
                {
                    float phase = floor(p.x / 34) * 1.12 + floor(p.y / 30) * 2.71;
                    float glow = .5 + .5 * sin(phase + _Clock * (2 + sin(phase)));
                    color *= .42 + 1.48 * glow * glow;
                }
                color = cloud(p, float4(35, 88, 297, 143), 410, -.7, color);
                color = cloud(p, float4(77, 212, 202, 244), 390, 2.1, color);
                color = cloud(p, float4(0, 441, 141, 487), 412, 4.5, color);
                float rightCloudStart = p.y < 208 ? 1500 : 1451;
                color = cloud(p, float4(rightCloudStart, 184, 1672, 240), -420, .3, color);
                color = cloud(p, float4(1526, 401, 1672, 451), -438, 3.2, color);
                return float4(color, 1);
            }
            ENDCG
        }
    }
}
