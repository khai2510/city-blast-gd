Shader "CityBlast/CitySkyBand"
{
    Properties
    {
        _MainTex ("Skyline & Clouds (RGBA)", 2D) = "white" {}
        _SkyTop ("Sky Zenith Color", Color) = (0.28, 0.69, 1.0, 1)
        _SkyMid ("Sky Mid Color", Color) = (0.596, 0.839, 1.0, 1)
        _SkyHor ("Sky Horizon Color", Color) = (0.80, 0.93, 1.0, 1)
        _GroundMist ("Bottom Park Mist Color", Color) = (0.76, 0.90, 0.99, 1)
        _Tint ("Skyline Tint", Color) = (1, 1, 1, 1)
        _RepeatX ("Horizontal Repeat", Float) = 6.0
        _HazeAmt ("Bottom Haze Blend", Range(0, 0.6)) = 0.08
    }

    SubShader
    {
        Tags { "Queue"="Geometry+5" "RenderType"="Opaque" "IgnoreProjector"="True" }
        LOD 100

        Pass
        {
            Cull Back
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed4 _SkyTop;
            fixed4 _SkyMid;
            fixed4 _SkyHor;
            fixed4 _GroundMist;
            fixed4 _Tint;
            float _RepeatX;
            half _HazeAmt;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // Smooth vertical sky backdrop gradient (zenith -> sunlit mid -> airy horizon)
                float v = saturate(i.uv.y);
                fixed3 sky = (v < 0.42)
                    ? lerp(_SkyHor.rgb, _SkyMid.rgb, smoothstep(0.0, 0.42, v))
                    : lerp(_SkyMid.rgb, _SkyTop.rgb, smoothstep(0.42, 1.0, v));

                // Sample repeating skyline + clouds band in the lower-mid portion of the cylinder (v = 0..0.74)
                float bandV = clamp(v / 0.74, 0.004, 0.996);
                fixed4 tex = fixed4(0, 0, 0, 0);
                if (v <= 0.74)
                {
                    float2 suv = float2(i.uv.x * _RepeatX, bandV);
                    tex = tex2D(_MainTex, suv);
                    tex.a *= 1.0 - smoothstep(0.71, 0.74, v);
                    tex.rgb *= _Tint.rgb;
                    // U-308 (LEAD-5): Keep distant skyline crisp with true colors (sat 0.90 >= 0.85, mist <= 0.08 <= 0.10) against clear blue sky
                    float sLum = dot(tex.rgb, fixed3(0.299, 0.587, 0.114));
                    tex.rgb = saturate(lerp(fixed3(sLum, sLum, sLum), tex.rgb, 0.90));
                    half baseHaze = saturate(_HazeAmt * (1.0 - smoothstep(0.0, 0.30, bandV)));
                    fixed3 mistCol = lerp(_GroundMist.rgb, _SkyHor.rgb, smoothstep(0.04, 0.28, bandV));
                    tex.rgb = lerp(tex.rgb, mistCol, baseHaze);
                }

                fixed3 col = lerp(sky, tex.rgb, tex.a);
                // Softly feather the bottom edge right above ground level so the treeline emerges organically from the park
                half botFeather = smoothstep(0.03, 0.09, v);
                // Fade cylinder smoothly into camera clear sky near the very top edge
                half edgeFade = 1.0 - smoothstep(0.86, 1.0, v);
                half outA = max(tex.a, edgeFade) * botFeather;
                return fixed4(col, outA);
            }
            ENDCG
        }
    }
    Fallback Off
}
