Shader "CityBlast/BlastFireball"
{
    Properties
    {
        _MainTex ("Flipbook (R=Heat, A=Mask)", 2D) = "white" {}
        _CoreCol ("Incandescent Core", Color) = (1.0, 0.99, 0.88, 1.0)
        _GoldCol ("Solar Gold", Color) = (1.0, 0.83, 0.22, 1.0)
        _OrangeCol ("Molten Orange", Color) = (1.0, 0.40, 0.10, 1.0)
        _CharCol ("Ember Char Edge", Color) = (0.48, 0.11, 0.06, 1.0)
    }

    SubShader
    {
        Tags { "Queue"="Transparent+20" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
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
            fixed4 _CoreCol;
            fixed4 _GoldCol;
            fixed4 _OrangeCol;
            fixed4 _CharCol;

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
                UNITY_FOG_COORDS(1)
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 tex = tex2D(_MainTex, i.uv);
                half alpha = saturate(tex.a * smoothstep(0.0, 0.28, i.color.a));
                // Blackbody heat driven by texture core intensity (R) x particle lifetime heat (color.a)
                half heat = saturate(tex.r * (0.28 + i.color.a * 1.08));

                fixed3 col = lerp(_CharCol.rgb, _OrangeCol.rgb, smoothstep(0.06, 0.34, heat));
                col = lerp(col, _GoldCol.rgb, smoothstep(0.32, 0.64, heat));
                col = lerp(col, _CoreCol.rgb, smoothstep(0.62, 0.88, heat));

                // Allow subtle tinting (e.g. fuel tank crimson-orange) while preserving incandescent core
                fixed3 tint = lerp(i.color.rgb, fixed3(1.0, 1.0, 1.0), smoothstep(0.68, 0.92, heat));
                col *= tint;

                // Keep fire bright through light distance fog
                fixed3 fogged = col;
                UNITY_APPLY_FOG(i.fogCoord, fogged);
                col = lerp(col, fogged, 0.35);

                return fixed4(col, alpha);
            }
            ENDCG
        }
    }
}
