Shader "CityBlast/TntXray"
{
    Properties
    {
        _MainTex ("TNT Sprite (RGBA)", 2D) = "white" {}
        _Color ("Visible Tint", Color) = (1, 1, 1, 1)
        _XrayColor ("Occluded Fill (Crimson Red, ~65% Alpha)", Color) = (0.88, 0.10, 0.09, 0.65)
        _XrayRimColor ("Occluded Rim Outline", Color) = (1.0, 1.0, 1.0, 0.98)
        _XrayRimPx ("Outline Width (Screen Px, ~2pt)", Range(1.0, 10.0)) = 5.5
        _DetailMix ("Silhouette Detail Subtlety", Range(0.0, 1.0)) = 0.65
        _PulseAmp ("Breath Pulse Amplitude", Range(0.0, 0.15)) = 0.03
        _PulseSpeed ("Breath Pulse Speed", Range(0.0, 8.0)) = 3.0
        _XrayStrength ("X-Ray Strength (0=Off, 1=On)", Range(0.0, 1.0)) = 1.0
        _VisibleStrength ("Visible Pass Strength (0=X-Ray Only, 1=Normal)", Range(0.0, 1.0)) = 1.0
        _IgnoreSuppress ("Ignore Global Suppress (0=No, 1=Yes)", Range(0.0, 1.0)) = 0.0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent+50"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
        }

        // Pass 1: Occluded x-ray silhouette (draws ONLY behind depth-writing geometry, never over HUD)
        Pass
        {
            Name "XRAY_OCCLUDED"
            Cull Off
            Lighting Off
            ZWrite Off
            ZTest Greater
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            Fog { Mode Off }

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertXray
            #pragma fragment fragXray
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _XrayColor;
            fixed4 _XrayRimColor;
            half _XrayRimPx;
            half _DetailMix;
            half _PulseAmp;
            half _PulseSpeed;
            half _TntXraySuppress;
            half _IgnoreSuppress;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(half, _XrayStrength)
                UNITY_DEFINE_INSTANCED_PROP(half, _VisibleStrength)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            half SampleAlphaBounded(float2 uv, float2 duvX, float2 duvY)
            {
                float inBounds = step(0.0, uv.x) * step(uv.x, 1.0) * step(0.0, uv.y) * step(uv.y, 1.0);
                return (half)(tex2D(_MainTex, saturate(uv), duvX, duvY).a * inBounds);
            }

            v2f vertXray(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 fragXray(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                float2 duvX = ddx(i.uv);
                float2 duvY = ddy(i.uv);
                fixed4 tex = tex2D(_MainTex, i.uv, duvX, duvY);

                half xrayOn = UNITY_ACCESS_INSTANCED_PROP(Props, _XrayStrength) * saturate(1.0h - _TntXraySuppress * (1.0h - _IgnoreSuppress));
                clip(xrayOn - 0.001h);
                clip(tex.a - 0.04h);

                // 8-tap screen-space isotropic alpha erosion (~2pt crisp white rim invariant to nPOTScale and quad aspect)
                float2 d = float2(length(float2(duvX.x, duvY.x)), length(float2(duvX.y, duvY.y))) * _XrayRimPx;
                d = clamp(d, float2(0.032, 0.022), float2(0.105, 0.072));
                float2 diag = d * 0.70710678;
                half minA = SampleAlphaBounded(i.uv + float2(d.x, 0.0), duvX, duvY);
                minA = min(minA, SampleAlphaBounded(i.uv - float2(d.x, 0.0), duvX, duvY));
                minA = min(minA, SampleAlphaBounded(i.uv + float2(0.0, d.y), duvX, duvY));
                minA = min(minA, SampleAlphaBounded(i.uv - float2(0.0, d.y), duvX, duvY));
                minA = min(minA, SampleAlphaBounded(i.uv + float2(diag.x, diag.y), duvX, duvY));
                minA = min(minA, SampleAlphaBounded(i.uv + float2(-diag.x, diag.y), duvX, duvY));
                minA = min(minA, SampleAlphaBounded(i.uv + float2(diag.x, -diag.y), duvX, duvY));
                minA = min(minA, SampleAlphaBounded(i.uv + float2(-diag.x, -diag.y), duvX, duvY));
                half edgeRim = smoothstep(0.02h, 0.42h, (half)tex.a - minA);

                // Also highlight baked white rim on Charges/tnt.png so outline reads cleanly over red brick & stone
                half minRGB = min(tex.r, min(tex.g, tex.b));
                half maxRGB = max(tex.r, max(tex.g, tex.b));
                half sat = maxRGB - minRGB;
                half bakedRim = smoothstep(0.82h, 0.95h, minRGB) * (1.0h - smoothstep(0.06h, 0.18h, sat));
                half rim = saturate(max(edgeRim, bakedRim * 0.92h));

                // U-282 (UX 01/01 03:4x e): Keep dark charcoal strap/wires clearly visible over ~65% crimson-red sticks + 2pt white rim,
                // never washing out to pale pink on red brick while staying translucent & distinct from opaque vivid front TNT.
                half isDarkBelt = (1.0h - smoothstep(0.32h, 0.48h, maxRGB)) * (1.0h - smoothstep(0.10h, 0.24h, (half)tex.r - (half)tex.b));
                half bodyVal = smoothstep(0.18h, 0.78h, maxRGB);
                half shade = lerp(1.0h, 0.64h + 0.38h * bodyVal, _DetailMix);
                half pulse = 1.0h + sin(_Time.y * _PulseSpeed) * _PulseAmp;

                fixed3 redRgb = saturate(_XrayColor.rgb * shade);
                fixed3 beltRgb = fixed3(0.10, 0.11, 0.16);
                fixed3 fillRgb = lerp(redRgb, beltRgb, isDarkBelt);
                fixed3 rgb = lerp(fillRgb, _XrayRimColor.rgb, rim);
                half maxFill = lerp(0.68h, 0.88h, _IgnoreSuppress);
                half baseFillA = min((half)_XrayColor.a * pulse, maxFill);
                half fillA = lerp(baseFillA, max(baseFillA, 0.78h), isDarkBelt);
                half rimA = min((half)_XrayRimColor.a, 0.98h);
                half alpha = lerp(fillA, rimA, rim) * (half)tex.a * (half)i.color.a * xrayOn;
                alpha = saturate(alpha);
                return fixed4(rgb, alpha);
            }
            ENDCG
        }

        // Pass 2: Normal unoccluded TNT sprite (pixel-identical to Sprites/Default when visible)
        Pass
        {
            Name "VISIBLE_TNT"
            Cull Off
            Lighting Off
            ZWrite Off
            ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            Fog { Mode Off }

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vertVis
            #pragma fragment fragVis
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(half, _XrayStrength)
                UNITY_DEFINE_INSTANCED_PROP(half, _VisibleStrength)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            v2f vertVis(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 fragVis(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                half visOn = UNITY_ACCESS_INSTANCED_PROP(Props, _VisibleStrength);
                clip(visOn - 0.001h);

                fixed4 c = tex2D(_MainTex, i.uv) * _Color * i.color;
                c.a *= visOn;
                clip(c.a - 0.002h);
                return c;
            }
            ENDCG
        }
    }

    Fallback "Sprites/Default"
}
