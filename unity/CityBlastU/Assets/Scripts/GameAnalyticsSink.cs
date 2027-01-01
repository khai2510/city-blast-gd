// U-315 (Khai 01/01/2027 12:40: the GameAnalytics account exists, "bắt đầu setup đi"): the events of the U-217 frame
// (Analytics.cs) also go to GameAnalytics, through its Collection API (REST API v2: POST JSON over HTTPS to
// <api>/v2/<game key>/init and /events, header Authorization = base64 of HMAC-SHA256 of the exact body bytes with the game's
// secret key, body gzipped). No SDK, nothing in Packages/. Plugged in as AnalyticsLog.Forward: it gets every event right
// after the local file has it.
//
// OFF unless all of these hold (Decide, Attach): a player build on iOS or Android (never the Editor: tools/bench/u315.cs builds
// its own sink on FakeGaServer); Resources/GaKeys.json exists with this platform's keys (no file = fully off: no request, no
// queue file); and ReleaseOn, or a Development build whose key file says "dev": true. ReleaseOn stays false until the Lead says
// Khai has changed the privacy answers of both stores (App Store privacy label, Google Play Data safety).
// GaKeys.json never goes into this public repo: the Lead copies ~/cb-keys/gameanalytics.json into Assets/Resources of the
// build copy only (~/cb-tf, ~/cb-apk). Fields: ios_game_key, ios_secret_key, android_game_key, android_secret_key (or
// game_key / secret_key for one platform); optional "dev": true; optional "url" (https only, e.g. the sandbox collector).
// The keys are never logged, never written to a file, and leave the phone only as the game key in the URL and as the HMAC.
//
// Privacy: user_id is a random GUID made on the phone (PlayerPrefs cityblast.ga.uid). No IDFA, IDFV, Android id, name, email
// or location field (GameAnalytics itself derives a country from the request's IP address).
//
// Events (table: unity/docs/analytics-events.md §5): session_start / session_resume -> "user" (a new GameAnalytics session:
// the frame's session_end at every trip to the background already closed the last one, as the GameAnalytics SDKs do);
// session_end -> "session_end"; level_start / level_end / level_quit -> "progression" Start / Complete / Fail:L<level>;
// coin_delta -> "resource" Source / Sink:Coins:<source>:L<level> (none outside a level); iap_purchase -> "business" (USD cents);
// error -> "error";
// everything else -> "design". A line with mock true (test store, test ads) is not sent. A lose waits until the try really ends
// (level_continue drops it), so a try saved by Play On is one Complete, not a Fail and a Complete.
//
// Delivery: a queue in memory, mirrored to persistentDataPath/analytics/ga-queue.txt ("<seq> <unix ts> <json>" per line, only
// ever appended), so a killed app or no network loses nothing. Events leave the queue from its head only: answered 200, or 400
// (the collector keeps the valid events of a batch and lists the ones it refused, so sending again would double the good
// ones), or the oldest when it is full. The seq of the last one gone is saved at once (PlayerPrefs cityblast.ga.acked, an
// atomic write), so the file never sends a line twice after a kill; the file is rewritten without those lines when they are
// half of it, or when the app leaves. Batches of at most 100 events / 256 K characters, every 20 s while something waits and at
// once at session_end. No answer / 5xx / 429: again later, 20 s doubling to 5 min. 413: smaller batches. 401 / 403, or the
// init saying "enabled": false: nothing more sent this run, the queue stays. The init answered 400 / 404: the events go
// anyway. At most 5000 events wait (when full, the oldest 500 go). client_ts = the event's own time + the offset from the
// init's server_ts.
// Everything runs on the main thread from GameAnalyticsPump.Update, one request at a time, nothing allocated while idle. It
// never throws into the game and never logs an error (AnalyticsLog turns logged errors into events: that would loop).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace CityBlast
{
    // One POST at a time. done(status, text) is called exactly once: from Tick, or from Post itself when the request cannot
    // start. status 0 = no answer (no network, refused, timed out).
    public interface IGaTransport
    {
        void Post(string url, byte[] body, string auth, bool gzip, Action<int, string> done);
        void Tick();
    }

    // the real transport: UnityWebRequest, polled from GameAnalyticsSink.Tick on the main thread
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public sealed class WebTransport : IGaTransport
    {
        public const int TimeoutSec = 20;
        public static int Requests;   // started since the app started (tools/bench/u315.cs: 0 in the Editor and without keys)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Requests = 0; }

        UnityWebRequest req;
        Action<int, string> cb;

        public void Post(string url, byte[] body, string auth, bool gzip, Action<int, string> done)
        {
            if (req != null) { if (done != null) done(0, "busy"); return; }
            UnityWebRequest r = null;
            try
            {
                r = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
                r.uploadHandler = new UploadHandlerRaw(body);
                r.uploadHandler.contentType = "application/json";
                r.downloadHandler = new DownloadHandlerBuffer();
                r.SetRequestHeader("Content-Type", "application/json");
                r.SetRequestHeader("Authorization", auth);
                if (gzip) r.SetRequestHeader("Content-Encoding", "gzip");
                r.timeout = TimeoutSec;
                req = r; cb = done; Requests++;
                r.SendWebRequest();
            }
            catch (Exception e)
            {
                req = null; cb = null;
                if (r != null) r.Dispose();
                if (done != null) done(0, e.GetType().Name);
            }
        }

        public void Tick()
        {
            if (req == null || !req.isDone) return;
            var r = req; var c = cb;
            req = null; cb = null;
            int status = 0; string text = null;
            try
            {
                if (r.result != UnityWebRequest.Result.ConnectionError) status = (int)r.responseCode;
                text = status > 0 && r.downloadHandler != null ? r.downloadHandler.text : r.error;
            }
            catch (Exception) { status = 0; }
            r.Dispose();
            if (c != null) c(status, text);
        }
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public sealed class GameAnalyticsSink : IAnalytics
    {
        // the switch of the store builds: true only after the Lead says Khai changed the privacy answers of both stores
        public const bool ReleaseOnDefault = false;
        public static bool ReleaseOn = ReleaseOnDefault;
        public static GameAnalyticsSink Current;   // what App.Awake attached; null = nothing leaves the phone

        public const string Api = "https://api.gameanalytics.com/v2/";
        public const string SdkVersion = "rest api v2";
        public const string PrefsPrefix = "cityblast.ga.";
        public const int MaxQueue = 5000, DropChunk = 500, MaxBatch = 100, MaxBatchChars = 256 * 1024;
        public const float SendEvery = 20f, RetryMin = 20f, RetryMax = 300f, InitRetryMin = 10f, FlushEvery = 5f, Watchdog = 120f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { ReleaseOn = ReleaseOnDefault; Current = null; }

        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
        static readonly Dictionary<string, object> NoParams = new Dictionary<string, object>();

        struct Item { public long seq, ts; public string json; }   // json: the event without client_ts, "{...}"

        readonly IGaTransport net;
        readonly byte[] secretBytes;
        readonly string url, dir, file, pref;
        readonly List<Item> queue = new List<Item>();                 // seq grows along the list
        readonly StringBuilder add = new StringBuilder();             // lines not yet appended to the file
        readonly StringBuilder ev = new StringBuilder(256);           // the event being built
        readonly Dictionary<string, int> tries = new Dictionary<string, int>();   // Fail count per level since its last Complete

        string uid, platform, osVersion, manufacturer, device, build, suffix, sessionId;
        long lastSeq, acked, offset;
        int sessionNum, reqSeq, batchCap = MaxBatch, stale, fileFails;   // stale = lines of the file already gone from the queue
        float clock, flushT, nextInit, initWait, nextSend, sendWait, sentAt;
        bool initDone, stopped, inFlight, rewrite, sessionOpen, triesRead, fileBroken, noGzip, closed;
        bool pendHas; int pendLevel, pendScore; long pendTs; string pendSuffix;   // a lose waiting for the end of its try

        // read by tools/bench/u315.cs
        public int Sent, Refused, Dropped, Requests, LastStatus;
        public string StopReason, LastText;
        public bool InitDone { get { return initDone; } }
        public bool Stopped { get { return stopped; } }
        public bool InFlight { get { return inFlight; } }
        public int Queued { get { return queue.Count; } }
        public int Stale { get { return stale; } }
        public long Acked { get { return acked; } }
        public long Offset { get { return offset; } }
        public string QueueFile { get { return file; } }
        public string SessionId { get { return sessionId; } }
        public int SessionNum { get { return sessionNum; } }
        public string UserId { get { return uid; } }
        public bool Gzip { get { return !noGzip; } }
        public List<string> QueuedJson() { var l = new List<string>(queue.Count); foreach (var it in queue) l.Add(it.json); return l; }

        // ---------------------------------------------------------------- on / off
        // the whole switch in one place (tools/bench/u315.cs runs its table)
        public static bool Decide(bool editor, bool mobile, bool releaseOn, bool debugBuild, bool hasKeys, bool dev)
        {
            if (editor || !mobile || !hasKeys) return false;
            return releaseOn || (debugBuild && dev);
        }

        // App.Awake, right before AnalyticsLog.Begin, so the first session_start reaches the sink too
        public static void Attach(GameObject host)
        {
#if !UNITY_EDITOR
            try
            {
                if (Current != null) return;
                bool mobile = Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android;
                if (!mobile || (!ReleaseOn && !Debug.isDebugBuild)) return;   // a store build before ReleaseOn: the key file is not even read
                var k = Keys.Read(Application.platform == RuntimePlatform.Android ? "android" : "ios");
                if (!Decide(false, mobile, ReleaseOn, Debug.isDebugBuild, k != null, k != null && k.dev)) return;
                var s = new GameAnalyticsSink(k.game, k.secret, k.url, new WebTransport(),
                    Path.Combine(Application.persistentDataPath, "analytics"), PrefsPrefix);
                s.Start(host);
                Current = s;
                AnalyticsLog.Forward = s;
            }
            catch (Exception) { }
#endif
        }

        sealed class Keys
        {
            public string game, secret, url;
            public bool dev;

            // Resources/GaKeys.json (never in git): "<pf>_game_key" / "<pf>_secret_key" as in ~/cb-keys/gameanalytics.json, or
            // "game_key" / "secret_key"; "dev": true (Development builds only); "url" (https only). null = no usable keys
            public static Keys Read(string pf)
            {
                var ta = Resources.Load<TextAsset>("GaKeys");
                if (ta == null) return null;
                string text = ta.text;
                Resources.UnloadAsset(ta);
                Dictionary<string, object> o;
                try { o = MiniJson.Parse(text ?? "") as Dictionary<string, object>; } catch (Exception) { o = null; }
                if (o == null) { Warn("GaKeys.json is not a JSON object: GameAnalytics stays off"); return null; }
                var k = new Keys();
                k.game = Text(o, pf + "_game_key") ?? Text(o, "game_key");
                k.secret = Text(o, pf + "_secret_key") ?? Text(o, "secret_key");
                object d;
                k.dev = o.TryGetValue("dev", out d) && d is bool && (bool)d;
                string u = Text(o, "url");
                if (u != null && u.StartsWith("https://", StringComparison.Ordinal)) k.url = u;
                if (!Hex(k.game, 32) || !Hex(k.secret, 40)) { Warn("GaKeys.json has no " + pf + " keys of the GameAnalytics form: GameAnalytics stays off"); return null; }
                return k;
            }

            static string Text(Dictionary<string, object> o, string key) { object v; return o.TryGetValue(key, out v) ? v as string : null; }

            static bool Hex(string s, int n)
            {
                if (s == null || s.Length != n) return false;
                foreach (char c in s) if (!((c >= '0' && c <= '9') || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F'))) return false;
                return true;
            }
        }

        // ---------------------------------------------------------------- one sink
        // api null = the real collector; dir = where ga-queue.txt lives; prefsPrefix = where the user id, session count,
        // transaction count, level tries and the acked seq live (the bench uses its own)
        public GameAnalyticsSink(string gameKey, string secretKey, string api, IGaTransport net, string dir, string prefsPrefix)
        {
            this.net = net;
            secretBytes = Utf8.GetBytes(secretKey ?? "");
            url = (string.IsNullOrEmpty(api) ? Api : api).TrimEnd('/') + "/" + gameKey;
            this.dir = dir;
            file = Path.Combine(dir, "ga-queue.txt");
            pref = prefsPrefix ?? PrefsPrefix;
            Device();
            uid = PlayerPrefs.GetString(pref + "uid", "");
            if (uid.Length < 8) { uid = Guid.NewGuid().ToString("D"); PlayerPrefs.SetString(pref + "uid", uid); PlayerPrefs.Save(); }
            Load();
        }

        // the pump on the app's object (none in the bench: it calls Tick itself)
        public void Start(GameObject host)
        {
            if (host == null) return;
            var p = host.GetComponent<GameAnalyticsPump>();
            if (p == null) p = host.AddComponent<GameAnalyticsPump>();
            p.sink = this;
        }

        // the bench's "the app closes": the queue to disk (without the lines already gone), then deaf
        public void Close()
        {
            if (closed) return;
            if (stale > 0) rewrite = true;
            FlushFile(true);
            closed = true;
        }

        public void Event(string name, Dictionary<string, object> p = null)
        {
            if (closed || string.IsNullOrEmpty(name)) return;
            try { Map(name, p ?? NoParams); } catch (Exception) { }
        }

        // the app goes to the background or quits: the queue to disk, one try to send before the OS stops the app
        public void Pause()
        {
            if (closed) return;
            try
            {
                if (stale > 0) rewrite = true;
                FlushFile(true);
                SendNow();
            }
            catch (Exception) { }
        }

        public void Tick(float dt)
        {
            if (closed) return;
            try
            {
                if (dt > 0f) { if (dt > 1f) dt = 1f; clock += dt; flushT += dt; }   // foreground time: the first frame back from the background is not minutes
                net.Tick();
                if (flushT >= FlushEvery) { flushT = 0f; if (add.Length > 0 || rewrite || (stale > 0 && stale >= queue.Count)) FlushFile(true); }
                if (inFlight && clock - sentAt > Watchdog)
                {   // the transport never answered: forget that request (a late 200 still removes what it carried)
                    inFlight = false; reqSeq++;
                    sendWait = RetryMin; nextSend = clock + sendWait; nextInit = clock + InitRetryMin;
                }
                if (stopped || inFlight) return;
                if (!initDone) { if (clock >= nextInit) SendInit(); return; }
                if (queue.Count > 0 && clock >= nextSend) SendBatch();
            }
            catch (Exception) { }
        }

        // ---------------------------------------------------------------- events
        void Map(string name, Dictionary<string, object> p)
        {
            switch (name)
            {
                case "session_start": case "session_resume":
                    if (!sessionOpen) StartSession();
                    return;
                case "session_end":
                    FlushPending();
                    EndSession(p);
                    return;
                case "bench_probe":
                    return;
            }
            if (PBool(p, "mock")) return;   // the test store and the test ads
            if (suffix == null) StartSession();
            int level = PInt(p, "level");
            switch (name)
            {
                case "level_start":
                    FlushPending();
                    Progression("Start", level, -1, LocalNow(), null);
                    return;
                case "level_end":
                    if (PStr(p, "res") == "win") { pendHas = false; Progression("Complete", level, Score(p), LocalNow(), null); return; }
                    FlushPending();   // safety only: a try ends (Play On, retry, Home) before its next lose
                    pendHas = true; pendLevel = level; pendScore = Score(p); pendTs = LocalNow(); pendSuffix = suffix;
                    Design("level_lose:" + Part(PStr(p, "fail_reason"), "other"), true, level);
                    return;
                case "level_continue":
                    pendHas = false;   // the try goes on
                    Design("level_continue:" + Part(PStr(p, "via"), "other"), true, level);
                    return;
                case "level_quit":
                    pendHas = false;
                    Progression("Fail", level, Score(p), LocalNow(), null);
                    Design("level_quit:" + Part(PStr(p, "how"), "other"), true, level);
                    return;
                case "coin_delta": Resource(PInt(p, "delta"), PStr(p, "source"), level); return;
                case "iap_purchase": Business(PStr(p, "id"), PNum(p, "usd")); return;
                case "error": Error(p); return;
                case "low_fps": Design("perf:low_fps:q" + PInt(p, "q").ToString(Inv), true, PNum(p, "fps")); return;
                case "tutorial_step": Design("tutorial:" + Part(PStr(p, "step"), "step"), false, 0); return;
                case "booster_use": Design("booster:" + Part(PStr(p, "key"), "key") + ":" + Part(PStr(p, "source"), "stock"), true, level); return;
                case "prelevel_pick": Design("prelevel_pick:" + Part(PStr(p, "picks"), "none"), true, level); return;
                case "booster_refund": Design("booster_refund:" + Part(PStr(p, "key"), "key") + ":" + Part(PStr(p, "why"), "left"), true, level); return;   // U-307(a)
                case "offer_view": case "offer_show": case "offer_open": case "offer_close":
                    Design(name + ":" + Part(PStr(p, "id"), "none"), level > 0, level); return;
                case "iap_tap": case "iap_fail": case "iap_cancel": case "iap_pending":
                    Design(name + ":" + Part(PStr(p, "id"), "none"), p.ContainsKey("usd"), PNum(p, "usd")); return;
                case "ad_rv_tap": case "ad_rv_complete": case "ad_rv_reward": case "ad_rv_cancel": case "ad_int_show":
                    Design(name + ":" + Part(PStr(p, "placement"), "none"), level > 0, level); return;
                case "gift_show": case "gift_claim": case "streak_chest": Design(name, true, PInt(p, "step")); return;
                case "streak_win": case "streak_end": Design(name, true, PInt(p, "n")); return;
                case "back_gift": Design(name, true, PInt(p, "coins")); return;
                // U-319: lives (how = lose / quit / relaunch; from = the Play that was tapped, or "pill"; value = lives left)
                case "life_lost": Design("lives:lost:" + Part(PStr(p, "how"), "lose"), true, level); return;
                case "lives_out": Design("lives:out", true, level); return;
                case "lives_card": Design("lives:card:" + Part(PStr(p, "from"), "none"), true, PInt(p, "lives")); return;
                case "lives_refill": Design("lives:refill", true, PInt(p, "lives")); return;
                case "life_ad": Design("lives:ad", true, PInt(p, "lives")); return;
                default: Design(Part(name, "event"), level > 0, level); return;
            }
        }

        void StartSession()
        {
            sessionNum = PlayerPrefs.GetInt(pref + "sess", 0) + 1;
            PlayerPrefs.SetInt(pref + "sess", sessionNum);
            PlayerPrefs.Save();
            sessionId = Guid.NewGuid().ToString("D");   // lower-case 8-4-4-4-12
            var b = new StringBuilder(320);
            b.Append(",\"v\":2,\"user_id\":"); Str(b, uid);
            b.Append(",\"sdk_version\":"); Str(b, SdkVersion);
            b.Append(",\"os_version\":"); Str(b, osVersion);
            b.Append(",\"manufacturer\":"); Str(b, manufacturer);
            b.Append(",\"device\":"); Str(b, device);
            b.Append(",\"platform\":"); Str(b, platform);
            b.Append(",\"session_id\":"); Str(b, sessionId);
            b.Append(",\"session_num\":").Append(sessionNum.ToString(Inv));
            if (build.Length > 0) { b.Append(",\"build\":"); Str(b, build); }
            b.Append('}');
            suffix = b.ToString();
            sessionOpen = true;
            Put("{\"category\":\"user\"", false, LocalNow(), suffix);
        }

        void EndSession(Dictionary<string, object> p)
        {
            if (!sessionOpen) return;
            sessionOpen = false;
            int len = (int)Math.Round(Math.Max(0.0, Math.Min(86400.0 * 7, PNum(p, "sec"))));
            Put("{\"category\":\"session_end\",\"length\":" + len.ToString(Inv), true, LocalNow(), null);
            SendNow();
        }

        void FlushPending()
        {
            if (!pendHas) return;
            pendHas = false;
            Progression("Fail", pendLevel, pendScore, pendTs, pendSuffix);
        }

        // as the GameAnalytics SDKs: attempt_num only on Complete (the Fails since the last Complete + 1), no score on Start
        void Progression(string status, int level, int score, long ts, string sfx)
        {
            string code = LevelCode(level);
            ev.Length = 0;
            ev.Append("{\"category\":\"progression\",\"event_id\":\"").Append(status).Append(':').Append(code).Append('"');
            if (status != "Start")
            {
                int n = Attempt(code, status == "Complete");
                if (status == "Complete") ev.Append(",\"attempt_num\":").Append(n.ToString(Inv));
                if (score >= 0) ev.Append(",\"score\":").Append(score.ToString(Inv));
            }
            Put(ev.ToString(), status != "Start", ts, sfx);
        }

        void Resource(int delta, string source, int level)
        {
            if (delta == 0) return;
            ev.Length = 0;
            ev.Append("{\"category\":\"resource\",\"event_id\":\"").Append(delta > 0 ? "Source" : "Sink").Append(":Coins:")
              .Append(Part(source, "other")).Append(':').Append(level > 0 ? LevelCode(level) : "none")   // none: outside a level (shop, gifts, IAP)
              .Append("\",\"amount\":").Append(delta.ToString(Inv));   // a Sink is negative, as the SDKs send it
            Put(ev.ToString(), false, LocalNow(), null);
        }

        void Business(string id, double usd)
        {
            int cents = (int)Math.Round(usd * 100.0);
            if (cents <= 0) return;
            int txn = PlayerPrefs.GetInt(pref + "txn", 0) + 1;
            PlayerPrefs.SetInt(pref + "txn", txn);
            PlayerPrefs.Save();
            ev.Length = 0;
            ev.Append("{\"category\":\"business\",\"event_id\":\"iap:").Append(Part(id, "unknown")).Append("\",\"amount\":").Append(cents.ToString(Inv))
              .Append(",\"currency\":\"USD\",\"transaction_num\":").Append(txn.ToString(Inv));
            Put(ev.ToString(), true, LocalNow(), null);
        }

        void Error(Dictionary<string, object> p)
        {
            string kind = PStr(p, "kind") ?? "error";
            string msg = kind + ": " + (PStr(p, "msg") ?? "");
            string where = PStr(p, "where");
            if (!string.IsNullOrEmpty(where)) msg += " @ " + where;
            int lv = PInt(p, "level");
            if (lv > 0) msg += " (" + LevelCode(lv) + ")";
            ev.Length = 0;
            ev.Append("{\"category\":\"error\",\"severity\":\"").Append(kind == "exception" ? "critical" : "error").Append("\",\"message\":");
            Str(ev, Clip(msg, 8000));
            Put(ev.ToString(), true, LocalNow(), null);
        }

        // id: parts made by Part, joined by ':' (at most 5 parts)
        void Design(string id, bool hasValue, double value)
        {
            ev.Length = 0;
            ev.Append("{\"category\":\"design\",\"event_id\":\"").Append(id).Append('"');
            if (hasValue && !double.IsNaN(value) && !double.IsInfinity(value))
                ev.Append(",\"value\":").Append(Math.Round(value, 4).ToString("R", Inv));
            Put(ev.ToString(), false, LocalNow(), null);
        }

        // head: "{...fields" without the closing brace; sfx: the session's default annotations ("...}"), null = this session's
        void Put(string head, bool urgent, long ts, string sfx)
        {
            if (sfx == null) { if (suffix == null) StartSession(); sfx = suffix; }
            string json = head + sfx;
            long seq = ++lastSeq;
            queue.Add(new Item { seq = seq, ts = ts, json = json });
            add.Append(seq.ToString(Inv)).Append(' ').Append(ts.ToString(Inv)).Append(' ').Append(json).Append('\n');
            if (queue.Count > MaxQueue)
            {   // full (long offline): the oldest 500 go at once
                int n = queue.Count - (MaxQueue - DropChunk);
                Dropped += n;
                Forget(n);
            }
            if (urgent) FlushFile(false);
        }

        // ---------------------------------------------------------------- the collector
        void SendNow()
        {
            if (closed || stopped || inFlight) return;
            if (!initDone) { SendInit(); return; }
            if (queue.Count > 0) SendBatch();
        }

        void SendInit()
        {
            var b = new StringBuilder(128);
            b.Append("{\"platform\":"); Str(b, platform);
            b.Append(",\"os_version\":"); Str(b, osVersion);
            b.Append(",\"sdk_version\":"); Str(b, SdkVersion);
            b.Append('}');
            byte[] body = Utf8.GetBytes(b.ToString());
            int my = ++reqSeq;
            inFlight = true; sentAt = clock; Requests++;
            net.Post(url + "/init", body, Hmac(secretBytes, body), false, (s, t) => OnInit(my, s, t));
        }

        void OnInit(int my, int status, string text)
        {
            if (my != reqSeq) return;
            inFlight = false; LastStatus = status; LastText = Clip(text, 400);
            if (status == 200)
            {
                Dictionary<string, object> o;
                try { o = MiniJson.Parse(text ?? "") as Dictionary<string, object>; } catch (Exception) { o = null; }
                object v;
                bool on = o == null || !o.TryGetValue("enabled", out v) || !(v is bool) || (bool)v;
                double ts = 0;
                if (o != null && o.TryGetValue("server_ts", out v) && v is double) ts = (double)v;
                if (ts > 1e9 && ts < 1e11) offset = (long)ts - LocalNow();
                initDone = true; initWait = 0f; nextSend = clock;
                if (!on) Stop("init enabled false");
                return;
            }
            if (status == 401 || status == 403) { Stop("init " + status); return; }   // wrong keys: the events would be refused too
            if (status == 400 || status == 404)
            {   // the init refused or gone: the events speak for themselves (client_ts on the phone's own clock)
                initDone = true; initWait = 0f; nextSend = clock;
                Warn("GameAnalytics init answered " + status + ", sending without the server time: " + LastText);
                return;
            }
            initWait = initWait <= 0f ? InitRetryMin : Mathf.Min(initWait * 2f, RetryMax);
            nextInit = clock + initWait;
        }

        void SendBatch()
        {
            int n = 0, chars = 2, cap = Math.Max(1, batchCap);
            var b = new StringBuilder(4096);
            b.Append('[');
            for (int i = 0; i < queue.Count && n < cap; i++)
            {
                var it = queue[i];
                int len = it.json.Length + 24;
                if (n > 0 && chars + len > MaxBatchChars) break;
                if (n > 0) b.Append(',');
                b.Append("{\"client_ts\":").Append((it.ts + offset).ToString(Inv)).Append(',').Append(it.json, 1, it.json.Length - 1);
                chars += len; n++;
            }
            if (n == 0) return;
            b.Append(']');
            long a = queue[0].seq, z = queue[n - 1].seq;
            byte[] raw = Utf8.GetBytes(b.ToString());
            byte[] gz = noGzip ? null : GzipBytes(raw);
            if (gz == null) noGzip = true;   // this phone cannot gzip: plain JSON from now on (the collector takes both)
            byte[] body = gz ?? raw;
            int my = ++reqSeq, count = n;
            inFlight = true; sentAt = clock; Requests++;
            net.Post(url + "/events", body, Hmac(secretBytes, body), gz != null, (s, t) => OnEvents(my, a, z, count, s, t));
        }

        void OnEvents(int my, long a, long z, int n, int status, string text)
        {
            bool mine = my == reqSeq;
            if (mine) { inFlight = false; LastStatus = status; LastText = Clip(text, 400); }
            if (status == 200 || status == 400)
            {   // taken (400: the valid ones taken, the rest refused for good): out of the queue, never sent again
                int gone = Drop(a, z);
                if (status == 200) Sent += gone;
                else { Refused += gone; Warn("GameAnalytics refused events of a batch (400): " + Clip(text, 400)); }
                if (!mine) return;
                sendWait = 0f;
                nextSend = clock + (queue.Count > 0 ? 1f : SendEvery);
                return;
            }
            if (!mine) return;
            if (status == 413)
            {   // too big: half the batch, for the rest of this run (a size the collector refused stays refused)
                if (n <= 1) Refused += Drop(a, z);
                else batchCap = Math.Max(1, n / 2);
                nextSend = clock + 1f;
                return;
            }
            if (status == 401 || status == 403) { Stop("events " + status); return; }
            sendWait = sendWait <= 0f ? RetryMin : Mathf.Min(sendWait * 2f, RetryMax);   // no answer, 5xx, 429, anything else
            nextSend = clock + sendWait;
        }

        // the queued events with seq a..z (a block: seq grows along the list). From the head (always, since batches are taken
        // from the head and only the head is ever dropped): the acked seq moves on. Elsewhere (never expected): rewrite the file
        int Drop(long a, long z)
        {
            int i = 0;
            while (i < queue.Count && queue[i].seq < a) i++;
            int j = i;
            while (j < queue.Count && queue[j].seq <= z) j++;
            if (j == i) return 0;
            if (i == 0) { Forget(j); return j; }
            queue.RemoveRange(i, j - i);
            stale += j - i; rewrite = true;
            FlushFile(true);
            return j - i;
        }

        // the first n events leave the queue: their seq is acked at once (a later Load skips their lines)
        void Forget(int n)
        {
            if (n <= 0) return;
            n = Math.Min(n, queue.Count);
            long last = queue[n - 1].seq;
            queue.RemoveRange(0, n);
            stale += n;
            if (last > acked)
            {
                acked = last;
                PlayerPrefs.SetString(pref + "acked", acked.ToString(Inv));
                PlayerPrefs.Save();
            }
        }

        void Stop(string why)
        {
            stopped = true; StopReason = why;
            Warn("GameAnalytics sends nothing more this run: " + why);
            FlushFile(true);
        }

        // ---------------------------------------------------------------- the queue file
        void Load()
        {
            long.TryParse(PlayerPrefs.GetString(pref + "acked", "0"), NumberStyles.Integer, Inv, out acked);
            if (acked < 0) acked = 0;
            lastSeq = acked;
            try
            {
                string tmp = file + ".tmp";
                if (!File.Exists(file) && File.Exists(tmp)) File.Move(tmp, file);   // killed between the delete and the move of a rewrite
                if (!File.Exists(file)) return;
                foreach (var line in File.ReadAllLines(file, Utf8))
                {
                    int s1 = line.IndexOf(' '), s2 = s1 > 0 ? line.IndexOf(' ', s1 + 1) : -1;
                    if (s2 <= s1 + 1 || line.Length < s2 + 3 || line[s2 + 1] != '{' || line[line.Length - 1] != '}') { stale++; continue; }
                    long seq, ts;
                    if (!long.TryParse(line.Substring(0, s1), NumberStyles.Integer, Inv, out seq)
                        || !long.TryParse(line.Substring(s1 + 1, s2 - s1 - 1), NumberStyles.Integer, Inv, out ts)) { stale++; continue; }
                    if (seq <= acked || seq <= lastSeq) { stale++; continue; }   // sent / dropped before, or out of order
                    queue.Add(new Item { seq = seq, ts = ts, json = line.Substring(s2 + 1) });
                    lastSeq = seq;
                }
                if (queue.Count > MaxQueue) { int n = queue.Count - MaxQueue; Dropped += n; Forget(n); }
                if (stale > 0) rewrite = true;   // clean it at the first flush
            }
            catch (Exception) { }
        }

        // the new lines are appended; the whole queue is written instead (to .tmp, then in place) when asked (rewrite: after
        // Load found old lines, after a failed write, when the app leaves with old lines in the file), or with full when at
        // least half of the file is lines already gone (stale >= queued)
        void FlushFile(bool full)
        {
            flushT = 0f;
            if (fileBroken) { add.Length = 0; return; }
            try
            {
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                if (rewrite || (full && stale > 0 && stale >= queue.Count))
                {
                    var b = new StringBuilder(queue.Count * 320 + 16);
                    foreach (var it in queue)
                        b.Append(it.seq.ToString(Inv)).Append(' ').Append(it.ts.ToString(Inv)).Append(' ').Append(it.json).Append('\n');
                    string tmp = file + ".tmp";
                    File.WriteAllText(tmp, b.ToString(), Utf8);
                    if (File.Exists(file)) File.Delete(file);
                    File.Move(tmp, file);
                    rewrite = false; stale = 0;
                }
                else if (add.Length > 0) File.AppendAllText(file, add.ToString(), Utf8);
                add.Length = 0;
                fileFails = 0;
            }
            catch (Exception)
            {
                fileFails++;
                if (fileFails >= 3) { fileBroken = true; add.Length = 0; }   // the disk said no three times: memory only this run
                else rewrite = true;                                        // next time the whole queue again
            }
        }

        // ---------------------------------------------------------------- per-phone counters
        int Attempt(string code, bool complete)
        {
            if (!triesRead)
            {
                triesRead = true;
                foreach (var part in PlayerPrefs.GetString(pref + "tries", "").Split(','))
                {
                    int c = part.IndexOf(':'), n;
                    if (c > 0 && int.TryParse(part.Substring(c + 1), NumberStyles.Integer, Inv, out n)) tries[part.Substring(0, c)] = n;
                }
            }
            int k; tries.TryGetValue(code, out k); k++;
            if (complete) tries.Remove(code); else tries[code] = k;
            var b = new StringBuilder();
            foreach (var kv in tries) { if (b.Length > 0) b.Append(','); b.Append(kv.Key).Append(':').Append(kv.Value.ToString(Inv)); }
            PlayerPrefs.SetString(pref + "tries", b.ToString());
            PlayerPrefs.Save();
            return k;
        }

        void Device()
        {
            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer: platform = "ios"; break;
                case RuntimePlatform.Android: platform = "android"; break;
                case RuntimePlatform.OSXEditor: case RuntimePlatform.OSXPlayer: platform = "mac_osx"; break;
                case RuntimePlatform.WindowsEditor: case RuntimePlatform.WindowsPlayer: platform = "windows"; break;
                case RuntimePlatform.LinuxEditor: case RuntimePlatform.LinuxPlayer: platform = "linux"; break;
                case RuntimePlatform.WebGLPlayer: platform = "webgl"; break;
                default: platform = "unknown"; break;
            }
            osVersion = platform + " " + Version(SystemInfo.operatingSystem);
            string model = (SystemInfo.deviceModel ?? "").Trim(), maker = "unknown";
            if (platform == "ios" || platform == "mac_osx") maker = "apple";
            else if (platform == "android")
            {   // Unity gives "<manufacturer> <model>" there, e.g. "samsung SM-G991B"
                int sp = model.IndexOf(' ');
                if (sp > 0) { maker = model.Substring(0, sp); model = model.Substring(sp + 1).Trim(); }
            }
            manufacturer = Clip(maker.ToLowerInvariant(), 64);
            device = Clip(model.Length > 0 ? model.Replace(',', '.') : "unknown", 64);   // "iPhone15,2" -> "iPhone15.2", as the GameAnalytics iOS SDK writes it
            build = Clip(Application.version ?? "", 32);
        }

        // "iOS 17.5.1" -> "17.5.1", "Android OS 14 / API-34 (...)" -> "14": at most 3 parts of at most 5 digits
        public static string Version(string os)
        {
            if (string.IsNullOrEmpty(os)) return "0";
            int i = 0;
            while (i < os.Length && !(os[i] >= '0' && os[i] <= '9')) i++;
            if (i >= os.Length) return "0";
            var b = new StringBuilder();
            int parts = 1, digits = 0;
            for (; i < os.Length; i++)
            {
                char c = os[i];
                if (c >= '0' && c <= '9') { if (digits < 5) { b.Append(c); digits++; } }
                else if (c == '.' && parts < 3 && i + 1 < os.Length && os[i + 1] >= '0' && os[i + 1] <= '9') { b.Append('.'); parts++; digits = 0; }
                else break;
            }
            return b.ToString();
        }

        // ---------------------------------------------------------------- small things
        static long LocalNow() { return DateTimeOffset.UtcNow.ToUnixTimeSeconds(); }

        public static string LevelCode(int level) { return "L" + Math.Max(0, level).ToString("000", Inv); }

        // one part of an event id: letters, digits, space - _ . ( ) ! ? (anything else becomes _), 1..64 characters
        public static string Part(string s, string dflt)
        {
            if (string.IsNullOrEmpty(s)) return dflt;
            var b = new StringBuilder(Math.Min(s.Length, 64));
            foreach (char c in s)
            {
                if (b.Length >= 64) break;
                bool ok = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9')
                    || c == ' ' || c == '-' || c == '_' || c == '.' || c == '(' || c == ')' || c == '!' || c == '?';
                b.Append(ok ? c : '_');
            }
            string r = b.ToString().Trim();
            return r.Length > 0 ? r : dflt;
        }

        // pct 0..1 -> 0..100; -1 = none
        static int Score(Dictionary<string, object> p)
        {
            if (!p.ContainsKey("pct")) return -1;
            double x = PNum(p, "pct");
            if (double.IsNaN(x) || double.IsInfinity(x)) return -1;
            return (int)Math.Round(Math.Max(0.0, Math.Min(1.0, x)) * 100.0);
        }

        public static string Hmac(byte[] secret, byte[] body)
        {
            using (var h = new HMACSHA256(secret)) return Convert.ToBase64String(h.ComputeHash(body));
        }

        static byte[] GzipBytes(byte[] raw)
        {
            try
            {
                using (var ms = new MemoryStream())
                {
                    using (var z = new GZipStream(ms, CompressionMode.Compress, true)) z.Write(raw, 0, raw.Length);
                    return ms.ToArray();
                }
            }
            catch (Exception) { return null; }
        }

        static void Warn(string s) { if (Debug.isDebugBuild) Debug.LogWarning("[ga] " + s); }   // never an error: see the top

        static string Clip(string s, int max) { return s == null ? null : s.Length > max ? s.Substring(0, max) : s; }

        static string PStr(Dictionary<string, object> p, string k)
        {
            object v;
            if (!p.TryGetValue(k, out v) || v == null) return null;
            return v as string ?? Convert.ToString(v, Inv);
        }

        static double PNum(Dictionary<string, object> p, string k)
        {
            object v;
            if (!p.TryGetValue(k, out v) || v == null) return 0;
            if (v is bool) return (bool)v ? 1 : 0;
            if (v is string) { double d; return double.TryParse((string)v, NumberStyles.Float, Inv, out d) ? d : 0; }
            try { return Convert.ToDouble(v, Inv); } catch (Exception) { return 0; }
        }

        static int PInt(Dictionary<string, object> p, string k)
        {
            double d = PNum(p, k);
            if (double.IsNaN(d) || double.IsInfinity(d)) return 0;
            return (int)Math.Round(Math.Max(int.MinValue, Math.Min(int.MaxValue, d)));
        }

        static bool PBool(Dictionary<string, object> p, string k) { object v; return p.TryGetValue(k, out v) && v is bool && (bool)v; }

        static void Str(StringBuilder b, string s)
        {
            b.Append('"');
            if (s != null)
                foreach (char c in s)
                {
                    switch (c)
                    {
                        case '"': b.Append("\\\""); break;
                        case '\\': b.Append("\\\\"); break;
                        case '\n': b.Append("\\n"); break;
                        case '\r': b.Append("\\r"); break;
                        case '\t': b.Append("\\t"); break;
                        default:
                            if (c < ' ') b.Append("\\u").Append(((int)c).ToString("x4", Inv));
                            else b.Append(c);
                            break;
                    }
                }
            b.Append('"');
        }
    }

    // U-315: on the app's object (GameAnalyticsSink.Start): the sends, the 5 s flush, one last send when the app leaves
    public class GameAnalyticsPump : MonoBehaviour
    {
        [NonSerialized] public GameAnalyticsSink sink;
        void Update() { if (sink != null) sink.Tick(Time.unscaledDeltaTime); }
        void OnApplicationPause(bool pause) { if (pause && sink != null) sink.Pause(); }
        void OnApplicationQuit() { if (sink != null) sink.Pause(); }
    }

#if UNITY_EDITOR
    // U-315: the fake GameAnalytics collector of tools/bench/u315.cs (Editor only; the game never uses it). It checks what the
    // real one checks, as far as this repo knows it (REST API v2: the HMAC of the exact body, gzip, the JSON, the default
    // annotations, each category's fields), keeps the valid events and answers like the real one on demand.
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public sealed class FakeGaServer : IGaTransport
    {
        public int downFor, errFor, errCode = 500;   // the next N posts: no answer / answered errCode
        public int initCode;                          // > 0: every init answered this status (400, 404: an init route refused or gone)
        public bool unauthorized, disabled;           // every post 401 / the init says "enabled": false
        public int maxEvents;                         // > 0: a batch with more events is answered 413
        public string badId;                          // design events with this event_id are refused (400), the rest taken
        public long shift = 3600;                     // the init's server_ts = now + shift
        public bool hold;                             // answers wait for Release(): a request in flight
        public bool quick;                            // 200 to everything, no checks (tools/bench/u315.cs perf: the sink's own cost)
        public int posts, initPosts, inits, eventPosts, gzipped, too413, answered400;   // inits = answered 200 "enabled": true
        public readonly List<int> batches = new List<int>();   // events per batch the collector took (200 / 400)
        public readonly List<Dictionary<string, object>> got = new List<Dictionary<string, object>>();
        public readonly List<string> problems = new List<string>();
        public string lastBody, lastAuth;
        readonly byte[] secret;
        readonly string key;
        readonly List<Action> held = new List<Action>();

        const string P = @"[A-Za-z0-9 \-_\.\(\)\!\?]{1,64}";
        static readonly System.Text.RegularExpressions.Regex Os = new System.Text.RegularExpressions.Regex(@"^(ios|android|mac_osx|windows|linux|webgl) [0-9]{1,5}(\.[0-9]{1,5}){0,2}$");
        static readonly System.Text.RegularExpressions.Regex Uuid = new System.Text.RegularExpressions.Regex("^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$");
        static readonly System.Text.RegularExpressions.Regex Prog = new System.Text.RegularExpressions.Regex("^(Start|Fail|Complete):" + P + "(:" + P + "){0,2}$");
        static readonly System.Text.RegularExpressions.Regex Des = new System.Text.RegularExpressions.Regex("^" + P + "(:" + P + "){0,4}$");
        static readonly System.Text.RegularExpressions.Regex Res = new System.Text.RegularExpressions.Regex("^(Sink|Source):[A-Za-z]{1,64}:" + P + ":" + P + "$");
        static readonly System.Text.RegularExpressions.Regex Biz = new System.Text.RegularExpressions.Regex("^" + P + ":" + P + "$");
        static readonly System.Text.RegularExpressions.Regex Cur = new System.Text.RegularExpressions.Regex("^[A-Z]{3}$");
        static readonly string[] Common = { "v", "user_id", "client_ts", "sdk_version", "os_version", "manufacturer", "device", "platform", "session_id", "session_num", "build", "category" };

        public FakeGaServer(string gameKey, string secretKey) { key = gameKey; secret = Encoding.UTF8.GetBytes(secretKey ?? ""); }

        public int Held { get { return held.Count; } }
        public void Release() { var h = held.ToArray(); held.Clear(); foreach (var a in h) a(); }
        public void Tick() { }

        public void Post(string url, byte[] body, string auth, bool gzip, Action<int, string> done)
        {
            posts++;
            int status; string text;
            Answer(url, body, auth, gzip, out status, out text);
            if (hold) { held.Add(() => done(status, text)); return; }
            done(status, text);
        }

        void Answer(string url, byte[] body, string auth, bool gzip, out int status, out string text)
        {
            status = 200; text = "{}"; lastAuth = auth;
            bool isInit = url.EndsWith("/init", StringComparison.Ordinal);
            if (isInit) initPosts++; else eventPosts++;
            if (quick)
            {
                if (isInit) { inits++; text = "{\"enabled\":true,\"server_ts\":" + DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture) + ",\"flags\":[]}"; }
                return;
            }
            if (downFor > 0) { downFor--; status = 0; text = "no answer (bench)"; return; }
            if (errFor > 0) { errFor--; status = errCode; text = "error " + errCode + " (bench)"; return; }
            if (unauthorized) { status = 401; text = "unauthorized (bench)"; return; }
            if (isInit && initCode > 0) { status = initCode; text = "init " + initCode + " (bench)"; return; }
            if (auth != GameAnalyticsSink.Hmac(secret, body)) { problems.Add("Authorization is not the HMAC of the body"); status = 401; text = "bad hmac"; return; }
            bool isGz = body.Length >= 2 && body[0] == 0x1f && body[1] == 0x8b;
            if (gzip != isGz) problems.Add("Content-Encoding gzip " + gzip + " but the body is " + (isGz ? "" : "not ") + "gzip");
            byte[] raw = body;
            if (isGz) { raw = Gunzip(body); gzipped++; if (raw == null) { problems.Add("the gzip does not open"); status = 400; text = "bad gzip"; return; } }
            string json = Encoding.UTF8.GetString(raw);
            lastBody = json;
            object parsed;
            try { parsed = MiniJson.Parse(json); } catch (Exception e) { problems.Add("json: " + e.Message); status = 400; text = "bad json"; return; }
            string root = "/v2/" + key + "/";
            if (isInit)
            {
                if (!disabled) inits++;
                if (!url.EndsWith(root + "init", StringComparison.Ordinal)) problems.Add("init url " + url);
                var o = parsed as Dictionary<string, object>;
                if (o == null) problems.Add("init body is not an object");
                else
                {
                    string os = o.S("os_version"), pf = o.S("platform");
                    if (os == null || !Os.IsMatch(os) || pf == null || !os.StartsWith(pf + " ", StringComparison.Ordinal)) problems.Add("init platform / os_version " + pf + " / " + os);
                    if (o.S("sdk_version") != "rest api v2") problems.Add("init sdk_version " + o.S("sdk_version"));
                    if (o.Count != 3) problems.Add("init has " + o.Count + " fields");
                }
                text = "{\"enabled\":" + (disabled ? "false" : "true") + ",\"server_ts\":"
                    + (DateTimeOffset.UtcNow.ToUnixTimeSeconds() + shift).ToString(CultureInfo.InvariantCulture) + ",\"flags\":[]}";
                return;
            }
            if (!url.EndsWith(root + "events", StringComparison.Ordinal)) { problems.Add("events url " + url); status = 404; text = "not found"; return; }
            var list = parsed as List<object>;
            if (list == null) { problems.Add("the events body is not an array"); status = 400; text = "not an array"; return; }
            if (maxEvents > 0 && list.Count > maxEvents) { too413++; status = 413; text = "too large (bench)"; return; }
            var bad = new StringBuilder();
            foreach (var x in list)
            {
                var e = x as Dictionary<string, object>;
                string why = e == null ? "an event is not an object" : Check(e);
                bool onPurpose = why == null && badId != null && e.S("event_id") == badId;
                if (why != null) problems.Add(why + " :: " + Short(e));
                if (why != null || onPurpose)
                {
                    bad.Append(bad.Length > 0 ? "," : "").Append("{\"errors\":[{\"error_type\":\"bench\",\"path\":\"/event_id\"}]}");
                    continue;
                }
                got.Add(e);
            }
            batches.Add(list.Count);
            if (bad.Length > 0) { answered400++; status = 400; text = "[" + bad + "]"; }
        }

        // the collector's checks as this repo understands them (unity/docs/analytics-events.md §5)
        static string Check(Dictionary<string, object> e)
        {
            if (Num(e, "v") != 2) return "v is not 2";
            if (!Text(e, "user_id", 64)) return "user_id";
            if (!Int(e, "client_ts") || Num(e, "client_ts") < 1e9) return "client_ts";
            if (e.S("sdk_version") != "rest api v2") return "sdk_version";
            string os = e.S("os_version"), pf = e.S("platform");
            if (os == null || !Os.IsMatch(os)) return "os_version " + os;
            if (pf == null || !os.StartsWith(pf + " ", StringComparison.Ordinal)) return "platform " + pf;
            if (!Text(e, "manufacturer", 64)) return "manufacturer";
            if (!Text(e, "device", 64)) return "device";
            string sid = e.S("session_id");
            if (sid == null || !Uuid.IsMatch(sid)) return "session_id " + sid;
            if (!Int(e, "session_num") || Num(e, "session_num") < 1) return "session_num";
            if (e.ContainsKey("build") && !Text(e, "build", 32)) return "build";
            string cat = e.S("category"), id = e.S("event_id");
            switch (cat)
            {
                case "user": return Only(e);
                case "session_end":
                    return Int(e, "length") && Num(e, "length") >= 0 ? Only(e, "length") : "session_end length";
                case "progression":
                {
                    if (id == null || !Prog.IsMatch(id)) return "progression event_id " + id;
                    bool start = id.StartsWith("Start:", StringComparison.Ordinal), complete = id.StartsWith("Complete:", StringComparison.Ordinal);
                    if (start && (e.ContainsKey("attempt_num") || e.ContainsKey("score"))) return "Start with attempt_num / score";
                    if (complete && (!Int(e, "attempt_num") || Num(e, "attempt_num") < 1)) return "Complete without attempt_num";
                    if (!complete && e.ContainsKey("attempt_num")) return "attempt_num on " + id;
                    if (e.ContainsKey("score") && !Int(e, "score")) return "score";
                    return Only(e, "event_id", "attempt_num", "score");
                }
                case "design":
                    if (id == null || !Des.IsMatch(id)) return "design event_id " + id;
                    if (e.ContainsKey("value") && !(e["value"] is double)) return "design value";
                    return Only(e, "event_id", "value");
                case "resource":
                {
                    if (id == null || !Res.IsMatch(id)) return "resource event_id " + id;
                    if (!(e.ContainsKey("amount") && e["amount"] is double)) return "resource amount";
                    double amt = Num(e, "amount");
                    if (id.StartsWith("Sink:", StringComparison.Ordinal) ? amt >= 0 : amt <= 0) return "resource amount sign " + amt + " on " + id;
                    return Only(e, "event_id", "amount");
                }
                case "business":
                    if (id == null || !Biz.IsMatch(id)) return "business event_id " + id;
                    if (!Int(e, "amount") || Num(e, "amount") < 0) return "business amount";
                    if (e.S("currency") == null || !Cur.IsMatch(e.S("currency"))) return "business currency";
                    if (!Int(e, "transaction_num") || Num(e, "transaction_num") < 1) return "business transaction_num";
                    return Only(e, "event_id", "amount", "currency", "transaction_num");
                case "error":
                {
                    string sev = e.S("severity"), msg = e.S("message");
                    if (sev != "debug" && sev != "info" && sev != "warning" && sev != "error" && sev != "critical") return "error severity " + sev;
                    if (msg == null || msg.Length == 0 || msg.Length > 8192) return "error message";
                    return Only(e, "severity", "message");
                }
                default: return "category " + cat;
            }
        }

        static string Only(Dictionary<string, object> e, params string[] own)
        {
            foreach (var k in e.Keys)
                if (Array.IndexOf(Common, k) < 0 && Array.IndexOf(own, k) < 0) return "field " + k + " on " + e.S("category");
            return null;
        }

        static double Num(Dictionary<string, object> e, string k) { object v; return e.TryGetValue(k, out v) && v is double ? (double)v : double.NaN; }
        static bool Int(Dictionary<string, object> e, string k) { double d = Num(e, k); return !double.IsNaN(d) && Math.Floor(d) == d; }
        static bool Text(Dictionary<string, object> e, string k, int max) { string s = e.S(k); return s != null && s.Length > 0 && s.Length <= max; }

        static string Short(Dictionary<string, object> e)
        {
            if (e == null) return "-";
            return (e.S("category") ?? "?") + " " + (e.S("event_id") ?? "");
        }

        static byte[] Gunzip(byte[] gz)
        {
            try
            {
                using (var i = new MemoryStream(gz))
                using (var z = new GZipStream(i, CompressionMode.Decompress))
                using (var o = new MemoryStream())
                {
                    z.CopyTo(o);
                    return o.ToArray();
                }
            }
            catch (Exception) { return null; }
        }
    }
#endif
}
