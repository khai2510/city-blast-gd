Shader "CityBlast/BlastSmoke"
{
    Properties
    {
        _MainTex ("Volumetric Puff (RG=Normal, B=Core, A=Alpha)", 2D) = "white" {}
        _SunLift ("Sunlit Cap Lift", Range(1.0, 1.4)) = 1.16
        _ShadeFloor ("Underside Shadow Floor", Range(0.3, 0.9)) = 0.62
    }

    SubShader
    {
        Tags { "Queue"="Transparent+5" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        Lighting Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            half _SunLift;
            half _ShadeFloor;

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
                float3 sunView : TEXCOORD1;
                UNITY_FOG_COORDS(2)
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;

                // Project scene directional sun into view space so puffs stay top-lit on every camera orbit
                float3 sunW = _WorldSpaceLightPos0.xyz;
                if (dot(sunW, sunW) < 0.001) sunW = float3(0.45, 0.82, 0.35);
                float3 sunV = mul((float3x3)UNITY_MATRIX_V, normalize(sunW));
                o.sunView = normalize(float3(sunV.x * 0.55, max(0.42, sunV.y * 0.85 + 0.25), max(0.35, abs(sunV.z) * 0.45 + 0.40)));

                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv);
                half alpha = tex.a * i.color.a;
                if (alpha < 0.004) discard;

                // Reconstruct billboard puff normal from R, G
                half2 nxy = tex.rg * 2.0 - 1.0;
                half nz = sqrt(saturate(1.0 - dot(nxy, nxy)));
                half3 n = half3(nxy, nz);

                // Soft half-Lambert volume lighting: warm sunlit crown + warm-taupe shadowed belly
                half ndl = saturate(dot(n, i.sunView) * 0.55 + 0.45);
                half shade = lerp(_ShadeFloor, _SunLift, smoothstep(0.18, 0.88, ndl));
                fixed3 warmLit = lerp(fixed3(0.95, 0.91, 0.90), fixed3(1.03, 1.01, 0.96), ndl);

                // Subtle rim brightening so overlapping smoke puffs stay cleanly separated
                half rim = saturate(1.0 - tex.b) * 0.08 * ndl;
                fixed3 col = i.color.rgb * warmLit * shade + rim;

                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, alpha);
            }
            ENDCG
        }
    }
}
