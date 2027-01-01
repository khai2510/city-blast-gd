Shader "CityBlast/WreckingBallMetal"
{
    Properties
    {
        _Color ("Base Color", Color) = (0.05, 0.055, 0.068, 1)
        _SpecColor2 ("Specular Color", Color) = (1, 1, 1, 1)
        _SpecPower ("Specular Power", Float) = 72.0
        _SpecBoost ("Specular Boost", Float) = 1.45
        _BroadSpec ("Broad Sheen", Float) = 0.26
        _RimColor ("Rim Color", Color) = (0.86, 0.93, 1.0, 1)
        _RimPower ("Rim Power", Float) = 2.6
        _RimStrength ("Rim Strength", Float) = 0.54
        _Metallic ("Metallic Factor", Range(0, 1)) = 0.0
        _Alpha ("Alpha", Range(0, 1)) = 1.0
        _ZTest ("ZTest", Float) = 4
        _ZWrite ("ZWrite", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 150

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode"="ForwardBase" }
            Cull Back
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite [_ZWrite]
            ZTest [_ZTest]

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Lighting.cginc"

            fixed4 _Color;
            fixed4 _SpecColor2;
            half _SpecPower;
            half _SpecBoost;
            half _BroadSpec;
            fixed4 _RimColor;
            half _RimPower;
            half _RimStrength;
            half _Metallic;
            half _Alpha;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                UNITY_FOG_COORDS(2)
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 n = normalize(i.worldNormal);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 lSun = normalize(_WorldSpaceLightPos0.xyz);
                // View-aligned upper-left studio key so glossy highlight stays crisp from every camera orbit quarter
                float3 camRight = normalize(cross(float3(0.0, 1.0, 0.0), v));
                float3 camUp = normalize(cross(v, camRight));
                float3 lStudio = normalize(v * 0.56 + camUp * 0.68 - camRight * 0.42);
                float3 hStudio = normalize(lStudio + v);
                float3 hSun = normalize(lSun + v);

                float ndotv = saturate(dot(n, v));
                float fresnel = pow(1.0 - ndotv, max(1.0, _RimPower));
                float3 refl = reflect(-v, n);

                // Crisp dual-lobe specular (tight studio hotspot + broad soft gloss band)
                float specTight = pow(saturate(dot(n, hStudio)), _SpecPower) * _SpecBoost
                                + pow(saturate(dot(n, hSun)), _SpecPower * 0.75) * (_SpecBoost * 0.45);
                float specBroad = pow(saturate(dot(n, hStudio)), 14.0) * _BroadSpec;

                // Analytical sunlit chrome-silver sky/horizon/ground reflection ramp
                float ry = refl.y;
                fixed3 skyCol = fixed3(0.96, 0.98, 1.00);
                fixed3 horCol = fixed3(0.56, 0.64, 0.74);
                fixed3 darkBand = fixed3(0.26, 0.31, 0.38);
                fixed3 gndCol = fixed3(0.76, 0.80, 0.86);
                fixed3 envCol = (ry >= 0.0)
                    ? lerp(horCol, skyCol, smoothstep(0.0, 0.68, ry))
                    : lerp(darkBand, gndCol, smoothstep(-0.18, -0.78, ry));

                // Glossy obsidian enamel path (_Metallic ~ 0)
                float hemi = saturate(n.y * 0.5 + 0.5);
                float ndotl = saturate(dot(n, lStudio) * 0.65 + 0.35);
                fixed3 enamelBase = _Color.rgb * lerp(0.55, 1.25, ndotl) + fixed3(0.025, 0.032, 0.044) * hemi;
                float skyArc = smoothstep(0.32, 0.82, ry) * 0.16;
                fixed3 enamelCol = enamelBase
                                 + _SpecColor2.rgb * (specTight + specBroad + skyArc)
                                 + _RimColor.rgb * (fresnel * _RimStrength);

                // Polished chrome-silver path (_Metallic ~ 1)
                float linkShade = lerp(0.68, 1.12, saturate(dot(n, lStudio) * 0.5 + 0.5));
                fixed3 metalCol = _Color.rgb * envCol * linkShade
                                + _SpecColor2.rgb * (specTight * 0.85 + specBroad * 0.55)
                                + _RimColor.rgb * (fresnel * _RimStrength);

                fixed3 col = saturate(lerp(enamelCol, metalCol, _Metallic));
                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, _Alpha);
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
