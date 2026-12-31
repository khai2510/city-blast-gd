Shader "CityBlast/SoftSandPad"
{
    Properties
    {
        _MainTex ("Sand Albedo", 2D) = "white" {}
        _Color ("Sand Tint", Color) = (0.98, 0.94, 0.86, 1)
        _TileScale ("World Tile Size (X,Z)", Vector) = (7.0, 10.5, 0, 0)
        _PadRadius ("Organic Pad Radius", Float) = 22.0
        _ShadowRadius ("Building Contact Shadow Radius", Float) = 10.0
        _ShadowStrength ("Building Contact Shadow Strength", Range(0, 0.75)) = 0.44
    }

    SubShader
    {
        Tags { "Queue"="Geometry+10" "RenderType"="Opaque" }
        LOD 200

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode"="ForwardBase" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog

            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            sampler2D _MainTex;
            fixed4 _Color;
            float4 _TileScale;
            float _PadRadius;
            float _ShadowRadius;
            half _ShadowStrength;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldPos : TEXCOORD0;
                float2 localXZ : TEXCOORD1;
                SHADOW_COORDS(2)
                UNITY_FOG_COORDS(3)
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.localXZ = v.vertex.xz;
                TRANSFER_SHADOW(o);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.worldPos.xz / max(float2(1.0, 1.0), _TileScale.xy);
                fixed3 albedo = tex2D(_MainTex, uv).rgb * _Color.rgb;
                // U-282 (UX 31/12 18:4x #5): Soften demolition pad saturation (<= 0.40 HSV) & dirt grain contrast
                float sLum = dot(albedo, fixed3(0.299, 0.587, 0.114));
                albedo = lerp(fixed3(sLum, sLum, sLum), albedo, 0.60);
                albedo = lerp(fixed3(0.76, 0.72, 0.62), albedo, 0.64);

                // Organic hand-crafted sandy edge matching web LA_LOT wobble
                float ang = atan2(i.localXZ.y, i.localXZ.x);
                float r = length(i.localXZ);
                float wobble = 1.0
                    + 0.030 * sin(ang * 5.0 + 1.3)
                    + 0.018 * sin(ang * 11.0 + 0.4)
                    + 0.010 * sin(ang * 23.0 + 2.1);
                float nr = r / max(1.0, _PadRadius * wobble);
                half alpha = 1.0 - smoothstep(0.87, 1.00, nr);
                if (alpha < 0.01) discard;

                // Slightly darker warm damp edge where sand meets grass
                half dampRim = 1.0 - 0.09 * smoothstep(0.75, 0.96, nr);

                // U-282: Deep warm-brown building contact shadow under footprint (matches DG-2/K2/mk2.py rgba(40,25,10,0.62))
                float sr = r / max(1.0, _ShadowRadius * 1.18);
                half contactK = _ShadowStrength * (1.0 - smoothstep(0.18, 1.08, sr));

                // Sunlit Lambert + real-time Unity shadow attenuation
                float3 L = normalize(_WorldSpaceLightPos0.xyz);
                half ndl = saturate(L.y);
                half shadow = SHADOW_ATTENUATION(i);
                fixed3 lit = albedo * dampRim * (fixed3(0.56, 0.54, 0.50) + _LightColor0.rgb * (0.48 * ndl * shadow));
                lit = lerp(lit, lit * fixed3(0.42, 0.31, 0.18), contactK);
                lit = lerp(lit * fixed3(0.72, 0.65, 0.56), lit, shadow);
                // Post-lighting saturation softening so sand pad stays calm <= 0.35 HSV while keeping grounded contact shadow
                float litLum = dot(lit, fixed3(0.299, 0.587, 0.114));
                lit = lerp(fixed3(litLum, litLum, litLum), lit, lerp(0.56, 0.72, contactK));

                fixed4 col = fixed4(lit, alpha);
                UNITY_APPLY_FOG(i.fogCoord, col);
                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}
