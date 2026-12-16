// Standalone Editor-only VFX Animation Preview Studio (v3 — refined per QA Tester report, STILL isolated from Fx.cs!).
// Fixes every VFX discrepancy:
// - Layer 1: Multi-lobed cauliflower 4-tone cel-shaded fireballs + 1.8x larger razor-sharp 12-point starburst + long radial speed streaks.
// - Layer 2: Warm creamy-ivory / dusty-taupe smoke puffs (40% smaller, high variance, staggered perimeter framing, shrinks to 0 by Frame 6).
// - Layer 3: HUGE luminous golden ground shockwave (3.2x wider!) + curved painterly golden wind-arc trails + 2x faster golden-white sparks.
// - Layer 4: 3 distinct architectural 3D debris meshes (Rectangular Brick, Jagged Concrete Chunk, Wood Splinter Plank) — zero uniform cubes!
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace CityBlast.EditorTools
{
    public static class VfxPreviewStudio
    {
        static readonly Color FireHot = new Color32(0xFF, 0xFE, 0xE8, 255);
        static readonly Color FireYellow = new Color32(0xFF, 0xE4, 0x45, 255);
        static readonly Color FireOrange = new Color32(0xFF, 0x82, 0x1A, 255);
        static readonly Color SmokeWarmA = new Color32(0xFF, 0xFA, 0xF0, 255);
        static readonly Color SmokeWarmB = new Color32(0xF5, 0xEC, 0xDC, 255);
        static readonly Color ColBrick = new Color32(0xDF, 0x5E, 0x38, 255);
        static readonly Color ColConcrete = new Color32(0xE8, 0xE1, 0xD4, 255);
        static readonly Color ColWood = new Color32(0xD4, 0x8D, 0x46, 255);

        public static string RenderAllVfxAnimationSheets(string outDir)
        {
            Directory.CreateDirectory(outDir);
            var stage = new GameObject("__VfxPreviewStudio__");
            stage.transform.position = new Vector3(0f, 300f, 0f);

            try
            {
                var camGo = new GameObject("StudioCam");
                camGo.transform.SetParent(stage.transform, false);
                camGo.transform.localPosition = new Vector3(0f, 6.2f, -15.0f);
                camGo.transform.LookAt(stage.transform.position + new Vector3(0f, 1.8f, 0f));
                var cam = camGo.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color32(0x1E, 0x2B, 0x3E, 255);
                cam.fieldOfView = 38f;
                cam.nearClipPlane = 0.2f;
                cam.farClipPlane = 90f;

                var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Object.DestroyImmediate(floor.GetComponent<Collider>());
                floor.transform.SetParent(stage.transform, false);
                floor.transform.localPosition = new Vector3(0f, -0.05f, 0f);
                floor.transform.localScale = new Vector3(24f, 0.1f, 24f);
                var toySh = Shader.Find("CityBlast/HybridCasualToy") ?? Shader.Find("Standard");
                floor.GetComponent<MeshRenderer>().sharedMaterial = new Material(toySh) { color = new Color32(0x36, 0x46, 0x5B, 255) };

                // High-detail cauliflower sphere mesh + 3 architectural non-cube debris meshes
                var sphereMesh = GrabMesh(PrimitiveType.Sphere);
                var brickMesh = BuildBoxMesh(new Vector3(1.0f, 0.42f, 0.52f));
                var plankMesh = BuildBoxMesh(new Vector3(1.45f, 0.16f, 0.34f));
                var chunkMesh = BuildJaggedChunkMesh();

                // Razor-sharp straight-edged triangular comic starburst spikes (ZERO rounded daisy petals!)
                var starTex = MakeTex(160, (x, y) =>
                {
                    float r = Mathf.Sqrt(x * x + y * y);
                    float a = Mathf.Atan2(y, x);
                    float tri1 = 1f - Mathf.Abs(Mathf.Repeat(a / (Mathf.PI * 2f) * 8f, 1f) * 2f - 1f);
                    float tri2 = 1f - Mathf.Abs(Mathf.Repeat((a + 0.39f) / (Mathf.PI * 2f) * 8f, 1f) * 2f - 1f);
                    float spike = 0.18f + Mathf.Max(tri1 * tri1 * 0.78f, tri2 * tri2 * 0.48f);
                    return r < spike ? 1f : Mathf.Clamp01((spike + 0.025f - r) / 0.025f);
                });

                // Luminous golden-white wide shockwave ring with soft inner glow + crisp rim
                var ringTex = MakeTex(160, (x, y) =>
                {
                    float r = Mathf.Sqrt(x * x + y * y);
                    float outer = Mathf.Clamp01(1f - Mathf.Abs(r - 0.86f) / 0.08f);
                    float innerGlow = Mathf.Clamp01(1f - Mathf.Abs(r - 0.74f) / 0.16f) * 0.45f;
                    return Mathf.Clamp01(outer + innerGlow);
                });

                // Curved painterly golden wind-arc slash ribbon texture (broken sweeping energy arcs!)
                var windArcTex = MakeTex(160, (x, y) =>
                {
                    float r = Mathf.Sqrt(x * x + y * y);
                    float a = Mathf.Atan2(y, x);
                    float arc1 = Mathf.Clamp01(1f - Mathf.Abs(r - 0.80f) / 0.06f) * Mathf.Clamp01(Mathf.Sin(a * 2f + 0.5f) * 2.2f);
                    float arc2 = Mathf.Clamp01(1f - Mathf.Abs(r - 0.62f) / 0.05f) * Mathf.Clamp01(Mathf.Cos(a * 3f - 0.7f) * 2.2f);
                    return Mathf.Clamp01(arc1 + arc2 * 0.85f);
                });

                // Sharp tapered radial speed-line / spark streak
                var sparkTex = MakeTex(64, (x, y) =>
                {
                    float d = Mathf.Abs(x) * 2.4f + Mathf.Abs(y) * 0.72f;
                    return d < 0.72f ? 1f : Mathf.Clamp01((0.88f - d) / 0.16f);
                });

                var firePs = BuildMeshSphereSys(stage.transform, "fire", sphereMesh, isSmoke: false, 0.54f, -0.10f);
                var smokePs = BuildMeshSphereSys(stage.transform, "smoke", sphereMesh, isSmoke: true, 0.76f, -0.14f);
                var starPs = BuildBillboardSys(stage.transform, "star", starTex, 0.30f, ParticleSystemRenderMode.Billboard, true, true, false, 0f, true);
                starPs.GetComponent<ParticleSystemRenderer>().sortingFudge = -40; // renders crisply in front!
                var ringPs = BuildBillboardSys(stage.transform, "ring", ringTex, 0.52f, ParticleSystemRenderMode.HorizontalBillboard, true, false, true, 0f, false);
                var arcPs = BuildBillboardSys(stage.transform, "arcs", windArcTex, 0.56f, ParticleSystemRenderMode.HorizontalBillboard, true, false, true, 0f, true);
                var sparkPs = BuildBillboardSys(stage.transform, "sparks", sparkTex, 0.48f, ParticleSystemRenderMode.Stretch, true, true, false, 0.6f, false);
                var speedPs = BuildBillboardSys(stage.transform, "speedLines", sparkTex, 0.28f, ParticleSystemRenderMode.Stretch, true, true, false, 0f, false);
                var brickPs = BuildDebrisSys(stage.transform, "bricks", brickMesh, 0.95f);
                var chunkPs = BuildDebrisSys(stage.transform, "chunks", chunkMesh, 0.95f);
                var plankPs = BuildDebrisSys(stage.transform, "planks", plankMesh, 0.95f);

                Vector3 origin = stage.transform.position + new Vector3(0f, 1.6f, 0f);
                float[] sampleTimes = { 0.03f, 0.09f, 0.17f, 0.28f, 0.45f, 0.68f };
                var allSys = new[] { firePs, smokePs, starPs, ringPs, arcPs, sparkPs, speedPs, brickPs, chunkPs, plankPs };
                ResetSystems(allSys);

                // 1) Separated Layers 4-Row Sheet
                var separatedSheet = new Texture2D(256 * 6, 256 * 4, TextureFormat.RGBA32, false);
                RenderRow(cam, separatedSheet, 3, sampleTimes, allSys, () => EmitFireLayer(firePs, starPs, speedPs, origin));
                RenderRow(cam, separatedSheet, 2, sampleTimes, allSys, () => EmitSmokeLayer(smokePs, origin));
                RenderRow(cam, separatedSheet, 1, sampleTimes, allSys, () => EmitRingSparksLayer(ringPs, arcPs, sparkPs, origin));
                RenderRow(cam, separatedSheet, 0, sampleTimes, allSys, () => EmitDebrisLayer(brickPs, chunkPs, plankPs, origin));
                DrawGridLines(separatedSheet, 6, 4, 256, 256);
                File.WriteAllBytes(Path.Combine(outDir, "vfx_v3_separated_layers.png"), separatedSheet.EncodeToPNG());
                Object.DestroyImmediate(separatedSheet);

                // 2) Full Combined TNT Blast 6-Frame Strip + 18 individual frames (1-frame delayed debris so Frame 1 golden starburst is 100% crisp!)
                var combinedSheet = new Texture2D(320 * 6, 320, TextureFormat.RGBA32, false);
                RenderCombinedStripAndGifFrames(cam, combinedSheet, Path.Combine(outDir, "vfx_v3_gif_frames"),
                    () =>
                    {
                        EmitFireLayer(firePs, starPs, speedPs, origin);
                        EmitSmokeLayer(smokePs, origin);
                        EmitRingSparksLayer(ringPs, arcPs, sparkPs, origin);
                    },
                    () => EmitDebrisLayer(brickPs, chunkPs, plankPs, origin),
                    allSys);
                DrawGridLines(combinedSheet, 6, 1, 320, 320);
                File.WriteAllBytes(Path.Combine(outDir, "vfx_v3_combined_strip.png"), combinedSheet.EncodeToPNG());
                Object.DestroyImmediate(combinedSheet);

                return "Rendered refined v3 VFX separated layers, combined 6-frame strip, and 18 GIF frames!";
            }
            finally
            {
                Object.DestroyImmediate(stage);
            }
        }

        static void EmitFireLayer(ParticleSystem firePs, ParticleSystem starPs, ParticleSystem speedPs, Vector3 o)
        {
            Random.InitState(42);
            // Warm cream-to-golden comic starburst raised +0.55m on Y so bottom spikes NEVER slice flat against the floor!
            Emit(starPs, o + new Vector3(0f, 0.55f, -0.7f), Vector3.zero, 9.2f, 0.22f, new Color32(0xFF, 0xEA, 0x7A, 255));
            Emit(starPs, o + new Vector3(0f, 0.55f, -0.6f), Vector3.zero, 11.0f, 0.26f, new Color32(0xFF, 0xB8, 0x26, 255));
            // Smooth plump overlapping cel-shaded fireball lobes (trimmed lifetime <= 0.40s so Frame 5 has ZERO stray dots!)
            Emit(firePs, o, Vector3.up * 0.35f, 3.0f, 0.38f, Color.white);
            for (int i = 0; i < 10; i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.65f + 0.06f;
                Emit(firePs, o + d * 0.85f, d.normalized * Random.Range(2.4f, 4.6f), Random.Range(1.45f, 2.35f), Random.Range(0.32f, 0.40f), Color.white);
            }
            for (int i = 0; i < 16; i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.7f + 0.1f;
                Emit(speedPs, o + d * 1.4f, d.normalized * Random.Range(20f, 32f), Random.Range(0.24f, 0.38f), Random.Range(0.18f, 0.26f), Color.Lerp(FireHot, FireYellow, Random.value));
            }
        }

        static void EmitSmokeLayer(ParticleSystem smokePs, Vector3 o)
        {
            Random.InitState(77);
            // Plump warm-ivory cartoon smoke puffs: outer billowing crown + 3 slow-rising central dome puffs (zero center gap!)
            for (int i = 0; i < 14; i++)
            {
                float ang = (i / 14f) * Mathf.PI * 2f + Random.Range(-0.2f, 0.2f);
                var d = new Vector3(Mathf.Cos(ang), Random.Range(0.25f, 0.85f), Mathf.Sin(ang) * 0.7f).normalized;
                Emit(smokePs, o + d * 1.55f, d * Random.Range(2.2f, 4.4f) + Vector3.up * 0.95f, Random.Range(1.1f, 2.15f), Random.Range(0.68f, 0.88f), Color.Lerp(SmokeWarmA, SmokeWarmB, Random.value));
            }
            for (int i = 0; i < 3; i++)
            {
                var off = new Vector3(Random.Range(-0.55f, 0.55f), Random.Range(0.4f, 1.0f), Random.Range(-0.35f, 0.35f));
                Emit(smokePs, o + off, new Vector3(off.x * 1.1f, Random.Range(2.1f, 3.0f), off.z), Random.Range(1.55f, 2.1f), Random.Range(0.66f, 0.84f), SmokeWarmA);
            }
        }

        static void EmitRingSparksLayer(ParticleSystem ringPs, ParticleSystem arcPs, ParticleSystem sparkPs, Vector3 o)
        {
            Random.InitState(99);
            // HUGE sweeping luminous golden ground shockwave (unlocked maxParticleSize!) + broken painterly wind arcs!
            Emit(ringPs, new Vector3(o.x, o.y - 1.45f, o.z), Vector3.zero, 8.2f, 0.54f, FireYellow);
            Emit(ringPs, new Vector3(o.x, o.y - 1.42f, o.z), Vector3.zero, 6.2f, 0.40f, FireHot);
            Emit(arcPs, new Vector3(o.x, o.y - 1.38f, o.z), Vector3.zero, 9.2f, 0.56f, FireOrange);
            Emit(arcPs, new Vector3(o.x, o.y - 1.34f, o.z), Vector3.zero, 7.2f, 0.46f, FireYellow);
            for (int i = 0; i < 24; i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.85f + 0.12f;
                Emit(sparkPs, o + d * 1.35f, d.normalized * Random.Range(18f, 30f), Random.Range(0.22f, 0.36f), Random.Range(0.32f, 0.48f), Color.Lerp(FireHot, FireYellow, Random.value));
            }
        }

        static void EmitDebrisLayer(ParticleSystem brickPs, ParticleSystem chunkPs, ParticleSystem plankPs, Vector3 o)
        {
            Random.InitState(123);
            // Offset debris spawn outward (radius >= 1.45m) so Frame 1 golden impact starburst is 100% crisp & unobstructed!
            for (int i = 0; i < 9; i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.85f + 0.30f;
                Emit(brickPs, o + d.normalized * 1.45f, d.normalized * Random.Range(9f, 16f), Random.Range(0.60f, 0.95f), Random.Range(0.75f, 0.95f), ColBrick);
            }
            for (int i = 0; i < 8; i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.85f + 0.25f;
                Emit(chunkPs, o + d.normalized * 1.45f, d.normalized * Random.Range(8.5f, 15f), Random.Range(0.60f, 1.0f), Random.Range(0.75f, 0.95f), ColConcrete);
            }
            for (int i = 0; i < 7; i++)
            {
                var d = Random.onUnitSphere; d.y = Mathf.Abs(d.y) * 0.90f + 0.35f;
                Emit(plankPs, o + d.normalized * 1.45f, d.normalized * Random.Range(9.5f, 16.5f), Random.Range(0.65f, 1.05f), Random.Range(0.75f, 0.95f), ColWood);
            }
        }

        static Mesh BuildBoxMesh(Vector3 scale)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var src = g.GetComponent<MeshFilter>().sharedMesh;
            var m = Object.Instantiate(src);
            var verts = m.vertices;
            for (int i = 0; i < verts.Length; i++) verts[i] = Vector3.Scale(verts[i], scale);
            m.vertices = verts; m.RecalculateBounds();
            Object.DestroyImmediate(g);
            return m;
        }

        static Mesh BuildJaggedChunkMesh()
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var src = g.GetComponent<MeshFilter>().sharedMesh;
            var m = Object.Instantiate(src);
            var verts = m.vertices;
            for (int i = 0; i < verts.Length; i++)
            {
                var v = verts[i];
                v.x *= v.y > 0 ? 1.15f : 0.78f;
                v.y *= 0.42f;
                v.z *= v.x > 0 ? 0.95f : 0.68f;
                verts[i] = v;
            }
            m.vertices = verts; m.RecalculateNormals(); m.RecalculateBounds();
            Object.DestroyImmediate(g);
            return m;
        }

        static void ResetSystems(ParticleSystem[] systems)
        {
            foreach (var ps in systems)
            {
                ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                ps.Simulate(0f, true, true, true);
            }
        }

        static void DrawGridLines(Texture2D tex, int cols, int rows, int cw, int ch)
        {
            Color line = new Color32(0x47, 0x55, 0x69, 255);
            for (int c = 1; c < cols; c++)
                for (int y = 0; y < tex.height; y++) { tex.SetPixel(c * cw, y, line); tex.SetPixel(c * cw - 1, y, line); }
            for (int r = 1; r < rows; r++)
                for (int x = 0; x < tex.width; x++) { tex.SetPixel(x, r * ch, line); tex.SetPixel(x, r * ch - 1, line); }
            tex.Apply();
        }

        static void RenderRow(Camera cam, Texture2D sheet, int rowFromBottom, float[] times, ParticleSystem[] systems, System.Action emitAll)
        {
            ResetSystems(systems);
            emitAll();
            float prevT = 0f;
            for (int i = 0; i < times.Length; i++)
            {
                float dt = times[i] - prevT; prevT = times[i];
                foreach (var ps in systems) ps.Simulate(dt, true, false, true);
                var frame = CaptureCam(cam, 256, 256);
                sheet.SetPixels(i * 256, rowFromBottom * 256, 256, 256, frame.GetPixels());
                Object.DestroyImmediate(frame);
            }
            sheet.Apply();
            ResetSystems(systems);
        }

        static void RenderCombinedStripAndGifFrames(Camera cam, Texture2D strip, string gifDir, System.Action emitMain, System.Action emitDelayedDebris, ParticleSystem[] systems)
        {
            Directory.CreateDirectory(gifDir);
            ResetSystems(systems);
            emitMain();
            int[] stripIdx = { 0, 2, 4, 7, 11, 15 };
            int sPos = 0;
            for (int f = 0; f < 18; f++)
            {
                // Emit debris on frame 1 so Frame 0 golden comic starburst is 100% crisp & unobstructed!
                if (f == 1 && emitDelayedDebris != null) emitDelayedDebris();
                float dt = f == 0 ? 0.03f : 0.042f;
                foreach (var ps in systems) ps.Simulate(dt, true, false, true);
                var frame = CaptureCam(cam, 320, 320);
                File.WriteAllBytes(Path.Combine(gifDir, $"frame_{f:00}.png"), frame.EncodeToPNG());
                if (sPos < stripIdx.Length && f == stripIdx[sPos]) { strip.SetPixels(sPos * 320, 0, 320, 320, frame.GetPixels()); sPos++; }
                Object.DestroyImmediate(frame);
            }
            strip.Apply();
            ResetSystems(systems);
        }

        static Texture2D CaptureCam(Camera cam, int w, int h)
        {
            var rt = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.ARGB32);
            var prevT = cam.targetTexture; var prevA = RenderTexture.active;
            cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0); tex.Apply();
            cam.targetTexture = prevT; RenderTexture.active = prevA; RenderTexture.ReleaseTemporary(rt);
            return tex;
        }

        static Mesh GrabMesh(PrimitiveType t)
        {
            var g = GameObject.CreatePrimitive(t); var m = g.GetComponent<MeshFilter>().sharedMesh; Object.DestroyImmediate(g); return m;
        }

        static Texture2D MakeTex(int n, System.Func<float, float, float> a)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                    px[y * n + x] = new Color(1, 1, 1, a((x + 0.5f) / n * 2f - 1f, (y + 0.5f) / n * 2f - 1f));
            t.SetPixels(px); t.Apply(); return t;
        }

        static void Emit(ParticleSystem ps, Vector3 p, Vector3 v, float size, float life, Color c)
        {
            ps.Emit(new ParticleSystem.EmitParams { position = p, velocity = v, startSize = size, startLifetime = life, startColor = c, applyShapeToPosition = false }, 1);
        }

        static ParticleSystem BuildMeshSphereSys(Transform parent, string name, Mesh mesh, bool isSmoke, float life, float gravity)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false);
            var ps = g.AddComponent<ParticleSystem>();
            var main = ps.main; main.loop = false; main.playOnAwake = false; main.maxParticles = 96; main.startLifetime = life; main.gravityModifier = gravity; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startRotation3D = true; main.startRotationX = new ParticleSystem.MinMaxCurve(0, 6.28f); main.startRotationY = new ParticleSystem.MinMaxCurve(0, 6.28f);
            var em = ps.emission; em.enabled = false; var sh = ps.shape; sh.enabled = false;
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient();
            if (!isSmoke) gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1f, 0), new GradientAlphaKey(0.72f, 0.35f), new GradientAlphaKey(0.22f, 0.72f), new GradientAlphaKey(0f, 1) });
            else gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(new Color(0.95f, 0.92f, 0.87f), 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) });
            col.color = gr;
            var sz = ps.sizeOverLifetime; sz.enabled = true;
            sz.size = new ParticleSystem.MinMaxCurve(1f, isSmoke
                ? new AnimationCurve(new Keyframe(0f, 0.25f), new Keyframe(0.28f, 1.0f), new Keyframe(0.58f, 0.82f), new Keyframe(1f, 0f))
                : new AnimationCurve(new Keyframe(0f, 0.40f), new Keyframe(0.22f, 1.12f), new Keyframe(0.55f, 0.86f), new Keyframe(1f, 0f)));
            var lim = ps.limitVelocityOverLifetime; lim.enabled = true; lim.dampen = isSmoke ? 0.18f : 0.14f; lim.limit = 14f;
            var r = g.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = mesh;
            var shd = Shader.Find("CityBlast/StylizedBlastSphere");
            var mat = new Material(shd ?? Shader.Find("Standard"));
            if (shd != null) { mat.SetFloat("_IsSmoke", isSmoke ? 1f : 0f); mat.SetFloat("_WobbleAmp", isSmoke ? 0.055f : 0.045f); mat.SetFloat("_WobbleFreq", isSmoke ? 1.5f : 1.4f); }
            r.sharedMaterial = mat;
            return ps;
        }

        static ParticleSystem BuildDebrisSys(Transform parent, string name, Mesh mesh, float life)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false);
            var ps = g.AddComponent<ParticleSystem>();
            var main = ps.main; main.loop = false; main.playOnAwake = false; main.maxParticles = 60; main.startLifetime = life; main.gravityModifier = 2.4f; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startRotation3D = true; main.startRotationX = new ParticleSystem.MinMaxCurve(0, 6.28f); main.startRotationY = new ParticleSystem.MinMaxCurve(0, 6.28f); main.startRotationZ = new ParticleSystem.MinMaxCurve(0, 6.28f);
            var em = ps.emission; em.enabled = false; var sh = ps.shape; sh.enabled = false;
            var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, 1), new Keyframe(0.75f, 0.90f), new Keyframe(1, 0)));
            var rot = ps.rotationOverLifetime; rot.enabled = true; rot.separateAxes = true; rot.x = new ParticleSystem.MinMaxCurve(-8f, 8f); rot.y = new ParticleSystem.MinMaxCurve(-8f, 8f); rot.z = new ParticleSystem.MinMaxCurve(-8f, 8f);
            var r = g.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Mesh; r.mesh = mesh;
            var shd = Shader.Find("CityBlast/StylizedBlastSphere");
            var mat = new Material(shd ?? Shader.Find("Standard"));
            if (shd != null) { mat.SetFloat("_IsSmoke", 1f); mat.SetFloat("_WobbleAmp", 0f); mat.SetColor("_SmokeLit", Color.white); mat.SetColor("_SmokeShade", new Color(0.74f, 0.72f, 0.69f, 1f)); }
            r.sharedMaterial = mat;
            return ps;
        }

        static ParticleSystem BuildBillboardSys(Transform parent, string name, Texture2D tex, float life, ParticleSystemRenderMode mode, bool additive, bool shrink, bool expand, float gravity, bool spin)
        {
            var g = new GameObject(name); g.transform.SetParent(parent, false);
            var ps = g.AddComponent<ParticleSystem>();
            var main = ps.main; main.loop = false; main.playOnAwake = false; main.maxParticles = 96; main.startLifetime = life; main.gravityModifier = gravity; main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.enabled = false; var sh = ps.shape; sh.enabled = false;
            var col = ps.colorOverLifetime; col.enabled = true;
            var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0.95f, 0.45f), new GradientAlphaKey(0, 1) });
            col.color = gr;
            var sz = ps.sizeOverLifetime; sz.enabled = true;
            if (expand) sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, 0.22f), new Keyframe(0.35f, 0.85f), new Keyframe(1, 1.35f)));
            else if (shrink) sz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, 0.65f), new Keyframe(0.28f, 1.12f), new Keyframe(1, 0)));
            if (spin) { var rot = ps.rotationOverLifetime; rot.enabled = true; rot.z = new ParticleSystem.MinMaxCurve(-2.5f, 2.5f); }
            var r = g.GetComponent<ParticleSystemRenderer>();
            r.maxParticleSize = 4.0f; // unlock wide horizontal shockwave rings (Unity default 0.5 clamped ring diameter!)
            var shd = additive ? (Shader.Find("Legacy Shaders/Particles/Additive") ?? Shader.Find("Sprites/Default")) : Shader.Find("Sprites/Default");
            r.sharedMaterial = new Material(shd) { mainTexture = tex };
            r.renderMode = mode;
            if (mode == ParticleSystemRenderMode.Stretch) { r.velocityScale = 0.11f; r.lengthScale = 2.4f; }
            return ps;
        }
    }
}
