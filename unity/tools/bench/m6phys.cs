// U-216 (M6 gate, physics part): the BODY of an MCP execute_code call (Play mode). Not in Assets, Unity never compiles it.
// Jobs: /tmp/cbm/m6phys-jobs.txt "<level>:<test>[:<bid>][:<n>]" separated by spaces, newline at the end.
//   test S = "lose one side": in Plan (sim live, bonds on), every ground-storey member of the building on its +x side (centre in the outer
//            40 % of the half width) fails at once (FailMember "blast": the v15 BASE rule fires as for a real hit). Then 8 s of watching the
//            members above the ground storey: mass-weighted tilt (deg) and the horizontal shift of their mass centre.
//            v2 (PREP 152, after FAIL test-20261223-0125): a tall body that TIPS as one piece about its foot moves its mass centre
//            h*sin(10 deg) sideways by the time it is 10 deg over (L38 T: h 29 m -> 5.1 m, L5 2.5 m, L21 4.5 m), so the v1 rule
//            "centre moved > 1.5 m before 10 deg" called every rigid tip SLIDE and only passed towers that crumbled. Slide is now read
//            at the FOOT: the upper members whose bottom is within max(1.5, 10 % of the upper height) of the ground-storey top. Their
//            mass-centre shift minus what a rigid rotation about their edge explains (hf*sin(t) + hxF*(1 - cos(t)), t = foot tilt)
//            is the slide. SLIDE = foot slide > 1.5 m when the upper body reaches 10 deg (or never reaches 10 deg and the foot
//            still slid > 1.5 m); WRONGSIDE = it went over with its centre moving to -x. OK otherwise. The v1 number (com shift at
//            10 deg) is still printed as comAt10 next to rigidAt10 (= what a rigid tip gives) for reference.
//            v3 (PREP 153, after FAIL test-20261223-0236, L39 39:S WRONGSIDE on A1/B1/A2/B2): S now runs the building ALONE - every
//            other building's member (not the ground anchor) is taken out of the world first (dead, bonds broken, body removed, no
//            debris), so the verdict is the building's own physics. Why: the four WRONGSIDE towers all had a block 4.3 m off their +x
//            face; at ~1.5 s their top leaned on it (Gemini 09/10 shots) and the foot kicked back -x like a ladder on a wall, which
//            moved the mass centre -x at 8 s although the tower fell +x. C1 (same block, no hit) was OK. Test "Sn" = v2 (neighbours
//            kept): printed for reference, never a fail. Both print lean10 (mass-weighted x of the upper members' up axis when the
//            body reaches 10 deg: > 0 = leaning +x) and topDx / footDx (end shift of the top half / the foot): the ladder case reads
//            topDx > 0 with footDx < 0. WRONGSIDE (S) = end dx < -0.5 OR lean10 < 0.
//            v4 (build 23/12 03:2x): S alone still gave WRONGSIDE on L39 A1 (1 of 3) and B2 with lean10 > 0 and topDx 0.00: the whole top
//            half had broken into debris (dead), so the end centre was the surviving foot only, which kicks back -x. The end shift is
//            now dxAll = mass centre of ALL upper members, a dead one at its last live position (where it broke). WRONGSIDE (S) =
//            dxAll < -0.5 OR lean10 < 0. dx (live members only, the v3 number) and dead n/N are still printed.
//   test T = "TNT in the top third": n TNT (default 1) on the +x face of the member of the tallest building nearest 5/6 of its height,
//            BLAST, wait for the wave end (or 25 s) + 3 s. lowKeep = share of the mass of that building's members whose spawn centre is in
//            its lower 2/3 that still stands (Sim.Standing). U-210 is parked: the number is reported only (no fail).
//   Every S line ends with "shove [bid w hc n mDeck] mode M" (U-208: the last tip spin of Sim.Shove; [] = no shove fired).
// <bid> = the building (default: the heaviest building, not keep / prop). Results /tmp/cbm/m6phys-out.txt, DONE at the end.
// Back up the save first (blastRush.save.v2); close any open level when done. C# 6, no tuples.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var mRemove = typeof(CityBlast.Sim).GetMethod("RemoveBody", BF);
var mBlast = tG.GetMethod("Blast", BF); var mPlace = tG.GetMethod("Place", BF); var mEnd = tG.GetMethod("EndTutor", BF);
string outp = "/tmp/cbm/m6phys-out.txt"; string jf = "/tmp/cbm/m6phys-jobs.txt"; System.IO.File.WriteAllText(outp, "");
var jobs = new List<string>(System.IO.File.ReadAllText(jf).Split(new[]{' ','\n'}, System.StringSplitOptions.RemoveEmptyEntries));
int k = 0, stage = 0; double t0 = 0; bool doneW = false;
System.Func<double> now = () => EditorApplication.timeSinceStartup;
int fLiveAt10 = -1; string bid = ""; float groundTop = 0, H = 0, lean10 = 0, tiltAt10 = -1, shiftAt10 = -1, maxTilt = 0, slideAt10 = -1, slideMax = 0, slLiveAt10 = -1, slLiveMax = 0, hf = 0, hxF = 0, hc = 0; Vector3 c0 = Vector3.zero, f0 = Vector3.zero, t0c = Vector3.zero; int lost = 0, removed = 0;
var lastP = new Dictionary<CityBlast.Member, Vector3>(); var upper = new List<CityBlast.Member>(); var top = new List<CityBlast.Member>(); var lower = new List<CityBlast.Member>(); var foot = new List<CityBlast.Member>();
System.Func<CityBlast.Member, bool> live = (m) => !m.anchor && !m.keep && !m.prop && m.d != null && !string.IsNullOrEmpty(m.d.bid);
System.Func<CityBlast.Game, string, string> pickBid = (g, want) => {
  if (want != "") return want;
  var tot = new Dictionary<string, float>();
  foreach (var m in g.sim.blocks) if (live(m)) { float v; tot.TryGetValue(m.d.bid, out v); tot[m.d.bid] = v + m.mass; }
  string best = ""; float bm = -1; foreach (var kv in tot) if (kv.Value > bm) { bm = kv.Value; best = kv.Key; }
  return best; };
System.Func<List<CityBlast.Member>, Vector3> centre = (list) => {
  Vector3 s = Vector3.zero; float w = 0; foreach (var m in list) { if (m.dead) continue; s += m.P * m.mass; w += m.mass; }
  return w > 0 ? s / w : Vector3.zero; };
System.Func<List<CityBlast.Member>, Vector3> centreAll = (list) => {   // v4: dead members count at their last live position
  Vector3 s = Vector3.zero; float w = 0; foreach (var m in list) { Vector3 q; if (!m.dead) q = m.P; else if (!lastP.TryGetValue(m, out q)) continue; s += q * m.mass; w += m.mass; }
  return w > 0 ? s / w : Vector3.zero; };
System.Func<List<CityBlast.Member>, float> tilt = (list) => {
  float s = 0, w = 0; foreach (var m in list) { if (m.dead) continue; s += Vector3.Angle(m.Q * Vector3.up, Vector3.up) * m.mass; w += m.mass; }
  return w > 0 ? s / w : 0; };
System.Func<List<CityBlast.Member>, float> leanX = (list) => {
  float s = 0, w = 0; foreach (var m in list) { if (m.dead) continue; s += (m.Q * Vector3.up).x * m.mass; w += m.mass; }
  return w > 0 ? s / w : 0; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false;   // no QueuePlayerLoopUpdate: it logged "PlayerLoop called recursively" (test-20261223-0125 §5.3); runInBackground is enough
  if (k >= jobs.Count) { if (!doneW) { doneW = true; System.IO.File.AppendAllText(outp, "DONE\n"); EditorApplication.update -= cb; } return; }
  var pr = jobs[k].Split(':'); int lv = int.Parse(pr[0]); string test = pr.Length > 1 ? pr[1] : "S";
  string want = pr.Length > 2 ? pr[2] : ""; int nT = pr.Length > 3 ? int.Parse(pr[3]) : 1;
  if (stage == 0) { CityBlast.App.I.PlayLevel(lv-1, true, true); t0 = now(); stage = 1; return; }
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
  if (g == null || g.levelIdx != lv-1 || g.L == null) { if (now()-t0 > 60) { System.IO.File.AppendAllText(outp, jobs[k]+" NOLOAD\n"); k++; stage = 0; } return; }
  if (stage == 1) {
    if (g.phase != CityBlast.Game.Phase.Plan || now()-t0 < 2.5) { if (now()-t0 > 60) { System.IO.File.AppendAllText(outp, jobs[k]+" NOPLAN\n"); k++; stage = 0; } return; }
    if (mEnd != null) mEnd.Invoke(g, null);
    bid = pickBid(g, want); upper.Clear(); lower.Clear(); foot.Clear(); lost = 0; tiltAt10 = -1; shiftAt10 = -1; maxTilt = 0; slideAt10 = -1; slideMax = 0; slLiveAt10 = -1; slLiveMax = 0; fLiveAt10 = -1; top.Clear(); lean10 = 0; removed = 0; lastP.Clear(); CityBlast.Sim.shoveLog = "";
    var mine = new List<CityBlast.Member>(); foreach (var m in g.sim.blocks) if (live(m) && m.d.bid == bid) mine.Add(m);
    if (mine.Count == 0) { System.IO.File.AppendAllText(outp, jobs[k]+" NOBID " + bid + "\n"); k++; stage = 0; return; }
    float bot = 1e9f, xmin = 1e9f, xmax = -1e9f; H = 0;
    foreach (var m in mine) { bot = Mathf.Min(bot, m.spawn.y - m.half.y); H = Mathf.Max(H, m.spawn.y + m.half.y); xmin = Mathf.Min(xmin, m.spawn.x - m.half.x); xmax = Mathf.Max(xmax, m.spawn.x + m.half.x); }
    var ground = new List<CityBlast.Member>(); groundTop = bot;
    foreach (var m in mine) if (m.spawn.y - m.half.y < bot + 0.3f) { ground.Add(m); groundTop = Mathf.Max(groundTop, m.spawn.y + m.half.y); }
    float cx = (xmin + xmax) * 0.5f, hx = (xmax - xmin) * 0.5f;
    if (test == "S" || test == "Sn") {
      if (test == "S" && mRemove != null)   // v3: the building alone (see the header)
        foreach (var m in g.sim.blocks) {
          if (m.anchor || m.dead || m.rb == null || (m.d != null && m.d.bid == bid)) continue;
          m.dead = true; foreach (var l in m.links) g.sim.BreakLink(l); mRemove.Invoke(g.sim, new object[]{ m }); removed++; }
      foreach (var m in mine) if (m.spawn.y - m.half.y >= groundTop - 0.3f) upper.Add(m);
      foreach (var m in upper) if (m.spawn.y > groundTop + 0.5f * (H - groundTop)) top.Add(m);
      t0c = centre(top);
      c0 = centre(upper); hc = c0.y - groundTop;
      float fTop = groundTop + Mathf.Max(1.5f, 0.1f * (H - groundTop)), fx0 = 1e9f, fx1 = -1e9f;
      foreach (var m in upper) if (m.spawn.y - m.half.y < fTop) { foot.Add(m); fx0 = Mathf.Min(fx0, m.spawn.x - m.half.x); fx1 = Mathf.Max(fx1, m.spawn.x + m.half.x); }
      f0 = centre(foot); hf = f0.y - groundTop; hxF = foot.Count > 0 ? (fx1 - fx0) * 0.5f : 0;
      foreach (var m in ground) if (m.spawn.x > cx + 0.6f * hx) { g.sim.FailMember(m, "blast"); lost++; }
      System.IO.File.AppendAllText(outp, jobs[k] + " " + test + " bid " + bid + " H " + H.ToString("0.0") + " ground " + ground.Count + " lost(+x) " + lost + " upper " + upper.Count + " othersRemoved " + removed + "\n");
      if (lost == 0) { System.IO.File.AppendAllText(outp, jobs[k] + " " + test + " NOSIDE (no ground member in the +x outer 40 %)\n"); stage = 4; t0 = now(); return; }
      t0 = now(); stage = 2; return; }
    // test T
    foreach (var m in mine) if (m.spawn.y < bot + (H - bot) * 2f / 3f) lower.Add(m);
    CityBlast.Member host = null; float bd = 1e9f, aim = bot + (H - bot) * 5f / 6f;
    foreach (var m in mine) { float d = Mathf.Abs(m.spawn.y - aim) + 0.3f * (xmax - (m.spawn.x + m.half.x)); if (d < bd) { bd = d; host = m; } }
    int placed = 0;
    for (int i = 0; i < nT && host != null; i++) {
      var pw = host.P + host.Q * new Vector3(host.half.x, 0, 0);
      if ((bool)mPlace.Invoke(g, new object[]{ host, pw, (host.Q * Vector3.right).normalized })) placed++; }
    System.IO.File.AppendAllText(outp, jobs[k] + " T bid " + bid + " H " + H.ToString("0.0") + " host " + (host != null ? host.i + host.d.key + "@" + host.spawn.y.ToString("0.0") : "none") + " placed " + placed + " lower " + lower.Count + "\n");
    if (placed == 0) { stage = 4; t0 = now(); return; }
    mBlast.Invoke(g, null); t0 = now(); stage = 3; return; }
  if (stage == 2) {   // test S: watch 8 s
    foreach (var m in upper) if (!m.dead) lastP[m] = m.P;
    float tl = tilt(upper); var c = centre(upper); var sh = c - c0; sh.y = 0; maxTilt = Mathf.Max(maxTilt, tl);
    bool fAlive = false; foreach (var m in foot) if (!m.dead) { fAlive = true; break; }   // all foot members gone: no foot to read (slide 0)
    float tf = tilt(foot); var fs = fAlive ? centre(foot) - f0 : Vector3.zero; fs.y = 0;
    float slide = !fAlive ? 0f : Mathf.Max(0f, fs.magnitude - Mathf.Abs(hf) * Mathf.Sin(tf * Mathf.Deg2Rad) - hxF * (1f - Mathf.Cos(tf * Mathf.Deg2Rad)));
    // v5 (Lead 02/01, print only, verdict unchanged): f0 counts ALL foot members, centre(foot) only the live ones, so a broken foot slab moves the centre with nothing sliding; here both ends use the same live members
    Vector3 fsL = Vector3.zero; float fwL = 0; int fLive = 0; foreach (var m in foot) if (!m.dead) { fsL += m.spawn * m.mass; fwL += m.mass; fLive++; }
    var fsv = fwL > 0 ? centre(foot) - fsL / fwL : Vector3.zero; fsv.y = 0;
    float slLive = fwL <= 0 ? 0f : Mathf.Max(0f, fsv.magnitude - Mathf.Abs(hf) * Mathf.Sin(tf * Mathf.Deg2Rad) - hxF * (1f - Mathf.Cos(tf * Mathf.Deg2Rad)));
    if (tiltAt10 < 0) { slideMax = Mathf.Max(slideMax, slide); slLiveMax = Mathf.Max(slLiveMax, slLive); }
    if (tiltAt10 < 0 && tl >= 10f) { tiltAt10 = (float)(now() - t0); shiftAt10 = sh.magnitude; slideAt10 = slide; slLiveAt10 = slLive; fLiveAt10 = fLive; lean10 = leanX(upper); }
    if (now() - t0 < 8) return;
    float shift = sh.magnitude; float drop = c0.y - c.y; float dxAll = centreAll(upper).x - c0.x; int nDead = 0; foreach (var m in upper) if (m.dead) nDead++;
    bool tAlive = false; foreach (var m in top) if (!m.dead) { tAlive = true; break; }
    float topDx = tAlive ? centre(top).x - t0c.x : 0, footDx = fAlive ? centre(foot).x - f0.x : 0;
    string verdict;
    if (tiltAt10 < 0) verdict = slideMax > 1.5f ? "SLIDE" : "OK(stood)";
    else if (slideAt10 > 1.5f) verdict = "SLIDE";
    else verdict = dxAll < -0.5f || lean10 < 0f ? "WRONGSIDE" : "OK(tipped)";
    if (test == "Sn") verdict = "ref-" + verdict;   // with neighbours: reference only (not a fail)
    System.IO.File.AppendAllText(outp, jobs[k] + " " + test + " " + verdict + " lean10 " + lean10.ToString("0.00") + " topDx " + topDx.ToString("0.00") + " footDx " + footDx.ToString("0.00") + " maxTilt " + maxTilt.ToString("0") + " t10 " + (tiltAt10 < 0 ? "-" : tiltAt10.ToString("0.00")) +
      " footSlideAt10 " + (slideAt10 < 0 ? "-" : slideAt10.ToString("0.00")) + " footSlideMax " + slideMax.ToString("0.00") + " foot " + foot.Count + " hf " + hf.ToString("0.0") +
      " comAt10 " + (shiftAt10 < 0 ? "-" : shiftAt10.ToString("0.00")) + " rigidAt10 " + (Mathf.Abs(hc) * Mathf.Sin(10f * Mathf.Deg2Rad) + hxF * (1f - Mathf.Cos(10f * Mathf.Deg2Rad))).ToString("0.00") + " shift " + shift.ToString("0.00") + " dxAll " + dxAll.ToString("0.00") + " dead " + nDead + "/" + upper.Count + " dx " + sh.x.ToString("0.00") + " dz " + sh.z.ToString("0.00") + " drop " + drop.ToString("0.0") + " shove [" + CityBlast.Sim.shoveLog + "] mode " + CityBlast.Sim.shoveMode + " slideLiveAt10 " + slLiveAt10.ToString("0.00") + " slideLiveMax " + slLiveMax.ToString("0.00") + " footLiveAt10 " + fLiveAt10 + "/" + foot.Count + "\n");
    stage = 4; t0 = now(); return; }
  if (stage == 3) {   // test T: wave end + 3 s
    bool end = now()-t0 > 4 && (g.phase == CityBlast.Game.Phase.Plan || g.phase == CityBlast.Game.Phase.Done);
    if (!end && now()-t0 < 25) return;
    t0 = now(); stage = 5; return; }
  if (stage == 5) {
    if (now()-t0 < 3) return;
    float keep = 0, tot = 0; foreach (var m in lower) { tot += m.mass; if (g.sim.Standing(m)) keep += m.mass; }
    System.IO.File.AppendAllText(outp, jobs[k] + " T lowKeep " + (tot > 0 ? keep / tot * 100 : 0).ToString("0.0") + " score " + (g.sim.Score()*100).ToString("0.0") + "\n");
    stage = 4; t0 = now(); return; }
  if (stage == 4 && now()-t0 > 0.7) { k++; stage = 0; }
  } catch (System.Exception e) { System.IO.File.AppendAllText(outp, "ERR "+e+"\n"); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " save " + PlayerPrefs.GetString("blastRush.save.v2","").Length;
