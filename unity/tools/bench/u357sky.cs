// U-357(3) (tester vòng 2 bản 110, 1/1: "L30: Strike rơi vào trụ bê tông còn sót, không phá gì (82 % -> 82 %) mà vẫn trừ 1. Ở L45
// Strike trúng chỗ bấm, phá bình thường"): the BODY of an MCP execute_code call (Play mode, App started, Home on screen). Not in
// Assets. C# 6. Finds where a Sky Strike lands against where the finger tapped, and what it breaks. Game.Sky (U-224) drops the
// strike on the tapped part's CENTRE (m.P x/z), takes as the roof the highest live part whose centre is within 2 m of that
// centre (any building), and cuts down from there; Sim.CapsuleHit blunts the whole hit to 0.45 when the first part it meets
// is steel (kills 0 so far), and skips concrete cores (IsRC) outside rc. U-357(3) fix, off by default (Game.SkyTop, used by
// Game.Sky and by this bench): Game.SkyAtTap = a base tap drops at the tap, a tap more than SkyAwayMax from the part's centre
// drops at the tap kept in the part's box; Game.SkyRoofOwn = the roof from the tapped part's own building first. Jobs (default
// list; /tmp/cbm/u357sky-jobs.txt overrides, separated by spaces or lines), <pos> = level position (1-based), <k> = how many of
// the level's plan TNT (L.plan, from the first) go off in wave 1 before the look (0 = a fresh level):
//   knob:<old|tap|own|both>[:<m>] sets SkyAtTap / SkyRoofOwn (old = both off, as the game is now) [and SkyAwayMax] for the
//                             jobs after it; the end of the run puts all three back
//   scan:<pos>:<k>            the look only: every live part's centre on screen and a 7 x 11 grid of screen points
//                             (viewport x 0.08-0.92, y 0.14-0.86), each resolved as Tap resolves it for an armed Strike (Aim,
//                             then PickAt when Aim found nothing but something was touched); for each distinct part the strike
//                             plan as Game.Sky works it out (x/z and roof from Game.SkyTop; the hard-column numbers copied: keep
//                             in step with Sky): the tap's world point, the strike's x/z, how far apart (AWAY > 2.5 m), the roof
//                             part and its building (OTHER = not the tapped part's building), STEEL (the tapped or the roof part
//                             is steel), hardest hp, dmg, depth, rc. A count line (AWAY, OTHER, BASE, STEEL), then lines "sky"
//                             one per distinct (tapped part, roof part), the AWAY / OTHER / BASE / STEEL ones first.
//   fire:<pos>:<k>:<which>    the look, then ONE Strike (Chip "sky", Game.Tap at the point) at which = worst (the look's
//                             worst AWAY / OTHER / STEEL point), same (the screen point of the last fire:<pos>:<k>:worst of this
//                             run: the same tap under other knobs), tall (the centre of the live part with the highest top), or
//                             <vx>,<vy> (a viewport point; the fire line prints each tap's viewport point and the knobs): pct
//                             before, 2 s and 6 s after; Game.lastSky* (kills, dmg, depth, rc); the Strike stock before /
//                             after; every live part within R + its size of the strike's axis: hp
//                             before -> after (dead = x), so "broke nothing" reads as no damage, damage under the hp, or the
//                             damage on parts that do not count. Shots before the tap and 6 s after.
// Lives off for the run; Strike unlocked (bseen) with 3 in stock. The real save (PlayerPrefs string + Save.D), LivesConfig.On and
// the three Sky knobs are put back at the end (also on an error). Writes /tmp/cbm/u357sky.txt ("==" line per job, "DONE" last); shots
// /tmp/cbm/u357sky-<job #>-<before|after>.png.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fPct = tG.GetField("pct", BF); var fStock = tG.GetField("stock", BF); var fSwinging = tG.GetField("swinging", BF); var fArmed = tG.GetField("armed", BF);
var mTap = tG.GetMethod("Tap", BF); var mEnd = tG.GetMethod("EndTutor", BF); var mAim = tG.GetMethod("Aim", BF); var mPick = tG.GetMethod("PickAt", BF);
var mPlace = tG.GetMethod("Place", BF); var mBlast = tG.GetMethod("Blast", BF); var mChip = tG.GetMethod("Chip", BF, null, new[] { typeof(string) }, null);
foreach (var o in new object[] { fGame, fBusy, fPct, fStock, fSwinging, fArmed, mTap, mEnd, mAim, mPick, mPlace, mBlast, mChip })
  if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
string outp = "/tmp/cbm/u357sky.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
bool livesOn0 = CityBlast.LivesConfig.On; CityBlast.LivesConfig.On = false;
bool atTap0 = CityBlast.Game.SkyAtTap, roofOwn0 = CityBlast.Game.SkyRoofOwn; float awayMax0 = CityBlast.Game.SkyAwayMax;
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
System.Action restore = () => { CityBlast.LivesConfig.On = livesOn0; CityBlast.Game.SkyAtTap = atTap0; CityBlast.Game.SkyRoofOwn = roofOwn0; CityBlast.Game.SkyAwayMax = awayMax0;
  PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<float, string> F1 = v => v.ToString("0.0", inv);
System.Func<Vector3, string> V3 = v => "(" + F1(v.x) + ", " + F1(v.y) + ", " + F1(v.z) + ")";
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<CityBlast.Member, string> nameOf = m => m == null ? "nothing" : "#" + m.i + " " + (m.d != null ? m.d.bid + "/" + m.d.key : "?") + " " + Mathf.RoundToInt(m.d != null ? m.d.hp : m.hp) + "hp" + (m.anchor ? " BASE" : "") + (m.dead ? " dead" : "") + (m.keep ? " keep" : "");
System.Func<CityBlast.Member, string> bidOf = m => m != null && m.d != null && m.d.bid != null ? m.d.bid : "";
// Tap's pick for an armed Strike: Aim; nothing found but something touched -> PickAt (the base too)
System.Func<CityBlast.Game, Vector2, object[]> pickFor = (gm, sc) => {
  var a = new object[] { sc, null, Vector3.zero, Vector3.up, false }; mAim.Invoke(gm, a);
  var pm = a[1] as CityBlast.Member; var pp = (Vector3)a[2]; bool touched = (bool)a[4];
  if (pm == null && touched) { var b = new object[] { sc, null, Vector3.zero, Vector3.up }; mPick.Invoke(gm, b); pm = b[1] as CityBlast.Member; pp = (Vector3)b[2]; }
  return new object[] { pm, pp }; };
// Game.Sky's plan for tapped part m at world point tap: top, roof part, hardest, dmg, depth, rc, R. Where it drops and the roof
// come from Game.SkyTop itself (U-357(3) knobs SkyAtTap / SkyRoofOwn as they are set now); the hard-column numbers below are
// copied from Game.Sky (keep in step with it).
System.Func<CityBlast.Game, CityBlast.Member, Vector3, object[]> skyPlan = (gm, m, tap) => {
  var sm = gm.sim; float s = Mathf.Clamp(gm.L.tnt / 8f, 0.4f, 1f);
  CityBlast.Member roofB; var top = CityBlast.Game.SkyTop(sm, m, tap, out roofB); float roof = top.y;
  float depth = 7.5f * s, rc = 1.4f, R = 3.2f, dmg = 780f;
  float hard = sm.HardestNear(top, top - Vector3.up * depth, rc);
  if (hard > dmg)
  {
    string bid = m.d != null ? m.d.bid : null; float baseY = roof, floorHalf = 0f;
    foreach (var b in sm.blocks)
      if (!b.dead && !b.anchor && !b.keep && !b.prop && b.d != null && !string.IsNullOrEmpty(bid) && b.d.bid == bid)
      {
        baseY = Mathf.Min(baseY, b.P.y - b.half.y);
        if (b.P.y + b.half.y > roof - 1.5f) floorHalf = Mathf.Max(floorHalf, Mathf.Max(Mathf.Abs(b.P.x - top.x) + b.half.x, Mathf.Abs(b.P.z - top.z) + b.half.z));
      }
    if (baseY >= roof) baseY = Mathf.Min(roof, m.P.y - m.half.y);
    depth = Mathf.Max(depth, CityBlast.Game.SkyDepthK * (roof - baseY));
    rc = Mathf.Clamp(Mathf.Max(CityBlast.Game.SkyRcK * Mathf.Max(roofB.half.x, roofB.half.z), CityBlast.Game.SkyFloorK * floorHalf), 1.4f, CityBlast.Game.SkyRcMax); R = rc + 1.8f;
    dmg = CityBlast.Game.SkyDmgK * Mathf.Max(hard, sm.HardestNear(top, top - Vector3.up * depth, rc));
  }
  return new object[] { top, roofB, hard, dmg, depth, rc, R }; };
// live parts near the strike's axis (centre within R + the part's largest half of the segment top -> top - depth)
System.Func<CityBlast.Game, Vector3, float, float, List<CityBlast.Member>> nearAxis = (gm, tp, dp, rr) => {
  var l = new List<CityBlast.Member>(); var bot = tp - Vector3.up * dp;
  foreach (var b in gm.sim.blocks)
  {
    if (b.dead || b.anchor || b.keep || b.rb == null) continue;
    var p = b.P; float y = Mathf.Clamp(p.y, bot.y, tp.y); var c = new Vector3(tp.x, y, tp.z);
    float ext = Mathf.Max(b.half.x, Mathf.Max(b.half.y, b.half.z));
    if (Vector3.Distance(p, c) <= rr + ext) l.Add(b);
  }
  return l; };

string jf = "/tmp/cbm/u357sky-jobs.txt";
var jobs = System.IO.File.Exists(jf) ? new List<string>(System.IO.File.ReadAllText(jf).Split(new[] { ' ', '\n' }, System.StringSplitOptions.RemoveEmptyEntries))
  // L30's plan (14 TNT): 2 + 2 on T1's legs #4 / #3 (T1 tips), 2 + 2 on #135 / #137, 3 + 3 on T2's legs #32 / #31.
  // As the game is now (old), then the fix (both) on the same looks and the same worst taps; the run ends with the knobs put back.
  : new List<string> { "knob:old", "scan:30:0", "scan:30:4", "fire:30:8:worst", "fire:30:8:tall", "fire:30:14:worst", "fire:30:14:tall", "scan:45:0", "fire:45:0:tall",
      "knob:both", "scan:30:0", "scan:30:4", "fire:30:8:same", "fire:30:8:worst", "fire:30:14:same", "fire:30:14:tall", "scan:45:0", "fire:45:0:tall" };
int k = 0, stage = 0, lv = 0, kPlan = 0; double t0 = now(), tJob = now(); string line = "", kind = "", which = "";
Vector2 fireP = Vector2.zero; bool fireOk = false; float pct0 = 0f, pct2 = 0f; int sky0 = 0;
var hp0 = new Dictionary<CityBlast.Member, float>(); object[] firePlan = null; CityBlast.Member fireM = null; Vector3 fireTap = Vector3.zero;
var lastWorst = new Dictionary<string, Vector2>();   // "<pos>:<k>" -> the screen point the last fire:<pos>:<k>:worst struck (for "same")
System.Action next = () => { if (line != "") W(line); line = ""; k++; stage = 0; t0 = now(); tJob = now(); };
// the look: one line per distinct (tapped part, roof part); the worst AWAY / OTHER point for fire:worst
System.Func<CityBlast.Game, Vector2> look = gm => {
  var pts = new List<Vector2>(); var cam = Camera.main;
  foreach (var b in gm.sim.blocks)
  {
    if (b.dead || b.anchor || b.keep || b.prop || b.rb == null) continue;
    var sp = cam.WorldToScreenPoint(b.P); if (sp.z > 0f && sp.x >= 0f && sp.y >= 0f && sp.x <= Screen.width && sp.y <= Screen.height) pts.Add(new Vector2(sp.x, sp.y));
  }
  for (int gx = 0; gx < 7; gx++) for (int gy = 0; gy < 11; gy++) pts.Add(new Vector2(Screen.width * (0.08f + 0.84f * gx / 6f), Screen.height * (0.14f + 0.72f * gy / 10f)));
  var seen = new HashSet<string>(); var rows = new List<KeyValuePair<float, string>>(); float worst = -1f; Vector2 wp = new Vector2(-1f, -1f);
  int nAway = 0, nOther = 0, nBase = 0, nSteel = 0;
  foreach (var sc in pts)
  {
    var pk = pickFor(gm, sc); var pm = pk[0] as CityBlast.Member; var pp = (Vector3)pk[1];
    if (pm == null || pm.dead || pm.keep) continue;
    var pl = skyPlan(gm, pm, pp); var tp = (Vector3)pl[0]; var rb = pl[1] as CityBlast.Member;
    float away = new Vector2(pp.x - tp.x, pp.z - tp.z).magnitude; bool other = bidOf(rb) != bidOf(pm);
    string key = pm.i + ">" + (rb != null ? rb.i : -1);
    if (!seen.Add(key)) continue;
    // STEEL: the tapped part or the roof part is steel (never breaks; met first, it blunts the whole strike to 0.45)
    bool steel = (rb != null && !CityBlast.Sim.Breakable(rb)) || !CityBlast.Sim.Breakable(pm);
    string fl = (away > 2.5f ? "AWAY " : "") + (other ? "OTHER " : "") + (pm.anchor ? "BASE " : "") + (steel ? "STEEL " : "");
    if (away > 2.5f) nAway++; if (other) nOther++; if (pm.anchor) nBase++; if (steel) nSteel++;
    float score = (away > 2.5f ? away : 0f) + (other ? 5f : 0f) + (steel ? 3f : 0f);
    if (score > worst && fl != "") { worst = score; wp = sc; }
    rows.Add(new KeyValuePair<float, string>(-score, "sky " + (fl == "" ? "ok " : fl) + "| tap (" + F1(sc.x) + ", " + F1(sc.y) + ") on " + nameOf(pm) + " at " + V3(pp) + " | strike x/z " + F1(tp.x) + ", " + F1(tp.z) + " = " + F1(away) + " m from the tap, roof " + F1(tp.y) + " m on " + nameOf(rb)
      + " | hardest " + Mathf.RoundToInt((float)pl[2]) + " dmg " + Mathf.RoundToInt((float)pl[3]) + " depth " + F1((float)pl[4]) + " rc " + F1((float)pl[5]) + " R " + F1((float)pl[6])));
  }
  rows.Sort((x, y) => x.Key.CompareTo(y.Key));
  W("   " + rows.Count + " distinct strike targets [AtTap " + CityBlast.Game.SkyAtTap + ", RoofOwn " + CityBlast.Game.SkyRoofOwn + "]: "
    + nAway + " AWAY (strike > 2.5 m from the tap), " + nOther + " OTHER (roof on another building), " + nBase + " BASE, " + nSteel + " STEEL");
  foreach (var r in rows) W("   " + r.Value);
  return wp; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) { restore(); CityBlast.App.I.GoHome(0, true, true); W("DONE"); EditorApplication.update -= cb; return; }
  // knob:<old|tap|own|both>[:<SkyAwayMax>] (between level jobs): sets Game.SkyAtTap / SkyRoofOwn for the jobs after it
  if (stage == 0 && jobs[k].StartsWith("knob:"))
  {
    var kp = jobs[k].Split(':'); string kn = kp[1];
    if (kn != "old" && kn != "tap" && kn != "own" && kn != "both") { W("== [" + k + "] " + jobs[k] + " | unknown knob (old, tap, own, both)"); next(); return; }
    CityBlast.Game.SkyAtTap = kn == "tap" || kn == "both"; CityBlast.Game.SkyRoofOwn = kn == "own" || kn == "both";
    if (kp.Length > 2) CityBlast.Game.SkyAwayMax = float.Parse(kp[2], inv);
    W("== [" + k + "] " + jobs[k] + " | SkyAtTap " + CityBlast.Game.SkyAtTap + ", SkyRoofOwn " + CityBlast.Game.SkyRoofOwn + ", SkyAwayMax " + F1(CityBlast.Game.SkyAwayMax));
    next(); return;
  }
  var pr = jobs[k].Split(':'); kind = pr[0]; lv = int.Parse(pr[1]); kPlan = pr.Length > 2 ? int.Parse(pr[2]) : 0; which = pr.Length > 3 ? pr[3] : "tall";
  double dt = now() - t0;
  var g = game();
  if (stage > 0 && now() - tJob > 150) { line += " | TIMEOUT stage " + stage; next(); return; }
  // 0: a fresh try, Strike unlocked with 3 in stock
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    foreach (var bk in new[] { "wreck", "sky", "net" }) CityBlast.SaveData.Set(CityBlast.Save.D.bseen, bk, 1);
    CityBlast.SaveData.Set(CityBlast.Save.D.bst, "sky", 3); CityBlast.Save.Write();
    CityBlast.App.I.PlayLevel(lv - 1, true, true); t0 = tJob = now(); stage = 1; line = "== [" + k + "] " + jobs[k]; return; }
  // 1: Plan up: the first k plan TNT, BLAST
  if (stage == 1) {
    if (g == null || g.levelIdx != lv - 1 || g.sim == null || g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I) || dt < 2.5) { if (dt > 40) { line += " | NOPLAN"; next(); } return; }
    mEnd.Invoke(g, null);
    int placed = 0;
    if (kPlan > 0)
    {
      fStock.SetValue(g, Mathf.Max((int)fStock.GetValue(g), kPlan));
      foreach (var kv in g.L.plan)
      {
        if (placed >= kPlan) break;
        if (kv.Key < 0 || kv.Key >= g.sim.blocks.Count) continue;
        var pm = g.sim.blocks[kv.Key]; var n = kv.Value - pm.P; n.y = 0;
        if ((bool)mPlace.Invoke(g, new object[] { pm, kv.Value, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward })) placed++;
      }
      mBlast.Invoke(g, null);
    }
    line += " | " + g.L.name + " (slot " + g.L.slot + ", " + g.L.plan.Count + " plan TNT), " + placed + " placed";
    t0 = now(); stage = 2; return; }
  // 2: the wave over (Plan again) or the level over (Done)
  if (stage == 2) {
    if (kPlan > 0 && g.phase != CityBlast.Game.Phase.Plan && g.phase != CityBlast.Game.Phase.Done) { if (dt > 90) { line += " | wave never ended (phase " + g.phase + ")"; next(); } return; }
    if (dt < (kPlan > 0 ? 1.0 : 0.2)) return;
    pct0 = (float)fPct.GetValue(g);
    line += " | after the wave " + F1(pct0 * 100f) + " %, phase " + g.phase;
    if (g.phase != CityBlast.Game.Phase.Plan) { line += " (no look: the level is over)"; next(); return; }
    W(line); line = "";
    var wp = look(g);
    if (kind != "fire") { next(); return; }
    // the point to strike
    fireOk = false; fireP = Vector2.zero;
    if (which == "worst") { fireOk = wp.x >= 0f; fireP = wp; }
    else if (which == "same") { Vector2 lw; fireOk = lastWorst.TryGetValue(lv + ":" + kPlan, out lw); fireP = lw; }
    else if (which == "tall")
    {
      CityBlast.Member tm = null; float tt = -1f;
      foreach (var b in g.sim.blocks) if (!b.dead && !b.anchor && !b.keep && !b.prop && b.rb != null && b.P.y + b.half.y > tt) { tt = b.P.y + b.half.y; tm = b; }
      if (tm != null) { var sp = Camera.main.WorldToScreenPoint(tm.P); fireOk = sp.z > 0f; fireP = new Vector2(sp.x, sp.y); }
    }
    else { var xy = which.Split(','); fireOk = xy.Length == 2; if (fireOk) fireP = new Vector2(Screen.width * float.Parse(xy[0], inv), Screen.height * float.Parse(xy[1], inv)); }
    if (!fireOk) { line = "   fire " + which + ": no point to strike"; next(); return; }
    if (which == "worst") lastWorst[lv + ":" + kPlan] = fireP;
    var pk = pickFor(g, fireP); fireM = pk[0] as CityBlast.Member; fireTap = (Vector3)pk[1];
    if (fireM == null || fireM.keep) { line = "   fire " + which + " at (" + F1(fireP.x) + ", " + F1(fireP.y) + "): the tap finds " + nameOf(fireM) + ", no strike"; next(); return; }
    firePlan = skyPlan(g, fireM, fireTap);
    hp0.Clear();
    foreach (var b in nearAxis(g, (Vector3)firePlan[0], (float)firePlan[4], (float)firePlan[6])) hp0[b] = b.hp;
    sky0 = CityBlast.Boosters.Stock("sky");
    ScreenCapture.CaptureScreenshot("/tmp/cbm/u357sky-" + k + "-before.png");
    t0 = now(); stage = 3; return; }
  // 3: arm the Strike and tap (a frame after the shot)
  if (stage == 3) {
    if (dt < 0.3) return;
    mChip.Invoke(g, new object[] { "sky" });
    string armedNow = fArmed.GetValue(g) as string;
    if (armedNow != "sky") { line = "   fire " + which + ": the Strike did not arm (armed " + (armedNow ?? "null") + ", stock " + CityBlast.Boosters.Stock("sky") + ")"; next(); return; }
    mTap.Invoke(g, new object[] { fireP });
    var ftp = (Vector3)firePlan[0];
    line = "   fire " + which + " at (" + F1(fireP.x) + ", " + F1(fireP.y) + ") = viewport " + (fireP.x / Screen.width).ToString("0.000", inv) + "," + (fireP.y / Screen.height).ToString("0.000", inv)
      + " [AtTap " + CityBlast.Game.SkyAtTap + ", RoofOwn " + CityBlast.Game.SkyRoofOwn + "] on " + nameOf(fireM) + " at " + V3(fireTap)
      + " -> strike x/z " + F1(ftp.x) + ", " + F1(ftp.z) + " (" + F1(new Vector2(fireTap.x - ftp.x, fireTap.z - ftp.z).magnitude) + " m from the tap) roof " + F1(ftp.y) + " on " + nameOf(firePlan[1] as CityBlast.Member)
      + " | pct before " + F1(pct0 * 100f);
    t0 = now(); stage = 4; return; }
  // 4: the strike done (+2 s)
  if (stage == 4) {
    if ((bool)fSwinging.GetValue(g) || dt < 2.5) { if (dt > 20) { line += " | the strike never ended"; next(); } return; }
    pct2 = (float)fPct.GetValue(g); t0 = now(); stage = 5; return; }
  // 5: settled (+6 s): the numbers
  if (stage == 5) {
    if (dt < 4.0) return;
    float pct6 = (float)fPct.GetValue(g);
    line += " | after +2 s " + F1(pct2 * 100f) + " %, +6 s " + F1(pct6 * 100f) + " % (phase " + g.phase + ")"
      + " | lastSky kills " + g.lastSkyKills + " dmg " + Mathf.RoundToInt(g.lastSkyDmg) + " depth " + F1(g.lastSkyDepth) + " rc " + F1(g.lastSkyRc)
      + " | Strike stock " + sky0 + " -> " + CityBlast.Boosters.Stock("sky");
    W(line); line = "";
    var sb = new System.Text.StringBuilder("   near the axis (hp before -> after, x = broken):");
    foreach (var kv in hp0) sb.Append(" " + nameOf(kv.Key) + " " + Mathf.RoundToInt(kv.Value) + "->" + (kv.Key.dead ? "x" : Mathf.RoundToInt(kv.Key.hp).ToString()) + ";");
    W(sb.ToString());
    ScreenCapture.CaptureScreenshot("/tmp/cbm/u357sky-" + k + "-after.png");
    t0 = now(); stage = 6; return; }
  if (stage == 6) { if (dt < 0.5) return; next(); return; }
  } catch (System.Exception e) { W("ERR " + e); try { restore(); } catch (System.Exception) { } W("DONE"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " jobs -> " + outp;
