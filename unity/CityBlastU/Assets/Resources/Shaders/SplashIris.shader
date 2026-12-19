Shader "CityBlast/SplashIris"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _CenterColor ("Center Coral", Color) = (1.00, 0.35, 0.20, 1.0)
        _MidColor ("Mid Coral", Color) = (0.92, 0.22, 0.12, 1.0)
        _EdgeColor ("Edge Coral", Color) = (0.77, 0.13, 0.08, 1.0)
        _RimColor ("Iris Rim", Color) = (1.00, 0.49, 0.27, 1.0)
        _Iris ("CenterX, CenterY, Radius, Feather (px)", Vector) = (196.5, 426.0, -18.0, 18.0)
        _RectSize ("Rect Size W, H (px)", Vector) = (393.0, 852.0, 0.0, 0.0)
        _Sheen ("Progress, Width, Intensity, RimStrength", Vector) = (-1.0, 0.22, 0.0, 0.0)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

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
            };

            sampler2D _MainTex;
            fixed4 _Color;
            fixed4 _CenterColor;
            fixed4 _MidColor;
            fixed4 _EdgeColor;
            fixed4 _RimColor;
            float4 _Iris;
            float4 _RectSize;
            float4 _Sheen;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float2 sz = max(_RectSize.xy, float2(1.0, 1.0));
                float2 posPx = i.uv * sz;

                // Warm coral-orange radial gradient matching HitMaker Direction A
                float2 gradCenter = float2(sz.x * 0.5, sz.y * 0.53);
                float gradRad = max(1.0, length(sz * 0.62));
                float g = saturate(distance(posPx, gradCenter) / gradRad);
                fixed3 rgb = lerp(_CenterColor.rgb, _MidColor.rgb, smoothstep(0.0, 0.56, g));
                rgb = lerp(rgb, _EdgeColor.rgb, smoothstep(0.42, 1.0, g));

                // Subtle diagonal light sheen during Brand Hold
                float diag = i.uv.x * 0.72 + i.uv.y * 0.52;
                float shW = max(0.04, _Sheen.y);
                float sh = exp(-pow((diag - _Sheen.x) / shW, 2.0)) * _Sheen.z;
                rgb += fixed3(1.0, 0.93, 0.80) * sh;

                // Soft circular Iris Reveal with luminous coral rim ring
                float d = distance(posPx, _Iris.xy);
                float feather = max(2.0, _Iris.w);
                float mask = smoothstep(_Iris.z, _Iris.z + feather, d);
                float rimBand = smoothstep(_Iris.z, _Iris.z + 10.0, d)
                              * (1.0 - smoothstep(_Iris.z + 18.0, _Iris.z + 72.0, d))
                              * _Sheen.w;
                rgb = lerp(rgb, _RimColor.rgb, rimBand * 0.78);

                fixed4 col = fixed4(rgb * i.color.rgb, i.color.a * mask);
                return col;
            }
            ENDCG
        }
    }
    Fallback Off
}
