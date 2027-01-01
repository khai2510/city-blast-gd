Shader "CityBlast/WindowGlass"
{
    Properties
    {
        _Color ("Glass Base Tint", Color) = (0.34, 0.54, 0.68, 1)
        _SkyReflect ("Sky Reflection Tint", Color) = (0.64, 0.89, 1.0, 1)
        _HorReflect ("Horizon Reflection Tint", Color) = (0.94, 0.98, 1.0, 1)
        _InteriorCol ("Recessed Interior Color", Color) = (0.09, 0.16, 0.24, 1)
        _SheenStrength ("Diagonal Sheen Strength", Range(0, 1.5)) = 0.66
        _FresnelStrength ("Fresnel Sky Rim", Range(0, 1.2)) = 0.50
        _SpecPower ("Sun Specular Power", Range(8, 128)) = 48.0
        _SpecStrength ("Sun Specular Strength", Range(0, 2.0)) = 0.72
        _UseUV ("Use Mesh UV (1=Batched, 0=Unit Local)", Range(0, 1)) = 0.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry+1" }
        LOD 200

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode"="ForwardBase" }

            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            fixed4 _SkyReflect;
            fixed4 _HorReflect;
            fixed4 _InteriorCol;
            half _SheenStrength;
            half _FresnelStrength;
            half _SpecPower;
            half _SpecStrength;
            half _UseUV;
            float4 _CityLotOrigin;
            float _CityFenceR;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float2 paneUV : TEXCOORD2;
                SHADOW_COORDS(3)
                UNITY_FOG_COORDS(4)
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;

                // Derive crisp 0..1 pane coordinates even when Sim.KdMesh supplies no mesh UVs
                float3 an = abs(v.normal);
                float2 localUV;
                if (an.z >= an.x && an.z >= an.y)
                    localUV = v.vertex.xy + 0.5;
                else if (an.x >= an.y)
                    localUV = v.vertex.zy + 0.5;
                else
                    localUV = v.vertex.xz + 0.5;

                o.paneUV = lerp(saturate(localUV), v.uv, _UseUV);
                TRANSFER_SHADOW(o);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                fixed4 instCol = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);

                float3 n = normalize(i.worldNormal);
                float3 l = normalize(_WorldSpaceLightPos0.xyz);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 r = reflect(-v, n);
                float shadow = SHADOW_ATTENUATION(i);

                float2 uv = saturate(i.paneUV);
                float u = uv.x;
                float vy = uv.y;

                // 1) Recessed room depth gradient (dark ceiling shadow near top -> sunlit architectural tint below)
                fixed3 deepTint = lerp(_InteriorCol.rgb, instCol.rgb * 0.62, 0.45);
                fixed3 midTint = lerp(_InteriorCol.rgb * 0.55, instCol.rgb * 1.05, 0.72);
                fixed3 baseGlass = lerp(midTint, deepTint, smoothstep(0.15, 0.92, vy));

                // 2) View-dependent sunlit sky & soft cloud reflection
                float skyH = saturate(r.y * 0.85 + 0.25);
                fixed3 skyRef = lerp(_HorReflect.rgb, _SkyReflect.rgb, smoothstep(0.05, 0.82, skyH));
                // Gentle angled cloud reflection band drifting subtly across world space
                float cloudWave = sin(r.x * 5.2 + r.z * 4.1 + i.worldPos.y * 0.08) * 0.5 + 0.5;
                skyRef = lerp(skyRef, fixed3(1.0, 1.0, 1.0), cloudWave * 0.16 * (1.0 - skyH));

                // 3) Signature hybrid-casual double diagonal glass sheen streaks with view parallax
                float3 rightRef = normalize(cross(float3(0.0, 1.0, 0.0), n) + float3(0.0001, 0.0, 0.0001));
                float parallax = dot(v, rightRef) * 0.16 + (v.y - 0.35) * 0.10;
                float diag = u * 0.76 + (1.0 - vy) * 0.56 + parallax;
                float streak1 = smoothstep(0.42, 0.47, diag) * (1.0 - smoothstep(0.55, 0.61, diag));
                float streak2 = smoothstep(0.66, 0.69, diag) * (1.0 - smoothstep(0.73, 0.76, diag));
                float innerMask = smoothstep(0.03, 0.10, u) * smoothstep(0.03, 0.10, 1.0 - u)
                                * smoothstep(0.03, 0.10, vy) * smoothstep(0.03, 0.10, 1.0 - vy);
                float sheen = saturate(streak1 * 0.78 + streak2 * 0.46) * _SheenStrength * innerMask;

                // 4) Recessed window reveal shadow along top & inner sash perimeter (eliminates flat sticker look)
                float topRecess = 1.0 - smoothstep(0.0, 0.16, 1.0 - vy);
                float edgeDist = min(min(u, 1.0 - u), min(vy, 1.0 - vy));
                float sashAO = 1.0 - smoothstep(0.0, 0.085, edgeDist);
                float recessDark = 1.0 - saturate(topRecess * 0.36 + sashAO * 0.28);

                // 5) Fresnel grazing sky reflection + crisp sunlit specular highlight
                float ndotv = saturate(abs(dot(n, v)));
                float fres = pow(1.0 - ndotv, 2.2) * _FresnelStrength;
                float reflectMix = saturate(0.24 + fres * 0.62);

                float ndotl = saturate(dot(n, l));
                float3 h = normalize(l + v);
                float spec = pow(saturate(dot(n, h)), _SpecPower) * _SpecStrength * lerp(0.35, 1.0, shadow) * saturate(ndotl * 2.2 + 0.25);

                // Compose bright, readable reflective glass
                fixed3 litGlass = lerp(baseGlass, skyRef, reflectMix) * recessDark;
                fixed3 sheenCol = lerp(_HorReflect.rgb, fixed3(1.0, 1.0, 1.0), 0.55);
                fixed3 col = litGlass
                           + sheenCol * sheen * lerp(0.55, 1.0, shadow)
                           + _LightColor0.rgb * spec;

                // Gentle sunlit exposure lift so dark facades still read clearly as reflective glass at 393 px
                col = saturate(col * lerp(0.84, 1.06, ndotl * shadow * 0.5 + 0.5));

                // U-282 + U-297: Soften batched backdrop house windows (_UseUV > 0.5) strictly behind the fence (hero windows stay vivid!)
                if (_UseUV > 0.5)
                {
                    float2 lotOrigin = _CityLotOrigin.xy;
                    float2 relXZ = i.worldPos.xz - lotOrigin;
                    float2 camAway = lotOrigin - _WorldSpaceCameraPos.xz;
                    float camLen = max(0.001, length(camAway));
                    float depthPastCenter = dot(relXZ, camAway / camLen);
                    float fenceR = _CityFenceR > 1.0 ? _CityFenceR : 28.0;
                    float farCityK = smoothstep(fenceR + 0.5, fenceR + 9.0, depthPastCenter);

                    float wLum = dot(col, fixed3(0.299, 0.587, 0.114));
                    col = lerp(fixed3(wLum, wLum, wLum), col, lerp(1.0, 0.36, farCityK));
                    float mistK = farCityK * saturate(smoothstep(fenceR + 2.0, fenceR + 68.0, depthPastCenter) * 0.52 + 0.28);
                    col = lerp(col, fixed3(0.77, 0.87, 0.96), mistK);
                }

                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }

    FallBack "Diffuse"
}
