// U-314 Resolution Audit: the BODY of an MCP execute_code call, started in EDIT mode (enters & leaves Play itself).
// Walks every major UI screen (like uxtour + City Map + Settings + Pause) at 1320x2868 (Quality 2, iPhone safe area 62/34 pt),
// inspects every active UnityEngine.UI.Image, compares source texture pixels vs displayed screen pixels, and writes:
//   unity/.loop/run/product-loop/resaudit.csv
//   unity/.loop/run/product-loop/resaudit.md
// Progress / final status: /tmp/cbm/resaudit.txt (last line DONE or ERR).
// Restores player save byte-for-byte on exit.
if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "leave Play / wait for the compile first";
if (!EditorSettings.enterPlayModeOptionsEnabled || (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) == 0) return "needs Enter Play Mode without domain reload";
string KEY = CityBlast.Save.Key, log = "/tmp/cbm/resaudit.txt", bak = "/tmp/cbm/resaudit-save.txt";
if (System.IO.File.Exists(bak)) return "previous resaudit died half way: " + bak + " holds the real save. Put it back into PlayerPrefs " + KEY + ", delete the file, start again";
const int W = 1320, H = 2868, TOP = 186, BOT = 102;
var F = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;
System.IO.Directory.CreateDirectory("/tmp/cbm");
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
Func<int, int, int, string, string, CityBlast.SaveData> mk = (lv, coins, n, keys, lesson) => {
  var d = new CityBlast.SaveData(); d.level = lv; d.coins = coins; d.tutv = CityBlast.Save.TUT_V;
  foreach (var k in keys.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)) { CityBlast.SaveData.Set(d.bseen, k, 1); CityBlast.SaveData.Set(d.bst, k, n); }
  foreach (var it in CityBlast.Intros.All) if (it.id != lesson) { var m = d.Intro(it.id); m.c = m.f = 1; }
  foreach (var id in new[] { "t2l1", "t2l2", "pre_wreck", "pre_net", "pre_sky" }) d.Intro(id).f = 1;
  return d; };
Action<CityBlast.SaveData> use = d => { CityBlast.Save.D = d; CityBlast.Save.Write(); };
Action<int> level = n => CityBlast.App.I.PlayLevel(n - 1, true, true);
Action<int, bool> place = (max, stack) => {
  var g = game(); int c = g.L.plan.Count, done = 0; var fs = tG.GetField("stock", F);
  for (int i = 0; i < (stack ? 200 : c) && done < max && (int)fs.GetValue(g) > 0; i++) { var kv = g.L.plan[i % c]; var m = g.sim.blocks[kv.Key]; var v = kv.Value - m.P; v.y = 0;
    if ((bool)tG.GetMethod("Place", F).Invoke(g, new object[] { m, kv.Value, v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward })) done++; } };
Action<string, float, int> lose = (why, p, coins) => { drop("lose"); CityBlast.Save.D.coins = coins; CityBlast.Hud.I.Coins(coins, true); put("pct", p); put("rescued", false); call("Lose", new object[] { why }); };
Func<bool> plan = () => game() != null && game().phase == CityBlast.Game.Phase.Plan;
Func<bool> idle = () => !(bool)fBusy.GetValue(CityBlast.App.I);

// Audit record: key = spriteName + "|" + screen + "|" + type
var rows = new List<string>();
var worstRatio = new Dictionary<string, float>();
var worstInfo = new Dictionary<string, string>();
var worstNeedMip = new Dictionary<string, bool>();
var corners = new Vector3[4];
Action<string> scanScreen = scrName => {
  if (CityBlast.UI.root == null) return;
  var imgs = CityBlast.UI.root.GetComponentsInChildren<UnityEngine.UI.Image>(false);
  foreach (var im in imgs) {
    if (!im.enabled || im.sprite == null || im.sprite.texture == null) continue;
    if (im.color.a <= 0.01f) continue;
    // Skip hidden CanvasGroup ancestors
    bool vis = true;
    for (Transform t = im.transform; t != null; t = t.parent) {
      var cg = t.GetComponent<CanvasGroup>();
      if (cg != null && cg.alpha <= 0.01f) { vis = false; break; }
    }
    if (!vis) continue;
    var rt = im.rectTransform;
    rt.GetWorldCorners(corners);
    var cv = im.canvas != null ? im.canvas.rootCanvas : null;
    Camera cam = (cv != null && cv.renderMode != RenderMode.ScreenSpaceOverlay) ? cv.worldCamera : null;
    Vector2 p0 = RectTransformUtility.WorldToScreenPoint(cam, corners[0]);
    Vector2 p2 = RectTransformUtility.WorldToScreenPoint(cam, corners[2]);
    float dw = Mathf.Abs(p2.x - p0.x), dh = Mathf.Abs(p2.y - p0.y);
    if (dw < 2f || dh < 2f) continue;
    // Skip 1x1 / tiny solid white procedurals or pure gradient strips (<= 16 px wide)
    var sp = im.sprite; var tx = sp.texture;
    int sw = Mathf.RoundToInt(sp.rect.width), sh = Mathf.RoundToInt(sp.rect.height);
    if (sw <= 16 || sh <= 16) continue;
    string spName = tx.name;
    bool mip = tx.mipmapCount > 1;
    string typeName = im.type.ToString();
    float ratio;
    if (im.type == UnityEngine.UI.Image.Type.Sliced) {
      // Corner / border texel density: how many source border px map onto 1 displayed screen px
      float sf = cv != null ? cv.scaleFactor : 1f;
      float ppu = sp.pixelsPerUnit;
      float mult = Mathf.Max(0.001f, im.pixelsPerUnitMultiplier);
      // Unity renders 9-slice border b_src at canvas units = b_src / (ppu / 100 * mult) -> screen px = sf * b_src * 100 / (ppu * mult)
      float refPpu = cv != null ? cv.referencePixelsPerUnit : 100f;
      float density = (ppu * mult) / Mathf.Max(0.001f, sf * refPpu);
      // Also check if sliced sprite has zero border (acts like Simple)
      if (sp.border == Vector4.zero) {
        ratio = Mathf.Min(sw / dw, sh / dh);
      } else {
        ratio = density;
      }
    } else if (im.type == UnityEngine.UI.Image.Type.Tiled) {
      float sf = cv != null ? cv.scaleFactor : 1f;
      float refPpu = cv != null ? cv.referencePixelsPerUnit : 100f;
      ratio = (sp.pixelsPerUnit * Mathf.Max(0.001f, im.pixelsPerUnitMultiplier)) / Mathf.Max(0.001f, sf * refPpu);
    } else {
      float effW = dw, effH = dh;
      if (im.preserveAspect && sh > 0) {
        float sAsp = (float)sw / sh, dAsp = dw / dh;
        if (dAsp > sAsp) effW = dh * sAsp; else effH = dw / sAsp;
      }
      ratio = Mathf.Min(sw / Mathf.Max(1f, effW), sh / Mathf.Max(1f, effH));
    }
    bool isGrad = string.IsNullOrEmpty(spName) || spName.EndsWith("-vignette") || spName.EndsWith("-bg") || spName.Contains("-glow") || spName.EndsWith("-rays");
    string flag = isGrad ? "GRADIENT" : (ratio < 0.995f ? "LOW_RES" : (ratio > 2.05f && !mip && im.type != UnityEngine.UI.Image.Type.Sliced && im.type != UnityEngine.UI.Image.Type.Tiled ? "NEED_MIP" : "OK"));
    rows.Add(string.Format("{0},{1},{2},{3},{4},{5},{6:F1},{7:F1},{8:F3},{9},{10}", scrName, spName, im.name, typeName, sw, sh, dw, dh, ratio, mip ? 1 : 0, flag));
    float prev;
    if (!worstRatio.TryGetValue(spName, out prev) || ratio < prev) {
      worstRatio[spName] = ratio;
      worstNeedMip[spName] = (!isGrad && ratio > 2.05f && !mip && im.type != UnityEngine.UI.Image.Type.Sliced && im.type != UnityEngine.UI.Image.Type.Tiled);
      worstInfo[spName] = string.Format("| `{0}` | {1} | {2} | {3}x{4} | {5:F0}x{6:F0} | {7:F2} | {8} | {9} |", spName, scrName, typeName, sw, sh, dw, dh, ratio, mip ? "Y" : "N", flag);
    }
  }
};

// ---- screens to visit (mirrors uxtour + Map + Settings + Pause)
var A = new List<Action>(); var C = new List<Func<bool>>(); var T = new List<float>(); var N = new List<string>();
Action<Action, Func<bool>, float, string> S = (a, c, t, n) => { A.Add(a); C.Add(c); T.Add(t); N.Add(n); };
S(null, () => CityBlast.App.I != null && CityBlast.Screens.I != null && CityBlast.Screens.I.HomeVisible && !up("studio"), 0.8f, "00-home-offer");
S(() => drop("offerModal"), null, 0.3f, "01-home");
S(() => typeof(CityBlast.Screens).GetMethod("OnDailyTap", F).Invoke(CityBlast.Screens.I, null), null, 0.4f, "02-daily-gift");
S(() => { drop("dailyModal"); typeof(CityBlast.Screens).GetMethod("OnChestTap", F).Invoke(CityBlast.Screens.I, null); }, null, 0.4f, "03-chest");
S(() => { drop("chestModal"); CityBlast.Screens.I.ShowSettings(null); }, null, 0.4f, "03b-settings");
S(() => { drop("settingsModal"); CityBlast.Screens.I.ShowMap(); }, null, 0.6f, "03c-map");
S(() => { CityBlast.Screens.I.ShowHome(); }, null, 0.5f, null);
S(() => CityBlast.App.I.PlayLevel(23), () => up("prelevel"), 0.8f, "04-before-hard");   // U-318: L14 is Normal (no pick card), L24 is Hard
S(() => click("prelevel", "closeX"), () => idle() && !up("prelevel"), 0f, null);
S(() => { use(mk(19, 1240, 2, "wreck net", null)); CityBlast.App.I.PlayLevel(19); }, () => up("prelevel"), 0.8f, "05-before-boss");
S(() => click("prelevel", "closeX"), () => idle() && !up("prelevel"), 0f, null);
S(() => { use(mk(13, 1240, 2, "wreck", null)); level(14); }, plan, 1.5f, "06-level-start");
S(() => CityBlast.Overlays.Pause(null, null, null), null, 0.4f, "06b-pause");
S(() => { drop("pause"); place(99, false); }, null, 0.5f, "07-many-tnt");
S(() => { use(mk(4, 240, 0, "", null)); level(5); }, plan, 0.6f, null);
S(() => { place(99, false); call("Blast", null); }, () => game().phase == CityBlast.Game.Phase.Done, 1.2f, "11-win");
S(() => { drop("cleared"); use(mk(13, 1240, 2, "wreck", null)); level(14); }, plan, 0.6f, null);
S(() => { lose(null, 0.42f, 1240); }, null, 0.9f, "13-lose");
S(() => { lose(null, 0.78f, 120); }, null, 0.9f, "15-continue-pack");
S(() => { drop("lose"); use(mk(18, 640, 1, "wreck net", null)); level(19); }, plan, 0.6f, null);
S(() => { lose("OOPS!", 0.78f, 640); }, null, 0.9f, "16-oops");
S(() => { drop("lose"); use(mk(19, 700, 1, "wreck net", null)); CityBlast.App.I.GoHome(0); CityBlast.Screens.I.ShowShop(); }, null, 1.4f, "20-shop-top");
S(() => CityBlast.UI.root.Find("shop").GetComponentInChildren<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition = 0.5f, null, 0.4f, "21-shop-mid");
S(() => CityBlast.UI.root.Find("shop").GetComponentInChildren<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition = 0f, null, 0.4f, "22-shop-bot");
S(() => { use(mk(13, 1240, 0, "wreck", null)); CityBlast.Screens.I.ShowHome(); CityBlast.Overlays.GetMore(CityBlast.Boosters.Get("wreck"), null); }, null, 0.6f, "23-get-more");
S(() => { drop("getmore"); use(mk(8, 240, 0, "", "wreck")); CityBlast.App.I.PlayLevel(8); }, () => up("unlock"), 0.9f, "24-unlock-booster");
S(() => click("unlock", "claim"), idle, 0.2f, null);
S(() => { use(mk(3, 120, 0, "", "brick")); CityBlast.App.I.PlayLevel(3); }, () => up("newcard"), 0.9f, "25-new-material");
S(() => click("newcard", "ok"), idle, 0.1f, null);

// ---- runner
int step = -1, stage = 0, errs = 0; double t0 = EditorApplication.timeSinceStartup, start = t0, tOk = -1; string errTxt = "", fail = null;
Func<double> now = () => EditorApplication.timeSinceStartup;
Application.LogCallback onLog = (m, s, ty) => { if (ty == LogType.Error || ty == LogType.Exception || ty == LogType.Assert) { errs++; if (errTxt.Length < 1500) errTxt += m + "\n"; } };
EditorApplication.CallbackFunction cb = null;
Action finish = () => {
  if (had) PlayerPrefs.SetString(KEY, orig); else PlayerPrefs.DeleteKey(KEY); PlayerPrefs.Save();
  bool same = PlayerPrefs.GetString(KEY, "") == orig; if (same) System.IO.File.Delete(bak);
  Application.logMessageReceived -= onLog; EditorApplication.update -= cb; QualitySettings.SetQualityLevel(q0, false); pSel.SetValue(gv, gi0, null); Application.runInBackground = bg0;
  if (fail == null) {
    string outDir = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../../.loop/run/product-loop"));
    System.IO.Directory.CreateDirectory(outDir);
    var csv = new System.Text.StringBuilder();
    csv.AppendLine("screen,sprite,object,type,src_w,src_h,disp_w,disp_h,ratio,mip,flag");
    foreach (var r in rows) csv.AppendLine(r);
    System.IO.File.WriteAllText(System.IO.Path.Combine(outDir, "resaudit.csv"), csv.ToString());

    var sorted = new List<KeyValuePair<string, float>>(worstRatio);
    sorted.Sort((a, b) => a.Value.CompareTo(b.Value));
    int lowCnt = 0, mipCnt = 0;
    var md = new System.Text.StringBuilder();
    md.AppendLine("# U-314 Resolution Audit (1320x2868, Quality 2)");
    md.AppendLine(string.Format("- Scanned {0} Image instances across {1} screens, {2} unique sprites, console errors={3}, saveRestored={4}.", rows.Count, N.FindAll(x => x != null).Count, sorted.Count, errs, same));
    foreach (var kv in sorted) {
      if (worstInfo[kv.Key].EndsWith("| LOW_RES |")) lowCnt++;
      if (worstNeedMip[kv.Key]) mipCnt++;
    }
    md.AppendLine(string.Format("- **LOW_RES (< 1.0):** {0} sprites · **NEED_MIP (> 2.0, mip=0):** {1} sprites\n", lowCnt, mipCnt));
    md.AppendLine("| Sprite | Worst Screen | Type | Src px | Disp px | Ratio | Mip | Flag |");
    md.AppendLine("|---|---|---|---:|---:|---:|---:|---|");
    foreach (var kv in sorted) md.AppendLine(worstInfo[kv.Key]);
    System.IO.File.WriteAllText(System.IO.Path.Combine(outDir, "resaudit.md"), md.ToString());
    System.IO.File.AppendAllText(log, string.Format("sprites={0} low_res={1} need_mip={2}\n", sorted.Count, lowCnt, mipCnt));
  }
  System.IO.File.AppendAllText(log, string.Format("save_same={0} console_errors={1} elapsed={2:F0}s\n{3}{4}", same, errs, now() - start, errTxt, fail == null && same ? "DONE\n" : "ERR " + fail + "\n"));
};
cb = () => { try {
  if (stage == 2) { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying) { stage = 3; finish(); } return; }
  if (stage == 0) { if (!EditorApplication.isPlaying) return; stage = 1; t0 = now(); return; }
  if (now() - start > 180) { fail = "timeout at step " + step; stage = 2; EditorApplication.isPlaying = false; return; }
  if (CityBlast.UI.root != null) {
    foreach (var c in CityBlast.UI.root.GetComponentsInChildren<Canvas>(true)) {
      if (c.name == "safeCol" || c.name == "hudCol") {
        var r = c.GetComponent<RectTransform>();
        if (r != null && r.offsetMax.y > -10) { r.offsetMax = new Vector2(r.offsetMax.x, -TOP / Mathf.Max(1f, c.scaleFactor)); r.offsetMin = new Vector2(r.offsetMin.x, BOT / Mathf.Max(1f, c.scaleFactor)); }
      }
    }
  }
  if (step < 0) { step = 0; t0 = now(); tOk = -1; if (A[0] != null) A[0](); return; }
  if (tOk < 0) {
    if (C[step] == null || C[step]()) tOk = now();
    else if (now() - t0 > 18) { fail = "wait timeout at step " + step + " (" + (N[step] ?? "-") + ")"; stage = 2; EditorApplication.isPlaying = false; return; }
    else return;
  }
  if (now() - tOk < T[step]) return;
  if (N[step] != null) { scanScreen(N[step]); System.IO.File.AppendAllText(log, "scanned " + N[step] + "\n"); }
  step++;
  if (step >= A.Count) { stage = 2; EditorApplication.isPlaying = false; return; }
  t0 = now(); tOk = -1;
  if (A[step] != null) A[step]();
} catch (Exception ex) { fail = "step " + step + ": " + ex.Message; stage = 2; EditorApplication.isPlaying = false; } };

System.IO.File.WriteAllText(bak, orig);
use(mk(13, 1240, 2, "wreck", null));
QualitySettings.SetQualityLevel(2, false);
pSel.SetValue(gv, gi, null);
Application.runInBackground = true;
Application.logMessageReceived += onLog;
EditorApplication.update += cb;
EditorApplication.isPlaying = true;
return "resaudit started -> " + log;
