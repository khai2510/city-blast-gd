// Pooled hybrid-casual realistic 3D VFX for CityBlast (Built-in Render Pipeline, U-34):
//   - 4-frame procedural flipbook fireball + incandescent ignition flash + dynamic blast point light
//   - Crisp camera-facing & ground pressure shockwave rings (BlastShockwave shader, no additive grass tint)
//   - Sunlit volumetric billowy smoke & dust (2x2 multi-lobe normal atlas + BlastSmoke shader), tinted per material
//   - Pooled 3D visual-only ballistic debris (wood splinters, brick/stone/concrete chunks, glass shards) in 1 GPU instanced draw
//     with 1 ground bounce and full Time.deltaTime sync (hit-stop, TIMBER slow-mo, 3x fast-forward)
//   - Mass-scaled ground impact dust plumes + dust wave + subtle camera thud when large U-31 assemblies hit the pad
//   - Full Reduce Motion compliance (PORT-NOTES §3: 0 light/shake, -50% particles, no ambient motes)
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep ResetStatics behaviour
    public class Fx : MonoBehaviour
    {
        public static Fx I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { I = null; }

        public bool reduceMotion;

        enum MatClass { Concrete, Timber, Brick, Stone, Glass, Steel, Rc, Tank }

        struct MatProfile
        {
            public Color smoke, dust, debrisCol;
            public Vector3 debrisSize;
            public float rest, drag, spin;
        }

        static readonly MatProfile[] Profiles =
        {
            // Concrete
            new MatProfile { smoke = new Color32(0xDC, 0xD9, 0xD2, 255), dust = new Color32(0xC7, 0xC2, 0xB9, 255), debrisCol = new Color32(0xB8, 0xB3, 0xAA, 255), debrisSize = new Vector3(0.30f, 0.16f, 0.28f), rest = 0.10f, drag = 0.10f, spin = 5.5f },
            // Timber (long bouncy splinters + warm honey sawdust)
            new MatProfile { smoke = new Color32(0xF5, 0xDF, 0xB2, 255), dust = new Color32(0xEA, 0xCA, 0x94, 255), debrisCol = new Color32(0xC9, 0x86, 0x42, 255), debrisSize = new Vector3(0.74f, 0.10f, 0.13f), rest = 0.44f, drag = 0.65f, spin = 13.5f },
            // Brick (chunky terracotta debris + vivid clay dust distinct from wood & sand)
            new MatProfile { smoke = new Color32(0xEC, 0x92, 0x72, 255), dust = new Color32(0xDF, 0x78, 0x56, 255), debrisCol = new Color32(0xCE, 0x52, 0x34, 255), debrisSize = new Vector3(0.34f, 0.20f, 0.23f), rest = 0.15f, drag = 0.10f, spin = 8.8f },
            // Stone (limestone chunks + warm cream dust)
            new MatProfile { smoke = new Color32(0xF1, 0xDD, 0xB0, 255), dust = new Color32(0xE2, 0xCA, 0xA0, 255), debrisCol = new Color32(0xC9, 0xBA, 0x9D, 255), debrisSize = new Vector3(0.32f, 0.24f, 0.26f), rest = 0.12f, drag = 0.10f, spin = 7.0f },
            // Glass (flat sparkling icy shards)
            new MatProfile { smoke = new Color32(0xE6, 0xF5, 0xFB, 255), dust = new Color32(0xC2, 0xEA, 0xF8, 255), debrisCol = new Color32(0xA6, 0xE8, 0xFF, 255), debrisSize = new Vector3(0.42f, 0.40f, 0.05f), rest = 0.30f, drag = 0.28f, spin = 15.0f },
            // Steel (dark metallic shrapnel + sparks)
            new MatProfile { smoke = new Color32(0xBA, 0xC3, 0xCE, 255), dust = new Color32(0x96, 0xA2, 0xB0, 255), debrisCol = new Color32(0x70, 0x80, 0x94, 255), debrisSize = new Vector3(0.26f, 0.08f, 0.18f), rest = 0.34f, drag = 0.05f, spin = 10.0f },
            // Reinforced concrete
            new MatProfile { smoke = new Color32(0xCF, 0xCB, 0xC4, 255), dust = new Color32(0xB6, 0xB0, 0xA7, 255), debrisCol = new Color32(0x9F, 0x9A, 0x92, 255), debrisSize = new Vector3(0.34f, 0.22f, 0.32f), rest = 0.10f, drag = 0.08f, spin = 4.5f },
            // Fuel tank (oil soot + hot crimson fragments)
            new MatProfile { smoke = new Color32(0x52, 0x4F, 0x58, 255), dust = new Color32(0x8C, 0x72, 0x5A, 255), debrisCol = new Color32(0xCC, 0x34, 0x28, 255), debrisSize = new Vector3(0.30f, 0.10f, 0.22f), rest = 0.30f, drag = 0.10f, spin = 10.0f }
        };

        struct DebrisItem
        {
            public bool active;
            public Vector3 pos, vel, scale, axis;
            public float angle, spin, t, life, rest, drag, gy;
            public int bounces;
            public Vector4 color;
        }

        const int MaxDebris = 180;
        readonly DebrisItem[] debris = new DebrisItem[MaxDebris];
        readonly Matrix4x4[] debrisMatrices = new Matrix4x4[MaxDebris];
        readonly Vector4[] debrisColors = new Vector4[MaxDebris];
        int debrisCursor;
        Mesh debrisMesh;
        Material debrisMat;
        MaterialPropertyBlock debrisMpb;

        ParticleSystem core, fire, ring, groundRing, smoke, dust, sparks, glints, scorch, motes;
        Texture2D softTex, fireFlipTex, puffAtlasTex, ringTex, glintTex, scorchTex;
        Light blastLight;
        float lightIntensity;
        int scorchN;

        Sim simRef;
        CameraRig rigRef;
        float landT, landThudT = -9f;
        int landN;
        readonly List<Vector2> landPts = new List<Vector2>(24);
        readonly int[] matCounts = new int[8];

        static readonly Color DustA = new Color32(0xEC, 0xD5, 0xAF, 255);
        static readonly Color DustB = new Color32(0xCC, 0xA6, 0x7E, 255);
        static readonly Color FireHot = new Color32(0xFF, 0xFA, 0xE2, 255);
        static readonly Color FireGold = new Color32(0xFF, 0xD0, 0x36, 255);
        static readonly Color FireOrange = new Color32(0xFD, 0x6C, 0x22, 255);
        static readonly Color TankTint = new Color32(0xFF, 0x78, 0x48, 255);
        static readonly Color SmokeWarm = new Color32(0xFA, 0xF0, 0xDC, 255);
        static readonly Color SmokeChar = new Color32(0x4B, 0x48, 0x52, 255);
        static readonly Color ShockGold = new Color32(0xFF, 0xE9, 0xB8, 255);
        static readonly Color DustRingCol = new Color32(0xEF, 0xDF, 0xBF, 255);
        static readonly Color SteelSpark = new Color32(0xD4, 0xF4, 0xFF, 255);

        void Awake()
        {
            I = this;

            softTex = MakeSoftTex(64);
            fireFlipTex = MakeFireFlipbook(256);
            puffAtlasTex = MakeVolumetricPuffAtlas(256);
            ringTex = MakeShockwaveTex(128);
            glintTex = MakeGlintTex(64);
            scorchTex = MakeScorchTex(128);

            var fireMat = MakeCustomMat("CityBlast/BlastFireball", "BlastFireball", fireFlipTex, additiveFallback: false);
            var smokeMat = MakeCustomMat("CityBlast/BlastSmoke", "BlastSmoke", puffAtlasTex, additiveFallback: false);
            var ringMat = MakeCustomMat("CityBlast/BlastShockwave", "BlastShockwave", ringTex, additiveFallback: false);
            var addSoftMat = ParticleMat(softTex, additive: true);
            addSoftMat.renderQueue = 3025;
            var addGlintMat = ParticleMat(glintTex, additive: true);
            addGlintMat.renderQueue = 3026;
            var scorchMat = ParticleMat(scorchTex, additive: false);
            scorchMat.renderQueue = 2995;

            core = Sys("core", addSoftMat, 0.18f, ParticleSystemRenderMode.Billboard, 32, shrinkToZero: true, expandRing: false, gravity: 0f);
            fire = Sys("fire", fireMat, 0.40f, ParticleSystemRenderMode.Billboard, 96, shrinkToZero: false, expandRing: false, gravity: -0.28f, spin: true, tilesX: 2, tilesY: 2, animateFlipbook: true);
            ring = Sys("ring", ringMat, 0.36f, ParticleSystemRenderMode.Billboard, 30, shrinkToZero: false, expandRing: true, gravity: 0f);
            groundRing = Sys("groundRing", ringMat, 0.44f, ParticleSystemRenderMode.HorizontalBillboard, 36, shrinkToZero: false, expandRing: true, gravity: 0f);
            sparks = Sys("sparks", addSoftMat, 0.48f, ParticleSystemRenderMode.Stretch, 220, shrinkToZero: true, expandRing: false, gravity: 1.55f);
            glints = Sys("glints", addGlintMat, 0.18f, ParticleSystemRenderMode.Billboard, 48, shrinkToZero: true, expandRing: false, gravity: 0f, spin: true);

            smoke = Sys("smoke", smokeMat, 1.00f, ParticleSystemRenderMode.Billboard, 160, shrinkToZero: false, expandRing: false, gravity: -0.16f, spin: true, tilesX: 2, tilesY: 2, animateFlipbook: false);
            dust = Sys("dust", smokeMat, 1.80f, ParticleSystemRenderMode.Billboard, 240, shrinkToZero: false, expandRing: false, gravity: -0.04f, spin: true, tilesX: 2, tilesY: 2, animateFlipbook: false);
            scorch = Sys("scorch", scorchMat, 9999f, ParticleSystemRenderMode.HorizontalBillboard, 28, shrinkToZero: false, expandRing: false, gravity: 0f);
            scorch.GetComponent<ParticleSystemRenderer>().sortingFudge = 50;

            motes = BuildAmbientMotes();
            InitDebrisPool();

            var lg = new GameObject("fx blastLight");
            lg.transform.SetParent(transform);
            blastLight = lg.AddComponent<Light>();
            blastLight.type = LightType.Point;
            blastLight.color = new Color32(0xFF, 0xA4, 0x42, 255);
            blastLight.range = 28f;
            blastLight.intensity = 0f;
            blastLight.shadows = LightShadows.None;
            blastLight.enabled = false;
        }

        void InitDebrisPool()
        {
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            debrisMesh = tmp.GetComponent<MeshFilter>().sharedMesh;
            DestroyImmediate(tmp);
            var sh = FindShader("CityBlast/HybridCasualToy", "HybridCasualToy");
            if (sh == null) sh = Shader.Find("Standard");
            debrisMat = new Material(sh) { mainTexture = Texture2D.whiteTexture, color = Color.white, enableInstancing = true };
            debrisMpb = new MaterialPropertyBlock();
        }

        void Update()
        {
            if (lightIntensity > 0.01f && blastLight != null)
            {
                lightIntensity *= Mathf.Pow(0.0005f, Time.unscaledDeltaTime);
                blastLight.intensity = lightIntensity;
                if (lightIntensity <= 0.05f) { lightIntensity = 0f; blastLight.intensity = 0f; blastLight.enabled = false; }
            }

            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            for (int i = 0; i < MaxDebris; i++)
            {
                if (!debris[i].active) continue;
                ref var d = ref debris[i];
                d.t += dt;
                if (d.t >= d.life) { d.active = false; continue; }

                d.vel.y -= 18f * dt;
                if (d.drag > 0f)
                {
                    float damp = Mathf.Max(0f, 1f - d.drag * dt);
                    d.vel.x *= damp;
                    d.vel.z *= damp;
                }
                d.pos += d.vel * dt;
                d.angle += d.spin * dt;

                if (d.pos.y <= d.gy)
                {
                    d.pos.y = d.gy;
                    if (d.bounces == 0)
                    {
                        d.bounces = 1;
                        d.vel.y = Mathf.Abs(d.vel.y) * d.rest;
                        d.vel.x *= 0.72f;
                        d.vel.z *= 0.72f;
                        d.spin *= 0.62f;
                        if (d.vel.y < 0.45f) d.vel.y = 0f;
                    }
                    else
                    {
                        d.vel.y = 0f;
                        float fr = Mathf.Max(0f, 1f - 9f * dt);
                        d.vel.x *= fr;
                        d.vel.z *= fr;
                        d.spin *= fr;
                    }
                }
            }
        }

        void LateUpdate()
        {
            if (debrisMesh == null || debrisMat == null) return;
            int count = 0;
            for (int i = 0; i < MaxDebris; i++)
            {
                if (!debris[i].active) continue;
                ref var d = ref debris[i];
                float u = d.t / d.life;
                float s = u < 0.72f ? 1f : Mathf.SmoothStep(1f, 0f, (u - 0.72f) / 0.28f);
                if (s <= 0.01f) continue;
                debrisMatrices[count] = Matrix4x4.TRS(d.pos, Quaternion.AngleAxis(d.angle * Mathf.Rad2Deg, d.axis), d.scale * s);
                debrisColors[count] = d.color;
                count++;
            }
            if (count > 0)
            {
                debrisMpb.SetVectorArray("_Color", debrisColors);
                Graphics.DrawMeshInstanced(debrisMesh, 0, debrisMat, debrisMatrices, count, debrisMpb, ShadowCastingMode.Off, false);
            }
        }

        // ------------------------------------------------------------------ procedural textures
        static Texture2D MakeSoftTex(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float a = Mathf.Clamp01(1f - r);
                    px[y * n + x] = new Color(1f, 1f, 1f, a * a);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        // 2x2 flipbook (4 frames) for BlastFireball shader: R = blackbody heat, A = silhouette mask
        static Texture2D MakeFireFlipbook(int size)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[size * size];
            int half = size / 2;
            for (int frame = 0; frame < 4; frame++)
            {
                int ox = (frame % 2) * half;
                int oy = (1 - frame / 2) * half;   // Unity flipbook reads top-left -> bottom-right
                for (int y = 0; y < half; y++)
                {
                    for (int x = 0; x < half; x++)
                    {
                        float u = (x + 0.5f) / half * 2f - 1f;
                        float v = (y + 0.5f) / half * 2f - 1f;
                        float r = Mathf.Sqrt(u * u + v * v);
                        float ang = Mathf.Atan2(v, u);
                        float heat = 0f, alpha = 0f;

                        if (frame == 0)
                        {
                            // Sharp explosive ignition starburst
                            float spikes = 0.72f + 0.22f * Mathf.Abs(Mathf.Sin(ang * 4.5f + 0.4f)) + 0.10f * Mathf.Cos(ang * 9f);
                            float d = r / Mathf.Max(0.2f, spikes);
                            alpha = Mathf.Clamp01((1f - d) / 0.26f);
                            heat = Mathf.Clamp01(1.18f - d * 0.92f);
                        }
                        else if (frame == 1)
                        {
                            // Plump incandescent multi-lobe fireball crown
                            float lobes = 0.80f + 0.12f * Mathf.Sin(ang * 5f + 0.7f) + 0.08f * Mathf.Cos(ang * 8f - 0.5f);
                            float swirl = 0.08f * Mathf.Sin(u * 6f + v * 5f) * Mathf.Cos(v * 6f - u * 4f);
                            float d = r / Mathf.Max(0.2f, lobes);
                            alpha = Mathf.Clamp01((1f - d) / 0.22f);
                            heat = Mathf.Clamp01(1.04f - d * 0.85f + swirl);
                        }
                        else if (frame == 2)
                        {
                            // Expanding turbulent flame ring breaking into billowing tongues
                            float lobes = 0.84f + 0.11f * Mathf.Sin(ang * 6f + 1.6f) + 0.09f * Mathf.Cos(ang * 9f + 0.3f);
                            float turb = 0.14f * Mathf.Sin(u * 7.5f - v * 4.5f) + 0.10f * Mathf.Cos(u * 4f + v * 8f);
                            float d = r / Mathf.Max(0.2f, lobes);
                            float hole = Mathf.Clamp01((0.36f - r) * 1.4f) * 0.22f;
                            alpha = Mathf.Clamp01((1f - d + turb * 0.35f) / 0.28f);
                            heat = Mathf.Clamp01(0.84f - d * 0.74f + turb * 0.6f - hole);
                        }
                        else
                        {
                            // Dissipating ember plumes & broken hot tendrils
                            float lobes = 0.82f + 0.14f * Mathf.Sin(ang * 5f + 2.5f) + 0.10f * Mathf.Cos(ang * 11f - 0.8f);
                            float wisps = 0.5f + 0.5f * Mathf.Sin(u * 8f + v * 6f + 1.2f) * Mathf.Cos(v * 7f - u * 5f);
                            float d = r / Mathf.Max(0.2f, lobes);
                            alpha = Mathf.Clamp01((1f - d) / 0.32f) * Mathf.Lerp(0.45f, 1f, wisps) * 0.85f;
                            heat = Mathf.Clamp01((0.62f - d * 0.58f) * Mathf.Lerp(0.6f, 1.2f, wisps));
                        }
                        px[(oy + y) * size + (ox + x)] = new Color(heat, heat, heat, alpha);
                    }
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // 2x2 atlas of 4 distinct multi-lobe billowy clouds (RG = smooth sphere-union normal, B = thickness, A = crisp cloud mask)
        static Texture2D MakeVolumetricPuffAtlas(int size)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[size * size];
            int half = size / 2;
            // 4 deterministic cloud silhouettes (cx, cy, radius)
            Vector3[][] clouds =
            {
                new[] { new Vector3(0.00f, 0.04f, 0.54f), new Vector3(-0.34f, -0.08f, 0.40f), new Vector3(0.34f, -0.04f, 0.42f), new Vector3(-0.14f, 0.32f, 0.38f), new Vector3(0.22f, 0.28f, 0.36f), new Vector3(0.02f, -0.28f, 0.38f) },
                new[] { new Vector3(0.02f, 0.02f, 0.52f), new Vector3(-0.36f, 0.08f, 0.38f), new Vector3(0.32f, 0.14f, 0.38f), new Vector3(-0.08f, 0.35f, 0.36f), new Vector3(0.26f, -0.22f, 0.39f), new Vector3(-0.24f, -0.24f, 0.36f) },
                new[] { new Vector3(-0.02f, 0.06f, 0.53f), new Vector3(-0.32f, -0.14f, 0.42f), new Vector3(0.36f, -0.10f, 0.40f), new Vector3(0.10f, 0.34f, 0.40f), new Vector3(-0.24f, 0.26f, 0.35f), new Vector3(0.06f, -0.30f, 0.36f) },
                new[] { new Vector3(0.00f, 0.00f, 0.55f), new Vector3(-0.35f, -0.02f, 0.40f), new Vector3(0.35f, 0.04f, 0.41f), new Vector3(-0.16f, 0.34f, 0.37f), new Vector3(0.18f, 0.30f, 0.37f), new Vector3(-0.10f, -0.28f, 0.38f), new Vector3(0.22f, -0.25f, 0.35f) }
            };

            for (int tile = 0; tile < 4; tile++)
            {
                int ox = (tile % 2) * half;
                int oy = (1 - tile / 2) * half;
                var lobes = clouds[tile];
                for (int y = 0; y < half; y++)
                {
                    for (int x = 0; x < half; x++)
                    {
                        float u = (x + 0.5f) / half * 2f - 1f;
                        float v = (y + 0.5f) / half * 2f - 1f;

                        // Smooth-max blend of hemisphere lobes for plush volumetric cloud normal + silhouette
                        float sumW = 1e-5f, nx = 0f, ny = 0f, maxH = 0f, accH = 0f;
                        for (int k = 0; k < lobes.Length; k++)
                        {
                            float dx = u - lobes[k].x, dy = v - lobes[k].y, rad = lobes[k].z;
                            float q = 1f - (dx * dx + dy * dy) / (rad * rad);
                            if (q <= 0f) continue;
                            float h = Mathf.Sqrt(q) * rad;
                            float w = h * h * h;
                            nx += (dx / rad) * w;
                            ny += (dy / rad) * w;
                            sumW += w;
                            if (h > maxH) maxH = h;
                            accH += h;
                        }
                        if (maxH <= 0.001f) { px[(oy + y) * size + (ox + x)] = new Color(0.5f, 0.5f, 0f, 0f); continue; }

                        nx = Mathf.Clamp(nx / sumW * 0.85f, -0.92f, 0.92f);
                        ny = Mathf.Clamp(ny / sumW * 0.85f, -0.92f, 0.92f);
                        float edgeFade = Mathf.Clamp01((maxH - 0.02f) / 0.16f);
                        float alpha = edgeFade * edgeFade * (3f - 2f * edgeFade);
                        // Outer margin guard so atlas tiles never bleed
                        float edgeBox = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v));
                        alpha *= Mathf.Clamp01((0.96f - edgeBox) / 0.08f);
                        float thickness = Mathf.Clamp01(accH * 1.15f);
                        px[(oy + y) * size + (ox + x)] = new Color(nx * 0.5f + 0.5f, ny * 0.5f + 0.5f, thickness, alpha);
                    }
                }
            }
            t.SetPixels(px); t.Apply(); return t;
        }

        // Crisp pressure shockwave: R = sharp incandescent leading rim, G = soft trailing wake, A = combined mask
        static Texture2D MakeShockwaveTex(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float ang = Mathf.Atan2(v, u);
                    float ripple = 0.014f * Mathf.Sin(ang * 10f) + 0.009f * Mathf.Cos(ang * 17f + 0.9f);
                    float rr = r + ripple;
                    float rim = Mathf.Clamp01(1f - Mathf.Abs(rr - 0.85f) / 0.065f);
                    rim = rim * rim;
                    float wake = rr < 0.85f ? Mathf.Clamp01((rr - 0.52f) / 0.33f) : Mathf.Clamp01((0.94f - rr) / 0.09f);
                    wake = wake * wake * (0.78f + 0.22f * Mathf.Sin(ang * 14f + r * 20f));
                    float alpha = Mathf.Clamp01(Mathf.Max(rim * 0.95f, wake * 0.38f));
                    px[y * n + x] = new Color(rim, wake, 1f, alpha);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeGlintTex(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v);
                    float starX = Mathf.Clamp01(1f - Mathf.Abs(v) * 6.5f) * Mathf.Clamp01(1f - Mathf.Abs(u));
                    float starY = Mathf.Clamp01(1f - Mathf.Abs(u) * 6.5f) * Mathf.Clamp01(1f - Mathf.Abs(v));
                    float core = Mathf.Clamp01(1f - r * 2.2f);
                    float a = Mathf.Clamp01(Mathf.Max(core * core, Mathf.Max(starX, starY)));
                    px[y * n + x] = new Color(1f, 1f, 1f, a);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Texture2D MakeScorchTex(int n)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                    float r = Mathf.Sqrt(u * u + v * v), a = Mathf.Atan2(v, u);
                    float rays = 0.72f + 0.13f * Mathf.Sin(a * 6f + 0.5f) + 0.09f * Mathf.Sin(a * 13f + 1.4f) + 0.05f * Mathf.Cos(a * 21f);
                    float mask = Mathf.Clamp01((rays - r) / 0.32f);
                    float soot = Mathf.Lerp(0.55f, 1.0f, Mathf.Clamp01(1f - r * 1.15f));
                    px[y * n + x] = new Color(soot, soot * 0.94f, soot * 0.88f, mask * mask * 0.62f);
                }
            t.SetPixels(px); t.Apply(); return t;
        }

        static Shader FindShader(string shaderName, string resourceName)
        {
            var sh = Shader.Find(shaderName);
            if (sh == null && !string.IsNullOrEmpty(resourceName)) sh = Resources.Load<Shader>("Shaders/" + resourceName);
            return sh;
        }

        static Material MakeCustomMat(string shaderName, string resourceName, Texture2D tex, bool additiveFallback)
        {
            var sh = FindShader(shaderName, resourceName);
            if (sh != null) return new Material(sh) { mainTexture = tex };
            return ParticleMat(tex, additiveFallback);
        }

        static Material ParticleMat(Texture2D tex, bool additive)
        {
            Shader sh = null;
            if (additive)
            {
                sh = Shader.Find("Legacy Shaders/Particles/Additive");
                if (sh == null) sh = Shader.Find("Mobile/Particles/Additive");
            }
            if (sh == null) sh = Shader.Find("Sprites/Default");
            return new Material(sh) { mainTexture = tex };
        }

        ParticleSystem Sys(string name, Material mat, float life, ParticleSystemRenderMode renderMode, int max, bool shrinkToZero, bool expandRing, float gravity, bool spin = false, int tilesX = 1, int tilesY = 1, bool animateFlipbook = false)
        {
            var g = new GameObject("fx " + name);
            g.transform.SetParent(transform);
            var ps = g.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = false;
            main.playOnAwake = false;
            main.maxParticles = max;
            main.startLifetime = life;
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            if (spin)
            {
                // Keep volumetric smoke/dust upright (+/-26 deg) so sunlit top shading never flips upside-down
                bool keepUpright = name == "smoke" || name == "dust";
                main.startRotation = keepUpright
                    ? new ParticleSystem.MinMaxCurve(-0.45f, 0.45f)
                    : new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            }

            var em = ps.emission; em.enabled = false;
            var sh = ps.shape; sh.enabled = false;

            if (tilesX > 1 || tilesY > 1)
            {
                var tsa = ps.textureSheetAnimation;
                tsa.enabled = true;
                tsa.mode = ParticleSystemAnimationMode.Grid;
                tsa.numTilesX = tilesX;
                tsa.numTilesY = tilesY;
                tsa.animation = ParticleSystemAnimationType.WholeSheet;
                if (animateFlipbook)
                {
                    tsa.frameOverTime = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.88f, 0.99f), new Keyframe(1f, 0.99f)));
                    tsa.cycleCount = 1;
                }
                else
                {
                    tsa.frameOverTime = new ParticleSystem.MinMaxCurve(0f);
                    tsa.startFrame = new ParticleSystem.MinMaxCurve(0f, 0.999f);
                }
            }

            var col = ps.colorOverLifetime;
            col.enabled = true;
            var grad = new Gradient();
            if (name == "fire")
            {
                // Alpha drives blackbody heat in BlastFireball.shader (1.0 white-hot -> 0.0 charred dissolve)
                grad.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(1.0f, 0f), new GradientAlphaKey(0.88f, 0.28f), new GradientAlphaKey(0.46f, 0.68f), new GradientAlphaKey(0f, 1f) });
            }
            else if (name == "smoke" || name == "dust")
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(new Color(0.92f, 0.90f, 0.88f), 1f) },
                    new[] { new GradientAlphaKey(0.0f, 0f), new GradientAlphaKey(1.0f, 0.09f), new GradientAlphaKey(0.88f, 0.42f), new GradientAlphaKey(0f, 1f) });
            }
            else if (name == "ring" || name == "groundRing")
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(0.95f, 0f), new GradientAlphaKey(0.70f, 0.40f), new GradientAlphaKey(0f, 1f) });
            }
            else
            {
                grad.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, name == "core" ? 0.30f : 0.36f), new GradientAlphaKey(0f, 1f) });
            }
            col.color = grad;

            var sz = ps.sizeOverLifetime;
            sz.enabled = true;
            if (expandRing)
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.22f), new Keyframe(0.42f, 0.86f), new Keyframe(1f, 1.05f)));
            else if (shrinkToZero)
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.60f, 0.68f), new Keyframe(1f, 0f)));
            else if (name == "fire")
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.55f), new Keyframe(0.28f, 1.02f), new Keyframe(0.75f, 1.18f), new Keyframe(1f, 1.05f)));
            else if (name == "smoke" || name == "dust")
                sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.36f), new Keyframe(0.38f, 0.96f), new Keyframe(1f, 1.24f)));
            else
                sz.enabled = false;

            if (spin)
            {
                var rot = ps.rotationOverLifetime;
                rot.enabled = true;
                bool keepUpright = name == "smoke" || name == "dust";
                rot.z = keepUpright ? new ParticleSystem.MinMaxCurve(-0.35f, 0.35f) : new ParticleSystem.MinMaxCurve(-2.2f, 2.2f);
            }

            if (name == "smoke" || name == "dust")
            {
                var lim = ps.limitVelocityOverLifetime;
                lim.enabled = true;
                lim.dampen = name == "smoke" ? 0.08f : 0.07f;
                lim.limit = 1.6f;
            }
            else if (name == "sparks")
            {
                var lim = ps.limitVelocityOverLifetime;
                lim.enabled = true;
                lim.dampen = 0.09f;
                lim.limit = 28f;
            }

            var r = g.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.renderMode = renderMode;
            if (renderMode == ParticleSystemRenderMode.Stretch)
            {
                r.velocityScale = 0.085f;
                r.lengthScale = 1.75f;
            }
            ps.Play();
            return ps;
        }

        ParticleSystem BuildAmbientMotes()
        {
            var g = new GameObject("fx motes");
            g.transform.SetParent(transform);
            var ps = g.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = true;
            main.playOnAwake = false;
            main.maxParticles = 18;
            main.startLifetime = new ParticleSystem.MinMaxCurve(4.5f, 7.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.15f, 0.45f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.22f, 0.42f);
            main.startColor = new Color(1f, 0.96f, 0.84f, 0.28f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var em = ps.emission; em.enabled = true; em.rateOverTime = 2.6f;
            var sh = ps.shape; sh.enabled = true; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(24f, 14f, 24f);

            var col = ps.colorOverLifetime; col.enabled = true;
            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(FireHot, 0f), new GradientColorKey(FireGold, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.32f, 0.25f), new GradientAlphaKey(0.28f, 0.75f), new GradientAlphaKey(0f, 1f) });
            col.color = grad;

            var r = g.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = ParticleMat(softTex, additive: false);
            r.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        void RefreshSceneRefs()
        {
            if (simRef == null) simRef = FindAnyObjectByType<Sim>();
            if (rigRef == null) rigRef = FindAnyObjectByType<CameraRig>();
        }

        static MatClass Classify(MatDef def)
        {
            if (def == null) return MatClass.Concrete;
            var k = def.key ?? "";
            if (k == "tank") return MatClass.Tank;
            if (def.glass || k == "glass" || k == "mglass" || k == "aqua") return MatClass.Glass;
            switch (k)
            {
                case "brick": case "gate": case "bbrick": case "terra": case "bk": case "bkw": case "g7bk": case "g7bkw":
                case "a1mdB": case "mdB":
                    return MatClass.Brick;
                case "stone": case "entab": case "ashlar": case "sand": case "lime": case "colm": case "plinth": case "slate":
                    return MatClass.Stone;
                case "timber": case "post": case "crate": case "bwood": case "bboard": case "rtank": case "screen": case "hedge":
                case "wpost": case "wfloor": case "wwall": case "wPod": case "g7roofL": case "g7roofD": case "g7tile": case "g7post":
                case "g7uRoof": case "g7uRoofH": case "g7uShin": case "g7uShinH": case "mdW": case "awn2": case "tdeck":
                    return MatClass.Timber;
                case "steel": case "truss": case "iron": case "gun": case "strut": case "bronze": case "deck": case "disc": case "drum":
                case "bpipe": case "rail": case "bcont": case "bcont2": case "sdeck": case "mdS": case "hard7i": case "mdeck":
                    return MatClass.Steel;
                case "core": case "rc": case "rcs": case "hrc": case "a1mdC":
                    return MatClass.Rc;
            }
            var kl = k.ToLowerInvariant();
            if (def.bond == "masonry" || kl.Contains("brick")) return MatClass.Brick;
            if (def.bond == "steel" || kl.Contains("steel")) return MatClass.Steel;
            if (kl.StartsWith("w") || kl.Contains("wood") || kl.Contains("timber") || kl.Contains("roof") || kl.Contains("shin")) return MatClass.Timber;
            if (kl.Contains("stone")) return MatClass.Stone;
            return MatClass.Concrete;
        }

        // U-75: read the block's actual rendered material color (including CityBackdrop L1-5 skins) so debris never mismatches building color
        static Color EffectiveBlockColor(Member b, Color fallback)
        {
            if (b != null && b.mr != null && b.mr.sharedMaterial != null)
            {
                Color mc = b.mr.sharedMaterial.color;
                // Keep raw palette color when material uses untinted colored texture (e.g. tx-brick with near-white tint)
                float desat = b.mr.sharedMaterial.HasProperty("_TexDesat") ? b.mr.sharedMaterial.GetFloat("_TexDesat") : 0f;
                if (desat >= 0.35f) return mc;
                if (mc.r + mc.g + mc.b < 2.65f) return mc;
            }
            return b != null ? b.color : fallback;
        }

        Member FindNearestMember(Vector3 p, float maxDist, bool preferLanded)
        {
            RefreshSceneRefs();
            if (simRef == null) return null;
            Member best = null;
            float bestD = maxDist * maxDist;
            var list = simRef.blocks;
            for (int i = 0; i < list.Count; i++)
            {
                var m = list[i];
                if (m == null || m.anchor) continue;
                float d2 = (m.P - p).sqrMagnitude;
                if (preferLanded && m.landed) d2 *= 0.5f;
                if (d2 < bestD) { bestD = d2; best = m; }
            }
            return best;
        }

        void SpawnDebris(Vector3 pos, Vector3 vel, Vector3 size, Color col, float life, float rest, float drag, float spin)
        {
            int idx = debrisCursor;
            for (int k = 0; k < MaxDebris; k++)
            {
                int j = (debrisCursor + k) % MaxDebris;
                if (!debris[j].active) { idx = j; break; }
            }
            debrisCursor = (idx + 1) % MaxDebris;
            float shade = Random.Range(0.84f, 1.14f);
            float gy = Mathf.Max(0.06f, Mathf.Min(size.x, Mathf.Min(size.y, size.z)) * 0.5f);
            debris[idx] = new DebrisItem
            {
                active = true,
                pos = pos,
                vel = vel,
                scale = size * Random.Range(0.78f, 1.24f),
                axis = Random.onUnitSphere,
                angle = Random.Range(0f, Mathf.PI * 2f),
                spin = Random.Range(0.55f, 1.25f) * spin * (Random.value < 0.5f ? -1f : 1f),
                t = 0f,
                life = life,
                rest = rest,
                drag = drag,
                gy = gy,
                bounces = 0,
                color = new Vector4(Mathf.Clamp01(col.r * shade), Mathf.Clamp01(col.g * shade), Mathf.Clamp01(col.b * shade), 1f)
            };
        }

        void SpawnMaterialDebrisBurst(Vector3 o, MatClass mc, Color? overrideCol, int count, float spMin, float spMax, float upMin, float upMax, float lifeMin, float lifeMax, float jitterR)
        {
            var prof = Profiles[(int)mc];
            Color baseCol = overrideCol ?? prof.debrisCol;
            for (int i = 0; i < count; i++)
            {
                float ang = Random.Range(0f, Mathf.PI * 2f);
                float sp = Random.Range(spMin, spMax);
                float up = Random.Range(upMin, upMax);
                var vel = new Vector3(Mathf.Cos(ang) * sp, up, Mathf.Sin(ang) * sp);
                var p = o + Random.insideUnitSphere * jitterR;
                if (p.y < 0.12f) p.y = 0.12f;
                SpawnDebris(p, vel, prof.debrisSize, baseCol, Random.Range(lifeMin, lifeMax), prof.rest, prof.drag, prof.spin);
            }
        }

        public void SetAmbientBounds(Vector3 center, float radius)
        {
            RefreshSceneRefs();
            if (motes == null) return;
            motes.transform.position = center;
            var sh = motes.shape;
            float d = Mathf.Clamp(radius * 1.6f, 16f, 44f);
            sh.scale = new Vector3(d, Mathf.Clamp(radius * 0.9f, 10f, 22f), d);
            if (reduceMotion) motes.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            else if (!motes.isPlaying) motes.Play();
        }

        int N(float n) { return Mathf.Max(1, Mathf.RoundToInt(reduceMotion ? n * 0.5f : n)); }

        void Emit(ParticleSystem ps, Vector3 p, Vector3 v, float size, float life, Color c)
        {
            if (ps == null) return;
            var e = new ParticleSystem.EmitParams
            {
                position = p,
                velocity = v,
                startSize = size,
                startLifetime = life,
                startColor = c,
                applyShapeToPosition = false
            };
            ps.Emit(e, 1);
        }

        public void PlaceRing(Vector3 pos, float radius)
        {
            Emit(ring, pos, Vector3.zero, radius * 1.15f, 0.34f, new Color(FireGold.r, FireGold.g, FireGold.b, 0.72f));
            Emit(groundRing, new Vector3(pos.x, Mathf.Max(0.06f, pos.y - 0.1f), pos.z), Vector3.zero, radius * 1.85f, 0.40f, new Color(FireOrange.r, FireOrange.g, FireOrange.b, 0.52f));
            for (int i = 0; i < N(6); i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) + 0.3f;
                Emit(sparks, pos, d.normalized * Random.Range(3f, 6.5f), Random.Range(0.12f, 0.2f), Random.Range(0.22f, 0.34f), FireGold);
            }
        }

        public void Blast(Vector3 o, float R, int waveN, Color smokeTint)
        {
            RefreshSceneRefs();
            float wk = Mathf.Min(1f, 1.7f / Mathf.Sqrt(Mathf.Max(1, waveN)));

            // 1) Inspect nearby structural materials (exact web mfxBoomTint / jBoom reach = 0.85 R)
            for (int i = 0; i < matCounts.Length; i++) matCounts[i] = 0;
            bool hitTank = false;
            int glassCount = 0;
            Color primaryBlockCol = Color.clear;
            Color secondaryBlockCol = Color.clear;
            int bestIdx = -1, secondIdx = -1;
            if (simRef != null)
            {
                float reach = R * 0.85f;
                var list = simRef.blocks;
                for (int i = 0; i < list.Count; i++)
                {
                    var b = list[i];
                    if (b == null || b.anchor || b.keep || (b.prop && (b.def == null || b.def.key != "crate"))) continue;
                    float hm = Mathf.Max(b.half.x, Mathf.Max(b.half.y, b.half.z));
                    if ((b.P - o).magnitude - hm > reach) continue;
                    var mc = Classify(b.def);
                    if (mc == MatClass.Tank) hitTank = true;
                    if (mc == MatClass.Glass) glassCount++;
                    matCounts[(int)mc] += (mc == MatClass.Glass ? 1 : 2);
                }
                for (int i = 0; i < matCounts.Length; i++)
                {
                    if (matCounts[i] <= 0) continue;
                    if (bestIdx < 0 || matCounts[i] > matCounts[bestIdx]) { secondIdx = bestIdx; bestIdx = i; }
                    else if (secondIdx < 0 || matCounts[i] > matCounts[secondIdx]) secondIdx = i;
                }
                // Pick actual member colour from the lot so flying splinters match building palette
                if (bestIdx >= 0)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        var b = list[i];
                        if (b == null || b.anchor || b.keep) continue;
                        float hm = Mathf.Max(b.half.x, Mathf.Max(b.half.y, b.half.z));
                        if ((b.P - o).magnitude - hm > reach) continue;
                        int ci = (int)Classify(b.def);
                        if (ci == bestIdx && primaryBlockCol.a < 0.5f) primaryBlockCol = EffectiveBlockColor(b, b.color);
                        if (ci == secondIdx && secondaryBlockCol.a < 0.5f) secondaryBlockCol = EffectiveBlockColor(b, b.color);
                    }
                }
            }

            MatClass domMat = bestIdx >= 0 ? (MatClass)bestIdx : MatClass.Timber;
            var domProf = Profiles[(int)domMat];
            Color matSmoke = bestIdx >= 0 ? domProf.smoke : smokeTint;
            Color matDust = bestIdx >= 0 ? Color.Lerp(domProf.dust, DustA, 0.35f) : DustA;

            // 2) Keep unused dynamic point light off (HybridCasualToy/SoftSandPad have no ForwardAdd pass; toggling it only churns light culling — U-75)
            if (blastLight != null && blastLight.enabled)
            {
                lightIntensity = 0f;
                blastLight.intensity = 0f;
                blastLight.enabled = false;
            }

            // 3) Incandescent ignition flash core + impact starburst + 4-frame flipbook fireball crown (U-73)
            Color fireTint = hitTank ? TankTint : Color.white;
            Emit(core, o, Vector3.zero, (hitTank ? 2.8f : 2.35f) * R, 0.17f, FireHot);
            Emit(glints, o + Vector3.up * 0.25f, Vector3.zero, (hitTank ? 2.15f : 1.75f) * R, 0.14f, FireHot);
            Emit(fire, o, Vector3.up * 0.85f, (hitTank ? 2.45f : 2.10f) * R, 0.37f, fireTint);
            int fireLobes = N((hitTank ? 6f : 4f) * wk);
            for (int i = 0; i < fireLobes; i++)
            {
                var dir = Random.onUnitSphere;
                dir.y = dir.y * 0.7f + 0.35f;
                Emit(fire, o + dir * (R * 0.26f), dir.normalized * Random.Range(1.8f, 4.2f) + Vector3.up * 1.1f,
                    R * Random.Range(1.05f, 1.62f), Random.Range(0.30f, 0.44f), fireTint);
            }

            // 4) Crisp pressure shockwave rings (spherical camera-facing + ground wave)
            Emit(ring, o, Vector3.zero, 3.5f * R, 0.34f, new Color(ShockGold.r, ShockGold.g, ShockGold.b, 0.90f));
            if (o.y < 12f)
                Emit(groundRing, new Vector3(o.x, 0.08f, o.z), Vector3.zero, 4.2f * R, 0.42f, new Color(DustRingCol.r, DustRingCol.g, DustRingCol.b, 0.72f));

            // 5) Two-stage sunlit volumetric smoke (strongly tinted per material so wood/brick/concrete/tank read apart)
            int smokeN = N((hitTank ? 12f : 8f) * wk);
            for (int i = 0; i < smokeN; i++)
            {
                Color c = hitTank
                    ? Color.Lerp(SmokeChar, matSmoke, Random.Range(0.15f, 0.40f))
                    : domMat == MatClass.Brick
                        ? Color.Lerp(SmokeWarm, matSmoke, Random.Range(0.68f, 1.00f))
                        : Color.Lerp(SmokeWarm, matSmoke, Random.Range(0.50f, 0.94f));
                c.a = Random.Range(0.76f, 0.92f);
                var vel = new Vector3(Random.Range(-1.8f, 1.8f), Random.Range(1.4f, 3.4f), Random.Range(-1.8f, 1.8f));
                Emit(smoke, o + Random.insideUnitSphere * (R * 0.36f), vel, R * Random.Range(0.78f, 1.32f), Random.Range(0.72f, 1.08f), c);
            }

            // 6) Fast streaking sparks (welding blue-white arc shower on steel; extra hot crimson-gold on barrels)
            int sparkN = N((domMat == MatClass.Steel || hitTank ? 28f : 18f) * wk);
            for (int i = 0; i < sparkN; i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.85f + 0.15f;
                Color spCol = domMat == MatClass.Steel
                    ? Color.Lerp(SteelSpark, FireGold, Random.value * 0.65f)
                    : Color.Lerp(FireHot, FireOrange, Random.value);
                float spSpd = domMat == MatClass.Steel ? Random.Range(13f, 24f) : Random.Range(10f, 21f);
                Emit(sparks, o + Random.insideUnitSphere * 0.38f, d.normalized * spSpd,
                    Random.Range(0.13f, 0.25f), Random.Range(0.28f, 0.54f), spCol);
            }

            // 7) Visual-only 3D flying debris from the blast point (splinters, brick chunks, shards — 1 ground bounce)
            int primCount = N(11f * wk);
            float primBlend = domMat == MatClass.Brick ? 0.60f : 0.15f;
            Color? primCol = primaryBlockCol.a > 0.5f ? Color.Lerp(primaryBlockCol, domProf.debrisCol, primBlend) : (Color?)null;
            SpawnMaterialDebrisBurst(o, domMat, primCol, primCount, 6.0f, 12.5f, 2.8f, 7.5f, 0.82f, 1.32f, R * 0.24f);
            if (secondIdx >= 0)
            {
                var secMat = (MatClass)secondIdx;
                float secBlend = secMat == MatClass.Brick ? 0.60f : 0.15f;
                Color? secCol = secondaryBlockCol.a > 0.5f ? Color.Lerp(secondaryBlockCol, Profiles[secondIdx].debrisCol, secBlend) : (Color?)null;
                SpawnMaterialDebrisBurst(o, secMat, secCol, N(4f * wk), 5.0f, 10.5f, 2.2f, 6.2f, 0.78f, 1.22f, R * 0.28f);
            }
            if (glassCount > 0)
            {
                SpawnMaterialDebrisBurst(o, MatClass.Glass, null, N(Mathf.Min(10f, 4f + glassCount * 2f) * wk), 7.5f, 13.5f, 1.5f, 5.5f, 0.65f, 1.05f, R * 0.32f);
                for (int g = 0; g < N(3f * wk); g++)
                    Emit(glints, o + Random.insideUnitSphere * (R * 0.45f), Vector3.zero, Random.Range(0.7f, 1.15f), 0.16f, Color.white);
            }

            // 8) Radial ground-hugging blast dust wave
            float dustN = 14f * Mathf.Min(1f, 2.2f / Mathf.Sqrt(Mathf.Max(1, waveN)));
            for (int i = 0; i < N(dustN); i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.32f + 0.06f;
                var dc = Color.Lerp(matDust, DustB, Random.value * 0.6f); dc.a = 0.68f;
                var pos = new Vector3(o.x, Mathf.Max(0.28f, o.y * 0.6f), o.z) + Random.insideUnitSphere * (R * 0.25f);
                Emit(dust, pos, d.normalized * Random.Range(2.4f, 5.2f), R * Random.Range(0.72f, 1.22f), Random.Range(1.25f, 1.85f), dc);
            }

            // 9) Charred blast crater scorch decal (raised slightly to prevent sand/road z-fighting — U-75)
            if (scorchN < 28 && o.y < 14f)
            {
                scorchN++;
                float k = Mathf.Clamp(1.18f - o.y / 14f, 0.52f, 1.18f);
                Emit(scorch, new Vector3(o.x, 0.055f, o.z), Vector3.zero, R * Random.Range(1.10f, 1.42f) * k, 9999f, new Color(0.14f, 0.11f, 0.09f, 0.85f));
            }
        }

        public void Chips(Vector3 o, Color c, float wk)
        {
            var near = FindNearestMember(o, 2.2f, preferLanded: false);
            var mc = near != null ? Classify(near.def) : MatClass.Concrete;
            SpawnMaterialDebrisBurst(o, mc, c, N(10f * wk), 5.0f, 9.5f, 2.5f, 6.5f, 0.75f, 1.15f, 0.3f);
        }

        public void Break(Vector3 p, Color c, bool impact)
        {
            var near = FindNearestMember(p, 1.6f, preferLanded: false);
            var mc = near != null ? Classify(near.def) : MatClass.Timber;
            var prof = Profiles[(int)mc];

            int count = N(impact ? 4f : 6f);
            Color effCol = near != null ? EffectiveBlockColor(near, c) : c;
            Color pieceCol = mc == MatClass.Brick ? Color.Lerp(effCol, prof.debrisCol, 0.72f) : Color.Lerp(effCol, prof.debrisCol, 0.14f);
            SpawnMaterialDebrisBurst(p, mc, pieceCol, count, 2.6f, 6.8f, 1.2f, 4.6f, 0.85f, 1.32f, 0.35f);

            int puffN = mc == MatClass.Glass ? 1 : (mc == MatClass.Brick || mc == MatClass.Stone ? 3 : 2);
            for (int i = 0; i < N(puffN); i++)
            {
                Color dc = Color.Lerp(prof.dust, SmokeWarm, 0.35f);
                dc.a = mc == MatClass.Timber ? 0.56f : 0.72f;
                Emit(dust, p + Random.insideUnitSphere * 0.25f, Random.insideUnitSphere * 1.1f + Vector3.up * 0.45f,
                    Random.Range(1.45f, 2.25f), Random.Range(0.90f, 1.35f), dc);
            }

            if (mc == MatClass.Glass)
            {
                for (int g = 0; g < N(2); g++)
                    Emit(glints, p + Random.insideUnitSphere * 0.4f, Vector3.zero, Random.Range(0.55f, 0.90f), 0.14f, Color.white);
            }
            else if (mc == MatClass.Steel || impact)
            {
                int spN = mc == MatClass.Steel ? N(5) : N(2);
                for (int i = 0; i < spN; i++)
                    Emit(sparks, p, Random.onUnitSphere * Random.Range(4.5f, 8.5f) + Vector3.up * 2.2f, Random.Range(0.13f, 0.20f), Random.Range(0.20f, 0.32f), Color.Lerp(FireHot, FireGold, Random.value));
            }
        }

        public void Landing(Vector3 p)
        {
            if (Time.time - landT > 0.09f) { landT = Time.time; landN = 0; }
            if (landN >= 7) return;
            landN++;
            if (landPts.Count < 24) landPts.Add(new Vector2(p.x, p.z));

            // Measure actual falling block size & mass so heavy U-31 assemblies kick up dramatic billowing dust
            var m = FindNearestMember(p, 1.5f, preferLanded: true);
            float weight = 0.65f;
            MatClass mc = MatClass.Timber;
            Color matTint = DustA;
            if (m != null)
            {
                mc = Classify(m.def);
                float foot = Mathf.Max(m.half.x, m.half.z) * 2f;
                weight = Mathf.Clamp(Mathf.Max(m.mass / 1000f, foot / 2.2f), 0.45f, 2.2f);
                matTint = Color.Lerp(DustA, Profiles[(int)mc].dust, 0.38f);
            }

            var gp = new Vector3(p.x, 0.30f, p.z);
            int puffs = N(Mathf.Lerp(2.5f, 6.5f, (weight - 0.45f) / 1.75f));
            for (int i = 0; i < puffs; i++)
            {
                float ang = (i / (float)Mathf.Max(1, puffs)) * Mathf.PI * 2f + Random.Range(-0.4f, 0.4f);
                float sp = Random.Range(1.6f, 2.8f) * Mathf.Lerp(0.85f, 1.65f, weight * 0.5f);
                var vel = new Vector3(Mathf.Cos(ang) * sp, Random.Range(0.32f, 1.15f) * Mathf.Min(1.4f, weight), Mathf.Sin(ang) * sp);
                var dc = Color.Lerp(matTint, DustB, Random.value * 0.45f);
                dc.a = Mathf.Lerp(0.56f, 0.76f, Mathf.Clamp01(weight * 0.55f));
                Emit(dust, gp + new Vector3(Random.Range(-0.45f, 0.45f), 0f, Random.Range(-0.45f, 0.45f)), vel,
                    Random.Range(2.1f, 3.2f) * Mathf.Lerp(0.85f, 1.48f, weight * 0.5f), Random.Range(1.15f, 1.75f), dc);
            }

            Emit(groundRing, new Vector3(p.x, 0.06f, p.z), Vector3.zero, 2.6f + 1.85f * weight, 0.42f,
                new Color(DustRingCol.r, DustRingCol.g, DustRingCol.b, Mathf.Lerp(0.38f, 0.62f, weight * 0.5f)));

            if (weight >= 0.85f)
            {
                SpawnMaterialDebrisBurst(new Vector3(p.x, 0.22f, p.z), mc, m != null ? (Color?)EffectiveBlockColor(m, m.color) : null,
                    N(2f + weight * 1.4f), 2.2f, 5.2f, 1.8f, 4.2f, 0.65f, 1.05f, 0.5f);

                if (!reduceMotion && rigRef != null && Time.unscaledTime - landThudT >= 0.18f)
                {
                    landThudT = Time.unscaledTime;
                    rigRef.SmallBoom(Mathf.Min(0.18f, 0.065f * weight));
                }
            }
        }

        public void SettleCloud(Vector3 c, float r)
        {
            int count = N(7);
            for (int i = 0; i < count; i++)
            {
                Vector3 pos;
                if (landPts.Count >= 3)
                {
                    var lp = landPts[Random.Range(0, landPts.Count)];
                    pos = new Vector3(lp.x + Random.Range(-0.9f, 0.9f), Random.Range(0.55f, 1.15f), lp.y + Random.Range(-0.9f, 0.9f));
                }
                else
                {
                    pos = c + new Vector3(Random.Range(-r, r), 0.6f, Random.Range(-r, r));
                }
                var col = Color.Lerp(SmokeWarm, DustA, Random.Range(0.35f, 0.85f));
                col.a = 0.56f;
                Emit(dust, pos, new Vector3(Random.Range(-0.4f, 0.4f), Random.Range(0.25f, 0.55f), Random.Range(-0.4f, 0.4f)),
                    Random.Range(3.2f, 4.6f), Random.Range(1.5f, 2.0f), col);
            }
            landPts.Clear();
        }

        public void SmokeColumn(Vector3 c)
        {
            int count = N(24);
            for (int i = 0; i < count; i++)
            {
                var col = Color.Lerp(SmokeWarm, DustA, Random.Range(0.45f, 0.95f));
                col.a = 0.48f;
                Emit(dust, c + new Vector3(Random.Range(-1.4f, 1.4f), 0.5f + i * 0.16f, Random.Range(-1.4f, 1.4f)),
                    new Vector3(Random.Range(-0.45f, 0.45f), Random.Range(3.0f, 4.6f), Random.Range(-0.45f, 0.45f)),
                    Random.Range(4.4f, 6.4f), 2.1f, col);
            }
        }

        public void Fuse(Vector3 p)
        {
            for (int i = 0; i < N(3); i++)
                Emit(sparks, p, Random.onUnitSphere * 2.8f + Vector3.up * 1.8f, Random.Range(0.11f, 0.18f), Random.Range(0.22f, 0.36f), Color.Lerp(FireHot, FireGold, Random.value));
        }

        public void Clear()
        {
            foreach (var ps in new[] { core, fire, ring, groundRing, smoke, dust, sparks, glints, scorch })
                if (ps != null) ps.Clear();
            for (int i = 0; i < MaxDebris; i++) debris[i].active = false;
            debrisCursor = 0;
            scorchN = 0;
            landPts.Clear();
            landThudT = -9f;
            lightIntensity = 0f;
            if (blastLight != null) { blastLight.intensity = 0f; blastLight.enabled = false; }
            simRef = null;
            rigRef = null;
            RefreshSceneRefs();
        }

        void OnDestroy()
        {
            if (I == this) I = null;
            foreach (var tex in new[] { softTex, fireFlipTex, puffAtlasTex, ringTex, glintTex, scorchTex })
                if (tex != null) Destroy(tex);
            if (debrisMat != null) Destroy(debrisMat);
        }
    }
}
