// U-109 (Khai 20/12 14:2x "lấy lại bộ haptic cũ của web"): the web's haptics2 facade, ported 1:1.
//   web: index.html "haptics2 facade" (= src/haptics2/haptics2.js, design docs/HAPTICS-V2.md) + the game glue
//   (src/haptics2/glue.js: which moment plays which event, stacks, booms, coins).
// Every event is a list of hits [ms, level]. Levels: L / M / H = impact LIGHT / MEDIUM / HEAVY, S = selection,
// OK = notification SUCCESS, W = notification WARNING. Out (as the web's best route on each platform):
//   iOS     native impact / selection / notification generators (Assets/Plugins/iOS/CBHaptics.mm), as the web's
//           Capacitor "simple" route (@capacitor/haptics = UIImpactFeedbackGenerator & co).
//   Android Vibrator pulses, the web's "web" route (navigator.vibrate): L 10 · M 20 · H 40 · S 6 · OK [15,50,25] ·
//           W [25,60,25,60,20] ms.
//   Editor  nothing vibrates; every fired hit is kept in Log (and printed when Debug is on) for the checks.
// Budget (same numbers as the web): any 1 s window <= 10 hits (priority >= 3 only up to 8), >= 40 ms apart; a clash keeps
// the higher priority (pri 1-2 are nudged later by <= 2 x 40 ms); solo (TIMBER) owns its pattern + 150 ms; focus windows
// after a signature drop priority >= 3; per event cd / cap / capGroup / perWave / absorbs. Reduce motion: rumble tails cut
// to <= 300 ms. The game's Vibration switch (Save.D.vib) gates everything.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace CityBlast
{
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013, keep old behaviour
    public class WebHaptics : IHaptics
    {
        class Ev
        {
            public int pri, cd, focus, cap, perWave, solo; public bool rumble, afterFocus, stretch;
            public string cdKey, capGroup, absorbs; public int absorbMs;
            public int[] t; public string[] lv;
        }
        class Hit
        {
            public string ev; public int i; public string lv; public float at; public int pri; public bool must, done, fired;
        }

        static readonly Dictionary<string, Ev> EV = new Dictionary<string, Ev>();
        static readonly Dictionary<string, int> GROUP_CAP = new Dictionary<string, int> { { "mat", 4 } };
        const int MAX_PER_SEC = 10, RESERVE = 2, NUDGE_MAX = 2; const float MIN_GAP = 40f;

        // hits: "0H 60H 450M" = [[0,'H'],[60,'H'],[450,'M']]
        static Ev E(int pri, string hits, int cd = 0, int focus = 0, bool rumble = false, int cap = 0, string capGroup = null,
            int perWave = 0, int solo = 0, string cdKey = null, bool afterFocus = false, bool stretch = false)
        {
            var p = hits.Split(' '); var e = new Ev { pri = pri, cd = cd, focus = focus, rumble = rumble, cap = cap, capGroup = capGroup,
                perWave = perWave, solo = solo, cdKey = cdKey, afterFocus = afterFocus, stretch = stretch, t = new int[p.Length], lv = new string[p.Length] };
            for (int k = 0; k < p.Length; k++)
            {
                int j = 0; while (j < p[k].Length && char.IsDigit(p[k][j])) j++;
                e.t[k] = int.Parse(p[k].Substring(0, j)); e.lv[k] = p[k].Substring(j);
            }
            return e;
        }

        static WebHaptics()
        {
            // 2.1 home, map, UI
            EV["ui_tap"] = E(5, "0L", cd: 50);
            EV["play_tap"] = E(4, "0M", cd: 300);
            EV["toggle"] = E(5, "0S", cd: 100);
            EV["toggle_on"] = E(4, "0M", cd: 100);   // Vibration switched on: one sample hit
            EV["invalid"] = E(3, "0L", cd: 300);
            EV["hard_intro"] = E(3, "0M 180L", cd: 2000);
            // 2.2 plan
            EV["place_tnt"] = E(2, "0M 70L", cd: 80);
            EV["place_stack"] = E(2, "0H 60M", cd: 80);
            EV["place_stack3"] = E(2, "0H 60M 120M", cd: 80);
            EV["remove"] = E(3, "0L", cd: 80);
            EV["protected_tap"] = E(2, "0L 120L", cd: 600);
            EV["protected_near"] = E(2, "0L", cd: 600);   // the game calls it with delay 140 after the place
            EV["booster_arm"] = E(4, "0S", cd: 100);
            EV["wave_ready"] = E(3, "0L", cd: 1000);
            // 2.3 countdown and booms
            EV["blast_press"] = E(1, "0H 150M 300H", cd: 400, focus: 500);
            EV["auto_fuse"] = E(2, "200L 450L 700M", cd: 800, focus: 1000, stretch: true);
            EV["boom_first"] = E(1, "0H 60H 450M 700L", focus: 350, rumble: true);
            EV["boom_stack_head"] = E(1, "0H 50H 110H 450M 700L", focus: 400, rumble: true);
            EV["boom_stack"] = E(1, "0H 50M", focus: 400);
            EV["boom_follow"] = E(1, "0M");   // 4th+ of a wave: the game passes lv 'L'
            EV["fuel_cookoff"] = E(3, "0L", cap: 4);
            // 2.4 collapse and materials
            EV["groan"] = E(3, "0L 220L", cd: 3000);
            EV["timber"] = E(1, "0H 80H 160H", cd: 400, cdKey: "timber", solo: 150);   // "da-da-dam", plays alone
            EV["timber_catch"] = E(2, "0M", cd: 2000);
            EV["pancake"] = E(3, "0M", cd: 100, cap: 5, perWave: 8);   // floor 0-1: the game passes lv 'H'
            EV["mat_wood"] = E(4, "0L 45L", cd: 200, capGroup: "mat");
            EV["mat_brick"] = E(4, "0L", cd: 250, capGroup: "mat");
            EV["mat_concrete"] = E(4, "0M", cd: 200, capGroup: "mat");
            EV["mat_steel"] = E(4, "0M 60L", cd: 300, capGroup: "mat");
            EV["mat_glass"] = E(4, "0L", cd: 250, capGroup: "mat");
            // 2.5 level rules
            EV["pass_cross"] = E(1, "0M", cd: 5000, focus: 500);   // + 500 ms hush
            EV["protected_warn"] = E(2, "0W", afterFocus: true);   // once per wave (game side)
            EV["street_warn"] = E(3, "0M 100L");
            // 2.6 boosters
            EV["ball_swing"] = E(2, "0L", cd: 600);
            EV["ball_impact"] = E(1, "0H 50H 130M 400L", focus: 400, rumble: true);
            EV["ball_impact_steel"] = E(1, "0H 60M", focus: 400);
            EV["sky_marker"] = E(2, "0L 120L 400L 500L", cd: 600, focus: 750);
            EV["sky_impact"] = E(1, "0H 45H 140M 260M 500L", focus: 450, rumble: true);
            // 2.7 result and meta
            EV["win"] = E(1, "0OK", cd: 1500);
            EV["lose"] = E(1, "0L", cd: 1500);
            EV["lose_rule"] = E(1, "0L 140L", cd: 1500);
            EV["rescue"] = E(2, "0M 80L", cd: 300);
            EV["coin_tick"] = E(3, "0S", cap: 8);
            EV["coin_last"] = E(2, "0M", cd: 500);
            EV["unlock_card"] = E(2, "0L 120M 240H", cd: 1500); EV["unlock_card"].absorbs = "coin_tick"; EV["unlock_card"].absorbMs = 1500;
            EV["upgrade"] = E(2, "0M 80L", cd: 300);
            EV["tutorial_ok"] = E(3, "0L 70L", cd: 500);
        }

        public static bool Verbose;   // print every fired hit (Editor checks)
        public readonly List<string> Log = new List<string>();   // "t ev lv" of every fired hit (<= 4000)
        public readonly Dictionary<string, int> Drops = new Dictionary<string, int>();

        readonly List<Hit> fired = new List<Hit>(), pending = new List<Hit>();
        readonly Dictionary<string, float> lastAt = new Dictionary<string, float>(), absorbed = new Dictionary<string, float>();
        readonly Dictionary<string, List<float>> perSec = new Dictionary<string, List<float>>(), groupSec = new Dictionary<string, List<float>>();
        readonly Dictionary<string, int> waveCount = new Dictionary<string, int>();
        float focusFrom, focusUntil, lastFire = -1e9f, soloFrom, soloUntil; string focusEv, soloEv;

        static float Now() { return Time.realtimeSinceStartup * 1000f; }
        bool Drop(string why) { int n; Drops.TryGetValue(why, out n); Drops[why] = n + 1; return false; }
        bool InSolo(float at) { return at >= soloFrom && at < soloUntil; }

        public void Play(string evt) { Play(evt, null, 0f); }

        // lv: the first hit's level instead of the table's (web opts.lv); delayMs: web opts.delay; stretch: web opts.stretch
        public void Play(string evt, string lv, float delayMs, float stretch = 1f)
        {
            Ev d; if (evt == null || !EV.TryGetValue(evt, out d)) { Drop("unknown"); return; }
            if (Save.D == null || !Save.D.vib) { Drop("off"); return; }
            Runner.Ensure();
            float t = Now(); Prune(t);
            float ab; if (absorbed.TryGetValue(evt, out ab) && t < ab) { Drop("absorbed"); return; }
            string ck = d.cdKey ?? evt; float la;
            if (d.cd > 0 && lastAt.TryGetValue(ck, out la) && t - la < d.cd) { Drop("cooldown"); return; }
            List<float> ps = null, gs = null;
            if (d.cap > 0) { ps = Recent(perSec, evt, t); if (ps.Count >= d.cap) { Drop("cap"); return; } }
            if (d.capGroup != null) { gs = Recent(groupSec, d.capGroup, t); if (gs.Count >= GROUP_CAP[d.capGroup]) { Drop("cap-group"); return; } }
            int wc; waveCount.TryGetValue(evt, out wc);
            if (d.perWave > 0 && wc >= d.perWave) { Drop("wave-cap"); return; }
            float t0h = t + Mathf.Max(0f, delayMs);
            if (d.afterFocus && t0h < focusUntil) t0h = focusUntil + 5f;
            if (d.solo == 0 && InSolo(t0h)) { Drop("solo"); return; }
            if (d.pri >= 3 && t0h >= focusFrom && t0h < focusUntil) { Drop("focus"); return; }
            float k = d.stretch && stretch > 0f ? stretch : 1f;
            bool rm = Save.D.rm; int cut = d.rumble ? 300 : 0;
            lastAt[ck] = t;
            if (ps != null) ps.Add(t);
            if (gs != null) gs.Add(t);
            if (d.perWave > 0) waveCount[evt] = wc + 1;
            if (d.absorbs != null) absorbed[d.absorbs] = t + d.absorbMs;
            int last = d.t.Length - 1;
            if (rm && cut > 0) while (last > 0 && d.t[last] > cut) last--;
            if (d.solo > 0)   // the pattern plays alone, at its exact spacing
            {
                if (t0h - lastFire < MIN_GAP) t0h = lastFire + MIN_GAP;
                soloFrom = t0h; soloUntil = t0h + d.t[last] * k + d.solo; soloEv = evt;
                foreach (var x in pending) if (!x.done && x.ev != evt && x.at > soloFrom - MIN_GAP && x.at < soloUntil) Cancel(x, "solo-lost");
            }
            for (int i = 0; i <= last; i++)
            {
                float s = d.t[i] * k;
                var h = new Hit { ev = evt, i = i, lv = (i == 0 && lv != null) ? lv : d.lv[i], at = t0h + s,
                    pri = d.pri == 1 && s >= 150f && d.solo == 0 ? 2 : d.pri, must = d.solo > 0 || (i == 0 && d.pri == 1) };
                bool ok = Admit(h);
                if (i == 0 && ok && d.focus > 0)   // the signature owns the next `focus` ms
                {
                    focusFrom = h.at; focusUntil = Mathf.Max(focusUntil, h.at + d.focus * k); focusEv = evt;
                    foreach (var x in pending) if (!x.done && x.ev != evt && x.pri >= 3 && x.at >= focusFrom && x.at < focusUntil) Cancel(x, "focus-lost");
                }
            }
        }

        static List<float> Recent(Dictionary<string, List<float>> map, string key, float t)
        {
            List<float> l; if (!map.TryGetValue(key, out l)) { l = new List<float>(); map[key] = l; }
            l.RemoveAll(x => t - x >= 1000f);
            return l;
        }

        void Prune(float t) { fired.RemoveAll(h => t - h.at >= 2100f); pending.RemoveAll(h => h.done); }
        void Cancel(Hit h, string why) { if (h.done) return; h.done = true; Drop(why); }

        int MaxWindowCount(float at)   // most hits in any 1 s window that contains `at`
        {
            var ts = new List<float>();
            foreach (var h in fired) if (h.at > at - 1000f && h.at < at + 1000f) ts.Add(h.at);
            foreach (var h in pending) if (!h.done && h.at > at - 1000f && h.at < at + 1000f) ts.Add(h.at);
            ts.Add(at); ts.Sort();
            int best = 0;
            foreach (var s in ts)
            {
                if (s > at || s <= at - 1000f) continue;
                int n = 0; foreach (var x in ts) if (x >= s && x < s + 1000f) n++;
                if (n > best) best = n;
            }
            int n2 = 0; foreach (var x in ts) if (x > at - 1000f && x <= at) n2++;
            return Mathf.Max(best, n2);
        }

        bool Admit(Hit h)
        {
            if (h.ev != soloEv && InSolo(h.at)) return Drop("solo");
            if (h.pri >= 3 && h.ev != focusEv && h.at >= focusFrom && h.at < focusUntil) return Drop("focus");
            int tries = 0;
            for (;;)
            {
                Hit clash = null;
                foreach (var c in fired) if (Mathf.Abs(c.at - h.at) < MIN_GAP) { clash = c; break; }
                if (clash == null) foreach (var c in pending) if (!c.done && Mathf.Abs(c.at - h.at) < MIN_GAP) { clash = c; break; }
                if (clash == null) break;
                if (!clash.fired && clash.pri > h.pri && !clash.must) { Cancel(clash, "gap-lost"); continue; }
                if ((h.must || h.pri <= 2) && tries < NUDGE_MAX) { h.at = clash.at + MIN_GAP; tries++; continue; }
                return Drop("gap");
            }
            int cap = h.pri >= 3 ? MAX_PER_SEC - RESERVE : MAX_PER_SEC;   // the last 2 slots of a second are kept for signatures
            while (MaxWindowCount(h.at) > cap)
            {
                Hit victim = null;
                foreach (var x in pending)
                {
                    if (x.done || x.must || x.pri <= h.pri || Mathf.Abs(x.at - h.at) >= 1000f) continue;
                    if (victim == null || x.pri > victim.pri || (x.pri == victim.pri && x.at > victim.at)) victim = x;
                }
                if (victim == null) { if (h.must) break; return Drop("budget"); }
                Cancel(victim, "budget-lost");
            }
            pending.Add(h);
            // ui_tap (pri 5, the generic button tap) waits for the next frame: a game hook played in the same frame (Play ->
            // play_tap) then takes its place, as the web's glue "claim" keeps the generic snd() mapping out for 25 ms
            if (h.at - Now() <= 1f && h.pri < 5) Fire(h);
            return true;
        }

        // every frame (Runner): fire the hits that are due, in time order
        void Tick()
        {
            if (pending.Count == 0) return;
            float t = Now();
            pending.Sort((a, b) => a.at.CompareTo(b.at));
            for (int i = 0; i < pending.Count; i++) { var h = pending[i]; if (!h.done && h.at <= t) Fire(h); }
            pending.RemoveAll(h => h.done);
        }

        void Fire(Hit h)
        {
            if (h.done) return;
            float t = Now();
            if (h.ev != soloEv && t >= soloFrom && t < soloUntil) { h.done = true; Drop("solo"); return; }   // a late hit inside a solo window
            if (t - lastFire < MIN_GAP)   // frame jitter: keep the real gap >= 40 ms too
            {
                if (h.pri <= 3) { h.at = lastFire + MIN_GAP; return; }   // stays pending
                h.done = true; Drop("jitter"); return;
            }
            if (Save.D == null || !Save.D.vib) { h.done = true; return; }
            h.done = true; h.fired = true; h.at = t; lastFire = t; fired.Add(h);
            if (Log.Count < 4000) Log.Add(Mathf.RoundToInt(t) + " " + h.ev + " " + h.lv);
            if (Verbose) UnityEngine.Debug.Log("[hap] " + Mathf.RoundToInt(t) + " " + h.ev + " " + h.lv);
            Out.Buzz(h.lv);
        }

        public void Cancel(string evt) { foreach (var h in pending) if (!h.done && (evt == null || h.ev == evt)) Cancel(h, "cancel"); }
        public void NewWave() { waveCount.Clear(); }
        public void Reset()
        {
            Cancel((string)null); fired.Clear(); pending.Clear(); lastAt.Clear(); perSec.Clear(); groupSec.Clear(); waveCount.Clear(); absorbed.Clear();
            focusFrom = focusUntil = 0f; focusEv = null; lastFire = -1e9f; soloFrom = soloUntil = 0f; soloEv = null;
        }

        // ---- the frame hook: one hidden object, lives across scenes; app to background = every scheduled hit cancelled (web
        // visibilitychange)
        [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
        class Runner : MonoBehaviour
        {
            static Runner I;
            public static void Ensure()
            {
                if (I != null || !Application.isPlaying) return;
                var g = new GameObject("WebHaptics") { hideFlags = HideFlags.HideInHierarchy };
                UnityEngine.Object.DontDestroyOnLoad(g);
                I = g.AddComponent<Runner>();
            }
            void Update() { var w = Services.Haptics as WebHaptics; if (w != null) w.Tick(); }
            void OnApplicationPause(bool p) { var w = Services.Haptics as WebHaptics; if (p && w != null) w.Cancel((string)null); }
        }

        // ---- out: one hit at one level
        static class Out
        {
#if UNITY_IOS && !UNITY_EDITOR
            [DllImport("__Internal")] static extern void cbHapImpact(int style);   // 0 light, 1 medium, 2 heavy
            [DllImport("__Internal")] static extern void cbHapSelection();
            [DllImport("__Internal")] static extern void cbHapNotify(int type);    // 0 success, 1 warning
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
            static AndroidJavaObject vib; static bool vibTried;
            static void Vib(long[] pat)
            {
                if (!vibTried)
                {
                    vibTried = true;
                    try
                    {
                        using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                        using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                            vib = act.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    }
                    catch (Exception) { vib = null; }
                }
                if (vib == null) { if (pat.Length > 1 && pat[1] >= 40) Handheld.Vibrate(); return; }   // keeps VIBRATE in the manifest
                try { if (pat.Length == 2) vib.Call("vibrate", pat[1]); else vib.Call("vibrate", pat, -1); } catch (Exception) { }
            }
#endif
            public static void Buzz(string lv)
            {
#if UNITY_IOS && !UNITY_EDITOR
                try
                {
                    if (lv == "L") cbHapImpact(0); else if (lv == "M") cbHapImpact(1); else if (lv == "H") cbHapImpact(2);
                    else if (lv == "S") cbHapSelection(); else if (lv == "OK") cbHapNotify(0); else if (lv == "W") cbHapNotify(1);
                }
                catch (Exception) { }
#elif UNITY_ANDROID && !UNITY_EDITOR
                // web WEB_MS; Android patterns are [wait, on, off, on, ...]
                if (lv == "L") Vib(new long[] { 0, 10 }); else if (lv == "M") Vib(new long[] { 0, 20 }); else if (lv == "H") Vib(new long[] { 0, 40 });
                else if (lv == "S") Vib(new long[] { 0, 6 }); else if (lv == "OK") Vib(new long[] { 0, 15, 50, 25 });
                else if (lv == "W") Vib(new long[] { 0, 25, 60, 25, 60, 20 });
#endif
            }
        }
    }
}
