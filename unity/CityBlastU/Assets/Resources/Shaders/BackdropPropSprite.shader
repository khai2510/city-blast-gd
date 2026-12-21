Shader "CityBlast/BackdropPropSprite"
{
    Properties
    {
        _MainTex ("Prop Atlas (RGBA)", 2D) = "white" {}
        _Tint ("Warm Light Tint", Color) = (1.0, 0.98, 0.94, 1)
        _Cutoff ("Alpha Cutoff", Range(0.05, 0.8)) = 0.35
        _DepthHazeColor ("Depth Haze Color", Color) = (0.40, 0.77, 1.00, 1)
        _DepthHazeParams ("Depth Haze (Start, End, MaxAmt, Desat)", Vector) = (42.0, 125.0, 0.56, 0.30)
    }

    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" "IgnoreProjector"="True" }
        LOD 150

        Pass
        {
            Cull Off
            ZWrite On
            ZTest LEqual

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed4 _Tint;
            half _Cutoff;
            fixed4 _DepthHazeColor;
            float4 _DepthHazeParams;

            struct appdata
            {
                float4 vertex : POSITION;     // Ground anchor point in local space
                float2 uv : TEXCOORD0;        // Atlas UV
                float4 uv2 : TEXCOORD1;       // xy = billboard corner offset (width, height), z = pull-toward-cam factor, w = unused
                fixed4 color : COLOR;         // Per-prop subtle brightness/warmth variation
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 col : COLOR;
                float camDist : TEXCOORD2;
                UNITY_FOG_COORDS(1)
            };

            v2f vert(appdata v)
            {
                v2f o;
                float3 anchorW = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1.0)).xyz;
                // Camera-aligned upright billboard so props always face camera cleanly with zero ground clipping
                float3 camRight = UNITY_MATRIX_V[0].xyz;
                float3 camUp = UNITY_MATRIX_V[1].xyz;
                float3 toCam = normalize(_WorldSpaceCameraPos - anchorW);
                float3 pulled = anchorW + toCam * v.uv2.z;
                // Blend upright world-Y with camera-up slightly so angled top-down pitch keeps silhouettes grounded
                float3 upAxis = normalize(lerp(float3(0, 1, 0), camUp, 0.35));
                float3 worldP = pulled + camRight * v.uv2.x + upAxis * v.uv2.y;

                o.pos = UnityWorldToClipPos(worldP);
                o.uv = v.uv;
                o.col = v.color * _Tint;
                o.camDist = length(_WorldSpaceCameraPos - anchorW);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv);
                clip(c.a - _Cutoff);
                c.rgb *= i.col.rgb;
                // U-117a: Soften & haze distant backdrop trees/fences behind the lot so hero buildings separate cleanly
                float distT = smoothstep(_DepthHazeParams.x, _DepthHazeParams.y, i.camDist);
                float luma = dot(c.rgb, fixed3(0.299, 0.587, 0.114));
                c.rgb = lerp(c.rgb, fixed3(luma, luma, luma), _DepthHazeParams.w * distT);
                c.rgb = lerp(c.rgb, _DepthHazeColor.rgb, _DepthHazeParams.z * distT);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    Fallback Off
}
