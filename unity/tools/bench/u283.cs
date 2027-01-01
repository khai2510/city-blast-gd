// U-283 (a booster picked on the pre-level card is armed when the level opens?): the BODY of an MCP execute_code call
// (Play mode, after App started, Home on screen). Not in Assets. Jobs: L24 Hard + Ball ("24:wreck"; U-318: L14 is Normal now, no pick card), L20 Boss + Net ("20:net").
// Each job: give 2 uses of the booster (bseen 1), App.PlayLevel(lv-1) WITH the pick card, tap tile "t-<key>", tap "play",
// then log Game.armed / paid / ballSwings / netOn, Hud.chipLive, the dock line (placeHintT text + active), phase and
// Boosters.Stock on the FIRST frame the new Game exists, on its first Plan frame and 2 s later (+ a screenshot at each).
// wreck: swing twice by Game.Tap on a standing part (one Stock use spent, armed null after the 2nd swing).
// net: one TNT on plan[0] + Blast (paid net 1 -> 0, Stock unchanged, dome up).
// The real save (PlayerPrefs string + Save.D) is put back at the end. Writes /tmp/cbm/u283.txt ("DONE" last line).
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game); var tH = typeof(CityBlast.Hud);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var fArmed = tG.GetField("armed", BF); var fPaid = tG.GetField("paid", BF); var fSw = tG.GetField("ballSwings", BF);
var fNet = tG.GetField("netOn", BF); var fSwinging = tG.GetField("swinging", BF); var mTap = tG.GetMethod("Tap", BF);
var mPlace = tG.GetMethod("Place", BF); var mBlast = tG.GetMethod("Blast", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var fLive = tH.GetField("chipLive", BF); var fHint = tH.GetField("placeHintT", BF); var fHintR = tH.GetField("placeHintR", BF);
string outp = "/tmp/cbm/u283.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
var jobs = new List<string> { "24:wreck", "20:net" };
int k = 0, stage = 0, swings = 0, stock0 = 0; double t0 = 0, tPlan = 0; bool sawFirst = false, sawPlan = false, saw2 = false;
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
System.Func<string, UnityEngine.UI.Button> btn = n => { foreach (var b in UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Button>(FindObjectsSortMode.None)) if (b.name == n && b.gameObject.activeInHierarchy && b.interactable) return b; return null; };
System.Func<CityBlast.Game, string, string> snap = (g, key) => {
  var paid = fPaid.GetValue(g) as Dictionary<string,int>; int pc = 0; if (paid != null) paid.TryGetValue(key, out pc);
  var live = fLive.GetValue(CityBlast.Hud.I) as HashSet<string>; var ht = fHint.GetValue(CityBlast.Hud.I) as UnityEngine.UI.Text; var hr = fHintR.GetValue(CityBlast.Hud.I) as RectTransform;
  return "phase=" + g.phase + " armed=" + (fArmed.GetValue(g) ?? "null") + " paid." + key + "=" + pc + " swings=" + fSw.GetValue(g) + " netOn=" + fNet.GetValue(g)
    + " Stock=" + CityBlast.Boosters.Stock(key) + " (start " + stock0 + ") chipLive=[" + (live == null ? "-" : string.Join(",", new List<string>(live).ToArray())) + "]"
    + " hint=\"" + (ht == null ? "-" : ht.text) + "\" hintOn=" + (hr != null && hr.gameObject.activeInHierarchy) + " dockMoment=" + CityBlast.Moment.ActiveDockHint
    + " tutor=" + (CityBlast.UI.root != null && CityBlast.UI.root.Find("tutor") != null) + " flash=" + (GameObject.Find("sceneTransition") != null); };
System.Func<CityBlast.Game, CityBlast.Member> target = g => { CityBlast.Member best = null; float bd = 1e9f;
  foreach (var b in g.sim.blocks) { if (b.anchor || b.keep || b.prop || b.dead || b.rb == null || !g.sim.Standing(b)) continue;
    var s = Camera.main.WorldToScreenPoint(b.P); if (s.z <= 0) continue; float d = Vector2.Distance(new Vector2(s.x, s.y), new Vector2(Screen.width * 0.5f, Screen.height * 0.45f)); if (d < bd) { bd = d; best = b; } }
  return best; };
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= jobs.Count) {
    PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0);
    CityBlast.App.I.GoHome(0, true); W("DONE"); EditorApplication.update -= cb; return; }
  var pr = jobs[k].Split(':'); int lv = int.Parse(pr[0]); string key = pr[1];
  if (stage == 0) {
    CityBlast.SaveData.Set(CityBlast.Save.D.bseen, key, 1); CityBlast.SaveData.Set(CityBlast.Save.D.bst, key, 2); CityBlast.Save.Write();
    stock0 = CityBlast.Boosters.Stock(key); sawFirst = sawPlan = saw2 = false; swings = 0;
    CityBlast.App.I.PlayLevel(lv - 1); t0 = now(); stage = 1; W("== L" + lv + " pick " + key + " (stock " + stock0 + ")"); return; }
  if (stage == 1) { var b = btn("t-" + key); if (b == null) { if (now() - t0 > 15) { W("NO TILE t-" + key); k++; stage = 0; } return; }
    b.onClick.Invoke(); t0 = now(); stage = 2; return; }
  if (stage == 2) { if (now() - t0 < 0.4) return; var p = btn("play"); if (p == null) { if (now() - t0 > 10) { W("NO PLAY"); k++; stage = 0; } return; }
    ScreenCapture.CaptureScreenshot("/tmp/cbm/u283-" + lv + "-0card.png"); p.onClick.Invoke(); t0 = now(); stage = 3; return; }
  var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
  if (g == null || g.levelIdx != lv - 1 || g.sim == null) { if (now() - t0 > 30) { W("NOLOAD"); k++; stage = 0; } return; }
  if (stage == 3) {
    if (!sawFirst) { sawFirst = true; W("first frame  " + snap(g, key)); ScreenCapture.CaptureScreenshot("/tmp/cbm/u283-" + lv + "-1first.png"); return; }
    if (!sawPlan) { if (g.phase != CityBlast.Game.Phase.Plan) return; sawPlan = true; tPlan = now(); W("first Plan   " + snap(g, key)); ScreenCapture.CaptureScreenshot("/tmp/cbm/u283-" + lv + "-2plan.png"); return; }
    if (!saw2) { if (now() - tPlan < 2.0) return; saw2 = true; W("Plan + 2 s   " + snap(g, key)); ScreenCapture.CaptureScreenshot("/tmp/cbm/u283-" + lv + "-3plus2s.png"); t0 = now(); stage = 4; }
    return; }
  if (stage == 4) {
    if (key == "wreck") {
      if (swings >= 2) { if (now() - t0 > 20 || (g.phase == CityBlast.Game.Phase.Plan && !(bool)fSwinging.GetValue(g)) || g.phase == CityBlast.Game.Phase.Done) {
          W("after 2 swings " + snap(g, key) + "  -> spent " + (stock0 - CityBlast.Boosters.Stock(key)) + " (want 1), armed null wanted"); k++; stage = 0; } return; }
      if (g.phase != CityBlast.Game.Phase.Plan || (bool)fSwinging.GetValue(g)) { if (now() - t0 > 30) { W("SWING TIMEOUT"); k++; stage = 0; } return; }
      if (swings == 1 && now() - t0 < 0.5) return;
      var m = target(g); if (m == null) { W("no target"); k++; stage = 0; return; }
      var s = Camera.main.WorldToScreenPoint(m.P); mTap.Invoke(g, new object[] { new Vector2(s.x, s.y) }); swings++;
      W("swing " + swings + "     " + snap(g, key)); ScreenCapture.CaptureScreenshot("/tmp/cbm/u283-" + lv + "-4swing" + swings + ".png"); t0 = now(); return; }
    // net: one TNT on the solution's first spot, then BLAST
    if (mEnd != null) mEnd.Invoke(g, null);
    var kv = g.L.plan[0]; var h = g.sim.blocks[kv.Key]; var n = kv.Value - h.P; n.y = 0;
    bool ok = (bool)mPlace.Invoke(g, new object[] { h, kv.Value, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward });
    W("placed " + ok + "   " + snap(g, key)); mBlast.Invoke(g, null); t0 = now(); stage = 5; return; }
  if (stage == 5) { if (now() - t0 < 1.5) return;
    W("after BLAST  " + snap(g, key) + " dome=" + g.sim.KeepShield + "  -> spent " + (stock0 - CityBlast.Boosters.Stock(key)) + " (want 1)");
    ScreenCapture.CaptureScreenshot("/tmp/cbm/u283-" + lv + "-5blast.png"); k++; stage = 0; return; }
  } catch (System.Exception e) { W("ERR " + e); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on " + jobs.Count + " -> " + outp;
