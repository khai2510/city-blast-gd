// U-121a pairs: the BODY of an MCP execute_code call (Play mode, no other bench running). Not in Assets, Unity never compiles it.
// Quality level 2 (what the phones run), L2 and L14 opening view with 4 TNT, at 1179x2556 and 1320x2868: "truoc" = that level's own values (no MSAA, aniso per texture,
// lodBias 0.7), "sau" = what App sets. Same frame, same camera. Full PNGs in /tmp/cbm/crisp/; crop them 1:1 for the repo. Result: /tmp/cbm/crisp.txt, last line DONE or ERR.
// Quality level, its values and the Game view size are put back.
Application.runInBackground = true;
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
string dir = "/tmp/cbm/crisp/", log = "/tmp/cbm/crisp.txt"; System.IO.Directory.CreateDirectory(dir); System.IO.File.WriteAllText(log, "");
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", F).GetValue(sizes, null); var tGr = grp.GetType();
System.Func<int, int, int> size = (w, h) => { int cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null);
  for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == w && (int)tS.GetProperty("height").GetValue(z, null) == h) return i; }
  tGr.GetMethod("AddCustomSize").Invoke(grp, new object[] { System.Activator.CreateInstance(tS, new object[] { System.Enum.Parse(tT, "FixedResolution"), w, h, "iPhone " + w + "x" + h }) }); return cnt; };
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", F); int gi0 = (int)pSel.GetValue(gv, null);
int q0 = QualitySettings.GetQualityLevel(), aa0 = QualitySettings.antiAliasing; var an0 = QualitySettings.anisotropicFiltering; float lod0 = QualitySettings.lodBias;
var fGame = typeof(CityBlast.App).GetField("game", F);
int[] W = { 1179, 1320 }, H = { 2556, 2868 }, LV = { 2, 14 }; int k = 0, stage = 0; double t0 = 0; System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Action back = () => { QualitySettings.SetQualityLevel(q0, true); QualitySettings.antiAliasing = aa0; QualitySettings.anisotropicFiltering = an0; QualitySettings.lodBias = lod0; pSel.SetValue(gv, gi0, null); };
EditorApplication.CallbackFunction cb = null;
cb = () => { try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; back(); return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (k >= 8) { back(); System.IO.File.AppendAllText(log, "DONE\n"); EditorApplication.update -= cb; return; }
  int lv = LV[k / 4], s = (k / 2) % 2; bool after = k % 2 == 1; string f = "L" + lv + "-" + W[s] + "x" + H[s] + (after ? "-sau" : "-truoc");
  if (stage == 0) { pSel.SetValue(gv, size(W[s], H[s]), null); if (k % 2 == 0) CityBlast.App.I.PlayLevel(lv - 1, true, true); t0 = now(); stage = 1; return; }
  if (stage == 1) { if (now() - t0 < (k % 2 == 0 ? 5 : 0.3)) return;
    var g = fGame.GetValue(CityBlast.App.I) as CityBlast.Game; if (g == null || g.levelIdx != lv - 1 || g.phase != CityBlast.Game.Phase.Plan) return;
    if (k % 2 == 0) { typeof(CityBlast.Game).GetMethod("EndTutor", F).Invoke(g, null); int put = 0; foreach (var kv in g.L.plan) { var m = g.sim.blocks[kv.Key]; var v = kv.Value - m.P; v.y = 0;
      if (put < 4 && (bool)typeof(CityBlast.Game).GetMethod("Place", F).Invoke(g, new object[] { m, kv.Value, v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward })) put++; } }
    QualitySettings.SetQualityLevel(2, true); QualitySettings.antiAliasing = after ? 4 : 0; QualitySettings.anisotropicFiltering = after ? AnisotropicFiltering.ForceEnable : AnisotropicFiltering.Enable; QualitySettings.lodBias = after ? 1.5f : 0.7f;
    t0 = now(); stage = 2; return; }
  if (stage == 2) { if (now() - t0 < 1) return; ScreenCapture.CaptureScreenshot(dir + f + ".png");
    System.IO.File.AppendAllText(log, f + " aa " + QualitySettings.antiAliasing + " aniso " + QualitySettings.anisotropicFiltering + " lod " + QualitySettings.lodBias + "\n"); t0 = now(); stage = 3; return; }
  if (now() - t0 > 1) { k++; stage = 0; }
} catch (System.Exception e) { System.IO.File.AppendAllText(log, "ERR " + e + "\n"); EditorApplication.update -= cb; back(); } };
EditorApplication.update += cb; return "on";
