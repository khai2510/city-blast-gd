Shader "CityBlast/StylizedBlastSphere"
{
    Properties
    {
        _CoreColor ("Hot Core Color", Color) = (1.0, 0.99, 0.90, 1)
        _MidColor ("Mid Yellow Color", Color) = (1.0, 0.88, 0.25, 1)
        _OuterColor ("Golden Orange Color", Color) = (1.0, 0.50, 0.10, 1)
        _RimEdgeColor ("Fiery Red-Orange Contour", Color) = (0.88, 0.24, 0.08, 1)
        _SmokeLit ("Warm Creamy Smoke Lit", Color) = (0.99, 0.97, 0.92, 1)
        _SmokeShade ("Warm Dusty Taupe Shadow", Color) = (0.76, 0.71, 0.64, 1)
        _IsSmoke ("Is Cartoon Smoke (0=Fire, 1=Smoke)", Range(0, 1)) = 0
        _WobbleAmp ("Plump Pillow Lobe Amp", Range(0, 0.25)) = 0.045
        _WobbleFreq ("Plump Pillow Freq", Float) = 1.4
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry+10" }
        LOD 150
        Cull Back
        ZWrite On

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            fixed4 _CoreColor;
            fixed4 _MidColor;
            fixed4 _OuterColor;
            fixed4 _RimEdgeColor;
            fixed4 _SmokeLit;
            fixed4 _SmokeShade;
            half _IsSmoke;
            half _WobbleAmp;
            half _WobbleFreq;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                fixed4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 objPos : TEXCOORD2;
                fixed4 color : COLOR;
                UNITY_FOG_COORDS(3)
            };

            v2f vert(appdata v)
            {
                v2f o;
                // Gentle low-frequency plump pillow contour ONLY (ZERO jagged origami/crumpled noise!)
                float3 p = v.vertex.xyz * _WobbleFreq;
                float lump = sin(p.x + _Time.y * 2.0) * cos(p.y - _Time.y * 1.4) * sin(p.z + 0.7);
                float3 displaced = v.vertex.xyz + v.normal * (lump * _WobbleAmp);

                o.pos = UnityObjectToClipPos(float4(displaced, 1.0));
                // Pure silky-smooth sphere normal so cel-shaded bands are razor-clean cartoon arcs!
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                o.worldPos = mul(unity_ObjectToWorld, float4(displaced, 1.0)).xyz;
                o.objPos = displaced;
                o.color = v.color;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 n = normalize(i.worldNormal);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);
                float3 l = normalize(float3(0.45, 0.85, 0.35));

                float ndotv = saturate(dot(n, v));
                float ndotl = dot(n, l) * 0.5 + 0.5;

                // Silky-smooth radial + Fresnel 3-band cartoon cel-shading (ZERO camo speckles!)
                float heat = saturate(ndotv * 0.78 + ndotl * 0.22) * lerp(0.38, 1.18, i.color.a);

                fixed3 fireCol = _RimEdgeColor.rgb;
                if (heat > 0.74) fireCol = _CoreColor.rgb;
                else if (heat > 0.46) fireCol = _MidColor.rgb;
                else if (heat > 0.20) fireCol = _OuterColor.rgb;

                // Plump 2-tone cel-shaded cartoon smoke puff (creamy ivory lit cap + clean warm-taupe underside!)
                float smokeStep = smoothstep(0.44, 0.49, ndotl);
                fixed3 smokeCol = lerp(_SmokeShade.rgb, _SmokeLit.rgb, smokeStep) * i.color.rgb;

                fixed3 col = lerp(fireCol, smokeCol, _IsSmoke);
                UNITY_APPLY_FOG(i.fogCoord, col);
                return fixed4(col, 1.0);
            }
            ENDCG
        }
    }

    FallBack "Diffuse"
}
