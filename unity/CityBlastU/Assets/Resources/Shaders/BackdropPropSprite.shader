Shader "CityBlast/BackdropPropSprite"
{
    Properties
    {
        _MainTex ("Prop Atlas (RGBA)", 2D) = "white" {}
        _Tint ("Warm Light Tint", Color) = (1.0, 0.98, 0.94, 1)
        _Cutoff ("Alpha Cutoff", Range(0.05, 0.8)) = 0.35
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
            float4 _CityLotOrigin;
            float _CityFenceR;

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
                UNITY_FOG_COORDS(1)
                float3 worldPos : TEXCOORD2;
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
                o.worldPos = worldP;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv);
                clip(c.a - _Cutoff);
                c.rgb *= i.col.rgb;
                // U-308 (LEAD-5): Keep foreground AND neighborhood trees lush green and crisp (no misty wash);
                // only the furthest horizon tree belt softens lightly (sat >= 0.88, mist <= 0.08)
                float2 lotOrigin = _CityLotOrigin.xy;
                float2 relXZ = i.worldPos.xz - lotOrigin;
                float2 camAway = lotOrigin - _WorldSpaceCameraPos.xz;
                float camLen = max(0.001, length(camAway));
                float depthPastCenter = dot(relXZ, camAway / camLen);
                float fenceR = _CityFenceR > 1.0 ? _CityFenceR : 28.0;
                float farPropK = smoothstep(fenceR + 55.0, fenceR + 115.0, depthPastCenter);

                float pLum = dot(c.rgb, fixed3(0.299, 0.587, 0.114));
                float propSat = lerp(1.05, 0.88, farPropK);
                c.rgb = saturate(lerp(fixed3(pLum, pLum, pLum), c.rgb, propSat));
                float mistK = farPropK * 0.08;
                c.rgb = lerp(c.rgb, fixed3(0.76, 0.89, 0.99), mistK);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
    Fallback Off
}
