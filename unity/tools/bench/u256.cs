// U-256 / U-257 L33 driver (body of MCP execute_code, Play mode). Jobs in /tmp/cbm/u256jobs.txt "<lv>:<mode>" space separated.
// H = tutor taps (screen tap at PlanHost(0), PlanHost(1) centres, as the hand points) + BLAST, later waves: tap the standing parts of
//     the building with most standing mass, 2 per wave, until out of TNT. A = all stock tapped on PlanHost(0)'s building in wave 1.
// S = plan faces in wave 1 (bench). F = stand 10 s. After a LOSE: read the card tip, press X if step 1, Hold to See -> ring check.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var mBlast = tG.GetMethod("Blast", BF); var fWave = tG.GetField("wave", BF); var mPlace = tG.GetMethod("Place", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var mAim = tG.GetMethod("Aim", BF); var fStock = tG.GetField("stock", BF); var fRing = tG.GetField("seeRing", BF); var mRet = tG.GetMethod("RetBid", BF);
var fRad = typeof(CityBlast.Tutor).GetField("radius", BF);
string outp = "/tmp/cbm/u256out.txt"; string jf = "/tmp/cbm/u256jobs.txt";
var jobs = new List<string>(System.IO.File.ReadAllText(jf).Split(new[]{' ','\n'}, System.StringSplitOptions.RemoveEmptyEntries));
System.IO.File.WriteAllText(outp, "");
string save0 = PlayerPrefs.GetString("blastRush.save.v2", "");
int k = 0, stage = 0, lastW = 0; double t0 = 0; string log = ""; var rnd = new System.Random(11);
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game, CityBlast.Member, string> bidOf = (g, b) => (string)mRet.Invoke(g, new object[]{ b });
System.Func<CityBlast.Game, string> bld = (g) => {
  var tot = new SortedDictionary<string,float>(); var up = new Dictionary<string,float>();
  foreach (var b in g.sim.blocks) { if (b.anchor || b.prop || b.keep) continue; string q = bidOf(g, b); if (q.Length == 0) q = "?";
    float v; tot.TryGetValue(q, out v); tot[q] = v + b.mass; if (!b.dead && g.sim.Standing(b) && !(b.spawn.y - b.P.y > g.sim.L.standDrop && b.P.y < g.sim.L.groundY)) { up.TryGetValue(q, out v); up[q] = v + b.mass; } }
  string s = ""; foreach (var kv in tot) { float v; up.TryGetValue(kv.Key, out v); s += " " + kv.Key + ":up" + (100f*v/kv.Value).ToString("0") + "%"; } return s; };
System.Func<CityBlast.Game, Vector2, bool> tap = (g, sp) => {
  var a = new object[]{ sp, null, null, null, null }; mAim.Invoke(g, a); var m = a[1] as CityBlast.Member;
  if (m == null) return false; return (bool)mPlace.Invoke(g, new object[]{ m, (Vector3)a[2], (Vector3)a[3] }); };
System.Func<CityBlast.Game, string, List<CityBlast.Member>> standing = (g, bid) => {
  var l = new List<CityBlast.Member>(); foreach (var b in g.sim.blocks) { if (b.anchor || b.keep || b.prop || b.dead || b.rb == null) continue;
    if (bid != null && bidOf(g, b) != bid) continue; if (!g.sim.Standing(b)) continue; l.Add(b); } return l; };
float ringR = -1; bool ringOn = false, ringGone = false; string tipTxt = "";
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) { PlayerPrefs.SetString("blastRush.save.v2", save0); PlayerPrefs.Save(); CityBlast.App.I.GoHome(0, true); System.IO.File.AppendAllText(outp, "DONE\n"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); int lv = int.Parse(pr[0]); string mode = pr[1];
  if (stage == 0) { CityBlast.App.I.PlayLevel(lv-1, true, true); t0 = now(); stage = 1; lastW = 0; log = ""; ringR = -1; ringOn = false; ringGone = false; tipTxt = ""; return; }
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
  if (g == null || g.levelIdx != lv-1 || g.L == null) { if (now()-t0 > 60) { System.IO.File.AppendAllText(outp, jobs[k]+" NOLOAD\n"); k++; stage = 0; } return; }
  int w = (int)fWave.GetValue(g);
  if (stage == 1) {
    if (g.phase == CityBlast.Game.Phase.Plan && w > lastW && now()-t0 > 2.5) {
      if (w == 1) log += " cam" + Camera.main.pixelWidth + "x" + Camera.main.pixelHeight + " tnt" + (int)fStock.GetValue(g) + " name=" + g.L.name;
      if (mode == "F") { if (g.sim.gameT < 10 && now()-t0 < 60) return; System.IO.File.AppendAllText(outp, jobs[k]+log+" -> stand bonds "+g.sim.alivBonds+" score "+(g.sim.Score()*100).ToString("0.00")+bld(g)+"\n"); k++; stage = 0; return; }
      if (w > 1) log += " | W"+(w-1)+"="+(g.sim.Score()*100).ToString("0.0")+bld(g);
      int placed = 0;
      if (mode == "S") {
        if (w > 1) { stage = 2; return; }
        if (mEnd != null) mEnd.Invoke(g, null);
        foreach (var kv in g.L.plan) { var m = g.sim.blocks[kv.Key]; var n = kv.Value - m.P; n.y = 0; if ((bool)mPlace.Invoke(g, new object[]{ m, kv.Value, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward })) placed++; }
      } else if (w == 1) {
        var h0 = g.sim.blocks[g.L.plan[0].Key]; var h1 = g.sim.blocks[g.L.plan[1].Key];
        if (mode == "H") { if (tap(g, Camera.main.WorldToScreenPoint(h0.P))) placed++; if (tap(g, Camera.main.WorldToScreenPoint(h1.P))) placed++; }
        else { // A: every TNT on h0's building, h0 first then its nearest standing parts
          string bid = bidOf(g, h0); var l = standing(g, bid); l.Sort((p, q) => Vector3.Distance(p.P, h0.P).CompareTo(Vector3.Distance(q.P, h0.P)));
          int st = (int)fStock.GetValue(g); for (int i = 0; i < l.Count && placed < st; i++) if (tap(g, Camera.main.WorldToScreenPoint(l[i].P))) placed++; }
        if (mEnd != null) mEnd.Invoke(g, null);
      } else { // later waves: 2 taps on the most-standing building, low parts first (a player hits what still stands)
        string best = null; float bm = 0; var mm = new Dictionary<string,float>();
        foreach (var b in standing(g, null)) { string q = bidOf(g, b); if (q.Length == 0) continue; float v; mm.TryGetValue(q, out v); mm[q] = v + b.mass; if (mm[q] > bm) { bm = mm[q]; best = q; } }
        if (best != null) { var l = standing(g, best); l.Sort((p, q) => p.P.y.CompareTo(q.P.y));
          for (int i = 0; i < l.Count && placed < 2; i++) { int j = rnd.Next(Mathf.Min(6, l.Count)); if (tap(g, Camera.main.WorldToScreenPoint(l[j].P))) placed++; } }
      }
      log += " p"+placed; if (placed == 0) { stage = 2; return; }
      mBlast.Invoke(g, null); lastW = w; t0 = now(); return;
    }
    if (g.phase == CityBlast.Game.Phase.Done) { stage = 2; t0 = now(); } else if (now()-t0 > 120) { log += " TIMEOUT"; stage = 2; t0 = now(); }
    return; }
  float s = g.sim.Score(), c = g.sim.Collateral(); bool win = s >= g.L.target && c <= g.L.keepMax;
  if (stage == 2) { if (win || mode == "S" && lv == 33) { System.IO.File.AppendAllText(outp, jobs[k]+(win?" WIN ":" LOSE ")+(s*100).ToString("0.0")+" w"+w+bld(g)+" ||"+log+"\n"); stage = 9; t0 = now(); return; }
    if (now()-t0 < 1.5) return;
    var x = GameObject.Find("loseClose"); if (x != null && x.activeInHierarchy) { x.GetComponent<UnityEngine.UI.Button>().onClick.Invoke(); log += " X"; }
    stage = 3; t0 = now(); return; }
  if (stage == 3) { if (now()-t0 < 0.8) return;
    var tb = GameObject.Find("tipBox"); if (tb != null) foreach (var tx in tb.GetComponentsInChildren<UnityEngine.UI.Text>()) tipTxt += tx.text;
    ScreenCapture.CaptureScreenshot("/tmp/cbm/u256-" + lv + mode + k + "-card.png");
    var hs = Object.FindFirstObjectByType<CityBlast.HoldToSee>(); if (hs != null) hs.OnPointerDown(null);
    stage = 4; t0 = now(); return; }
  if (stage == 4) { var r = fRing.GetValue(g) as CityBlast.Tutor;
    if (now()-t0 > 0.6 && ringR < 0) { if (r != null) { ringOn = true; ringR = (float)fRad.GetValue(r); } else ringR = 0; ScreenCapture.CaptureScreenshot("/tmp/cbm/u256-" + lv + mode + k + "-see.png"); }
    if (now()-t0 > 2.0) { ringGone = r == null; var hs = Object.FindFirstObjectByType<CityBlast.HoldToSee>(); if (hs != null) hs.OnPointerUp(null);
      System.IO.File.AppendAllText(outp, jobs[k]+" LOSE "+(s*100).ToString("0.0")+" w"+w+bld(g)+" tip=\""+tipTxt+"\" ring="+ringOn+" r"+ringR.ToString("0")+" gone1.5s="+ringGone+" ||"+log+"\n"); stage = 9; t0 = now(); }
    return; }
  if (stage == 9 && now()-t0 > 0.7) { k++; stage = 0; }
  } catch (System.Exception e) { System.IO.File.AppendAllText(outp, "ERR "+e+"\n"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count;
