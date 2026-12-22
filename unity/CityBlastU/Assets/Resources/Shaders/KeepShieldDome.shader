Shader "CityBlast/KeepShieldDome"
{
    Properties
    {
        _MainColor ("Dome Fill Color", Color) = (0.18, 0.85, 1.0, 0.14)
        _RimColor ("Dome Rim Glow", Color) = (0.58, 0.97, 1.0, 0.86)
        _BaseColor ("Ground Ring Glow", Color) = (0.35, 0.95, 1.0, 0.78)
        _ImpactColor ("Impact Flash Color", Color) = (0.94, 1.0, 1.0, 1.0)
        _Open ("Open Progress", Range(0, 1)) = 1.0
        _ActiveK ("Active Shield Boost", Range(0, 1)) = 0.0
        _FlashBoost ("Global Flash Boost", Range(0, 1)) = 0.0
        _ReduceMotion ("Reduce Motion", Float) = 0.0
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+5" "IgnoreProjector"="True" }
        LOD 150
        Cull Back
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            fixed4 _MainColor;
            fixed4 _RimColor;
            fixed4 _BaseColor;
            fixed4 _ImpactColor;
            half _Open;
            half _ActiveK;
            half _FlashBoost;
            half _ReduceMotion;
            float4 _Imp0;
            float4 _Imp1;
            float4 _Imp2;
            float4 _Imp3;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 localDir : TEXCOORD2;
                float2 uv : TEXCOORD3;
                UNITY_FOG_COORDS(4)
            };

            // Lightweight crisp hexagonal cell edge distance for playful energy-shield texture
            half HexEdge(float2 p)
            {
                const float2 s = float2(1.0, 1.7320508);
                float2 a = fmod(p, s) - s * 0.5;
                float2 b = fmod(p + s * 0.5, s) - s * 0.5;
                float2 gv = dot(a, a) < dot(b, b) ? a : b;
                float2 ag = abs(gv);
                float d = max(dot(ag, normalize(s)), ag.x);
                return smoothstep(0.41, 0.495, d);
            }

            half EvalImpact(float3 dir, float4 imp)
            {
                // imp.xyz = normalized impact dir on dome, imp.w = age in seconds (< 0 means unused)
                if (imp.w < 0.0 || imp.w > 0.65) return 0.0;
                float age = imp.w;
                float fade = saturate(1.0 - age / 0.65);
                fade *= fade;
                float ang = acos(clamp(dot(dir, imp.xyz), -1.0, 1.0));
                float radius = age * 2.15;
                float ring = exp(-pow((ang - radius) * 9.5, 2.0));
                float core = exp(-ang * ang * 11.0) * saturate(1.0 - age * 3.0);
                return (ring * 0.95 + core * 1.15) * fade;
            }

            v2f vert(appdata v)
            {
                v2f o;
                float3 p = v.vertex.xyz;
                float t = _ReduceMotion > 0.5 ? 0.0 : _Time.y;
                // Gentle breathing expansion when active (zero motion under Reduce Motion)
                float breathe = _ReduceMotion > 0.5 ? 0.0 : sin(t * 2.6) * (0.006 + 0.008 * _ActiveK);
                p += v.normal * breathe;

                o.pos = UnityObjectToClipPos(float4(p, 1.0));
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, float4(p, 1.0)).xyz;
                o.localDir = normalize(float3(p.x, max(0.001, p.y), p.z));
                o.uv = v.uv;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float h = saturate(i.uv.y);
                // Smooth rising / dissolving vertical curtain with bright leading edge
                float cut = _Open * 1.08;
                float reveal = 1.0 - smoothstep(cut - 0.08, cut, h);
                if (reveal <= 0.005) discard;
                float leadEdge = smoothstep(cut - 0.14, cut - 0.02, h) * reveal * step(_Open, 0.995);

                float3 n = normalize(i.worldNormal);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
                float ndotv = saturate(dot(n, v));

                // Crisp Fresnel rim so silhouette reads cleanly at 393 px while interior stays super clear
                float fresnel = pow(1.0 - ndotv, 2.15);
                float rimSpec = pow(1.0 - ndotv, 4.2);

                // Soft glossy specular highlight on top-left of bubble (matches hybrid-casual toy lighting)
                float3 l = normalize(float3(0.42, 0.85, 0.32));
                float3 hVec = normalize(l + v);
                float spec = pow(saturate(dot(n, hVec)), 28.0) * 0.42;

                // Subtle geodesic hex energy pattern + gentle upward scanline
                float t = _ReduceMotion > 0.5 ? 0.0 : _Time.y;
                float2 hexUv = float2(i.uv.x * 16.0, h * 7.5 - t * 0.22);
                half hex = HexEdge(hexUv);
                float scan = _ReduceMotion > 0.5 ? 0.0 : pow(saturate(1.0 - abs(frac(h * 1.15 - t * 0.34) - 0.5) * 6.0), 2.0) * 0.16;

                // Luminous ground base ring anchoring the dome around the blue building
                float baseRing = smoothstep(0.18, 0.0, h);
                float baseLine = smoothstep(0.055, 0.0, h);

                // Dynamic impact flashes & expanding ripple waves (up to 4 simultaneous hits)
                float3 ldir = normalize(i.localDir);
                half imp = 0.0;
                imp += EvalImpact(ldir, _Imp0);
                imp += EvalImpact(ldir, _Imp1);
                imp += EvalImpact(ldir, _Imp2);
                imp += EvalImpact(ldir, _Imp3);
                imp = saturate(imp);

                // Combine playful translucent turquoise-sky shell
                float activeBoost = 1.0 + 0.24 * _ActiveK + 0.32 * _FlashBoost;
                fixed3 col = _MainColor.rgb;
                col = lerp(col, _RimColor.rgb, saturate(fresnel * 0.92 + hex * 0.24));
                col = lerp(col, _BaseColor.rgb, baseRing * 0.65);
                col += fixed3(0.65, 0.96, 1.0) * (rimSpec * 0.52 + spec + baseLine * 0.55 + scan + leadEdge * 0.85);
                col = lerp(col, _ImpactColor.rgb, saturate(imp * 0.92 + _FlashBoost * 0.35));

                float alpha = _MainColor.a * (0.78 + 0.22 * _ActiveK);
                alpha += fresnel * _RimColor.a * 0.72 * activeBoost;
                alpha += hex * (0.07 + 0.18 * fresnel + 0.30 * imp);
                alpha += baseRing * _BaseColor.a * 0.58 + baseLine * 0.28;
                alpha += spec * 0.55 + scan * 0.45 + leadEdge * 0.65 + imp * 0.78 + _FlashBoost * 0.16;
                alpha = saturate(alpha) * reveal;

                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, alpha);
            }
            ENDCG
        }
    }
}
