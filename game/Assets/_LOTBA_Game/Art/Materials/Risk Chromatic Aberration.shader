Shader "Hidden/LOTBA/Chromatic Aberration"
{
    Properties
    {
        _MainTex ("Camera Color", 2D) = "white" {}
        _ShiftPixels ("Edge Shift (pixels per channel)", Float) = 0
    }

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
            float4 _MainTex_TexelSize;
            float _ShiftPixels;

            half4 frag(v2f_img input) : SV_Target
            {
                float2 radial = input.uv * 2.0 - 1.0;
                float edge = smoothstep(0.45, 1.0, length(radial));
                float2 shift = radial * edge * abs(_MainTex_TexelSize.xy) * _ShiftPixels;
                half4 color = tex2D(_MainTex, input.uv);
                color.r = tex2D(_MainTex, saturate(input.uv + shift)).r;
                color.b = tex2D(_MainTex, saturate(input.uv - shift)).b;
                return color;
            }
            ENDCG
        }
    }
    Fallback Off
}
