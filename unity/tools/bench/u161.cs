// U-161 PA1 check: the BODY of an MCP execute_code call, started in EDIT mode (enters and leaves Play). Not in Assets.
// One Wrecking Ball (2 swings, 0 TNT), view q0, aimed where the DEFAULT reticle sits (RetDefault): L9 x3, L14 x3, L20 x3,
// and L20 "split" x3 (swing 1 at the default, swing 2 at the middle of the other tower). Logs what the reticle sits on,
// % after each swing and keep %. Real save swapped out and put back. Result /tmp/cbm/u161.txt, pictures /tmp/cbm/u161/.
if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "leave Play / wait for the compile first";
if (!EditorSettings.enterPlayModeOptionsEnabled || (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) == 0) return "needs Enter Play Mode without domain reload";
string KEY = CityBlast.Save.Key, dir = "/tmp/cbm/u161/", log = "/tmp/cbm/u161.txt", bak = "/tmp/cbm/uxtour-save.txt";
if (System.IO.File.Exists(bak)) return "a tour died half way: " + bak + " holds the real save. Put it back into PlayerPrefs " + KEY + ", delete the file, start again";
const int W = 1320, H = 2868, TOP = 186, BOT = 102;
var F = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;
System.IO.Directory.CreateDirectory(dir); foreach (var f in System.IO.Directory.GetFiles(dir)) System.IO.File.Delete(f);
System.IO.File.WriteAllText(log, "");
string orig = PlayerPrefs.GetString(KEY, ""); bool had = PlayerPrefs.HasKey(KEY); int q0 = QualitySettings.GetQualityLevel(); bool bg0 = Application.runInBackground;

// Game view -> 1320 x 2868
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", F).GetValue(sizes, null); var tGr = grp.GetType(); int gi = -1, cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null);
for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == W && (int)tS.GetProperty("height").GetValue(z, null) == H) { gi = i; break; } }
if (gi < 0) { tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { Activator.CreateInstance(tS, new object[] { Enum.Parse(tT, "FixedResolution"), W, H, "iPhone 1320x2868" }) }); gi = cnt; }
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", F); int gi0 = (int)pSel.GetValue(gv, null);

// ---- helpers (Play)
var tG = typeof(CityBlast.Game); var fGame = typeof(CityBlast.App).GetField("game", F); var fBusy = typeof(CityBlast.App).GetField("busy", F);
Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
Action<string, object[]> call = (m, a) => tG.GetMethod(m, F).Invoke(game(), a);
Action<string, object> put = (f, v) => tG.GetField(f, F).SetValue(game(), v);
Func<string, bool> up = n => CityBlast.UI.root != null && CityBlast.UI.root.Find(n) != null;
Action<string, string> click = (screen, btn) => { foreach (var b in CityBlast.UI.root.Find(screen).GetComponentsInChildren<UnityEngine.UI.Button>()) if (b.name == btn) { b.onClick.Invoke(); return; } throw new Exception("no button " + btn + " on " + screen); };
Action<string> drop = n => { var t = CityBlast.UI.root.Find(n); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); };
// a save: next level index, coins, stock of each opened booster, opened boosters; every lesson done except `lesson`
Func<int, int, int, string, string, CityBlast.SaveData> mk = (lv, coins, n, keys, lesson) => {
  var d = new CityBlast.SaveData(); d.level = lv; d.coins = coins; d.tutv = CityBlast.Save.TUT_V;
  foreach (var k in keys.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) { CityBlast.SaveData.Set(d.bseen, k, 1); CityBlast.SaveData.Set(d.bst, k, n); }
  foreach (var it in CityBlast.Intros.All) if (it.id != lesson) { var m = d.Intro(it.id); m.c = m.f = 1; }
  foreach (var id in new[] { "t2l1", "t2l2", "pre_wreck", "pre_net", "pre_sky" }) d.Intro(id).f = 1;
  return d; };
Action<CityBlast.SaveData> use = d => { CityBlast.Save.D = d; CityBlast.Save.Write(); };
Action<int> level = n => CityBlast.App.I.PlayLevel(n - 1, true, true);
Action<int, bool> place = (max, stack) => {   // the level's own spots, in order; stack: go round again until the stock is empty
  var g = game(); int c = g.L.plan.Count, done = 0; var fs = tG.GetField("stock", F);
  for (int i = 0; i < (stack ? 200 : c) && done < max && (int)fs.GetValue(g) > 0; i++) { var kv = g.L.plan[i % c]; var m = g.sim.blocks[kv.Key]; var v = kv.Value - m.P; v.y = 0;
    if ((bool)tG.GetMethod("Place", F).Invoke(g, new object[] { m, kv.Value, v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward })) done++; } };
Action<string> boost = key => { call("Chip", new object[] { key }); var g = game(); var kv = g.L.plan[0]; call("UseBoosterAt", new object[] { g.sim.blocks[kv.Key], kv.Value, (Vector2)Camera.main.WorldToScreenPoint(kv.Value) }); };
Action<string, float, int> lose = (why, p, coins) => { drop("lose"); CityBlast.Save.D.coins = coins; CityBlast.Hud.I.Coins(coins, true); put("pct", p); put("rescued", false); call("Lose", new object[] { why }); };
Func<bool> plan = () => game() != null && game().phase == CityBlast.Game.Phase.Plan;
Func<bool> idle = () => !(bool)fBusy.GetValue(CityBlast.App.I);

Action<string> say = s => System.IO.File.AppendAllText(log, s + "\n");
Func<float> score = () => game().sim.Score() * 100f;
var pk = tG.GetMethod("PickAt", F); var fRet = tG.GetField("retW", F);
Func<Vector2, string> onAt = s => { var a = new object[] { s, null, null, null }; if (!(bool)pk.Invoke(game(), a)) return "nothing"; var m = (CityBlast.Member)a[1]; return m.d.bid + "/" + m.d.key + (CityBlast.Sim.Breakable(m) ? "" : " STEEL") + (m.keep ? " KEEP" : "") + " y" + ((Vector3)a[2]).y.ToString("0.0"); };
Vector2 aim = Vector2.zero; string firstBid = "";
// the default reticle's screen point (RetStep has set retW once the Ball is armed)
Action aimDef = () => { var w = (Vector3?)fRet.GetValue(game()); if (!w.HasValue) throw new Exception("no reticle"); var s = Camera.main.WorldToScreenPoint(w.Value); aim = new Vector2(s.x, s.y); };
// the middle (0.4 H) of the tallest other building on screen, as a player would tap it
Action aimOther = () => { var g = game(); float best = 1e9f; float top = 0f; foreach (var m in g.sim.blocks) if (!m.anchor && !m.keep && !m.prop && !m.dead && m.d.bid != firstBid) top = Mathf.Max(top, m.P.y);
  for (int y = 25; y < 80; y++) for (int x = 20; x <= 80; x += 2) { var s = new Vector2(W * x / 100f, H * y / 100f); var a = new object[] { s, null, null, null }; if (!(bool)pk.Invoke(g, a)) continue; var m = (CityBlast.Member)a[1];
    if (m.keep || m.anchor || m.prop || m.d.bid == firstBid) continue; float d = Mathf.Abs(((Vector3)a[2]).y - top * 0.4f); if (d < best) { best = d; aim = s; } } };
Action tapAim = () => call("Tap", new object[] { aim });
Func<bool> still = () => !(bool)tG.GetField("swinging", F).GetValue(game()) && (game().phase == CityBlast.Game.Phase.Plan || game().phase == CityBlast.Game.Phase.Done);
var A = new List<Action>(); var C = new List<Func<bool>>(); var T = new List<float>(); var N = new List<string>();
Action<Action, Func<bool>, float, string> S = (a, c, t, n) => { A.Add(a); C.Add(c); T.Add(t); N.Add(n); };
S(null, () => CityBlast.App.I != null && CityBlast.Screens.I != null && CityBlast.Screens.I.HomeVisible && !up("studio"), 0.8f, null);
foreach (var run in new[] { "9 def 1", "9 def 2", "9 def 3", "14 def 1", "14 def 2", "14 def 3", "20 def 1", "20 def 2", "20 def 3", "20 split 1", "20 split 2", "20 split 3" }) {
  var pr = run.Split(' '); int l1 = int.Parse(pr[0]); bool split = pr[1] == "split"; string tag = "L" + l1 + "-" + pr[1] + pr[2]; bool shot = pr[2] == "1";
  S(() => { drop("cleared"); drop("lose"); drop("offerModal"); use(mk(Mathf.Max(l1 - 1, 9), 640, 2, l1 == 20 ? "wreck net" : "wreck", null)); level(l1); }, plan, 1.8f, null);
  S(() => call("Chip", new object[] { "wreck" }), null, 0.4f, shot && !split ? "a-" + tag + "-reticle" : null);
  S(() => { aimDef(); var a = new object[] { aim, null, null, null }; pk.Invoke(game(), a); firstBid = a[1] != null ? ((CityBlast.Member)a[1]).d.bid : "";
    say(tag + " start " + score().ToString("0.0") + " target " + (game().L.target * 100).ToString("0") + " | reticle " + (aim.x / W).ToString("0.00") + "," + (aim.y / H).ToString("0.00") + " on " + onAt(aim)); tapAim(); }, null, 0.3f, null);
  S(null, still, 1.0f, null);
  S(() => { say("  swing1 " + score().ToString("0.0") + " " + game().phase); if (plan() && split) aimOther(); }, null, 0.4f, null);
  S(() => { if (plan()) { if (!split) { var w = (Vector3?)fRet.GetValue(game()); if (w.HasValue) aimDef(); } say("  swing2 at " + (aim.x / W).ToString("0.00") + "," + (aim.y / H).ToString("0.00") + " on " + onAt(aim)); tapAim(); } }, null, 0.3f, null);
  S(null, still, 1.5f, shot ? "b-" + tag + "-end" : null);
  S(() => say("  swing2 " + score().ToString("0.0") + " " + game().phase + " keep " + (game().sim.Collateral() * 100).ToString("0.0") + " stock " + CityBlast.SaveData.Get(CityBlast.Save.D.bst, "wreck")), null, 0f, null);
}
// ---- run
int step = -1, stage = 0, errs = 0; double t0 = EditorApplication.timeSinceStartup, start = t0, tOk = -1; string errTxt = "", fail = null; var sec = new List<string>();
Func<double> now = () => EditorApplication.timeSinceStartup;
Application.LogCallback onLog = (m, s, ty) => { if (ty == LogType.Error || ty == LogType.Exception || ty == LogType.Assert) { errs++; if (errTxt.Length < 1500) errTxt += m + "\n"; } };
EditorApplication.CallbackFunction cb = null;
Action finish = () => {   // back in Edit mode: first the save, then everything else
  if (had) PlayerPrefs.SetString(KEY, orig); else PlayerPrefs.DeleteKey(KEY); PlayerPrefs.Save();
  bool same = PlayerPrefs.GetString(KEY, "") == orig; if (same) System.IO.File.Delete(bak);
  Application.logMessageReceived -= onLog; EditorApplication.update -= cb; QualitySettings.SetQualityLevel(q0, false); pSel.SetValue(gv, gi0, null); Application.runInBackground = bg0;
  System.IO.File.AppendAllText(log, "save same " + same + ", console errors " + errs + "\n" + errTxt + string.Join(" ", sec.ToArray()) + "\n" + (now() - start).ToString("0") + " s\n" + (fail == null && same ? "DONE\n" : "ERR " + fail + "\n")); };
cb = () => { try {
  if (stage == 2) { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying) { stage = 3; finish(); } return; }
  if (stage == 3) return;
  if (stage == 0) { if (EditorApplication.isPlaying) { stage = 1; t0 = now(); } else if (now() - start > 60) { fail = "Play did not start"; stage = 2; EditorApplication.isPlaying = false; } return; }
  if (!EditorApplication.isPlaying) { fail = "Play was stopped at step " + step; stage = 2; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate(); Application.runInBackground = true;
  if (CityBlast.UI.root != null) foreach (var c in CityBlast.UI.root.GetComponentsInChildren<CityBlast.SafeColumnFitter>()) { var r = (RectTransform)c.transform;
    if (r.anchorMax.y > 0.999f) { r.anchorMin = new Vector2(r.anchorMin.x, (float)BOT / H); r.anchorMax = new Vector2(r.anchorMax.x, 1f - (float)TOP / H); } }
  if (step > 0) { drop("dailyModal"); drop("offerModal"); }
  if (step < 0) { step = 0; t0 = now(); if (A[0] != null) A[0](); return; }
  if (tOk < 0) { if (C[step] == null || C[step]()) tOk = now(); else if (now() - t0 > 30) throw new Exception("step " + step + " (" + N[step] + ") never came up"); else return; }
  if (now() - tOk < T[step]) return;
  if (N[step] != null) { ScreenCapture.CaptureScreenshot(dir + N[step] + ".png"); sec.Add(N[step].Substring(0, 2) + ":" + (now() - start).ToString("0.0")); }
  step++; tOk = -1; t0 = now();
  if (step >= A.Count) { stage = 2; EditorApplication.isPlaying = false; return; }
  // the picture is taken at the end of this frame: the next action waits for the next one
  var act = A[step]; int fr = Time.frameCount; if (act != null) { EditorApplication.CallbackFunction go = null; int mine = step; tOk = double.MaxValue;
    go = () => { if (EditorApplication.isPlaying && Time.frameCount <= fr + 1) { EditorApplication.QueuePlayerLoopUpdate(); return; } EditorApplication.update -= go; if (stage != 1 || step != mine) return; tOk = -1; t0 = now();
      try { act(); } catch (Exception e) { fail = "step " + mine + ": " + (e.InnerException ?? e); stage = 2; EditorApplication.isPlaying = false; } };
    EditorApplication.update += go; }
} catch (Exception e) { fail = "" + (e.InnerException ?? e); if (stage < 2) { stage = 2; EditorApplication.isPlaying = false; } else { stage = 3; EditorApplication.update -= cb; System.IO.File.AppendAllText(log, "ERR " + fail + "\n"); } } };
System.IO.File.WriteAllText(bak, orig);
PlayerPrefs.SetString(KEY, JsonUtility.ToJson(mk(8, 640, 2, "wreck", null))); PlayerPrefs.Save();
QualitySettings.SetQualityLevel(2, false); pSel.SetValue(gv, gi, null); Application.logMessageReceived += onLog; EditorApplication.update += cb; EditorApplication.isPlaying = true;

return "started";
