// U-334 (build 01/01 21:3x): the Wrecking Ball per swing. The BODY of an MCP execute_code call (Play mode, Home on screen), loaded
// with the reflection loader (memory: bench-loader-reflection). Not in Assets. C# 6.
// Jobs /tmp/cbm/u334-jobs.txt, one per line: "<pos> <rot> <zoom> <shot> [WxH] [swings]": pos = level position (1-based); rot = a quarter turn
// before the swings (0 none, 1 / -1 one way or the other, a drag as a finger makes it); zoom = Wheel notches (0 = as framed,
// + in, - out); shot = a tag for a 6-frame strip of swing 1 ("-" none; needs Game.ballTh, the U-334 code), written as
// /tmp/cbm/u334-<shot>-<n>.png; WxH = the Game view size for the job ("-" or none = as it is); swings = 1 or 2 (default 2).
// Each job: the swings of one Ball at the default reticle (Game.RetDefault), the score before,
// 2 s and 6 s after each swing ends. Every frame of a swing: the chain's top (LineRenderer BallChain, position 0) and the top
// end of the 3D chain (Fx u223_ball_chain3d), viewport y; kept: the lowest of each (> 1 = above the screen's top edge) and
// the frames at or under 1. The ball's width on screen at its lowest point and the reticle's width (% of the view's width);
// yaw = how far the turn (rot) moved the camera, degrees.
// U-348: a line "set <Name>=<value> [<Name>=<value> ...]" (public statics of CityBlast.Game: BallHeavyMax, BallHeavyDentK,
// BallSpareColumns 0/1, BallDmg, BallHeavyHp, BallLoosenR ...) holds for the jobs after it; every result line starts with
// "[HeavyMax .. DentK .. SpareCol .. Dmg ..]"; the old values are put back at the end (also on an error).
// Writes /tmp/cbm/u334.txt, one line per job, DONE last. Lives off for the run; the save (boosters) put back at the end.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var mChip = tG.GetMethod("Chip", BF, null, new[] { typeof(string) }, null); var mTap = tG.GetMethod("Tap", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var mRet = tG.GetMethod("RetDefault", BF); var fArmed = tG.GetField("armed", BF); var fRig = tG.GetField("rig", BF); var fSwinging = tG.GetField("swinging", BF);
var fTh = tG.GetField("ballTh", BF);
if (fGame == null || mChip == null || mTap == null || mRet == null || fArmed == null || fRig == null || fSwinging == null) return "a private member was renamed";
var fBwr = typeof(CityBlast.Fx).GetField("ballWorldRadius", BF);
string outp = "/tmp/cbm/u334.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
bool livesOn0 = CityBlast.LivesConfig.On; CityBlast.LivesConfig.On = false;
// U-348: a job line "set <Name>=<value> ..." sets public static fields of CityBlast.Game (float, int or bool: BallHeavyMax,
// BallHeavyDentK, BallSpareColumns, BallDmg, BallHeavyHp, BallLoosenR ...) for the jobs after it; all put back at the end
var knob0 = new Dictionary<System.Reflection.FieldInfo, object>();
System.Action restore = () => { foreach (var kv in knob0) kv.Key.SetValue(null, kv.Value);
  CityBlast.LivesConfig.On = livesOn0; PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
// ---- Game view size (as u319.cs)
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", BF).GetValue(sizes, null); var tGr = grp.GetType();
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", BF); int gi0 = (int)pSel.GetValue(gv, null);
System.Action<int, int> setSize = (w, h) => {
  int cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null), gi = -1;
  for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == w && (int)tS.GetProperty("height").GetValue(z, null) == h) { gi = i; break; } }
  if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { System.Activator.CreateInstance(tS, new object[] { System.Enum.Parse(tT, "FixedResolution"), w, h, "u334 " + w + "x" + h }) }); gi = cnt; }
  pSel.SetValue(gv, gi, null); gv.Repaint(); };
System.Action sizeBack = () => { pSel.SetValue(gv, gi0, null); gv.Repaint(); };
var jobs = new List<string>();
foreach (var ln in System.IO.File.ReadAllLines("/tmp/cbm/u334-jobs.txt")) if (ln.Trim().Length > 0) jobs.Add(ln.Trim());
var IC = System.Globalization.CultureInfo.InvariantCulture;
System.Func<string, string> setKnobs = spec => {
  string res = "";
  foreach (var kvs in spec.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries))
  {
    var eq = kvs.Split('='); var fi = eq.Length == 2 ? tG.GetField(eq[0], System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static) : null;
    if (fi == null || fi.IsLiteral || fi.IsInitOnly) { res += " " + kvs + ":UNKNOWN"; continue; }
    if (!knob0.ContainsKey(fi)) knob0[fi] = fi.GetValue(null);
    object v = fi.FieldType == typeof(float) ? (object)float.Parse(eq[1], IC) : fi.FieldType == typeof(int) ? (object)int.Parse(eq[1], IC)
      : fi.FieldType == typeof(bool) ? (object)(eq[1] == "1" || eq[1].ToLowerInvariant() == "true") : null;
    if (v == null) { res += " " + kvs + ":TYPE " + fi.FieldType.Name; continue; }
    fi.SetValue(null, v); res += " " + eq[0] + "=" + System.Convert.ToString(fi.GetValue(null), IC);
  }
  return res; };
// the U-334 / U-348 knobs as they are now, on every result line
System.Func<string> knobs = () => "HeavyMax " + CityBlast.Game.BallHeavyMax + " DentK " + CityBlast.Game.BallHeavyDentK.ToString("0.00", IC) + " SpareCol " + (CityBlast.Game.BallSpareColumns ? 1 : 0)
  + " Dmg " + CityBlast.Game.BallDmg.ToString("0", IC);
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<float, string> P = x => x.ToString("0.0", IC);
int k = 0, stage = 0, sw = 0, lastFrame = -1, frames = 0, onFrames = 0, shotN = 0; double t0 = 0, tSwing = 0; bool at2 = false, at6 = false;
float yaw0 = 0f;
string log = ""; float minTop = 99f, minTop3d = 99f, ballPct = 0f, ballLowY = 1e9f, retPct = 0f;
var hp0 = new Dictionary<CityBlast.Member, float>();
// what the swing struck: broken (x) and dented (d) parts by kind, rc = the concrete spine (Sim.IsRC), with the highest full hp
System.Func<string> probe = () => {
  var kx = new SortedDictionary<string, int>(); var kd = new SortedDictionary<string, int>(); float hx = 0f, hd = 0f;
  foreach (var kv in hp0) { var m = kv.Key; string key = m.def.key ?? "", bond = m.def.bond ?? "";
    string c = (bond == "core" || key == "core" || key == "rc" || key.StartsWith("hard7")) ? "rc" : m.def.glass ? "gl" : bond == "steel" ? "st"
      : (key.StartsWith("w") || key.Contains("wood") || key.Contains("timber") || key == "g7roofL" || key == "mdW") ? "tb" : (bond == "masonry" || key.Contains("brick") || key == "bk") ? "ms" : "ot";
    float full = m.d != null && m.d.hp > 0f ? m.d.hp : kv.Value; int v;
    if (m.dead) { kx.TryGetValue(c, out v); kx[c] = v + 1; hx = Mathf.Max(hx, full); }
    else if (m.hp < kv.Value - 1f) { kd.TryGetValue(c, out v); kd[c] = v + 1; hd = Mathf.Max(hd, full); } }
  string r = " [x"; foreach (var e in kx) r += " " + e.Key + ":" + e.Value; r += " hp<=" + hx.ToString("0", IC) + " | d";
  foreach (var e in kd) r += " " + e.Key + ":" + e.Value; return r + " hp<=" + hd.ToString("0", IC) + "]"; };
float[] shotAt = { -55f, -25f, 0f, 25f, 55f, 150f };   // th (deg) along the arc; 100..200 = the pull-up (Game.ballTh)
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
    if (!EditorApplication.isPlaying) { restore(); sizeBack(); EditorApplication.update -= cb; return; }
    EditorApplication.isPaused = false;
    if (k >= jobs.Count) { CityBlast.App.I.GoHome(0, true, true); restore(); sizeBack(); W("DONE"); EditorApplication.update -= cb; return; }
    if (stage == 0 && jobs[k].StartsWith("set ")) { W(jobs[k] + " |" + setKnobs(jobs[k].Substring(4))); k++; return; }   // U-348
    var pr = jobs[k].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
    int pos = int.Parse(pr[0]); int rot = int.Parse(pr[1]); float zoom = float.Parse(pr[2], IC); string shot = pr[3];
    string wh = pr.Length > 4 ? pr[4] : "-"; int nSw = pr.Length > 5 ? int.Parse(pr[5]) : 2;
    if (stage == 0) {
      if (wh != "-") { var xy = wh.Split('x'); setSize(int.Parse(xy[0]), int.Parse(xy[1])); }
      CityBlast.App.I.PlayLevel(pos - 1, true, true); t0 = now(); stage = 1; sw = 0; log = ""; at2 = false; at6 = false;
      minTop = minTop3d = 99f; frames = onFrames = 0; ballPct = 0f; retPct = 0f; ballLowY = 1e9f; shotN = 0; return; }
    var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
    if (g == null || g.levelIdx != pos - 1 || g.L == null) { if (now() - t0 > 60) { W(jobs[k] + " NOLOAD"); k++; stage = 0; } return; }
    var cam = Camera.main;
    if (stage == 1) {   // settle, then turn / zoom
      if (g.phase != CityBlast.Game.Phase.Plan || now() - t0 < 2.5) { if (now() - t0 > 45) { W(jobs[k] + " NOPLAN"); k++; stage = 0; } return; }
      if (mEnd != null) mEnd.Invoke(g, null);
      var rig = fRig.GetValue(g) as CityBlast.CameraRig; yaw0 = cam.transform.eulerAngles.y;
      if (rot != 0) { var p0 = new Vector2(cam.pixelWidth * 0.5f, cam.pixelHeight * 0.5f); var p1 = p0 + new Vector2(cam.pixelWidth * 0.3f * Mathf.Sign(rot), 0f);
        rig.DragBegin(p0); rig.DragMove(p0 + (p1 - p0) * 0.5f); rig.DragMove(p1); rig.DragEnd(p1); }
      if (zoom != 0f) rig.Wheel(zoom);
      t0 = now(); stage = 2; return; }
    if (stage == 2) {   // arm the Ball once the view has settled (after a swing: 6 s, with the score at 2 s and 6 s)
      double wait = sw == 0 ? (rot != 0 || zoom != 0f ? 1.8 : 0.3) : 6.0;
      if (sw > 0 && !at2 && now() - t0 >= 2.0) { at2 = true; log += " @2s " + P(g.sim.Score() * 100f); }
      if (now() - t0 < wait) return;
      if (sw > 0 && !at6) { at6 = true; log += " @6s " + P(g.sim.Score() * 100f); }
      if (g.phase != CityBlast.Game.Phase.Plan) { if (now() - t0 > 25) { log += " phase " + g.phase; stage = 5; } return; }
      if (sw >= nSw) { stage = 5; return; }
      if (sw == 0) log += " s0 " + P(g.sim.Score() * 100f) + (rot != 0 ? " yaw " + P(Mathf.DeltaAngle(yaw0, cam.transform.eulerAngles.y)) : "") + (wh != "-" ? " " + cam.pixelWidth + "x" + cam.pixelHeight : "");
      if ((string)fArmed.GetValue(g) != "wreck") { CityBlast.Boosters.Add("wreck", 1); mChip.Invoke(g, new object[] { "wreck" }); }
      t0 = now(); stage = 3; return; }
    if (stage == 3) {   // the reticle is up: its width, then the tap at the default aim
      if (now() - t0 < 0.35) return;
      var ret = GameObject.Find("bRet");
      if (ret != null) { var rt = ret.GetComponent<RectTransform>(); var cs = new Vector3[4]; rt.GetWorldCorners(cs);
        var ca = RectTransformUtility.WorldToScreenPoint(null, cs[0]); var cb2 = RectTransformUtility.WorldToScreenPoint(null, cs[2]); retPct = Mathf.Abs(cb2.x - ca.x) / cam.pixelWidth * 100f; }
      var aim = (Vector3)mRet.Invoke(g, null); var sp = cam.WorldToScreenPoint(aim);
      hp0.Clear(); foreach (var b in g.sim.blocks) if (!b.dead && !b.anchor && !b.keep && b.rb != null) hp0[b] = b.hp;
      mTap.Invoke(g, new object[] { new Vector2(sp.x, sp.y) }); sw++; tSwing = now(); stage = 4; lastFrame = Time.frameCount; at2 = false; at6 = false; ballLowY = 1e9f;
      log += " | sw" + sw + " aimY " + P(aim.y);
      return; }
    if (stage == 4) {   // the swing, every new frame
      bool sg = (bool)fSwinging.GetValue(g);
      if (Time.frameCount != lastFrame) {
        lastFrame = Time.frameCount;
        Transform chain = null, ball = null;
        for (int i = g.transform.childCount - 1; i >= 0; i--) { var ch = g.transform.GetChild(i);
          if (ch.name == "BallChain") chain = ch; else if (ch.name == "Sphere" && ch.localScale.x >= 1.4f && ch.localScale.x <= 3.5f) ball = ch; }
        if (chain != null && ball != null) {
          frames++;
          var lr = chain.GetComponent<LineRenderer>(); var v = cam.WorldToViewportPoint(lr.GetPosition(0));
          float vy = v.z > 0f ? v.y : 99f; if (vy < minTop) minTop = vy; if (vy <= 1.0f) onFrames++;
          var c3 = CityBlast.Fx.I != null ? CityBlast.Fx.I.transform.Find("u223_ball_chain3d") : null;
          if (c3 != null && c3.gameObject.activeSelf) { var mf = c3.GetComponent<MeshFilter>();
            float len = mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds.max.y : 1f;
            var v3 = cam.WorldToViewportPoint(c3.position + c3.rotation * (Vector3.up * len * c3.localScale.y)); float y3 = v3.z > 0f ? v3.y : 99f; if (y3 < minTop3d) minTop3d = y3; }
          var bp = ball.position;
          if (bp.y < ballLowY) { ballLowY = bp.y; float r = fBwr != null && CityBlast.Fx.I != null ? (float)fBwr.GetValue(CityBlast.Fx.I) : 2.18f;
            var a = cam.WorldToScreenPoint(bp - cam.transform.right * r); var b = cam.WorldToScreenPoint(bp + cam.transform.right * r); ballPct = Mathf.Abs(b.x - a.x) / cam.pixelWidth * 100f; }
          if (shot != "-" && sw == 1 && fTh != null && shotN < shotAt.Length) {
            float th = (float)fTh.GetValue(g);
            if (th >= shotAt[shotN] && th > -900f) { ScreenCapture.CaptureScreenshot("/tmp/cbm/u334-" + shot + "-" + (shotN + 1) + ".png"); log += " shot" + (shotN + 1) + "@" + P(th); shotN++; }
          }
        }
      }
      if (!sg && now() - tSwing > 0.5) { log += " kills " + g.lastBallKills + " e " + g.lastBallEnergy.ToString("0.00", IC) + probe(); t0 = now(); stage = 2; }
      else if (now() - tSwing > 40) { log += " SWINGTIMEOUT"; stage = 5; }
      return; }
    if (stage == 5) {
      W(jobs[k] + " [" + knobs() + "] |" + log + " || chainTop min " + minTop.ToString("0.00", IC) + " 3d " + minTop3d.ToString("0.00", IC) + " onScreen " + onFrames + "/" + frames
        + " ball " + P(ballPct) + "% ret " + P(retPct) + "% final " + P(g.sim.Score() * 100f));
      k++; stage = 0; }
  } catch (System.Exception e) { W("ERR " + e); restore(); sizeBack(); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count;
