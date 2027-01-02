// The app: cold start (studio card) -> Home -> Play (intro cards first, then the level) -> win: stamp, back Home, the
// reward coins fly to the Home pill / lose card -> Try Again, Home. Everything is built at runtime (Boot.cs).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public class App : MonoBehaviour
    {
        public static App I;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }   // Enter Play Mode without a domain reload
        public readonly List<LevelInfo> levels = new List<LevelInfo>();
        readonly Dictionary<int, LevelData> data = new Dictionary<int, LevelData>();
        Camera cam;
        CameraRig rig;
        Game game;
        GameObject padGo;
        CityBackdrop cityBackdrop;
        bool busy;
        // U-23a: fails per level this session (web bstFailN): the Hard / Boss booster pick shows on the first try and again
        // from the 3rd try after 2 fails, not on the try right after the first fail. A win resets it.
        readonly Dictionary<int, int> failN = new Dictionary<int, int>();
        public void NoteResult(int idx, bool won) { int f; failN.TryGetValue(idx, out f); failN[idx] = won ? 0 : f + 1; }
        bool PreWants(int idx, LevelInfo li)
        {
            if (li == null || !(li.hard || li.boss)) return false;
            // U-228(6) / U-227 C8: no pick card of three locked tiles (L8 Hard before the Ball opens at L9)
            bool anyOpen = false;
            foreach (var b in Boosters.All) if (Boosters.Unlocked(b.key)) { anyOpen = true; break; }
            if (!anyOpen) return false;
            int f; failN.TryGetValue(idx, out f);
            return f == 0 || f >= 2;
        }

        // Seamless horizon: Fog EXACTLY matches Sky so the distant ground plane melts softly into daylight sky (ZERO top-band seam!)
        static readonly Color Sky = new Color32(0x98, 0xD6, 0xFF, 255), Fog = new Color32(0x98, 0xD6, 0xFF, 255);
        static readonly Color Lawn = new Color32(0x7E, 0xB3, 0x54, 255), Sand = new Color32(0xE0, 0xC1, 0x84, 255);

        void Awake()
        {
            I = this;
            Application.targetFrameRate = 60; QualitySettings.vSyncCount = 0; Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Save.Load();
            // U-217: the local event log (Analytics.cs) before the first event: its pump on this object, session_start. The clock is
            // read first for day_since_install (read again below as before: a second read moves nothing)
            // U-315: GameAnalytics before Begin, so the first session_start reaches it too (off in the Editor, without
            // Resources/GaKeys.json, and in store builds until GameAnalyticsSink.ReleaseOn)
            GameClock.Read(); GameAnalyticsSink.Attach(gameObject); AnalyticsLog.Begin(gameObject);
            // U-300(3): a try of the next new level spent before the app closed can't go on: Home shows the streak as it is
            int streakWas = Streak.Shown(Save.D.shop.streak);
            if (Streak.Leave(ref Save.D.shop.streak, Save.D.level + 1))
            {
                Save.Write();
                if (streakWas > 0 && Services.Analytics != null) Services.Analytics.Event("streak_end", new Dictionary<string, object> { { "n", streakWas } });
            }
            // U-307(a): boosters picked for a level the app closed on before its first BLAST / swing / strike come back to stock
            Boosters.RefundPick("relaunch");
            // U-319: a try the app closed on after its first BLAST / swing / strike, not won, costs its life now
            SettleTry("relaunch");
            gameObject.AddComponent<AudioMan>();
            UI.Init(this);
            gameObject.AddComponent<Screens>();
            gameObject.AddComponent<Hud>();
            var fx = new GameObject("Fx"); fx.transform.SetParent(transform); fx.AddComponent<Fx>();
            // camera + light + world (lawn, sand pad)
            var cg = new GameObject("Main Camera"); cg.tag = "MainCamera"; cg.transform.SetParent(transform);
            cam = cg.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Sky;
            rig = cg.AddComponent<CameraRig>(); rig.Setup(cam);
            // Crisp high-res soft shadows so buildings, trees, and cars ground warmly onto the sand pad & roads
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowResolution = ShadowResolution.High;
            QualitySettings.shadowDistance = 140f;
            QualitySettings.shadowCascades = 2;
            // U-121a (Khai 21/12, TestFlight 101 "bể hình"): the phones run quality level "Medium" (no MSAA, aniso per texture, lodBias
            // 0.7) while the Editor runs "Ultra", so the Editor always looked sharper than the device. Set here, the same on every level.
            // Render size is already native: resolutionScalingMode 0, no RenderTexture, no SetResolution.
            QualitySettings.antiAliasing = 4; cam.allowMSAA = true;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
            QualitySettings.lodBias = Mathf.Max(QualitySettings.lodBias, 1.5f);

            var lg = new GameObject("Sun"); lg.transform.SetParent(transform); var sun = lg.AddComponent<Light>(); sun.type = LightType.Directional;
            sun.color = new Color32(0xFF, 0xEF, 0xCC, 255); sun.intensity = 1.18f; sun.shadows = LightShadows.Soft; sun.shadowStrength = 0.74f;
            sun.shadowBias = 0.03f; sun.shadowNormalBias = 0.28f;
            lg.transform.rotation = Quaternion.Euler(41f, -34f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color32(0x9E, 0xCA, 0xF5, 255); RenderSettings.ambientEquatorColor = new Color32(0xC8, 0xD6, 0xE8, 255); RenderSettings.ambientGroundColor = new Color32(0xB8, 0x9F, 0x7A, 255);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Fog; RenderSettings.fogStartDistance = 95f; RenderSettings.fogEndDistance = 260f;
            var toyShader = Shader.Find("CityBlast/HybridCasualToy") ?? Resources.Load<Shader>("Shaders/HybridCasualToy"); // U-233: IL2CPP iOS cold boot
            var baseMat = toyShader != null ? new Material(toyShader) { enableInstancing = true } : Resources.Load<Material>("Toy");
            if (baseMat == null) baseMat = new Material(Shader.Find("Standard"));
            var lawnMat = new Material(baseMat) { color = Color.white };
            var grassTex = Resources.Load<Texture2D>("UI/tx-grass");
            if (grassTex != null) { lawnMat.mainTexture = grassTex; lawnMat.mainTextureScale = new Vector2(220f, 220f); }
            else lawnMat.color = Lawn;
            Prim(PrimitiveType.Cube, "Lawn", new Vector3(0, -0.16f, 0), new Vector3(1600, 0.02f, 1600), lawnMat);
            cityBackdrop = gameObject.AddComponent<CityBackdrop>();
            cityBackdrop.Init(baseMat);
            padGo = null;
            // the levels in the build (Resources/Levels/Lxx.json)
            foreach (var slot in LevelData.Slots)
            {
                var L = LevelData.Load(slot); if (L == null) continue;
                data[levels.Count] = L;
                levels.Add(new LevelInfo { slot = slot, name = L.name, tier = L.tier, hard = L.hard, boss = L.boss });
            }
            LevelLoop.Bind(levels);   // U-343: past the last level (LevelLoop.On)
            Intros.QuietGrants(Save.D.level + 1);
            GameClock.Read();   // U-132 / U-133: guarded monotonic clock
            ApplyReduceMotion();
            Store.Init();   // U-129a: after Save.Load and QuietGrants: a purchase the last session left open may arrive from here on
#if UNITY_PURCHASING && !UNITY_EDITOR   // the Editor keeps the sandbox store: benches and shots do not change
            if (Services.IAP is StubIAP)
            {
                var u = new UnityIapProvider();
                Services.IAP = u;   // auto-binds Store.Deliver & Store.Reject
                u.Initialize();
            }
#endif
        }

        void OnApplicationPause(bool pause)
        {
            if (!pause && Save.D != null)
            {
                GameClock.Read();
                Save.Write();
                if (Screens.I != null) Screens.I.OnAppResume();
            }
        }

        GameObject Prim(PrimitiveType t, string name, Vector3 pos, Vector3 scale, Material m)
        {
            var g = PrimMesh.Make(t); g.name = name; g.transform.SetParent(transform);   // U-300(5): no collider made and dropped
            g.transform.position = pos; g.transform.localScale = scale;
            g.GetComponent<MeshRenderer>().sharedMaterial = m;
            return g;
        }

        // U-286 (Khai 31/12): until L3 is won the app opens straight into the level being played (no Home stop, no daily gift,
        // pack or welcome-back card on the way); the first Home arrival after that shows them as before.
        public const int DirectPlayUntil = 3;
        public bool DirectStart { get { return Save.D.level < DirectPlayUntil && Save.D.level < levels.Count; } }

        IEnumerator Start()
        {
            bool direct = DirectStart;
            if (!direct) Screens.I.ShowHome();
            yield return Screens.I.Studio();
            BackGift(direct);
            if (direct) { PlayLevel(Save.D.level); yield break; }
            Screens.I.CheckHomeOffer(false);   // U-132 / U-133: at most one auto-open card per Home arrival
        }

        // U-261 N7: away BackAfterDays+ days -> 200 coins + 1 of the first unlocked booster, and this session sells nothing by
        // itself (OfferTiming.PackPopOk). Also notes the first / last day seen. U-286: noGift = the session opened straight
        // into L1-L3 (days are still noted, nothing is given or shown).
        void BackGift(bool noGift = false)
        {
            GameClock.Read();
            bool back = OfferTiming.OnSession(ref Save.D.shop.offer, GameClock.Day, Save.D.shop.sess, Save.D.level);
            if (!back || noGift) { Save.Write(); return; }
            Save.D.coins += Economy.BackGiftCoins;
            string line = "+" + Economy.BackGiftCoins + " Coins";
            foreach (var b in Boosters.All)
            {
                if (!Boosters.Unlocked(b.key)) continue;
                SaveData.Set(Save.D.bst, b.key, Boosters.Stock(b.key) + Economy.BackGiftBoosters);
                line += " + " + Economy.BackGiftBoosters + " " + b.shortName;
                break;
            }
            Save.Write();
            Economy.TrackCoins(Economy.BackGiftCoins, "back_gift");
            if (Services.Analytics != null) Services.Analytics.Event("back_gift", new Dictionary<string, object> { { "coins", Economy.BackGiftCoins } });
            StartCoroutine(PayFly(Economy.BackGiftCoins));
            UI.Toast("Welcome back! " + line);
        }

        // ---------------------------------------------------------------- U-300(2): Android Back
        // A card on top closes the way its ✕ does; a card with no ✕ (result card, lesson, purchase sheet) keeps Back to itself; in
        // a level with no card: Pause; Shop / Map: Home; Home: the system puts the app in the background.
        void Update() { if (Pointer.Back()) OnBack(); }

        public void OnBack()
        {
            if (UI.root == null) return;
            for (int i = UI.root.childCount - 1; i >= 0; i--)
            {
                var c = UI.root.GetChild(i);
                if (!c.gameObject.activeInHierarchy) continue;
                // U-303(3): a card on its way out ("_closing_…" while Motion.ModalClose fades it for 0.14 s, "_old…" until Destroy
                // runs) is no longer on top: Back goes to what is under it, not to the fading card's ✕ a second time
                string cn = c.name; if (cn.Length > 0 && cn[0] == '_') continue;
                var x = CloseX(c);
                if (x != null) { x.onClick.Invoke(); return; }
                if ((Hud.I != null && c == (Transform)Hud.I.root) || c.name == "home" || c.name == "map" || c.name == "shop") break;   // screens: cards sit above them
                if (c.GetComponentInChildren<UnityEngine.UI.Button>(false) != null) return;   // a card without ✕
            }
            if (busy) return;   // a level is being opened (its booster pick card, above, takes Back)
            if (game != null) { game.Back(); return; }
            if (Screens.I != null && !Screens.I.HomeVisible) { Screens.I.ShowHome(); return; }
            ToBackground();
        }

        // the ✕ of a card: a live button named or drawn as the close button (ui-k-btn-x / ui-btn-close-red). U-303(3): the Get More
        // card ("closeX" + "close" Not Now) and the Daily Gift card ("close") are found this way; IsInteractable also reads the
        // card's CanvasGroup (off while it closes), the bare interactable flag did not
        static UnityEngine.UI.Button CloseX(Transform card)
        {
            foreach (var b in card.GetComponentsInChildren<UnityEngine.UI.Button>(false))
            {
                if (!b.isActiveAndEnabled || !b.IsInteractable()) continue;
                string n = b.gameObject.name;
                var im = b.targetGraphic as UnityEngine.UI.Image;
                string sp = im != null && im.sprite != null ? im.sprite.name : "";
                if (n == "close" || n == "closeX" || n == "loseClose" || sp == "ui-k-btn-x" || sp == "ui-btn-close-red") return b;
            }
            return null;
        }

        static void ToBackground()
        {
            if (Application.platform != RuntimePlatform.Android) return;
            try
            {
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                    act.Call<bool>("moveTaskToBack", true);
            }
            catch (System.Exception e) { Debug.LogWarning("back: " + e.Message); }
        }

        public void WalletChanged() { if (game != null) game.WalletChanged(); }   // U-129a
        public bool LoseCardOpen { get { return game != null && game.LoseOpen; } }   // U-147.8
        public bool InLevel { get { return busy || game != null; } }   // U-228(6): a level is starting (pick card, build) or on

        // U-343: with LevelLoop.On a position past the last level (or one whose level is kept from the first try) answers for the
        // level the loop gives it; off, as before
        public LevelInfo Info(int idx)
        {
            if (LevelLoop.On) { int r = LevelLoop.IndexAt(idx); return r >= 0 && r < levels.Count ? levels[r] : null; }
            return idx >= 0 && idx < levels.Count ? levels[idx] : null;
        }
        // nothing to play at position idx ("More levels soon"): past the last level with the loop off
        bool Past(int idx) { return LevelLoop.On ? LevelLoop.IndexAt(idx) < 0 : idx >= levels.Count; }

        public void ApplyReduceMotion()
        {
            bool rm = Save.D.rm;
            if (Fx.I != null) Fx.I.reduceMotion = rm;
            if (rig != null) rig.reduceMotion = rm;
        }

        // ---------------------------------------------------------------- U-319: lives (Lives.cs)
        // every Play button (Home, the chest card, City Map, the Win / Lose / Pause cards) comes here: go runs now, or, with no life
        // left for a new try (the open try's life counted as gone), the More Lives card opens and go runs once a life is got there;
        // its ✕ stays where the Play was tapped. PlayLevel itself never asks (benches, dev keys, the level editor, the direct start
        // of L1-L3). true = went now
        public bool Gate(string from, System.Action go)
        {
            if (busy || go == null) return false;
            if (!OutOfLives()) { go(); return true; }
            Overlays.MoreLives(from, go, () =>
            {   // the Win card is gone once its Next was tapped (U-240(1)): a finished level with no card goes Home
                if (game != null && game.phase == Game.Phase.Done && !game.CardOpen) GoHome(0);
            });
            return false;
        }

        public void Play(int idx, string from, bool retry = false, bool noPick = false, bool armNet = false)
        {
            if (Past(idx)) { PlayLevel(idx, retry, noPick, armNet); return; }   // "More levels soon": no life needed
            Gate(from, () => PlayLevel(idx, retry, noPick, armNet));
        }

        public static bool OutOfLives()
        {
            GameClock.Read();
            return Lives.Blocks(ref Save.D.lives, Save.D.level, GameClock.Now);
        }

        // the try open now (or the one the app closed on) was spent and not won: its life goes. how: "lose" (its Lose card was
        // left), "quit" (Pause > Restart / Home), "relaunch" (the app closed on it); null = read from the level. Nothing owed:
        // nothing happens, so every way out of a level may call it (EndLevel does)
        public void SettleTry(string how = null)
        {
            if (Save.D.lives.owe == 0) return;
            if (how == null) how = game != null && game.phase == Game.Phase.Done ? "lose" : "quit";
            GameClock.Read();
            int lv = Lives.Settle(ref Save.D.lives, GameClock.Now);
            int left = Lives.Count(ref Save.D.lives, GameClock.Now);
            Save.Write();
            if (Services.Analytics == null) return;
            Services.Analytics.Event("life_lost", new Dictionary<string, object> { { "level", lv }, { "how", how }, { "lives", left } });
            if (left == 0) Services.Analytics.Event("lives_out", new Dictionary<string, object> { { "level", lv } });
        }

        // ---------------------------------------------------------------- flow
        // noPick (U-23a): Pause > Restart and the bench keys start the level straight, as web startLevel (no booster pick)
        public void PlayLevel(int idx, bool retry = false, bool noPick = false, bool armNet = false)
        {
            if (busy) return;
            if (Past(idx)) { GoHome(0, false, true); Screens.I.ShowMap(); UI.Toast("More levels soon"); return; } // toast last: ShowMap adds the map as the root's last child
            StartCoroutine(PlayRun(idx, retry, noPick, armNet));
        }

        IEnumerator PlayRun(int idx, bool retry, bool noPick, bool armNet = false)
        {
            busy = true;
            // U-343: the level position idx plays (itself, or past the last level the loop's pick); idx stays the position
            int ri = LevelLoop.On ? LevelLoop.IndexAt(idx) : idx;
            var li = levels[ri];
            // U-23a: the booster pick before a Hard / Boss level, on top of whatever screen called Play (✕ = stay there)
            List<string> picks = null;
            if (!noPick && PreWants(idx, li))
            {
                bool closed = false;
                yield return Overlays.PreLevel(idx + 1, li.boss, p => picks = p, () => closed = true, data[ri].HasKeep);   // U-277
                if (closed)
                {
                    busy = false;
                    // U-240(1): Win card > Next destroys the card before this pick; ✕ left the finished level with no button at all.
                    // A Lose card / Home / Map stays as it was.
                    if (game != null && game.phase == Game.Phase.Done && !game.CardOpen) GoHome(0);
                    yield break;
                }
            }
            EndLevel();
            Screens.I.HideAll();
            Screens.I.areaPending = 0;   // U-225: Win card > Next went past Home; no "AREA N COMPLETE!" later over another level
            // U-94a (Khai 19/12): the level is built first and seen for 0.6 s, then its intro cards come up over it (web INTROFIRST
            // showed them before the build). Never on Hard / Boss levels (Intros.Due), so never together with picks.
            var cards = retry ? new List<IntroDef>() : Intros.Due(idx + 1, li.hard || li.boss);
            var L = data[ri];
            LevelLoop.Started(idx, ri);   // U-343: the first try of a position past the last level keeps its level (before level_start)
            if (cityBackdrop != null) cityBackdrop.RebuildForPad(L.padX, L.padZ, L.padR);
            if (padGo != null)
            {
                padGo.transform.position = new Vector3(L.padX, 0.004f, L.padZ);
                padGo.transform.localScale = new Vector3(L.padR * 2.4f, 0.004f, L.padR * 2.4f);
            }
            var g = new GameObject("Level " + (idx + 1)); g.transform.SetParent(transform);
            game = g.AddComponent<Game>();
            game.Begin(idx, L, rig, retry, cards.Count > 0);
            if (cards.Count > 0)
            {
                bool unlocked = false, tnt3Now = false;
                yield return null;   // the build frame is long: the 0.6 s starts when the building is on screen
                yield return new WaitForSecondsRealtime(0.6f);
                foreach (var d in cards)
                {
                    if (d.how == "unlock")
                    {
                        var bd = Boosters.Get(d.id);
                        yield return Overlays.UnlockCard(bd);
                        if (bd == Boosters.Tnt3) tnt3Now = true; else unlocked = true;   // U-263: no HUD chip to point at
                    }
                    else { yield return Overlays.NewCard(d.title, d.line); var m = Save.D.Intro(d.id); m.c = 1; if (d.mode == "noForce") m.f = 1; Save.Write(); }
                }
                if (game != null) game.IntroDone(unlocked);
                // U-263: the claim is the forced first use: 2 given, 1 used on this level at once (+3 TNT now), 1 left
                if (tnt3Now && game != null)
                {
                    game.PrePaid(new List<string> { Boosters.Tnt3.key });
                    var mt = Save.D.Intro(Boosters.Tnt3.key); mt.f = 1; Save.Write();
                }
            }
            if (picks != null && picks.Count > 0) game.PrePaid(picks, true);   // U-307(a): held until the try is spent
            if (armNet && game != null) game.ArmNet();   // U-135: OOPS "Use Safety Net" toggle arms Net, deducted on BLAST
            busy = false;
        }

        void EndLevel()
        {
            SettleTry();   // U-319: a try spent and not won costs its life once its level is left (Try Again, Skip, Home, Restart)
            // U-307(a): the level is left (Home, Restart, the next level, Map): picks still held were never used, back to stock.
            // After a won / lost try there is nothing held (Game.TrySpent cleared it at the first BLAST / swing / strike).
            Boosters.RefundPick("left");
            // Sim.Clear deactivates the old level's root (buildings, rubble, fragments) NOW: the new level pre-settles 60 physics
            // steps inside Game.Begin in this same frame, and Destroy alone only removes the old bodies at the end of the frame.
            if (game != null) { if (game.sim != null) game.sim.Clear(); Destroy(game.gameObject); game = null; }
            Hud.I.Teardown();
            if (Fx.I != null) Fx.I.Clear();   // U-77d: no scorch / debris of the old level behind the Unlock card or Home
            Time.timeScale = 1f;
        }

        public void GoHome(int pay, bool afterLoss = false, bool skipOffer = false)
        {
            EndLevel();
            Screens.I.ShowHome();
            if (pay > 0) StartCoroutine(PayFly(pay));
            if (!skipOffer) Screens.I.CheckHomeOffer(afterLoss);
        }

        // on Home: "+N" at (50 %, 45 %), up to 10 coins fly to the pill (400 ms each, 60 ms apart), the counter counts up
        IEnumerator PayFly(int pay)
        {
            var pill = Screens.I.HomeCoinPill; if (pill == null) yield break;
            var num = pill.GetComponentInChildren<UnityEngine.UI.Text>();
            int start = Save.D.coins - pay; if (num != null) num.text = start.ToString();
            var plus = UI.Txt("plus", UI.root, "+" + pay, 32, C.Gold, true, TextAnchor.MiddleCenter, C.Ink, 4); UI.Place(plus.rectTransform, new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(200, 50));
            int n = Mathf.Min(10, pay); int got = 0;
            var from = new Vector2(Screen.width * 0.5f, Screen.height * 0.55f);
            for (int i = 0; i < n; i++)
            {
                int k = i;
                Hud.I.FlyCoin(from, pill, () => { got++; if (num != null) num.text = (start + Mathf.RoundToInt(pay * (float)got / n)).ToString(); AudioMan.I.Sfx("coin"); UI.Bump(pill); if (got >= n) Services.Haptics.Play("coin_last"); else if (got % 2 == 1 && got < n - 1) Services.Haptics.Play("coin_tick"); });
                yield return new WaitForSecondsRealtime(0.06f);
            }
            yield return new WaitForSecondsRealtime(0.8f);
            Destroy(plus.gameObject);
            Screens.I.Refresh();
        }
    }

    // U-300(5): the primitive shapes without GameObject.CreatePrimitive. The player build strips engine code (stripEngineCode 1) and no
    // code names SphereCollider / CapsuleCollider / MeshCollider, so on a phone every CreatePrimitive of a sphere, capsule, cylinder,
    // plane or quad logged a collider error (~880 lines a session: TNT pictures, blast rings, Ball and Sky Strike parts). Make() gives
    // the same object CreatePrimitive did (name = the type, MeshFilter with the same built-in mesh, MeshRenderer with the default
    // material) and never a collider; each mesh is looked up once.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public static class PrimMesh
    {
        static readonly Dictionary<PrimitiveType, Mesh> cache = new Dictionary<PrimitiveType, Mesh>();
        static Material defMat;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { cache.Clear(); defMat = null; }

        static string Builtin(PrimitiveType t)
        {
            switch (t)
            {
                case PrimitiveType.Sphere: return "New-Sphere.fbx";
                case PrimitiveType.Capsule: return "New-Capsule.fbx";
                case PrimitiveType.Cylinder: return "New-Cylinder.fbx";
                case PrimitiveType.Plane: return "New-Plane.fbx";
                case PrimitiveType.Quad: return "Quad.fbx";
                default: return "Cube.fbx";
            }
        }

        // a cube keeps its BoxCollider class in the build (Sim uses it), so this one CreatePrimitive logs nothing
        static void FromCube()
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            if (defMat == null) defMat = g.GetComponent<MeshRenderer>().sharedMaterial;
            if (!cache.ContainsKey(PrimitiveType.Cube) || cache[PrimitiveType.Cube] == null) cache[PrimitiveType.Cube] = g.GetComponent<MeshFilter>().sharedMesh;
            UnityEngine.Object.DestroyImmediate(g);
        }

        public static Mesh Get(PrimitiveType t)
        {
            Mesh m;
            if (cache.TryGetValue(t, out m) && m != null) return m;
            m = Resources.GetBuiltinResource<Mesh>(Builtin(t));
            if (m == null)
            {   // never seen: the old way, once per shape for the whole session
                if (t == PrimitiveType.Cube) { FromCube(); return cache[t]; }
                var g = GameObject.CreatePrimitive(t); m = g.GetComponent<MeshFilter>().sharedMesh; UnityEngine.Object.DestroyImmediate(g);
            }
            cache[t] = m;
            return m;
        }

        public static Material DefaultMat { get { if (defMat == null) FromCube(); return defMat; } }

        public static GameObject Make(PrimitiveType t)
        {
            var g = new GameObject(t.ToString());
            g.AddComponent<MeshFilter>().sharedMesh = Get(t);
            g.AddComponent<MeshRenderer>().sharedMaterial = DefaultMat;
            return g;
        }
    }
}
