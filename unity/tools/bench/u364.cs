// U-364 (PREP 02/01/2027; run in the build turn 02/01 23:5x, the 8 jobs below: mode 0 shows the bug, the roof pieces are all
// taken before +2.6 s of the first swing that needs room (the 1st or the 2nd; jobs 1-6 all 24 as E, at rest up high: dissolved);
// mode 1 takes them just the same, as the only pieces older than 1 s then are mostly the first break's roof pieces, so
// Sim.fragEvictMode stays 0: report build-20270102-u361-u364-u365 §2): L10's roofs after the second Ball swing (QUEUE U-364: "cú Ball thứ 2 làm cả mái M và N
// biến mất trong <= 1,4 s"; notes-gemini 338: the first swing's roof pieces lie at rest on the steel ceiling a1mdB, the second
// swing's FreeFragSlots takes them, CityBackdrop dissolves a taken piece that rests on a live part). The BODY of an MCP
// execute_code call (Play mode, App started, Home on screen), loaded with the reflection loader (memory bench-loader-reflection).
// Not in Assets. C# 6. Check first, then judge Sim.fragEvictMode (0 = as before, 1 = the U-364 order: what the eye loses last).
// Jobs: /tmp/cbm/u364-jobs.txt (one per line), else the list below. A job: "<mode> <aim1> <aim2> [WxH] [tag]"
//   mode   Sim.fragEvictMode for the job
//   aim    where the swing's tap goes: "ret" = Game.RetDefault (as u334.cs), "i<n>" = the screen point of block n's middle (the
//          tester's second swing was i101, N's lowest roof slab, on the right); a dead block n falls back to ret (noted)
//   WxH    the Game view ("-" = as it is); tag: screenshots /tmp/cbm/u364-<tag>-s<swing>-<0.7|1.4|2.6>.png ("-" or none = no shots)
// Each job: L10 (position 10) fresh, no tutor, one Ball = 2 swings: swing 1 at aim1, 6 s, swing 2 at aim2, 6 s. Every frame from a
// swing's tap on, the fragments (Sim.frags) against the frame before:
//   a piece gone = taken by FreeFragSlots (nothing else removes one), classed by its last frame as CityBackdrop.HandleEvictedVisual
//   treats it: G at rest (sleeping or |v| < 0.1) with its bottom within 0.4 m of L.groundY (baked into the static rubble: stays on
//   screen), A moving (drops on as a look-only piece, then baked), E at rest higher up (dissolved in place: the bug), X no body;
//   a part that died this frame with no new piece of its own (not volatile, not kept as one rubble body) = dust (over the budget);
//   roof = key g7uRoofK (3 slabs each on M and N, 4 pieces per slab).
// At +0.7 / +1.4 / +2.6 s of game time after the tap (the ball meets the roof ~0.4 s after it): the roofs on M and N as
// "slabs standing + roof pieces alive", the fragments alive / maxFrag. The frame time (ms, mean / max) over the 3 s after the tap.
// Then the score and the phase 6 s after swing 2. Want with mode 1 (QUEUE U-364 "Đạt khi"): roof pieces alive at all three times
// after swing 2 (E roof = 0), maxFrag unchanged, frame time no worse; the same score / phase as mode 0 within noise; also run the
// level's solution and bot with mode 0 / 1 (notes-claude PREP 23:xx, "U-364").
// Writes /tmp/cbm/u364.txt, one line per job, DONE last. Lives off; the save, Sim.fragEvictMode and the view size go back.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var mChip = tG.GetMethod("Chip", BF, null, new[] { typeof(string) }, null); var mTap = tG.GetMethod("Tap", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var mRet = tG.GetMethod("RetDefault", BF); var fArmed = tG.GetField("armed", BF); var fSwinging = tG.GetField("swinging", BF);
var fLastBlast = tG.GetField("lastBlastT", BF);
if (fGame == null || mChip == null || mTap == null || mRet == null || fArmed == null || fSwinging == null) return "a private member was renamed";
var fMode = typeof(CityBlast.Sim).GetField("fragEvictMode", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
if (fMode == null) return "Sim.fragEvictMode missing (the U-364 code is not in this build)";
string outp = "/tmp/cbm/u364.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
bool livesOn0 = CityBlast.LivesConfig.On; CityBlast.LivesConfig.On = false;
int mode0 = (int)fMode.GetValue(null);
// ---- Game view size (as u334.cs)
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", BF).GetValue(sizes, null); var tGr = grp.GetType();
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", BF); int gi0 = (int)pSel.GetValue(gv, null);
System.Action<int, int> setSize = (w, h) => {
  int cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null), gi = -1;
  for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == w && (int)tS.GetProperty("height").GetValue(z, null) == h) { gi = i; break; } }
  if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { System.Activator.CreateInstance(tS, new object[] { System.Enum.Parse(tT, "FixedResolution"), w, h, "u364 " + w + "x" + h }) }); gi = cnt; }
  pSel.SetValue(gv, gi, null); gv.Repaint(); };
System.Action sizeBack = () => { pSel.SetValue(gv, gi0, null); gv.Repaint(); };
System.Action restore = () => { fMode.SetValue(null, mode0); CityBlast.LivesConfig.On = livesOn0;
  PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
var jobs = new List<string>();
string jf = "/tmp/cbm/u364-jobs.txt";
if (System.IO.File.Exists(jf)) foreach (var ln in System.IO.File.ReadAllLines(jf)) if (ln.Trim().Length > 0) jobs.Add(ln.Trim());
if (jobs.Count == 0) jobs.AddRange(new[] { "0 ret i101 1080x1920 m0", "1 ret i101 1080x1920 m1", "0 ret i101 1080x1920", "1 ret i101 1080x1920",
  "0 ret ret 1320x2868", "1 ret ret 1320x2868", "0 i101 ret 1080x1920", "1 i101 ret 1080x1920" });
var IC = System.Globalization.CultureInfo.InvariantCulture;
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<float, string> P1 = x => x.ToString("0.0", IC);
const string ROOF = "g7uRoofK";
float[] marks = { 0.7f, 1.4f, 2.6f };
int k = 0, stage = 0, sw = 0, mi = 0, lastFrame = -1; double t0 = 0; float tapT = 0f, contactDt = -1f, lastBlast0 = 0f;
string log = "", tag = "-";
// per swing: evictions G / A / E / X (all, and roof pieces), dust (all, roof slabs), frame ms
int evG = 0, evA = 0, evE = 0, evX = 0, rG = 0, rA = 0, rE = 0, dust = 0, rDust = 0, nFr = 0, peakFr = 0; float msSum = 0f, msMax = 0f;
var prev = new Dictionary<CityBlast.Member, float[]>();    // piece -> bottom y, |v|^2, sleeping (0/1)
var deadSeen = new HashSet<CityBlast.Member>();
System.Func<CityBlast.Member, float> bottomOf = m => { var q = m.Q;
  return m.P.y - (Mathf.Abs((q * Vector3.right).y) * m.half.x + Mathf.Abs((q * Vector3.up).y) * m.half.y + Mathf.Abs((q * Vector3.forward).y) * m.half.z); };
System.Func<CityBlast.Member, bool> isRoof = m => m.d != null && m.d.key == ROOF;
// the roofs now: "M <slabs standing>+<pieces alive> N ..."
System.Func<CityBlast.Game, string> roofs = g => {
  string r = "";
  foreach (var bid in new[] { "M", "N" }) {
    int slabs = 0, pieces = 0;
    foreach (var b in g.sim.blocks) if (isRoof(b) && b.d.bid == bid && !b.dead && b.go != null) slabs++;
    foreach (var f in g.sim.frags) if (isRoof(f) && f.d.bid == bid && f.go != null) pieces++;
    r += " " + bid + " " + slabs + "+" + pieces; }
  return r.Trim(); };
System.Action<CityBlast.Game> snapPrev = g => { prev.Clear();
  foreach (var f in g.sim.frags) prev[f] = f.rb == null ? null : new[] { bottomOf(f), f.rb.linearVelocity.sqrMagnitude, f.rb.IsSleeping() ? 1f : 0f }; };
System.Action<CityBlast.Game> track = g => {
  var cur = new HashSet<CityBlast.Member>(g.sim.frags);
  var newD = new HashSet<CityBlast.BlockData>();
  foreach (var f in cur) if (!prev.ContainsKey(f) && f.d != null) newD.Add(f.d);
  float gy = g.L.groundY;
  foreach (var kv in prev) {
    if (cur.Contains(kv.Key)) continue;
    var s = kv.Value; bool roof = isRoof(kv.Key);
    if (s == null) { evX++; continue; }
    bool rest = s[2] > 0.5f || s[1] < 0.01f;
    if (!rest) { evA++; if (roof) rA++; }
    else if (s[0] <= gy + 0.4f) { evG++; if (roof) rG++; }
    else { evE++; if (roof) rE++; } }
  foreach (var b in g.sim.blocks) {
    if (!b.dead || deadSeen.Contains(b)) continue;
    deadSeen.Add(b);
    if (b.def != null && b.def.isVolatile) continue;
    if (b.rubble || newD.Contains(b.d)) continue;
    dust++; if (isRoof(b)) rDust++; }
  nFr = cur.Count; if (nFr > peakFr) peakFr = nFr;
  snapPrev(g); };
System.Action resetSwing = () => { evG = evA = evE = evX = rG = rA = rE = dust = rDust = 0; msSum = 0f; msMax = 0f; peakFr = 0; mi = 0; contactDt = -1f; };
int msN = 0;
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
    if (!EditorApplication.isPlaying) { restore(); sizeBack(); EditorApplication.update -= cb; return; }
    EditorApplication.isPaused = false;
    if (k >= jobs.Count) { CityBlast.App.I.GoHome(0, true, true); restore(); sizeBack(); W("DONE"); EditorApplication.update -= cb; return; }
    var pr = jobs[k].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
    if (pr.Length < 3) { W(jobs[k] + " BADJOB"); k++; stage = 0; return; }
    int mode = int.Parse(pr[0], IC); string[] aims = { pr[1], pr[2] };
    string wh = pr.Length > 3 ? pr[3] : "-";
    if (stage == 0) {
      tag = pr.Length > 4 ? pr[4] : "-";
      if (wh != "-") { var xy = wh.Split('x'); setSize(int.Parse(xy[0], IC), int.Parse(xy[1], IC)); }
      fMode.SetValue(null, mode);
      var sd = CityBlast.Save.D; sd.level = Mathf.Max(sd.level, 10); CityBlast.Save.Write();   // the Ball opens at 9
      CityBlast.App.I.PlayLevel(9, true, true); t0 = now(); stage = 1; sw = 0; log = ""; deadSeen.Clear(); prev.Clear(); return; }
    var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
    if (g == null || g.levelIdx != 9 || g.L == null || g.sim == null) { if (now() - t0 > 60) { W(jobs[k] + " NOLOAD"); k++; stage = 0; } return; }
    var cam = Camera.main;
    if (stage == 1) {   // settle in Plan
      if (g.phase != CityBlast.Game.Phase.Plan || now() - t0 < 2.5) { if (now() - t0 > 45) { W(jobs[k] + " NOPLAN"); k++; stage = 0; } return; }
      if (mEnd != null) mEnd.Invoke(g, null);
      log = "slot " + g.L.slot + " maxFrag " + g.L.maxFrag + " s0 " + P1(g.sim.Score() * 100f) + " roofs " + roofs(g) + (wh != "-" ? " " + cam.pixelWidth + "x" + cam.pixelHeight : "");
      foreach (var b in g.sim.blocks) if (b.dead) deadSeen.Add(b);
      t0 = now(); stage = 2; return; }
    if (stage == 2) {   // arm the Ball (after a swing: once its 6 s are tracked)
      if (now() - t0 < 0.3) return;
      if (sw >= 2) { stage = 5; return; }
      if (g.phase != CityBlast.Game.Phase.Plan) { if (now() - t0 > 25) { log += " | phase " + g.phase + " before swing " + (sw + 1); stage = 5; } return; }
      if ((string)fArmed.GetValue(g) != "wreck") { CityBlast.Boosters.Add("wreck", 1); mChip.Invoke(g, new object[] { "wreck" }); }
      t0 = now(); stage = 3; return; }
    if (stage == 3) {   // the tap
      if (now() - t0 < 0.35) return;
      string aim = aims[sw]; Vector3 at; string note = "";
      if (aim.StartsWith("i")) {
        int bi = int.Parse(aim.Substring(1), IC); CityBlast.Member hb = null;
        foreach (var b in g.sim.blocks) if (b.d != null && b.d.i == bi) { hb = b; break; }
        if (hb != null && !hb.dead && hb.go != null) at = hb.P; else { at = (Vector3)mRet.Invoke(g, null); note = "(" + aim + " gone -> ret)"; } }
      else at = (Vector3)mRet.Invoke(g, null);
      var sp = cam.WorldToScreenPoint(at);
      foreach (var b in g.sim.blocks) if (b.dead) deadSeen.Add(b);   // a part that fell between the swings is not this swing's dust
      resetSwing(); snapPrev(g); msN = 0;
      tapT = g.sim.gameT; lastBlast0 = fLastBlast != null ? (float)fLastBlast.GetValue(g) : 0f;
      mTap.Invoke(g, new object[] { new Vector2(sp.x, sp.y) }); sw++;
      log += " || s" + sw + " " + aim + note + " frags " + g.sim.frags.Count;
      t0 = now(); lastFrame = Time.frameCount; stage = 4; return; }
    if (stage == 4) {   // the swing and its 6 s, every new frame
      if (Time.frameCount == lastFrame) return;
      lastFrame = Time.frameCount;
      track(g);
      float dt = g.sim.gameT - tapT;
      if (contactDt < 0f && fLastBlast != null) { float lb = (float)fLastBlast.GetValue(g); if (lb > lastBlast0 + 1e-4f) contactDt = lb - tapT; }
      if (dt <= 3f) { float ms = Time.unscaledDeltaTime * 1000f; msSum += ms; msN++; if (ms > msMax) msMax = ms; }
      while (mi < marks.Length && dt >= marks[mi]) {
        log += " @" + marks[mi].ToString("0.0", IC) + " " + roofs(g) + " f " + g.sim.frags.Count;
        if (tag != "-") ScreenCapture.CaptureScreenshot("/tmp/cbm/u364-" + tag + "-s" + sw + "-" + marks[mi].ToString("0.0", IC) + ".png");
        mi++; }
      bool sg = (bool)fSwinging.GetValue(g);
      if (dt >= 6f || now() - t0 > 30) {
        log += " | hit@" + (contactDt >= 0f ? contactDt.ToString("0.00", IC) : "-") + " kills " + g.lastBallKills + (sg ? " (still swinging)" : "")
          + " ev G" + evG + " A" + evA + " E" + evE + (evX > 0 ? " X" + evX : "") + " roof G" + rG + " A" + rA + " E" + rE
          + " dust " + dust + " roof " + rDust + " peak " + peakFr + "/" + g.L.maxFrag
          + " ms " + (msN > 0 ? (msSum / msN).ToString("0.0", IC) : "-") + "/" + msMax.ToString("0", IC);
        t0 = now(); stage = 2; }
      return; }
    if (stage == 5) {
      W("mode " + mode + " " + jobs[k] + " | " + log + " || end " + P1(g.sim.Score() * 100f) + " phase " + g.phase);
      k++; stage = 0; }
  } catch (System.Exception e) { W("ERR " + e); restore(); sizeBack(); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count;
