Shader "CityBlast/HybridCasualToy"
{
    Properties
    {
        _Color ("Base Tint", Color) = (1, 1, 1, 1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _SkyBounce ("Hemisphere Sky Tint", Color) = (1.0, 0.98, 0.93, 1)
        _GroundBounce ("Hemisphere Ground Bounce", Color) = (0.82, 0.72, 0.60, 1)
        _HemiStrength ("Hemisphere Strength", Range(0, 1)) = 0.65
        _KeyStrength ("Direct Key Scale", Range(0, 1.5)) = 0.61
        _SpecStrength ("Satin Sheen Strength", Range(0, 0.3)) = 0.10
        _ShadowTint ("Shadow Bounce Tint (Legacy)", Color) = (0.64, 0.52, 0.42, 1)
        _ShadowStrength ("Warm AO Strength", Range(0, 1.5)) = 1.05
        _RimColor ("Fresnel Rim Color (Legacy)", Color) = (0.38, 0.78, 1.0, 1)
        _RimPower ("Rim Power (Legacy)", Range(1, 8)) = 2.4
        _RimStrength ("Rim Strength (Legacy)", Range(0, 0.5)) = 0.34
        _GradStrength ("Vertical AO Strength", Range(0, 0.4)) = 0.05
        _GradHeight ("Vertical AO Height", Float) = 18.0
        _TexDesat ("Texture Desaturate Before Tint", Range(0, 1)) = 0.0
        _Crack ("Structural Crack Overlay", Range(0, 1)) = 0.0
        _StructTier ("Structural Durability Tier (0=Norm,1=Pier,2=Layer7,3=Hit7)", Range(0, 3)) = 0.0
        _BackdropMode ("Backdrop Mode (0=Hero, 1=Backdrop)", Range(0, 1)) = 0.0
        _UseVertColor ("Use Vertex Color (0=Off, 1=On)", Range(0, 1)) = 0.0
        _UseWorldUV ("Use Physical-Meter World/Cyl UV (0=Off, 1=Box/Cyl)", Range(0, 1)) = 0.0
        _ForceFlatSlab ("Force Flat-Slab Shading (0=Auto, 1=Flat)", Range(0, 1)) = 0.0
        _Dissolve ("Fragment Dissolve (0=Solid, 1=Gone)", Range(0, 1)) = 0.0
        _FragHalf ("Frag Mesh Real Half Extents (xyz, w=1 active)", Vector) = (0, 0, 0, 0)
        _HeroRim ("Hero Sun Rim (Strength, Power, ChromaBoost, 0)", Vector) = (0.30, 2.4, 0.58, 0.0)
        _FragFacade ("Frag Facade (Style, WinScale, LedgeScale, Accent)", Vector) = (0, 1.0, 1.0, 0.0)
        _FragWinCol ("Frag Window Glass Color", Color) = (0.22, 0.34, 0.44, 1)
        _FragLedgeCol ("Frag Ledge/Trim Color", Color) = (0.88, 0.90, 0.92, 1)
        _FragAccentCol ("Frag Accent Color", Color) = (0.28, 0.33, 0.41, 1)
        _FragFace ("Frag Exterior Face Bitmask", Float) = 5.0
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
            half _TexDesat;
            half _BackdropMode;
            half _UseVertColor;
            half _UseWorldUV;
            half _ForceFlatSlab;
            float4 _HeroRim;
            float4 _FragFacade;
            fixed4 _FragWinCol;
            fixed4 _FragLedgeCol;
            fixed4 _FragAccentCol;
            float4 _CityLotOrigin;
            float _CityFenceR;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(fixed4, _Color)
                UNITY_DEFINE_INSTANCED_PROP(half, _Crack)
                UNITY_DEFINE_INSTANCED_PROP(half, _StructTier)
                UNITY_DEFINE_INSTANCED_PROP(half, _FragFace)
                UNITY_DEFINE_INSTANCED_PROP(half, _Dissolve)
                UNITY_DEFINE_INSTANCED_PROP(float4, _FragHalf)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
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
                fixed4 vertCol : COLOR;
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

                // World-scale block dimensions (m) for bevel, barrel bands & warm contact AO
                float3 sc = max(float3(
                    length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20)),
                    length(float3(unity_ObjectToWorld._m01, unity_ObjectToWorld._m11, unity_ObjectToWorld._m21)),
                    length(float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22))
                ), float3(1e-4, 1e-4, 1e-4));
                o.localQ = v.vertex.xyz * sc;
                o.localH = 0.5 * sc;
                o.localN = v.normal;
                o.vertCol = v.color;

                TRANSFER_SHADOW(o);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);

                // U-317: Smooth screen-door dither dissolve (>= 0.4 s) for over-maxFrag blocks & evicted fragments (0 cost when _Dissolve == 0)
                half dissolve = UNITY_ACCESS_INSTANCED_PROP(Props, _Dissolve);
                if (dissolve > 0.001)
                {
                    float2 bp = floor(i.pos.xy);
                    float2 m2 = fmod(bp, 2.0);
                    float2 m4 = fmod(floor(bp * 0.5), 2.0);
                    float b0 = m2.x * 2.0 + m2.y * 3.0 - m2.x * m2.y * 4.0;
                    float b1 = m4.x * 2.0 + m4.y * 3.0 - m4.x * m4.y * 4.0;
                    float bayer = (b0 * 4.0 + b1) * 0.0625 + 0.03125;
                    clip(1.0 - dissolve - bayer);
                }

                float4 fHalf = UNITY_ACCESS_INSTANCED_PROP(Props, _FragHalf);
                float3 q = i.localQ;
                float3 H = (fHalf.w > 0.5) ? max(fHalf.xyz, float3(0.02, 0.02, 0.02)) : i.localH;

                fixed4 instCol = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                fixed4 tex;
                if (_UseWorldUV > 0.5)
                {
                    // U-317: Physical-meter 3.2 m box/cylindrical UV projection for UV-less kd shells (L08 brick towers, L21-L47 concrete/stone)
                    float3 anUv = abs(i.localN);
                    float isFlatUv = max(step(0.95, max(anUv.x, anUv.z)), step(0.70, anUv.y));
                    if (isFlatUv > 0.5)
                    {
                        float2 boxUv = (anUv.y > 0.5) ? (q.xz + H.xz) / 3.2
                                     : (anUv.x > anUv.z) ? (q.zy + H.zy) / 3.2
                                     : (q.xy + H.xy) / 3.2;
                        tex = tex2D(_MainTex, boxUv);
                    }
                    else
                    {
                        float cylR = max(0.25, max(H.x, H.z));
                        float tiles = max(1.0, floor(6.2831853 * cylR / 3.2 + 0.5));
                        float a1 = atan2(q.x, q.z);
                        float a2 = atan2(-q.x, -q.z);
                        float2 uv1 = float2((a1 / 6.2831853) * tiles, (q.y + H.y) / 3.2);
                        float2 uv2 = float2((a2 / 6.2831853) * tiles, (q.y + H.y) / 3.2);
                        float2 du1 = ddx(uv1), dv1 = ddy(uv1);
                        float2 du2 = ddx(uv2), dv2 = ddy(uv2);
                        float2 du = (dot(du1, du1) < dot(du2, du2)) ? du1 : du2;
                        float2 dv = (dot(dv1, dv1) < dot(dv2, dv2)) ? dv1 : dv2;
                        tex = tex2Dgrad(_MainTex, uv1, du, dv);
                    }
                }
                else
                {
                    tex = tex2D(_MainTex, i.uv);
                }

                float rawTexLum = dot(tex.rgb, fixed3(0.299, 0.587, 0.114));
                float normGrain = saturate((rawTexLum - 0.30) * 1.05 + 0.58);
                fixed3 texCol = lerp(tex.rgb, fixed3(normGrain, normGrain, normGrain), _TexDesat);
                #ifdef UNITY_COLORSPACE_GAMMA
                    fixed3 vRgb = i.vertCol.rgb;
                #else
                    fixed3 vRgb = GammaToLinearSpace(i.vertCol.rgb);
                #endif
                fixed3 albedo = texCol * instCol.rgb * lerp(fixed3(1.0, 1.0, 1.0), vRgb, _UseVertColor);
                // U-317: Subtle same-tone micro-spall grain on internal fracture cap faces (vertCol.a < 0.75)
                if (_UseVertColor > 0.5 && i.vertCol.a < 0.75)
                {
                    float sp = sin(q.x * 13.7 + q.y * 17.3 - q.z * 11.9) * cos(q.x * 7.1 - q.y * 9.7 + q.z * 15.3);
                    albedo *= (1.0 + sp * 0.035);
                }

                float3 n = normalize(i.worldNormal);
                float3 l = normalize(_WorldSpaceLightPos0.xyz);
                float3 v = normalize(_WorldSpaceCameraPos - i.worldPos);

                // Mask out huge flat ground planes (Lawn 1600m, SandPad/SidewalkBase thin slabs)
                // U-353: Fragments sliced from thin wide kd slabs (e.g. L10/L44 g7uRoofK slopes) set _ForceFlatSlab=1 on their fragment material
                // so broken pieces keep the exact intact shading without changing any intact mesh anywhere in the game.
                float maxH = max(H.x, max(H.y, H.z));
                float isGroundPlane = max(step(5.0, max(H.x, H.z)) * step(H.y, 0.12), step(0.5, _ForceFlatSlab));
                float blockMask = (1.0 - step(40.0, maxH)) * (1.0 - isGroundPlane);

                float3 an = abs(i.localN);
                float side = 1.0 - step(0.5, an.y);
                float isBoxFace = step(0.92, max(an.x, max(an.y, an.z)));

                // Identify Sim.cs special materials cleanly (verified 0 collisions across all 36 levels)
                // Also match Sim.cs:605 damaged MPB tint (Lerp(baseCol, (0.26, 0.21, 0.19), 0.36)) so damaged keep/barrel never reverts to plain concrete (U-75)
                #ifdef UNITY_COLORSPACE_GAMMA
                    fixed3 keepKey = fixed3(0.694, 0.830, 1.000);
                    fixed3 barrelKey = fixed3(1.000, 0.739, 0.724);
                    fixed3 dmgCharKey = fixed3(0.260, 0.210, 0.190);
                #else
                    fixed3 keepKey = GammaToLinearSpace(fixed3(0.694, 0.830, 1.000));
                    fixed3 barrelKey = GammaToLinearSpace(fixed3(1.000, 0.739, 0.724));
                    fixed3 dmgCharKey = GammaToLinearSpace(fixed3(0.260, 0.210, 0.190));
                #endif
                fixed3 keepDmgKey = lerp(keepKey, dmgCharKey, 0.36);
                fixed3 barrelDmgKey = lerp(barrelKey, dmgCharKey, 0.36);
                float isKeepIntact = step(dot(abs(instCol.rgb - keepKey), float3(1.0, 1.0, 1.0)), 0.045) * blockMask;
                float isKeepDmg = step(dot(abs(instCol.rgb - keepDmgKey), float3(1.0, 1.0, 1.0)), 0.045) * blockMask;
                float isBarrelIntact = step(dot(abs(instCol.rgb - barrelKey), float3(1.0, 1.0, 1.0)), 0.045) * blockMask;
                float isBarrelDmg = step(dot(abs(instCol.rgb - barrelDmgKey), float3(1.0, 1.0, 1.0)), 0.045) * blockMask;
                float isKeep = max(isKeepIntact, isKeepDmg);
                float isBarrel = max(isBarrelIntact, isBarrelDmg);
                float specialDmgDark = lerp(1.0, 0.78, max(isKeepDmg, isBarrelDmg));

                // U-297 + U-308 (LEAD-5): Keep target buildings (isHero) crisp & vivid; remove backdrop desaturation & fog wash so
                // neighborhood houses, trees & horizon read crisp with true colors (max <= 10% mist & >= 85% sat only on far back row)
                float2 lotOrigin = _CityLotOrigin.xy;
                float2 relXZ = i.worldPos.xz - lotOrigin;
                float2 camAway = lotOrigin - _WorldSpaceCameraPos.xz;
                float camLen = max(0.001, length(camAway));
                float depthPastCenter = dot(relXZ, camAway / camLen);
                float fenceR = _CityFenceR > 1.0 ? _CityFenceR : 28.0;
                float farRowK = smoothstep(fenceR + 48.0, fenceR + 108.0, depthPastCenter);

                float luma = dot(albedo, fixed3(0.299, 0.587, 0.114));
                float isHero = (1.0 - _BackdropMode) * blockMask;
                float isBackdropBlock = _BackdropMode * blockMask;
                float isLawn = isGroundPlane * step(200.0, maxH);
                // U-346: Keep full heroSatLift on greens, blues, yellows, stone, wood & warm orange (L05/L14 untouched);
                // selectively soften ONLY deep red/terracotta hues whose R channel would clip to neon #FF1F00.
                float rbPre = max(0.001, albedo.r - albedo.b);
                float gbPre = saturate((albedo.g - albedo.b) / rbPre);
                float redPre = smoothstep(0.14, 0.28, albedo.r - albedo.g)
                             * (1.0 - smoothstep(0.24, 0.38, gbPre))
                             * smoothstep(0.45, 0.68, albedo.r)
                             * (1.0 - max(isKeep, isBarrel));
                float heroSatLift = lerp(lerp(1.0 + 0.08 + _HeroRim.z * 0.45, 1.12, redPre), 1.12, isKeep);
                float satBoost = lerp(1.0, heroSatLift, isHero * (1.0 - isBarrel));
                albedo = saturate(lerp(fixed3(luma, luma, luma), albedo, satBoost));

                // --- Special readability pass 1: Explosive Red Fuel Barrel (tank) ---
                if (isBarrel > 0.5)
                {
                    float ny = q.y / max(0.05, H.y); // -1..+1 along barrel height
                    float rad = length(q.xz) / max(0.05, max(H.x, H.z));
                    fixed3 drumRed = fixed3(0.95, 0.19, 0.15);
                    fixed3 drumDark = fixed3(0.62, 0.09, 0.08);
                    fixed3 drumHi = fixed3(1.00, 0.46, 0.36);
                    fixed3 bandCream = fixed3(1.00, 0.91, 0.62);
                    fixed3 steelRim = fixed3(0.27, 0.32, 0.39);

                    if (side > 0.5)
                    {
                        // Vivid red steel barrel with bright cream-gold center band & twin corrugated ribs
                        fixed3 bc = drumRed;
                        float ribHi = (1.0 - smoothstep(0.015, 0.055, abs(ny - 0.54))) + (1.0 - smoothstep(0.015, 0.055, abs(ny + 0.50)));
                        float ribSh = (1.0 - smoothstep(0.015, 0.060, abs(ny - 0.48))) + (1.0 - smoothstep(0.015, 0.060, abs(ny + 0.56)));
                        bc = lerp(bc, drumHi, saturate(ribHi) * 0.48);
                        bc = lerp(bc, drumDark, saturate(ribSh) * 0.55);

                        float bandBorder = 1.0 - smoothstep(0.21, 0.25, abs(ny));
                        float bandCore = 1.0 - smoothstep(0.16, 0.19, abs(ny));
                        bc = lerp(bc, drumDark, bandBorder * 0.75);
                        bc = lerp(bc, bandCream, bandCore);

                        float chimeRim = smoothstep(0.84, 0.90, abs(ny));
                        bc = lerp(bc, steelRim, chimeRim * 0.85);
                        albedo = bc;
                    }
                    else
                    {
                        // Steel barrel lid with gunmetal outer chime lip & bright metallic bung cap
                        fixed3 capCol = lerp(fixed3(0.84, 0.15, 0.12), steelRim, smoothstep(0.76, 0.88, rad));
                        float bung = 1.0 - smoothstep(0.14, 0.20, length(q.xz / max(0.05, max(H.x, H.z)) - float2(0.32, 0.18)));
                        capCol = lerp(capCol, fixed3(0.82, 0.87, 0.93), bung * step(0.0, i.localN.y));
                        albedo = capCol;
                    }
                    albedo *= specialDmgDark;
                }

                // --- Special readability pass 2: Protected Blue Building (keep) ---
                float keepGlow = 0.0;
                if (isKeep > 0.5)
                {
                    float texLum = dot(tex.rgb, fixed3(0.299, 0.587, 0.114));
                    float minXZ = min(H.x, H.z);
                    float isKeepWin = step(minXZ, 0.055) * step(H.y, 0.72);
                    float isKeepSlab = step(H.y, 0.38) * step(0.80, minXZ);
                    float isKeepGable = step(minXZ, 0.055) * step(0.72, H.y);
                    float roofMask = saturate(max(max(isKeepSlab, isKeepGable), step(0.70, n.y) * (1.0 - isKeepWin)));

                    fixed3 keepWall = fixed3(0.66, 0.85, 1.00) * lerp(0.84, 1.08, texLum);
                    fixed3 keepRoof = fixed3(0.18, 0.41, 0.88) * lerp(0.78, 1.12, texLum);
                    fixed3 keepWinCol = fixed3(1.00, 0.86, 0.42);
                    albedo = saturate(lerp(lerp(keepWall, keepRoof, roofMask), keepWinCol, isKeepWin)) * specialDmgDark;
                    keepGlow = isKeepWin * 0.22;
                }

                // Architectural bevel shading + warm contact AO
                float yt = max(0.0, H.y - q.y);
                float yb = max(0.0, H.y + q.y);
                float isCol = step(1.8 * max(H.x, H.z), H.y);

                // U-356/U-353: Use surface normal sign (i.localN.y) instead of local position sign (q.y) so sloped/baked/sliced/batched roof meshes
                // keep identical top bevel & underside AO whether intact, falling, or merged into world-space static rubble.
                float topBevel = (side < 0.5)
                    ? step(0.0, i.localN.y)
                    : (1.0 - isCol) * (1.0 - smoothstep(0.0, min(0.20, H.y * 0.9), yt));
                float under = (side < 0.5) ? step(i.localN.y, 0.0) : 0.0;
                float foot = side * (1.0 - smoothstep(0.0, min(0.34, H.y * 1.1), yb));
                float head = side * isCol * (1.0 - smoothstep(0.0, 0.36, yt));
                float gnd = 1.0 - smoothstep(0.0, 1.0, i.worldPos.y);

                albedo = min(albedo * (1.0 + 0.12 * topBevel * blockMask), fixed3(1.0, 1.0, 1.0));
                fixed3 aoTint = lerp(_ShadowTint.rgb, fixed3(0.50, 0.64, 0.86), isKeep);
                float aoScale = lerp(_ShadowStrength, _ShadowStrength * 0.65, isKeep);
                float ao = clamp(aoScale * (0.40 * under + 0.24 * foot + 0.22 * head + 0.30 * gnd), 0.0, 0.60) * blockMask;
                albedo *= lerp(fixed3(1.0, 1.0, 1.0), aoTint, ao);

                // Crisp world-space micro-chamfer block separation (tuned for 393px phone readability, fwidth-faded so zero aliasing — U-73)
                float3 d = max(0.0, H - abs(q));
                float dMin1 = min(d.x, min(d.y, d.z));
                float dMax1 = max(d.x, max(d.y, d.z));
                float dEdge = (d.x + d.y + d.z) - dMin1 - dMax1;
                float3 fw = fwidth(q);
                float mpp = max(fw.x, max(fw.y, fw.z));
                float edgeFade = 1.0 - smoothstep(0.04, 0.16, mpp);
                float edgeCrease = (1.0 - smoothstep(0.005, 0.068, dEdge)) * edgeFade * blockMask * isBoxFace;
                float innerChamfer = smoothstep(0.018, 0.058, dEdge) * (1.0 - smoothstep(0.058, 0.14, dEdge)) * edgeFade * blockMask * isBoxFace;
                albedo = min(albedo * (1.0 + 0.085 * innerChamfer * saturate(n.y * 0.5 + 0.65)), fixed3(1.0, 1.0, 1.0));
                albedo *= lerp(fixed3(1.0, 1.0, 1.0), aoTint * 0.64, 0.27 * edgeCrease);

                // U-99a: Standardized 3-tier structural durability visual cues at 393 px (0 cost when _StructTier == 0, 100% instanced)
                // Tier 1 = Heavy multi-TNT masonry/concrete pier (pierTnt >= 3): grounded plinth, load-bearing capital & dressed corner quoins
                // Tier 2 = Multi-wave 2-layer shell (layer7): forged-iron reinforcement straps & corner rivets intact -> exposed warm inner core on crack
                // Tier 3 = Blast-resistant crush-only armor (hit7, armor >= 0.5): bolted slate-steel bunker plate cladding & metallic sheen
                half structTier = UNITY_ACCESS_INSTANCED_PROP(Props, _StructTier) * blockMask * (1.0 - isKeep) * (1.0 - isBarrel);
                float tierSpecMul = 1.0;
                float isL7Tier = step(1.5, structTier) * (1.0 - step(2.5, structTier));
                if (structTier > 0.5)
                {
                    float dHoriz = lerp(max(0.0, H.x - abs(q.x)), max(0.0, H.z - abs(q.z)), step(0.5, an.x));
                    if (structTier < 1.5)
                    {
                        // Tier 1: Heavy grounded stone plinth + load-bearing capital collar + dressed corner quoins (legible at 393 px, preserves level palette)
                        float plinthH = min(0.88, H.y * 0.42);
                        float inPlinth = side * (1.0 - smoothstep(plinthH - 0.06, plinthH + 0.02, yb));
                        float plinthLip = side * smoothstep(plinthH - 0.09, plinthH - 0.02, yb) * (1.0 - smoothstep(plinthH - 0.02, plinthH + 0.08, yb));
                        float capH = min(0.56, H.y * 0.28);
                        float inCap = side * (1.0 - smoothstep(capH - 0.05, capH + 0.02, yt));
                        float capGroove = side * smoothstep(capH - 0.02, capH + 0.05, yt) * (1.0 - smoothstep(capH + 0.05, capH + 0.18, yt));
                        float quoinRow = step(0.5, frac((yb + 0.05) * 0.80));
                        float quoinW = lerp(0.24, 0.44, quoinRow);
                        float inQuoin = isBoxFace * side * (1.0 - smoothstep(quoinW - 0.03, quoinW + 0.02, dHoriz)) * step(plinthH, yb) * step(capH, yt) * edgeFade;

                        albedo = lerp(albedo, albedo * fixed3(0.64, 0.63, 0.65), inPlinth);
                        albedo = min(albedo * (1.0 + 0.22 * plinthLip), fixed3(1.0, 1.0, 1.0));
                        albedo = min(albedo * (1.0 + 0.16 * inCap), fixed3(1.0, 1.0, 1.0));
                        albedo *= lerp(1.0, 0.68, capGroove);
                        albedo = lerp(albedo, min(albedo * lerp(0.78, 1.18, quoinRow), fixed3(1.0, 1.0, 1.0)), inQuoin * 0.86);
                        tierSpecMul = max(tierSpecMul, lerp(1.0, 1.35, saturate(inPlinth + inCap)));
                    }
                    else if (structTier < 2.5)
                    {
                        // Tier 2 (layer7): Dual forged-iron clamping bands + corner steel rivets so 2-wave toughness reads clearly at 393 px
                        float ny = q.y / max(0.05, H.y);
                        float bTop = 1.0 - smoothstep(0.090, 0.122, abs(ny - 0.44));
                        float bBot = 1.0 - smoothstep(0.090, 0.122, abs(ny + 0.44));
                        float bandMask = saturate(bTop + bBot) * side;
                        float eTop = 1.0 - smoothstep(0.122, 0.162, abs(ny - 0.44));
                        float eBot = 1.0 - smoothstep(0.122, 0.162, abs(ny + 0.44));
                        float bandEdge = saturate(eTop + eBot) * side * (1.0 - bandMask);
                        float rivetOff = min(0.26, max(H.x, H.z) * 0.36);
                        float dyBand = min(abs(ny - 0.44), abs(ny + 0.44)) * H.y;
                        float rivetDist = length(float2(dHoriz - rivetOff, dyBand));
                        float rivet = (1.0 - smoothstep(0.060, 0.095, rivetDist)) * bandMask * isBoxFace * edgeFade;

                        albedo *= lerp(1.0, 0.64, bandEdge);
                        albedo = lerp(albedo, fixed3(0.20, 0.24, 0.31), bandMask * 0.92);
                        albedo = lerp(albedo, fixed3(0.78, 0.83, 0.90), rivet * 0.92);
                        tierSpecMul = max(tierSpecMul, lerp(1.0, 2.4, bandMask));
                    }
                    else
                    {
                        // Tier 3 (hit7): Bolted slate-steel crush-only armor plating with recessed seams & 4 corner bolt studs per box face
                        float lumA = dot(albedo, fixed3(0.299, 0.587, 0.114));
                        fixed3 plateBase = lerp(albedo, fixed3(0.36, 0.43, 0.51) * lerp(0.80, 1.18, lumA), 0.64);
                        float seam = smoothstep(0.14, 0.18, dEdge) * (1.0 - smoothstep(0.18, 0.24, dEdge)) * edgeFade * isBoxFace;
                        float plateBevel = smoothstep(0.22, 0.26, dEdge) * (1.0 - smoothstep(0.26, 0.32, dEdge)) * edgeFade * isBoxFace;
                        float boltOff = clamp(min(H.x, min(H.y, H.z)) * 0.42, 0.12, 0.30);
                        float boltR = clamp(boltOff * 0.34, 0.045, 0.095);
                        float boltDist = length(float2(dEdge - boltOff, dMax1 - boltOff));
                        float boltRing = (1.0 - smoothstep(boltR, boltR * 1.45, boltDist)) * edgeFade * isBoxFace;
                        float boltHead = (1.0 - smoothstep(boltR * 0.45, boltR * 0.92, boltDist)) * edgeFade * isBoxFace;

                        plateBase *= lerp(1.0, 0.62, seam);
                        plateBase = min(plateBase * (1.0 + 0.12 * plateBevel), fixed3(1.0, 1.0, 1.0));
                        plateBase = lerp(plateBase, fixed3(0.14, 0.18, 0.23), boltRing * 0.82);
                        plateBase = lerp(plateBase, fixed3(0.76, 0.82, 0.88), boltHead * 0.90);
                        albedo = plateBase;
                        tierSpecMul = max(tierSpecMul, 1.9);
                    }
                }

                // U-43 / U-77g / U-99a: world-space structural fracture + chipped corner overlay (0 cost when _Crack == 0, 100% instanced)
                // Restrained hairline fractures on regular blocks (_Crack <= 0.58) vs bold structural splits + warm exposed inner core on layer7 piers
                half crackAmt = UNITY_ACCESS_INSTANCED_PROP(Props, _Crack) * blockMask;
                if (crackAmt > 0.01)
                {
                    float3 wp = i.worldPos;
                    float2 p2 = side > 0.5 ? float2(wp.x + wp.z * 0.73, wp.y) : wp.xz;
                    float jag1 = sin(p2.y * 5.2 + cos(p2.x * 3.7) * 1.4) * 0.22;
                    float c1 = abs(frac(p2.x * 0.52 + p2.y * 0.34 + jag1) - 0.5);
                    float jag2 = cos(p2.x * 6.4 - sin(p2.y * 4.5) * 1.3) * 0.18;
                    float c2 = abs(frac((p2.x * 0.44 - p2.y * 0.48 + jag2) * 1.25) - 0.5);
                    float jag3 = sin((p2.x + p2.y) * 9.5) * 0.10;
                    float c3 = abs(frac(p2.y * 0.85 - p2.x * 0.25 + jag3) - 0.5);
                    float dMin = min(min(c1, c2), c3 * 1.30);
                    float boldK = max(isL7Tier, smoothstep(0.56, 0.78, crackAmt));
                    float lineW = lerp(0.048, 0.068, boldK);
                    float lineCore = (1.0 - smoothstep(0.016, lineW, dMin)) * saturate(crackAmt * lerp(1.05, 1.32, boldK));
                    float chipRim = smoothstep(lineW * 0.76, lineW * 1.28, dMin) * (1.0 - smoothstep(lineW * 1.28, 0.155, dMin)) * crackAmt;
                    float soot = (1.0 - smoothstep(0.03, 0.24, dMin)) * lerp(0.24, 0.46, boldK) * crackAmt;
                    // Chipped masonry edge highlight near pier corners so damage reads clearly at 393 px behind foreground blocks (test-20261219-2125 §4 & U21 §8)
                    float cornerJ = 0.07 * sin(p2.y * 11.0 + p2.x * 7.5);
                    float edgeChip = (1.0 - smoothstep(0.02, 0.20 + cornerJ, dEdge)) * edgeFade * isBoxFace * crackAmt;
                    float edgeNotch = (1.0 - smoothstep(0.01, 0.08 + cornerJ * 0.5, dEdge)) * edgeFade * isBoxFace * crackAmt;
                    // U-289: Neutral-hue crevice shading around crack lines (no brown tinting of intact wall face)
                    albedo = lerp(albedo, albedo * 0.74, saturate(soot * 0.55 + edgeNotch * lerp(0.18, 0.34, boldK)));
                    albedo = min(albedo * (1.0 + lerp(0.22, 0.38, boldK) * chipRim + lerp(0.14, 0.24, boldK) * edgeChip * (1.0 - edgeNotch)), fixed3(1.0, 1.0, 1.0));
                    // U-99a Tier 2 (layer7): reveal warm exposed terracotta-amber inner masonry core inside chipped spall edges after Wave 1
                    float coreExpose = saturate(chipRim * 1.15 + edgeChip * (1.0 - edgeNotch) * 0.85) * isL7Tier;
                    albedo = lerp(albedo, fixed3(0.84, 0.52, 0.28), coreExpose * 0.65);
                    albedo = lerp(albedo, fixed3(0.09, 0.08, 0.07), saturate(lineCore * lerp(0.68, 0.94, boldK) + edgeNotch * lerp(0.22, 0.38, boldK)));
                }

                // U-180: Architectural concrete/stone fragment facades (1-2 exterior wall faces w/ windows & floor ledges on chunks >= 1.2 m; remaining broken faces ~20% darker rough concrete; 0 cost when _FragFacade.x == 0)
                float fragSpecMul = 1.0;
                if (_FragFacade.x > 0.5 && blockMask > 0.5 && isKeep < 0.5 && isBarrel < 0.5)
                {
                    float maxEdge = 2.0 * max(H.x, max(H.y, H.z));
                    float bigEnough = step(1.2, maxEdge);
                    float fMask = floor(UNITY_ACCESS_INSTANCED_PROP(Props, _FragFace) + 0.5);
                    float bPX = fmod(fMask, 2.0);
                    float bNX = fmod(floor(fMask * 0.5), 2.0);
                    float bPZ = fmod(floor(fMask * 0.25), 2.0);
                    float bNZ = fmod(floor(fMask * 0.125), 2.0);
                    float onExtFace = saturate(
                        step(0.5, i.localN.x) * bPX +
                        step(0.5, -i.localN.x) * bNX +
                        step(0.5, i.localN.z) * bPZ +
                        step(0.5, -i.localN.z) * bNZ
                    ) * side * isBoxFace * bigEnough;

                    // Rough broken concrete base (~20% darker + organic non-striped 3D aggregate mottling & edge spall)
                    float fg1 = sin(q.x * 5.7 + q.y * 8.3 - q.z * 4.1) * cos(q.x * 3.1 - q.y * 4.7 + q.z * 7.9);
                    float fg2 = sin(q.x * 14.3 - q.y * 9.7 + q.z * 11.9) * cos(q.y * 13.1 + q.z * 8.9 - q.x * 6.3);
                    float fMottle = (fg1 * 0.65 + fg2 * 0.35) * 0.11 * edgeFade;
                    float fPit = smoothstep(0.45, 0.85, abs(fg1 + fg2 * 0.6)) * 0.08 * edgeFade;
                    // U-289: Fracture face stays in the exact same tone as the parent shell (max ~6% darker <= 8% budget, zero grey/brown shift)
                    fixed3 roughBroken = albedo * 0.94 * (1.0 + fMottle * 0.42 - fPit * 0.35);

                    if (onExtFace > 0.5)
                    {
                        float onX = step(0.5, an.x);
                        float u = lerp(q.x, q.z, onX);
                        float vm = q.y;
                        float hu = lerp(H.x, H.z, onX);
                        float hv = H.y;
                        float edgeU = max(0.0, hu - abs(u));
                        float edgeV = max(0.0, hv - abs(vm));
                        float aa = max(0.016, mpp * 1.25);

                        // Subtle jagged concrete break lip around the outer perimeter of the wall chunk
                        float chipJ = sin(u * 6.1 + vm * 4.9) * 0.045 + cos(u * 11.4 - vm * 7.8) * 0.025;
                        float chipLip = (1.0 - smoothstep(0.045 + chipJ, 0.135 + chipJ, min(edgeU, edgeV))) * edgeFade;
                        float innerU = smoothstep(0.10, 0.22, edgeU);
                        float innerV = smoothstep(0.08, 0.18, edgeV);
                        float innerSafe = innerU * innerV;

                        fixed3 wallCol = albedo;
                        fixed3 ledgeCol = _FragLedgeCol.rgb;
                        fixed3 winBase = _FragWinCol.rgb;
                        fixed3 accCol = _FragAccentCol.rgb;
                        float fStyle = _FragFacade.x;
                        float glassMask = 0.0;

                        if (fStyle < 1.5)
                        {
                            // Style 1: Vertical Grid Window Tower (L28 P, L26 H, L27 X/A)
                            float fy = max(1.0, 2.05 * _FragFacade.z);
                            float fx = max(0.6, 1.18 * _FragFacade.y);
                            float py = frac((vm + hv) / fy + 0.18);
                            float px = frac((u + hu) / fx + 0.25);
                            float aaY = aa / fy;
                            float aaX = aa / fx;

                            // Raised bright precast floor ledge + drop shadow underneath
                            float ledgeBand = (1.0 - smoothstep(0.20 - aaY, 0.20 + aaY, py));
                            float ledgeHi = smoothstep(0.14 - aaY, 0.17 + aaY, py) * ledgeBand;
                            float ledgeSh = smoothstep(0.87 - aaY, 0.94 + aaY, py);

                            // Panoramic cab variant (_FragFacade.w > 1.5, L26 top cab)
                            float isCab = step(1.5, _FragFacade.w);
                            float wx0 = lerp(0.18, 0.07, isCab);
                            float wx1 = lerp(0.82, 0.93, isCab);
                            float wy0 = lerp(0.28, 0.23, isCab);
                            float wy1 = lerp(0.86, 0.89, isCab);

                            float inWinX = smoothstep(wx0 - aaX, wx0 + aaX, px) * (1.0 - smoothstep(wx1 - aaX, wx1 + aaX, px));
                            float inWinY = smoothstep(wy0 - aaY, wy0 + aaY, py) * (1.0 - smoothstep(wy1 - aaY, wy1 + aaY, py));
                            float winPane = inWinX * inWinY * innerSafe * edgeFade;

                            float inFrmX = smoothstep(wx0 - 0.055 - aaX, wx0 - 0.055 + aaX, px) * (1.0 - smoothstep(wx1 + 0.055 - aaX, wx1 + 0.055 + aaX, px));
                            float inFrmY = smoothstep(wy0 - 0.045 - aaY, wy0 - 0.045 + aaY, py) * (1.0 - smoothstep(wy1 + 0.045 - aaY, wy1 + 0.045 + aaY, py));
                            float winFrame = saturate(inFrmX * inFrmY * innerSafe * edgeFade - winPane);

                            // Reflective architectural window glass gradient + soft upper-sky reflection band (matches WindowGlass.shader)
                            float wU = saturate((px - wx0) / max(0.05, wx1 - wx0));
                            float wV = saturate((py - wy0) / max(0.05, wy1 - wy0));
                            float diag1 = smoothstep(0.56, 0.74, wU * 0.62 + wV * 0.72) * (1.0 - smoothstep(0.80, 0.96, wU * 0.62 + wV * 0.72));
                            fixed3 glassCol = lerp(winBase * 0.74, winBase * 1.18, wV);
                            glassCol = lerp(glassCol, fixed3(0.68, 0.86, 0.98), saturate(diag1 * 0.34 + wV * 0.14));

                            wallCol = lerp(wallCol, wallCol * 0.68, ledgeSh * edgeFade);
                            wallCol = lerp(wallCol, ledgeCol, ledgeBand * 0.88 * edgeFade);
                            wallCol = min(wallCol * (1.0 + 0.14 * ledgeHi * edgeFade), fixed3(1.0, 1.0, 1.0));
                            wallCol = lerp(wallCol, wallCol * 0.52, winFrame * 0.88);
                            wallCol = lerp(wallCol, glassCol, winPane);
                            glassMask = winPane;

                            // L28 industrial accent (_FragFacade.w in 0.5..1.5): gunmetal standpipe + safety-yellow handrail bar
                            if (_FragFacade.w > 0.5 && _FragFacade.w < 1.5)
                            {
                                float pipePos = -hu * 0.46;
                                float pipeBand = (1.0 - smoothstep(0.11, 0.15 + aa, abs(u - pipePos))) * innerU * edgeFade;
                                float pipeHi = (1.0 - smoothstep(0.02, 0.06 + aa, abs(u - (pipePos + 0.04)))) * pipeBand;
                                float railBar = smoothstep(0.20 - aaY, 0.21 + aaY, py) * (1.0 - smoothstep(0.265 - aaY, 0.28 + aaY, py)) * innerU * edgeFade;
                                wallCol = lerp(wallCol, fixed3(0.96, 0.72, 0.18), railBar * 0.90);
                                wallCol = lerp(wallCol, accCol, pipeBand * 0.92);
                                wallCol = min(wallCol * (1.0 + 0.22 * pipeHi), fixed3(1.0, 1.0, 1.0));
                                glassMask *= (1.0 - pipeBand);
                            }
                            else if (isCab > 0.5)
                            {
                                float collar = (1.0 - smoothstep(0.16 - aaY, 0.19 + aaY, py)) * edgeFade;
                                wallCol = lerp(wallCol, accCol, collar * 0.92);
                            }
                        }
                        else if (fStyle < 2.5)
                        {
                            // Style 2: 70s Continuous Horizontal Ribbon Windows (L29 O)
                            float fy = max(1.0, 1.90 * _FragFacade.z);
                            float fx = max(0.7, 1.28 * _FragFacade.y);
                            float py = frac((vm + hv) / fy + 0.22);
                            float px = frac((u + hu) / fx + 0.20);
                            float aaY = aa / fy;
                            float aaX = aa / fx;

                            float spandrel = (1.0 - smoothstep(0.43 - aaY, 0.43 + aaY, py));
                            float spanHi = smoothstep(0.36 - aaY, 0.40 + aaY, py) * spandrel;
                            float spanSh = smoothstep(0.91 - aaY, 0.96 + aaY, py);
                            float inRibbon = smoothstep(0.46 - aaY, 0.46 + aaY, py) * (1.0 - smoothstep(0.93 - aaY, 0.93 + aaY, py)) * innerSafe * edgeFade;
                            float mullion = (1.0 - smoothstep(0.055 - aaX, 0.055 + aaX, min(px, 1.0 - px))) * inRibbon;
                            float ribGlass = saturate(inRibbon - mullion);

                            float wV = saturate((py - 0.46) / 0.47);
                            float diag = smoothstep(0.50, 0.68, px * 0.50 + wV * 0.75) * (1.0 - smoothstep(0.74, 0.92, px * 0.50 + wV * 0.75));
                            fixed3 glassCol = lerp(winBase * 0.74, winBase * 1.20, wV);
                            glassCol = lerp(glassCol, fixed3(0.66, 0.86, 0.98), saturate(diag * 0.34 + wV * 0.14));

                            wallCol = lerp(wallCol, ledgeCol, spandrel * 0.90 * edgeFade);
                            wallCol = min(wallCol * (1.0 + 0.12 * spanHi * edgeFade), fixed3(1.0, 1.0, 1.0));
                            wallCol = lerp(wallCol, wallCol * 0.66, spanSh * edgeFade);
                            wallCol = lerp(wallCol, accCol * 0.75, mullion * 0.90);
                            wallCol = lerp(wallCol, glassCol, ribGlass);
                            glassMask = ribGlass;
                        }
                        else if (fStyle < 3.5)
                        {
                            // Style 3: Bolted Industrial Fuel Tank Shell (L28 T1/T2)
                            float fy = max(1.0, 1.85 * _FragFacade.z);
                            float fx = max(0.35, 0.52 * _FragFacade.y);
                            float py = frac((vm + hv) / fy + 0.35);
                            float px = frac((u + hu) / fx);
                            float aaY = aa / fy;

                            wallCol = lerp(wallCol, ledgeCol, 0.65);
                            float seamBand = (1.0 - smoothstep(0.11 - aaY, 0.13 + aaY, abs(py - 0.50))) * edgeFade;
                            float seamCore = (1.0 - smoothstep(0.032 - aaY, 0.045 + aaY, abs(py - 0.50))) * edgeFade;
                            float rivetD = length(float2((px - 0.5) * fx, (py - 0.50) * fy));
                            float rivet = (1.0 - smoothstep(0.045, 0.075 + aa, rivetD)) * seamBand;
                            wallCol = lerp(wallCol, accCol, seamBand * 0.78);
                            wallCol = lerp(wallCol, accCol * 0.48, seamCore * 0.85);
                            wallCol = lerp(wallCol, fixed3(0.86, 0.90, 0.95), rivet * 0.85);
                            if (_FragFacade.w > 0.5)
                            {
                                float stairBand = (1.0 - smoothstep(0.09, 0.13 + aa, abs(u - hu * 0.42))) * innerU * edgeFade;
                                float yelTick = (1.0 - smoothstep(0.05, 0.08 + aa, abs(u - (hu * 0.42 - 0.14)))) * seamBand * innerU;
                                wallCol = lerp(wallCol, accCol * 0.72, stairBand * 0.88);
                                wallCol = lerp(wallCol, fixed3(0.96, 0.72, 0.18), yelTick * 0.92);
                            }
                            glassMask = seamBand * 0.55;
                        }
                        else if (fStyle < 4.5)
                        {
                            // Style 4: Cantilevered Concrete Slit Crown (L27 g7uXcCrown)
                            float fx = max(0.55, 0.88 * _FragFacade.y);
                            float px = frac((u + hu) / fx + 0.25);
                            float aaX = aa / fx;
                            float topCornice = (1.0 - smoothstep(0.32, 0.42 + aa, max(0.0, hv - vm))) * edgeFade;
                            float botSoffit = (1.0 - smoothstep(0.24, 0.34 + aa, max(0.0, hv + vm))) * edgeFade;
                            float inSlit = smoothstep(0.26 - aaX, 0.26 + aaX, px) * (1.0 - smoothstep(0.74 - aaX, 0.74 + aaX, px))
                                * smoothstep(0.38, 0.48, edgeV) * innerU * edgeFade;
                            float wV = saturate((vm + hv) / max(0.5, 2.0 * hv));
                            fixed3 slitCol = lerp(winBase * 0.72, winBase * 1.22, wV);
                            slitCol = lerp(slitCol, fixed3(0.62, 0.80, 0.94), smoothstep(0.55, 0.82, px) * 0.38);

                            wallCol = lerp(wallCol, slitCol, inSlit);
                            wallCol = lerp(wallCol, ledgeCol, topCornice * 0.92);
                            wallCol = lerp(wallCol, accCol, botSoffit * 0.88);
                            glassMask = inSlit;
                        }
                        else if (fStyle < 5.5)
                        {
                            // Style 5: Gothic Limestone Lancet Windows & Cornice (L20 W1/W2)
                            float fy = max(1.2, 2.65 * _FragFacade.z);
                            float fx = max(0.75, 1.38 * _FragFacade.y);
                            float py = frac((vm + hv) / fy + 0.16);
                            float px = frac((u + hu) / fx + 0.25);
                            float aaY = aa / fy;
                            float aaX = aa / fx;

                            float cornice = (1.0 - smoothstep(0.16 - aaY, 0.16 + aaY, py)) * edgeFade;
                            float cornSh = smoothstep(0.88 - aaY, 0.95 + aaY, py) * edgeFade;
                            float inWinX = smoothstep(0.29 - aaX, 0.29 + aaX, px) * (1.0 - smoothstep(0.71 - aaX, 0.71 + aaX, px));
                            float inWinY = smoothstep(0.22 - aaY, 0.22 + aaY, py) * (1.0 - smoothstep(0.84 - aaY, 0.84 + aaY, py));
                            float lancet = inWinX * inWinY * innerSafe * edgeFade;
                            float surround = saturate(
                                smoothstep(0.22 - aaX, 0.22 + aaX, px) * (1.0 - smoothstep(0.78 - aaX, 0.78 + aaX, px)) *
                                smoothstep(0.18 - aaY, 0.18 + aaY, py) * (1.0 - smoothstep(0.88 - aaY, 0.88 + aaY, py)) * innerSafe * edgeFade - lancet);

                            float wV = saturate((py - 0.22) / 0.62);
                            float diag = smoothstep(0.52, 0.70, px * 0.55 + wV * 0.72) * (1.0 - smoothstep(0.76, 0.92, px * 0.55 + wV * 0.72));
                            fixed3 glassCol = lerp(winBase * 0.76, winBase * 1.20, wV);
                            glassCol = lerp(glassCol, fixed3(0.70, 0.88, 0.98), saturate(diag * 0.34 + wV * 0.14));
                            if (_FragFacade.w > 0.5)
                            {
                                // Belfry louver slats (g7uCsHead)
                                float slat = step(0.45, frac(py * 10.0));
                                glassCol = lerp(accCol * 0.65, accCol * 1.10, slat);
                            }

                            wallCol = lerp(wallCol, wallCol * 0.74, cornSh);
                            wallCol = lerp(wallCol, ledgeCol, cornice * 0.90);
                            wallCol = lerp(wallCol, wallCol * 0.72, surround * 0.82);
                            wallCol = lerp(wallCol, glassCol, lancet);
                            glassMask = lancet * step(_FragFacade.w, 0.5);
                        }
                        else if (fStyle < 6.5)
                        {
                            // Style 6: Precast Structural Concrete Slab / Pier Edge Trim
                            float fy = max(0.8, 1.80 * _FragFacade.z);
                            float py = frac((vm + hv) / fy + 0.12);
                            float aaY = aa / fy;
                            float trimBand = (1.0 - smoothstep(0.18 - aaY, 0.18 + aaY, py)) * edgeFade;
                            float groove = smoothstep(0.88 - aaY, 0.95 + aaY, py) * edgeFade;
                            wallCol = lerp(wallCol, ledgeCol, trimBand * 0.78);
                            wallCol = lerp(wallCol, wallCol * 0.74, groove);
                        }
                        else
                        {
                            // Style 7: Full-Height Curtain-Wall Glass w/ Narrow Cream Mullions & Moss-Slate Floor Spandrels (L40_T, U-237 UX 30/12)
                            float fy = max(1.4, 2.56 * _FragFacade.z);
                            float fx = max(0.7, 1.15 * _FragFacade.y);
                            float py = frac((vm + hv) / fy + 0.10);
                            float px = frac((u + hu) / fx + 0.50);
                            float aaY = aa / fy;
                            float aaX = aa / fx;

                            // Narrow vertical ivory-cream mullions & dark moss-slate floor spandrel w/ thin cream cornice trim
                            float inMullion = (1.0 - smoothstep(0.11 - aaX, 0.11 + aaX, min(px, 1.0 - px))) * edgeFade;
                            float inSpandrel = (1.0 - smoothstep(0.17 - aaY, 0.17 + aaY, py)) * edgeFade;
                            float creamTrim = smoothstep(0.16 - aaY, 0.17 + aaY, py) * (1.0 - smoothstep(0.24 - aaY, 0.25 + aaY, py)) * edgeFade;
                            float topShadow = smoothstep(0.93 - aaY, 0.98 + aaY, py) * edgeFade;
                            float inGlass = saturate((1.0 - inMullion) * (1.0 - inSpandrel) * (1.0 - creamTrim));

                            // Subtle recessed dark-slate frame border around each moss-teal pane; zero diagonal pale-blue glare streak
                            float innerX = smoothstep(0.135 - aaX, 0.135 + aaX, min(px, 1.0 - px));
                            float innerY = smoothstep(0.265 - aaY, 0.265 + aaY, py) * (1.0 - smoothstep(0.955 - aaY, 0.955 + aaY, py));
                            float paneCore = inGlass * innerX * innerY;
                            float paneFrame = saturate(inGlass - paneCore);

                            float wV = saturate((py - 0.26) / 0.70);
                            fixed3 glassCol = lerp(winBase * 0.80, winBase * 1.16, wV) + fixed3(0.05, 0.11, 0.11) * wV;

                            wallCol = lerp(accCol, glassCol, paneCore);
                            wallCol = lerp(wallCol, accCol * 0.72, paneFrame * 0.85);
                            wallCol = lerp(wallCol, wallCol * 0.72, topShadow * inGlass);
                            wallCol = lerp(wallCol, ledgeCol, saturate(inMullion * 0.94 + creamTrim * 0.92));
                            glassMask = paneCore;
                            chipLip *= 0.62;
                        }

                        albedo = lerp(wallCol, roughBroken, chipLip * 0.88);
                        fragSpecMul = lerp(0.85, 2.50, glassMask);
                    }
                    else
                    {
                        albedo = roughBroken;
                        fragSpecMul = 0.25;
                    }
                }

                // Sunlit hybrid-casual lighting: clean 3-tone value separation on blocks, balanced ground exposure
                float rawNdotL = dot(n, l);
                float wrapK = 0.15 * blockMask * side;
                float ndotl = saturate((rawNdotL + wrapK) / (1.0 + wrapK));
                float shadow = SHADOW_ATTENUATION(i);

                fixed3 groundCol = lerp(_GroundBounce.rgb, fixed3(0.72, 0.84, 0.98), isKeep);
                fixed3 hemi = lerp(groundCol, _SkyBounce.rgb, n.y * 0.5 + 0.5) * _HemiStrength;
                // Keep flat ground planes balanced while giving building sides lively sunlit clarity
                float keyGain = lerp(_KeyStrength * 0.92, _KeyStrength, blockMask);
                fixed3 direct = _LightColor0.rgb * (ndotl * shadow * keyGain);
                fixed3 lightTerm = hemi + direct;

                // Subtle vertical height lift (grounded at pad, open skyward)
                float hFac = saturate(i.worldPos.y / max(1.0, _GradHeight));
                float grad = lerp(1.0 - _GradStrength, 1.0 + _GradStrength * 0.40, hFac);

                // Crisp satin key sheen (stronger metallic gleam on red fuel barrel, layer7 iron bands & hit7 armor plates)
                float3 halfVec = normalize(l + v);
                float specPow = lerp(48.0, 28.0, isBarrel);
                float specAmp = _SpecStrength * lerp(tierSpecMul * fragSpecMul, 2.6, isBarrel);
                float satin = pow(saturate(dot(n, halfVec)), specPow) * specAmp * shadow * saturate(ndotl * 2.0) * blockMask;

                // Protected blue building crisp Fresnel shield rim (STYLE-GUIDE §5) + U-117a warm sunlit rim on hero buildings
                float fresnel = 1.0 - saturate(abs(dot(n, v)));
                float keepFresnel = pow(fresnel, max(1.0, _RimPower)) * _RimStrength * isKeep;
                float heroRimK = pow(fresnel, max(1.0, _HeroRim.y)) * _HeroRim.x * isHero * (1.0 - isKeep) * saturate(n.y * 0.45 + 0.65);
                fixed3 heroRimCol = fixed3(1.00, 0.95, 0.80) * heroRimK;

                fixed3 col = albedo * lightTerm * grad + _LightColor0.rgb * satin + _RimColor.rgb * keepFresnel + heroRimCol + albedo * keepGlow;

                // U-308 (LEAD-5): Keep hero buildings identical (separated by saturation, sun rim & shadow — never fog);
                // keep neighborhood houses & lawn crisp with true colors (far back row softens only <= 8% mist & >= 88% sat)
                if (isHero > 0.5)
                {
                    float cLum = dot(col, fixed3(0.299, 0.587, 0.114));
                    // U-346: Preserve exact 1.44 postSat on emerald/blue/yellow/stone/wood/warm-orange hero blocks;
                    // taper ONLY near-clipping deep red/terracotta hues so brick stays rich kiln terracotta instead of neon #FF1F00.
                    float rbPost = max(0.001, col.r - col.b);
                    float gbPost = saturate((col.g - col.b) / rbPost);
                    float redPost = smoothstep(0.16, 0.32, col.r - col.g)
                                  * (1.0 - smoothstep(0.24, 0.38, gbPost))
                                  * smoothstep(0.48, 0.74, col.r)
                                  * (1.0 - max(isKeep, isBarrel));
                    float postSat = lerp(lerp(1.44, 1.04, redPost), 1.16, max(isKeep, isBarrel));
                    col = saturate(lerp(fixed3(cLum, cLum, cLum), col, postSat));
                    float postCon = lerp(1.07, 1.02, isKeep);
                    col = saturate((col - 0.48) * postCon + 0.49);
                }
                else if (isBackdropBlock > 0.5)
                {
                    float bLum = dot(col, fixed3(0.299, 0.587, 0.114));
                    col = saturate(lerp(fixed3(bLum, bLum, bLum), col, lerp(1.0, 0.88, farRowK)));
                    float mistK = farRowK * 0.08;
                    fixed3 skyMist = fixed3(0.76, 0.89, 0.99);
                    col = lerp(col, skyMist, mistK);
                }
                else if (isLawn > 0.5)
                {
                    float lawnFarK = smoothstep(fenceR + 65.0, fenceR + 150.0, depthPastCenter);
                    float gLum = dot(col, fixed3(0.299, 0.587, 0.114));
                    float lawnSat = lerp(1.07, 0.90, lawnFarK);
                    col = saturate(lerp(fixed3(gLum, gLum, gLum), col, lawnSat));
                    float lawnMist = lawnFarK * 0.08;
                    col = lerp(col, fixed3(0.76, 0.89, 0.99), lawnMist);
                }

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
