// U-217 (M6; Lead 01/01/2027: the store build sent no event at all, and with nothing measured no ad campaign can run): the
// analytics frame, before any SDK. Every Services.Analytics.Event lands in AnalyticsLog: one JSON object per line in a file on the
// phone, Application.persistentDataPath/analytics/events.jsonl (moved to events.1.jsonl past 1 MB, so ~2 MB at most), in release
// builds too. Nothing leaves the phone: no network, no account, no key, no device or advertising id, no name, no location.
// Events and fields: unity/docs/analytics-events.md (the list of unity/.loop/run/product-loop/UA-PLAN.md §5.2).
// A real SDK (GameAnalytics first, UA-PLAN §5.1) comes later as AnalyticsLog.Forward: an IAnalytics that gets every event right
// after it is written here. Khai makes its account; its key never goes into this public repo.
//
// Every line also gets: t (UTC unix seconds), ev, seq (order within this app run), build (Application.version), bguid (the first
// 8 characters of the build GUID: tells two builds of one version apart), platform (ios / android / editor / ...), country (the
// region of the phone's language setting, not where it is), day_since_install, session_n (app cold starts, Save.D.shop.sess).
// level_start / level_end / level_quit get try_n (tries of that level file on this phone) and level_end / level_quit get sec
// (foreground seconds since its level_start) when the caller did not set them.
// The frame sends by itself: session_start / session_resume / session_end (AnalyticsPump: into the background = end, back within
// 30 s = resume, later = a new start), error (the first 10 different errors / exceptions of a run) and low_fps (a 5 s stretch
// under 20 fps inside a level, once a try).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

namespace CityBlast
{
    // Services.Analytics in every build (Services.cs)
    public class LocalAnalytics : IAnalytics
    {
        public void Event(string name, Dictionary<string, object> p = null) { AnalyticsLog.Write(name, p); }
    }

    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]   // U-18: UAL0010/0013
    public static class AnalyticsLog
    {
        public const long MaxBytes = 1024 * 1024;   // events.jsonl moves to events.1.jsonl past this (the older .1 is dropped)
        public const int MaxErrors = 10;             // different error / exception messages written in one app run
        public const float LowFps = 20f, FpsWindow = 5f, ResumeGap = 30f, FlushEvery = 5f;
        public const int FlushChars = 8192;          // the buffer goes to the file at this size, at the urgent events, every 5 s
        // tries per level file, "slot:n,slot:n", in its own key: apart from the save, so a Restart from Level 1 keeps counting
        const string TriesKey = "cityblast.analytics.tries";

        public static IAnalytics Forward;   // the real SDK adapter later; null = the file only

        static readonly StringBuilder buf = new StringBuilder(), line = new StringBuilder();
        static readonly Dictionary<string, int> counts = new Dictionary<string, int>();
        static readonly Dictionary<int, int> tries = new Dictionary<int, int>();
        static readonly HashSet<string> errSeen = new HashSet<string>();
        static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);
        static string dir, file, build, bguid, platform, country, device, last;
        static bool began, triesRead, writing, broken, sessionOpen, lowFpsSent;
        static int seq, total, fails, errN, curLevel, curSlot, fpsN;
        static long written, pausedTicks;
        static float flushT, sessionSec, levelSec, fpsT;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {   // Enter Play Mode without a domain reload: a new run
            Application.logMessageReceived -= OnLog;
            Forward = null; buf.Length = 0; line.Length = 0; counts.Clear(); tries.Clear(); errSeen.Clear();
            dir = file = build = bguid = platform = country = device = last = null;
            began = triesRead = writing = broken = sessionOpen = lowFpsSent = false;
            seq = total = fails = errN = curLevel = curSlot = fpsN = 0;
            written = pausedTicks = 0;
            flushT = sessionSec = levelSec = fpsT = 0f;
        }

        // read by tools/bench/u217.cs
        public static string FilePath { get { Paths(); return file; } }
        public static int Total { get { return total; } }
        public static int Count(string ev) { int n; return ev != null && counts.TryGetValue(ev, out n) ? n : 0; }
        public static string Last { get { return last; } }
        public static int Pending { get { return buf.Length; } }

        // App.Awake, right after Save.Load and GameClock.Read: the pump on the app's object, the error hook, session_start
        public static void Begin(GameObject host)
        {
            if (began) return;
            began = true;
            Paths();
            try
            {
                if (File.Exists(file)) { long n = new FileInfo(file).Length; if (n > MaxBytes) Rotate(); else written = n; }
            }
            catch (Exception) { }
            Application.logMessageReceived -= OnLog;
            Application.logMessageReceived += OnLog;
            if (host != null && host.GetComponent<AnalyticsPump>() == null) host.AddComponent<AnalyticsPump>();
            sessionOpen = true; sessionSec = 0f;
            Write("session_start", new Dictionary<string, object> { { "kind", "cold" } });
        }

        // ---------------------------------------------------------------- one event
        public static void Write(string ev, Dictionary<string, object> p)
        {
            if (string.IsNullOrEmpty(ev) || writing) return;
            writing = true;
            var q = p != null ? new Dictionary<string, object>(p) : new Dictionary<string, object>();   // the caller's stays as it was
            try
            {
                Statics();
                Context(ev, q);
                seq++; total++;
                int c; counts.TryGetValue(ev, out c); counts[ev] = c + 1;
                line.Length = 0;
                line.Append("{\"t\":").Append(DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture));
                line.Append(",\"ev\":"); Str(line, ev);
                line.Append(",\"seq\":").Append(seq.ToString(CultureInfo.InvariantCulture));
                foreach (var kv in q)
                {
                    if (kv.Key == null || kv.Key == "t" || kv.Key == "ev" || kv.Key == "seq") continue;
                    line.Append(','); Str(line, kv.Key); line.Append(':'); Val(line, kv.Value);
                }
                Common(line, q);
                line.Append('}');
                last = line.ToString();
                buf.Append(last).Append('\n');
                if (Debug.isDebugBuild)
                {   // the old LogAnalytics console line (Editor and Development builds only)
                    var s = new StringBuilder("[analytics] ").Append(ev);
                    foreach (var kv in q) s.Append(' ').Append(kv.Key).Append('=').Append(Convert.ToString(kv.Value, CultureInfo.InvariantCulture));
                    Debug.Log(s.ToString());
                }
                if (buf.Length >= FlushChars || Urgent(ev)) Flush();
            }
            catch (Exception) { }
            finally { writing = false; }
            if (Forward != null) { try { Forward.Event(ev, q); } catch (Exception) { } }
        }

        static bool Urgent(string ev)
        {
            return ev == "level_end" || ev == "level_quit" || ev == "level_continue" || ev == "session_end" || ev == "iap_purchase"
                || ev == "iap_fail" || ev == "error";
        }

        // the level the player is in (from level_start), try_n, sec
        static void Context(string ev, Dictionary<string, object> q)
        {
            if (ev == "level_start")
            {
                curLevel = Int(q, "level"); curSlot = Int(q, "slot");
                levelSec = 0f; fpsT = 0f; fpsN = 0; lowFpsSent = false;
                if (!q.ContainsKey("try_n")) q["try_n"] = NextTry(curSlot);
            }
            else if (ev == "level_end" || ev == "level_quit")
            {
                int slot = q.ContainsKey("slot") ? Int(q, "slot") : curSlot;
                if (!q.ContainsKey("sec")) q["sec"] = R1(levelSec);
                if (!q.ContainsKey("try_n")) q["try_n"] = Tries(slot);
            }
        }

        static void Common(StringBuilder b, Dictionary<string, object> q)
        {
            Pair(b, q, "build", build); Pair(b, q, "bguid", bguid); Pair(b, q, "platform", platform); Pair(b, q, "country", country);
            int day = 0, sess = 0;
            if (Save.D != null && Save.D.shop != null)
            {
                int f = Save.D.shop.offer.firstDay, d = GameClock.Day;
                if (f > 0 && d >= f) day = d - f;
                sess = Save.D.shop.sess;
            }
            PairInt(b, q, "day_since_install", day); PairInt(b, q, "session_n", sess);
        }

        static void Pair(StringBuilder b, Dictionary<string, object> q, string k, string v)
        {
            if (q.ContainsKey(k)) return;
            b.Append(','); Str(b, k); b.Append(':'); Str(b, v ?? "");
        }

        static void PairInt(StringBuilder b, Dictionary<string, object> q, string k, int v)
        {
            if (q.ContainsKey(k)) return;
            b.Append(','); Str(b, k); b.Append(':').Append(v.ToString(CultureInfo.InvariantCulture));
        }

        // ---------------------------------------------------------------- the file
        static void Paths()
        {
            if (file != null) return;
            dir = Path.Combine(Application.persistentDataPath, "analytics");
            file = Path.Combine(dir, "events.jsonl");
        }

        public static void Flush()
        {
            if (buf.Length == 0) return;
            if (broken) { buf.Length = 0; return; }   // the disk said no three times in a row: stop trying this run
            Paths();
            string s = buf.ToString(); buf.Length = 0; flushT = 0f;
            try
            {
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.AppendAllText(file, s, Utf8);
                written += Utf8.GetByteCount(s); fails = 0;
                if (written > MaxBytes) Rotate();
            }
            catch (Exception)
            {
                fails++;
                if (fails >= 3) broken = true;
                else if (s.Length + buf.Length < 65536) buf.Insert(0, s);   // try again at the next flush
            }
        }

        static void Rotate()
        {
            try
            {
                string old = Path.Combine(dir, "events.1.jsonl");
                if (File.Exists(old)) File.Delete(old);
                if (File.Exists(file)) File.Move(file, old);
            }
            catch (Exception) { }
            written = 0;
        }

        // ---------------------------------------------------------------- the pump (AnalyticsPump)
        public static void Tick(float udt, bool inLevel)
        {
            float dt = Mathf.Min(Mathf.Max(0f, udt), 1f);   // a frame after a long stall counts 1 s at most
            sessionSec += dt; flushT += dt;
            if (inLevel)
            {
                levelSec += dt;
                if (!lowFpsSent)
                {
                    fpsT += dt; fpsN++;
                    if (fpsT >= FpsWindow)
                    {
                        float f = fpsN / fpsT;
                        if (f < LowFps)
                        {
                            lowFpsSent = true;
                            Write("low_fps", new Dictionary<string, object>
                            {
                                { "level", curLevel }, { "fps", R1(f) }, { "device", device ?? "" }, { "q", QualitySettings.GetQualityLevel() },
                                { "w", Screen.width }, { "h", Screen.height }
                            });
                        }
                        fpsT = 0f; fpsN = 0;
                    }
                }
            }
            else { fpsT = 0f; fpsN = 0; }
            if (flushT >= FlushEvery) { flushT = 0f; Flush(); }
        }

        public static void OnPause(bool pause)
        {
            if (!began) return;
            if (pause)
            {
                pausedTicks = DateTime.UtcNow.Ticks;
                if (sessionOpen)
                {
                    sessionOpen = false;
                    Write("session_end", new Dictionary<string, object> { { "sec", R1(sessionSec) }, { "why", "pause" } });
                    sessionSec = 0f;
                }
                Flush();
                return;
            }
            if (pausedTicks == 0) return;   // a first "not paused" after the start is not a return
            double away = (DateTime.UtcNow.Ticks - pausedTicks) / (double)TimeSpan.TicksPerSecond;
            pausedTicks = 0;
            if (away < 0) away = 0;
            sessionOpen = true; sessionSec = 0f;
            if (away >= ResumeGap) Write("session_start", new Dictionary<string, object> { { "kind", "back" }, { "away", Mathf.Round((float)away) } });
            else Write("session_resume", new Dictionary<string, object> { { "away", R1((float)away) } });
        }

        public static void OnQuit()
        {
            if (!began) return;
            if (sessionOpen)
            {
                sessionOpen = false;
                Write("session_end", new Dictionary<string, object> { { "sec", R1(sessionSec) }, { "why", "quit" } });
            }
            Flush();
            Application.logMessageReceived -= OnLog;   // leaving Play in the Editor: no edit-mode errors in the file
        }

        // error: the first line of the message (paths cut out), the first frame of the stack, the level it happened in
        static void OnLog(string cond, string stack, LogType type)
        {
            if (writing || (type != LogType.Exception && type != LogType.Error && type != LogType.Assert)) return;
            if (errN >= MaxErrors) return;
            string msg = Scrub(FirstLine(cond, 160));
            if (msg.Length > 120) msg = msg.Substring(0, 120);
            if (msg.Length == 0 || errSeen.Contains(msg)) return;
            errSeen.Add(msg); errN++;
            string where = FirstLine(stack, 200);
            int at = where.IndexOf(" (at ", StringComparison.Ordinal);   // Editor / Mono: " (at Assets/Scripts/Game.cs:12)"
            if (at < 0) at = where.IndexOf(" [0x", StringComparison.Ordinal);   // IL2CPP: " [0x00000] in <...>:0"
            if (at >= 0) where = where.Substring(0, at);
            if (where.Length > 100) where = where.Substring(0, 100);
            Statics();
            bool inLv = App.I != null && App.I.InLevel;
            Write("error", new Dictionary<string, object>
            {
                { "kind", type == LogType.Exception ? "exception" : type == LogType.Assert ? "assert" : "error" },
                { "msg", msg }, { "where", where }, { "level", inLv ? curLevel : 0 }, { "device", device ?? "" }
            });
        }

        static string FirstLine(string s, int max)
        {
            if (string.IsNullOrEmpty(s)) return "";
            int n = s.IndexOf('\n'); if (n >= 0) s = s.Substring(0, n);
            s = s.Trim();
            return s.Length > max ? s.Substring(0, max) : s;
        }

        // a long word with a slash in it is a file path (it can name the app's folder on the phone): "<path>"
        static string Scrub(string s)
        {
            if (s.IndexOf('/') < 0 && s.IndexOf('\\') < 0) return s;
            var w = s.Split(' ');
            for (int i = 0; i < w.Length; i++) if ((w[i].IndexOf('/') >= 0 || w[i].IndexOf('\\') >= 0) && w[i].Length > 12) w[i] = "<path>";
            return string.Join(" ", w);
        }

        // ---------------------------------------------------------------- once a run
        static void Statics()
        {
            if (build != null) return;
            build = Application.version ?? "";
            string g = Application.buildGUID ?? "";
            bguid = g.Length > 8 ? g.Substring(0, 8) : g;
            platform = PlatformName(Application.platform);
            country = Region();
            device = SystemInfo.deviceModel ?? "";
        }

        static string PlatformName(RuntimePlatform p)
        {
            switch (p)
            {
                case RuntimePlatform.IPhonePlayer: return "ios";
                case RuntimePlatform.Android: return "android";
                case RuntimePlatform.OSXEditor: case RuntimePlatform.WindowsEditor: case RuntimePlatform.LinuxEditor: return "editor";
                case RuntimePlatform.OSXPlayer: return "mac";
                case RuntimePlatform.WindowsPlayer: return "windows";
                case RuntimePlatform.WebGLPlayer: return "web";
                default: return p.ToString().ToLowerInvariant();
            }
        }

        // two letters (VN, US ...) from the phone's language / region setting; "" when it has none
        static string Region()
        {
            string r = "";
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var loc = new AndroidJavaClass("java.util.Locale"))
                using (var d = loc.CallStatic<AndroidJavaObject>("getDefault"))
                    r = d.Call<string>("getCountry");
            }
            catch (Exception) { r = ""; }
#endif
            if (string.IsNullOrEmpty(r))
            {
                try
                {
                    string n = CultureInfo.CurrentCulture.Name ?? "";
                    int i = n.LastIndexOf('-');
                    if (i >= 0 && i + 1 < n.Length) r = n.Substring(i + 1);
                }
                catch (Exception) { r = ""; }
            }
            if (r == null || r.Length != 2) return "";
            return r.ToUpperInvariant();
        }

        // ---------------------------------------------------------------- tries per level file
        static void ReadTries()
        {
            if (triesRead) return;
            triesRead = true; tries.Clear();
            string s = PlayerPrefs.GetString(TriesKey, "");
            if (string.IsNullOrEmpty(s)) return;
            foreach (var part in s.Split(','))
            {
                int c = part.IndexOf(':'); if (c <= 0) continue;
                int slot, n;
                if (int.TryParse(part.Substring(0, c), NumberStyles.Integer, CultureInfo.InvariantCulture, out slot)
                    && int.TryParse(part.Substring(c + 1), NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) tries[slot] = n;
            }
        }

        static int Tries(int slot) { ReadTries(); int n; return tries.TryGetValue(slot, out n) ? n : 0; }

        static int NextTry(int slot)
        {
            ReadTries();
            int n; tries.TryGetValue(slot, out n); n++; tries[slot] = n;
            var sb = new StringBuilder();
            foreach (var kv in tries)
            {
                if (sb.Length > 0) sb.Append(',');
                sb.Append(kv.Key.ToString(CultureInfo.InvariantCulture)).Append(':').Append(kv.Value.ToString(CultureInfo.InvariantCulture));
            }
            PlayerPrefs.SetString(TriesKey, sb.ToString());
            PlayerPrefs.Save();
            return n;
        }

        // ---------------------------------------------------------------- JSON
        static float R1(float x) { return Mathf.Round(x * 10f) / 10f; }

        static int Int(Dictionary<string, object> q, string k)
        {
            object v; if (!q.TryGetValue(k, out v) || v == null) return 0;
            if (v is int) return (int)v;
            if (v is long) return (int)(long)v;
            if (v is float) return Mathf.RoundToInt((float)v);
            if (v is double) return (int)Math.Round((double)v);
            int n; return int.TryParse(Convert.ToString(v, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out n) ? n : 0;
        }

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
                            if (c < ' ') b.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                            else b.Append(c);
                            break;
                    }
                }
            b.Append('"');
        }

        static void Val(StringBuilder b, object v)
        {
            if (v == null) { b.Append("null"); return; }
            if (v is bool) { b.Append((bool)v ? "true" : "false"); return; }
            if (v is int || v is long || v is short || v is byte || v is uint || v is ulong || v is sbyte || v is ushort)
            {
                b.Append(Convert.ToString(v, CultureInfo.InvariantCulture)); return;
            }
            if (v is float || v is double || v is decimal)
            {
                double d = Convert.ToDouble(v, CultureInfo.InvariantCulture);
                if (double.IsNaN(d) || double.IsInfinity(d)) { b.Append("null"); return; }
                b.Append(Math.Round(d, 4).ToString("R", CultureInfo.InvariantCulture)); return;
            }
            Str(b, Convert.ToString(v, CultureInfo.InvariantCulture));
        }
    }

    // U-217: on the app's object (AnalyticsLog.Begin): seconds in the foreground and in a level, the 5 s flush, the session lines
    public class AnalyticsPump : MonoBehaviour
    {
        void Update() { AnalyticsLog.Tick(Time.unscaledDeltaTime, App.I != null && App.I.InLevel); }
        void OnApplicationPause(bool pause) { AnalyticsLog.OnPause(pause); }
        void OnApplicationQuit() { AnalyticsLog.OnQuit(); }
    }
}
