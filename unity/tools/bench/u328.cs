// U-328 (PREP 321): the TNT ladder for a level short of TNT. The BODY of an MCP execute_code call (Play mode, Home on screen, no
// level open). Not in Assets. C# 6. Load it with the reflection loader (memory: bench-loader-reflection).
// Jobs: /tmp/cbm/u328-jobs.txt, one line per level "<position> <tnt>,<tnt>,..." (the position = BotBench's level number = the
// "Level" column of bots-blind.csv), default "7 24,28,32,36,40,44" (L7 first: QUEUE "one level per turn"). Each rung is
// BotBench.StartBlind(position, 10, "u328-L<pos>t<tnt>") at BotBench.tntOverride = tnt, no rescue (as u318 L8): 10 runs x moi /
// thuong / gioi. A rung PASSes when the 30 runs win >= 27 and every bot >= 8/10 (QUEUE U-328). The ladder stops at the first PASS;
// when the rung below it failed and lies >= 4 TNT lower, the middle one is run too (the lowest passing number is the one to keep).
// BotBench.Tick runs from EditorApplication.delayCall, never inside the MCP call (the nested PlayerLoop errors, memory 01/01 10:4x).
// Writes /tmp/cbm/u328.txt: per rung "<pos> t<tnt> moi a/10 thuong b/10 gioi c/10 = n/30 PASS|no (s)" and BotBench's summary under
// it; per level "<pos> KEEP t<tnt>" (or "<pos> NONE passed"); "DONE" last. The rows also go to unity/.loop/metrics/bots-*.csv.
// Stop it: CityBlast.Bench.BotBench.Stop() and write "stop" in /tmp/cbm/u328-stop.txt (checked between calls).
// Not measured here: the sample plan in one wave (tools/bench/play.cs "<pos>:P") and the wave-1 rule (plan TNT > 1/3 of the TNT).
Application.runInBackground = true;
string outp = "/tmp/cbm/u328.txt", jf = "/tmp/cbm/u328-jobs.txt", sf = "/tmp/cbm/u328-stop.txt";
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, ""); if (System.IO.File.Exists(sf)) System.IO.File.Delete(sf);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
var lines = System.IO.File.Exists(jf) ? System.IO.File.ReadAllLines(jf) : new[] { "7 24,28,32,36,40,44" };
var jobPos = new List<int>(); var jobTnt = new List<List<int>>();
foreach (var ln in lines) {
  var p = ln.Trim().Split(new[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries); if (p.Length < 2) continue;
  int pos; if (!int.TryParse(p[0], out pos) || pos < 1) continue;
  var ts = new List<int>(); foreach (var t in p[1].Split(',')) { int v; if (int.TryParse(t, out v) && v > 0 && !ts.Contains(v)) ts.Add(v); }
  ts.Sort(); if (ts.Count > 0) { jobPos.Add(pos); jobTnt.Add(ts); } }
if (jobPos.Count == 0) return "no job in " + jf;
if (CityBlast.App.I == null || !EditorApplication.isPlaying) return "enter Play first";
const int RUNS = 10;
var rx = new System.Text.RegularExpressions.Regex(@"^\s+(moi|thuong|gioi) (\d+)/(\d+)", System.Text.RegularExpressions.RegexOptions.Multiline);
int ji = 0, ti = 0, tnt = 0, keep = 0, failBelow = 0; bool running = false, midDone = false; double t0 = 0;
// the rungs of this level already run: tnt -> pass
var ran = new Dictionary<int, bool>();
System.Action next = null, step = null;
next = () => { EditorApplication.delayCall += () => step(); };
System.Action<string> finishLevel = why => {
  W(jobPos[ji] + (keep > 0 ? " KEEP t" + keep : " NONE passed") + (why != "" ? " (" + why + ")" : ""));
  ji++; ti = 0; keep = 0; failBelow = 0; midDone = false; ran.Clear(); };
step = () => {
  try {
    if (!EditorApplication.isPlaying) { W("ERR left Play"); return; }
    if (System.IO.File.Exists(sf)) { CityBlast.Bench.BotBench.Stop(); EditorApplication.isPaused = false; W("STOPPED"); W("DONE"); return; }
    if (ji >= jobPos.Count) { EditorApplication.isPaused = false; W("DONE"); return; }
    int pos = jobPos[ji];
    if (!running) {
      var ts = jobTnt[ji];
      // the rung to run: the middle one once (see the header), else the next of the list
      if (keep > 0 && !midDone && failBelow > 0 && keep - failBelow >= 4) { midDone = true; tnt = (keep + failBelow) / 2; }
      else if (keep > 0) { finishLevel(""); next(); return; }
      else if (ti < ts.Count) tnt = ts[ti++];
      else { finishLevel("every rung failed"); next(); return; }
      if (ran.ContainsKey(tnt)) { next(); return; }
      CityBlast.Bench.BotBench.tntOverride = tnt;
      string r = CityBlast.Bench.BotBench.StartBlind(pos.ToString(), RUNS, "u328-L" + pos + "t" + tnt);
      if (!r.StartsWith("queued 1 ")) { W("ERR start " + pos + " t" + tnt + ": " + r); CityBlast.Bench.BotBench.Stop(); finishLevel("no start"); next(); return; }
      running = true; t0 = EditorApplication.timeSinceStartup; next(); return; }
    string s = CityBlast.Bench.BotBench.Tick(8f);
    if (!s.StartsWith("DONE")) { next(); return; }
    running = false;
    int sum = 0, all = 0; bool each = true; var got = new Dictionary<string, string>();
    foreach (System.Text.RegularExpressions.Match m in rx.Matches(s)) {
      int w = int.Parse(m.Groups[2].Value), n = int.Parse(m.Groups[3].Value);
      sum += w; all += n; if (n <= 0 || w * 10 < 8 * n) each = false; got[m.Groups[1].Value] = w + "/" + n; }
    bool pass = all == 3 * RUNS && sum >= 27 && each;
    ran[tnt] = pass;
    System.Func<string, string> g = b => got.ContainsKey(b) ? got[b] : "?";
    W(pos + " t" + tnt + " moi " + g("moi") + " thuong " + g("thuong") + " gioi " + g("gioi") + " = " + sum + "/" + all + (pass ? " PASS" : " no")
      + " (" + (EditorApplication.timeSinceStartup - t0).ToString("0") + " s)");
    foreach (var l in s.Split('\n')) if (l.Trim().Length > 0 && !l.StartsWith("DONE")) W("   " + l.TrimEnd());
    if (pass) { if (keep == 0 || tnt < keep) keep = tnt; }
    else if (tnt > failBelow && (keep == 0 || tnt < keep)) failBelow = tnt;
    next();
  } catch (System.Exception e) { W("ERR " + e); CityBlast.Bench.BotBench.Stop(); EditorApplication.isPaused = false; W("DONE"); }
};
next();
return "ladder on " + jobPos.Count + " level(s) -> " + outp + " (about 1 min a rung)";
