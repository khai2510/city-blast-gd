// U-313: smooth anti-aliased outline + drop shadow for uGUI Text / Image (used by CartoonOutline in UIKit.cs).
// One expanded quad per glyph. The fragment takes the MAX of the glyph's own coverage over the edge of a capsule
// (disc of radius `thickness`, swept down by `shadowDrop`), so soft edges stay soft instead of adding up to opaque steps.
//   COLOR      outline quad: outline colour; face quad: text / image colour
//   TEXCOORD0  xy = uv, z = shadowDrop / thickness
//   TEXCOORD1  the glyph's uv rect: minU, minV, maxU, maxV (taps outside it read 0, never a neighbour in the atlas)
//   TEXCOORD2  xy = uv step for +thickness along local x, zw = same along local y (handles rotated / flipped atlas glyphs);
//              all zero = face quad, drawn exactly like UI/Default
Shader "CityBlast/CartoonOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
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
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                fixed4 color : COLOR;
                float4 uv0 : TEXCOORD0;
                float4 uv1 : TEXCOORD1;
                float4 uv2 : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                fixed4 color : COLOR;
                float3 uv : TEXCOORD0;
                float4 rect : TEXCOORD1;
                float4 jac : TEXCOORD2;
                float4 mask : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            float _UIMaskSoftnessX;
            float _UIMaskSoftnessY;
            int _UIVertexColorAlwaysGammaSpace;

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv0.xyz;
                o.rect = v.uv1;
                o.jac = v.uv2;

                float2 pixelSize = o.pos.w;
                pixelSize /= abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));
                float4 cr = clamp(_ClipRect, -2e10, 2e10);
                o.mask = float4(v.vertex.xy * 2 - cr.xy - cr.zw, 0.25 / (0.25 * float2(_UIMaskSoftnessX, _UIMaskSoftnessY) + abs(pixelSize)));

                if (_UIVertexColorAlwaysGammaSpace)
                {
                    if (!IsGammaSpace()) v.color.rgb = UIGammaToLinear(v.color.rgb);
                }
                o.color = v.color * _Color;
                return o;
            }

            #define CO_TEX(uv, lod) tex2Dlod(_MainTex, float4(uv, 0, lod)).a

            // CORE-BEGIN (plain enough to compile as GLSL too: the web comparison of U-313 runs this exact text)
            // Coverage at uv as if the glyph's rect were surrounded by empty texels: clamped bilinear read x half-texel ramp.
            half CoTap(float2 uv, float4 rect, float4 inner, float2 texSize, float lod)
            {
                float2 d = clamp(min(uv - rect.xy, rect.zw - uv) * texSize + 0.5, 0.0, 1.0);
                return CO_TEX(clamp(uv, inner.xy, inner.zw), lod) * (d.x * d.y);
            }

            #define CO_T(q)        m = max(m, CoTap(q, rect, inner, texSize, lod));
            // 4 taps: (+-c, s) on the upper arc of the capsule, (+-c, -s) on its lower arc, which sits `drop` lower
            #define CO_P4(c, s)    CO_T(uv - jx * (c) - jy * (s)) CO_T(uv + jx * (c) - jy * (s)) CO_T(lo - jx * (c) + jy * (s)) CO_T(lo + jx * (c) + jy * (s))

            half CoCapsule(float2 uv, float4 rect, float4 jac, float dropRatio, float4 texel, float lod)
            {
                float2 texSize = texel.zw;
                float2 mid = (rect.xy + rect.zw) * 0.5;
                float4 inner = float4(min(rect.xy + texel.xy * 0.5, mid), max(rect.zw - texel.xy * 0.5, mid));
                float2 jx = jac.xy;
                float2 jy = jac.zw;
                float2 lo = uv + jy * dropRatio;
                float radius = length(jx * texSize);   // outline radius in texels (about device pixels for text)
                half m = 0.0;

                // 24 taps: enough for outlines up to ~5 px. Most pixels of any size finish here.
                CO_T(uv) CO_T(lo)
                CO_T(uv - jy) CO_T(lo + jy)
                CO_P4(1.0000, 0.0000)  CO_P4(0.9511, 0.3090)  CO_P4(0.8090, 0.5878)  CO_P4(0.5878, 0.8090)
                CO_P4(0.3090, 0.9511)

                // Thick outlines only, and only pixels not already solid (rim, corners): closer taps, no lumps.
                if (radius > 5.0 && m < 0.99)
                {
                    // middle and straight sides of the capsule
                    CO_T((uv + lo) * 0.5) CO_T((uv + lo) * 0.5 - jx) CO_T((uv + lo) * 0.5 + jx)
                    CO_P4(0.4619, 0.1913)  CO_P4(0.1913, 0.4619)
                    CO_P4(0.9877, 0.1564)  CO_P4(0.8910, 0.4540)  CO_P4(0.7071, 0.7071)  CO_P4(0.4540, 0.8910)
                    CO_P4(0.1564, 0.9877)
                    if (radius > 12.0 && m < 0.99)
                    {
                        CO_T(uv + jy * (dropRatio * 0.25) - jx) CO_T(uv + jy * (dropRatio * 0.25) + jx) CO_T(uv + jy * (dropRatio * 0.75) - jx) CO_T(uv + jy * (dropRatio * 0.75) + jx)
                        CO_P4(0.9969, 0.0785)  CO_P4(0.9724, 0.2334)  CO_P4(0.9239, 0.3827)  CO_P4(0.8526, 0.5225)
                        CO_P4(0.7604, 0.6494)  CO_P4(0.6494, 0.7604)  CO_P4(0.5225, 0.8526)  CO_P4(0.3827, 0.9239)
                        CO_P4(0.2334, 0.9724)  CO_P4(0.0785, 0.9969)
                    }
                }
                return m;
            }
            // CORE-END

            fixed4 frag(v2f i) : SV_Target
            {
                half4 face = tex2D(_MainTex, i.uv.xy) + _TextureSampleAdd;
                float2 fw = max(abs(ddx(i.uv.xy)), abs(ddy(i.uv.xy))) * _MainTex_TexelSize.zw;
                float lod = max(0.0, log2(max(max(fw.x, fw.y), 1e-4)));

                half4 col = i.color;
                UNITY_BRANCH
                if (dot(abs(i.jac), float4(1, 1, 1, 1)) > 1e-7)
                    col.a *= CoCapsule(i.uv.xy, i.rect, i.jac, i.uv.z, _MainTex_TexelSize, lod);
                else
                    col *= face;

                #ifdef UNITY_UI_CLIP_RECT
                half2 clipM = saturate((_ClipRect.zw - _ClipRect.xy - abs(i.mask.xy)) * i.mask.zw);
                col.a *= clipM.x * clipM.y;
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(col.a - 0.001);
                #endif

                col.rgb *= col.a;
                return col;
            }
            ENDCG
        }
    }
    Fallback "UI/Default"
}
