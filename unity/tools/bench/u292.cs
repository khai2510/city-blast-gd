// U-292 (L1-L3 tutorial, one lesson at a time): the BODY of an MCP execute_code call (Play mode, App started, Home on screen).
// Game view -> 1080x1920. Fresh tutorial marks (t2l1/t2l2/t2dbl/rotate/tipL1-3 removed), then:
//  L1: tap the ring (TNT 1) -> "One more TNT!" ring: screen distance to TNT 1 in pt (want >= 60) -> double tap TNT 1 (want: no fire)
//      -> tap the ring (TNT 2) -> BLAST -> win?
//  L2: top tip shown on the first try? (want no) -> Lose -> retry: tip shown? (want yes)
//  L3: wait for "Swipe to Turn" -> place a TNT -> next frame: "moment" gone? tutor boxed? (+ screenshots)
// Save put back at the end. Writes /tmp/cbm/u292.txt ("DONE" last line), shots /tmp/cbm/u292-*.png.
Application.runInBackground = true;
var F = System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static;
int W = 1080, H = 1920;
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", F).GetValue(sizes, null); var tGr = grp.GetType(); int gi = -1, cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null);
for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == W && (int)tS.GetProperty("height").GetValue(z, null) == H) { gi = i; break; } }
if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { System.Activator.CreateInstance(tS, new object[] { System.Enum.Parse(tT, "FixedResolution"), W, H, "Phone 1080x1920" }) }); gi = cnt; }
var gv = EditorWindow.GetWindow(tGV); tGV.GetProperty("selectedSizeIndex", F).SetValue(gv, gi, null);

var tG = typeof(CityBlast.Game); var fGame = typeof(CityBlast.App).GetField("game", F);
var fTutor = tG.GetField("tutor", F); var fStep = tG.GetField("lessonStep", F); var fCharges = tG.GetField("charges", F); var fMoment = tG.GetField("moment", F);
var mTap = tG.GetMethod("Tap", F); var mBlast = tG.GetMethod("Blast", F); var mLose = tG.GetMethod("Lose", F);
var fTip = typeof(CityBlast.Hud).GetField("tip", F);
string outp = "/tmp/cbm/u292.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.Action<string> Wr = s => System.IO.File.AppendAllText(outp, s + "\n");
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Action<string> shot = n => ScreenCapture.CaptureScreenshot("/tmp/cbm/u292-" + n + ".png");
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Func<CityBlast.Game, Vector2?> tutorAt = g => { var t = fTutor.GetValue(g) as CityBlast.Tutor; return t != null && t.target != null ? t.target() : null; };
System.Func<CityBlast.Game, List<Vector2>> tnts = g => { var l = new List<Vector2>(); foreach (var c in (System.Collections.IList)fCharges.GetValue(g)) { var ct = c.GetType(); if (!(bool)ct.GetField("fired").GetValue(c)) { var w = (Vector3)ct.GetField("world").GetValue(c); var s = Camera.main.WorldToScreenPoint(w); l.Add(new Vector2(s.x, s.y)); } } return l; };
System.Func<bool> tipOn = () => { var r = fTip.GetValue(CityBlast.Hud.I) as Component; return r != null && r.gameObject.activeInHierarchy; };
System.Action fresh = () => {
  CityBlast.Save.D.intro.RemoveAll(m => m.id == "t2l1" || m.id == "t2l2" || m.id == "t2dbl" || m.id == "rotate" || m.id.StartsWith("tipL"));
  if (CityBlast.Save.D.level < 3) CityBlast.Save.D.level = 3; CityBlast.Save.Write(); };
int stage = 0; double t0 = now(); Vector2 first = Vector2.zero;
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  var g = game(); double dt = now() - t0;
  System.Action<int> next = s => { stage = s; t0 = now(); };
  System.Func<int, bool> inPlan = idx => g != null && g.levelIdx == idx && g.sim != null && g.phase == CityBlast.Game.Phase.Plan;
  switch (stage) {
  case 0: if (dt < 1.0) return; fresh(); CityBlast.App.I.PlayLevel(0); Wr("== L1 (scale " + CityBlast.UI.Scale + ", " + Screen.width + "x" + Screen.height + ")"); next(1); return;
  case 1: { if (!inPlan(0)) { if (dt > 30) { Wr("L1 NOLOAD"); next(10); } return; } var p = tutorAt(g); if (!p.HasValue) { if (dt > 10) { Wr("L1 no tutor"); next(10); } return; }
    if (dt < 1.0) return; shot("L1-0"); mTap.Invoke(g, new object[] { p.Value }); next(2); return; }
  case 2: { if (dt < 0.5) return; var l = tnts(g); var p = tutorAt(g);
    if (l.Count != 1 || !p.HasValue) { Wr("L1 after tap 1: tnt " + l.Count + " tutor " + p); next(10); return; }
    first = l[0]; float d = Vector2.Distance(p.Value, first) / CityBlast.UI.Scale;
    Wr("L1 step " + fStep.GetValue(g) + " 'One more TNT!' ring at " + p.Value + " TNT1 at " + first + " -> " + d.ToString("0.0") + " pt (want >= 60)");
    shot("L1-1-onemore"); next(3); return; }
  case 3: if (dt < 0.6) return; mTap.Invoke(g, new object[] { first }); next(4); return;
  case 4: if (dt < 0.12) return; mTap.Invoke(g, new object[] { first }); next(5); return;
  case 5: { if (dt < 0.4) return; Wr("L1 double tap on TNT1: phase " + g.phase + " live TNT " + tnts(g).Count + " (want Plan, 1)");
    var p = tutorAt(g); if (p.HasValue) mTap.Invoke(g, new object[] { p.Value }); next(6); return; }
  case 6: { if (dt < 0.6) return; Wr("L1 after tap on ring: live TNT " + tnts(g).Count + " step " + fStep.GetValue(g) + " (want 2, 3)"); shot("L1-2-blast"); mBlast.Invoke(g, null); next(7); return; }
  case 7: if (g.phase != CityBlast.Game.Phase.Done && dt < 25) return; Wr("L1 result phase " + g.phase + " pct " + ((float)tG.GetField("pct", F).GetValue(g)).ToString("0.0") + " (win >= 85)"); next(10); return;
  case 10: if (dt < 1.5) return; CityBlast.App.I.PlayLevel(1); Wr("== L2"); next(11); return;
  case 11: if (!inPlan(1)) { if (dt > 30) { Wr("L2 NOLOAD"); next(20); } return; } if (dt < 1.5) return;
    Wr("L2 try 1: tip shown " + tipOn() + " (want False)"); shot("L2-0-try1"); mLose.Invoke(g, new object[] { null }); next(12); return;
  case 12: if (dt < 1.5) return; CityBlast.App.I.PlayLevel(1); next(13); return;
  case 13: if (!inPlan(1)) { if (dt > 30) { Wr("L2 NOLOAD 2"); next(20); } return; } if (dt < 1.5) return;
    Wr("L2 try 2 (after a loss): tip shown " + tipOn() + " (want True)"); shot("L2-1-try2"); next(20); return;
  case 20: if (dt < 1.0) return; CityBlast.App.I.PlayLevel(2); Wr("== L3"); next(21); return;
  case 21: { if (!inPlan(2)) { if (dt > 30) { Wr("L3 NOLOAD"); next(30); } return; } var mo = fMoment.GetValue(g) as Component;
    if (mo == null && dt < 6) return; Wr("L3 swipe moment up: " + (mo != null)); shot("L3-0-swipe");
    var kv = g.L.plan[0]; var s = Camera.main.WorldToScreenPoint(kv.Value); mTap.Invoke(g, new object[] { new Vector2(s.x, s.y) }); next(22); return; }
  case 22: { if (dt < 0.05) return; var t = fTutor.GetValue(g) as CityBlast.Tutor;
    Wr("L3 next frame: live TNT " + tnts(g).Count + " moment field " + (fMoment.GetValue(g) != null) + " moment objects " + UnityEngine.Object.FindObjectsByType<CityBlast.Moment>(FindObjectsSortMode.None).Length
      + " tutor " + (t != null) + " box " + (t != null && t.transform.Find("box") != null)); next(23); return; }
  case 23: { if (dt < 0.6) return; shot("L3-1-dbl"); var t = fTutor.GetValue(g) as CityBlast.Tutor; var bx = t != null ? t.transform.Find("box") as RectTransform : null;
    var lab = bx != null ? bx.GetComponentInChildren<UnityEngine.UI.Text>() : null;
    Wr("L3 +0.6 s: moment objects " + UnityEngine.Object.FindObjectsByType<CityBlast.Moment>(FindObjectsSortMode.None).Length + " box " + (bx != null ? bx.sizeDelta.ToString() : "-") + " text '" + (lab != null ? lab.text : "-") + "' size " + (lab != null ? lab.fontSize : 0) + " font " + (lab != null && lab.font != null ? lab.font.name : "-"));
    next(30); return; }
  case 30: if (dt < 1.0) return;
    PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0);
    CityBlast.App.I.GoHome(0, true); Wr("DONE"); EditorApplication.update -= cb; return;
  }
  } catch (System.Exception e) { Wr("ERR " + e); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "on -> " + outp;
