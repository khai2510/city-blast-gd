Shader "CityBlast/KeepXrayOutline"
{
    Properties
    {
        _FillColor ("Occluded Ghost Fill", Color) = (0.40, 0.84, 1.0, 0.22)
        _OutlineColor ("Occluded Light-Blue Outline", Color) = (0.58, 0.91, 1.0, 0.88)
        _OutlineWidth ("Outline Width Per Dist", Range(0.001, 0.015)) = 0.0038
        _MinY ("Min World Y", Float) = 0.12
    }

    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent+30" "IgnoreProjector"="True" }
        LOD 150

        // Pass 0: Stamp exact 2D screen silhouette of the protected building into stencil bit 6 (invisible, no depth write).
        // Prevents Pass 2 outline from ever bleeding inside visible or occluded interior faces/seams.
        Pass
        {
            Name "KEEP_STENCIL_MASK"
            ColorMask 0
            Cull Back
            ZWrite Off
            ZTest Always

            Stencil
            {
                Ref 64
                ReadMask 64
                WriteMask 64
                Comp Always
                Pass Replace
            }

            CGPROGRAM
            #pragma vertex vertMask
            #pragma fragment fragMask
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            v2f vertMask(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 fragMask(v2f i) : SV_Target
            {
                return fixed4(0, 0, 0, 0);
            }
            ENDCG
        }

        // Pass 1: Subtle translucent light-blue ghost tint strictly where occluded behind another building (deduped via stencil bit 7).
        Pass
        {
            Name "KEEP_XRAY_FILL"
            Cull Back
            ZWrite Off
            ZTest Greater
            Blend SrcAlpha OneMinusSrcAlpha
            Fog { Mode Off }

            Stencil
            {
                Ref 128
                ReadMask 128
                WriteMask 128
                Comp NotEqual
                Pass Replace
            }

            CGPROGRAM
            #pragma vertex vertFill
            #pragma fragment fragFill
            #include "UnityCG.cginc"

            fixed4 _FillColor;
            fixed4 _OutlineColor;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float worldY : TEXCOORD0;
            };

            v2f vertFill(appdata v)
            {
                v2f o;
                float3 wPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.worldY = wPos.y;
                o.pos = UnityWorldToClipPos(wPos);
                return o;
            }

            fixed4 fragFill(v2f i) : SV_Target
            {
                // Close the bottom silhouette edge cleanly strictly behind occluders (never bleeds on unoccluded ground)
                float baseEdge = 1.0 - smoothstep(0.28, 0.40, i.worldY);
                return lerp(_FillColor, _OutlineColor, baseEdge);
            }
            ENDCG
        }

        // Pass 2: Crisp light-blue silhouette outline strictly outside Pass 0 mask AND strictly behind occluding towers.
        Pass
        {
            Name "KEEP_XRAY_OUTLINE"
            Cull Off
            ZWrite Off
            ZTest Greater
            Blend SrcAlpha OneMinusSrcAlpha
            Fog { Mode Off }

            Stencil
            {
                Ref 64
                ReadMask 64
                WriteMask 0
                Comp NotEqual
            }

            CGPROGRAM
            #pragma vertex vertOut
            #pragma fragment fragOut
            #include "UnityCG.cginc"

            fixed4 _OutlineColor;
            half _OutlineWidth;
            half _MinY;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            v2f vertOut(appdata v)
            {
                v2f o;
                float3 wPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                float3 wDir = normalize(UnityObjectToWorldDir(v.normal));
                float3 toCamVec = _WorldSpaceCameraPos - wPos;
                float camDist = length(toCamVec);
                float3 toCam = toCamVec / max(0.001, camDist);
                // Keep outline extrusion tangential/behind camera plane so it never pokes in front of an adjacent occluder
                float3 expDir = wDir - toCam * max(0.0, dot(wDir, toCam));
                float expLen = length(expDir);
                if (expLen > 0.001) expDir /= expLen;
                else expDir = wDir;
                float extrude = clamp(camDist * _OutlineWidth, 0.09, 0.44);
                wPos += expDir * extrude;
                wPos.y = max(wPos.y, _MinY);
                o.pos = UnityWorldToClipPos(wPos);
                return o;
            }

            fixed4 fragOut(v2f i) : SV_Target
            {
                return _OutlineColor;
            }
            ENDCG
        }
    }
}
