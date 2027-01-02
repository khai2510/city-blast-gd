// U-217 (PREP 317, not run yet): the BODY of an MCP execute_code call (Play mode, after App started, Home on screen). Not in Assets.
// The local analytics file (Assets/Scripts/Analytics.cs, unity/docs/analytics-events.md). Jobs, in this order:
//   sink     Services.Analytics is LocalAnalytics, an AnalyticsPump on the App object, this run's first line is session_start cold
//   l1       L1 with its lesson (U-361: save level 0, t2l1 not done): the plan TNT one by one (Game.Place, 0.6 s apart) in the two
//            waves of the solution (the lesson's 3, BLAST, "Your turn!", the rest), the win: tutorial_step l1_place, l1_x2, l1_blast,
//            l1_done, l1_turn (l1_swipe, as the view is not turned; l1_more only when it is); level_end res win,
//            tnt_used = TNT placed, tnt_left = TNT left, sec > 0, try_n = the level_start's
//   out      L3, stock set to 0, Game.Lose(null): level_end lose, fail_reason out_of_tnt, tnt_used 0, tnt_left 0
//   waves    L3 (its TNT still in stock), Game.Lose(null): fail_reason waves
//   oops     L3, Game.Lose("OOPS!"): fail_reason oops
//   home     L3, Game.Pause, the card's Home button: level_quit how home (sec, try_n), no level_end, Home on screen
//   restart  L3, Game.Pause, the card's Restart button: level_quit how restart, then level_start retry true with try_n + 1
//   booster  L3, Game.Spend("sky"): booster_use sky stock; paid["net"] = 1, Spend("net"): booster_use net pick
//   session  AnalyticsLog.OnPause(true / false): session_end why pause, session_resume away < 30; away 40 s: session_start back
//   error    Debug.LogError with a file path (msg shows <path>, not the path), the same again (no 2nd line), Debug.LogException
//   lowfps   in L3, 26 x AnalyticsLog.Tick(0.2 s, true): one low_fps, fps 5, level 3
//   json     every line of this run to /tmp/cbm/u217-lines.jsonl (check with python3, notes-claude.md), the common fields, seq + 1,
//            4 level_end lines (l1, out, waves, oops)
//   rotate   written = MaxBytes, a probe line, Flush: events.jsonl -> events.1.jsonl; the next line opens a new events.jsonl
// The save (PlayerPrefs string + Save.D) and the tries key go back at the end. Writes /tmp/cbm/u217.txt ("DONE" last line).
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var BS = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var tA = typeof(CityBlast.AnalyticsLog);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var fStock = tG.GetField("stock", BF); var fPaid = tG.GetField("paid", BF); var fCharges = tG.GetField("charges", BF);
var mPlace = tG.GetMethod("Place", BF); var mBlast = tG.GetMethod("Blast", BF); var mLose = tG.GetMethod("Lose", BF);
var mPause = tG.GetMethod("Pause", BF); var mSpend = tG.GetMethod("Spend", BF);
string outp = "/tmp/cbm/u217.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
string TK = "cityblast.analytics.tries"; bool hadTries = PlayerPrefs.HasKey(TK); string tries0 = PlayerPrefs.GetString(TK, "");
CityBlast.AnalyticsLog.Flush();
string file = CityBlast.AnalyticsLog.FilePath, file1 = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(file), "events.1.jsonl");
long off0 = System.IO.File.Exists(file) ? new System.IO.FileInfo(file).Length : 0;
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<string, long, List<string>> readFrom = (path, off) => {
  var l = new List<string>(); if (!System.IO.File.Exists(path)) return l;
  using (var fs = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read, System.IO.FileShare.ReadWrite)) {
    fs.Seek(System.Math.Min(off, fs.Length), System.IO.SeekOrigin.Begin);
    using (var sr = new System.IO.StreamReader(fs, new System.Text.UTF8Encoding(false))) { string s; while ((s = sr.ReadLine()) != null) if (s.Length > 0) l.Add(s); } }
  return l; };
System.Func<List<string>> lines = () => { CityBlast.AnalyticsLog.Flush(); return readFrom(file, off0); };
var jobs = new List<string> { "sink", "l1", "out", "waves", "oops", "home", "restart", "booster", "session", "error", "lowfps", "json", "rotate" };
int k = 0, stage = 0, n0 = 0, placed = 0, pass = 0, fail = 0; double t0 = 0, tJob = 0;
object last = null;
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
System.Action<bool, string> Check = (ok, what) => { if (ok) pass++; else fail++; W((ok ? "  PASS " : "  FAIL ") + what); };
System.Func<string, string, string> Val = (l, key) => {
  var m = System.Text.RegularExpressions.Regex.Match(l, "\"" + key + "\":(\"[^\"]*\"|[^,}]*)");
  return m.Success ? m.Groups[1].Value.Trim('"') : null; };
System.Func<string, string, float> Num = (l, key) => { float f; var v = Val(l, key); return v != null && float.TryParse(v, System.Globalization.NumberStyles.Float, inv, out f) ? f : float.NaN; };
System.Func<List<string>, string, List<string>> Of = (l, ev) => l.FindAll(s => s.Contains("\"ev\":\"" + ev + "\""));
System.Func<List<string>> fresh = () => { var l = lines(); int a = System.Math.Min(n0, l.Count); return l.GetRange(a, l.Count - a); };
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<CityBlast.Game, int> live = g => { int n = 0; foreach (var o in (System.Collections.IList)fCharges.GetValue(g)) if (!(bool)o.GetType().GetField("fired").GetValue(o)) n++; return n; };
// the game of a new try, in Plan for 0.6 s
System.Func<int, CityBlast.Game> ready = idx => { var g = game(); if (g == null || g == last || g.levelIdx != idx || g.sim == null) return null;
  if (g.phase != CityBlast.Game.Phase.Plan) { t0 = now(); return null; } return now() - t0 >= 0.6 ? g : null; };
System.Func<string, bool> click = name => { if (CityBlast.UI.root == null) return false; var p = CityBlast.UI.root.Find("pause"); if (p == null) return false;
  foreach (var b in p.GetComponentsInChildren<UnityEngine.UI.Button>(true)) if (b.name == name) { b.onClick.Invoke(); return true; } return false; };
System.Action next = () => { k++; stage = 0; placed = 0; };
System.Action start = () => { n0 = lines().Count; tJob = now(); t0 = now(); W("== " + jobs[k]); };
System.Action<int> play = idx => { var d = CityBlast.Save.D; d.level = System.Math.Max(d.level, 3); CityBlast.Save.Write(); last = game(); CityBlast.App.I.PlayLevel(idx, true, true); t0 = now(); };
System.Action home = () => { last = game(); CityBlast.App.I.GoHome(0, true); };
// the level_end / lose card checks of out / waves / oops
System.Action<string, bool> loseCheck = (why, zeroTnt) => {
  var f = fresh(); var e = Of(f, "level_end"); var s = Of(f, "level_start");
  Check(e.Count == 1, "one level_end (" + e.Count + ")");
  if (e.Count == 0) return; var x = e[0];
  Check(Val(x, "res") == "lose", "res lose (" + Val(x, "res") + ")");
  Check(Val(x, "fail_reason") == why, "fail_reason " + why + " (" + Val(x, "fail_reason") + ")");
  if (zeroTnt) Check(Val(x, "tnt_used") == "0" && Val(x, "tnt_left") == "0", "tnt_used 0, tnt_left 0 (" + Val(x, "tnt_used") + ", " + Val(x, "tnt_left") + ")");
  else Check(Num(x, "tnt_left") > 0, "tnt_left > 0 (" + Val(x, "tnt_left") + ")");
  Check(s.Count == 1 && Val(s[0], "try_n") == Val(x, "try_n"), "try_n as the level_start's (" + (s.Count > 0 ? Val(s[0], "try_n") : "-") + " / " + Val(x, "try_n") + ")");
  Check(Num(x, "sec") >= 0.5f, "sec >= 0.5 (" + Val(x, "sec") + ")");
  W("  " + x); };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    PlayerPrefs.SetString(key0, save0); if (hadTries) PlayerPrefs.SetString(TK, tries0); else PlayerPrefs.DeleteKey(TK); PlayerPrefs.Save();
    CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); tA.GetField("triesRead", BS).SetValue(null, false);
    if (game() != null) home();
    W("RESULT pass " + pass + " fail " + fail); W("DONE"); EditorApplication.update -= cb; return; }
  string job = jobs[k];
  if (stage == 0) { start(); stage = 1; }
  if (now() - tJob > 90) { Check(false, "TIMEOUT at stage " + stage); if (game() != null) home(); next(); return; }
  var g = game();
  if (job == "sink") {
    Check(CityBlast.Services.Analytics is CityBlast.LocalAnalytics, "Services.Analytics is LocalAnalytics (" + CityBlast.Services.Analytics.GetType().Name + ")");
    Check(CityBlast.App.I.GetComponent<CityBlast.AnalyticsPump>() != null, "AnalyticsPump on the App object");
    var all = readFrom(file, 0); string cold = null;
    foreach (var s in all) if (s.Contains("\"ev\":\"session_start\"") && s.Contains("\"kind\":\"cold\"")) cold = s;
    Check(cold != null && Val(cold, "seq") == "1", "this run's seq 1 is session_start cold: " + cold);
    W("  file " + file + " (" + off0 + " bytes before this bench)");
    next(); return; }
  if (job == "l1") {
    // U-361 (PREP 02/01/2027): the new L1 lesson runs only at save level 0 with "t2l1" not done (play() puts level >= 3, so not
    // used here), and it plays the level's solution in its two waves (solW): the lesson's 3 plan TNT (B x2, C), BLAST, back in
    // Plan with "Your turn!", then plan 3.. on the big temple where its parts stand now (the bench formula of play.cs), BLAST, win
    if (stage == 1) { var d = CityBlast.Save.D; d.Intro("t2l1").f = 0; d.level = 0; CityBlast.Save.Write(); last = game(); CityBlast.App.I.PlayLevel(0, true, true); t0 = now(); stage = 2; return; }
    if (stage == 2) { var r = ready(0); if (r == null) return; last = r; stage = 3; t0 = now(); return; }
    if (stage == 3 || stage == 6) {
      if (now() - t0 < 0.6) return;
      int upto = stage == 3 ? System.Math.Min(3, g.L.plan.Count) : g.L.plan.Count;
      if (placed < upto && (int)fStock.GetValue(g) > 0) {
        var kv = g.L.plan[placed]; placed++;
        if (kv.Key >= 0 && kv.Key < g.sim.blocks.Count) {
          var hm = g.sim.blocks[kv.Key];
          Vector3 pw = hm.P + hm.Q * (Quaternion.Inverse(hm.d.q) * (kv.Value - hm.d.p));
          Vector3 nh = pw - hm.P; nh.y = 0f; nh = nh.sqrMagnitude > 1e-6f ? nh.normalized : Vector3.back;
          mPlace.Invoke(g, new object[]{ hm, pw, nh }); }
        t0 = now(); return; }
      mBlast.Invoke(g, null); stage = stage == 3 ? 5 : 4; t0 = now(); return; }
    if (stage == 5) {
      // the lesson's wave: a win already ends it (not the design: the checks say so), else back in Plan -> the rest of the plan
      if (g.phase == CityBlast.Game.Phase.Done) { stage = 4; return; }
      if (g.phase != CityBlast.Game.Phase.Plan) { if (now() - t0 > 40) { Check(false, "L1 lesson wave never ended " + g.phase); home(); next(); } return; }
      if (now() - t0 < 1.5) return;
      stage = 6; t0 = now(); return; }
    if (stage == 4) {
      if (g.phase != CityBlast.Game.Phase.Done) { if (now() - t0 > 40) { Check(false, "L1 no result " + g.phase); home(); next(); } return; }
      if (now() - t0 < 1) return;
      var f = fresh(); var steps = new List<string>(); foreach (var s in Of(f, "tutorial_step")) steps.Add(Val(s, "step") + (Val(s, "done") == "true" ? "*" : ""));
      W("  steps " + string.Join(" ", steps.ToArray()));
      Check(steps.Contains("l1_place") && steps.Contains("l1_x2") && steps.Contains("l1_blast") && steps.Contains("l1_done*"), "tutorial_step l1_place, l1_x2, l1_blast, l1_done (done)");
      Check(steps.Contains("l1_turn*"), "tutorial_step l1_turn (done): the lesson's wave did not win, \"Your turn!\" came");
      W("  l1_swipe " + (steps.Contains("l1_swipe") ? "sent" : "not sent") + ", l1_more " + (steps.Contains("l1_more") ? "sent" : "not sent") + " (the view is never turned here: l1_swipe expected)");
      var s0 = Of(f, "level_start"); var e = Of(f, "level_end");
      Check(s0.Count == 1 && e.Count == 1, "one level_start, one level_end (" + s0.Count + ", " + e.Count + ")");
      if (e.Count > 0 && s0.Count > 0) {
        var x = e[0]; int used = 0; foreach (var o in (System.Collections.IList)fCharges.GetValue(g)) if ((bool)o.GetType().GetField("fired").GetValue(o)) used++;
        int left = (int)fStock.GetValue(g) + live(g);
        Check(Val(x, "res") == "win", "res win (" + Val(x, "res") + ", pct " + Val(x, "pct") + ")");
        Check(Val(x, "tnt_used") == used.ToString(inv) && Val(x, "tnt_left") == left.ToString(inv), "tnt_used " + used + ", tnt_left " + left + " (" + Val(x, "tnt_used") + ", " + Val(x, "tnt_left") + ")");
        Check(Num(x, "sec") > 1f, "sec > 1 (" + Val(x, "sec") + ")");
        Check(Val(x, "try_n") == Val(s0[0], "try_n") && Num(x, "try_n") >= 1, "try_n as the level_start's (" + Val(s0[0], "try_n") + ")");
        Check(Val(x, "fail_reason") == null, "no fail_reason on a win");
        W("  " + x); }
      home(); next(); return; }
    return; }
  if (job == "out" || job == "waves" || job == "oops") {
    if (stage == 1) { play(2); stage = 2; return; }
    if (stage == 2) { var r = ready(2); if (r == null) return; last = r;
      if (job == "out") fStock.SetValue(r, 0);
      mLose.Invoke(r, new object[]{ job == "oops" ? "OOPS!" : null }); stage = 3; t0 = now(); return; }
    if (stage == 3) { if (now() - t0 < 0.5) return; loseCheck(job == "out" ? "out_of_tnt" : job, job == "out"); home(); next(); return; }
    return; }
  if (job == "home" || job == "restart") {
    if (stage == 1) { play(2); stage = 2; return; }
    if (stage == 2) { var r = ready(2); if (r == null) return; last = r; mPause.Invoke(r, null); stage = 3; t0 = now(); return; }
    if (stage == 3) { if (now() - t0 < 0.4) return; Check(click(job), "the pause card's " + job + " button"); stage = 4; t0 = now(); return; }
    if (stage == 4) {
      if (job == "restart") { var r2 = ready(2); if (r2 == null) { if (now() - t0 > 20) { Check(false, "no new try after Restart"); home(); next(); } return; } last = r2; }
      else if (now() - t0 < 0.8) return;
      var f = fresh(); var q = Of(f, "level_quit"); var s = Of(f, "level_start");
      Check(q.Count == 1 && Val(q[0], "how") == job, "one level_quit how " + job + " (" + q.Count + ")");
      Check(Of(f, "level_end").Count == 0, "no level_end");
      if (q.Count > 0) {
        Check(Num(q[0], "sec") >= 0.5f && s.Count >= 1 && Val(q[0], "try_n") == Val(s[0], "try_n"), "sec, try_n of the try (" + Val(q[0], "sec") + ", " + Val(q[0], "try_n") + ")");
        W("  " + q[0]); }
      if (job == "home") Check(!CityBlast.App.I.InLevel, "Home: not in a level");
      else {
        Check(s.Count == 2 && Val(s[1], "retry") == "true" && Num(s[1], "try_n") == Num(s[0], "try_n") + 1, "the new try: level_start retry true, try_n + 1 (" + (s.Count > 1 ? Val(s[1], "try_n") : "-") + ")");
        home(); }
      next(); return; }
    return; }
  if (job == "booster") {
    if (stage == 1) { play(2); stage = 2; return; }
    if (stage == 2) { var r = ready(2); if (r == null) return; last = r;
      mSpend.Invoke(r, new object[]{ "sky" });
      var paid = (Dictionary<string, int>)fPaid.GetValue(r); paid["net"] = 1; mSpend.Invoke(r, new object[]{ "net" });
      var b = Of(fresh(), "booster_use");
      Check(b.Count == 2, "two booster_use (" + b.Count + ")");
      if (b.Count == 2) {
        Check(Val(b[0], "key") == "sky" && Val(b[0], "source") == "stock", "sky from stock (" + Val(b[0], "key") + " " + Val(b[0], "source") + ")");
        Check(Val(b[1], "key") == "net" && Val(b[1], "source") == "pick", "net from the pick (" + Val(b[1], "key") + " " + Val(b[1], "source") + ")");
        Check(Val(b[0], "level") == "3" && Val(b[0], "wave") == "1", "level 3, wave 1"); }
      home(); next(); return; }
    return; }
  if (job == "session") {
    CityBlast.AnalyticsLog.OnPause(true); CityBlast.AnalyticsLog.OnPause(false);
    CityBlast.AnalyticsLog.OnPause(true);
    tA.GetField("pausedTicks", BS).SetValue(null, System.DateTime.UtcNow.Ticks - 40L * System.TimeSpan.TicksPerSecond);
    CityBlast.AnalyticsLog.OnPause(false);
    var f = fresh(); var en = Of(f, "session_end"); var re = Of(f, "session_resume"); var st = Of(f, "session_start");
    Check(en.Count == 2 && Val(en[0], "why") == "pause", "two session_end why pause (" + en.Count + ")");
    Check(re.Count == 1 && Num(re[0], "away") < 30f, "one session_resume, away < 30 (" + (re.Count > 0 ? Val(re[0], "away") : "-") + ")");
    Check(st.Count == 1 && Val(st[0], "kind") == "back" && Num(st[0], "away") >= 39f, "one session_start back, away 40 (" + (st.Count > 0 ? Val(st[0], "away") : "-") + ")");
    foreach (var s in f) W("  " + s);
    next(); return; }
  if (job == "error") {
    tA.GetField("errN", BS).SetValue(null, 0); ((HashSet<string>)tA.GetField("errSeen", BS).GetValue(null)).Clear();
    Debug.LogError("u217 bench error reading /Users/someone/Library/Caches/u217/secret-file.txt now");
    Debug.LogError("u217 bench error reading /Users/someone/Library/Caches/u217/secret-file.txt now");
    Debug.LogException(new System.Exception("u217 bench exception"));
    var e = Of(fresh(), "error");
    Check(e.Count == 2, "two error lines, the repeat not written (" + e.Count + ")");
    if (e.Count >= 1) Check(Val(e[0], "kind") == "error" && e[0].Contains("<path>") && !e[0].Contains("/Users/"), "error: kind error, path cut out: " + Val(e[0], "msg"));
    if (e.Count >= 2) Check(Val(e[1], "kind") == "exception" && Val(e[1], "msg").Contains("u217 bench exception"), "exception: kind exception (" + Val(e[1], "msg") + ", where " + Val(e[1], "where") + ")");
    next(); return; }
  if (job == "lowfps") {
    if (stage == 1) { play(2); stage = 2; return; }
    if (stage == 2) { var r = ready(2); if (r == null) return; last = r;
      tA.GetField("fpsT", BS).SetValue(null, 0f); tA.GetField("fpsN", BS).SetValue(null, 0); tA.GetField("lowFpsSent", BS).SetValue(null, false);
      for (int i = 0; i < 26; i++) CityBlast.AnalyticsLog.Tick(0.2f, true);
      var lf = Of(fresh(), "low_fps");
      Check(lf.Count == 1 && Num(lf[0], "fps") >= 4.5f && Num(lf[0], "fps") <= 5.5f && Val(lf[0], "level") == "3", "one low_fps, fps 5, level 3: " + (lf.Count > 0 ? lf[0] : "-"));
      home(); next(); return; }
    return; }
  if (job == "json") {
    var all = lines(); System.IO.File.WriteAllLines("/tmp/cbm/u217-lines.jsonl", all.ToArray());
    int bad = 0, gap = 0; long prev = -1; var counts = new Dictionary<string, int>();
    string[] keys = { "\"t\":", "\"ev\":", "\"seq\":", "\"build\":", "\"bguid\":", "\"platform\":\"editor\"", "\"country\":", "\"day_since_install\":", "\"session_n\":" };
    foreach (var s in all) {
      bool ok = s.StartsWith("{\"t\":") && s.EndsWith("}"); foreach (var key in keys) if (!s.Contains(key)) ok = false;
      if (!ok) { bad++; if (bad <= 3) W("  BAD " + s); }
      long q; if (long.TryParse(Val(s, "seq"), System.Globalization.NumberStyles.Integer, inv, out q)) { if (prev >= 0 && q != prev + 1) gap++; prev = q; }
      var ev = Val(s, "ev") ?? "?"; int c; counts.TryGetValue(ev, out c); counts[ev] = c + 1; }
    Check(all.Count > 0 && bad == 0, all.Count + " lines of this run, every one with t, ev, seq and the common fields (bad " + bad + ")");
    Check(gap == 0, "seq goes up by 1 (gaps " + gap + ")");
    int ends; counts.TryGetValue("level_end", out ends);
    Check(ends == 4, "4 level_end lines: l1, out, waves, oops (" + ends + ")");
    var sb = new System.Text.StringBuilder("  counts"); foreach (var kv in counts) sb.Append(' ').Append(kv.Key).Append('=').Append(kv.Value); W(sb.ToString());
    W("  python3 check: python3 -c \"import json;[json.loads(l) for l in open('/tmp/cbm/u217-lines.jsonl')];print('json ok')\"");
    next(); return; }
  if (job == "rotate") {
    tA.GetField("written", BS).SetValue(null, CityBlast.AnalyticsLog.MaxBytes);
    CityBlast.Services.Analytics.Event("bench_probe", new Dictionary<string, object> { { "job", "rotate" } });
    CityBlast.AnalyticsLog.Flush();
    bool moved = System.IO.File.Exists(file1) && !System.IO.File.Exists(file);
    CityBlast.Services.Analytics.Event("bench_probe", new Dictionary<string, object> { { "job", "after" } });
    CityBlast.AnalyticsLog.Flush();
    var nl = readFrom(file, 0);
    Check(moved, "past MaxBytes: events.jsonl moved to events.1.jsonl");
    Check(nl.Count == 1 && nl[0].Contains("\"job\":\"after\""), "the next line opens a new events.jsonl (" + nl.Count + " lines)");
    next(); return; }
  } catch (System.Exception e) { W("ERR " + (k < jobs.Count ? jobs[k] : "-") + " " + e); fail++; EditorApplication.update -= cb;
    PlayerPrefs.SetString(key0, save0); if (hadTries) PlayerPrefs.SetString(TK, tries0); else PlayerPrefs.DeleteKey(TK); PlayerPrefs.Save();
    CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); W("DONE"); }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp + " (file " + file + ")";
