// U-149 (4): the BODY of an MCP execute_code call (Play mode, on Home). Not in Assets, Unity never compiles it. C# 6.
// Frame time at 1320x2868 (set the Game view first), quality level 2 like the phones, frame rate cap off. Each screen is measured 3 times with the menu / win
// effects of U-117 / U-125 / U-131 / U-144 running and 3 times with them switched off, taking turns, so a Mac that slows down hits both the same.
// "off" = the effect components below disabled (by name) + the win confetti layer hidden. That is the price of those effects, NOT the build before them: for
// a true before / after run this same file on both builds (it only uses names both have) and compare the "on" columns.
// "blast" has no off: it is the whole explosion of the level's own plan, for the absolute number. Editor numbers, not iPhone numbers.
// Mean, not median: with the cap off the frames bunch up waiting for the GPU (median 2 ms, p95 13 ms on Home), so a median jumps between the two groups (21/12).
// Result /tmp/cbm/fxcost.txt, last line DONE or ERR. The save is put back byte for byte (also in fxcost-save.txt).
if (!EditorApplication.isPlaying || CityBlast.App.I == null || CityBlast.UI.root == null) return "needs Play mode";
string KEY = CityBlast.Save.Key, log = "/tmp/cbm/fxcost.txt", bak = "/tmp/cbm/fxcost-save.txt";
if (System.IO.File.Exists(bak)) return "a run died half way: " + bak + " holds the real save. Put it back into PlayerPrefs " + KEY + ", delete the file, start again";
if (Camera.main == null || Camera.main.pixelWidth != 1320 || Camera.main.pixelHeight != 2868) return "set the Game view to 1320x2868 first, it is " + (Camera.main == null ? "?" : Camera.main.pixelWidth + "x" + Camera.main.pixelHeight);
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(log, "");
string[] FX = { "UIBreathe", "UISheenSweep", "UIIdleFloat", "SlowSpin", "WinPulseGlow", "WinSparkleTwinkle", "WinHeroBob", "WinNextBreathe", "SteelChestView" };
string orig = PlayerPrefs.GetString(KEY, ""); bool had = PlayerPrefs.HasKey(KEY); var D0 = CityBlast.Save.D; bool bg0 = Application.runInBackground; int q0 = QualitySettings.GetQualityLevel(), cap0 = Application.targetFrameRate, vs2 = 0, aa2 = 0;
var F = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public; var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", F); var fBusy = typeof(CityBlast.App).GetField("busy", F); var mWin = tG.GetMethod("Win", F); var mPlace = tG.GetMethod("Place", F); var mBlast = tG.GetMethod("Blast", F); var mEnd = tG.GetMethod("EndTutor", F); var fPct = tG.GetField("pct", F);
foreach (var o in new object[] { fGame, fBusy, mWin, mPlace, mBlast, mEnd, fPct }) if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
Action<string> say = s => System.IO.File.AppendAllText(log, s + "\n");
Action clear = () => { foreach (var n in new[] { "cleared", "lose", "dailyModal", "offerModal", "chestModal" }) { var t = CityBlast.UI.root.Find(n); if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); } };

string[] scr = { "home", "plan14", "win5", "win20", "blast14" }; int[] lv = { 0, 14, 5, 20, 14 }; float[] len = { 3f, 3f, 4f, 4f, 6f };   // win5 / win20: a win of a new level, chest 5/5 included
int s0 = 0, turn = 0, stage = 0, lastF = -1, found = 0, errs = 0; float t0 = 0; double start = EditorApplication.timeSinceStartup;
var ft = new List<float>(); var on = new List<float>(); var off = new List<float>(); var on95 = new List<float>(); var off95 = new List<float>(); var gpu = new List<float>(); var gOn = new List<float>(); var gOff = new List<float>(); var tm = new FrameTiming[1];
Func<List<float>, float, float> pick = (l, p) => { if (l.Count == 0) return 0f; var c = new List<float>(l); c.Sort(); return c[Mathf.Clamp(Mathf.RoundToInt(p * (c.Count - 1)), 0, c.Count - 1)]; };
Func<List<float>, string> all = l => string.Join(" ", l.Select(x => x.ToString("0.00")).ToArray());
Application.LogCallback onLog = (m, st, ty) => { if (ty == LogType.Error || ty == LogType.Exception || ty == LogType.Assert) { errs++; if (errs < 6) say("CONSOLE " + m); } };
Action<int> use = level => { var d = new CityBlast.SaveData(); d.level = level > 0 ? level - 1 : 13; d.coins = 1240; d.tutv = CityBlast.Save.TUT_V;
  foreach (var it in CityBlast.Intros.All) { var im = d.Intro(it.id); im.c = im.f = 1; } foreach (var id in new[] { "t2l1", "t2l2", "pre_wreck", "pre_net", "pre_sky" }) d.Intro(id).f = 1;
  CityBlast.SaveData.Set(d.bseen, "wreck", 1); CityBlast.SaveData.Set(d.bst, "wreck", 2); CityBlast.Save.D = d; CityBlast.Save.Write(); CityBlast.App.I.ApplyReduceMotion(); };
Action still = () => { foreach (var m in CityBlast.UI.root.GetComponentsInChildren<MonoBehaviour>()) if (m != null && m.enabled && Array.IndexOf(FX, m.GetType().Name) >= 0) { m.enabled = false; found++; }
  var c = CityBlast.UI.root.Find("cleared"); if (c != null) foreach (var r in c.GetComponentsInChildren<RectTransform>()) if (r.name == "winBackFx") { r.gameObject.SetActive(false); found++; break; } };
EditorApplication.CallbackFunction cb = null;
Action<string> finish = why => {
  EditorApplication.update -= cb; Application.logMessageReceived -= onLog;
  if (EditorApplication.isPlaying) { try { clear(); CityBlast.Save.D = D0; CityBlast.App.I.ApplyReduceMotion(); CityBlast.App.I.GoHome(0); clear(); } catch (Exception e) { say("cleanup: " + e.Message); }
    foreach (var m in CityBlast.UI.root.GetComponentsInChildren<MonoBehaviour>(true)) if (m != null && !m.enabled && Array.IndexOf(FX, m.GetType().Name) >= 0) m.enabled = true; }
  QualitySettings.vSyncCount = vs2; QualitySettings.antiAliasing = aa2; QualitySettings.SetQualityLevel(q0, false); Application.targetFrameRate = cap0; Application.runInBackground = bg0;
  if (had) PlayerPrefs.SetString(KEY, orig); else PlayerPrefs.DeleteKey(KEY); PlayerPrefs.Save();
  bool same = PlayerPrefs.GetString(KEY, "") == orig; if (same) System.IO.File.Delete(bak);
  say("save same " + same + ", quality back to " + QualitySettings.GetQualityLevel() + ", console errors " + errs + ", " + (EditorApplication.timeSinceStartup - start).ToString("0") + " s"); say(why != null ? "ERR " + why : "DONE"); };
cb = () => { try {
  if (!EditorApplication.isPlaying) { finish("Play was stopped"); return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  if (Time.frameCount == lastF) return; lastF = Time.frameCount;
  if (s0 >= scr.Length) { finish(null); return; }
  bool blast = scr[s0] == "blast14", quiet = !blast && turn % 2 == 1; float now = Time.unscaledTime;
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    foreach (var m in CityBlast.UI.root.GetComponentsInChildren<MonoBehaviour>(true)) if (m != null && !m.enabled && Array.IndexOf(FX, m.GetType().Name) >= 0) m.enabled = true;   // Home lives on between turns
    clear(); use(lv[s0]); if (lv[s0] > 0) CityBlast.App.I.PlayLevel(lv[s0] - 1, true, true); else { CityBlast.App.I.GoHome(0); clear(); }
    found = 0; ft.Clear(); gpu.Clear(); t0 = now; stage = 1; return; }
  if (now - t0 > 40f) throw new Exception(scr[s0] + " never got ready");
  if (stage == 1) {
    var g = game(); if (lv[s0] > 0 ? g == null || g.levelIdx != lv[s0] - 1 || g.phase != CityBlast.Game.Phase.Plan || now - t0 < 3f : now - t0 < 1f) return;
    if (lv[s0] > 0) mEnd.Invoke(g, null);
    if (lv[s0] == 14) foreach (var kv in g.L.plan) { var m = g.sim.blocks[kv.Key]; var v = kv.Value - m.P; v.y = 0; mPlace.Invoke(g, new object[] { m, kv.Value, v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward }); }
    if (blast) mBlast.Invoke(g, null); else if (scr[s0].StartsWith("win")) { fPct.SetValue(g, 0.95f); mWin.Invoke(g, null); }
    t0 = now; stage = 2; return; }
  if (quiet) still();   // every frame: the card adds effects while it opens
  FrameTimingManager.CaptureFrameTimings();
  if (now - t0 > 0.25f) { ft.Add(Time.unscaledDeltaTime * 1000f); if (FrameTimingManager.GetLatestTimings(1, tm) > 0 && tm[0].gpuFrameTime > 0) gpu.Add((float)tm[0].gpuFrameTime); }
  if (now - t0 < len[s0]) return;
  (quiet ? off : on).Add(ft.Average()); (quiet ? off95 : on95).Add(pick(ft, 0.95f)); if (gpu.Count > 0) (quiet ? gOff : gOn).Add(pick(gpu, 0.5f));
  if (quiet && found == 0) throw new Exception("nothing to switch off on " + scr[s0]);
  stage = 0; turn++;
  if (turn < (blast ? 3 : 6)) return;
  float a = pick(on, 0.5f), b = pick(off, 0.5f);
  say(scr[s0] + " | on mean ms " + all(on) + " p95 " + all(on95) + (gOn.Count > 0 ? " gpu " + all(gOn) : " gpu n/a") + (blast ? "" : " | off mean ms " + all(off) + " p95 " + all(off95) + (gOff.Count > 0 ? " gpu " + all(gOff) : "") + " | effects cost " + (a - b).ToString("0.00") + " ms = " + (b > 0 ? (100f * (a - b) / b).ToString("0") : "?") + " %"));
  on.Clear(); off.Clear(); on95.Clear(); off95.Clear(); gOn.Clear(); gOff.Clear(); turn = 0; s0++;
} catch (Exception e) { finish("" + (e.InnerException ?? e)); } };
System.IO.File.WriteAllText(bak, orig); Application.runInBackground = true; Application.logMessageReceived += onLog;
QualitySettings.SetQualityLevel(2, false); vs2 = QualitySettings.vSyncCount; aa2 = QualitySettings.antiAliasing; QualitySettings.vSyncCount = 0; QualitySettings.antiAliasing = 4; Application.targetFrameRate = -1;   // 4x is what App.cs sets on the phone too
EditorApplication.update += cb; return "started, about 3 minutes; wait for DONE in " + log;
