// City Blast! Unity prototype: game flow, HUD and input. Everything is spawned at runtime (Boot.cs), no scene content.
//   level loads -> tap a member to place a TNT (stock from the level) -> BLAST -> charges fire 0.2 s apart -> the world settles
//   -> wave end: >= 85 % (and protected damage <= keepMax) = WIN; TNT left = next wave; none left = LOSE -> Next / Retry.
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    public class Game : MonoBehaviour
    {
        enum Phase { Plan, Boom, Settle, Done }

        class Charge { public Member host; public Vector3 local, world; public GameObject go; public bool fired; }

        Sim sim;
        CameraRig rig;
        Camera cam;
        LevelData L;
        int slotIdx;
        BondMode bondMode = BondMode.Spring;
        Phase phase;
        int stock, wave;
        float pct, lastBlastT, stableT, coll;
        bool dudChecked, won, showDebug = true;
        string tip = "", resultWhy = "";
        readonly List<Charge> charges = new List<Charge>();
        readonly Dictionary<GameObject, Member> byGo = new Dictionary<GameObject, Member>();
        readonly Dictionary<Member, Vector3> waveStart = new Dictionary<Member, Vector3>();
        readonly List<Rect> guiRects = new List<Rect>();
        Material chargeMat, flashMat;
        GameObject padGo;
        // pointer state
        Vector2 downPos; float downT; bool dragging; int downId = int.MinValue; float pinchD;
        // fps
        float fpsAcc; int fpsN; float fps, fpsT;

        static readonly Color Sky = new Color32(0x9F, 0xD6, 0xFF, 255), Fog = new Color32(0xFF, 0xE2, 0xB0, 255);
        static readonly Color Lawn = new Color32(0x8E, 0xC9, 0x5E, 255), Sand = new Color32(0xF3, 0xD5, 0x8A, 255);
        static readonly Color Tnt = new Color32(0xFF, 0x4D, 0x2E, 255), Gold = new Color32(0xFF, 0xC2, 0x1A, 255), Ink = new Color32(0x2B, 0x21, 0x40, 255);

        void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            sim = gameObject.AddComponent<Sim>();
            sim.onBoom = Flash;
            // camera
            var cg = new GameObject("Main Camera"); cg.tag = "MainCamera";
            cam = cg.AddComponent<Camera>(); cam.fieldOfView = 40f; cam.nearClipPlane = 0.3f; cam.farClipPlane = 600f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Sky;
            rig = cg.AddComponent<CameraRig>(); rig.cam = cam;
            // light: bright toy look (docs/STYLE-GUIDE.md: hemisphere sky #FFF1D6 / ground #C98F5A, warm soft sun)
            var lg = new GameObject("Sun"); var sun = lg.AddComponent<Light>(); sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.96f, 0.88f); sun.intensity = 1.05f; sun.shadows = LightShadows.Soft; sun.shadowStrength = 0.55f;
            lg.transform.rotation = Quaternion.Euler(52f, -35f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color32(0xFF, 0xF1, 0xD6, 255);
            RenderSettings.ambientEquatorColor = new Color32(0xE8, 0xD8, 0xC0, 255);
            RenderSettings.ambientGroundColor = new Color32(0xC9, 0x8F, 0x5A, 255);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Fog;
            RenderSettings.fogStartDistance = 90f; RenderSettings.fogEndDistance = 320f;
            var baseMat = Resources.Load<Material>("Toy");
            if (baseMat == null) baseMat = new Material(Shader.Find("Standard"));
            // lawn and the yellow sand pad (render only; the physics ground is in Sim)
            Prim(PrimitiveType.Cube, "Lawn", new Vector3(0, -0.02f, 0), new Vector3(500, 0.02f, 500), new Material(baseMat) { color = Lawn });
            padGo = Prim(PrimitiveType.Cylinder, "Pad", Vector3.zero, Vector3.one, new Material(baseMat) { color = Sand });
            chargeMat = new Material(baseMat) { color = Tnt };
            chargeMat.EnableKeyword("_EMISSION"); chargeMat.SetColor("_EmissionColor", Tnt * 0.45f);
            flashMat = new Material(baseMat) { color = new Color(1f, 0.8f, 0.35f) };
            flashMat.EnableKeyword("_EMISSION"); flashMat.SetColor("_EmissionColor", new Color(1f, 0.6f, 0.2f));
            Load(0);
        }

        static GameObject Prim(PrimitiveType t, string name, Vector3 pos, Vector3 scale, Material m)
        {
            var g = GameObject.CreatePrimitive(t); g.name = name;
            DestroyImmediate(g.GetComponent<Collider>());
            g.transform.position = pos; g.transform.localScale = scale;
            g.GetComponent<MeshRenderer>().sharedMaterial = m;
            return g;
        }

        // ------------------------------------------------------------------ level flow
        void Load(int idx)
        {
            slotIdx = (idx + LevelData.Slots.Length) % LevelData.Slots.Length;
            L = LevelData.Load(LevelData.Slots[slotIdx]);
            if (L == null) return;
            foreach (var c in charges) if (c.go != null) Destroy(c.go);
            charges.Clear();
            sim.Build(L, bondMode);
            byGo.Clear(); foreach (var m in sim.blocks) if (m.go != null) byGo[m.go] = m;
            padGo.transform.position = new Vector3(L.padX, 0.004f, L.padZ);
            padGo.transform.localScale = new Vector3(L.padR * 2f, 0.004f, L.padR * 2f);
            stock = L.tnt; wave = 1; pct = 0; coll = 0; won = false; phase = Phase.Plan; resultWhy = "";
            tip = !string.IsNullOrEmpty(L.ftip) ? L.ftip : "Tap the building to place TNT, then BLAST!";
            rig.Frame(sim);
        }

        void Update()
        {
            if (L == null) return;
            float dt = Time.unscaledDeltaTime;
            fpsAcc += dt; fpsN++; fpsT += dt; if (fpsT >= 0.5f) { fps = fpsN / fpsAcc; fpsAcc = 0; fpsN = 0; fpsT = 0; }
            sim.Tick(Time.deltaTime);
            foreach (var c in charges) if (!c.fired && c.host.go != null) { c.world = c.host.go.transform.TransformPoint(c.local); c.go.transform.position = c.world; }   // bombs ride their block (g7)
            if (phase == Phase.Boom || phase == Phase.Settle) { pct = sim.Score(); coll = sim.Collateral(); }
            if (phase == Phase.Settle && WaveDone()) WaveEnd();
            HandleInput();
        }

        void Blast()
        {
            if (phase != Phase.Plan) return;
            var wv = charges.FindAll(c => !c.fired);
            if (wv.Count == 0) return;
            phase = Phase.Boom; stableT = 0; dudChecked = false; tip = "";
            waveStart.Clear(); foreach (var m in sim.blocks) if (m.rb != null && !m.anchor) waveStart[m] = m.P;
            sim.WakeTarget();
            rig.BackToLot();
            for (int i = 0; i < wv.Count; i++)
            {
                var c = wv[i];
                sim.Later(i * 0.2f, () =>
                {   // FUSE_STEP 0.2 s
                    if (c.fired) return; c.fired = true;
                    if (c.go != null) Destroy(c.go);
                    lastBlastT = sim.gameT;
                    sim.Blast(c.world);
                });
            }
            sim.Later(wv.Count * 0.2f + 0.3f, () => { if (phase == Phase.Boom) { phase = Phase.Settle; stableT = 0; } });
        }

        bool Budged()
        {
            foreach (var kv in waveStart) { var m = kv.Key; if (m.rb == null || m.keep || m.prop) continue; if (Vector3.Distance(m.P, kv.Value) > 0.3f) return true; }
            return false;
        }

        // web waveDone(): 0.5 s with nothing faster than 0.5 m/s (after 1 s); a dud wave ends after 1 s; after 4 s fewer than
        // 3 pieces still moving faster than 1 m/s; 10 s hard cap
        bool WaveDone()
        {
            float t = sim.gameT - lastBlastT;
            int moving = sim.MovingCount();
            if (!dudChecked && t > 1f && moving < 3) { dudChecked = true; if (!Budged()) { tip = "Didn't budge. Try another spot."; return true; } }
            stableT = sim.maxSpeed < 0.5f ? stableT + Time.deltaTime : 0f;
            if (stableT > 0.5f && t > 1f) return true;
            return (t > 4f && moving < 3) || t > 10f;
        }

        void WaveEnd()
        {
            pct = sim.Score(); coll = sim.Collateral();
            bool ok = pct >= L.target && coll <= L.keepMax;
            if (ok || coll > L.keepMax || stock == 0 || wave >= L.maxWaves)
            {
                phase = Phase.Done; won = ok;
                resultWhy = ok ? "" : coll > L.keepMax ? "The protected building was hit!" : "Need " + Mathf.RoundToInt(L.target * 100) + "%";
                return;
            }
            wave++; phase = Phase.Plan;
            if (tip == "") tip = "Hit what still stands.";
        }

        void Place(Member m, Vector3 point, Vector3 normal)
        {
            if (stock <= 0 || m.dead || m.anchor || m.keep || m.go == null) return;
            stock--;
            var g = GameObject.CreatePrimitive(PrimitiveType.Capsule); g.name = "TNT";
            DestroyImmediate(g.GetComponent<Collider>());
            g.transform.localScale = new Vector3(0.45f, 0.32f, 0.45f);
            g.GetComponent<MeshRenderer>().sharedMaterial = chargeMat;
            var w = point + normal * 0.12f;
            g.transform.position = w;
            charges.Add(new Charge { host = m, local = m.go.transform.InverseTransformPoint(w), world = w, go = g });
            tip = "";
        }

        // BENCH: the web level's own solution, the same TNT on the same members (unity/BENCH.md "same TNT plan")
        void PlacePlan()
        {
            if (phase != Phase.Plan || wave != 1 || charges.Count > 0) return;
            foreach (var kv in L.plan)
            {
                if (kv.Key < 0 || kv.Key >= sim.blocks.Count) continue;
                var m = sim.blocks[kv.Key]; var n = kv.Value - m.P; n.y = 0;
                Place(m, kv.Value, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward);
            }
            tip = "Web plan placed (" + L.plan.Count + " TNT). BLAST!";
        }

        void Flash(Vector3 at, float R)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere); g.name = "boom";
            DestroyImmediate(g.GetComponent<Collider>());
            g.GetComponent<MeshRenderer>().sharedMaterial = flashMat;
            g.transform.position = at;
            g.AddComponent<FlashFx>().R = R;
            rig.shake = Mathf.Min(1.2f, rig.shake + 0.5f);
        }

        // ------------------------------------------------------------------ input
        bool OverGui(Vector2 screenPos)
        {
            var p = new Vector2(screenPos.x, Screen.height - screenPos.y);
            foreach (var r in guiRects) if (r.Contains(p)) return true;
            return false;
        }

        void HandleInput()
        {
            if (Pointer.Key("b") || Pointer.Key("space")) Blast();
            if (Pointer.Key("r")) Load(slotIdx);
            if (Pointer.Key("n")) Load(slotIdx + 1);
            if (Pointer.Key("1")) Load(0);
            if (Pointer.Key("2")) Load(1);
            if (Pointer.Key("7")) Load(2);
            if (Pointer.Key("j")) { bondMode = bondMode == BondMode.Spring ? BondMode.Rigid : BondMode.Spring; Load(slotIdx); }
            if (Pointer.Key("f1")) showDebug = !showDebug;
            if (Pointer.Key("p")) PlacePlan();
            float wh = Pointer.Wheel(); if (Mathf.Abs(wh) > 0.01f) rig.Zoom(Mathf.Pow(0.9f, wh));

            var pts = Pointer.Read();
            if (pts.Count >= 2)
            {   // pinch
                float d = Vector2.Distance(pts[0].pos, pts[1].pos);
                if (pinchD > 0 && d > 1) rig.Zoom(pinchD / d);
                pinchD = d; dragging = true; downId = int.MinValue; return;
            }
            pinchD = 0;
            if (pts.Count == 0) return;
            var p = pts[0];
            if (p.began) { if (OverGui(p.pos)) { downId = int.MinValue; return; } downId = p.id; downPos = p.pos; lastPos = p.pos; downT = Time.unscaledTime; dragging = false; return; }
            if (p.id != downId) return;
            if (!dragging && Vector2.Distance(p.pos, downPos) > 12f * Mathf.Max(1f, Screen.dpi / 160f)) dragging = true;
            if (dragging && !p.ended) { rig.Orbit(PointerDelta(p.pos)); }
            lastPos = p.pos;
            if (p.ended)
            {
                if (!dragging && Time.unscaledTime - downT < 0.5f && phase == Phase.Plan) TryPlace(p.pos);
                downId = int.MinValue; dragging = false;
            }
        }

        Vector2 lastPos;
        Vector2 PointerDelta(Vector2 pos) { return pos - lastPos; }

        void TryPlace(Vector2 screen)
        {
            var ray = cam.ScreenPointToRay(screen);
            if (!Physics.Raycast(ray, out var hit, 500f)) return;
            var rb = hit.collider.attachedRigidbody; if (rb == null) return;
            if (byGo.TryGetValue(rb.gameObject, out var m)) Place(m, hit.point, hit.normal);
        }

        // ------------------------------------------------------------------ HUD (IMGUI: no UI assets to wire up)
        GUIStyle big, mid, small, btn;
        void Styles(float s)
        {
            if (big != null && Mathf.Approximately(big.fontSize, Mathf.Round(40 * s))) return;
            big = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(40 * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            big.normal.textColor = Color.white;
            mid = new GUIStyle(big) { fontSize = Mathf.RoundToInt(22 * s) };
            small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(14 * s), alignment = TextAnchor.UpperLeft };
            small.normal.textColor = Ink;
            btn = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(26 * s), fontStyle = FontStyle.Bold };
        }

        static void Fill(Rect r, Color c) { var o = GUI.color; GUI.color = c; GUI.DrawTexture(r, Texture2D.whiteTexture); GUI.color = o; }

        static void Outlined(Rect r, string t, GUIStyle st, Color fill)
        {
            var o = st.normal.textColor; st.normal.textColor = Ink;
            for (int dx = -2; dx <= 2; dx += 2) for (int dy = -2; dy <= 2; dy += 2) if (dx != 0 || dy != 0) GUI.Label(new Rect(r.x + dx, r.y + dy, r.width, r.height), t, st);
            st.normal.textColor = fill; GUI.Label(r, t, st); st.normal.textColor = o;
        }

        void OnGUI()
        {
            if (L == null) return;
            float W = Screen.width, H = Screen.height, s = Mathf.Min(W / 393f, H / 852f) * 1.0f; s = Mathf.Max(s, 0.6f);
            Styles(s);
            guiRects.Clear();
            float safeTop = Screen.safeArea.yMin > 0 ? H - Screen.safeArea.yMax : 0;
            // top: level name + destroyed bar with the 85 % mark
            float bw = W * 0.62f, bh = 26 * s, bx = (W - bw) / 2, by = safeTop + 18 * s;
            Outlined(new Rect(0, by - 2 * s, W, 30 * s), "LEVEL " + L.slot + "  " + L.name.ToUpperInvariant(), mid, Color.white);
            by += 34 * s;
            Fill(new Rect(bx - 3 * s, by - 3 * s, bw + 6 * s, bh + 6 * s), Ink);
            Fill(new Rect(bx, by, bw, bh), new Color(1, 1, 1, 0.85f));
            Fill(new Rect(bx, by, bw * pct, bh), pct >= L.target ? Gold : new Color32(0xFF, 0x8A, 0x2B, 255));
            Fill(new Rect(bx + bw * L.target - 2 * s, by - 6 * s, 4 * s, bh + 12 * s), Ink);   // PASS notch
            Outlined(new Rect(bx, by, bw, bh), Mathf.FloorToInt(pct * 100) + "%", mid, Color.white);
            if (L.keepName != null && sim.keepCount > 0) Outlined(new Rect(0, by + bh + 4 * s, W, 24 * s), "Protect " + L.keepName + ": " + Mathf.RoundToInt(coll * 100) + "%", mid, coll > L.keepMax * 0.5f ? new Color(1, 0.4f, 0.4f) : Color.white);
            // level picker (prototype only): 1 / 2 / 7
            for (int i = 0; i < LevelData.Slots.Length; i++)
            {
                var r = new Rect(W - (LevelData.Slots.Length - i) * 46 * s - 8 * s, by + bh + 34 * s, 42 * s, 38 * s); guiRects.Add(r);
                if (GUI.Button(r, LevelData.Slots[i].ToString(), btn)) Load(i);
            }
            var dbgR = new Rect(8 * s, by + bh + 34 * s, 60 * s, 38 * s); guiRects.Add(dbgR);
            if (GUI.Button(dbgR, "DBG", btn)) showDebug = !showDebug;
            if (showDebug && phase == Phase.Plan && wave == 1 && charges.Count == 0)
            {
                var plR = new Rect(74 * s, by + bh + 34 * s, 70 * s, 38 * s); guiRects.Add(plR);
                if (GUI.Button(plR, "PLAN", btn)) PlacePlan();
            }
            // tip
            if (!string.IsNullOrEmpty(tip) && phase == Phase.Plan) Outlined(new Rect(20 * s, H * 0.70f, W - 40 * s, 60 * s), tip, mid, Color.white);
            // bottom: TNT stock + BLAST
            float bot = H - (Screen.safeArea.yMin) - 20 * s;
            var tntR = new Rect(16 * s, bot - 70 * s, 110 * s, 70 * s);
            Fill(tntR, new Color(0, 0, 0, 0.25f));
            Outlined(new Rect(tntR.x, tntR.y + 4 * s, tntR.width, 30 * s), "TNT", mid, Tnt);
            Outlined(new Rect(tntR.x, tntR.y + 30 * s, tntR.width, 40 * s), "x " + stock, big, Color.white);
            int armed = charges.FindAll(c => !c.fired).Count;
            var blR = new Rect(W / 2 - 100 * s, bot - 84 * s, 200 * s, 84 * s); guiRects.Add(blR);
            GUI.enabled = phase == Phase.Plan && armed > 0;
            var oc = GUI.backgroundColor; GUI.backgroundColor = GUI.enabled ? Tnt : Color.gray;
            if (GUI.Button(blR, "BLAST!", btn)) Blast();
            GUI.backgroundColor = oc; GUI.enabled = true;
            if (wave > 1 && phase == Phase.Plan) Outlined(new Rect(W - 130 * s, bot - 60 * s, 120 * s, 40 * s), "WAVE " + wave, mid, Color.white);
            // result card
            if (phase == Phase.Done)
            {
                var card = new Rect(W * 0.1f, H * 0.32f, W * 0.8f, 280 * s); guiRects.Add(card);
                Fill(card, Ink); Fill(new Rect(card.x + 6 * s, card.y + 6 * s, card.width - 12 * s, card.height - 12 * s), won ? new Color32(0xFF, 0xF4, 0xD8, 255) : new Color32(0xFF, 0xE1, 0xDA, 255));
                Outlined(new Rect(card.x, card.y + 24 * s, card.width, 50 * s), won ? "DEMOLISHED!" : "NOT QUITE", big, won ? Gold : Tnt);
                Outlined(new Rect(card.x, card.y + 84 * s, card.width, 40 * s), Mathf.FloorToInt(pct * 100) + "% destroyed", mid, Color.white);
                if (!won) Outlined(new Rect(card.x, card.y + 120 * s, card.width, 30 * s), resultWhy, mid, Color.white);
                var b1 = new Rect(card.x + 20 * s, card.yMax - 90 * s, card.width / 2 - 30 * s, 70 * s);
                var b2 = new Rect(card.center.x + 10 * s, card.yMax - 90 * s, card.width / 2 - 30 * s, 70 * s);
                if (GUI.Button(b1, "RETRY", btn)) Load(slotIdx);
                if (GUI.Button(b2, won ? "NEXT" : "SKIP", btn)) Load(slotIdx + 1);
            }
            // debug overlay: fps, body count, physics ms
            if (showDebug)
            {
                var r = new Rect(8 * s, by + bh + 80 * s, 250 * s, 136 * s);
                Fill(r, new Color(1, 1, 1, 0.75f));
                GUI.Label(new Rect(r.x + 6 * s, r.y + 4 * s, r.width, r.height),
                    "fps " + fps.ToString("0") + "   (" + (1000f / Mathf.Max(1f, fps)).ToString("0.0") + " ms)\n" +
                    "bodies " + sim.BodyCount() + "  frags " + sim.frags.Count + "\n" +
                    "bonds " + sim.alivBonds + " / " + sim.links.Count + "  [" + bondMode + ", J]\n" +
                    "physics " + sim.stepMsAvg.ToString("0.00") + " ms/step x" + sim.stepsThisFrame + "\n" +
                    "phase " + phase + "  wave " + wave + "  t " + sim.gameT.ToString("0.0") + "\n" + L.webResult, small);
            }
        }
    }

    public class FlashFx : MonoBehaviour
    {
        public float R = 3.8f; float t;
        void Update()
        {
            t += Time.deltaTime; float k = t / 0.28f;
            transform.localScale = Vector3.one * (R * 1.1f * Mathf.Sqrt(Mathf.Clamp01(k)) + 0.1f);
            if (k >= 1f) Destroy(gameObject);
        }
    }
}
