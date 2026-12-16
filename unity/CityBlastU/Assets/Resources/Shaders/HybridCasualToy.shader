Shader "CityBlast/HybridCasualToy"
{
    Properties
    {
        _Color ("Base Tint", Color) = (1, 1, 1, 1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _ShadowTint ("Shadow Bounce Tint", Color) = (0.48, 0.64, 0.88, 1)
        _ShadowStrength ("Shadow Strength", Range(0, 1)) = 0.42
        _RimColor ("Fresnel Rim Color", Color) = (1, 0.98, 0.92, 1)
        _RimPower ("Rim Power", Range(1, 8)) = 3.6
        _RimStrength ("Rim Strength", Range(0, 0.5)) = 0.14
        _GradStrength ("Vertical AO Strength", Range(0, 0.4)) = 0.14
        _GradHeight ("Vertical AO Height", Float) = 16.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200

        Pass
        {
            Name "FORWARD"
            Tags { "LightMode"="ForwardBase" }

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fwdbase
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "AutoLight.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _ShadowTint;
            half _ShadowStrength;
            fixed4 _RimColor;
            half _RimPower;
            half _RimStrength;
            half _GradStrength;
            half _GradHeight;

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
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 worldPos : TEXCOORD2;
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
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                TRANSFER_SHADOW(o);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                fixed4 instCol = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                fixed4 tex = tex2D(_MainTex, i.uv);
                fixed3 albedo = tex.rgb * instCol.rgb;

                float3 n = normalize(i.worldNormal);
                float3 l = normalize(_WorldSpaceLightPos0.xyz);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);

                // Clean matte-plastic directional lighting with crisp cast shadows & warm/cool diorama contrast
                float ndotl = dot(n, l);
                float shadow = SHADOW_ATTENUATION(i);
                float diffuse = smoothstep(-0.10, 0.38, ndotl);
                float lit = diffuse * lerp(0.32, 1.0, shadow);

                // Top-face subtle daylight boost so horizontal roofs/slabs read cleanly
                float topLift = saturate(n.y) * 0.14 * lerp(0.45, 1.0, shadow);

                // Cool sky-blue shadow bounce vs warm sunlit key light
                fixed3 shadeCol = lerp(_ShadowTint.rgb, fixed3(1, 1, 1), 1.0 - _ShadowStrength);
                fixed3 lightTerm = lerp(shadeCol, _LightColor0.rgb * 1.08 + topLift, lit);

                // Subtle vertical height gradient (slightly grounded at y=0, brighter upward)
                float hFac = saturate(i.worldPos.y / max(1.0, _GradHeight));
                float grad = lerp(1.0 - _GradStrength, 1.0 + _GradStrength * 0.35, hFac);

                // Crisp matte Fresnel rim highlight on sunlit edges
                float rim = pow(1.0 - saturate(dot(n, v)), _RimPower) * (0.45 + 0.55 * lit);
                fixed3 col = albedo * lightTerm * grad + _RimColor.rgb * (rim * _RimStrength);

                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, 1.0);
            }
            ENDCG
        }

        // Shadow caster pass so buildings cast crisp soft shadows on the demolition pad & roads
        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }

    FallBack "Diffuse"
}
