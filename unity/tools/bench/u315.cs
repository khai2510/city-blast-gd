// U-315 (PREP 318, not run yet): the BODY of an MCP execute_code call (Play mode, after App started, Home on screen). Not in Assets.
// GameAnalyticsSink (Assets/Scripts/GameAnalyticsSink.cs, unity/docs/analytics-events.md §5) against FakeGaServer (same file,
// Editor only): no request leaves the Editor, except the opt-in sandbox job (SANDBOX below, false unless the Lead says so).
// Jobs, in this order:
//   gate      in the Editor nothing is attached: Current / Forward null, no web request, no pump, no GaKeys.json, no real
//             ga-queue.txt, ReleaseOn false; GameAnalyticsSink.Decide on 10 rows; Version / Part / LevelCode
//   init      one init, the offset from server_ts (the fake is 3600 s ahead), user_id in PlayerPrefs, client_ts = own time + offset
//   map       26 frame events (session, levels 1 / 3 / 4 with a lose saved by Play On, a retry and a quit, coins, a booster, a mock
//             and a real purchase, an error, low_fps, an odd name, session_end) -> the 26 GameAnalytics events in order, 0 problems
//   offline   no network for 100 s: 4 init tries, nothing lost; Close, a new sink reads 31 and sends each once; file empty after
//   kill      killed after a send (acked saved, the file still has the lines): nothing sent twice; urgent lines on disk at once;
//             killed between "delete" and "move" of a rewrite: the .tmp is read
//   inflight  one request at a time; an answer removes only what it carried; the 120 s watchdog; a late answer
//   retry     500, 500, 200: posts 20 s then 40 s apart, nothing dropped; 429 the same
//   bad400    the collector takes the valid events of a batch and answers 400: the batch is not sent again
//   size413   413 halves the batch: 35 -> 17 -> 8, all 35 taken once
//   auth401   a wrong secret: init 401, stop, queue kept; events 401: stop, queue kept
//   disabled  the init says "enabled": false: no event post
//   offinit   the init without network: 10 / 20 / 40 / 80 s apart, then the events go; init 404 / 400: the events go anyway
//   cap       5200 events offline: 4699 wait, 501 dropped, acked 501; reload 4699; seq goes on
//   perf      Event() us each, one batch of 100 (JSON + gzip + HMAC) ms, 1000 idle Ticks allocate nothing
//   web       WebTransport to a closed local port: one answer, status 0; a second post while one is out: status 0 at once
//   live      L1 with its lesson, the sink as AnalyticsLog.Forward: Start / Complete:L001, tutorial, level_win coins, 0 problems
//   sandbox   (SANDBOX only) the map job's 26 events through WebTransport to GameAnalytics' public sandbox (its documented demo
//             keys, made-up events): 200, or the 400 text that says which field the real collector refuses
// PlayerPrefs under cityblast.gabench. and /tmp/cbm/ga-bench go at the end; the save, the tries key and AnalyticsLog.Forward go back
// as they were. Writes /tmp/cbm/u315.txt ("DONE" last line) and the map job's batch to /tmp/cbm/u315-map.json.
Application.runInBackground = true;
bool SANDBOX = false;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var fStock = tG.GetField("stock", BF);
var mPlace = tG.GetMethod("Place", BF); var mBlast = tG.GetMethod("Blast", BF);
string outp = "/tmp/cbm/u315.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string GK = "b0b0b0b0b0b0b0b0b0b0b0b0b0b0b0b0", SK = "5ec5ec5ec5ec5ec5ec5ec5ec5ec5ec5ec5ec5ec5", PF = "cityblast.gabench.";
string root = "/tmp/cbm/ga-bench";
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
string TK = "cityblast.analytics.tries"; bool hadTries = PlayerPrefs.HasKey(TK); string tries0 = PlayerPrefs.GetString(TK, "");
var fwd0 = CityBlast.AnalyticsLog.Forward;
var inv = System.Globalization.CultureInfo.InvariantCulture;
int k = 0, stage = 0, placed = 0, pass = 0, fail = 0; double t0 = 0, tJob = 0, tPrev = 0;
object last = null;
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
System.Action<bool, string> Check = (ok, what) => { if (ok) pass++; else fail++; W((ok ? "  PASS " : "  FAIL ") + what); };
System.Action clearPrefs = () => { foreach (var x in new[] { "uid", "sess", "txn", "tries", "acked" }) PlayerPrefs.DeleteKey(PF + x); PlayerPrefs.Save(); };
System.Func<string, string> dirOf = job => { string d = System.IO.Path.Combine(root, job); if (System.IO.Directory.Exists(d)) System.IO.Directory.Delete(d, true); return d; };
System.Func<CityBlast.FakeGaServer> fake = () => new CityBlast.FakeGaServer(GK, SK);
System.Func<CityBlast.FakeGaServer, string, CityBlast.GameAnalyticsSink> mk = (f, d) => new CityBlast.GameAnalyticsSink(GK, SK, null, f, d, PF);
System.Action<CityBlast.GameAnalyticsSink, float, float> run = (s, sec, step) => { int n = (int)System.Math.Round(sec / step); for (int i = 0; i < n; i++) s.Tick(step); };
System.Func<string, int> lineCount = path => System.IO.File.Exists(path) ? System.IO.File.ReadAllLines(path).Length : 0;
System.Func<Dictionary<string, object>, string, string> S = (e, key) => { object v; return e != null && e.TryGetValue(key, out v) ? v as string : null; };
System.Func<Dictionary<string, object>, string, double> N = (e, key) => { object v; return e != null && e.TryGetValue(key, out v) && v is double ? (double)v : double.NaN; };
System.Func<Dictionary<string, object>, string> sig = e => { string c = S(e, "category") ?? "?", id = S(e, "event_id"); return id != null ? c + " " + id : c; };
System.Func<List<Dictionary<string, object>>, string, Dictionary<string, object>> find = (l, sg) => l.Find(e => sig(e) == sg);
System.Func<List<Dictionary<string, object>>, string, int> countOf = (l, id) => l.FindAll(e => S(e, "event_id") == id).Count;
System.Func<List<int>, string> join = l => { var sb = new System.Text.StringBuilder(); foreach (var x in l) { if (sb.Length > 0) sb.Append(','); sb.Append(x); } return sb.ToString(); };
System.Func<List<float>, string> joinF = l => { var sb = new System.Text.StringBuilder(); foreach (var x in l) { if (sb.Length > 0) sb.Append(' '); sb.Append(x.ToString("0.0", inv)); } return sb.ToString(); };
System.Func<object[], Dictionary<string, object>> D = a => { var d = new Dictionary<string, object>(); for (int i = 0; i + 1 < a.Length; i += 2) d[(string)a[i]] = a[i + 1]; return d; };
System.Action<CityBlast.FakeGaServer> problems = f => { for (int i = 0; i < f.problems.Count && i < 5; i++) W("    problem: " + f.problems[i]); };
// the map job's frame events (the sandbox job sends them too)
var seqEv = new List<KeyValuePair<string, Dictionary<string, object>>>();
System.Action<string, object[]> E = (n, a) => seqEv.Add(new KeyValuePair<string, Dictionary<string, object>>(n, D(a)));
E("session_start", new object[] { "kind", "cold" });
E("level_start", new object[] { "level", 1, "slot", 1, "try_n", 1 });
E("tutorial_step", new object[] { "level", 1, "slot", 1, "step", "l1_place", "done", false });
E("coin_delta", new object[] { "delta", 50, "source", "level_win", "balance", 150, "level", 1 });
E("level_end", new object[] { "level", 1, "slot", 1, "res", "win", "pct", 0.9667, "waves", 1, "tnt_used", 2, "tnt_left", 1, "sec", 21.4, "try_n", 1 });
E("level_start", new object[] { "level", 3, "slot", 3, "try_n", 1 });
E("level_end", new object[] { "level", 3, "slot", 3, "res", "lose", "pct", 0.5, "fail_reason", "out_of_tnt", "try_n", 1 });
E("level_continue", new object[] { "level", 3, "slot", 3, "wave", 2, "pct", 0.5, "via", "coins" });
E("coin_delta", new object[] { "delta", -900, "source", "rescue", "balance", 100, "level", 3 });
E("level_end", new object[] { "level", 3, "slot", 3, "res", "win", "pct", 0.9, "try_n", 1 });
E("level_start", new object[] { "level", 4, "slot", 4, "try_n", 1 });
E("level_end", new object[] { "level", 4, "slot", 4, "res", "lose", "pct", 0.3, "fail_reason", "waves", "try_n", 1 });
E("level_start", new object[] { "level", 4, "slot", 4, "retry", true, "try_n", 2 });
E("level_quit", new object[] { "level", 4, "slot", 4, "how", "home", "try_n", 2 });
E("level_start", new object[] { "level", 4, "slot", 4, "try_n", 3 });
E("level_end", new object[] { "level", 4, "slot", 4, "res", "win", "pct", 1.0, "try_n", 3 });
E("booster_use", new object[] { "key", "sky", "level", 4, "slot", 4, "source", "stock", "wave", 1 });
E("prelevel_pick", new object[] { "level", 5, "slot", 5, "picks", "wreck+net" });
E("iap_purchase", new object[] { "sku", "bench.coins_1", "id", "coins_1", "usd", 0.99, "mock", true });
E("iap_tap", new object[] { "sku", "bench.coins_2", "id", "coins_2", "usd", 4.99, "mock", false });
E("iap_purchase", new object[] { "sku", "bench.coins_2", "id", "coins_2", "usd", 4.99, "mock", false });
E("error", new object[] { "kind", "exception", "msg", "NullReferenceException: bench", "where", "Game.Tick", "level", 4, "device", "bench" });
E("low_fps", new object[] { "level", 4, "fps", 14.2, "device", "bench", "q", 2, "w", 1080, "h", 1920 });
E("weird event!", new object[] { "level", 2 });
E("bench_probe", new object[] { "job", "map" });
E("session_end", new object[] { "sec", 123.4, "why", "pause" });
var want = new[] { "user", "progression Start:L001", "design tutorial:l1_place", "resource Source:Coins:level_win:L001", "progression Complete:L001",
  "progression Start:L003", "design level_lose:out_of_tnt", "design level_continue:coins", "resource Sink:Coins:rescue:L003", "progression Complete:L003",
  "progression Start:L004", "design level_lose:waves", "progression Fail:L004", "progression Start:L004", "progression Fail:L004", "design level_quit:home",
  "progression Start:L004", "progression Complete:L004", "design booster:sky:stock", "design prelevel_pick:wreck_net", "design iap_tap:coins_2",
  "business iap:coins_2", "error", "design perf:low_fps:q2", "design weird event!", "session_end" };
// the live / web / sandbox jobs' state
CityBlast.FakeGaServer liveF = null; CityBlast.GameAnalyticsSink liveS = null, sbS = null;
CityBlast.WebTransport webT = null; int webN = 0, webS = -1; string webTxt = null, webBusy = null;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<int, CityBlast.Game> ready = idx => { var g = game(); if (g == null || g == last || g.levelIdx != idx || g.sim == null) return null;
  if (g.phase != CityBlast.Game.Phase.Plan) { t0 = now(); return null; } return now() - t0 >= 0.6 ? g : null; };
System.Action home = () => { last = game(); CityBlast.App.I.GoHome(0, true); };
System.Action cleanup = () => {
  CityBlast.AnalyticsLog.Forward = fwd0;
  if (liveS != null) liveS.Close(); if (sbS != null) sbS.Close();
  clearPrefs();
  try { if (System.IO.Directory.Exists(root)) System.IO.Directory.Delete(root, true); } catch (System.Exception) { }
  PlayerPrefs.SetString(key0, save0); if (hadTries) PlayerPrefs.SetString(TK, tries0); else PlayerPrefs.DeleteKey(TK); PlayerPrefs.Save();
  CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
var jobs = new List<string> { "gate", "init", "map", "offline", "kill", "inflight", "retry", "bad400", "size413", "auth401", "disabled", "offinit", "cap", "perf", "web", "live" };
if (SANDBOX) jobs.Add("sandbox");
System.Action next = () => { k++; stage = 0; placed = 0; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; cleanup(); return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    if (game() != null) home();
    cleanup();
    W("RESULT pass " + pass + " fail " + fail); W("DONE"); EditorApplication.update -= cb; return; }
  string job = jobs[k];
  if (stage == 0) { W("== " + job); tJob = now(); t0 = now(); tPrev = now(); stage = 1; }
  if (now() - tJob > 90) { Check(false, "TIMEOUT at stage " + stage); if (game() != null) home(); CityBlast.AnalyticsLog.Forward = fwd0; next(); return; }
  if (job == "gate") {
    Check(CityBlast.GameAnalyticsSink.Current == null, "Editor: no sink attached (GameAnalyticsSink.Current null)");
    Check(CityBlast.AnalyticsLog.Forward == null, "AnalyticsLog.Forward null (" + (CityBlast.AnalyticsLog.Forward == null ? "null" : CityBlast.AnalyticsLog.Forward.GetType().Name) + ")");
    Check(CityBlast.WebTransport.Requests == 0, "no web request started (" + CityBlast.WebTransport.Requests + ")");
    Check(CityBlast.App.I.GetComponent<CityBlast.GameAnalyticsPump>() == null, "no GameAnalyticsPump on the App object");
    Check(Resources.Load<TextAsset>("GaKeys") == null && !System.IO.File.Exists(System.IO.Path.Combine(Application.dataPath, "Resources/GaKeys.json")), "no Resources/GaKeys.json in this project");
    string realQ = System.IO.Path.Combine(Application.persistentDataPath, "analytics/ga-queue.txt");
    Check(!System.IO.File.Exists(realQ), "no ga-queue.txt beside events.jsonl (" + realQ + ")");
    Check(!CityBlast.GameAnalyticsSink.ReleaseOn && !CityBlast.GameAnalyticsSink.ReleaseOnDefault, "ReleaseOn false: store builds send nothing yet");
    // Decide(editor, mobile, releaseOn, debugBuild, hasKeys, dev) -> on
    var rows = new[] {
      new object[] { true, true, true, true, true, true, false, "Editor: never" },
      new object[] { false, false, true, true, true, true, false, "not iOS / Android: never" },
      new object[] { false, true, true, true, false, true, false, "no key file: never" },
      new object[] { false, true, false, false, true, false, false, "store build before ReleaseOn: off" },
      new object[] { false, true, false, false, true, true, false, "store build before ReleaseOn, dev true in the file: still off" },
      new object[] { false, true, false, true, true, false, false, "Development build without dev true: off" },
      new object[] { false, true, false, true, true, true, true, "Development build with dev true: on" },
      new object[] { false, true, true, false, true, false, true, "store build after ReleaseOn: on" },
      new object[] { false, true, true, true, true, false, true, "Development build after ReleaseOn: on" },
      new object[] { false, true, false, true, false, true, false, "Development build, dev true, no keys: off" } };
    int rowsOk = 0;
    foreach (var r in rows) {
      bool on = CityBlast.GameAnalyticsSink.Decide((bool)r[0], (bool)r[1], (bool)r[2], (bool)r[3], (bool)r[4], (bool)r[5]);
      if (on == (bool)r[6]) rowsOk++; else W("    wrong: " + r[7] + " -> " + on); }
    Check(rowsOk == rows.Length, "Decide: " + rowsOk + " / " + rows.Length + " rows as the table");
    var vs = new[] { "iOS 17.5.1|17.5.1", "iPadOS 18.1|18.1", "Android OS 14 / API-34 (UP1A.231005.007/S911BXXU3BWK1)|14", "Mac OS X 15.2.0|15.2.0",
      "Windows 11  (10.0.22631) 64bit|11", "|0", "iOS|0", "1.2.3.4|1.2.3", "123456789|12345", "iOS 26.0.1 beta|26.0.1" };
    int vOk = 0;
    foreach (var v in vs) { var a = v.Split('|'); string got = CityBlast.GameAnalyticsSink.Version(a[0]); if (got == a[1]) vOk++; else W("    Version(" + a[0] + ") = " + got + ", want " + a[1]); }
    Check(vOk == vs.Length, "Version: " + vOk + " / " + vs.Length);
    var ps = new[] { "sky|sky", "wreck+net|wreck_net", "a:b|a_b", "Level ärger|Level _rger", "  |x", "|x", "weird event!|weird event!", "(ok) v1.2-3_4?|(ok) v1.2-3_4?" };
    int pOk = 0;
    foreach (var v in ps) { var a = v.Split('|'); string got = CityBlast.GameAnalyticsSink.Part(a[0], "x"); if (got == a[1]) pOk++; else W("    Part(" + a[0] + ") = " + got + ", want " + a[1]); }
    string longP = CityBlast.GameAnalyticsSink.Part(new string('a', 80), "x");
    Check(pOk == ps.Length && longP.Length == 64 && CityBlast.GameAnalyticsSink.Part(null, "d") == "d", "Part: " + pOk + " / " + ps.Length + ", 80 letters -> " + longP.Length);
    Check(CityBlast.GameAnalyticsSink.LevelCode(1) == "L001" && CityBlast.GameAnalyticsSink.LevelCode(36) == "L036" && CityBlast.GameAnalyticsSink.LevelCode(100) == "L100", "LevelCode L001 / L036 / L100");
    W("  this Editor: os " + SystemInfo.operatingSystem + " -> " + CityBlast.GameAnalyticsSink.Version(SystemInfo.operatingSystem) + ", device " + SystemInfo.deviceModel + ", version " + Application.version);
    next(); return; }
  if (job == "init") {
    clearPrefs(); var f = fake(); var s = mk(f, dirOf("init"));
    Check(!s.InitDone && s.Requests == 0 && f.posts == 0, "nothing sent before the first Tick");
    s.Tick(0.1f);
    Check(f.initPosts == 1 && f.inits == 1 && s.InitDone, "one init, answered (" + f.initPosts + " posts, status " + s.LastStatus + ")");
    Check(System.Math.Abs(s.Offset - 3600) <= 2, "the offset from server_ts: " + s.Offset + " s (the fake is 3600 s ahead)");
    Check(s.UserId != null && s.UserId.Length == 36 && PlayerPrefs.GetString(PF + "uid", "") == s.UserId, "user_id a GUID kept in PlayerPrefs: " + s.UserId);
    W("  init body " + f.lastBody);
    s.Event("bench_x", D(new object[] { "level", 1 }));
    s.Tick(0.1f);
    long nowTs = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    Check(f.got.Count == 2 && sig(f.got[0]) == "user" && sig(f.got[1]) == "design bench_x", "user, then design bench_x (" + f.got.Count + ")");
    bool tsOk = f.got.Count > 0; foreach (var e in f.got) if (System.Math.Abs(N(e, "client_ts") - (nowTs + 3600)) > 5) tsOk = false;
    Check(tsOk, "client_ts = own time + offset");
    Check(f.problems.Count == 0 && f.gzipped == 1, "the fake found no problem, the batch was gzip (" + f.problems.Count + ", " + f.gzipped + ")"); problems(f);
    W("  event body " + (f.lastBody ?? "").Substring(0, System.Math.Min(700, (f.lastBody ?? "").Length)));
    var s2 = mk(fake(), dirOf("init2"));
    Check(s2.UserId == s.UserId, "a second sink on the same PlayerPrefs keeps the user_id");
    s.Close(); s2.Close();
    next(); return; }
  if (job == "map") {
    clearPrefs(); var f = fake(); var s = mk(f, dirOf("map"));
    s.Tick(0.1f);
    foreach (var kv in seqEv) s.Event(kv.Key, kv.Value);
    s.Tick(0.1f);
    System.IO.File.WriteAllText("/tmp/cbm/u315-map.json", f.lastBody ?? "");
    var sigs = new List<string>(); foreach (var e in f.got) sigs.Add(sig(e));
    bool same = sigs.Count == want.Length; for (int i = 0; same && i < want.Length; i++) if (sigs[i] != want[i]) same = false;
    Check(same, "the 26 GameAnalytics events in order (" + sigs.Count + ")");
    if (!same) { W("    got:  " + string.Join(" | ", sigs.ToArray())); W("    want: " + string.Join(" | ", want)); }
    Check(f.problems.Count == 0, "the fake found no problem (" + f.problems.Count + ")"); problems(f);
    Check(f.batches.Count == 1 && f.batches[0] == 26 && f.gzipped == 1 && s.Queued == 0, "one gzip batch of 26 at session_end (" + join(f.batches) + ")");
    bool oneSess = f.got.Count > 0; foreach (var e in f.got) if (S(e, "session_id") != s.SessionId || N(e, "session_num") != 1) oneSess = false;
    Check(oneSess, "one session_id, session_num 1: " + s.SessionId);
    var c1 = find(f.got, "progression Complete:L001"); var c3 = find(f.got, "progression Complete:L003"); var c4 = find(f.got, "progression Complete:L004");
    Check(c1 != null && c3 != null && c4 != null && N(c1, "attempt_num") == 1 && N(c3, "attempt_num") == 1 && N(c4, "attempt_num") == 3
      && N(c1, "score") == 97 && N(c3, "score") == 90 && N(c4, "score") == 100, "Complete attempt_num 1 / 1 / 3, score 97 / 90 / 100");
    var fl = f.got.FindAll(e => sig(e) == "progression Fail:L004");
    Check(fl.Count == 2 && N(fl[0], "score") == 30 && double.IsNaN(N(fl[1], "score")) && find(f.got, "progression Fail:L003") == null,
      "Fail:L004 twice (the lose when the retry starts, score 30; the quit, no score), no Fail:L003 (Play On saved it)");
    var rs = find(f.got, "resource Sink:Coins:rescue:L003"); var rw = find(f.got, "resource Source:Coins:level_win:L001");
    Check(rs != null && N(rs, "amount") == -900 && rw != null && N(rw, "amount") == 50, "resource Sink -900 (rescue), Source 50 (level_win)");
    var bz = find(f.got, "business iap:coins_2");
    Check(bz != null && N(bz, "amount") == 499 && S(bz, "currency") == "USD" && N(bz, "transaction_num") == 1 && find(f.got, "business iap:coins_1") == null,
      "business iap:coins_2 499 cents USD, transaction_num 1; the mock purchase not sent");
    var er = find(f.got, "error");
    Check(er != null && S(er, "severity") == "critical" && S(er, "message") == "exception: NullReferenceException: bench @ Game.Tick (L004)", "error critical: " + (er != null ? S(er, "message") : "-"));
    var tap = find(f.got, "design iap_tap:coins_2"); var fps = find(f.got, "design perf:low_fps:q2"); var wd = find(f.got, "design weird event!"); var tut = find(f.got, "design tutorial:l1_place");
    Check(tap != null && fps != null && wd != null && tut != null && N(tap, "value") == 4.99 && N(fps, "value") == 14.2 && N(wd, "value") == 2 && !tut.ContainsKey("value"),
      "design values 4.99 / 14.2 / 2, tutorial without a value");
    var se = find(f.got, "session_end");
    Check(se != null && N(se, "length") == 123, "session_end length 123");
    Check(PlayerPrefs.GetString(PF + "tries", "x") == "", "no level left with open tries (" + PlayerPrefs.GetString(PF + "tries", "x") + ")");
    foreach (var e in f.got) { var sb = new System.Text.StringBuilder("  " + sig(e));
      foreach (var key in new[] { "attempt_num", "score", "amount", "currency", "transaction_num", "value", "severity", "length" })
        if (e.ContainsKey(key)) sb.Append(' ').Append(key).Append('=').Append(System.Convert.ToString(e[key], inv));
      W(sb.ToString()); }
    W("  the batch (no gzip): /tmp/cbm/u315-map.json");
    s.Close();
    next(); return; }
  if (job == "offline") {
    clearPrefs(); string d = dirOf("offline"); var f = fake(); f.downFor = 100000; var s = mk(f, d);
    for (int i = 1; i <= 30; i++) s.Event("bench_off", D(new object[] { "level", i }));
    run(s, 100f, 0.5f);
    Check(!s.InitDone && f.inits == 0 && s.Queued == 31 && f.initPosts == 4, "no network for 100 s: init tried " + f.initPosts + " times (10 / 20 / 40 s apart), 31 wait (" + s.Queued + ")");
    s.Close();
    Check(lineCount(s.QueueFile) == 31, "Close: 31 lines in ga-queue.txt (" + lineCount(s.QueueFile) + ")");
    var f2 = fake(); var s2 = mk(f2, d);
    Check(s2.Queued == 31, "the app opens again: the new sink reads 31 (" + s2.Queued + ")");
    run(s2, 3f, 0.5f);
    var vals = new HashSet<double>(); foreach (var e in f2.got) if (S(e, "event_id") == "bench_off") vals.Add(N(e, "value"));
    Check(f2.got.Count == 31 && vals.Count == 30 && s2.Queued == 0 && s2.Sent == 31, "network back: all 31 taken once (" + f2.got.Count + ", levels " + vals.Count + ", queued " + s2.Queued + ")");
    Check(f2.problems.Count == 0, "no problem (" + f2.problems.Count + ")"); problems(f2);
    s2.Close();
    Check(lineCount(s2.QueueFile) == 0, "after the send and Close the file is empty (" + lineCount(s2.QueueFile) + " lines)");
    var s3 = mk(fake(), d); Check(s3.Queued == 0, "the next start reads nothing (" + s3.Queued + ")"); s3.Close();
    next(); return; }
  if (job == "kill") {
    clearPrefs(); string d = dirOf("kill"); var f = fake(); var s = mk(f, d);
    s.Tick(0.1f);
    for (int i = 1; i <= 8; i++) s.Event("bench_kill", D(new object[] { "level", i }));
    s.Pause();   // to disk, then sent; no Close after: the app is killed
    Check(f.got.Count == 9 && s.Queued == 0 && lineCount(s.QueueFile) == 9 && s.Acked == 9,
      "Pause: 9 sent, acked 9, the file still has the 9 lines (" + f.got.Count + ", " + s.Acked + ", " + lineCount(s.QueueFile) + ")");
    var f2 = fake(); var s2 = mk(f2, d);
    Check(s2.Queued == 0 && s2.Stale == 9, "opened again: the 9 sent lines are skipped (queued " + s2.Queued + ", old lines " + s2.Stale + ")");
    run(s2, 6f, 0.5f);
    Check(f2.eventPosts == 0 && lineCount(s2.QueueFile) == 0, "nothing sent twice (" + f2.eventPosts + " event posts), the old lines cleaned at the first flush (" + lineCount(s2.QueueFile) + ")");
    f2.downFor = 100000;
    for (int i = 1; i <= 5; i++) s2.Event("error", D(new object[] { "kind", "error", "msg", "bench kill " + i }));
    Check(s2.Queued == 6 && lineCount(s2.QueueFile) == 6, "urgent events on disk at once: user + 5 errors (" + lineCount(s2.QueueFile) + " lines)");
    var f3 = fake(); var s3 = mk(f3, d);   // s2 killed
    Check(s3.Queued == 6, "killed and opened again: 6 read (" + s3.Queued + ")");
    run(s3, 2f, 0.5f);
    Check(f3.got.Count == 6 && f3.got.FindAll(e => S(e, "category") == "error").Count == 5 && s3.Queued == 0, "sent once: user + 5 errors (" + f3.got.Count + ")");
    s3.Close();
    // killed between "delete" and "move" of a rewrite: only ga-queue.txt.tmp is left
    clearPrefs(); string d2 = dirOf("kill2"); var f4 = fake(); f4.downFor = 100000; var s4 = mk(f4, d2);
    for (int i = 1; i <= 3; i++) s4.Event("error", D(new object[] { "kind", "error", "msg", "bench tmp " + i }));
    string q4 = s4.QueueFile; System.IO.File.Move(q4, q4 + ".tmp");
    var s5 = mk(fake(), d2);   // never ticked: sends nothing
    Check(s5.Queued == 4 && lineCount(q4) == 4 && !System.IO.File.Exists(q4 + ".tmp"), "only the .tmp on disk (user + 3): moved back to ga-queue.txt and read (" + s5.Queued + ")");
    s5.Event("error", D(new object[] { "kind", "error", "msg", "bench tmp 4" }));   // a new session (user) + the error, appended
    var s6 = mk(fake(), d2);   // s5 killed
    Check(s6.Queued == 6 && lineCount(q4) == 6, "then appended to it as usual (" + s6.Queued + ", " + lineCount(q4) + " lines)");
    s6.Close();
    next(); return; }
  if (job == "inflight") {
    clearPrefs(); var f = fake(); f.hold = true; var s = mk(f, dirOf("inflight"));
    s.Tick(0.1f);
    Check(s.InFlight && f.Held == 1 && !s.InitDone, "the init in flight");
    f.Release();
    Check(s.InitDone && !s.InFlight, "the init answered");
    for (int i = 1; i <= 10; i++) s.Event("bench_a", D(new object[] { "level", i }));
    s.Tick(0.1f);
    Check(s.InFlight && f.eventPosts == 1, "a batch of 11 in flight (" + f.eventPosts + ")");
    for (int i = 1; i <= 5; i++) s.Event("bench_b", D(new object[] { "level", i }));
    run(s, 3f, 0.1f);
    Check(f.eventPosts == 1, "one request at a time (" + f.eventPosts + " event posts)");
    f.Release();
    Check(!s.InFlight && s.Queued == 5 && s.Sent == 11, "its answer removes only the 11 it carried (queued " + s.Queued + ", sent " + s.Sent + ")");
    run(s, 1.2f, 0.1f); f.Release();
    Check(s.Queued == 0 && join(f.batches) == "11,5" && f.got.Count == 16, "the 5 go 1 s later (batches " + join(f.batches) + ", taken " + f.got.Count + ")");
    s.Event("bench_c", D(new object[] { "level", 1 }));
    run(s, 21f, 0.5f);
    int posts0 = f.eventPosts;
    Check(s.InFlight && f.Held == 1, "bench_c in flight, no answer");
    run(s, 121f, 0.5f);
    Check(!s.InFlight && f.eventPosts == posts0, "120 s without an answer: the request is forgotten (watchdog)");
    run(s, 21f, 0.5f);
    Check(f.eventPosts == posts0 + 1 && f.Held == 2, "20 s later bench_c goes again (" + (f.eventPosts - posts0) + " more posts, " + f.Held + " held)");
    f.Release();
    Check(s.Queued == 0 && !s.InFlight && s.Sent == 17, "both answers come: the late one removes bench_c, the other finds nothing left (queued " + s.Queued + ", sent " + s.Sent + ")");
    W("  bench_c reached the collector " + countOf(f.got, "bench_c") + " times (2 here: the watchdog only acts when UnityWebRequest's own 20 s timeout did not)");
    Check(f.problems.Count == 0, "no problem (" + f.problems.Count + ")"); problems(f);
    s.Close();
    next(); return; }
  if (job == "retry") {
    clearPrefs(); var f = fake(); var s = mk(f, dirOf("retry"));
    s.Tick(0.1f);
    f.errFor = 2; f.errCode = 500;
    for (int i = 1; i <= 10; i++) s.Event("bench_r", D(new object[] { "level", i }));
    var times = new List<float>(); float clk = 0f; int seen = f.eventPosts; int minQ = 99;
    for (int i = 0; i < 1000; i++) { s.Tick(0.1f); clk += 0.1f; if (f.eventPosts != seen) { seen = f.eventPosts; times.Add(clk); } if (s.Queued < minQ && f.got.Count == 0) minQ = s.Queued; }
    bool gaps = times.Count == 3 && System.Math.Abs(times[1] - times[0] - 20f) < 0.35f && System.Math.Abs(times[2] - times[1] - 40f) < 0.35f;
    Check(gaps, "500, 500, 200: posts at " + joinF(times) + " s (20 s, then 40 s apart)");
    Check(minQ == 11 && f.got.Count == 11 && s.Queued == 0, "nothing dropped while failing (" + minQ + " waited), 11 taken once (" + f.got.Count + ")");
    f.errFor = 1; f.errCode = 429; int p0 = f.eventPosts;
    s.Event("bench_r2", D(new object[] { "level", 1 }));
    run(s, 25f, 0.1f);
    Check(f.eventPosts == p0 + 2 && countOf(f.got, "bench_r2") == 1 && s.Queued == 0, "429: again 20 s later, taken once (" + (f.eventPosts - p0) + " posts)");
    s.Close();
    next(); return; }
  if (job == "bad400") {
    clearPrefs(); var f = fake(); f.badId = "bench_bad"; var s = mk(f, dirOf("bad400"));
    s.Tick(0.1f);
    for (int i = 1; i <= 9; i++) s.Event("bench_ok", D(new object[] { "level", i }));
    s.Event("bench_bad", D(new object[] { "level", 1 }));
    s.Tick(0.1f);
    Check(f.answered400 == 1 && f.got.Count == 10, "the collector takes the 10 valid events of the batch and answers 400 (" + f.got.Count + " taken)");
    Check(s.Queued == 0 && s.Refused == 11 && s.Sent == 0, "the sink drops the batch (queued " + s.Queued + ", counted in Refused " + s.Refused + ")");
    run(s, 60f, 0.5f);
    Check(f.eventPosts == 1, "nothing sent again (" + f.eventPosts + " event posts)");
    Check(s.LastText != null && s.LastText.Contains("errors"), "the 400 text kept for the log: " + s.LastText);
    Check(f.problems.Count == 0, "no problem (" + f.problems.Count + ")"); problems(f);
    s.Close();
    next(); return; }
  if (job == "size413") {
    clearPrefs(); var f = fake(); f.maxEvents = 10; var s = mk(f, dirOf("size413"));
    s.Tick(0.1f);
    for (int i = 1; i <= 34; i++) s.Event("bench_big", D(new object[] { "level", i }));
    run(s, 30f, 0.1f);
    var vals = new HashSet<double>(); foreach (var e in f.got) if (S(e, "event_id") == "bench_big") vals.Add(N(e, "value"));
    Check(s.Queued == 0 && f.got.Count == 35 && vals.Count == 34, "all 35 taken once (" + f.got.Count + ", levels " + vals.Count + ")");
    Check(f.too413 == 2 && join(f.batches) == "8,8,8,8,3", "413 twice: 35 -> 17 -> 8 (" + f.too413 + ", batches " + join(f.batches) + ")");
    s.Close();
    next(); return; }
  if (job == "auth401") {
    clearPrefs(); var f = fake(); var s = new CityBlast.GameAnalyticsSink(GK, "0000000000000000000000000000000000000000", null, f, dirOf("auth401"), PF);
    s.Event("bench_auth", D(new object[] { "level", 1 }));
    run(s, 60f, 0.5f);
    Check(s.Stopped && s.StopReason == "init 401" && f.posts == 1, "a wrong secret: init 401, nothing more sent (" + s.StopReason + ", " + f.posts + " posts)");
    Check(f.problems.Count == 1 && f.problems[0].Contains("HMAC"), "the fake saw the wrong HMAC (" + (f.problems.Count > 0 ? f.problems[0] : "-") + ")");
    Check(s.Queued == 2, "the queue stays (" + s.Queued + ")");
    s.Close(); Check(lineCount(s.QueueFile) == 2, "and stays on disk (" + lineCount(s.QueueFile) + " lines)");
    clearPrefs(); var f2 = fake(); var s2 = mk(f2, dirOf("auth401b"));
    s2.Tick(0.1f); f2.unauthorized = true;
    s2.Event("bench_auth", D(new object[] { "level", 1 }));
    s2.Tick(0.1f);
    Check(s2.Stopped && s2.StopReason == "events 401" && s2.Queued == 2, "events answered 401: stop, the queue stays (" + s2.StopReason + ", " + s2.Queued + ")");
    run(s2, 60f, 0.5f);
    Check(f2.eventPosts == 1, "nothing more sent (" + f2.eventPosts + ")");
    s2.Close();
    next(); return; }
  if (job == "disabled") {
    clearPrefs(); var f = fake(); f.disabled = true; var s = mk(f, dirOf("disabled"));
    s.Event("bench_dis", D(new object[] { "level", 1 }));
    run(s, 60f, 0.5f);
    Check(s.Stopped && s.StopReason == "init enabled false" && f.eventPosts == 0 && f.initPosts == 1 && s.Queued == 2,
      "the init says enabled false: no event post, the queue stays (" + s.StopReason + ", " + f.eventPosts + ", " + s.Queued + ")");
    s.Close();
    next(); return; }
  if (job == "offinit") {
    clearPrefs(); var f = fake(); f.downFor = 4; var s = mk(f, dirOf("offinit"));
    s.Event("bench_oi", D(new object[] { "level", 1 }));
    var times = new List<float>(); float clk = 0f; int seen = 0;
    for (int i = 0; i < 400; i++) { s.Tick(0.5f); clk += 0.5f; if (f.initPosts != seen) { seen = f.initPosts; times.Add(clk); } }
    bool gaps = times.Count == 5;
    float[] wantGap = { 10f, 20f, 40f, 80f };
    for (int i = 0; gaps && i < 4; i++) if (System.Math.Abs(times[i + 1] - times[i] - wantGap[i]) > 0.6f) gaps = false;
    Check(gaps, "init without network: tries at " + joinF(times) + " s (10 / 20 / 40 / 80 apart)");
    Check(s.InitDone && f.got.Count == 2 && s.Queued == 0, "then the events go (" + f.got.Count + ")");
    s.Close();
    foreach (int code in new[] { 404, 400 }) {
      clearPrefs(); var f2 = fake(); f2.initCode = code; var s2 = mk(f2, dirOf("offinit" + code));
      s2.Event("bench_oi", D(new object[] { "level", 1 }));
      run(s2, 2f, 0.5f);
      long nowTs = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
      bool own = f2.got.Count > 0; foreach (var e in f2.got) if (System.Math.Abs(N(e, "client_ts") - nowTs) > 5) own = false;
      Check(s2.InitDone && !s2.Stopped && s2.Offset == 0 && f2.got.Count == 2 && own && f2.initPosts == 1,
        "init answered " + code + ": the events go anyway, on the phone's own clock (" + f2.got.Count + " taken, " + f2.initPosts + " init posts)");
      s2.Close(); }
    next(); return; }
  if (job == "cap") {
    clearPrefs(); string d = dirOf("cap"); var f = fake(); f.downFor = 100000; var s = mk(f, d);
    var sw = System.Diagnostics.Stopwatch.StartNew();
    for (int i = 1; i <= 5199; i++) s.Event("bench_cap", D(new object[] { "level", (i % 100) + 1 }));
    sw.Stop();
    Check(s.Queued == 4699 && s.Dropped == 501 && s.Acked == 501, "5200 events without network: the oldest 501 go, 4699 wait, acked 501 (" + s.Queued + ", " + s.Dropped + ", " + s.Acked + ")");
    s.Close();
    Check(lineCount(s.QueueFile) == 4699, "Close writes the 4699 (" + lineCount(s.QueueFile) + " lines, " + (new System.IO.FileInfo(s.QueueFile).Length / 1024) + " KB)");
    var f2 = fake(); f2.downFor = 100000; var s2 = mk(f2, d);
    Check(s2.Queued == 4699 && s2.Stale == 0, "reload: 4699 (" + s2.Queued + ", old lines " + s2.Stale + ")");
    s2.Event("bench_cap_after", D(new object[] { "level", 1 }));
    s2.Close();
    var ls = System.IO.File.ReadAllLines(s2.QueueFile); string lastLine = ls.Length > 0 ? ls[ls.Length - 1] : "";
    Check(lastLine.StartsWith("5202 "), "seq goes on after a reload (user 5201, the event 5202): " + lastLine.Substring(0, System.Math.Min(40, lastLine.Length)));
    W("  5199 Event() calls: " + sw.ElapsedMilliseconds + " ms");
    next(); return; }
  if (job == "perf") {
    clearPrefs(); var f = fake(); f.quick = true; var s = mk(f, dirOf("perf"));
    s.Tick(0.1f);
    var p = D(new object[] { "level", 3, "key", "sky", "source", "stock", "wave", 1 });
    s.Event("booster_use", p);
    long a0 = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
    var sw = System.Diagnostics.Stopwatch.StartNew();
    for (int i = 0; i < 2000; i++) s.Event("booster_use", p);
    sw.Stop();
    long a1 = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
    double us = sw.Elapsed.TotalMilliseconds * 1000.0 / 2000.0;
    Check(us < 50.0, "Event(): " + us.ToString("0.0", inv) + " us each (2000 calls; about " + ((a1 - a0) / 2000) + " B each on the heap)");
    var sw2 = System.Diagnostics.Stopwatch.StartNew(); s.Tick(0.1f); sw2.Stop();
    Check(s.Sent == 100 && sw2.Elapsed.TotalMilliseconds < 30.0, "one batch of 100 (JSON + gzip + HMAC): " + sw2.Elapsed.TotalMilliseconds.ToString("0.00", inv) + " ms (sent " + s.Sent + ")");
    run(s, 30f, 0.1f);
    Check(s.Queued == 0 && s.Sent == 2002, "the rest go 1 s apart (" + f.eventPosts + " posts)");
    run(s, 6f, 0.1f);
    long m0 = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
    for (int i = 0; i < 1000; i++) s.Tick(0.016f);
    long m1 = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
    Check(m1 - m0 < 16384, "1000 idle Ticks: heap +" + (m1 - m0) + " B (0 expected; other Editor threads may add a little)");
    s.Close();
    next(); return; }
  if (job == "web") {
    if (stage == 1) {
      webT = new CityBlast.WebTransport(); int r0 = CityBlast.WebTransport.Requests;
      webT.Post("http://127.0.0.1:9/v2/bench/init", new byte[] { 123, 125 }, "bench", false, (st, tx) => { webN++; webS = st; webTxt = tx; });
      webT.Post("http://127.0.0.1:9/v2/bench/init", new byte[] { 123, 125 }, "bench", false, (st, tx) => { webBusy = st + " " + tx; });
      W("  started " + (CityBlast.WebTransport.Requests - r0) + " request(s); the second post: " + (webBusy ?? "no answer yet"));
      stage = 2; t0 = now(); return; }
    if (stage == 2) {
      webT.Tick();
      if (webN == 0 && now() - t0 < 30) return;
      Check(webN == 1 && webS == 0, "WebTransport to a closed local port: one answer, status 0 (" + webN + " answers, " + webS + ", " + webTxt + ")");
      Check(webBusy != null && webBusy.StartsWith("0 "), "a second post while one is out: status 0 at once (" + webBusy + ")");
      next(); return; }
    return; }
  if (job == "live") {
    var g = game();
    if (stage == 1) {
      clearPrefs(); liveF = fake(); liveS = mk(liveF, dirOf("live"));
      CityBlast.AnalyticsLog.Forward = liveS;
      var d = CityBlast.Save.D; d.level = System.Math.Max(d.level, 3); d.Intro("t2l1").f = 0; CityBlast.Save.Write();
      last = game(); CityBlast.App.I.PlayLevel(0, true, true); t0 = now(); tPrev = now(); stage = 2; return; }
    liveS.Tick((float)(now() - tPrev)); tPrev = now();
    if (stage == 2) { var r = ready(0); if (r == null) return; last = r; stage = 3; t0 = now(); return; }
    if (stage == 3) {
      if (now() - t0 < 0.6) return;
      if (placed < g.L.plan.Count && (int)fStock.GetValue(g) > 0) {
        var kv = g.L.plan[placed]; placed++;
        if (kv.Key >= 0 && kv.Key < g.sim.blocks.Count) mPlace.Invoke(g, new object[]{ g.sim.blocks[kv.Key], kv.Value, Vector3.back });
        t0 = now(); return; }
      mBlast.Invoke(g, null); stage = 4; t0 = now(); return; }
    if (stage == 4) {
      if (g.phase != CityBlast.Game.Phase.Done) { if (now() - t0 > 40) { Check(false, "L1 no result " + g.phase); home(); stage = 5; t0 = now(); } return; }
      if (now() - t0 < 1) return;
      home(); stage = 5; t0 = now(); return; }
    if (stage == 5) {
      if (now() - t0 < 1) return;
      liveS.Pause();
      CityBlast.AnalyticsLog.Forward = fwd0;
      var sigs = new List<string>(); foreach (var e in liveF.got) sigs.Add(sig(e));
      W("  " + string.Join(" | ", sigs.ToArray()));
      Check(liveF.problems.Count == 0 && liveF.got.Count > 0, "the frame's own events: the fake found no problem (" + liveF.got.Count + " taken, " + liveF.problems.Count + " problems)"); problems(liveF);
      Check(sigs.Count > 0 && sigs[0] == "user", "the first is the user event (a session opened by the first event)");
      var st = find(liveF.got, "progression Start:L001"); var cp = find(liveF.got, "progression Complete:L001");
      Check(st != null && cp != null && N(cp, "attempt_num") == 1, "Start:L001, Complete:L001 attempt_num 1 (score " + (cp != null && cp.ContainsKey("score") ? System.Convert.ToString(cp["score"], inv) : "-") + ")");
      Check(sigs.Exists(x => x.StartsWith("design tutorial:l1_")), "the lesson's tutorial steps");
      W("  level_win coins: " + (find(liveF.got, "resource Source:Coins:level_win:L001") != null ? "sent" : "none (L1 paid nothing?)"));
      bool oneSess = true; foreach (var e in liveF.got) if (S(e, "session_id") != liveS.SessionId) oneSess = false;
      Check(oneSess && liveS.Queued == 0, "one session_id, nothing left (" + liveS.Queued + ")");
      Check(CityBlast.AnalyticsLog.Forward == fwd0, "AnalyticsLog.Forward back as it was");
      liveS.Close(); liveS = null;
      next(); return; }
    return; }
  if (job == "sandbox") {
    if (stage == 1) {
      clearPrefs();
      sbS = new CityBlast.GameAnalyticsSink("5c6bcb5402204249437fb5a7a80a4959", "16813a12f718bc5c620f56944e1abc3ea13ccbac", "https://sandbox-api.gameanalytics.com/v2/",
        new CityBlast.WebTransport(), dirOf("sandbox"), PF);
      foreach (var kv in seqEv) sbS.Event(kv.Key, kv.Value);
      tPrev = now(); t0 = now(); stage = 2; return; }
    sbS.Tick((float)(now() - tPrev)); tPrev = now();
    bool doneS = sbS.Stopped || (sbS.InitDone && sbS.Queued == 0 && !sbS.InFlight);
    if (!doneS && now() - t0 < 60) return;
    W("  init " + sbS.InitDone + ", status " + sbS.LastStatus + ", sent " + sbS.Sent + ", refused " + sbS.Refused + ", queued " + sbS.Queued + ", stop " + sbS.StopReason);
    W("  text " + sbS.LastText);
    Check(sbS.InitDone && sbS.Sent == 26 && sbS.Refused == 0, "the sandbox collector takes all 26 (200)");
    sbS.Close(); sbS = null;
    next(); return; }
  } catch (System.Exception e) { W("ERR " + (k < jobs.Count ? jobs[k] : "-") + " " + e); fail++; EditorApplication.update -= cb;
    try { cleanup(); } catch (System.Exception) { }
    W("RESULT pass " + pass + " fail " + fail); W("DONE"); }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
