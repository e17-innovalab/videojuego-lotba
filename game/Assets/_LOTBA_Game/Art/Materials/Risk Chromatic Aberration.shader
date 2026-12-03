Shader "Hidden/LOTBA/Chromatic Aberration"
{
    Properties
    {
        _MainTex ("Camera Color", 2D) = "white" {}
        _ShiftPixels ("Edge Shift (pixels per channel)", Float) = 0
        _PeripheralBlur ("Peripheral Blur (pixels at 1080p)", Float) = 0
        _PeripheralClearRadius ("Peripheral Clear Radius", Float) = 0.7
        _PeripheralWarp ("Peripheral Warp", Float) = 0
        _PeripheralWarpClearRadius ("Peripheral Warp Clear Radius", Float) = 0.65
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
            float _PeripheralBlur;
            float _PeripheralClearRadius;
            float _PeripheralWarp;
            float _PeripheralWarpClearRadius;

            half4 frag(v2f_img input) : SV_Target
            {
                float2 radial = input.uv * 2.0 - 1.0;
                float radius = length(radial);
                float warpEdge = smoothstep(_PeripheralWarpClearRadius, 1.4142, radius);
                float2 uv = input.uv - radial * (0.5 * warpEdge * _PeripheralWarp);
                float edge = smoothstep(0.45, 1.0, radius);
                float2 shift = radial * edge * abs(_MainTex_TexelSize.xy) * _ShiftPixels;
                half4 color = tex2D(_MainTex, uv);
                float blurEdge = smoothstep(_PeripheralClearRadius, 1.2, radius);
                float blurAmount = _PeripheralBlur * blurEdge;
                if (blurAmount > 0.01)
                {
                    float2 streak = radial * (blurAmount / 1080.0);
                    color = color * 0.4
                        + tex2D(_MainTex, saturate(uv + streak)) * 0.2
                        + tex2D(_MainTex, saturate(uv - streak)) * 0.2
                        + tex2D(_MainTex, saturate(uv + streak * 2.0)) * 0.1
                        + tex2D(_MainTex, saturate(uv - streak * 2.0)) * 0.1;
                }
                if (_ShiftPixels > 0.01)
                {
                    float chromaticMix = 1.0 - 0.45 * saturate(blurAmount);
                    color.r = lerp(color.r, tex2D(_MainTex, saturate(uv + shift)).r, chromaticMix);
                    color.b = lerp(color.b, tex2D(_MainTex, saturate(uv - shift)).b, chromaticMix);
                }
                return color;
            }
            ENDCG
        }
    }
    Fallback Off
}
