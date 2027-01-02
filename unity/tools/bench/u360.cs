// U-360 (Khai 02/01/2027 "bỏ chạm đúp để nổ", "chồng TNT x2 x3 bị lệch"; QUEUE U-360, Lead 14:2x): the BODY of an MCP
// execute_code call (Play mode, App started, Home on screen). Not in Assets. C# 6. Fingers go through Game.FakePts (one list per
// frame, id 9201), so every tap takes the real path (HandleInput -> Finger -> Tap). Lives off for the run. A fresh try of the level
// for every job; "rotate" marked done, and the L1 lesson marked done ("t2l1"): lv:1 measures the tap rule, not the lesson (U-77b
// keeps its own rule in the lesson, tools/bench/u352.cs). Between the trials of a job the TNT are taken off (their objects
// destroyed, the list emptied, stock put back) so each trial starts on the same standing level. Jobs (/tmp/cbm/u360-jobs.txt
// overrides the list below; spaces or lines between jobs; a setting holds for the jobs after it):
//   size:<w>x<h>        the Game view (added when missing, as play.cs does), then 1 s
//   lv:<pos>[:far]      the level (play position) of the next jobs; far = zoomed out all the way first (CameraRig zoomT = zMax,
//                       put back at every trial if a tap reset the view)
//   pad:<pt> r:<pt>     Game.TntTapPad / Game.TntTapR for the next jobs (the old values are put back at the end): to settle them
//   grid[:<s>[:<f|s|fs>]]  the QUEUE table: TNT 1 on spot s, then two taps at TNT 1's picture middle + 0 pt, or 8 / 15 / 20 pt in
//                       8 directions (E NE N NW W SW S SE, screen up = N), each 0.12 s (f, "nhịp nhanh") or 1 s (s, "chậm") after the
//                       tap before it: want both on TNT 1's stack (x2, then x3), nothing fired. Each tap also says what the rule
//                       before U-360 made of it: stack / BLAST (its double tap) / BESIDE (the same part, > 0.6 m: a 2nd TNT) / OTHER
//                       (another part) / nothing; "old" times its double tap as on a phone (the gap as set + 2 frames at 60 fps),
//                       not by the Editor's gap. Ends with a table per offset: taps, new on the stack, new fired, old ...
//   adj                 up to 3 pairs of neighbouring columns (the same building, centres <= 3.5 m apart, each one taken by a tap
//                       on its own middle), fast and slow: want two TNT apart (B's never on A's stack), nothing fired
//   two[:<s>]           spots s and s+1 (>= 90 pt apart), fast and slow: want two TNT apart
//   pic:<where>[:<s>]   TNT 1, then 0.5 s later a tap on its picture at where = mid / top / bot / left / right / tr (50/50,
//                       50/88, 50/12, 12/50, 88/50, 88/88 % across / up its rect): want x2
//   out[:<s>]           TNT 1, then a tap 8 pt outside both TntTapPad and TntTapR: want what the old rule does (Aim: on TNT 1's
//                       stack only if the same part within 0.6 m)
//   dbl[:<s>] tri[:<s>] 2 / 3 taps on spot s one right after the other: want x2 / x3, nothing fired
//   many:<n>[:<s>]      TNT 1, then n taps on its picture's middle 0.35 s apart: want x(n+1), one picture
//   blast[:<s>]         3 taps on spot s, 1 on spot s+1, then BLAST: want x3 + 1, then all 4 fired
//   l3                  position 3 with "t2dbl" taken out of the save: 1 TNT, 2 s: no "Double-tap" words (U-286's lesson is gone)
// <s> = which spot: the s-th standing part nearest the middle of the screen whose own face a tap on its centre takes (Aim).
// The Editor's frame rate sets the real gap (printed): under load "0.12 s" comes out as the gap plus two frames.
// The real save (PlayerPrefs string + Save.D), LivesConfig.On, TntTapPad / TntTapR and Game.FakePts are put back at the end
// (also on an error). Writes /tmp/cbm/u360.txt: "ok" / "FAIL" lines, the tables, "OK n" or "FAIL bad/all", "DONE" last. Shots
// /tmp/cbm/u360-<job #>.png after pic / many / tri / dbl.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var SF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static;
var tG = typeof(CityBlast.Game); var tR = typeof(CityBlast.CameraRig);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fCharges = tG.GetField("charges", BF); var fStock = tG.GetField("stock", BF); var fTutor = tG.GetField("tutor", BF); var fRig = tG.GetField("rig", BF);
var mAim = tG.GetMethod("Aim", BF); var mBlast = tG.GetMethod("Blast", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var fZoomT = tR.GetField("zoomT", BF); var fZoomK = tR.GetField("zoomK", BF); var fZMax = tR.GetField("zMax", BF);
var tC = tG.GetNestedType("Charge", BF);
var fcHost = tC != null ? tC.GetField("host") : null; var fcStack = tC != null ? tC.GetField("stack") : null; var fcFired = tC != null ? tC.GetField("fired") : null;
var fcWorld = tC != null ? tC.GetField("world") : null; var fcArt = tC != null ? tC.GetField("art") : null; var fcGo = tC != null ? tC.GetField("go") : null;
var fPad = tG.GetField("TntTapPad", SF); var fR = tG.GetField("TntTapR", SF);
foreach (var o in new object[] { fGame, fBusy, fCharges, fStock, fTutor, fRig, mAim, mBlast, mEnd, fZoomT, fZoomK, fZMax, tC, fcHost, fcStack, fcFired, fcWorld, fcArt, fcGo, fPad, fR })
  if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
// the Game view size (play.cs "size:")
var gvEa = typeof(Editor).Assembly; var gvT = gvEa.GetType("UnityEditor.GameView"); var gvTS = gvEa.GetType("UnityEditor.GameViewSizes"); var gvTZ = gvEa.GetType("UnityEditor.GameViewSize"); var gvTT = gvEa.GetType("UnityEditor.GameViewSizeType");
System.Func<int, int, string> gvSet = (gw, gh) => {
  var sizes = typeof(ScriptableSingleton<>).MakeGenericType(gvTS).GetProperty("instance").GetValue(null, null);
  var grp = gvTS.GetProperty("currentGroup", BF).GetValue(sizes, null); var tGr = grp.GetType();
  int cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null), at = -1;
  for (int i = 0; i < cnt && at < 0; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)gvTZ.GetProperty("width").GetValue(z, null) == gw && (int)gvTZ.GetProperty("height").GetValue(z, null) == gh) at = i; }
  if (at < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new object[] { System.Activator.CreateInstance(gvTZ, new object[] { System.Enum.Parse(gvTT, "FixedResolution"), gw, gh, "iPhone " + gw + "x" + gh }) }); at = cnt; }
  var gv = EditorWindow.GetWindow(gvT); gvT.GetProperty("selectedSizeIndex", BF).SetValue(gv, at, null); return "size " + gw + "x" + gh + " (index " + at + ")"; };
string outp = "/tmp/cbm/u360.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
bool livesOn0 = CityBlast.LivesConfig.On; CityBlast.LivesConfig.On = false;
float pad0 = (float)fPad.GetValue(null), r0 = (float)fR.GetValue(null);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (name, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + name + " | " + got); };
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<float, string> F1 = v => v.ToString("0.0", inv);
System.Func<float, string> F2 = v => v.ToString("0.00", inv);
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<CityBlast.Game, List<object>> chs = gm => { var l = new List<object>(); foreach (var o in (System.Collections.IList)fCharges.GetValue(gm)) l.Add(o); return l; };
System.Func<object, bool> firedOf = o => (bool)fcFired.GetValue(o);
System.Func<object, object> headOf = o => fcStack.GetValue(o) ?? o;
System.Func<object, CityBlast.Member> hostOf = o => fcHost.GetValue(o) as CityBlast.Member;
System.Func<CityBlast.Game, List<object>> liveOf = gm => chs(gm).FindAll(o => !firedOf(o));
System.Func<CityBlast.Game, int> firedN = gm => chs(gm).FindAll(o => firedOf(o)).Count;
System.Func<CityBlast.Game, int> stockOf = gm => (int)fStock.GetValue(gm);
System.Func<float, float> pt = px => px / CityBlast.UI.Scale;
// the stacks of the live TNT: "#host xN" per first TNT, placing order; and how many pictures are drawn
System.Func<CityBlast.Game, string> stacks = gm => {
  var l = liveOf(gm); var s = ""; var heads = new List<object>();
  foreach (var o in l) { var h = headOf(o); if (!heads.Contains(h)) heads.Add(h); }
  int pics = 0; foreach (var o in l) { var a = fcArt.GetValue(o) as Transform; if (a != null && a.gameObject.activeInHierarchy) pics++; }
  foreach (var h in heads) { int n = l.FindAll(o => headOf(o) == h).Count; var hm = hostOf(h); s += (s == "" ? "" : ", ") + "#" + (hm != null ? hm.i : -1) + " x" + n; }
  return (s == "" ? "none" : s) + " | " + pics + " picture(s) | stock " + stockOf(gm) + " | fired " + firedN(gm) + " | phase " + gm.phase; };
// a TNT picture's rect on screen, px (Game.TntUnder's way: the quad's corners)
System.Func<object, Rect> picRect = o => {
  var a = fcArt.GetValue(o) as Transform; var cm = Camera.main;
  Vector3 p = cm.WorldToScreenPoint(a.TransformPoint(-0.5f, -0.5f, 0f)), q = cm.WorldToScreenPoint(a.TransformPoint(0.5f, 0.5f, 0f));
  return Rect.MinMaxRect(Mathf.Min(p.x, q.x), Mathf.Min(p.y, q.y), Mathf.Max(p.x, q.x), Mathf.Max(p.y, q.y)); };
// is sc in the new rule's reach of this picture (its rect + TntTapPad, or TntTapR from its middle)
System.Func<object, Vector2, bool> inZone = (o, sc) => {
  var r = picRect(o); float pad = (float)fPad.GetValue(null) * CityBlast.UI.Scale, rr = (float)fR.GetValue(null) * CityBlast.UI.Scale;
  return (sc.x >= r.xMin - pad && sc.x <= r.xMax + pad && sc.y >= r.yMin - pad && sc.y <= r.yMax + pad) || Vector2.Distance(sc, r.center) <= rr; };
// the part a tap at sc takes (Game.Aim) and its point: null = none
System.Func<CityBlast.Game, Vector2, object[]> aim = (gm, sc) => { var a = new object[] { sc, null, Vector3.zero, Vector3.up, false }; mAim.Invoke(gm, a); return a; };
// the rule before U-360 (git 0a664ab6^ Game.Tap), its part that does not hang on time, on the TNT down before this tap:
// [0] = what a Place would do: stack (onto t1) / stack-other / BESIDE / OTHER / nothing; [1] = "1" when its double tap would fire
// (onCharge: the part taken carries a live TNT or the point is within 0.8 m of one; no part: a TNT within 24 pt on screen)
System.Func<CityBlast.Game, Vector2, object, string[]> oldGeo = (gm, sc, t1) => {
  var a = aim(gm, sc); var am = a[1] as CityBlast.Member; var ap = (Vector3)a[2];
  var live = liveOf(gm); float dp = 24f * CityBlast.UI.Scale; var cm = Camera.main; bool onCh = false;
  foreach (var o in live) {
    var w = (Vector3)fcWorld.GetValue(o);
    if (am != null ? (hostOf(o) == am || Vector3.Distance(w, ap) < 0.8f) : Vector2.Distance((Vector2)cm.WorldToScreenPoint(w), sc) < dp) { onCh = true; break; } }
  string geo;
  if (am == null) geo = "nothing";
  else {
    object st = null; foreach (var o in live) if (hostOf(o) == am && Vector3.Distance((Vector3)fcWorld.GetValue(o), ap) < 0.6f) { st = headOf(o); break; }
    geo = st != null ? (st == t1 ? "stack" : "stack-other") : (t1 != null && am == hostOf(t1) ? "BESIDE" : "OTHER"); }
  return new[] { geo, onCh ? "1" : "0" }; };
// spots: standing parts near the middle of the screen whose own face a tap on their centre takes, >= 90 pt apart
System.Func<CityBlast.Game, List<Vector2>> spots = gm => {
  var cm = Camera.main; var c0 = new Vector2(cm.pixelWidth * 0.5f, cm.pixelHeight * 0.5f); var cand = new List<Vector2>(); var res = new List<Vector2>();
  foreach (var b in gm.sim.blocks) {
    if (b.anchor || b.keep || b.prop || b.dead || b.rb == null || !gm.sim.Standing(b)) continue;
    var sp = cm.WorldToScreenPoint(b.P); if (sp.z <= 0) continue;
    if (sp.x < cm.pixelWidth * 0.2f || sp.x > cm.pixelWidth * 0.8f || sp.y < cm.pixelHeight * 0.3f || sp.y > cm.pixelHeight * 0.75f) continue;
    var a = aim(gm, new Vector2(sp.x, sp.y)); if (a[1] != b) continue;
    cand.Add(new Vector2(sp.x, sp.y)); }
  cand.Sort((x, y) => Vector2.Distance(x, c0).CompareTo(Vector2.Distance(y, c0)));
  foreach (var c in cand) { bool far = true; foreach (var r in res) if (Vector2.Distance(r, c) < 90f * CityBlast.UI.Scale) far = false; if (far) res.Add(c); }
  return res; };
// neighbouring columns: standing, upright (half height >= 1.5 x half width), the same building, centres <= 3.5 m apart on the
// ground, each taken by a tap on its own middle; nearest on the ground first: [screen A, screen B, "#a #b d m"]
System.Func<CityBlast.Game, List<object[]>> colPairs = gm => {
  var cm = Camera.main; var cols = new List<CityBlast.Member>(); var scr = new List<Vector2>(); var res = new List<object[]>();
  foreach (var b in gm.sim.blocks) {
    if (b.anchor || b.keep || b.prop || b.dead || b.rb == null || !gm.sim.Standing(b)) continue;
    if (b.half.y < 1.5f * Mathf.Max(b.half.x, b.half.z) || b.d == null || string.IsNullOrEmpty(b.d.bid)) continue;
    var sp = cm.WorldToScreenPoint(b.P); if (sp.z <= 0) continue;
    if (sp.x < cm.pixelWidth * 0.05f || sp.x > cm.pixelWidth * 0.95f || sp.y < cm.pixelHeight * 0.1f || sp.y > cm.pixelHeight * 0.9f) continue;
    var a = aim(gm, new Vector2(sp.x, sp.y)); if (a[1] != b) continue;
    cols.Add(b); scr.Add(new Vector2(sp.x, sp.y)); }
  var cand = new List<object[]>();
  for (int i = 0; i < cols.Count; i++) for (int j = i + 1; j < cols.Count; j++) {
    if (cols[i].d.bid != cols[j].d.bid) continue;
    var dv = cols[i].P - cols[j].P; dv.y = 0f; float dw = dv.magnitude; if (dw > 3.5f) continue;
    cand.Add(new object[] { scr[i], scr[j], "#" + cols[i].i + " #" + cols[j].i + " (" + cols[i].d.bid + ") " + F2(dw) + " m apart, " + F1(pt(Vector2.Distance(scr[i], scr[j]))) + " pt on screen", dw }); }
  cand.Sort((x, y) => ((float)x[3]).CompareTo((float)y[3]));
  var used = new List<Vector2>();
  foreach (var c in cand) { if (res.Count >= 3) break; if (used.Contains((Vector2)c[0]) && used.Contains((Vector2)c[1])) continue; res.Add(c); used.Add((Vector2)c[0]); used.Add((Vector2)c[1]); }
  return res; };
System.Action<Vector2> tapAt = pos => {   // a tap = a down frame then an up frame
  CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9201, pos = pos, began = true, ended = false } });
  CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9201, pos = pos, began = false, ended = true } }); };
// take every TNT off (objects destroyed, list emptied, stock back): the next trial starts on the same standing level
System.Action<CityBlast.Game, int> clearAll = (gm, n) => {
  var list = (System.Collections.IList)fCharges.GetValue(gm);
  foreach (var o in list) { var go = fcGo.GetValue(o) as GameObject; if (go != null) UnityEngine.Object.Destroy(go); }
  list.Clear(); fStock.SetValue(gm, n); if (CityBlast.Hud.I != null) CityBlast.Hud.I.SetTnt(n); };
System.Func<Transform, string> texts = t => { if (t == null) return "-"; var s = ""; foreach (var tx in t.GetComponentsInChildren<UnityEngine.UI.Text>(false)) s += (s == "" ? "" : " / ") + tx.text; return s; };
System.Action restore = () => { CityBlast.Game.FakePts.Clear(); CityBlast.LivesConfig.On = livesOn0; fPad.SetValue(null, pad0); fR.SetValue(null, r0);
  PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };

string jf = "/tmp/cbm/u360-jobs.txt";
var jobs = new List<string>((System.IO.File.Exists(jf) ? System.IO.File.ReadAllText(jf)
  : "size:1080x1920 lv:1 grid adj two lv:14 grid adj two lv:45 grid adj two lv:45:far grid adj two "
  + "lv:13 pic:mid pic:top pic:bot pic:left pic:right pic:tr pic:top:1 pic:tr:1 out out:1 dbl dbl:1 tri tri:1 many:3 blast l3 "
  + "size:1320x2868 lv:1 grid adj two lv:14 grid adj two lv:45 grid adj two lv:45:far grid adj two lv:13 pic:top pic:tr out dbl tri blast")
  .Split(new[] { ' ', '\n', '\r', '\t' }, System.StringSplitOptions.RemoveEmptyEntries));
string[] dirN = { "E", "NE", "N", "NW", "W", "SW", "S", "SE" }; float[] rads = { 0f, 8f, 15f, 20f };
int k = 0, stage = 0, curIdx = 12, stock0 = 0, ti = 0, tapI = 0, liveB = 0, firedB = 0, waitF = 0, afterZoom = 2;
bool curFar = false; double t0 = 0, tJob = 0, prevT = 0, tTrial = 0;
var trials = new List<object[]>();   // { label, List<object[]> taps { kind, Vector2 arg, float gap }, expect, radius index }
object tnt1 = null; Vector2 prevPos = Vector2.zero, curPos = Vector2.zero; string[] pend = null;
string resS = "", olds = "", gaps = "", zones = "", picSz = ""; var trialHeads = new List<object>();
var tally = new int[4, 8];   // per radius: taps, new on the stack, new fired, old stack, old BLAST, old BESIDE, old OTHER, old nothing
System.Action next = () => { k++; stage = 0; CityBlast.Game.FakePts.Clear(); };
System.Func<CityBlast.Game, object[], Vector2> target = (gm, tp) => {
  string kd = (string)tp[0]; var ar = (Vector2)tp[1];
  if (kd == "spot") return ar;
  var r = picRect(tnt1);
  if (kd == "pic") return r.center + ar * CityBlast.UI.Scale;
  if (kd == "frac") return new Vector2(Mathf.Lerp(r.xMin, r.xMax, ar.x), Mathf.Lerp(r.yMin, r.yMax, ar.y));
  float pad = (float)fPad.GetValue(null) * CityBlast.UI.Scale, rr = (float)fR.GetValue(null) * CityBlast.UI.Scale;
  return new Vector2(Mathf.Max(r.xMax + pad, r.center.x + rr) + 8f * CityBlast.UI.Scale, r.center.y); };
System.Func<string, Vector2, float, object[]> Tp = (kd, ar, gp) => new object[] { kd, ar, gp };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) { restore(); CityBlast.App.I.GoHome(0, true, true); W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); string kind = pr[0], nm = jobs[k];
  double dt = now() - t0;
  // settings
  if (kind == "lv") { curIdx = int.Parse(pr[1]) - 1; curFar = pr.Length > 2 && pr[2] == "far"; next(); return; }
  if (kind == "pad") { fPad.SetValue(null, float.Parse(pr[1], inv)); W("-- TntTapPad " + pr[1] + " pt"); next(); return; }
  if (kind == "r") { fR.SetValue(null, float.Parse(pr[1], inv)); W("-- TntTapR " + pr[1] + " pt"); next(); return; }
  if (kind == "size") {
    if (stage == 0) { var wh = pr[1].Split('x'); W("-- " + gvSet(int.Parse(wh[0]), int.Parse(wh[1]))); t0 = now(); stage = 1; return; }
    if (dt >= 1.0) next(); return; }
  int idx = kind == "l3" ? 2 : curIdx;
  var g = game();
  if (stage > 0 && now() - tJob > (kind == "grid" ? 900 : 150)) { check(nm + ": no timeout", false, "TIMEOUT stage " + stage + " trial " + ti + " tap " + tapI); next(); return; }
  // 0: a fresh try
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    var d = CityBlast.Save.D; d.level = Mathf.Max(d.level, idx); d.Intro("rotate").f = 1; d.Intro("t2l1").f = 1;
    if (kind == "l3") d.intro.RemoveAll(m => m.id == "t2dbl");
    CityBlast.Save.Write(); CityBlast.Game.FakePts.Clear();
    CityBlast.App.I.PlayLevel(idx, true, true); t0 = tJob = now(); stage = 1; return; }
  if (g == null || g.levelIdx != idx || g.sim == null) { if (dt > 30) { check(nm + ": the level comes up", false, "no level"); next(); } return; }
  var rig = fRig.GetValue(g);
  // 1: Plan; far: zoom out first (11)
  if (stage == 1) {
    if (g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I) || dt < 2.5) { if (dt > 40) { check(nm + ": Plan", false, "phase " + g.phase); next(); } return; }
    if (kind != "l3") mEnd.Invoke(g, null);
    if (curFar && kind != "l3") { fZoomT.SetValue(rig, fZMax.GetValue(rig)); afterZoom = 2; t0 = now(); stage = 11; return; }
    stage = 2; return; }
  if (stage == 11) {
    float zk = (float)fZoomK.GetValue(rig), zt = (float)fZoomT.GetValue(rig);
    if (Mathf.Abs(zk - zt) > 0.005f && dt < 4.0) return;
    stage = afterZoom; return; }
  // 2: the trials of this job
  if (stage == 2) {
    trials.Clear(); ti = 0; stock0 = stockOf(g);
    var li = CityBlast.App.I.levels[idx];
    W("== " + nm + " @ position " + (idx + 1) + " = L" + li.slot + " " + li.name + (curFar && kind != "l3" ? " (zoomed out, zoomT " + F2((float)fZoomT.GetValue(rig)) + ")" : "")
      + " | screen " + Screen.width + "x" + Screen.height + " | UI.Scale " + F2(CityBlast.UI.Scale) + " | TntTapPad " + F1((float)fPad.GetValue(null)) + " TntTapR " + F1((float)fR.GetValue(null)) + " pt | stock " + stock0);
    int s = 0;
    if (kind == "pic" || kind == "many") s = pr.Length > 2 ? int.Parse(pr[2]) : 0; else if (kind != "adj" && kind != "l3" && pr.Length > 1) s = int.Parse(pr[1]);
    var sp = kind == "adj" ? null : spots(g);
    int needS = s + (kind == "two" || kind == "blast" ? 2 : 1);
    if (sp != null && sp.Count < needS) { check(nm + ": spot " + s, false, sp.Count + " spots found"); next(); return; }
    if (kind == "grid") {
      for (int ri = 0; ri < 4; ri++) for (int c = 0; c < 8; c++) tally[ri, c] = 0;
      string rh = pr.Length > 2 ? pr[2] : "fs";
      foreach (char ch in rh) {
        float gp = ch == 'f' ? 0.12f : 1f;
        for (int ri = 0; ri < 4; ri++) for (int di = 0; di < (ri == 0 ? 1 : 8); di++) {
          float an = di * 45f * Mathf.Deg2Rad; var o = new Vector2(Mathf.Cos(an), Mathf.Sin(an)) * rads[ri];
          trials.Add(new object[] { (ri == 0 ? "0 pt" : rads[ri] + " pt " + dirN[di]) + (gp < 0.5f ? " fast" : " slow"),
            new List<object[]> { Tp("spot", sp[s], 0f), Tp("pic", o, gp), Tp("pic", o, gp) }, "stack", ri }); } } }
    else if (kind == "adj") {
      var ps = colPairs(g);
      if (ps.Count == 0) W("   no neighbouring columns taken by a tap on their middle here");
      foreach (var p in ps) foreach (float gp in new[] { 0.12f, 1f })
        trials.Add(new object[] { (string)p[2] + (gp < 0.5f ? " fast" : " slow"), new List<object[]> { Tp("spot", (Vector2)p[0], 0f), Tp("spot", (Vector2)p[1], gp) }, "apart", -1 }); }
    else if (kind == "two") {
      foreach (float gp in new[] { 0.12f, 1f })
        trials.Add(new object[] { "spots " + s + " and " + (s + 1) + ", " + F1(pt(Vector2.Distance(sp[s], sp[s + 1]))) + " pt apart" + (gp < 0.5f ? " fast" : " slow"),
          new List<object[]> { Tp("spot", sp[s], 0f), Tp("spot", sp[s + 1], gp) }, "apart", -1 }); }
    else if (kind == "pic") {
      string where = pr.Length > 1 ? pr[1] : "mid";
      float fx = where == "left" ? 0.12f : where == "right" || where == "tr" ? 0.88f : 0.5f, fy = where == "top" || where == "tr" ? 0.88f : where == "bot" ? 0.12f : 0.5f;
      trials.Add(new object[] { "a tap on the picture, " + where, new List<object[]> { Tp("spot", sp[s], 0f), Tp("frac", new Vector2(fx, fy), 0.5f) }, "stack", -1 }); }
    else if (kind == "out") trials.Add(new object[] { "a tap outside the reach", new List<object[]> { Tp("spot", sp[s], 0f), Tp("out", Vector2.zero, 0.5f) }, "asOld", -1 });
    else if (kind == "dbl" || kind == "tri") {
      var l = new List<object[]>(); for (int i = 0; i < (kind == "dbl" ? 2 : 3); i++) l.Add(Tp("spot", sp[s], 0f));
      trials.Add(new object[] { kind == "dbl" ? "a double tap" : "a triple tap", l, "stack", -1 }); }
    else if (kind == "many") {
      int mn = int.Parse(pr[1]); var l = new List<object[]> { Tp("spot", sp[s], 0f) }; for (int i = 0; i < mn; i++) l.Add(Tp("frac", new Vector2(0.5f, 0.5f), 0.35f));
      trials.Add(new object[] { mn + " taps on the picture", l, "stack", -1 }); }
    else if (kind == "blast") trials.Add(new object[] { "x3 + 1, then BLAST", new List<object[]> { Tp("spot", sp[s], 0f), Tp("spot", sp[s], 0f), Tp("spot", sp[s], 0f), Tp("spot", sp[s + 1], 0f) }, "blast", -1 });
    else if (kind == "l3") trials.Add(new object[] { "L3 with the old mark gone", new List<object[]> { Tp("spot", sp[0], 0f) }, "l3", -1 });
    else { check(nm + ": a known job", false, "unknown"); next(); return; }
    stage = 20; return; }
  // 20: a trial starts on a level with no TNT (far: the zoom put back if a tap reset the view)
  if (stage == 20) {
    if (ti >= trials.Count) {
      if (kind == "grid") {
        W("   table " + nm + ": offset | taps | new on TNT 1's stack | new fired | old stack | old BLAST | old BESIDE | old OTHER | old nothing");
        for (int ri = 0; ri < 4; ri++) W("   " + rads[ri] + " pt | " + tally[ri, 0] + " | " + tally[ri, 1] + " | " + tally[ri, 2] + " | " + tally[ri, 3] + " | " + tally[ri, 4] + " | " + tally[ri, 5] + " | " + tally[ri, 6] + " | " + tally[ri, 7]);
        int tn = 0, ts = 0, tb = 0; for (int ri = 0; ri < 4; ri++) { tn += tally[ri, 0]; ts += tally[ri, 1]; tb += tally[ri, 2]; }
        check(nm + " @ " + (curIdx + 1) + (curFar ? " far" : "") + " " + Screen.width + "x" + Screen.height + ": every tap on TNT 1's stack, nothing fired", tn > 0 && ts == tn && tb == 0, ts + "/" + tn + " on the stack, " + tb + " fired");
      }
      next(); return; }
    if (curFar && Mathf.Abs((float)fZoomT.GetValue(rig) - (float)fZMax.GetValue(rig)) > 0.001f) { fZoomT.SetValue(rig, fZMax.GetValue(rig)); afterZoom = 20; t0 = now(); stage = 11; return; }
    clearAll(g, stock0); tapI = 0; tnt1 = null; resS = olds = gaps = zones = picSz = ""; trialHeads.Clear(); tTrial = now(); stage = 21; return; }
  // 21: the next tap of the trial, when its gap is over
  if (stage == 21) {
    var taps = (List<object[]>)trials[ti][1];
    if (tapI >= taps.Count) { tTrial = now(); stage = 23; return; }
    var tp = taps[tapI];
    if (tapI > 0 && now() - prevT < (float)tp[2]) return;
    if (tapI > 0 && (string)tp[0] != "spot" && tnt1 == null) { check(nm + " " + (string)trials[ti][0], false, "TNT 1 was not put down | " + stacks(g)); ti++; stage = 20; return; }
    curPos = target(g, tp);
    pend = tapI > 0 ? oldGeo(g, curPos, tnt1) : null;
    if (tapI > 0 && tnt1 != null) { zones += (zones == "" ? "" : " ") + (inZone(tnt1, curPos) ? "in" : "OUT"); var rr = picRect(tnt1); picSz = F1(pt(rr.width)) + " x " + F1(pt(rr.height)) + " pt"; }
    liveB = liveOf(g).Count; firedB = firedN(g);
    tapAt(curPos); waitF = 0; stage = 22; return; }
  // 22: the tap is in (one more frame): what it did, and what the old rule made of it
  if (stage == 22) {
    if (CityBlast.Game.FakePts.Count > 0) return;
    if (waitF++ < 1) return;
    double tn = now(); var l = liveOf(g); string r;
    if (firedN(g) > firedB) r = "B";
    else if (l.Count > liveB) { var h = headOf(l[l.Count - 1]); if (tapI == 0) { tnt1 = h; r = "T1"; } else r = h == tnt1 ? "S" : trialHeads.Contains(h) ? "S?" : "N"; if (!trialHeads.Contains(h)) trialHeads.Add(h); }
    else r = "-";
    resS += (resS == "" ? "" : " ") + r;
    if (tapI > 0) {
      float gapN = (float)((List<object[]>)trials[ti][1])[tapI][2] + 2f / 60f;   // the old double tap as on a phone: the gap as set + 2 frames at 60 fps
      bool dblRaw = gapN < (g.levelIdx == 0 ? 0.4f : 0.3f) && Vector2.Distance(curPos, prevPos) < 24f * CityBlast.UI.Scale;
      string o = dblRaw && pend[1] == "1" ? "BLAST" : pend[0];
      olds += (olds == "" ? "" : " ") + o; gaps += (gaps == "" ? "" : " ") + F2((float)(tn - prevT));
      int ri = (int)trials[ti][3];
      if (ri >= 0) {
        tally[ri, 0]++; if (r == "S") tally[ri, 1]++; if (r == "B") tally[ri, 2]++;
        if (o == "stack") tally[ri, 3]++; else if (o == "BLAST") tally[ri, 4]++; else if (o == "BESIDE") tally[ri, 5]++; else if (o == "nothing") tally[ri, 7]++; else tally[ri, 6]++; } }
    prevT = tn; prevPos = curPos; tapI++; stage = 21; return; }
  // 23: the trial's verdict
  if (stage == 23) {
    var taps = (List<object[]>)trials[ti][1]; string ex = (string)trials[ti][2], lab = nm + " " + (string)trials[ti][0];
    var l = liveOf(g); var rs = resS.Split(' ');
    string got = "new " + resS + " | old " + (olds == "" ? "-" : olds) + " | gaps " + (gaps == "" ? "-" : gaps) + " s | reach " + (zones == "" ? "-" : zones) + (picSz != "" ? " | picture " + picSz : "") + " | " + stacks(g);
    bool noFire = firedN(g) == 0 && g.phase == CityBlast.Game.Phase.Plan;
    if (ex == "stack" || ex == "blast") {
      bool ok = rs.Length == taps.Count && rs[0] == "T1" && l.Count == taps.Count && stockOf(g) == stock0 - taps.Count && noFire;
      int onS = 0; for (int i = 1; i < rs.Length; i++) if (rs[i] == "S") onS++;
      if (ex == "stack") ok = ok && onS == taps.Count - 1;
      else ok = ok && onS == 2 && rs[3] == "N";
      check(lab + (ex == "stack" ? ": x" + taps.Count + " on TNT 1's stack, nothing fired" : ": x3 + 1 before BLAST"), ok, got);
      if (ex == "blast") { mBlast.Invoke(g, null); t0 = now(); stage = 24; return; }
      if (kind == "pic" || kind == "many" || kind == "dbl" || kind == "tri") ScreenCapture.CaptureScreenshot("/tmp/cbm/u360-" + k + ".png");
    }
    else if (ex == "apart") {
      bool ok = rs.Length == 2 && rs[0] == "T1" && rs[1] == "N" && trialHeads.Count == 2 && l.Count == 2 && noFire;
      check(lab + ": two TNT apart, nothing fired", ok, got);
    }
    else if (ex == "asOld") {
      string o = olds; string want = o == "stack" ? "S" : o == "nothing" ? "-" : "N";
      check(lab + ": as the old rule (" + o + ")", rs.Length == 2 && rs[1] == want && noFire, got);
    }
    else if (ex == "l3") {
      if (now() - tTrial < 2.0) return;
      var tu = fTutor.GetValue(g) as Component; string tx = tu != null ? texts(tu.transform) : "none";
      check(lab + ": no 'Double-tap' words after the first TNT", l.Count >= 1 && tx.IndexOf("Double", System.StringComparison.OrdinalIgnoreCase) < 0, "live " + l.Count + " | tutor " + tx);
    }
    ti++; stage = 20; return; }
  // 24: BLAST: all 4 fired (the x3 as one shot)
  if (stage == 24) {
    if (firedN(g) < 4 && dt < 5.0) return;
    check(nm + ": BLAST fires the 4 TNT (x3 and x1)", firedN(g) == 4, stacks(g));
    ti++; stage = 20; return; }
  } catch (System.Exception e) { W("ERR " + e); try { restore(); } catch (System.Exception) { } W("DONE"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
