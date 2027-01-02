// U-360 (Khai 02/01/2027, Lead 13:50: "bỏ chạm đúp để nổ", "chồng TNT x2 x3 bị lệch"): the BODY of an MCP execute_code call
// (Play mode, App started, Home on screen). Not in Assets. C# 6. Fingers go through Game.FakePts (one list per frame, id 9201),
// so every tap takes the real path (HandleInput -> Finger -> Tap). Level: position 13 (L13), a fresh try per job, "rotate"
// marked done (no swipe reminder). <s> = which spot: the s-th standing part nearest the middle of the screen whose own face a
// tap on its centre takes (Aim). Jobs (/tmp/cbm/u360-jobs.txt overrides, separated by spaces or lines):
//   pic:<where>[:<s>]  one tap on spot s (TNT 1), 0.5 s, then one tap on TNT 1's PICTURE at where = mid / top / bot / left /
//                      right / tr = 50/50, 50/88, 50/12, 12/50, 88/50, 88/88 % across / up its rect on screen. Want: TNT 2 on
//                      TNT 1's stack (same block), 2 live, stock -2, nothing fired, Plan. Also printed: what the old rule made
//                      of that tap (U-203: the same block and the finger's point within 0.6 m of a TNT): "old: stack",
//                      "old: BESIDE (d m)", "old: OTHER part #", "old: nothing".
//   out[:<s>]          TNT 1, then a tap Game.TntTapPad + 8 pt right of TNT 1's picture: want it placed as before (Aim; on
//                      TNT 1's stack only when the old rule stacks it: the same block, within 0.6 m).
//   dbl[:<s>]          a double tap on spot s (down, up, down, up in 4 frames): want x2 on one block, nothing fired, Plan.
//   tri[:<s>]          a triple tap (6 frames): want x3, nothing fired, Plan.
//   many:<n>[:<s>]     TNT 1, then n taps on the middle of its picture, 0.35 s apart: want x(n+1), one picture drawn.
//   blast[:<s>]        a triple tap on spot s, one tap on spot s+1, BLAST: want x3 + 1 before, all 4 fired after.
//   l3                 position 3 with the "t2dbl" mark removed: 1 TNT, 2 s: want no "Double-tap the TNT!" hint (U-286's
//                      lesson went with the double tap).
// The real save (PlayerPrefs string + Save.D) and Game.FakePts are put back at the end. Writes /tmp/cbm/u360.txt: "ok"/"FAIL"
// lines, "OK n" or "FAIL bad/all", "DONE" last. Shots /tmp/cbm/u360-<job #>.png after the last tap of pic / many / tri / dbl.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fCharges = tG.GetField("charges", BF); var fStock = tG.GetField("stock", BF); var fTutor = tG.GetField("tutor", BF);
var mAim = tG.GetMethod("Aim", BF); var mBlast = tG.GetMethod("Blast", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var tC = tG.GetNestedType("Charge", BF);
var fcHost = tC != null ? tC.GetField("host") : null; var fcStack = tC != null ? tC.GetField("stack") : null; var fcFired = tC != null ? tC.GetField("fired") : null;
var fcWorld = tC != null ? tC.GetField("world") : null; var fcArt = tC != null ? tC.GetField("art") : null;
var fPad = tG.GetField("TntTapPad", BF | System.Reflection.BindingFlags.Static);
foreach (var o in new object[] { fGame, fBusy, fCharges, fStock, fTutor, mAim, mBlast, mEnd, tC, fcHost, fcStack, fcFired, fcWorld, fcArt, fPad })
  if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
string outp = "/tmp/cbm/u360.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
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
// the stacks of the live TNT: "#host xN" per first TNT, placing order; and how many pictures are drawn
System.Func<CityBlast.Game, string> stacks = gm => {
  var l = liveOf(gm); var s = ""; var heads = new List<object>();
  foreach (var o in l) { var h = headOf(o); if (!heads.Contains(h)) heads.Add(h); }
  int pics = 0; foreach (var o in l) { var a = fcArt.GetValue(o) as Transform; if (a != null && a.gameObject.activeInHierarchy) pics++; }
  foreach (var h in heads) { int n = l.FindAll(o => headOf(o) == h).Count; var hm = hostOf(h); s += (s == "" ? "" : ", ") + "#" + (hm != null ? hm.i : -1) + " x" + n; }
  return (s == "" ? "none" : s) + " | " + pics + " picture(s) | stock " + stockOf(gm) + " | fired " + firedN(gm) + " | phase " + gm.phase; };
// a TNT picture's rect on screen (Game.TntUnder's way: the quad's corners)
System.Func<object, Rect> picRect = o => {
  var a = fcArt.GetValue(o) as Transform; var cm = Camera.main;
  Vector3 p = cm.WorldToScreenPoint(a.TransformPoint(-0.5f, -0.5f, 0f)), q = cm.WorldToScreenPoint(a.TransformPoint(0.5f, 0.5f, 0f));
  return Rect.MinMaxRect(Mathf.Min(p.x, q.x), Mathf.Min(p.y, q.y), Mathf.Max(p.x, q.x), Mathf.Max(p.y, q.y)); };
// the part a tap at sc takes (Game.Aim) and its point: null = none
System.Func<CityBlast.Game, Vector2, object[]> aim = (gm, sc) => { var a = new object[] { sc, null, Vector3.zero, Vector3.up, false }; mAim.Invoke(gm, a); return a; };
// spots: standing parts near the middle of the screen whose own face a tap on their centre takes
System.Func<CityBlast.Game, List<Vector2>> spots = gm => {
  var cm = Camera.main; var c0 = new Vector2(cm.pixelWidth * 0.5f, cm.pixelHeight * 0.5f); var cand = new List<Vector2>(); var res = new List<Vector2>();
  foreach (var b in gm.sim.blocks) {
    if (b.anchor || b.keep || b.prop || b.dead || b.rb == null || !gm.sim.Standing(b)) continue;
    var sp = cm.WorldToScreenPoint(b.P); if (sp.z <= 0) continue;
    if (sp.x < cm.pixelWidth * 0.2f || sp.x > cm.pixelWidth * 0.8f || sp.y < cm.pixelHeight * 0.3f || sp.y > cm.pixelHeight * 0.75f) continue;
    var a = aim(gm, new Vector2(sp.x, sp.y)); if (a[1] != b) continue;
    cand.Add(new Vector2(sp.x, sp.y)); }
  cand.Sort((x, y) => Vector2.Distance(x, c0).CompareTo(Vector2.Distance(y, c0)));
  // spots at least 90 pt apart, so one's TNT picture never covers the next one
  foreach (var c in cand) { bool far = true; foreach (var r in res) if (Vector2.Distance(r, c) < 90f * CityBlast.UI.Scale) far = false; if (far) res.Add(c); }
  return res; };
System.Action<Vector2, int> tapAt = (pos, times) => {   // times taps, each = a down frame then an up frame
  for (int i = 0; i < times; i++) {
    CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9201, pos = pos, began = true, ended = false } });
    CityBlast.Game.FakePts.Enqueue(new List<CityBlast.Pt> { new CityBlast.Pt { id = 9201, pos = pos, began = false, ended = true } }); } };
System.Func<Transform, string> texts = t => { if (t == null) return "-"; var s = ""; foreach (var tx in t.GetComponentsInChildren<UnityEngine.UI.Text>(false)) s += (s == "" ? "" : " / ") + tx.text; return s; };
System.Action restore = () => { CityBlast.Game.FakePts.Clear(); PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };

string jf = "/tmp/cbm/u360-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[] { ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries))
  : new List<string> { "pic:mid", "pic:top", "pic:bot", "pic:left", "pic:right", "pic:tr", "pic:top:1", "pic:tr:1", "pic:top:2", "pic:bot:2",
      "out", "out:1", "dbl", "dbl:1", "tri", "tri:1", "many:3", "blast", "l3" };
int k = 0, stage = 0, sub = 0; double t0 = 0, tJob = 0; string line = "";
int stock0 = 0, live0 = 0; object tnt1 = null; Vector2 spot = Vector2.zero, spot2 = Vector2.zero; string oldRule = "";
System.Action next = () => { if (line != "") W(line); line = ""; k++; stage = 0; sub = 0; CityBlast.Game.FakePts.Clear(); };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) { restore(); CityBlast.App.I.GoHome(0, true, true); W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); string kind = pr[0], nm = jobs[k];
  string where = kind == "pic" && pr.Length > 1 ? pr[1] : "mid";
  int sIdx = kind == "pic" || kind == "many" ? (pr.Length > 2 ? int.Parse(pr[2]) : 0) : (pr.Length > 1 && kind != "l3" ? int.Parse(pr[1]) : 0);
  int manyN = kind == "many" ? int.Parse(pr[1]) : 0;
  int idx = kind == "l3" ? 2 : 12;
  double dt = now() - t0;
  var g = game();
  if (stage > 0 && now() - tJob > 90) { check(nm + ": no timeout", false, "TIMEOUT stage " + stage + " sub " + sub); next(); return; }
  // 0: a fresh try
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    var d = CityBlast.Save.D; d.level = Mathf.Max(d.level, idx); d.Intro("rotate").f = 1;
    if (kind == "l3") d.intro.RemoveAll(m => m.id == "t2dbl");
    CityBlast.Save.Write(); CityBlast.Game.FakePts.Clear();
    if (k == 0) { var li = CityBlast.App.I.levels[12]; W("level 13 = L" + li.slot + " " + li.name + " | UI.Scale " + F2(CityBlast.UI.Scale) + " | screen " + Screen.width + "x" + Screen.height + " | TntTapPad " + F1((float)fPad.GetValue(null)) + " pt"); }
    line = "== " + nm;
    CityBlast.App.I.PlayLevel(idx, true, true); t0 = tJob = now(); stage = 1; return; }
  if (g == null || g.levelIdx != idx || g.sim == null) { if (dt > 30) { check(nm + ": the level comes up", false, "no level"); next(); } return; }
  // 1: Plan, the spot, the first tap(s)
  if (stage == 1) {
    if (g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I) || dt < 2.5) { if (dt > 40) { check(nm + ": Plan", false, "phase " + g.phase); next(); } return; }
    if (kind != "l3") mEnd.Invoke(g, null);
    var sp = spots(g);
    if (sp.Count <= sIdx + (kind == "blast" ? 1 : 0)) { check(nm + ": spot " + sIdx, false, sp.Count + " spots found"); next(); return; }
    spot = sp[sIdx]; if (kind == "blast") spot2 = sp[sIdx + 1];
    stock0 = stockOf(g); live0 = liveOf(g).Count;
    W(line); line = "";
    tapAt(spot, kind == "dbl" ? 2 : kind == "tri" || kind == "blast" ? 3 : 1);
    t0 = now(); stage = 2; return; }
  // 2: the first tap(s) in (+0.5 s: the pop-in over); then the tap on the picture / beside it / the 2nd spot
  if (stage == 2) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.5) return;
    var l = liveOf(g);
    if (kind == "dbl" || kind == "tri")
    {
      int want = kind == "dbl" ? 2 : 3; var h = l.Count > 0 ? headOf(l[0]) : null;
      bool one = l.Count == want && l.TrueForAll(o => headOf(o) == h);
      check(nm + ": " + (kind == "dbl" ? "a double tap = x2" : "a triple tap = x3") + " on one block, nothing fired, Plan", one && firedN(g) == 0 && g.phase == CityBlast.Game.Phase.Plan && stockOf(g) == stock0 - want, stacks(g));
      ScreenCapture.CaptureScreenshot("/tmp/cbm/u360-" + k + ".png");
      t0 = now(); stage = 9; return;
    }
    if (kind == "l3")
    {
      if (dt < 2.0) return;
      var tu = fTutor.GetValue(g) as Component;
      string tx = tu != null ? texts(tu.transform) : "none";
      check(nm + ": no 'Double-tap the TNT!' on L3 after the first TNT", l.Count >= 1 && tx.IndexOf("Double", System.StringComparison.OrdinalIgnoreCase) < 0, "live " + l.Count + " | tutor " + tx);
      next(); return;
    }
    if (l.Count != live0 + (kind == "blast" ? 3 : 1)) { check(nm + ": the first tap(s) put TNT down", false, stacks(g)); next(); return; }
    tnt1 = headOf(l[l.Count - 1]);
    var r = picRect(tnt1); float pad = (float)fPad.GetValue(null) * CityBlast.UI.Scale;
    Vector2 tp;
    if (kind == "blast") tp = spot2;
    else if (kind == "out") tp = new Vector2(r.xMax + pad + 8f * CityBlast.UI.Scale, r.center.y);
    else
    {
      float fx = where == "left" ? 0.12f : where == "right" || where == "tr" ? 0.88f : 0.5f, fy = where == "top" || where == "tr" ? 0.88f : where == "bot" ? 0.12f : 0.5f;
      tp = new Vector2(Mathf.Lerp(r.xMin, r.xMax, fx), Mathf.Lerp(r.yMin, r.yMax, fy));
    }
    // what the old rule made of this tap: the part Aim takes and its point against TNT 1
    var a = aim(g, tp); var am = a[1] as CityBlast.Member; var ap = (Vector3)a[2]; var h1 = hostOf(tnt1); float dd = Vector3.Distance((Vector3)fcWorld.GetValue(tnt1), ap);
    oldRule = am == null ? "old: nothing" : am != h1 ? "old: OTHER part #" + am.i : dd < 0.6f ? "old: stack (" + F2(dd) + " m)" : "old: BESIDE (" + F2(dd) + " m)";
    line = "   TNT 1 on #" + (h1 != null ? h1.i : -1) + ", picture " + F1(r.width) + " x " + F1(r.height) + " px at (" + F1(r.center.x) + ", " + F1(r.center.y) + "), tap " + where + " (" + F1(tp.x) + ", " + F1(tp.y) + ") | " + oldRule;
    W(line); line = "";
    sub = kind == "many" ? manyN : 1;
    tapAt(tp, 1); sub--;
    t0 = now(); stage = 3; return; }
  // 3: the tap in (+0.35 s); many: the next one
  if (stage == 3) {
    if (CityBlast.Game.FakePts.Count > 0 || dt < 0.35) return;
    if (kind == "many" && sub > 0) { var r = picRect(tnt1); tapAt(r.center, 1); sub--; t0 = now(); return; }
    var l = liveOf(g);
    if (kind == "pic" || kind == "many")
    {
      int want = kind == "many" ? manyN + 1 : 2;
      bool on = l.FindAll(o => headOf(o) == tnt1).Count == want && l.Count == live0 + want;
      check(nm + ": x" + want + " on TNT 1's stack (same block), nothing fired, Plan", on && firedN(g) == 0 && g.phase == CityBlast.Game.Phase.Plan && stockOf(g) == stock0 - want, stacks(g));
      ScreenCapture.CaptureScreenshot("/tmp/cbm/u360-" + k + ".png");
    }
    else if (kind == "out")
    {   // beside the picture the tap is Aim's, as before: it stacks only where the old rule did (the same block, within 0.6 m)
      int want = oldRule.StartsWith("old: stack") ? 2 : 1;
      check(nm + ": a tap beside the picture is placed as before (" + (want == 2 ? "within 0.6 m: stacks" : "not on TNT 1's stack") + ")", l.FindAll(o => headOf(o) == tnt1).Count == want, stacks(g) + " | " + oldRule);
    }
    else if (kind == "blast")
    {
      check(nm + ": x3 + 1 before BLAST", l.Count == live0 + 4 && l.FindAll(o => headOf(o) == tnt1).Count == 3, stacks(g));
      mBlast.Invoke(g, null); t0 = now(); stage = 4; return;
    }
    t0 = now(); stage = 9; return; }
  // 4: BLAST: the volley done (all 4 fired, the x3 as one shot)
  if (stage == 4) {
    if (firedN(g) < 4 && dt < 5.0) return;
    check(nm + ": BLAST fires the 4 TNT (x3 and x1)", firedN(g) == 4, stacks(g));
    next(); return; }
  if (stage == 9) { if (dt < 0.3) return; next(); return; }
  } catch (System.Exception e) { W("ERR " + e); try { restore(); } catch (System.Exception) { } W("DONE"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
