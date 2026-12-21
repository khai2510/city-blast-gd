// U-115b: Standalone Editor-only Unity 3D Icon Studio (ZERO runtime / scene / level / save edits).
// Renders real City Blast 3D architecture (HybridCasualToy + WindowGlass + tx-* textures + soft sun shadows +
// live Sim PhysX joint collapse + real Fx fireball/sparks/debris chunks + real 3D yellow lattice tower crane +
// real 3D TNT bundle) into 1024x1024 MSAA 8x frames, composites the exact Home U-113b CITY BLAST! wordmark
// (stripping only detached side sparkles/confetti), exports 24-bit RGB (no alpha) 1024/180/120/60 PNGs +
// 512x512 animated GIF frame sequence + mobile-ready compare.jpg (<1 MB).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace CityBlast.EditorTools
{
    public static class IconV5bStudio
    {
        public static bool IsRunning { get; private set; }
        public static string LastSummary { get; private set; } = "";
        public static string LastError { get; private set; } = "";

        static StudioRunner s_runner;

        [MenuItem("CityBlast/Icon Studio (U-115b)/Capture 3D Shoots (Play Mode)")]
        public static void CaptureDefaultMenu()
        {
            string repoRoot = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", ".."));
            string outDir = Path.Combine(repoRoot, "unity", ".loop", "run", "store-u115", "icons-v5b", "raw");
            StartCapture(outDir);
        }

        public static string StartCapture(string outDir)
        {
            if (!Application.isPlaying)
            {
                LastError = "IconV5bStudio requires Play Mode so Sim + Fx + GPU-instanced debris render live.";
                return "ERR: " + LastError;
            }
            if (IsRunning) return "BUSY";

            Directory.CreateDirectory(outDir);
            IsRunning = true;
            LastError = "";
            LastSummary = "RUNNING";

            var go = new GameObject("__IconV5bStudioRunner__");
            go.hideFlags = HideFlags.DontSave;
            s_runner = go.AddComponent<StudioRunner>();
            s_runner.Begin(outDir);
            return "STARTED -> " + outDir;
        }

        public static string GetStatus()
        {
            return IsRunning ? "RUNNING: " + LastSummary : (string.IsNullOrEmpty(LastError) ? "DONE: " + LastSummary : "ERR: " + LastError);
        }

        // Composite final 24-bit RGB (no alpha) 1024/180/120/60 icons + compare.jpg from captured raw frames.
        public static string CompositePack(
            string rawOpt1Png,
            string rawOpt2Png,
            string rawOpt3Png,
            string oldV5Png,
            string outIconsDir,
            string compareJpgPath,
            float logoWidthFrac1 = 0.84f,
            float logoBottomFrac1 = 0.035f,
            float logoWidthFrac2 = 0.82f,
            float logoBottomFrac2 = 0.035f,
            float logoWidthFrac3 = 0.84f,
            float logoBottomFrac3 = 0.035f)
        {
            Directory.CreateDirectory(outIconsDir);
            string cmpDir = Path.GetDirectoryName(compareJpgPath);
            if (!string.IsNullOrEmpty(cmpDir)) Directory.CreateDirectory(cmpDir);

            string logoPath = Path.Combine(Application.dataPath, "Resources", "UI", "logo-city-blast.png");
            if (!File.Exists(logoPath)) return "ERR: missing logo-city-blast.png at " + logoPath;

            var cleanLogo = LoadCleanedLogo(logoPath);
            var inputs = new[]
            {
                new { raw = rawOpt1Png, slug = "icon-v5b-1-faithful", wf = logoWidthFrac1, bf = logoBottomFrac1, label = "v5b-1: 3D Cluster" },
                new { raw = rawOpt2Png, slug = "icon-v5b-2-closeup",  wf = logoWidthFrac2, bf = logoBottomFrac2, label = "v5b-2: 3D Action" },
                new { raw = rawOpt3Png, slug = "icon-v5b-3-gameplay", wf = logoWidthFrac3, bf = logoBottomFrac3, label = "v5b-3: 3D Level" }
            };

            var finals = new List<Texture2D>();
            try
            {
                foreach (var it in inputs)
                {
                    if (!File.Exists(it.raw)) return "ERR: missing raw frame " + it.raw;
                    var rawTex = LoadPng(it.raw);
                    var comp = CompositeIcon1024(rawTex, cleanLogo, it.wf, it.bf);
                    UnityEngine.Object.DestroyImmediate(rawTex);

                    SaveRgb24Png(comp, Path.Combine(outIconsDir, it.slug + "-1024.png"));
                    int[] sizes = { 180, 120, 60 };
                    foreach (int sz in sizes)
                    {
                        var small = DownsampleRgb24(comp, sz, sz);
                        SaveRgb24Png(small, Path.Combine(outIconsDir, it.slug + "-" + sz + ".png"));
                        UnityEngine.Object.DestroyImmediate(small);
                    }
                    finals.Add(comp);
                }

                // Build mobile-friendly comparison sheet (Old v5 vs 3 new real Unity 3D options + 180/60 previews)
                Texture2D oldTex = File.Exists(oldV5Png) ? LoadPng(oldV5Png) : null;
                var sheet = BuildCompareSheet(oldTex, finals);
                byte[] jpg = sheet.EncodeToJPG(88);
                if (jpg.Length > 980 * 1024) jpg = sheet.EncodeToJPG(78);
                File.WriteAllBytes(compareJpgPath, jpg);
                int kb = Mathf.RoundToInt(jpg.Length / 1024f);
                if (oldTex != null) UnityEngine.Object.DestroyImmediate(oldTex);
                UnityEngine.Object.DestroyImmediate(sheet);

                return $"OK: 3 options x 4 sizes exported -> {outIconsDir}; compare.jpg ({kb} KB) -> {compareJpgPath}";
            }
            finally
            {
                if (cleanLogo != null) UnityEngine.Object.DestroyImmediate(cleanLogo);
                foreach (var t in finals) if (t != null) UnityEngine.Object.DestroyImmediate(t);
            }
        }

        // Composite the cleaned Home logo onto an entire folder of captured 512x512 raw GIF frames.
        public static string CompositeGifFrames(string rawFramesDir, string outFramesDir, float logoWidthFrac = 0.82f, float logoBottomFrac = 0.035f)
        {
            if (!Directory.Exists(rawFramesDir)) return "ERR: missing " + rawFramesDir;
            Directory.CreateDirectory(outFramesDir);
            string logoPath = Path.Combine(Application.dataPath, "Resources", "UI", "logo-city-blast.png");
            if (!File.Exists(logoPath)) return "ERR: missing logo-city-blast.png";

            var cleanLogo = LoadCleanedLogo(logoPath);
            int count = 0;
            try
            {
                var files = Directory.GetFiles(rawFramesDir, "frame_*.png");
                Array.Sort(files, StringComparer.Ordinal);
                foreach (var f in files)
                {
                    var raw = LoadPng(f);
                    var comp = CompositeIconSized(raw, cleanLogo, raw.width, raw.height, logoWidthFrac, logoBottomFrac);
                    UnityEngine.Object.DestroyImmediate(raw);
                    SaveRgb24Png(comp, Path.Combine(outFramesDir, Path.GetFileName(f)));
                    UnityEngine.Object.DestroyImmediate(comp);
                    count++;
                }
                return $"OK: composited {count} GIF frames -> {outFramesDir}";
            }
            finally
            {
                if (cleanLogo != null) UnityEngine.Object.DestroyImmediate(cleanLogo);
            }
        }

        // ------------------------------------------------------------------ Live Unity 3D Play-Mode Runner
        class StudioRunner : MonoBehaviour
        {
            string outDir;
            readonly List<UnityEngine.Object> ownedAssets = new List<UnityEngine.Object>();

            public void Begin(string dir)
            {
                outDir = dir;
                StartCoroutine(RunAllShoots());
            }

            IEnumerator RunAllShoots()
            {
                // Save current world state so we leave the game 100% untouched
                SimulationMode prevSimMode = Physics.simulationMode;
                int prevCaptureFramerate = Time.captureFramerate;
                bool prevFog = RenderSettings.fog;
                Color prevFogCol = RenderSettings.fogColor;
                float prevShadowDist = QualitySettings.shadowDistance;
                int prevShadowCascades = QualitySettings.shadowCascades;
                ShadowResolution prevShadowRes = QualitySettings.shadowResolution;
                bool prevReduceMotion = Fx.I != null && Fx.I.reduceMotion;

                Light sun = null;
                Quaternion prevSunRot = Quaternion.identity;
                float prevSunInt = 1.18f;
                Color prevSunCol = Color.white;

                GameObject backdropRoot = GameObject.Find("CityBackdrop");
                GameObject lawnGo = GameObject.Find("Lawn");
                bool prevBackdropActive = backdropRoot != null && backdropRoot.activeSelf;
                bool prevLawnActive = lawnGo != null && lawnGo.activeSelf;
                var hiddenLevelRoots = new List<GameObject>();
                foreach (var rootGo in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    if (rootGo != null && rootGo.activeSelf && rootGo.name.StartsWith("Level ", StringComparison.Ordinal))
                    {
                        rootGo.SetActive(false);
                        hiddenLevelRoots.Add(rootGo);
                    }
                }

                var stageRoot = new GameObject("__IconV5bStudioStage__");
                stageRoot.hideFlags = HideFlags.DontSave;

                RenderTexture rt1024 = null;
                RenderTexture rt1024B = null;
                RenderTexture rt512 = null;

                try
                {
                    // Lock Unity deltaTime to exact 1/24s so Fx particles, Debris & GIF frames never jump on PNG saves
                    Time.captureFramerate = 24;

                    var sunGo = GameObject.Find("Sun");
                    if (sunGo != null) sun = sunGo.GetComponent<Light>();
                    if (sun != null)
                    {
                        prevSunRot = sun.transform.rotation;
                        prevSunInt = sun.intensity;
                        prevSunCol = sun.color;
                        // Shine from upper-left-front onto -Z front facades when camera looks toward +Z
                        sun.transform.rotation = Quaternion.Euler(38f, 32f, 0f);
                        sun.intensity = 1.28f;
                        sun.color = new Color32(0xFF, 0xF1, 0xD2, 255);
                    }

                    if (backdropRoot != null) backdropRoot.SetActive(false);
                    if (lawnGo != null) lawnGo.SetActive(false);
                    RenderSettings.fog = false;
                    QualitySettings.shadowDistance = 95f;
                    QualitySettings.shadowCascades = 2;
                    QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
                    if (Fx.I != null) { Fx.I.reduceMotion = false; Fx.I.Clear(); }

                    rt1024 = new RenderTexture(1024, 1024, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                    rt1024.antiAliasing = 8;
                    rt1024.Create();

                    rt1024B = new RenderTexture(1024, 1024, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                    rt1024B.antiAliasing = 8;
                    rt1024B.Create();

                    rt512 = new RenderTexture(512, 512, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                    rt512.antiAliasing = 4;
                    rt512.Create();

                    // Build clean sunlit sky backdrop dome (pure App Store azure gradient, ZERO AI stars/clutter)
                    BuildSkyDome(stageRoot.transform);

                    // ---------------- SHOOT A: Custom 4-Building Urban Cluster (v5 faithful + dramatic close-up + GIF)
                    LastSummary = "Shoot A (4-building urban cluster + 3D crane + live PhysX)";
                    yield return StartCoroutine(RunUrbanClusterShoot(stageRoot.transform, rt1024, rt1024B, rt512));

                    // ---------------- SHOOT B: Real In-Game Level L13 Deco Steps + 3D Tower Crane
                    LastSummary = "Shoot B (Real L13 Deco Steps + 3D crane + live PhysX)";
                    yield return StartCoroutine(RunRealLevelShoot(stageRoot.transform, rt1024, 13));

                    LastSummary = "All shoots captured cleanly -> " + outDir;
                }
                catch (Exception ex)
                {
                    LastError = ex.ToString();
                    Debug.LogError("[IconV5bStudio] " + ex);
                }
                finally
                {
                    if (Fx.I != null) { Fx.I.Clear(); Fx.I.reduceMotion = prevReduceMotion; }
                    if (rt1024 != null) { rt1024.Release(); Destroy(rt1024); }
                    if (rt1024B != null) { rt1024B.Release(); Destroy(rt1024B); }
                    if (rt512 != null) { rt512.Release(); Destroy(rt512); }
                    if (stageRoot != null) Destroy(stageRoot);
                    foreach (var o in ownedAssets) if (o != null) Destroy(o);
                    ownedAssets.Clear();

                    Physics.simulationMode = prevSimMode;
                    Time.captureFramerate = prevCaptureFramerate;
                    RenderSettings.fog = prevFog;
                    RenderSettings.fogColor = prevFogCol;
                    QualitySettings.shadowDistance = prevShadowDist;
                    QualitySettings.shadowCascades = prevShadowCascades;
                    QualitySettings.shadowResolution = prevShadowRes;
                    if (sun != null)
                    {
                        sun.transform.rotation = prevSunRot;
                        sun.intensity = prevSunInt;
                        sun.color = prevSunCol;
                    }
                    if (backdropRoot != null) backdropRoot.SetActive(prevBackdropActive);
                    if (lawnGo != null) lawnGo.SetActive(prevLawnActive);
                    foreach (var rootGo in hiddenLevelRoots) if (rootGo != null) rootGo.SetActive(true);

                    IsRunning = false;
                    Destroy(gameObject);
                }
            }

            IEnumerator RunUrbanClusterShoot(Transform stageRoot, RenderTexture rt1024, RenderTexture rt1024B, RenderTexture rt512)
            {
                var shootGo = new GameObject("ShootA_Cluster");
                shootGo.transform.SetParent(stageRoot, false);

                var sim = shootGo.AddComponent<Sim>();
                sim.maxSteps = 4;
                var debris = new Debris();
                sim.onBoom = (o, r) => debris.Spall(sim, o, r);
                sim.onFail = (b, cause) =>
                {
                    if (b.frag || Fx.I == null) return;
                    debris.Shatter(b, cause, b.def.glass ? "glass" : "thud", new Vector3(-0.3f, 2.2f, -0.4f), true);
                    Fx.I.OnBlockFracture(b, new Vector3(-0.3f, 2.2f, -0.4f), 1.35f, cause);
                    Fx.I.Break(b.P, b.color, cause == "impact");
                };
                sim.onLand = (b) =>
                {
                    if (Fx.I != null) Fx.I.Landing(b.P);
                    debris.Knock(b, "thud");
                };

                var L = BuildUrbanClusterLevelData();
                sim.Build(L, BondMode.Spring);

                // Attach real architectural WindowGlass panes + cornices + rooftops to the Sim members
                var glassMatDark = MakeWindowGlassMat(new Color32(0x28, 0x52, 0x6E, 255), false);
                var glassMatTeal = MakeWindowGlassMat(new Color32(0x32, 0xB0, 0xDA, 255), true);
                var trimMatCream = MakeToyMat("tx-concrete", new Color32(0xF3, 0xE8, 0xD6, 255), 0.14f, 0.18f);
                var trimMatDark  = MakeToyMat("tx-stone",    new Color32(0x46, 0x55, 0x66, 255), 0.08f, 0.14f);
                var woodDoorMat  = MakeToyMat("tx-wood",     new Color32(0xA4, 0x61, 0x30, 255), 0.12f, 0.10f);
                var steelTrimMat = MakeToyMat("tx-steel",    new Color32(0x28, 0x90, 0xB4, 255), 0.24f, 0.22f);

                DressClusterArchitecture(sim, glassMatDark, glassMatTeal, trimMatCream, trimMatDark, woodDoorMat, steelTrimMat);

                // Subtle rounded street-pad plinth beneath buildings so base looks grounded and sunlit (no floating void!)
                BuildUrbanBasePlinth(shootGo.transform);

                // Real 3D yellow lattice tower crane behind upper-right shoulder (+X right, +Z behind, looking along +Z)
                var craneHookPivot = Build3DCrane(shootGo.transform, new Vector3(5.8f, 0f, 4.6f), 22f, 1.02f, glassMatTeal);

                // Real 3D TNT bundle mounted visibly on the front-lower corner (-Z front) of the hero brick building
                var tntGo = Build3DTntBundle(shootGo.transform, new Vector3(-1.35f, 2.35f, -2.55f), Quaternion.Euler(-6f, 14f, -8f), 1.45f);

                // Warm explosion point light in front (-Z) so real 3D building walls catch orange fireball bounce
                var boomLightGo = new GameObject("BoomBounceLight");
                boomLightGo.transform.SetParent(shootGo.transform, false);
                boomLightGo.transform.position = new Vector3(-0.3f, 4.2f, -2.8f);
                var boomLight = boomLightGo.AddComponent<Light>();
                boomLight.type = LightType.Point;
                boomLight.color = new Color32(0xFF, 0x9E, 0x2E, 255);
                boomLight.range = 32f;
                boomLight.intensity = 0f;

                // Camera A1: Faithful v5 Hero 3/4 Composition (looking along +Z so -X=Left, +X=Right; buildings+crane in upper 66%, lower 34% clean for CITY BLAST! logo)
                var camA1 = MakeIconCamera(shootGo.transform, "CamA1_Faithful",
                    new Vector3(1.1f, 6.2f, -38.5f),
                    new Vector3(0.25f, 6.0f, 0.4f),
                    38f, rt1024);

                // Camera A2: Dramatic Low-Angle Action Close-Up (tighter, steeper upward hero angle!)
                var camA2 = MakeIconCamera(shootGo.transform, "CamA2_Closeup",
                    new Vector3(-5.4f, 5.2f, -31.5f),
                    new Vector3(0.45f, 6.2f, 0.3f),
                    42f, rt1024B);
                camA2.enabled = false;

                // Camera GIF: 512x512 smooth continuous animation camera (matches CamA1)
                var camGif = MakeIconCamera(shootGo.transform, "CamGif",
                    new Vector3(1.1f, 6.2f, -38.5f),
                    new Vector3(0.25f, 6.0f, 0.4f),
                    38f, rt512);
                camGif.enabled = false;

                string dirA1 = Path.Combine(outDir, "opt1_faithful");
                string dirA2 = Path.Combine(outDir, "opt2_closeup");
                string dirGif = Path.Combine(outDir, "gif_raw");
                Directory.CreateDirectory(dirA1);
                Directory.CreateDirectory(dirA2);
                Directory.CreateDirectory(dirGif);

                // Warm up 2 frames so shadows & shaders settle cleanly
                yield return null;
                yield return new WaitForEndOfFrame();

                float dt = 1f / 24f;
                int totalFrames = 56; // 2.33 s @ 24 fps
                int blastFrame = 8;   // 0.33 s intact + sparking TNT -> BOOM!
                int secondBlastFrame = 12;
                HashSet<int> hiResFrames = new HashSet<int> { 0, 10, 12, 14, 16, 18, 21, 24, 28, 34 };

                for (int f = 0; f < totalFrames; f++)
                {
                    // Gentle natural crane load sway
                    if (craneHookPivot != null)
                        craneHookPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(f * 0.19f) * 3.5f);

                    if (f < blastFrame && Fx.I != null && tntGo != null)
                    {
                        Fx.I.Fuse(tntGo.transform.position + new Vector3(0.15f, 0.72f, 0.1f));
                    }

                    if (f == blastFrame)
                    {
                        if (tntGo != null) tntGo.SetActive(false);
                        sim.WakeTarget();
                        Vector3 b1 = new Vector3(-0.35f, 2.3f, -0.6f);
                        Vector3 b2 = new Vector3(-1.25f, 3.8f, -1.1f);
                        sim.Blast(b1);
                        sim.Blast(b2);
                        // Add a clean outward demolition split so Brick tower tilts left and Teal tower tilts right!
                        ApplyIconSplitImpulse(sim);

                        if (Fx.I != null)
                        {
                            Fx.I.Blast(b1, 5.6f, 1, new Color32(0xD6, 0x6A, 0x42, 255), 1.45f);
                            Fx.I.Blast(b2, 4.8f, 2, new Color32(0xE8, 0xB8, 0x7A, 255), 1.25f);
                        }
                        boomLight.intensity = 10.5f;
                    }
                    else if (f == secondBlastFrame)
                    {
                        Vector3 b3 = new Vector3(1.15f, 4.8f, -0.7f);
                        sim.Blast(b3);
                        if (Fx.I != null)
                            Fx.I.Blast(b3, 4.8f, 2, new Color32(0x64, 0xB8, 0xD2, 255), 1.2f);
                        boomLight.intensity = Mathf.Max(boomLight.intensity, 8.5f);
                    }

                    if (f >= blastFrame)
                    {
                        sim.Tick(dt);
                        debris.Tick(dt);
                        boomLight.intensity = Mathf.MoveTowards(boomLight.intensity, 0f, dt * 11f);
                    }

                    // Render Debris chips into current frame
                    debris.Draw();

                    // Capture 512x512 GIF frame every step; capture BOTH 1024 cameras simultaneously on key frames!
                    bool hi = hiResFrames.Contains(f);
                    camA1.enabled = hi;
                    camA2.enabled = hi;
                    camGif.enabled = true;

                    yield return new WaitForEndOfFrame();

                    SaveRT(rt512, Path.Combine(dirGif, $"frame_{f:000}.png"));
                    if (hi)
                    {
                        SaveRT(rt1024, Path.Combine(dirA1, $"f{f:000}.png"));
                        SaveRT(rt1024B, Path.Combine(dirA2, $"f{f:000}.png"));
                    }
                }

                debris.Clear();
                sim.Clear();
                if (Fx.I != null) Fx.I.Clear();
                Destroy(shootGo);
            }

            IEnumerator RunRealLevelShoot(Transform stageRoot, RenderTexture rt1024, int slot)
            {
                var shootGo = new GameObject("ShootB_RealLevel");
                shootGo.transform.SetParent(stageRoot, false);

                var L = LevelData.Load(slot);
                if (L == null) { Destroy(shootGo); yield break; }

                var sim = shootGo.AddComponent<Sim>();
                sim.maxSteps = 4;
                var debris = new Debris();
                sim.onBoom = (o, r) => debris.Spall(sim, o, r);
                sim.onFail = (b, cause) =>
                {
                    if (b.frag || Fx.I == null) return;
                    debris.Shatter(b, cause, b.def.glass ? "glass" : "thud", L.plan.Count > 0 ? L.plan[0].Value : b.P, true);
                    Fx.I.OnBlockFracture(b, L.plan.Count > 0 ? L.plan[0].Value : b.P, 1.3f, cause);
                    Fx.I.Break(b.P, b.color, cause == "impact");
                };
                sim.onLand = (b) =>
                {
                    if (Fx.I != null) Fx.I.Landing(b.P);
                    debris.Knock(b, "thud");
                };

                sim.Build(L, BondMode.Spring);

                // Apply real CityBackdrop architectural material & WindowGlass polish via reflection (zero edits to CityBackdrop.cs)
                var cb = UnityEngine.Object.FindFirstObjectByType<CityBackdrop>();
                if (cb != null)
                {
                    var mi = typeof(CityBackdrop).GetMethod("SkinLevelMaterials", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                    if (mi != null) mi.Invoke(cb, new object[] { sim });
                }

                // Compute bounding box of target blocks to frame the real level crisply in the upper 66% of the square icon
                Bounds bnd = new Bounds(Vector3.zero, Vector3.one);
                bool hasBnd = false;
                foreach (var m in sim.blocks)
                {
                    if (m.anchor || m.prop) continue;
                    var mb = new Bounds(m.P, m.half * 2f);
                    if (!hasBnd) { bnd = mb; hasBnd = true; } else bnd.Encapsulate(mb);
                }

                // Ground plinth sized to real level footprint
                var plinthMat = MakeToyMat("tx-concrete", new Color32(0xE8, 0xD2, 0xA8, 255), 0.05f, 0.08f);
                var plinth = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(plinth.GetComponent<Collider>());
                plinth.transform.SetParent(shootGo.transform, false);
                float pr = Mathf.Max(bnd.extents.x, bnd.extents.z) + 3.2f;
                plinth.transform.position = new Vector3(bnd.center.x, -0.35f, bnd.center.z);
                plinth.transform.localScale = new Vector3(pr * 2f, 0.35f, pr * 2f);
                plinth.GetComponent<MeshRenderer>().sharedMaterial = plinthMat;

                // Place our real 3D tower crane cleanly behind upper-right relative to the camera view
                float yawRad = (L.yawDeg - 42f) * Mathf.Deg2Rad;
                Vector3 camDir = new Vector3(Mathf.Sin(yawRad), 0f, Mathf.Cos(yawRad)).normalized;
                Vector3 camRight = Vector3.Cross(Vector3.up, camDir).normalized;
                Vector3 cranePos = new Vector3(bnd.center.x, 0f, bnd.center.z) + camRight * (bnd.extents.magnitude * 0.58f) - camDir * (bnd.extents.magnitude * 0.42f);
                var glassMatTeal = MakeWindowGlassMat(new Color32(0x32, 0xB0, 0xDA, 255), true);
                Build3DCrane(shootGo.transform, cranePos, -L.yawDeg + 22f, Mathf.Clamp(bnd.size.y / 14f, 0.9f, 1.45f), glassMatTeal);

                float dist = Mathf.Max(bnd.size.y * 1.45f, bnd.extents.magnitude * 2.15f);
                Vector3 lookPt = new Vector3(bnd.center.x, bnd.center.y - bnd.size.y * 0.24f, bnd.center.z);
                Vector3 camPos = lookPt + camDir * dist + Vector3.up * (bnd.size.y * 0.34f);

                var camC = MakeIconCamera(shootGo.transform, "CamC_RealLevel", camPos, lookPt, 36f, rt1024);

                string dirC = Path.Combine(outDir, "opt3_gameplay");
                Directory.CreateDirectory(dirC);

                yield return null;
                yield return new WaitForEndOfFrame();

                float dt = 1f / 24f;
                HashSet<int> capFrames = new HashSet<int> { 0, 4, 8, 12, 16, 20, 25, 30, 36 };

                for (int f = 0; f <= 38; f++)
                {
                    if (f == 2)
                    {
                        sim.WakeTarget();
                        int nPlan = Mathf.Min(L.plan.Count, 4);
                        for (int i = 0; i < nPlan; i++)
                        {
                            Vector3 pt = L.plan[i].Value;
                            sim.Blast(pt);
                            if (Fx.I != null)
                                Fx.I.Blast(pt, L.tntRadius * 1.25f, 1, new Color32(0xD8, 0x7A, 0x48, 255), 1.25f);
                        }
                        if (nPlan == 0)
                        {
                            Vector3 pt = new Vector3(bnd.center.x, 2.2f, bnd.center.z);
                            sim.Blast(pt);
                            if (Fx.I != null) Fx.I.Blast(pt, 4.8f, 1, new Color32(0xD8, 0x7A, 0x48, 255), 1.3f);
                        }
                    }

                    if (f >= 2)
                    {
                        sim.Tick(dt);
                        debris.Tick(dt);
                    }
                    debris.Draw();

                    camC.enabled = capFrames.Contains(f);
                    yield return new WaitForEndOfFrame();
                    if (capFrames.Contains(f))
                        SaveRT(rt1024, Path.Combine(dirC, $"f{f:000}.png"));
                }

                debris.Clear();
                sim.Clear();
                if (Fx.I != null) Fx.I.Clear();
                Destroy(shootGo);
            }

            // ------------------------------------------------------------------ Procedural 4-Building Urban Cluster (Real Sim LevelData)
            LevelData BuildUrbanClusterLevelData()
            {
                var L = new LevelData
                {
                    slot = 99, name = "Icon Urban Cluster", target = 0.85f, keepMax = 0.05f, maxWaves = 99,
                    padR = 16f, gravity = 9.81f, dt = 1f / 60f, crushN = 3e6f, tiltMaxDeg = 25f,
                    standDrop = 1.2f, groundY = 1.5f, impactMin = 2.4f, impactBase = 3.2f, impactMul = 10f,
                    solverIt = 12, pgsIt = 4, maxFrag = 60, tntDmg = 340f, tntRadius = 5.4f, tntImp = 11000f
                };

                L.mats["brick"] = new MatDef { key = "brick", bond = "masonry", hp = 260f, density = 1400f, fric = 0.7f, rest = 0.08f, color = new Color32(0xD8, 0x56, 0x36, 255) };
                L.mats["glassTower"] = new MatDef { key = "steel_teal", bond = "steel", hp = 280f, density = 1200f, fric = 0.65f, rest = 0.08f, color = new Color32(0x28, 0x98, 0xBE, 255) };
                L.mats["sage"] = new MatDef { key = "concrete_sage", bond = "concrete", hp = 240f, density = 1300f, fric = 0.7f, rest = 0.08f, color = new Color32(0x5A, 0xA8, 0x86, 255) };
                L.mats["ochre"] = new MatDef { key = "brick_ochre", bond = "masonry", hp = 240f, density = 1350f, fric = 0.7f, rest = 0.08f, color = new Color32(0xE2, 0x96, 0x32, 255) };
                L.mats["roof"] = new MatDef { key = "stone_roof", bond = "concrete", hp = 220f, density = 1100f, fric = 0.7f, rest = 0.08f, color = new Color32(0xEA, 0xDF, 0xCC, 255) };

                // 1) Hero Left-Center Terracotta Brick Mid-Rise (6 storeys, x=-2.75, z=-0.45 facing -Z camera)
                AddStackedBuilding(L, "B_BRICK", "brick", new Color32(0xD8, 0x56, 0x36, 255),
                    new Vector3(-2.75f, 0f, -0.45f), 6, 4.1f, 3.8f, 1.85f, -18f);

                // 2) Hero Right-Center Teal Glass Skyscraper (7 storeys, x=+2.25, z=+0.35)
                AddStackedBuilding(L, "B_TEAL", "glassTower", new Color32(0x26, 0x96, 0xBC, 255),
                    new Vector3(2.25f, 0f, 0.35f), 7, 3.9f, 3.9f, 1.92f, 12f);

                // 3) Left Sage-Green Apartment (4 storeys, x=-6.45, z=-1.15)
                AddStackedBuilding(L, "B_SAGE", "sage", new Color32(0x58, 0xA6, 0x84, 255),
                    new Vector3(-6.45f, 0f, -1.15f), 4, 2.9f, 3.1f, 1.72f, -22f);

                // 4) Right Warm-Ochre Townhouse (4 storeys, x=+5.85, z=-1.05)
                AddStackedBuilding(L, "B_OCHRE", "ochre", new Color32(0xE0, 0x92, 0x2E, 255),
                    new Vector3(5.85f, 0f, -1.05f), 4, 2.9f, 3.1f, 1.72f, 18f);

                return L;
            }

            void AddStackedBuilding(LevelData L, string bid, string matKey, Color col, Vector3 basePos, int floors, float w, float d, float fh, float yawDeg)
            {
                Quaternion rot = Quaternion.Euler(0f, yawDeg, 0f);
                int prevIdx = -1;
                for (int fl = 0; fl < floors; fl++)
                {
                    int idx = L.blocks.Count;
                    float y = fl * fh + fh * 0.5f;
                    // Slight architectural setback on top floor of Teal tower
                    float scaleXZ = (bid == "B_TEAL" && fl == floors - 1) ? 0.76f : 1f;
                    Vector3 h = new Vector3(w * 0.5f * scaleXZ, fh * 0.5f, d * 0.5f * scaleXZ);
                    float vol = (h.x * 2f) * (h.y * 2f) * (h.z * 2f);
                    float mass = Mathf.Max(200f, vol * 160f);

                    L.blocks.Add(new BlockData
                    {
                        i = idx, floor = fl, key = matKey, bid = bid,
                        spawn = basePos + new Vector3(0f, y, 0f),
                        p = basePos + new Vector3(0f, y, 0f),
                        h = h, q = rot,
                        hp = fl == 0 ? 180f : 320f,
                        mass = mass,
                        color = col
                    });

                    if (prevIdx >= 0)
                    {
                        // Strong upper joints so upper storeys tilt coherently as recognizable architectural slabs before shattering!
                        float cap = (fl == 1) ? 9.5e4f : 4.2e5f;
                        L.links.Add(new LinkData
                        {
                            a = prevIdx, b = idx, n = 1, sign = 1,
                            a1 = new Vector3(0f, fh * 0.5f, 0f),
                            a2 = new Vector3(0f, -fh * 0.5f, 0f),
                            k = 2.4e6f, t = cap, s = cap, m = cap * 1.4f, c = cap * 4f
                        });
                    }
                    prevIdx = idx;
                }
            }

            void DressClusterArchitecture(Sim sim, Material glassDark, Material glassTeal, Material trimCream, Material trimDark, Material woodDoor, Material steelTrim)
            {
                foreach (var m in sim.blocks)
                {
                    if (m.go == null || m.d == null) continue;
                    string bid = m.d.bid ?? "";
                    Vector3 h = m.half;
                    Transform t = m.go.transform;
                    int fl = m.d.floor;

                    if (bid == "B_BRICK")
                    {
                        // Crisp warm brick texture override
                        if (m.mr != null) m.mr.sharedMaterial = MakeToyMat("tx-brick", new Color32(0xDE, 0x5A, 0x38, 255), 0.08f, 0.14f);
                        // Horizontal sandstone floor band / cornice
                        AddChildBox(t, "cornice", new Vector3(0f, h.y - 0.11f, 0f), new Vector3(h.x * 2.07f, 0.22f, h.z * 2.07f), trimCream, true);

                        if (fl == 0)
                        {
                            // Recessed timber doorway + stone surround on front (-Z) face
                            AddChildBox(t, "doorFrame", new Vector3(0f, -0.10f, -h.z - 0.04f), new Vector3(1.18f, 1.56f, 0.12f), trimCream, false);
                            AddChildBox(t, "door", new Vector3(0f, -0.15f, -h.z - 0.09f), new Vector3(0.88f, 1.38f, 0.08f), woodDoor, false);
                            AddWindowRow(t, h, 2, true, glassDark, trimCream, 0.64f, 0.92f, new[] { -1.28f, 1.28f });
                        }
                        else
                        {
                            AddWindowRow(t, h, 3, true, glassDark, trimCream, 0.66f, 0.96f, new[] { -1.25f, 0f, 1.25f });
                            AddWindowRow(t, h, 3, false, glassDark, trimCream, 0.64f, 0.96f, new[] { -1.12f, 0f, 1.12f });
                        }
                        if (Fx.I != null) Fx.I.RegisterWindowBlock(m, 6);

                        if (fl == 5)
                        {
                            // Heavy rooftop cornice + parapet + stairwell penthouse
                            AddChildBox(t, "topCornice", new Vector3(0f, h.y + 0.14f, 0f), new Vector3(h.x * 2.16f, 0.30f, h.z * 2.16f), trimCream, true);
                            AddChildBox(t, "penthouse", new Vector3(-0.45f, h.y + 0.68f, -0.35f), new Vector3(1.85f, 0.85f, 1.65f), trimDark, true);
                            AddChildBox(t, "acUnit", new Vector3(1.05f, h.y + 0.50f, 0.55f), new Vector3(0.85f, 0.52f, 0.72f), trimCream, true);
                        }
                    }
                    else if (bid == "B_TEAL")
                    {
                        if (m.mr != null) m.mr.sharedMaterial = steelTrim;
                        // Tall curtain-wall glass strips wrapped cleanly on front (+Z) and left (-X) faces
                        AddCurtainWall(t, h, glassTeal, trimCream, fl == 6);
                        if (Fx.I != null) Fx.I.RegisterWindowBlock(m, 8);

                        if (fl == 6)
                        {
                            // Stepped Art-Deco crown + metallic rooftop spire
                            AddChildBox(t, "crown1", new Vector3(0f, h.y + 0.36f, 0f), new Vector3(h.x * 1.48f, 0.72f, h.z * 1.48f), steelTrim, true);
                            AddChildBox(t, "crown2", new Vector3(0f, h.y + 0.90f, 0f), new Vector3(h.x * 0.92f, 0.44f, h.z * 0.92f), trimCream, true);
                            AddChildBox(t, "spire", new Vector3(0f, h.y + 2.15f, 0f), new Vector3(0.18f, 2.25f, 0.18f), trimCream, true);
                        }
                    }
                    else if (bid == "B_SAGE")
                    {
                        if (m.mr != null) m.mr.sharedMaterial = MakeToyMat("tx-concrete", new Color32(0x5E, 0xAC, 0x8A, 255), 0.10f, 0.14f);
                        AddChildBox(t, "band", new Vector3(0f, h.y - 0.08f, 0f), new Vector3(h.x * 2.06f, 0.16f, h.z * 2.06f), trimDark, false);
                        AddWindowRow(t, h, 2, true, glassDark, trimCream, 0.62f, 0.86f, new[] { -0.68f, 0.68f });
                        if (Fx.I != null) Fx.I.RegisterWindowBlock(m, 4);
                        if (fl == 3)
                            AddChildBox(t, "roofCap", new Vector3(0f, h.y + 0.18f, 0f), new Vector3(h.x * 2.12f, 0.34f, h.z * 2.12f), trimDark, true);
                    }
                    else if (bid == "B_OCHRE")
                    {
                        if (m.mr != null) m.mr.sharedMaterial = MakeToyMat("tx-brick", new Color32(0xE8, 0x98, 0x32, 255), 0.08f, 0.14f);
                        AddChildBox(t, "band", new Vector3(0f, h.y - 0.08f, 0f), new Vector3(h.x * 2.06f, 0.16f, h.z * 2.06f), trimCream, false);
                        AddWindowRow(t, h, 2, true, glassDark, trimDark, 0.62f, 0.86f, new[] { -0.68f, 0.68f });
                        if (Fx.I != null) Fx.I.RegisterWindowBlock(m, 4);
                        if (fl == 3)
                            AddChildBox(t, "roofCap", new Vector3(0f, h.y + 0.18f, 0f), new Vector3(h.x * 2.12f, 0.34f, h.z * 2.12f), trimCream, true);
                    }
                }
            }

            void AddWindowRow(Transform parent, Vector3 h, int count, bool frontZ, Material glassMat, Material frameMat, float ww, float wh, float[] offsets)
            {
                for (int i = 0; i < count && i < offsets.Length; i++)
                {
                    float o = offsets[i];
                    if (frontZ)
                    {
                        // Front (-Z camera-facing) + back (+Z in case block rotates while collapsing)
                        AddChildBox(parent, "wff", new Vector3(o, 0.02f, -h.z - 0.03f), new Vector3(ww + 0.16f, wh + 0.16f, 0.08f), frameMat, false);
                        AddChildBox(parent, "wgf", new Vector3(o, 0.02f, -h.z - 0.06f), new Vector3(ww, wh, 0.06f), glassMat, false);
                        AddChildBox(parent, "wfb", new Vector3(o, 0.02f, h.z + 0.03f), new Vector3(ww + 0.16f, wh + 0.16f, 0.08f), frameMat, false);
                        AddChildBox(parent, "wgb", new Vector3(o, 0.02f, h.z + 0.06f), new Vector3(ww, wh, 0.06f), glassMat, false);
                    }
                    else
                    {
                        // Right (+X) and Left (-X) faces
                        AddChildBox(parent, "wfr", new Vector3(h.x + 0.03f, 0.02f, o), new Vector3(0.08f, wh + 0.16f, ww + 0.16f), frameMat, false);
                        AddChildBox(parent, "wgr", new Vector3(h.x + 0.06f, 0.02f, o), new Vector3(0.06f, wh, ww), glassMat, false);
                        AddChildBox(parent, "wfl", new Vector3(-h.x - 0.03f, 0.02f, o), new Vector3(0.08f, wh + 0.16f, ww + 0.16f), frameMat, false);
                        AddChildBox(parent, "wgl", new Vector3(-h.x - 0.06f, 0.02f, o), new Vector3(0.06f, wh, ww), glassMat, false);
                    }
                }
            }

            void AddCurtainWall(Transform parent, Vector3 h, Material glassMat, Material mullionMat, bool topFloor)
            {
                float panelH = h.y * 1.48f;
                int cols = topFloor ? 2 : 3;
                float spanX = h.x * 1.72f;
                float spanZ = h.z * 1.72f;
                float pw = (spanX / cols) * 0.78f;

                for (int i = 0; i < cols; i++)
                {
                    float u = cols == 1 ? 0f : Mathf.Lerp(-spanX * 0.5f + pw * 0.55f, spanX * 0.5f - pw * 0.55f, (float)i / (cols - 1));
                    AddChildBox(parent, "cgf", new Vector3(u, 0f, -h.z - 0.05f), new Vector3(pw, panelH, 0.07f), glassMat, false);
                    AddChildBox(parent, "cgb", new Vector3(u, 0f, h.z + 0.05f), new Vector3(pw, panelH, 0.07f), glassMat, false);
                    float uz = cols == 1 ? 0f : Mathf.Lerp(-spanZ * 0.5f + pw * 0.55f, spanZ * 0.5f - pw * 0.55f, (float)i / (cols - 1));
                    AddChildBox(parent, "cgl", new Vector3(-h.x - 0.05f, 0f, uz), new Vector3(0.07f, panelH, pw), glassMat, false);
                    AddChildBox(parent, "cgr", new Vector3(h.x + 0.05f, 0f, uz), new Vector3(0.07f, panelH, pw), glassMat, false);
                }
                // Crisp horizontal floor spandrel
                AddChildBox(parent, "spandrel", new Vector3(0f, h.y - 0.12f, 0f), new Vector3(h.x * 2.08f, 0.24f, h.z * 2.08f), mullionMat, false);
            }

            void ApplyIconSplitImpulse(Sim sim)
            {
                // Natural outward demolition split matching a base charge between Brick & Teal towers
                foreach (var m in sim.blocks)
                {
                    if (m.rb == null || m.anchor || m.d == null) continue;
                    string bid = m.d.bid ?? "";
                    float yFrac = Mathf.Clamp01(m.P.y / 12f);
                    if (bid == "B_BRICK")
                    {
                        m.rb.AddForce(new Vector3(-3.8f - yFrac * 3.4f, 1.4f + yFrac * 1.2f, -0.8f), ForceMode.VelocityChange);
                        m.rb.AddTorque(new Vector3(0.22f, -0.15f, 0.85f), ForceMode.VelocityChange);
                    }
                    else if (bid == "B_TEAL")
                    {
                        m.rb.AddForce(new Vector3(3.4f + yFrac * 3.1f, 1.2f + yFrac * 1.0f, -0.4f), ForceMode.VelocityChange);
                        m.rb.AddTorque(new Vector3(0.18f, 0.18f, -0.78f), ForceMode.VelocityChange);
                    }
                    else if (bid == "B_SAGE")
                    {
                        m.rb.AddForce(new Vector3(-2.6f - yFrac * 1.5f, 0.6f, -0.5f), ForceMode.VelocityChange);
                        m.rb.AddTorque(new Vector3(0f, 0f, 0.65f), ForceMode.VelocityChange);
                    }
                    else if (bid == "B_OCHRE")
                    {
                        m.rb.AddForce(new Vector3(2.4f + yFrac * 1.4f, 0.5f, -0.4f), ForceMode.VelocityChange);
                        m.rb.AddTorque(new Vector3(0f, 0f, -0.58f), ForceMode.VelocityChange);
                    }
                }
            }

            // ------------------------------------------------------------------ Real 3D Yellow Lattice Tower Crane
            Transform Build3DCrane(Transform parent, Vector3 pos, float yawDeg, float scale, Material cabGlass)
            {
                var crane = new GameObject("TowerCrane3D");
                crane.transform.SetParent(parent, false);
                crane.transform.position = pos;
                crane.transform.rotation = Quaternion.Euler(0f, yawDeg, 0f);
                crane.transform.localScale = Vector3.one * scale;

                var yellowMat = MakeToyMat("tx-steel", new Color32(0xFC, 0xBA, 0x1E, 255), 0.22f, 0.20f);
                var darkMat   = MakeToyMat("tx-steel", new Color32(0x3B, 0x4A, 0x5C, 255), 0.25f, 0.18f);
                var cableMat  = MakeToyMat("tx-steel", new Color32(0x28, 0x33, 0x40, 255), 0.20f, 0.15f);
                var loadMat   = MakeToyMat("tx-brick", new Color32(0xDE, 0x3E, 0x2E, 255), 0.12f, 0.14f);

                float mastH = 16.5f;
                float mw = 0.68f;
                // 4 vertical corner chords
                float[] sx = { -mw, mw };
                foreach (float cx in sx)
                    foreach (float cz in sx)
                        AddChildBox(crane.transform, "chord", new Vector3(cx, mastH * 0.5f, cz), new Vector3(0.18f, mastH, 0.18f), yellowMat, true);

                // Horizontal & diagonal lattice rungs up the mast
                int bays = 10;
                float bayH = mastH / bays;
                for (int i = 0; i < bays; i++)
                {
                    float y0 = i * bayH + bayH * 0.5f;
                    AddChildBox(crane.transform, "h1", new Vector3(0f, i * bayH + 0.1f, mw), new Vector3(mw * 2f, 0.13f, 0.13f), yellowMat, false);
                    AddChildBox(crane.transform, "h2", new Vector3(0f, i * bayH + 0.1f, -mw), new Vector3(mw * 2f, 0.13f, 0.13f), yellowMat, false);
                    AddChildBox(crane.transform, "h3", new Vector3(mw, i * bayH + 0.1f, 0f), new Vector3(0.13f, 0.13f, mw * 2f), yellowMat, false);
                    AddChildBox(crane.transform, "h4", new Vector3(-mw, i * bayH + 0.1f, 0f), new Vector3(0.13f, 0.13f, mw * 2f), yellowMat, false);

                    // Diagonal cross braces (front/back)
                    float ang = (i % 2 == 0) ? 48f : -48f;
                    float diagLen = Mathf.Sqrt((mw * 2f) * (mw * 2f) + bayH * bayH);
                    AddChildBoxRot(crane.transform, "df", new Vector3(0f, y0, mw), Quaternion.Euler(0f, 0f, ang), new Vector3(0.12f, diagLen, 0.12f), yellowMat, false);
                    AddChildBoxRot(crane.transform, "db", new Vector3(0f, y0, -mw), Quaternion.Euler(0f, 0f, -ang), new Vector3(0.12f, diagLen, 0.12f), yellowMat, false);
                }

                // Operator cabin at top of mast (glass facing -Z camera)
                AddChildBox(crane.transform, "cabBody", new Vector3(0.95f, mastH - 1.1f, -0.55f), new Vector3(1.55f, 1.45f, 1.35f), yellowMat, true);
                AddChildBox(crane.transform, "cabGlass", new Vector3(1.18f, mastH - 0.98f, -1.20f), new Vector3(1.12f, 0.86f, 0.12f), cabGlass, false);

                // Peak apex tower above slewing ring
                float apexY = mastH + 2.4f;
                AddChildBoxRot(crane.transform, "apexL", new Vector3(-0.32f, mastH + 1.2f, 0f), Quaternion.Euler(0f, 0f, -15f), new Vector3(0.16f, 2.6f, 0.16f), yellowMat, true);
                AddChildBoxRot(crane.transform, "apexR", new Vector3(0.32f, mastH + 1.2f, 0f), Quaternion.Euler(0f, 0f, 15f), new Vector3(0.16f, 2.6f, 0.16f), yellowMat, true);

                // Main horizontal boom (jib extending +X over the right edge, counter-jib extending -X)
                float jibY = mastH + 0.35f;
                AddChildBox(crane.transform, "jibBotF", new Vector3(2.8f, jibY, 0.42f), new Vector3(12.2f, 0.18f, 0.18f), yellowMat, true);
                AddChildBox(crane.transform, "jibBotB", new Vector3(2.8f, jibY, -0.42f), new Vector3(12.2f, 0.18f, 0.18f), yellowMat, true);
                AddChildBox(crane.transform, "jibTop",  new Vector3(2.8f, jibY + 0.92f, 0f), new Vector3(11.8f, 0.18f, 0.18f), yellowMat, true);

                // Jib diagonal truss struts
                for (int k = -3; k <= 8; k++)
                {
                    float x = k * 1.0f;
                    AddChildBoxRot(crane.transform, "js", new Vector3(x, jibY + 0.46f, 0.22f), Quaternion.Euler(22f, 0f, (k % 2 == 0) ? 28f : -28f), new Vector3(0.11f, 1.08f, 0.11f), yellowMat, false);
                    AddChildBoxRot(crane.transform, "jsb", new Vector3(x, jibY + 0.46f, -0.22f), Quaternion.Euler(-22f, 0f, (k % 2 == 0) ? 28f : -28f), new Vector3(0.11f, 1.08f, 0.11f), yellowMat, false);
                }

                // Counterweight blocks on counter-jib (-X)
                AddChildBox(crane.transform, "cw1", new Vector3(-2.65f, jibY + 0.48f, 0f), new Vector3(1.55f, 1.15f, 1.32f), darkMat, true);

                // Diagonal steel stay cables from apex to jib & counter-jib
                AddCable(crane.transform, new Vector3(0f, apexY, 0f), new Vector3(7.4f, jibY + 0.9f, 0f), 0.08f, cableMat);
                AddCable(crane.transform, new Vector3(0f, apexY, 0f), new Vector3(-3.0f, jibY + 0.9f, 0f), 0.08f, cableMat);

                // Trolley + hanging hoist cable + hook + hoisted red girder block (matches v5 silhouette with real 3D geometry!)
                var trolley = new GameObject("TrolleyPivot");
                trolley.transform.SetParent(crane.transform, false);
                trolley.transform.localPosition = new Vector3(5.6f, jibY - 0.12f, 0f);
                AddChildBox(trolley.transform, "trolleyBox", Vector3.zero, new Vector3(0.9f, 0.34f, 0.85f), darkMat, true);
                AddChildBox(trolley.transform, "cable", new Vector3(0f, -1.65f, 0f), new Vector3(0.08f, 3.2f, 0.08f), cableMat, false);
                AddChildBox(trolley.transform, "hookBlock", new Vector3(0f, -3.25f, 0f), new Vector3(0.55f, 0.55f, 0.45f), yellowMat, true);
                AddChildBox(trolley.transform, "hookJ", new Vector3(0f, -3.72f, 0f), new Vector3(0.22f, 0.42f, 0.22f), darkMat, false);
                // Hoisted red structural masonry/girder block (NOT Lego — clean architectural beam with steel straps!)
                AddChildBox(trolley.transform, "loadBeam", new Vector3(0f, -4.45f, 0f), new Vector3(2.05f, 0.92f, 1.05f), loadMat, true);
                AddChildBox(trolley.transform, "strapL", new Vector3(-0.55f, -4.45f, 0f), new Vector3(0.14f, 0.98f, 1.12f), darkMat, false);
                AddChildBox(trolley.transform, "strapR", new Vector3(0.55f, -4.45f, 0f), new Vector3(0.14f, 0.98f, 1.12f), darkMat, false);

                return trolley.transform;
            }

            GameObject Build3DTntBundle(Transform parent, Vector3 pos, Quaternion rot, float scale)
            {
                var root = new GameObject("TntBundle3D");
                root.transform.SetParent(parent, false);
                root.transform.position = pos;
                root.transform.rotation = rot;
                root.transform.localScale = Vector3.one * scale;

                var redMat  = MakeToyMat("tx-concrete", new Color32(0xE8, 0x22, 0x1A, 255), 0.16f, 0.18f);
                var bandMat = MakeToyMat("tx-steel",    new Color32(0x1E, 0x24, 0x2E, 255), 0.18f, 0.16f);
                var fuseMat = MakeToyMat("tx-wood",     new Color32(0xE6, 0xC8, 0x8E, 255), 0.05f, 0.08f);

                Vector3[] offsets = { new Vector3(-0.24f, 0f, 0f), new Vector3(0.24f, 0f, 0f), new Vector3(0f, 0f, 0.22f) };
                foreach (var o in offsets)
                {
                    var cyl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    Destroy(cyl.GetComponent<Collider>());
                    cyl.transform.SetParent(root.transform, false);
                    cyl.transform.localPosition = o;
                    cyl.transform.localScale = new Vector3(0.26f, 0.56f, 0.26f);
                    cyl.GetComponent<MeshRenderer>().sharedMaterial = redMat;
                }
                AddChildBox(root.transform, "bandTop", new Vector3(0f, 0.28f, 0.08f), new Vector3(0.80f, 0.14f, 0.56f), bandMat, true);
                AddChildBox(root.transform, "bandBot", new Vector3(0f, -0.28f, 0.08f), new Vector3(0.80f, 0.14f, 0.56f), bandMat, true);
                AddChildBoxRot(root.transform, "fuse", new Vector3(0.08f, 0.68f, 0.06f), Quaternion.Euler(14f, 0f, -24f), new Vector3(0.08f, 0.48f, 0.08f), fuseMat, false);
                return root;
            }

            void BuildUrbanBasePlinth(Transform parent)
            {
                var padMat = MakeToyMat("tx-concrete", new Color32(0xE8, 0xCE, 0x9C, 255), 0.04f, 0.08f);
                var rimMat = MakeToyMat("tx-stone",    new Color32(0x7C, 0x8A, 0x98, 255), 0.05f, 0.10f);
                var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(pad.GetComponent<Collider>());
                pad.transform.SetParent(parent, false);
                pad.transform.position = new Vector3(0f, -0.32f, 0.4f);
                pad.transform.localScale = new Vector3(21f, 0.32f, 16f);
                pad.GetComponent<MeshRenderer>().sharedMaterial = padMat;

                var rim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(rim.GetComponent<Collider>());
                rim.transform.SetParent(parent, false);
                rim.transform.position = new Vector3(0f, -0.46f, 0.4f);
                rim.transform.localScale = new Vector3(22.2f, 0.22f, 17.2f);
                rim.GetComponent<MeshRenderer>().sharedMaterial = rimMat;
            }

            // Smooth 360-degree vertical azure sky cylinder (works for Shoot A AND Shoot B at any camera yaw — crisp App Store blue, ZERO AI artifacts)
            void BuildSkyDome(Transform parent)
            {
                var go = new GameObject("IconSkyBackdrop");
                go.transform.SetParent(parent, false);
                go.transform.position = Vector3.zero;

                var mesh = new Mesh { name = "IconSkyGrad360" };
                const int segs = 32;
                const int rows = 14;
                float radius = 115f;
                float yMin = -80f, yMax = 140f;

                var verts = new Vector3[(rows + 1) * (segs + 1)];
                var cols = new Color[(rows + 1) * (segs + 1)];
                var tris = new int[rows * segs * 6];

                Color cTop = new Color32(0x0A, 0x6E, 0xDB, 255); // deep crisp azure top
                Color cMid = new Color32(0x1E, 0x95, 0xF5, 255); // vibrant mid sky
                Color cBot = new Color32(0x52, 0xBC, 0xFF, 255); // sunlit lower glow

                for (int r = 0; r <= rows; r++)
                {
                    float t = (float)r / rows;
                    float y = Mathf.Lerp(yMin, yMax, t);
                    Color c = t < 0.45f ? Color.Lerp(cBot, cMid, t / 0.45f) : Color.Lerp(cMid, cTop, (t - 0.45f) / 0.55f);
                    for (int s = 0; s <= segs; s++)
                    {
                        float ang = ((float)s / segs) * Mathf.PI * 2f;
                        int idx = r * (segs + 1) + s;
                        verts[idx] = new Vector3(Mathf.Cos(ang) * radius, y, Mathf.Sin(ang) * radius);
                        cols[idx] = c;
                    }
                }
                int ti = 0;
                for (int r = 0; r < rows; r++)
                {
                    for (int s = 0; s < segs; s++)
                    {
                        int v00 = r * (segs + 1) + s;
                        int v01 = v00 + 1;
                        int v10 = v00 + (segs + 1);
                        int v11 = v10 + 1;
                        // Inward-facing winding (Sprites/Default is also double-sided)
                        tris[ti++] = v00; tris[ti++] = v01; tris[ti++] = v10;
                        tris[ti++] = v01; tris[ti++] = v11; tris[ti++] = v10;
                    }
                }
                mesh.vertices = verts;
                mesh.colors = cols;
                mesh.triangles = tris;
                mesh.RecalculateNormals();
                ownedAssets.Add(mesh);

                var sh = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color");
                var mat = new Material(sh) { color = Color.white };
                ownedAssets.Add(mat);

                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.receiveShadows = false;
            }

            Camera MakeIconCamera(Transform parent, string name, Vector3 pos, Vector3 lookAt, float fov, RenderTexture rt)
            {
                var cg = new GameObject(name);
                cg.transform.SetParent(parent, false);
                cg.transform.position = pos;
                cg.transform.LookAt(lookAt);
                var cam = cg.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color32(0x18, 0x8C, 0xF0, 255);
                cam.fieldOfView = fov;
                cam.nearClipPlane = 0.25f;
                cam.farClipPlane = 260f;
                cam.allowHDR = false;
                cam.allowMSAA = true;
                cam.depth = 60f;
                cam.targetTexture = rt;
                return cam;
            }

            Material MakeToyMat(string texName, Color col, float spec, float texDesat)
            {
                var sh = Shader.Find("CityBlast/HybridCasualToy") ?? Shader.Find("Standard");
                var m = new Material(sh) { color = col, enableInstancing = true };
                var tex = Resources.Load<Texture2D>("UI/" + texName);
                if (tex != null) m.mainTexture = tex;
                m.SetFloat("_SpecStrength", spec);
                m.SetFloat("_TexDesat", texDesat);
                m.SetFloat("_BackdropMode", 0f);
                m.SetVector("_HeroRim", new Vector4(0.32f, 2.3f, 0.55f, 0f));
                ownedAssets.Add(m);
                return m;
            }

            Material MakeWindowGlassMat(Color tint, bool curtain)
            {
                var sh = Shader.Find("CityBlast/WindowGlass") ?? Shader.Find("CityBlast/HybridCasualToy");
                var m = new Material(sh) { enableInstancing = true };
                m.SetColor("_Color", tint);
                m.SetColor("_SkyReflect", new Color32(0x8A, 0xDC, 0xFF, 255));
                m.SetColor("_HorReflect", new Color32(0xF6, 0xFC, 0xFF, 255));
                m.SetColor("_InteriorCol", new Color32(0x10, 0x20, 0x32, 255));
                m.SetFloat("_SheenStrength", curtain ? 0.72f : 0.64f);
                m.SetFloat("_FresnelStrength", 0.54f);
                m.SetFloat("_SpecStrength", curtain ? 0.75f : 0.82f);
                ownedAssets.Add(m);
                return m;
            }

            void AddChildBox(Transform parent, string name, Vector3 localPos, Vector3 localScale, Material mat, bool castShadow)
            {
                AddChildBoxRot(parent, name, localPos, Quaternion.identity, localScale, mat, castShadow);
            }

            void AddChildBoxRot(Transform parent, string name, Vector3 localPos, Quaternion localRot, Vector3 localScale, Material mat, bool castShadow)
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
                g.name = name;
                Destroy(g.GetComponent<Collider>());
                g.transform.SetParent(parent, false);
                g.transform.localPosition = localPos;
                g.transform.localRotation = localRot;
                g.transform.localScale = localScale;
                var mr = g.GetComponent<MeshRenderer>();
                mr.sharedMaterial = mat;
                mr.shadowCastingMode = castShadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }

            void AddCable(Transform parent, Vector3 a, Vector3 b, float thick, Material mat)
            {
                Vector3 mid = (a + b) * 0.5f;
                Vector3 dir = b - a;
                float len = dir.magnitude;
                if (len < 0.01f) return;
                Quaternion rot = Quaternion.FromToRotation(Vector3.up, dir.normalized);
                AddChildBoxRot(parent, "cable", mid, rot, new Vector3(thick, len, thick), mat, false);
            }

            static void SaveRT(RenderTexture rt, string path)
            {
                var prev = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false, false);
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0, false);
                tex.Apply(false, false);
                RenderTexture.active = prev;
                File.WriteAllBytes(path, tex.EncodeToPNG());
                DestroyImmediate(tex);
            }
        }

        // ------------------------------------------------------------------ Pure-C# Logo Cleaner, Compositor & Compare Sheet
        static Texture2D LoadPng(string path)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false, false);
            t.LoadImage(File.ReadAllBytes(path), false);
            return t;
        }

        // Loads Home U-113b logo-city-blast.png and removes ONLY tiny detached side confetti/sparkles (<1.5% total pixels),
        // preserving 100% of every pixel of the official CITY BLAST! wordmark verbatim.
        static Texture2D LoadCleanedLogo(string logoPath)
        {
            var src = LoadPng(logoPath);
            int w = src.width, h = src.height;
            var px = src.GetPixels32();
            int n = w * h;
            var visited = new bool[n];
            var queue = new int[n];
            var components = new List<List<int>>();

            for (int i = 0; i < n; i++)
            {
                if (visited[i] || px[i].a < 18) continue;
                var comp = new List<int>(256);
                int qh = 0, qt = 0;
                queue[qt++] = i;
                visited[i] = true;
                while (qh < qt)
                {
                    int cur = queue[qh++];
                    comp.Add(cur);
                    int x = cur % w, y = cur / w;
                    if (x > 0     && !visited[cur - 1] && px[cur - 1].a >= 18) { visited[cur - 1] = true; queue[qt++] = cur - 1; }
                    if (x + 1 < w && !visited[cur + 1] && px[cur + 1].a >= 18) { visited[cur + 1] = true; queue[qt++] = cur + 1; }
                    if (y > 0     && !visited[cur - w] && px[cur - w].a >= 18) { visited[cur - w] = true; queue[qt++] = cur - w; }
                    if (y + 1 < h && !visited[cur + w] && px[cur + w].a >= 18) { visited[cur + w] = true; queue[qt++] = cur + w; }
                }
                components.Add(comp);
            }

            int maxArea = 0;
            foreach (var c in components) if (c.Count > maxArea) maxArea = c.Count;
            // All letters of Home logo-city-blast.png share one navy-outlined island; keep ONLY that island (strips all 7 detached confetti/sparkle dots).
            int minKeep = Mathf.Max(500, Mathf.RoundToInt(maxArea * 0.5f));

            int minX = w, minY = h, maxX = 0, maxY = 0;
            foreach (var c in components)
            {
                if (c.Count < minKeep)
                {
                    foreach (int idx in c) px[idx] = new Color32(0, 0, 0, 0);
                }
                else
                {
                    foreach (int idx in c)
                    {
                        int x = idx % w, y = idx / w;
                        if (x < minX) minX = x; if (x > maxX) maxX = x;
                        if (y < minY) minY = y; if (y > maxY) maxY = y;
                    }
                }
            }
            // Clear faint fringe pixels belonging to removed dots
            for (int i = 0; i < n; i++) if (!visited[i]) px[i] = new Color32(0, 0, 0, 0);

            int pad = 6;
            minX = Mathf.Max(0, minX - pad); minY = Mathf.Max(0, minY - pad);
            maxX = Mathf.Min(w - 1, maxX + pad); maxY = Mathf.Min(h - 1, maxY + pad);
            int cw = maxX - minX + 1, ch = maxY - minY + 1;

            var cropped = new Texture2D(cw, ch, TextureFormat.RGBA32, false, false);
            var outPx = new Color32[cw * ch];
            for (int y = 0; y < ch; y++)
                for (int x = 0; x < cw; x++)
                    outPx[y * cw + x] = px[(minY + y) * w + (minX + x)];
            cropped.SetPixels32(outPx);
            cropped.Apply(false, false);
            UnityEngine.Object.DestroyImmediate(src);
            return cropped;
        }

        static Texture2D CompositeIcon1024(Texture2D rawBg, Texture2D cleanLogo, float logoWFrac, float logoBotFrac)
        {
            return CompositeIconSized(rawBg, cleanLogo, 1024, 1024, logoWFrac, logoBotFrac);
        }

        static Texture2D CompositeIconSized(Texture2D rawBg, Texture2D cleanLogo, int W, int H, float logoWFrac, float logoBotFrac)
        {
            var bg = (rawBg.width == W && rawBg.height == H) ? CloneRgb24(rawBg) : DownsampleRgb24(rawBg, W, H);
            var bgPx = bg.GetPixels32();

            int targetW = Mathf.RoundToInt(W * logoWFrac);
            int targetH = Mathf.RoundToInt((float)targetW * cleanLogo.height / cleanLogo.width);
            var logoScaled = ResizeRgba32(cleanLogo, targetW, targetH);
            var lPx = logoScaled.GetPixels32();

            int ox = (W - targetW) / 2;
            int oy = Mathf.RoundToInt(H * logoBotFrac);

            // Subtle dark drop-shadow behind logo for crisp 60px contrast against explosion base (zero cheesy glow)
            int shDx = 0, shDy = -Mathf.Max(4, Mathf.RoundToInt(H * 0.011f));
            for (int y = 0; y < targetH; y++)
            {
                int dy = oy + y + shDy;
                if (dy < 0 || dy >= H) continue;
                for (int x = 0; x < targetW; x++)
                {
                    int dx = ox + x + shDx;
                    if (dx < 0 || dx >= W) continue;
                    byte la = lPx[y * targetW + x].a;
                    if (la == 0) continue;
                    float a = (la / 255f) * 0.42f;
                    int di = dy * W + dx;
                    Color32 b = bgPx[di];
                    bgPx[di] = new Color32(
                        (byte)(b.r * (1f - a) + 8f * a),
                        (byte)(b.g * (1f - a) + 18f * a),
                        (byte)(b.b * (1f - a) + 42f * a),
                        255);
                }
            }

            // Alpha-composite official Home CITY BLAST! wordmark verbatim
            for (int y = 0; y < targetH; y++)
            {
                int dy = oy + y;
                if (dy < 0 || dy >= H) continue;
                for (int x = 0; x < targetW; x++)
                {
                    int dx = ox + x;
                    if (dx < 0 || dx >= W) continue;
                    Color32 fg = lPx[y * targetW + x];
                    if (fg.a == 0) continue;
                    float a = fg.a / 255f;
                    int di = dy * W + dx;
                    Color32 b = bgPx[di];
                    bgPx[di] = new Color32(
                        (byte)Mathf.Clamp(Mathf.RoundToInt(b.r * (1f - a) + fg.r * a), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(b.g * (1f - a) + fg.g * a), 0, 255),
                        (byte)Mathf.Clamp(Mathf.RoundToInt(b.b * (1f - a) + fg.b * a), 0, 255),
                        255);
                }
            }

            UnityEngine.Object.DestroyImmediate(logoScaled);
            bg.SetPixels32(bgPx);
            bg.Apply(false, false);
            return bg;
        }

        static Texture2D BuildCompareSheet(Texture2D oldV5, List<Texture2D> newOpts)
        {
            // Clean 4-column comparison board (1600x920) for phone review: Old v5 (left) vs v5b-1 / v5b-2 / v5b-3
            // Each column shows: 356x356 hero (with iOS squircle mask), 180x180 & 60x60 previews below on light/dark chips!
            const int W = 1600, H = 920;
            var sheet = new Texture2D(W, H, TextureFormat.RGB24, false, false);
            var px = new Color32[W * H];
            Color32 bgCol = new Color32(0x14, 0x1B, 0x29, 255);
            for (int i = 0; i < px.Length; i++) px[i] = bgCol;

            // Header bar accent for each column: gray for Old v5, green/gold/sky for 3 new real-3D options
            Color32[] accents =
            {
                new Color32(0x88, 0x94, 0xA8, 255),
                new Color32(0x2E, 0xC4, 0x7A, 255),
                new Color32(0xF6, 0xB8, 0x2E, 255),
                new Color32(0x36, 0xA8, 0xF8, 255)
            };
            string[] titles = { "OLD V5 (AI)", "V5B-1: 3D CLUSTER", "V5B-2: 3D ACTION", "V5B-3: 3D LEVEL" };

            var cols = new List<Texture2D> { oldV5 };
            cols.AddRange(newOpts);

            int colW = 372, gap = 20, marginX = (W - (colW * 4 + gap * 3)) / 2;
            for (int c = 0; c < 4 && c < cols.Count; c++)
            {
                int x0 = marginX + c * (colW + gap);
                // Card panel background
                FillRect(px, W, H, x0, 28, colW, H - 56, new Color32(0x1E, 0x28, 0x3C, 255));
                // Top accent bar + crisp label
                FillRect(px, W, H, x0, H - 40, colW, 12, accents[c]);
                DrawLabel(px, W, H, titles[c], x0 + 18, H - 76, 3, Color.white);

                var src = cols[c];
                if (src == null) continue;

                // Large hero icon (340x340) with iOS corner radius
                var hero = DownsampleRgb24(src, 340, 340);
                BlitRounded(px, W, H, hero, x0 + (colW - 340) / 2, H - 96 - 340, 76f);
                UnityEngine.Object.DestroyImmediate(hero);

                // Light App-Store shelf strip for 180px + 60px real-world legibility test
                FillRect(px, W, H, x0 + 16, 178, colW - 32, 224, new Color32(0xF2, 0xF5, 0xFA, 255));
                var sz180 = DownsampleRgb24(src, 180, 180);
                BlitRounded(px, W, H, sz180, x0 + 36, 200, 40f);
                UnityEngine.Object.DestroyImmediate(sz180);

                var sz60 = DownsampleRgb24(src, 60, 60);
                BlitRounded(px, W, H, sz60, x0 + 252, 260, 14f);
                DrawLabel(px, W, H, "180PX", x0 + 96, 182, 2, new Color32(0x47, 0x55, 0x69, 255));
                DrawLabel(px, W, H, "60PX", x0 + 258, 238, 2, new Color32(0x47, 0x55, 0x69, 255));
                // Dark home-screen tile test for 60px at bottom
                FillRect(px, W, H, x0 + 16, 56, colW - 32, 102, new Color32(0x0E, 0x15, 0x22, 255));
                BlitRounded(px, W, H, sz60, x0 + 48, 77, 14f);
                var sz96 = DownsampleRgb24(src, 78, 78);
                BlitRounded(px, W, H, sz96, x0 + 146, 68, 18f);
                DrawLabel(px, W, H, "DARK", x0 + 252, 98, 2, new Color32(0x94, 0xA3, 0xB8, 255));
                UnityEngine.Object.DestroyImmediate(sz60);
                UnityEngine.Object.DestroyImmediate(sz96);
            }

            sheet.SetPixels32(px);
            sheet.Apply(false, false);
            return sheet;
        }

        static void FillRect(Color32[] dst, int dw, int dh, int x0, int y0, int rw, int rh, Color32 c)
        {
            int x1 = Mathf.Min(dw, x0 + rw), y1 = Mathf.Min(dh, y0 + rh);
            for (int y = Mathf.Max(0, y0); y < y1; y++)
                for (int x = Mathf.Max(0, x0); x < x1; x++)
                    dst[y * dw + x] = c;
        }

        static void BlitRounded(Color32[] dst, int dw, int dh, Texture2D src, int ox, int oy, float radius)
        {
            int sw = src.width, sh = src.height;
            var spx = src.GetPixels32();
            float hx = sw * 0.5f, hy = sh * 0.5f;
            float rx = hx - radius, ry = hy - radius;

            for (int y = 0; y < sh; y++)
            {
                int dy = oy + y;
                if (dy < 0 || dy >= dh) continue;
                float py = Mathf.Abs(y + 0.5f - hy) - ry;
                for (int x = 0; x < sw; x++)
                {
                    int dx = ox + x;
                    if (dx < 0 || dx >= dw) continue;
                    float pxv = Mathf.Abs(x + 0.5f - hx) - rx;
                    float dist = Mathf.Sqrt(Mathf.Max(pxv, 0f) * Mathf.Max(pxv, 0f) + Mathf.Max(py, 0f) * Mathf.Max(py, 0f)) - radius;
                    float a = Mathf.Clamp01(0.5f - dist);
                    if (a <= 0f) continue;
                    Color32 fg = spx[y * sw + x];
                    int di = dy * dw + dx;
                    if (a >= 0.999f) dst[di] = fg;
                    else
                    {
                        Color32 bg = dst[di];
                        dst[di] = new Color32(
                            (byte)(bg.r * (1f - a) + fg.r * a),
                            (byte)(bg.g * (1f - a) + fg.g * a),
                            (byte)(bg.b * (1f - a) + fg.b * a),
                            255);
                    }
                }
            }
        }

        static Texture2D CloneRgb24(Texture2D src)
        {
            var t = new Texture2D(src.width, src.height, TextureFormat.RGB24, false, false);
            t.SetPixels32(src.GetPixels32());
            t.Apply(false, false);
            return t;
        }

        // Crisp GPU mipmap-filtered RGB24 downsampler (App Store safe: zero alpha channel!)
        static Texture2D DownsampleRgb24(Texture2D src, int w, int h)
        {
            var mip = new Texture2D(src.width, src.height, TextureFormat.RGBA32, true, false);
            mip.SetPixels32(src.GetPixels32());
            mip.filterMode = FilterMode.Trilinear;
            mip.wrapMode = TextureWrapMode.Clamp;
            mip.Apply(true, false);

            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(mip, rt);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var dst = new Texture2D(w, h, TextureFormat.RGB24, false, false);
            dst.ReadPixels(new Rect(0, 0, w, h), 0, 0, false);
            dst.Apply(false, false);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            UnityEngine.Object.DestroyImmediate(mip);
            return dst;
        }

        static Texture2D ResizeRgba32(Texture2D src, int w, int h)
        {
            var mip = new Texture2D(src.width, src.height, TextureFormat.RGBA32, true, false);
            mip.SetPixels32(src.GetPixels32());
            mip.filterMode = FilterMode.Trilinear;
            mip.wrapMode = TextureWrapMode.Clamp;
            mip.Apply(true, false);

            var rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(mip, rt);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var dst = new Texture2D(w, h, TextureFormat.RGBA32, false, false);
            dst.ReadPixels(new Rect(0, 0, w, h), 0, 0, false);
            dst.Apply(false, false);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
            UnityEngine.Object.DestroyImmediate(mip);
            return dst;
        }

        static void SaveRgb24Png(Texture2D tex, string path)
        {
            File.WriteAllBytes(path, tex.EncodeToPNG());
        }

        // Minimal 5x7 crisp bitmap font renderer for mobile compare.jpg column headers (zero external font dependencies)
        static readonly Dictionary<char, byte[]> Font5x7 = new Dictionary<char, byte[]>
        {
            ['A'] = new byte[] { 0x0E, 0x11, 0x11, 0x1F, 0x11, 0x11, 0x11 },
            ['B'] = new byte[] { 0x1E, 0x11, 0x11, 0x1E, 0x11, 0x11, 0x1E },
            ['C'] = new byte[] { 0x0E, 0x11, 0x10, 0x10, 0x10, 0x11, 0x0E },
            ['D'] = new byte[] { 0x1E, 0x11, 0x11, 0x11, 0x11, 0x11, 0x1E },
            ['E'] = new byte[] { 0x1F, 0x10, 0x10, 0x1E, 0x10, 0x10, 0x1F },
            ['I'] = new byte[] { 0x0E, 0x04, 0x04, 0x04, 0x04, 0x04, 0x0E },
            ['K'] = new byte[] { 0x11, 0x12, 0x14, 0x18, 0x14, 0x12, 0x11 },
            ['L'] = new byte[] { 0x10, 0x10, 0x10, 0x10, 0x10, 0x10, 0x1F },
            ['N'] = new byte[] { 0x11, 0x19, 0x15, 0x13, 0x11, 0x11, 0x11 },
            ['O'] = new byte[] { 0x0E, 0x11, 0x11, 0x11, 0x11, 0x11, 0x0E },
            ['P'] = new byte[] { 0x1E, 0x11, 0x11, 0x1E, 0x10, 0x10, 0x10 },
            ['R'] = new byte[] { 0x1E, 0x11, 0x11, 0x1E, 0x14, 0x12, 0x11 },
            ['S'] = new byte[] { 0x0F, 0x10, 0x10, 0x0E, 0x01, 0x01, 0x1E },
            ['T'] = new byte[] { 0x1F, 0x04, 0x04, 0x04, 0x04, 0x04, 0x04 },
            ['U'] = new byte[] { 0x11, 0x11, 0x11, 0x11, 0x11, 0x11, 0x0E },
            ['V'] = new byte[] { 0x11, 0x11, 0x11, 0x11, 0x11, 0x0A, 0x04 },
            ['X'] = new byte[] { 0x11, 0x11, 0x0A, 0x04, 0x0A, 0x11, 0x11 },
            ['0'] = new byte[] { 0x0E, 0x11, 0x13, 0x15, 0x19, 0x11, 0x0E },
            ['1'] = new byte[] { 0x04, 0x0C, 0x04, 0x04, 0x04, 0x04, 0x0E },
            ['2'] = new byte[] { 0x0E, 0x11, 0x01, 0x06, 0x08, 0x10, 0x1F },
            ['3'] = new byte[] { 0x1E, 0x01, 0x01, 0x0E, 0x01, 0x01, 0x1E },
            ['5'] = new byte[] { 0x1F, 0x10, 0x1E, 0x01, 0x01, 0x11, 0x0E },
            ['6'] = new byte[] { 0x0E, 0x10, 0x10, 0x1E, 0x11, 0x11, 0x0E },
            ['8'] = new byte[] { 0x0E, 0x11, 0x11, 0x0E, 0x11, 0x11, 0x0E },
            ['-'] = new byte[] { 0x00, 0x00, 0x00, 0x1F, 0x00, 0x00, 0x00 },
            [':'] = new byte[] { 0x00, 0x04, 0x04, 0x00, 0x04, 0x04, 0x00 },
            ['('] = new byte[] { 0x02, 0x04, 0x08, 0x08, 0x08, 0x04, 0x02 },
            [')'] = new byte[] { 0x08, 0x04, 0x02, 0x02, 0x02, 0x04, 0x08 },
            [' '] = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }
        };

        static void DrawLabel(Color32[] dst, int dw, int dh, string text, int x0, int y0, int scale, Color32 col)
        {
            int cx = x0;
            foreach (char rawCh in text.ToUpperInvariant())
            {
                if (Font5x7.TryGetValue(rawCh, out var rows))
                {
                    for (int r = 0; r < 7; r++)
                    {
                        byte bits = rows[r];
                        int py = y0 + (6 - r) * scale;
                        for (int c = 0; c < 5; c++)
                        {
                            if ((bits & (1 << (4 - c))) == 0) continue;
                            FillRect(dst, dw, dh, cx + c * scale, py, scale, scale, col);
                        }
                    }
                }
                cx += 6 * scale;
            }
        }
    }
}
