// U-236 (L48j, Lead 01/01 07:0x): the BODY of an MCP execute_code call, started in EDIT mode (enters and leaves Play). Not in Assets.
// The real Game.Tap at screen pixels of a 1080 x 1920 Game view, opening camera (q0), clean save (next level = LEVEL, no upgrades, no
// boosters, every lesson done), Volley.stack on, Quality 2, 0.45 s between taps (no double tap), like test-20270101-0640 §3.
// Jobs: /tmp/cbm/u236tap-jobs.txt, one job per line "<name> <wave> [| <wave> ...]"; a wave = taps "x,y*n" (screen px, origin bottom
// left) or "bI*n" (the level's plan point on block I, put on screen) or "pI*n" (no tap: Game.Place on block I, centre of its face that
// looks most at the camera) separated by spaces; every wave ends with BLAST. Lines "level N" (play position, default 48) and
// "watch I J ..." (blocks whose hp is printed, default 1 2 3) set the run up. "mv" = mean shift (x, z) of WATCH[0]'s building.
// After each wave: score %, per building down / total (dead, or dropped > 1.5 m), the hp of blocks WATCH, Sim.ProbeBreaks() bond1s /
// fail1s. Results /tmp/cbm/u236tap.txt (DONE or ERR at the end), pictures /tmp/cbm/u236tap/<name>-w<k>.png when the name ends in "!".
if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "leave Play / wait for the compile first";
if (!EditorSettings.enterPlayModeOptionsEnabled || (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) == 0) return "needs Enter Play Mode without domain reload";
const int W = 1080, H = 1920; int LEVEL = 48; int[] WATCH = { 1, 2, 3 };
string KEY = CityBlast.Save.Key, dir = "/tmp/cbm/u236tap/", log = "/tmp/cbm/u236tap.txt", bak = "/tmp/cbm/uxtour-save.txt", jf = "/tmp/cbm/u236tap-jobs.txt";
if (System.IO.File.Exists(bak)) return "a tour died half way: " + bak + " holds the real save. Put it back into PlayerPrefs " + KEY + ", delete the file, start again";
if (!System.IO.File.Exists(jf)) return "no " + jf;
var F = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;
System.IO.Directory.CreateDirectory(dir); System.IO.File.WriteAllText(log, "");
string orig = PlayerPrefs.GetString(KEY, ""); bool had = PlayerPrefs.HasKey(KEY); int q0 = QualitySettings.GetQualityLevel(); bool bg0 = Application.runInBackground;
var jobs = new List<string>(); foreach (var ln in System.IO.File.ReadAllLines(jf)) { var lt = ln.Trim(); if (lt.Length == 0 || lt.StartsWith("#")) continue;
  if (lt.StartsWith("level ")) { LEVEL = int.Parse(lt.Substring(6)); continue; }
  if (lt.StartsWith("watch ")) { var ws = lt.Substring(6).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); WATCH = new int[ws.Length]; for (int i = 0; i < ws.Length; i++) WATCH[i] = int.Parse(ws[i]); continue; }
  jobs.Add(lt); }
// Game view -> W x H
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", F).GetValue(sizes, null); var tGr = grp.GetType(); int gi = -1, cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null);
for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == W && (int)tS.GetProperty("height").GetValue(z, null) == H) { gi = i; break; } }
if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { Activator.CreateInstance(tS, new object[] { Enum.Parse(tT, "FixedResolution"), W, H, "Phone 1080x1920" }) }); gi = cnt; }
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", F); int gi0 = (int)pSel.GetValue(gv, null);
// ---- helpers (Play)
var tG = typeof(CityBlast.Game); var fGame = typeof(CityBlast.App).GetField("game", F);
Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
var fStock = tG.GetField("stock", F); var fWave = tG.GetField("wave", F); var mTap = tG.GetMethod("Tap", F); var mBlast = tG.GetMethod("Blast", F);
Func<string, bool> up = n => CityBlast.UI.root != null && CityBlast.UI.root.Find(n) != null;
Action<string> drop = n => { var t = CityBlast.UI.root.Find(n); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); };
Func<CityBlast.SaveData> mk = () => { var d = new CityBlast.SaveData(); d.level = LEVEL - 1; d.coins = 1240; d.tutv = CityBlast.Save.TUT_V;
  foreach (var it in CityBlast.Intros.All) { var m = d.Intro(it.id); m.c = m.f = 1; }
  foreach (var id in new[] { "t2l1", "t2l2", "pre_wreck", "pre_net", "pre_sky" }) d.Intro(id).f = 1; return d; };
Func<string> bld = () => { var g = game(); var tot = new SortedDictionary<string, int>(); var dn = new Dictionary<string, int>();
  foreach (var b in g.sim.blocks) { if (b.anchor || b.prop || b.d == null) continue; string q = b.keep ? "KEEP" : b.d.bid; if (string.IsNullOrEmpty(q)) q = "?";
    int v; tot.TryGetValue(q, out v); tot[q] = v + 1; if (b.dead || b.spawn.y - b.P.y > 1.5f) { dn.TryGetValue(q, out v); dn[q] = v + 1; } }
  string s = ""; foreach (var kv in tot) { int v; dn.TryGetValue(kv.Key, out v); s += " " + kv.Key + ":" + v + "/" + kv.Value; } return s; };
Func<string> mv = () => { var g = game(); string b0 = g.sim.blocks[WATCH[0]].d.bid; Vector3 sum = Vector3.zero; int n = 0;
  foreach (var b in g.sim.blocks) { if (b.anchor || b.d == null || b.d.bid != b0 || b.rb == null) continue; sum += b.P - b.spawn; n++; }
  return n == 0 ? " mv " + b0 + " -" : " mv " + b0 + " x" + (sum.x / n).ToString("+0.0;-0.0") + " z" + (sum.z / n).ToString("+0.0;-0.0") + " (" + n + ")"; };
Func<string> hp = () => { var g = game(); string s = ""; foreach (int i in WATCH) { var b = g.sim.blocks[i]; s += " " + i + ":" + b.d.key + "=" + b.hp.ToString("0") + (b.dead ? "X" : "") + (b.spawn.y - b.P.y > 1.5f ? "v" : ""); } return s; };
Func<string, Vector2> pt = tok => { if (tok[0] == 'b') { int bi = int.Parse(tok.Substring(1)); var g = game(); foreach (var kv in g.L.plan) if (kv.Key == bi) { var m = g.sim.blocks[bi];
      var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)); var s = Camera.main.WorldToScreenPoint(pw); return new Vector2(s.x, s.y); } throw new Exception("no plan point on block " + bi); }
  var xy = tok.Split(','); return new Vector2(float.Parse(xy[0]), float.Parse(xy[1])); };
// ---- run
int job = -1, waveK = 0, tapI = 0, errs = 0, stage = 0, w0 = 0, st0 = 0; string st = "load", errTxt = "", fail = null, name = "", line = ""; double t0 = 0, start = EditorApplication.timeSinceStartup, tNext = 0;
var taps = new List<Vector2>(); var plc = new List<int>(); string[] waves = null; var mPlace = tG.GetMethod("Place", F);
Func<double> now = () => EditorApplication.timeSinceStartup;
Action<string> say = s => System.IO.File.AppendAllText(log, s + "\n");
Application.LogCallback onLog = (m, s, ty) => { if (ty == LogType.Error || ty == LogType.Exception || ty == LogType.Assert) { errs++; if (errTxt.Length < 1500) errTxt += m + "\n"; } };
EditorApplication.CallbackFunction cb = null;
Action finish = () => {
  CityBlast.Volley.stack = true;
  if (had) PlayerPrefs.SetString(KEY, orig); else PlayerPrefs.DeleteKey(KEY); PlayerPrefs.Save();
  bool same = PlayerPrefs.GetString(KEY, "") == orig; if (same) System.IO.File.Delete(bak);
  Application.logMessageReceived -= onLog; EditorApplication.update -= cb; QualitySettings.SetQualityLevel(q0, false); pSel.SetValue(gv, gi0, null); Application.runInBackground = bg0;
  say("save same " + same + ", console errors " + errs + "\n" + errTxt + (now() - start).ToString("0") + " s\n" + (fail == null && same ? "DONE" : "ERR " + fail)); };
Action nextJob = () => { job++; if (job >= jobs.Count) { stage = 2; EditorApplication.isPlaying = false; return; }
  var sp = jobs[job].IndexOf(' '); name = sp < 0 ? jobs[job] : jobs[job].Substring(0, sp); waves = (sp < 0 ? "" : jobs[job].Substring(sp + 1)).Split('|'); waveK = 0; line = name + ":"; st = "load"; };
cb = () => { try {
  if (stage == 2) { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying) { stage = 3; finish(); } return; }
  if (stage == 3) return;
  if (stage == 0) { if (EditorApplication.isPlaying) { stage = 1; nextJob(); } else if (now() - start > 60) { fail = "Play did not start"; stage = 2; EditorApplication.isPlaying = false; } return; }
  if (!EditorApplication.isPlaying) { fail = "Play was stopped at job " + job; stage = 2; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate(); Application.runInBackground = true;
  if (CityBlast.App.I == null || CityBlast.Screens.I == null) return;
  drop("dailyModal"); drop("offerModal");
  var g = game();
  if (st == "home") { if (now() - t0 < 1.0) return; nextJob(); return; }
  if (st == "load") { if (!CityBlast.Screens.I.HomeVisible || g != null || up("studio") || (bool)typeof(CityBlast.App).GetField("busy", F).GetValue(CityBlast.App.I)) return; CityBlast.Volley.stack = true; CityBlast.Save.D = mk(); CityBlast.Save.Write(); CityBlast.App.I.PlayLevel(LEVEL - 1, true, true); t0 = now(); st = "plan"; return; }
  if (g == null || g.levelIdx != LEVEL - 1 || g.L == null) { if (now() - t0 > 60) throw new Exception(name + ": level never loaded"); return; }
  if (st == "plan") { if (g.phase != CityBlast.Game.Phase.Plan || now() - t0 < 2.5) return;
    taps.Clear(); plc.Clear(); foreach (var tok in waves[waveK].Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) { var p = tok.Split('*'); int n = p.Length > 1 ? int.Parse(p[1]) : 1;
      int pb = p[0][0] == 'p' ? int.Parse(p[0].Substring(1)) : -1; var v = pb >= 0 ? Vector2.zero : pt(p[0]); for (int i = 0; i < n; i++) { taps.Add(v); plc.Add(pb); } }
    tapI = 0; tNext = now(); st0 = (int)fStock.GetValue(g); st = "tap"; return; }
  if (st == "tap") { if (now() < tNext) return;
    if (tapI < taps.Count) { if (plc[tapI] < 0) mTap.Invoke(g, new object[] { taps[tapI] });
      else { var m = g.sim.blocks[plc[tapI]]; if (!m.dead && m.rb != null) { var toC = Camera.main.transform.position - m.P; Vector3 ax = Vector3.zero; float best = -1e9f; float hh = 0;
          foreach (var a in new[] { m.Q * Vector3.right, m.Q * Vector3.left, m.Q * Vector3.forward, m.Q * Vector3.back }) { float d = Vector3.Dot(a, toC); if (d > best) { best = d; ax = a; } }
          hh = Mathf.Abs(Vector3.Dot(ax, m.Q * Vector3.right)) > 0.5f ? m.half.x : m.half.z; mPlace.Invoke(g, new object[] { m, m.P + ax * hh, ax }); } }
      tapI++; tNext = now() + 0.45; return; }
    int used = st0 - (int)fStock.GetValue(g); w0 = (int)fWave.GetValue(g);
    if (used == 0) { line += " W" + (waveK + 1) + " nothing placed (all targets gone)"; st = "tohome"; t0 = now(); return; }
    var hosts = new SortedDictionary<string, int>(); foreach (var c in (System.Collections.IEnumerable)tG.GetField("charges", F).GetValue(g)) { var tc = c.GetType(); if ((bool)tc.GetField("fired", F).GetValue(c)) continue;
      var hm = tc.GetField("host", F).GetValue(c) as CityBlast.Member; string hk = hm == null ? "-" : hm.i + ":" + hm.d.bid + ":" + hm.d.key; int hn; hosts.TryGetValue(hk, out hn); hosts[hk] = hn + 1; }
    string hs = ""; foreach (var kv in hosts) hs += " " + kv.Key + "x" + kv.Value;
    if (name.EndsWith("!")) ScreenCapture.CaptureScreenshot(dir + name.TrimEnd('!') + "-w" + (waveK + 1) + "-pre.png");
    line += " W" + (waveK + 1) + " taps " + taps.Count + " placed " + used + " on" + hs; mBlast.Invoke(g, null); t0 = now(); st = "boom"; return; }
  if (st == "boom") {
    bool end = (g.phase == CityBlast.Game.Phase.Plan && (int)fWave.GetValue(g) > w0) || g.phase == CityBlast.Game.Phase.Done || up("lose") || up("cleared");
    if (!end && now() - t0 < 40) return;
    line += " -> " + (g.sim.Score() * 100f).ToString("0.0") + "% " + g.phase + (up("cleared") ? " WIN" : up("lose") ? " LOSE" : "") + bld() + mv() + " hp" + hp() + " " + g.sim.ProbeBreaks().Split(new[] { ",\"fail\"" }, StringSplitOptions.None)[0].Replace("\"bond\":", "") + " fail1s" + g.sim.ProbeBreaks().Split(new[] { "\"fail1s\":" }, StringSplitOptions.None)[1].Split('}')[0] + "}" + (now() - t0 > 40 ? " TIMEOUT" : "");
    if (name.EndsWith("!")) ScreenCapture.CaptureScreenshot(dir + name.TrimEnd('!') + "-w" + (waveK + 1) + "-end.png");
    waveK++;
    if (waveK < waves.Length && g.phase == CityBlast.Game.Phase.Plan) { st = "plan"; t0 = now() - 2.0; return; }
    st = "tohome"; t0 = now(); return; }
  if (st == "tohome") { if (now() - t0 < 0.4) return; say(line); drop("cleared"); drop("lose"); CityBlast.App.I.GoHome(0, false, true); st = "home"; t0 = now(); return; }
} catch (Exception e) { fail = "" + (e.InnerException ?? e); if (stage < 2) { stage = 2; EditorApplication.isPlaying = false; } else { stage = 3; EditorApplication.update -= cb; System.IO.File.AppendAllText(log, "ERR " + fail + "\n"); } } };
System.IO.File.WriteAllText(bak, orig);
PlayerPrefs.SetString(KEY, JsonUtility.ToJson(mk())); PlayerPrefs.Save();
QualitySettings.SetQualityLevel(2, false); pSel.SetValue(gv, gi, null); Application.logMessageReceived += onLog; EditorApplication.update += cb; EditorApplication.isPlaying = true;
return "started " + jobs.Count + " jobs";
