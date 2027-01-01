// U-301 (PREP 322): the blind bots on several new levels in a row, with the level files' own TNT (no ladder, no override, no rescue).
// The BODY of an MCP execute_code call (Play mode, Home on screen, no level open). Not in Assets. C# 6. Load it with the reflection
// loader (memory: bench-loader-reflection).
// Jobs: /tmp/cbm/u301-jobs.txt, one batch a line "<positions csv> <runs per bot> [tag] [noise]", default "48,50,51,52,53,54 10 u301-b322".
// noise 1 = BotBench.noise (the workshop web bot's NOISE=1 human aim), 0 or missing = the exact aim; set per batch (Stop() resets it).
// A position is the play position (BotBench.StartBlind's level number = the "Level" column of bots-blind.csv), not the file slot.
// BotBench.Tick runs from EditorApplication.delayCall, never inside the MCP call (the nested PlayerLoop errors, memory 01/01 10:4x).
// Writes /tmp/cbm/u301blind.txt: BotBench's summary of each batch (indented), then one line a position
// "<pos> L<slot> <name> [<tier>] moi a/n thuong b/n gioi c/n = s/N, wave-1 wins k" and "DONE" last. The rows also go to
// unity/.loop/metrics/bots-*.csv. Stop it: CityBlast.Bench.BotBench.Stop() and write "stop" in /tmp/cbm/u301-stop.txt.
// Read it with PLAN-51-100 (blind bands: rest 9-10/10, normal 7-9/10, hard / boss 3-5/10) and the Lead's 01/01 11:10 gate for a normal
// workshop level (the Unity bots win >= 2/3; the Gemini tester's 10 runs decide the tier).
Application.runInBackground = true;
string outp = "/tmp/cbm/u301blind.txt", jf = "/tmp/cbm/u301-jobs.txt", sf = "/tmp/cbm/u301-stop.txt";
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, ""); if (System.IO.File.Exists(sf)) System.IO.File.Delete(sf);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
var lines = System.IO.File.Exists(jf) ? System.IO.File.ReadAllLines(jf) : new[] { "48,50,51,52,53,54 10 u301-b322" };
var jobLv = new List<string>(); var jobRuns = new List<int>(); var jobTag = new List<string>(); var jobNoise = new List<int>();
foreach (var ln in lines) {
  var p = ln.Trim().Split(new[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries); if (p.Length < 2) continue;
  int runs; if (!int.TryParse(p[1], out runs) || runs < 1) continue;
  int nz = 0; if (p.Length > 3) int.TryParse(p[3], out nz);
  jobLv.Add(p[0]); jobRuns.Add(runs); jobTag.Add(p.Length > 2 ? p[2] : "u301-b322"); jobNoise.Add(nz); }
if (jobLv.Count == 0) return "no job in " + jf;
if (CityBlast.App.I == null || !EditorApplication.isPlaying) return "enter Play first";
int nLv = CityBlast.App.I.levels.Count;
var rxHead = new System.Text.RegularExpressions.Regex(@"^L(\d+) (.+?) \[(\w+)");
var rxBot = new System.Text.RegularExpressions.Regex(@"^\s+(moi|thuong|gioi) (\d+)/(\d+) \(dot1 (\d+)\)");
int ji = 0; bool running = false; double t0 = 0;
System.Action next = null, step = null;
next = () => { EditorApplication.delayCall += () => step(); };
// one line a position out of a batch summary
System.Action<string> digest = s => {
  int pos = 0; string name = "", tier = ""; var got = new Dictionary<string, string>(); int sum = 0, all = 0, dot1 = 0;
  System.Action flush = () => {
    if (pos <= 0) return;
    int slot = pos <= nLv ? CityBlast.App.I.levels[pos - 1].slot : -1;
    System.Func<string, string> g = b => got.ContainsKey(b) ? got[b] : "?";
    W(pos + " L" + slot + " " + name + " [" + tier + "] moi " + g("moi") + " thuong " + g("thuong") + " gioi " + g("gioi") + " = " + sum + "/" + all + ", wave-1 wins " + dot1); };
  foreach (var raw in s.Split('\n')) {
    var l = raw.TrimEnd(); var mh = rxHead.Match(l);
    if (mh.Success) { flush(); pos = int.Parse(mh.Groups[1].Value); name = mh.Groups[2].Value; tier = mh.Groups[3].Value; got.Clear(); sum = 0; all = 0; dot1 = 0; continue; }
    var mb = rxBot.Match(l);
    if (mb.Success && pos > 0) { int w = int.Parse(mb.Groups[2].Value), n = int.Parse(mb.Groups[3].Value); got[mb.Groups[1].Value] = w + "/" + n; sum += w; all += n; dot1 += int.Parse(mb.Groups[4].Value); } }
  flush(); };
step = () => {
  try {
    if (!EditorApplication.isPlaying) { W("ERR left Play"); return; }
    if (System.IO.File.Exists(sf)) { CityBlast.Bench.BotBench.Stop(); EditorApplication.isPaused = false; W("STOPPED"); W("DONE"); return; }
    if (!running) {
      if (ji >= jobLv.Count) { EditorApplication.isPaused = false; W("DONE"); return; }
      // a variant left by another bench (u328's tntOverride, a rescue, a trial file) must not leak into these runs
      CityBlast.Bench.BotBench.tntOverride = 0; CityBlast.Bench.BotBench.rescueTnt = 0; CityBlast.Bench.BotBench.hpMul = 1f; CityBlast.Bench.BotBench.bondMul = 1f;
      CityBlast.Bench.BotBench.levelRes = null; CityBlast.Bench.BotBench.levelResSlot = 0; CityBlast.Bench.BotBench.rotFrom = 16;
      CityBlast.Bench.BotBench.noise = jobNoise[ji];
      string r = CityBlast.Bench.BotBench.StartBlind(jobLv[ji], jobRuns[ji], jobTag[ji]);
      W("batch " + jobLv[ji] + " x" + jobRuns[ji] + " " + jobTag[ji] + (jobNoise[ji] > 0 ? " noise " + jobNoise[ji] : "") + ": " + r);
      if (!r.StartsWith("queued ")) { CityBlast.Bench.BotBench.Stop(); ji++; next(); return; }
      running = true; t0 = EditorApplication.timeSinceStartup; next(); return; }
    string s = CityBlast.Bench.BotBench.Tick(8f);
    if (!s.StartsWith("DONE")) { next(); return; }
    running = false;
    W("batch " + jobLv[ji] + " done in " + (EditorApplication.timeSinceStartup - t0).ToString("0") + " s");
    foreach (var l in s.Split('\n')) if (l.Trim().Length > 0 && !l.StartsWith("DONE")) W("   " + l.TrimEnd());
    digest(s);
    ji++; next();
  } catch (System.Exception e) { W("ERR " + e); CityBlast.Bench.BotBench.Stop(); EditorApplication.isPaused = false; W("DONE"); }
};
next();
return "blind bots on " + jobLv.Count + " batch(es) -> " + outp + " (about 1-2 min a level at 10 runs a bot)";
