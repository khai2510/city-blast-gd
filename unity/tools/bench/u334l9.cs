// U-334 (build 01/01 22:0x): L9, the Ball lesson, still plays as scripted with the new Ball (as u135.cs steps 103-106): the
// unlock card, Claim, the forced chip tap, the reticle, then the swings of that Ball at the default aim. The BODY of an MCP
// execute_code call (Play mode, Home on screen), run with the reflection loader (memory: bench-loader-reflection). Not in Assets.
// C# 6. Writes /tmp/cbm/u334l9.txt (ok / FAIL lines, DONE last), pictures /tmp/cbm/u334l9-<n>.png. Lives off; the save put back.
Application.runInBackground = true;
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var fGame = typeof(CityBlast.App).GetField("game", F);
var fForcing = tG.GetField("forcing", F); var fArmed = tG.GetField("armed", F); var fSwinging = tG.GetField("swinging", F);
var mChipScr = tG.GetMethod("ChipScreen", F); var mForced = tG.GetMethod("ForcedTap", F); var mRet = tG.GetMethod("RetDefault", F); var mTap = tG.GetMethod("Tap", F);
if (fForcing == null || fArmed == null || fSwinging == null || mChipScr == null || mForced == null || mRet == null || mTap == null) return "a private member was renamed";
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
string outp = "/tmp/cbm/u334l9.txt"; System.IO.File.WriteAllText(outp, "");
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
int all = 0, bad = 0; System.Action<string, bool, string> check = (n, ok, got) => { all++; if (!ok) bad++; W((ok ? "ok   " : "FAIL ") + n + " | " + got); };
var IC = System.Globalization.CultureInfo.InvariantCulture;
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
bool livesOn0 = CityBlast.LivesConfig.On; CityBlast.LivesConfig.On = false;
System.Action restore = () => { CityBlast.LivesConfig.On = livesOn0; PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
System.Func<string, bool> up = n => CityBlast.UI.root != null && CityBlast.UI.root.Find(n) != null;
System.Func<string, string, bool> click = (screen, btn) => { var s = CityBlast.UI.root.Find(screen); if (s == null) return false;
  foreach (var b in s.GetComponentsInChildren<UnityEngine.UI.Button>()) if (b.name == btn) { b.onClick.Invoke(); return true; } return false; };
var tH = typeof(CityBlast.Hud);
System.Func<string> hint = () => { var r = tH.GetField("placeHintR", F).GetValue(CityBlast.Hud.I) as RectTransform; var t = tH.GetField("placeHintT", F).GetValue(CityBlast.Hud.I) as UnityEngine.UI.Text;
  return r != null && t != null && r.gameObject.activeInHierarchy ? "'" + t.text + "'" : "-"; };
// a player at L9 with every lesson done but the Ball's (u135.cs mk(8, 240, 0, "", "wreck"))
var d = new CityBlast.SaveData(); d.level = 8; d.coins = 240; d.tutv = CityBlast.Save.TUT_V;
foreach (var it in CityBlast.Intros.All) if (it.id != "wreck") { var m = d.Intro(it.id); m.c = m.f = 1; }
foreach (var id in new[] { "t2l1", "t2l2", "pre_wreck", "pre_net", "pre_sky" }) d.Intro(id).f = 1;
CityBlast.Save.D = d; CityBlast.Save.Write();
System.Func<double> now = () => EditorApplication.timeSinceStartup;
int stage = 0, sw = 0, frames = 0, onFrames = 0, lastFrame = -1, shotN = 0; double t0 = now(); float minTop = 99f, s0 = 0f; string log = ""; bool armedShot = false;
System.Action<string> shot = n => { shotN++; ScreenCapture.CaptureScreenshot("/tmp/cbm/u334l9-" + shotN + "-" + n + ".png"); };
EditorApplication.CallbackFunction cb = null;
System.Action finish = () => { check("the lesson is done", CityBlast.Save.D.Intro("wreck").c == 1 || CityBlast.Save.D.Intro("wreck").f == 1,
    "wreck intro c " + CityBlast.Save.D.Intro("wreck").c + " f " + CityBlast.Save.D.Intro("wreck").f);
  W(log.Trim()); CityBlast.App.I.GoHome(0, true, true); restore(); W((bad == 0 ? "OK " + all : "FAIL " + bad + "/" + all)); W("DONE"); EditorApplication.update -= cb; };
cb = () => {
  try {
    if (!EditorApplication.isPlaying) { restore(); EditorApplication.update -= cb; return; }
    EditorApplication.isPaused = false;
    var g = game();
    if (stage == 0) { CityBlast.App.I.PlayLevel(8); t0 = now(); stage = 1; return; }
    if (stage == 1) {   // the unlock card of the Ball
      if (!up("unlock")) { if (now() - t0 > 40) { check("the unlock card shows", false, "none after 40 s"); finish(); } return; }
      if (now() - t0 < 1.5) return;
      check("the unlock card shows", true, "L" + (g != null ? (g.levelIdx + 1).ToString() : "?")); shot("unlock");
      check("Claim is there", click("unlock", "claim"), "unlock/claim"); t0 = now(); stage = 2; return; }
    if (g == null) return;
    if (stage == 2) {   // the forced chip tap
      if (!(bool)fForcing.GetValue(g)) { if (now() - t0 > 15) { check("the chip tap is forced", false, "forcing false after 15 s, phase " + g.phase); finish(); } return; }
      if (now() - t0 < 0.8) return;
      check("the chip tap is forced", true, "hint " + hint()); shot("forced");
      var p = (Vector2)mChipScr.Invoke(g, new object[] { "wreck" }); mForced.Invoke(g, new object[] { "wreck", p }); t0 = now(); stage = 3; return; }
    if (stage == 3) {   // armed: the reticle, then a swing at the default aim
      if (now() - t0 < (sw == 0 ? 0.6 : 6.0)) return;
      if (g.phase != CityBlast.Game.Phase.Plan) {
        if (sw > 0 && g.phase == CityBlast.Game.Phase.Done && now() - t0 > 2.0) {   // the swings finished the level (L9 is before the 2-swing cap of L10+)
          check("after swing " + sw + ": Plan again or the level's end", true, "phase Done at " + (g.sim.Score() * 100f).ToString("0.0", IC) + " % (target " + (g.L.target * 100f).ToString("0", IC) + ")");
          shot("after"); finish(); return; }
        if (now() - t0 > 30) { check("after swing " + sw + ": Plan again or the level's end", false, "phase " + g.phase); finish(); } return; }
      string armed = (string)fArmed.GetValue(g);
      if (sw > 0) { log += " @6s " + (g.sim.Score() * 100f).ToString("0.0", IC); if (armed != "wreck" || sw >= 2) { check("the Ball is spent after its swings", armed != "wreck", "swings " + sw + " armed '" + armed + "' score " + (g.sim.Score() * 100f).ToString("0.0", IC)); shot("after"); finish(); return; } }
      if (sw == 0 && !armedShot) { check("the Ball is armed", armed == "wreck", "armed '" + armed + "' hint " + hint()); var ret = GameObject.Find("bRet"); check("the reticle is up", ret != null && ret.activeInHierarchy, ret != null ? "bRet" : "none");
        shot("armed"); s0 = g.sim.Score() * 100f; armedShot = true; t0 = now() - 0.3; return; }   // the picture before the tap (it is taken at the frame's end)
      var aim = (Vector3)mRet.Invoke(g, null); var sp = Camera.main.WorldToScreenPoint(aim);
      mTap.Invoke(g, new object[] { new Vector2(sp.x, sp.y) }); sw++; t0 = now(); stage = 4; log += " | sw" + sw; return; }
    if (stage == 4) {   // the swing
      bool sg = (bool)fSwinging.GetValue(g);
      if (sg && Time.frameCount != lastFrame) { lastFrame = Time.frameCount;
        var ch = g.transform.Find("BallChain"); if (ch != null) { var v = Camera.main.WorldToViewportPoint(ch.GetComponent<LineRenderer>().GetPosition(0)); float vy = v.z > 0f ? v.y : 99f; frames++; if (vy <= 1f) onFrames++; if (vy < minTop) minTop = vy; } }
      if (sw == 1 && sg && now() - t0 > 0.35 && shotN < 4) shot("swing");
      if (!sg && now() - t0 > 0.5) { log += " kills " + g.lastBallKills + " e " + g.lastBallEnergy.ToString("0.00", IC); if (sw == 1) check("swing 1 swings and strikes", g.lastBallKills > 0 || g.lastBallDents > 0, "kills " + g.lastBallKills + " dents shown " + g.lastBallDents + " (score " + s0.ToString("0.0", IC) + " before)");
        check("chain top above the screen, swing " + sw, onFrames == 0 && frames > 0, "min viewport y " + minTop.ToString("0.00", IC) + ", " + onFrames + "/" + frames + " frames at or under the top edge");
        frames = onFrames = 0; minTop = 99f; t0 = now(); stage = 3; }
      else if (now() - t0 > 40) { check("swing " + sw + " ends", false, "still swinging after 40 s"); finish(); }
      return; }
  } catch (System.Exception e) { W("ERR " + e); restore(); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on";
