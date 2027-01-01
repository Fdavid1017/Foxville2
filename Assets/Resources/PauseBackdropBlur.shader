Shader "Hidden/Foxville/PauseBackdropBlur"
{
    Properties { _MainTex ("Screen", 2D) = "black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment Fragment
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float2 _Direction;

            half4 Fragment(v2f_img input) : SV_Target
            {
                float2 uv = input.uv;
                half3 color = tex2D(_MainTex, uv).rgb * 0.227027h;
                color += (tex2D(_MainTex, uv - _Direction * 1.384615).rgb
                        + tex2D(_MainTex, uv + _Direction * 1.384615).rgb) * 0.316216h;
                color += (tex2D(_MainTex, uv - _Direction * 3.230769).rgb
                        + tex2D(_MainTex, uv + _Direction * 3.230769).rgb) * 0.070270h;
                return half4(color, 1);
            }
            ENDCG
        }
    }
}
