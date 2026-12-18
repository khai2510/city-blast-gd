Shader "CityBlast/BlastShockwave"
{
    Properties
    {
        _MainTex ("Shockwave Ring (R=Rim, G=Wake, A=Mask)", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue"="Transparent+15" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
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
                half alpha = tex.a * i.color.a;
                if (alpha < 0.004) discard;

                // Bright incandescent leading rim + softer warm-tinted wake behind it
                fixed3 col = lerp(i.color.rgb * 0.90, lerp(i.color.rgb, fixed3(1.0, 0.99, 0.92), 0.72), tex.r);
                fixed3 fogged = col;
                UNITY_APPLY_FOG(i.fogCoord, fogged);
                col = lerp(col, fogged, 0.45);

                return fixed4(col, alpha);
            }
            ENDCG
        }
    }
}
