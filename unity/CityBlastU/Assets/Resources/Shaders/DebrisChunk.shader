Shader "CityBlast/DebrisChunk"
{
    Properties
    {
        _Color ("Base Color (RGB=Albedo, A=MatSpec)", Color) = (1, 1, 1, 0.2)
        _SkyBounce ("Hemisphere Sky Tint", Color) = (1.0, 0.98, 0.93, 1)
        _GroundBounce ("Hemisphere Ground Bounce", Color) = (0.82, 0.72, 0.60, 1)
        _HemiStrength ("Hemisphere Strength", Range(0, 1)) = 0.66
        _KeyStrength ("Direct Key Scale", Range(0, 1.5)) = 0.64
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 150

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

            fixed4 _SkyBounce;
            fixed4 _GroundBounce;
            half _HemiStrength;
            half _KeyStrength;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 objPos : TEXCOORD2;
                UNITY_FOG_COORDS(3)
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
                o.objPos = v.vertex.xyz;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                fixed4 instCol = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                fixed3 albedo = instCol.rgb;
                half matStyle = instCol.a;

                float3 n = normalize(i.worldNormal);
                float3 l = normalize(_WorldSpaceLightPos0.xyz);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 h = normalize(l + v);

                // Subtle procedural surface variation per material style (zero texture fetch):
                //   matStyle < 0.22: brick/concrete porous grit
                //   0.22..0.50:      wood plank grain / roof tile ridge
                //   0.50..0.80:      bent steel metallic sheen
                //   > 0.80:          sparkling icy glass shard
                float isGlass = step(0.80, matStyle);
                float isMetal = step(0.50, matStyle) * (1.0 - isGlass);
                float isWoodTile = step(0.22, matStyle) * (1.0 - isMetal) * (1.0 - isGlass);
                float isMasonry = 1.0 - step(0.22, matStyle);

                float grain = sin(i.objPos.z * 26.0 + i.objPos.y * 14.0) * 0.5 + 0.5;
                float grit = frac(sin(dot(floor(i.objPos * 12.0), float3(12.9898, 78.233, 37.719))) * 43758.5453);
                float shadeMod = 1.0
                    + isWoodTile * lerp(-0.11, 0.09, grain)
                    + isMasonry * lerp(-0.09, 0.07, grit);
                albedo = saturate(albedo * shadeMod);

                // Sunlit hybrid-casual lighting matching HybridCasualToy.shader
                float ndotl = saturate((dot(n, l) + 0.14) / 1.14);
                fixed3 hemi = lerp(_GroundBounce.rgb, _SkyBounce.rgb, n.y * 0.5 + 0.5) * _HemiStrength;
                fixed3 direct = _LightColor0.rgb * (ndotl * _KeyStrength);

                // Cheap ground contact darken near y=0 so landed rubble sits solidly on sand without shadows
                float gndAO = lerp(0.78, 1.0, smoothstep(0.0, 0.32, i.worldPos.y));

                // Specular highlight: matte on masonry, satin on wood/tile, bright on steel, dazzling sun-glint on glass
                float ndoth = saturate(dot(n, h));
                float specPow = lerp(lerp(24.0, 38.0, isMetal), 56.0, isGlass);
                float specAmp = 0.06 * isMasonry + 0.14 * isWoodTile + 0.55 * isMetal + 1.85 * isGlass;
                float spec = pow(ndoth, specPow) * specAmp;

                // Crisp icy fresnel rim on tumbling glass shards + subtle sky reflection on steel
                float fres = pow(1.0 - saturate(abs(dot(n, v))), 2.2);
                fixed3 glintRim = fixed3(0.84, 0.97, 1.0) * fres * (0.65 * isGlass + 0.18 * isMetal);
                fixed3 glassBoost = fixed3(1.0, 0.99, 0.95) * pow(ndoth, 18.0) * 0.45 * isGlass;

                fixed3 col = albedo * (hemi + direct) * gndAO + _LightColor0.rgb * spec + glintRim + glassBoost;

                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }

    FallBack "Diffuse"
}
