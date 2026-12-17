Shader "CityBlast/HybridCasualToy"
{
    Properties
    {
        _Color ("Base Tint", Color) = (1, 1, 1, 1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _SkyBounce ("Hemisphere Sky Tint", Color) = (1.0, 0.97, 0.91, 1)
        _GroundBounce ("Hemisphere Ground Bounce", Color) = (0.76, 0.64, 0.50, 1)
        _HemiStrength ("Hemisphere Strength", Range(0, 1)) = 0.62
        _KeyStrength ("Direct Key Scale", Range(0, 1.5)) = 0.58
        _SpecStrength ("Satin Sheen Strength", Range(0, 0.3)) = 0.08
        _ShadowTint ("Shadow Bounce Tint (Legacy)", Color) = (0.60, 0.47, 0.36, 1)
        _ShadowStrength ("Warm AO Strength", Range(0, 1.5)) = 1.15
        _RimColor ("Fresnel Rim Color (Legacy)", Color) = (1, 0.98, 0.92, 1)
        _RimPower ("Rim Power (Legacy)", Range(1, 8)) = 3.6
        _RimStrength ("Rim Strength (Legacy)", Range(0, 0.5)) = 0.0
        _GradStrength ("Vertical AO Strength", Range(0, 0.4)) = 0.05
        _GradHeight ("Vertical AO Height", Float) = 18.0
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
            #pragma target 3.0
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
            fixed4 _SkyBounce;
            fixed4 _GroundBounce;
            half _HemiStrength;
            half _KeyStrength;
            half _SpecStrength;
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
                float3 localQ : TEXCOORD5;
                float3 localH : TEXCOORD6;
                float3 localN : TEXCOORD7;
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

                // World-scale block dimensions (m) for web v1Mat bevel & warm contact AO
                float3 sc = max(float3(
                    length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20)),
                    length(float3(unity_ObjectToWorld._m01, unity_ObjectToWorld._m11, unity_ObjectToWorld._m21)),
                    length(float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22))
                ), float3(1e-4, 1e-4, 1e-4));
                o.localQ = v.vertex.xyz * sc;
                o.localH = 0.5 * sc;
                o.localN = v.normal;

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

                // Mask out huge flat ground planes (Lawn 1600m, SandPad/SidewalkBase thin slabs) so only structural blocks get bevel & contact AO
                float3 q = i.localQ;
                float3 H = i.localH;
                float maxH = max(H.x, max(H.y, H.z));
                float isGroundPlane = step(5.0, max(H.x, H.z)) * step(H.y, 0.12);
                float blockMask = (1.0 - step(40.0, maxH)) * (1.0 - isGroundPlane);

                // Web v1Mat architectural bevel shading + warm-brown contact AO (index.html v1Mat + look.js K3)
                float3 an = abs(i.localN);
                float side = 1.0 - step(0.5, an.y);
                float yt = max(0.0, H.y - q.y);
                float yb = max(0.0, H.y + q.y);
                float isCol = step(1.8 * max(H.x, H.z), H.y);

                float topBevel = (side < 0.5)
                    ? step(0.0, q.y)
                    : (1.0 - isCol) * (1.0 - smoothstep(0.0, min(0.20, H.y * 0.9), yt));
                float under = (side < 0.5) ? step(q.y, 0.0) : 0.0;
                float foot = side * (1.0 - smoothstep(0.0, min(0.34, H.y * 1.1), yb));
                float head = side * isCol * (1.0 - smoothstep(0.0, 0.36, yt));
                float gnd = 1.0 - smoothstep(0.0, 1.0, i.worldPos.y);

                albedo = min(albedo * (1.0 + 0.14 * topBevel * blockMask), fixed3(1.0, 1.0, 1.0));
                float ao = clamp(_ShadowStrength * (0.42 * under + 0.26 * foot + 0.24 * head + 0.34 * gnd), 0.0, 0.65) * blockMask;
                albedo *= lerp(fixed3(1.0, 1.0, 1.0), _ShadowTint.rgb, ao);

                // Subtle world-space micro-chamfer edge separation on box members (faded by fwidth to avoid distant aliasing)
                float isBoxFace = step(0.92, max(an.x, max(an.y, an.z)));
                float3 d = max(0.0, H - abs(q));
                float dEdge = (d.x + d.y + d.z) - min(d.x, min(d.y, d.z)) - max(d.x, max(d.y, d.z));
                float3 fw = fwidth(q);
                float mpp = max(fw.x, max(fw.y, fw.z));
                float edgeFade = 1.0 - smoothstep(0.03, 0.11, mpp);
                float edgeCrease = (1.0 - smoothstep(0.004, 0.055, dEdge)) * edgeFade * blockMask * isBoxFace;
                albedo *= (1.0 - 0.09 * edgeCrease);

                // Web clean Lambert directional lighting + warm hemisphere ambient (no toon band, no plastic blue bounce)
                float ndotl = saturate(dot(n, l));
                float shadow = SHADOW_ATTENUATION(i);
                fixed3 hemi = lerp(_GroundBounce.rgb, _SkyBounce.rgb, n.y * 0.5 + 0.5) * _HemiStrength;
                fixed3 direct = _LightColor0.rgb * (ndotl * shadow * _KeyStrength);
                fixed3 lightTerm = hemi + direct;

                // Subtle vertical height lift (grounded at pad, lightly open skyward)
                float hFac = saturate(i.worldPos.y / max(1.0, _GradHeight));
                float grad = lerp(1.0 - _GradStrength, 1.0 + _GradStrength * 0.35, hFac);

                // Subtle matte-satin key sheen (look.js K3), zero plastic Fresnel rim
                float3 halfVec = normalize(l + v);
                float satin = pow(saturate(dot(n, halfVec)), 56.0) * _SpecStrength * shadow * saturate(ndotl * 2.0) * blockMask;
                fixed3 col = albedo * lightTerm * grad + _LightColor0.rgb * satin;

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
