// U-134 + U-351 UX tour & automated text-truncation / button-padding gate: the BODY of an MCP execute_code call, started in EDIT mode (it enters and leaves Play by itself). Not in Assets.
// 27 standard screens at 1320x2868 + VND evidence shots -> unity/mac-shots/uxtour/NN-name.jpg (half size, <= 500 KB) + index.md.
// U-351: scans every active visible UnityEngine.UI.Text and rectangular CTA Button at 1320x2868, 1080x1920, and 750x1334 with both USD and real VND prices (including 199.000 ₫ Remove Ads & 2.499.000 ₫ Coin Pack):
//   FAILs when any text is truncated (characterCountVisible < plain trimmed length) or any CTA button horizontal padding < 12% of button width.
// Progress / result: /tmp/cbm/uxtour.txt (last line DONE or ERR) + detailed U-351 report at /tmp/cbm/uxtour-u351.txt.
// The player's save is swapped for made-up ones and put back byte for byte; until then it is also in /tmp/cbm/uxtour-save.txt. Old pictures are only replaced by a full set.
if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return "leave Play / wait for the compile first";
if (!EditorSettings.enterPlayModeOptionsEnabled || (EditorSettings.enterPlayModeOptions & EnterPlayModeOptions.DisableDomainReload) == 0) return "needs Enter Play Mode without domain reload";
string KEY = CityBlast.Save.Key, dir = "/tmp/cbm/uxtour/", log = "/tmp/cbm/uxtour.txt", auditLog = "/tmp/cbm/uxtour-u351.txt", bak = "/tmp/cbm/uxtour-save.txt";
if (System.IO.File.Exists(bak)) return "a tour died half way: " + bak + " holds the real save. Put it back into PlayerPrefs " + KEY + ", delete the file, start again";
const int W = 1320, H = 2868, TOP = 186, BOT = 102;
var F = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;
System.IO.Directory.CreateDirectory(dir); foreach (var f in System.IO.Directory.GetFiles(dir)) System.IO.File.Delete(f);
System.IO.File.WriteAllText(log, "");
System.IO.File.WriteAllText(auditLog, "");
string orig = PlayerPrefs.GetString(KEY, ""); bool had = PlayerPrefs.HasKey(KEY); int q0 = QualitySettings.GetQualityLevel(); bool bg0 = Application.runInBackground;
var iap0 = CityBlast.Services.IAP;

// Game view resolutions: 1320x2868 (iPhone 16 Pro Max), 1080x1920 (9:16 phone), 750x1334 (iPhone SE)
var ea = typeof(Editor).Assembly; var tGV = ea.GetType("UnityEditor.GameView"); var tGS = ea.GetType("UnityEditor.GameViewSizes"); var tS = ea.GetType("UnityEditor.GameViewSize"); var tT = ea.GetType("UnityEditor.GameViewSizeType");
var sizes = typeof(ScriptableSingleton<>).MakeGenericType(tGS).GetProperty("instance").GetValue(null, null);
var grp = tGS.GetProperty("currentGroup", F).GetValue(sizes, null); var tGr = grp.GetType();
Func<int, int, string, int> ensureSize = (sw, sh, nm) => {
  int cnt = (int)tGr.GetMethod("GetTotalCount").Invoke(grp, null);
  for (int i = 0; i < cnt; i++) { var z = tGr.GetMethod("GetGameViewSize").Invoke(grp, new object[] { i }); if ((int)tS.GetProperty("width").GetValue(z, null) == sw && (int)tS.GetProperty("height").GetValue(z, null) == sh) return i; }
  tGr.GetMethod("AddCustomSize").Invoke(grp, new[] { Activator.CreateInstance(tS, new object[] { Enum.Parse(tT, "FixedResolution"), sw, sh, nm }) });
  return cnt;
};
int gi1320 = ensureSize(1320, 2868, "iPhone 1320x2868");
int gi1080 = ensureSize(1080, 1920, "Phone 1080x1920");
int gi750  = ensureSize(750,  1334, "iPhone SE 750x1334");
var gv = EditorWindow.GetWindow(tGV); var pSel = tGV.GetProperty("selectedSizeIndex", F); int gi0 = (int)pSel.GetValue(gv, null);
int curW = W, curH = H, curTop = TOP, curBot = BOT; string curTag = "1320x2868", curCur = "USD";
Action<int, int, int, int, int> setRes = (idx, sw, sh, top, bot) => {
  curW = sw; curH = sh; curTop = top; curBot = bot; curTag = sw + "x" + sh;
  pSel.SetValue(gv, idx, null); gv.Repaint();
};

// Real VND App Store price map for U-351 (every live SKU + Remove Ads 199.000 ₫ + Mega Coin Pack 2.499.000 ₫)
var vndBySku = new Dictionary<string, string> {
  { CityBlast.Screens.StoreSku("coins_1"),      "49.000 \u20AB" },
  { CityBlast.Screens.StoreSku("progress_1"),   "49.000 \u20AB" },
  { CityBlast.Screens.StoreSku("starter"),      "79.000 \u20AB" },
  { CityBlast.Screens.StoreSku("piggy_bank"),   "79.000 \u20AB" },
  { CityBlast.Screens.StoreSku("progress_2"),   "79.000 \u20AB" },
  { CityBlast.Screens.StoreSku("rescue_pack"),  "99.000 \u20AB" },
  { CityBlast.Screens.StoreSku("coins_2"),      "129.000 \u20AB" },
  { CityBlast.Screens.StoreSku("bundle_small"), "129.000 \u20AB" },
  { CityBlast.Screens.StoreSku("fail_offer"),   "129.000 \u20AB" },
  { CityBlast.Screens.StoreSku("rescue_mega"),  "149.000 \u20AB" },
  { CityBlast.Screens.StoreSku("no_ads"),       "199.000 \u20AB" },
  { CityBlast.Screens.StoreSku("bundle_mega"),  "199.000 \u20AB" },
  { CityBlast.Screens.StoreSku("coins_3"),      "249.000 \u20AB" },
  { CityBlast.Screens.StoreSku("coins_4"),      "499.000 \u20AB" },
  { CityBlast.Screens.StoreSku("coins_5"),      "799.000 \u20AB" },
  { CityBlast.Screens.StoreSku("coins_6"),      "1.499.000 \u20AB" },
  { CityBlast.Screens.StoreSku("coins_7"),      "2.499.000 \u20AB" },
};
var vndMockIap = new CityBlast.MockIAP { online = true, label = sku => vndBySku.ContainsKey(sku) ? vndBySku[sku] : "199.000 \u20AB" };
Action<bool> setCurrency = vnd => {
  curCur = vnd ? "VND" : "USD";
  CityBlast.Services.IAP = vnd ? (CityBlast.IIAP)vndMockIap : new CityBlast.StubIAP();
};

// ---- helpers (Play)
var tG = typeof(CityBlast.Game); var fGame = typeof(CityBlast.App).GetField("game", F); var fBusy = typeof(CityBlast.App).GetField("busy", F);
Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
Action<string, object[]> call = (m, a) => tG.GetMethod(m, F).Invoke(game(), a);
Action<string, object> put = (f, v) => tG.GetField(f, F).SetValue(game(), v);
Func<string, bool> up = n => CityBlast.UI.root != null && CityBlast.UI.root.Find(n) != null;
Action<string, string> click = (screen, btn) => { foreach (var b in CityBlast.UI.root.Find(screen).GetComponentsInChildren<UnityEngine.UI.Button>()) if (b.name == btn) { b.onClick.Invoke(); return; } throw new Exception("no button " + btn + " on " + screen); };
Action<string> drop = n => { var t = CityBlast.UI.root != null ? CityBlast.UI.root.Find(n) : null; if (t != null) UnityEngine.Object.DestroyImmediate(t.gameObject); };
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
Action<string> boost = key => { call("Chip", new object[] { key }); var g = game(); var kv = g.L.plan[0]; call("UseBoosterAt", new object[] { g.sim.blocks[kv.Key], kv.Value, (Vector2)Camera.main.WorldToScreenPoint(kv.Value) }); };
Action<string, float, int> lose = (why, p, coins) => { drop("lose"); CityBlast.Save.D.coins = coins; CityBlast.Hud.I.Coins(coins, true); put("pct", p); put("rescued", false); call("Lose", new object[] { why }); };
Func<bool> plan = () => game() != null && game().phase == CityBlast.Game.Phase.Plan;
Func<bool> idle = () => !(bool)fBusy.GetValue(CityBlast.App.I);

// Apply exact Screens.cs:4097-4098 VND layout + real "199.000 ₫" price string to Remove Ads card (since Store.NotSoldLive hides iap_noads when Store.Live==true)
Action applyRemoveAdsVnd = () => {
  var shopT = CityBlast.UI.root != null ? CityBlast.UI.root.Find("shop") : null;
  if (shopT == null) return;
  Transform naCard = null;
  foreach (var tr in shopT.GetComponentsInChildren<Transform>(true)) if (tr.name == "iap_noads") { naCard = tr; break; }
  if (naCard == null) return;
  var inner = naCard.Find("inner") as RectTransform;
  var info = inner != null ? inner.Find("info") as RectTransform : null;
  var btn = inner != null ? inner.Find("buyNoAds") as RectTransform : null;
  if (inner == null || info == null || btn == null) return;
  float k = btn.sizeDelta.x / 130f; // Screens.cs:4097 uses 130*k for USD "$7.99"
  if (k <= 0.1f) k = 393f / 440f;
  float vndW = 140f * k;
  btn.sizeDelta = new Vector2(vndW, btn.sizeDelta.y);
  info.offsetMax = new Vector2(-(vndW + 6f * k), info.offsetMax.y);
  var btnTxt = btn.GetComponentInChildren<UnityEngine.UI.Text>(true);
  if (btnTxt != null) {
    string safe = "199.000\u00A0\u20AB";
    btnTxt.text = safe;
    int fs = Mathf.Max(18, Mathf.RoundToInt(23f * k));
    btnTxt.fontSize = fs; btnTxt.resizeTextMinSize = 10; btnTxt.resizeTextMaxSize = fs;
    float sidePad = Mathf.Max(16f * k, vndW * 0.125f + 3.2f * k);
    btnTxt.rectTransform.offsetMin = new Vector2(sidePad, btnTxt.rectTransform.offsetMin.y);
    btnTxt.rectTransform.offsetMax = new Vector2(-sidePad, btnTxt.rectTransform.offsetMax.y);
  }
  UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)naCard);
  Canvas.ForceUpdateCanvases();
  // Scroll Shop so iap_noads is centered in view for crisp VND screenshot
  var sr = shopT.GetComponentInChildren<UnityEngine.UI.ScrollRect>();
  if (sr != null && sr.content != null) sr.verticalNormalizedPosition = 0.86f;
};

// ---- U-351 automated text truncation & <12% button padding auditor
int totalTextsChecked = 0, totalBtnsChecked = 0, totalScreensAudited = 0;
var auditLines = new List<string>();
var auditFails = new List<string>();
Func<Transform, string> pathOf = t => {
  var parts = new List<string>();
  for (var p = t; p != null && p != CityBlast.UI.root; p = p.parent) parts.Add(p.name);
  parts.Reverse(); return string.Join("/", parts.ToArray());
};
Func<Transform, bool> alphaVisible = t => {
  for (var p = t; p != null; p = p.parent) {
    var cg = p.GetComponent<CanvasGroup>();
    if (cg != null && cg.alpha <= 0.01f) return false;
  }
  return true;
};
Func<string, bool, string> stripRich = (s, rich) => {
  if (string.IsNullOrEmpty(s)) return "";
  if (!rich) return s;
  return System.Text.RegularExpressions.Regex.Replace(s, "<[^>]+>", "");
};
Func<string, bool, int> rawLastVisibleEnd = (s, rich) => {
  if (string.IsNullOrEmpty(s)) return 0;
  int lastEnd = 0;
  bool inTag = false;
  for (int i = 0; i < s.Length; i++) {
    char ch = s[i];
    if (rich && ch == '<') { inTag = true; continue; }
    if (inTag) { if (ch == '>') inTag = false; continue; }
    if (ch != ' ' && ch != '\t' && ch != '\r' && ch != '\n' && ch != '\u00A0') lastEnd = i + 1;
  }
  return lastEnd;
};
Action<string> auditScreen = screenTag => {
  if (CityBlast.UI.root == null) return;
  Canvas.ForceUpdateCanvases();
  totalScreensAudited++;
  int sTexts = 0, sBtns = 0, sFails = 0;
  var corners = new Vector3[4];
  var seenFail = new HashSet<string>();

  // 1) Text truncation check across every active visible UnityEngine.UI.Text (plain & rich text)
  foreach (var t in CityBlast.UI.root.GetComponentsInChildren<UnityEngine.UI.Text>(false)) {
    if (t == null || !t.enabled || !t.gameObject.activeInHierarchy || t.color.a <= 0.01f || !alphaVisible(t.transform)) continue;
    string raw = t.text;
    if (string.IsNullOrEmpty(raw)) continue;
    string plain = stripRich(raw, t.supportRichText).TrimEnd(' ', '\t', '\r', '\n', '\u00A0');
    if (plain.Length == 0) continue;
    var rt = t.rectTransform;
    if (rt.rect.width <= 1f || rt.rect.height <= 1f) continue;
    // Skip inactive/offscreen transition ghosts or zero-scale animations
    if (rt.lossyScale.x <= 0.01f || rt.lossyScale.y <= 0.01f) continue;
    sTexts++; totalTextsChecked++;
    var tg = new TextGenerator();
    var gs = t.GetGenerationSettings(rt.rect.size);
    tg.Populate(raw, gs);
    int vis = tg.characterCountVisible;
    int rawEnd = rawLastVisibleEnd(raw, t.supportRichText);
    // Catch both stripped-count truncation (vis < plain.Length) and rich-text tail truncation (characterCount < rawEnd)
    if (vis < plain.Length || tg.characterCount < rawEnd) {
      string pth = pathOf(t.transform);
      string key = "TRUNC|" + curTag + "|" + curCur + "|" + screenTag + "|" + pth;
      if (seenFail.Add(key)) {
        string shown = raw.Substring(0, Mathf.Clamp(vis, 0, raw.Length)).Replace("\n", "\\n");
        string full = raw.Replace("\n", "\\n");
        string msg = "FAIL TRUNC | " + curTag + " | " + curCur + " | " + screenTag + " | " + pth + " | vis=" + vis + "/" + plain.Length + " rawCnt=" + tg.characterCount + "/" + rawEnd + " | shown=\"" + shown + "\" full=\"" + full + "\"";
        auditFails.Add(msg); sFails++;
      }
    }
  }

  // 2) Button horizontal padding < 12% check across every rectangular visible CTA / price button
  foreach (var btn in CityBlast.UI.root.GetComponentsInChildren<UnityEngine.UI.Button>(false)) {
    if (btn == null || !btn.enabled || !btn.gameObject.activeInHierarchy || !alphaVisible(btn.transform)) continue;
    var img = btn.targetGraphic as UnityEngine.UI.Image;
    if (img == null || !img.enabled || img.sprite == null || img.color.a <= 0.2f) continue;
    var brt = (RectTransform)btn.transform;
    if (brt.lossyScale.x <= 0.01f || brt.lossyScale.y <= 0.01f) continue;
    if (brt.rect.width < 90f || brt.rect.width < brt.rect.height * 1.25f) continue; // rectangular CTA/price pills only
    // Skip non-CTA toggles / tab bars / hex badges / full-width Settings toggle rows
    string bn = btn.name.ToLowerInvariant();
    if (bn.StartsWith("row ") || bn.Contains("tab") || bn.Contains("hex") || bn.Contains("tile") || bn.Contains("pill") || bn.Contains("close") || bn.Contains("eye")) continue;
    brt.GetWorldCorners(corners);
    float bL = Mathf.Min(corners[0].x, corners[2].x), bR = Mathf.Max(corners[0].x, corners[2].x);
    float bW = bR - bL; if (bW <= 1f) continue;

    float minX = float.MaxValue, maxX = float.MinValue;
    string labelSummary = "";
    int labelCount = 0;
    foreach (var t in btn.GetComponentsInChildren<UnityEngine.UI.Text>(false)) {
      if (t == null || !t.enabled || !t.gameObject.activeInHierarchy || t.color.a <= 0.01f || !alphaVisible(t.transform)) continue;
      string tn = t.name.ToLowerInvariant();
      string pn = t.transform.parent != null ? t.transform.parent.name.ToLowerInvariant() : "";
      if (tn.Contains("badge") || pn.Contains("badge") || pn.Contains("owned") || tn.Contains("sub")) continue;
      string plain = stripRich(t.text, t.supportRichText).Trim();
      if (plain.Length == 0) continue;
      var tg = new TextGenerator();
      tg.Populate(t.text, t.GetGenerationSettings(t.rectTransform.rect.size));
      if (tg.vertexCount < 4) continue;
      float ppu = t.pixelsPerUnit > 0f ? t.pixelsPerUnit : 1f;
      float tMin = float.MaxValue, tMax = float.MinValue;
      var verts = tg.verts;
      for (int vi = 0; vi < tg.vertexCount; vi++) {
        float vx = verts[vi].position.x / ppu;
        if (vx < tMin) tMin = vx;
        if (vx > tMax) tMax = vx;
      }
      // Include CartoonOutline / Outline stroke expansion
      float strokeX = 0f;
      var co = t.GetComponent<CityBlast.CartoonOutline>();
      if (co != null && co.enabled) strokeX = Mathf.Max(strokeX, co.thickness);
      var ol = t.GetComponent<UnityEngine.UI.Outline>();
      if (ol != null && ol.enabled) strokeX = Mathf.Max(strokeX, Mathf.Abs(ol.effectDistance.x));
      float wL = t.rectTransform.TransformPoint(new Vector3(tMin - strokeX, 0f, 0f)).x;
      float wR = t.rectTransform.TransformPoint(new Vector3(tMax + strokeX, 0f, 0f)).x;
      if (wL < minX) minX = wL;
      if (wR > maxX) maxX = wR;
      labelSummary += (labelSummary.Length > 0 ? " " : "") + plain.Replace("\n", " ");
      labelCount++;
    }
    if (labelCount == 0 || minX >= maxX) continue;
    // Include inline icons inside the button's horizontal row (coin, play triangle, net)
    foreach (var ic in btn.GetComponentsInChildren<UnityEngine.UI.Image>(false)) {
      if (ic == null || ic == img || !ic.enabled || !ic.gameObject.activeInHierarchy || ic.color.a <= 0.05f) continue;
      string iname = ic.name.ToLowerInvariant();
      if (iname.Contains("sheen") || iname.Contains("stripe") || iname.Contains("glow") || iname.Contains("clip") || iname.Contains("mask") || iname.Contains("bg") || iname.Contains("badge")) continue;
      var irt = ic.rectTransform;
      if (irt.rect.width >= brt.rect.width * 0.65f) continue; // decorative overlay
      irt.GetWorldCorners(corners);
      float iL = Mathf.Min(corners[0].x, corners[2].x), iR = Mathf.Max(corners[0].x, corners[2].x);
      if (iL < minX) minX = iL;
      if (iR > maxX) maxX = iR;
    }
    sBtns++; totalBtnsChecked++;
    float padL = (minX - bL) / bW;
    float padR = (bR - maxX) / bW;
    if (padL < 0.12f || padR < 0.12f) {
      string pth = pathOf(btn.transform);
      string key = "PAD|" + curTag + "|" + curCur + "|" + screenTag + "|" + pth;
      if (seenFail.Add(key)) {
        string msg = "FAIL BTN_PAD | " + curTag + " | " + curCur + " | " + screenTag + " | " + pth + " | padL=" + (padL * 100f).ToString("0.0") + "% padR=" + (padR * 100f).ToString("0.0") + "% (<12%) | text=\"" + labelSummary + "\"";
        auditFails.Add(msg); sFails++;
      }
    }
  }
  auditLines.Add(curTag + " | " + curCur + " | " + screenTag + " | texts=" + sTexts + " btns=" + sBtns + " fails=" + sFails);
};

// ---- the tour: do, wait until (or null), then `sec` later the picture `name` (null = none), what it shows, and whether to audit text/pad
var A = new List<Action>(); var C = new List<Func<bool>>(); var T = new List<float>(); var N = new List<string>(); var X = new List<string>(); var AU = new List<string>();
Action<Action, Func<bool>, float, string, string, string> S = (a, c, t, n, x, au) => { A.Add(a); C.Add(c); T.Add(t); N.Add(n); X.Add(x); AU.Add(au); };

// === PASS 1: Standard 27-shot UX tour at 1320x2868 USD (audited on every screen) ===
S(null, () => CityBlast.App.I != null && CityBlast.Screens.I != null && CityBlast.Screens.I.HomeVisible && !up("studio"), 0.8f, "00-home-offer", "Home vừa mở, gói tự chào", "00-home-offer");
S(() => { drop("offerModal"); drop("dailyModal"); }, null, 0.3f, "01-home", "Home, màn kế là L14", "01-home");
S(() => typeof(CityBlast.Screens).GetMethod("OnDailyTap", F).Invoke(CityBlast.Screens.I, null), null, 0.4f, "02-daily-gift", "Vừa bấm DAILY (+100)", "02-daily-gift");
S(() => { drop("dailyModal"); typeof(CityBlast.Screens).GetMethod("OnChestTap", F).Invoke(CityBlast.Screens.I, null); }, null, 0.4f, "03-chest", "Vừa bấm CHEST ở Home", "03-chest");
S(() => drop("chestModal"), idle, 0.05f, null, null, null);
S(() => { drop("dailyModal"); drop("offerModal"); }, null, 1.8f, null, null, null);
S(() => CityBlast.App.I.PlayLevel(23), () => up("prelevel"), 0.8f, "04-before-hard", "Trước màn Hard L24, có Ball", "04-before-hard");
S(() => click("prelevel", "closeX"), () => idle() && !up("prelevel"), 0f, null, null, null);
S(() => { use(mk(19, 1240, 2, "wreck net", null)); CityBlast.App.I.PlayLevel(19); }, () => up("prelevel"), 0.8f, "05-before-boss", "Trước màn Boss L20, có Ball + Net", "05-before-boss");
S(() => click("prelevel", "closeX"), () => idle() && !up("prelevel"), 0f, null, null, null);
S(() => { use(mk(13, 1240, 2, "wreck", null)); level(14); }, plan, 1.8f, "06-level-start", "L14 vừa vào, chưa đặt bom", "06-level-start");
S(() => place(99, false), null, 0.6f, "07-many-tnt", "L14 đã đặt đủ bom theo lời giải", "07-many-tnt");
S(() => place(99, true), null, 0.5f, "08-no-tnt-left", "L14 hết bom trong kho, chưa bấm BLAST", "08-no-tnt-left");
S(() => call("Blast", null), () => game().phase == CityBlast.Game.Phase.Boom, 0.55f, "09-exploding", "Đang nổ", null);
S(() => { use(mk(4, 240, 0, "", null)); level(5); }, plan, 0.6f, null, null, null);
S(() => { place(99, false); call("Blast", null); }, () => game().phase == CityBlast.Game.Phase.Done, 0.3f, "10-win-a", "Thắng L5 thật, thẻ vừa hiện", null);
S(null, null, 0.8f, "11-win-b", "Thẻ thắng, đang chạy số (rương 5/5)", null);
S(null, null, 2.2f, "12-win-c", "Rương 5/5, chờ chạm mở", null);
S(null, null, 5.2f, "12b-win-d", "Rương tự mở, xu về ví, thẻ thắng đã yên", "12b-win-d");
S(() => { drop("cleared"); use(mk(13, 1240, 2, "wreck", null)); level(14); }, plan, 0.6f, null, null, null);
S(() => { place(3, false); call("Blast", null); }, null, 4.2f, null, null, null);
S(() => lose(null, 0.42f, 1240), null, 1.1f, "13-lose", "Thua xa (thẻ gọi thẳng, 42 % đặt tay)", "13-lose");
S(() => lose(null, 0.78f, 1240), null, 1.1f, "14-continue-coins", "Mời chơi tiếp, đủ xu (78 % đặt tay)", "14-continue-coins");
S(() => lose(null, 0.78f, 120), null, 1.1f, "15-continue-pack", "Mời chơi tiếp, thiếu xu: gói bán (78 % đặt tay)", "15-continue-pack");
S(() => { drop("lose"); use(mk(18, 640, 1, "wreck net", null)); level(19); }, plan, 0.6f, null, null, null);
S(() => { place(2, false); call("Blast", null); }, null, 4.2f, null, null, null);
S(() => lose("OOPS!", 0.78f, 640), null, 1.1f, "16-oops", "OOPS L19 (thẻ gọi thẳng, 78 % đặt tay)", "16-oops");
S(() => { drop("lose"); use(mk(30, 640, 2, "wreck net sky", null)); level(20); }, plan, 0.8f, null, null, null);
S(() => call("Chip", new object[] { "net" }), null, 0.5f, "17-net", "Bật Safety Net ở L20", null);
S(() => { call("Chip", new object[] { "net" }); boost("wreck"); }, null, 0.62f, "18-ball", "Wrecking Ball lúc chạm toà", null);
S(() => level(20), plan, 0.8f, null, null, null);
S(() => boost("sky"), null, 0.85f, "19-strike", "Sky Strike lúc chạm toà", null);
S(() => { use(mk(19, 700, 1, "wreck net", null)); CityBlast.App.I.GoHome(0); CityBlast.Screens.I.ShowShop(); }, null, 1.9f, "20-shop-top", "Shop, đầu trang (Sky Strike chưa mở)", "20-shop-top");
S(() => CityBlast.UI.root.Find("shop").GetComponentInChildren<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition = 0.5f, null, 0.4f, "21-shop-middle", "Shop, giữa trang", "21-shop-middle");
S(() => CityBlast.UI.root.Find("shop").GetComponentInChildren<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition = 0f, null, 0.4f, "22-shop-bottom", "Shop, cuối trang", "22-shop-bottom");
S(() => { use(mk(13, 1240, 0, "wreck", null)); CityBlast.Screens.I.ShowHome(); CityBlast.Overlays.GetMore(CityBlast.Boosters.Get("wreck"), null); }, null, 0.7f, "23-get-more", "Hết booster, mời mua thêm", "23-get-more");
S(() => { drop("getmore"); use(mk(8, 240, 0, "", "wreck")); CityBlast.App.I.PlayLevel(8); }, () => up("unlock"), 1.0f, "24-unlock-booster", "Mở khoá Wrecking Ball ở L9", "24-unlock-booster");
S(() => click("unlock", "claim"), idle, 0.2f, null, null, null);
S(() => { use(mk(3, 120, 0, "", "brick")); CityBlast.App.I.PlayLevel(3); }, () => up("newcard"), 1.0f, "25-new-material", "Thẻ vật liệu mới (Brick) ở L4", "25-new-material");
S(() => click("newcard", "ok"), idle, 0.1f, null, null, null);

// === PASS 2: Real VND pass at 1320x2868 (live SKUs via FakeIAP + Remove Ads 199.000 ₫ + evidence screenshots) ===
S(() => {
  setCurrency(true);
  use(mk(19, 700, 1, "wreck net", null));
  CityBlast.App.I.GoHome(0);
  CityBlast.Screens.I.ShowShop();
}, null, 0.8f, "26-vnd-shop-top-1320", "U-351 Shop VND đầu trang (79.000–199.000 ₫)", "shop-vnd-top");
S(() => CityBlast.UI.root.Find("shop").GetComponentInChildren<UnityEngine.UI.ScrollRect>().verticalNormalizedPosition = 0f, null, 0.35f, "27-vnd-shop-bot-1320", "U-351 Shop VND cuối trang (2.499.000 ₫)", "shop-vnd-bot");
S(() => {
  // Real VND Remove Ads shot (199.000 ₫): build iap_noads in Sandbox then apply exact Screens.cs:4097 VND width + "199.000 ₫" text
  setCurrency(false); curCur = "VND";
  use(mk(19, 700, 1, "wreck net", null));
  CityBlast.Screens.I.ShowShop();
  applyRemoveAdsVnd();
}, null, 0.45f, "28-vnd-noads-1320", "U-351 Shop Remove Ads VND thật (199.000 ₫)", "shop-vnd-noads");
S(() => {
  setCurrency(true);
  use(mk(13, 120, 2, "wreck", null)); level(14);
}, plan, 0.6f, null, null, null);
S(() => { place(3, false); call("Blast", null); }, null, 3.6f, null, null, null);
S(() => lose(null, 0.78f, 120), null, 0.9f, "29-vnd-continue-1320", "U-351 Continue? gói cứu VND (99.000 ₫)", "continue-vnd");
S(() => {
  var d = mk(13, 1240, 2, "wreck", null);
  d.shop.streak = new CityBlast.StreakState { count = 4, step = 4, mask = 1, setDay = 0, tried = 14, failed = 0 };
  use(d);
  lose(null, 0.78f, 1240);
}, null, 0.6f, null, null, null);
S(() => click("lose", "loseClose"), null, 0.55f, null, null, "streakwarn-1320");
S(() => click("lose", "giveUp"), null, 0.45f, null, null, "soclose-1320");
// U-358: CoinShortage no longer opens when the wallet already covers the cost (the streak shots above leave 1240 >= 900),
// so drop the wallet to 640 first, as Pass 3/4 does, to keep the shortage-vnd shot at 1320
S(() => { drop("lose"); CityBlast.Save.D.coins = 640; CityBlast.Hud.I.Coins(640, true); CityBlast.Overlays.CoinShortage(900, "Play On", null); }, null, 0.5f, null, null, "shortage-vnd");
S(() => { drop("shortage"); drop("coinShortage"); CityBlast.App.I.GoHome(0); CityBlast.Screens.I.ShowSettings(null); }, null, 0.45f, null, null, "settings-1320");
S(() => { drop("settings"); CityBlast.Screens.I.ShowMap(); }, null, 0.5f, null, null, "map-1320");

// === PASS 3 & PASS 4: Multi-resolution U-351 text/button audit at 1080x1920 and 750x1334 (USD + real VND) ===
Action<int, int, int, string> addResAudit = (rIdx, rw, rh, shotSuffix) => {
  S(() => { setRes(rIdx, rw, rh, 0, 0); setCurrency(false); }, null, 0.25f, null, null, null); // let GameView resize settle so UI.Size updates
  S(() => {
    use(mk(19, 700, 1, "wreck net", null));
    CityBlast.App.I.GoHome(0);
  }, null, 0.55f, null, null, "home-usd");
  S(() => CityBlast.Screens.I.ShowMap(), null, 0.45f, null, null, "map-usd");
  S(() => { CityBlast.Screens.I.ShowHome(); typeof(CityBlast.Screens).GetMethod("OnDailyTap", F).Invoke(CityBlast.Screens.I, null); }, null, 0.35f, null, null, "daily-usd");
  S(() => { drop("dailyModal"); typeof(CityBlast.Screens).GetMethod("OnChestTap", F).Invoke(CityBlast.Screens.I, null); }, null, 0.35f, null, null, "chest-usd");
  S(() => { drop("chestModal"); CityBlast.Screens.I.ShowSettings(null); }, null, 0.35f, null, null, "settings-usd");
  S(() => { drop("settings"); CityBlast.App.I.PlayLevel(19); }, () => up("prelevel"), 0.5f, null, null, "prelevel-boss-usd");
  S(() => click("prelevel", "closeX"), () => idle() && !up("prelevel"), 0f, null, null, null);
  S(() => { CityBlast.Screens.I.ShowShop(); }, null, 0.6f, null, null, "shop-usd");
  S(() => { setCurrency(true); CityBlast.Screens.I.ShowShop(); }, null, 0.6f, null, null, "shop-vnd");
  S(() => {
    setCurrency(false); curCur = "VND";
    CityBlast.Screens.I.ShowShop(); applyRemoveAdsVnd();
  }, null, 0.45f, shotSuffix != null ? "30-vnd-noads-" + shotSuffix : null, shotSuffix != null ? "U-351 Shop Remove Ads VND " + rw + "x" + rh + " (199.000 ₫)" : null, "shop-vnd-noads");
  S(() => {
    setCurrency(true);
    use(mk(13, 120, 2, "wreck", null)); level(14);
  }, plan, 0.55f, null, null, null);
  S(() => lose(null, 0.78f, 120), null, 0.7f, null, null, "continue-vnd");
  S(() => {
    var d = mk(13, 1240, 2, "wreck", null);
    d.shop.streak = new CityBlast.StreakState { count = 4, step = 4, mask = 1, setDay = 0, tried = 14, failed = 0 };
    use(d);
    lose(null, 0.78f, 1240);
  }, null, 0.55f, null, null, null);
  S(() => click("lose", "loseClose"), null, 0.45f, null, null, "streakwarn");
  S(() => click("lose", "giveUp"), null, 0.45f, null, null, "soclose");
  S(() => { drop("lose"); use(mk(18, 640, 1, "wreck net", null)); level(19); }, plan, 0.55f, null, null, null);
  S(() => lose("OOPS!", 0.78f, 640), null, 0.7f, null, null, "oops-net-vnd");
  S(() => { drop("lose"); CityBlast.Overlays.MoreLives("shop", null, null); }, null, 0.45f, null, null, "morelives-vnd");
  S(() => { drop("moreLives"); drop("livesModal"); CityBlast.Overlays.CoinShortage(900, "Play On", null); }, null, 0.45f, null, null, "shortage-vnd");
  S(() => { drop("shortage"); drop("coinShortage"); }, null, 0.1f, null, null, null);
};
addResAudit(gi1080, 1080, 1920, null);
addResAudit(gi750,  750,  1334, "750");

// ---- run
int step = -1, stage = 0, errs = 0; double t0 = EditorApplication.timeSinceStartup, start = t0, tOk = -1; string errTxt = "", fail = null; var sec = new List<string>();
var shotSize = new Dictionary<string, Vector2Int>();
Func<double> now = () => EditorApplication.timeSinceStartup;
Application.LogCallback onLog = (m, s, ty) => { if (ty == LogType.Error || ty == LogType.Exception || ty == LogType.Assert) { errs++; if (errTxt.Length < 1500) errTxt += m + "\n"; } };
EditorApplication.CallbackFunction cb = null;
Action finish = () => {   // back in Edit mode: first the save, then everything else
  CityBlast.Services.IAP = iap0;
  if (had) PlayerPrefs.SetString(KEY, orig); else PlayerPrefs.DeleteKey(KEY); PlayerPrefs.Save();
  bool same = PlayerPrefs.GetString(KEY, "") == orig; if (same) System.IO.File.Delete(bak);
  Application.logMessageReceived -= onLog; EditorApplication.update -= cb; QualitySettings.SetQualityLevel(q0, false); pSel.SetValue(gv, gi0, null); Application.runInBackground = bg0;
  string auditHeader = "# U-351 Text Truncation & Button Padding Audit\n"
    + "Screens audited: " + totalScreensAudited + " | Texts checked: " + totalTextsChecked + " | CTA Buttons checked: " + totalBtnsChecked + " | Failures: " + auditFails.Count + "\n\n"
    + "## Failures (" + auditFails.Count + ")\n" + (auditFails.Count == 0 ? "(none — PASS)\n" : string.Join("\n", auditFails.ToArray()) + "\n")
    + "\n## Coverage\n" + string.Join("\n", auditLines.ToArray()) + "\n";
  System.IO.File.WriteAllText(auditLog, auditHeader);
  if (fail == null && auditFails.Count > 0)
    fail = "U-351 text/pad audit failed (" + auditFails.Count + " issues; see " + auditLog + ")";
  if (fail == null || fail.StartsWith("U-351")) {
    string dst = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "../../mac-shots/uxtour")); System.IO.Directory.CreateDirectory(dst);
    var small = new Dictionary<string, byte[]>(); string rows = ""; int big = 0; string szErr = null;
    for (int i = 0; i < N.Count; i++) { if (N[i] == null) continue;
      string fp = dir + N[i] + ".png"; if (!System.IO.File.Exists(fp)) { szErr = "missing " + N[i]; break; }
      var tx = new Texture2D(2, 2); tx.LoadImage(System.IO.File.ReadAllBytes(fp));
      var exp = shotSize.ContainsKey(N[i]) ? shotSize[N[i]] : new Vector2Int(W, H);
      if (tx.width != exp.x || tx.height != exp.y) szErr = N[i] + " is " + tx.width + "x" + tx.height + " expected " + exp.x + "x" + exp.y;
      int outW = tx.width / 2, outH = tx.height / 2;
      var rt = RenderTexture.GetTemporary(outW, outH, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); tx.filterMode = FilterMode.Bilinear; Graphics.Blit(tx, rt);
      var pa = RenderTexture.active; RenderTexture.active = rt; var o = new Texture2D(outW, outH, TextureFormat.RGB24, false); o.ReadPixels(new Rect(0, 0, outW, outH), 0, 0); o.Apply(); RenderTexture.active = pa; RenderTexture.ReleaseTemporary(rt);
      int q = 88; var jpg = o.EncodeToJPG(q); while (jpg.Length > 500 * 1024 && q > 50) { q -= 8; jpg = o.EncodeToJPG(q); }
      big = Mathf.Max(big, jpg.Length); small[N[i]] = jpg; rows += "| " + N[i] + ".jpg | " + X[i] + " |\n"; UnityEngine.Object.DestroyImmediate(tx); UnityEngine.Object.DestroyImmediate(o); }
    if (szErr != null && fail == null) fail = szErr;
    if (szErr == null) {
      foreach (var f in System.IO.Directory.GetFiles(dst, "*.jpg")) System.IO.File.Delete(f);
      foreach (var kv in small) System.IO.File.WriteAllBytes(System.IO.Path.Combine(dst, kv.Key + ".jpg"), kv.Value);
      string head = "?"; try { var p = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("/usr/bin/git", "rev-parse --short HEAD") { WorkingDirectory = Application.dataPath, RedirectStandardOutput = true, UseShellExecute = false }); head = p.StandardOutput.ReadToEnd().Trim(); p.WaitForExit(); } catch (Exception) { }
      System.IO.File.WriteAllText(System.IO.Path.Combine(dst, "index.md"), "# Bộ chụp UX (`unity/tools/bench/uxtour.cs`)\n\n- Commit `" + head + "`, chụp " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + ", 1320×2868 + U-351 audit (1320/1080/750 × USD/VND), quality level 2 như iPhone, " + errs + " lỗi Console, save " + (same ? "trả lại đúng" : "KHÔNG khớp") + ".\n"
        + "- **U-351 tự kiểm chữ & đệm nút (< 12 %):** " + totalScreensAudited + " màn, " + totalTextsChecked + " chữ, " + totalBtnsChecked + " nút CTA → **" + (auditFails.Count == 0 ? "PASS (0 lỗi)" : "FAIL (" + auditFails.Count + " lỗi)") + "** (chi tiết: `" + auditLog + "`).\n"
        + "- Vùng an toàn iPhone (trên 62 pt, dưới 34 pt) chỉ áp cho cột UI ở 1320×2868.\n- Ảnh VND (`26..30-vnd-*`) dùng giá VND thật (`49.000 ₫` .. `2.499.000 ₫`, Remove Ads `199.000 ₫`).\n\n| Ảnh | Màn hình |\n| --- | --- |\n" + rows); }
    System.IO.File.AppendAllText(log, "biggest " + big / 1024 + " KB\n"); }
  System.IO.File.AppendAllText(log, "u351 screens=" + totalScreensAudited + " texts=" + totalTextsChecked + " btns=" + totalBtnsChecked + " fails=" + auditFails.Count + "\n");
  if (auditFails.Count > 0) System.IO.File.AppendAllText(log, string.Join("\n", auditFails.GetRange(0, Mathf.Min(15, auditFails.Count)).ToArray()) + "\n");
  System.IO.File.AppendAllText(log, "save same " + same + ", console errors " + errs + "\n" + errTxt + string.Join(" ", sec.ToArray()) + "\n" + (now() - start).ToString("0") + " s\n" + (fail == null && same ? "DONE\n" : "ERR " + fail + "\n")); };
cb = () => { try {
  if (stage == 2) { if (!EditorApplication.isPlayingOrWillChangePlaymode && !EditorApplication.isPlaying) { stage = 3; finish(); } return; }
  if (stage == 3) return;
  if (stage == 0) { if (EditorApplication.isPlaying) { stage = 1; t0 = now(); } else if (now() - start > 60) { fail = "Play did not start"; stage = 2; EditorApplication.isPlaying = false; } return; }
  if (!EditorApplication.isPlaying) { fail = "Play was stopped at step " + step; stage = 2; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate(); Application.runInBackground = true;
  if (CityBlast.UI.root != null) foreach (var c in CityBlast.UI.root.GetComponentsInChildren<CityBlast.SafeColumnFitter>()) { var r = (RectTransform)c.transform;
    if (curTop > 0 || curBot > 0) {
      if (r.anchorMax.y > 0.999f) { r.anchorMin = new Vector2(r.anchorMin.x, (float)curBot / curH); r.anchorMax = new Vector2(r.anchorMax.x, 1f - (float)curTop / curH); }
    } else {
      r.anchorMin = new Vector2(r.anchorMin.x, 0f); r.anchorMax = new Vector2(r.anchorMax.x, 1f);
    } }
  bool keepDaily = step >= 0 && step < AU.Count && AU[step] == "daily-usd";
  if (step > 5 && !keepDaily) { drop("dailyModal"); drop("offerModal"); }
  if (step < 0) { step = 0; t0 = now(); if (A[0] != null) A[0](); return; }
  if (tOk < 0) { if (C[step] == null || C[step]()) tOk = now(); else if (now() - t0 > 30) throw new Exception("step " + step + " (" + (N[step] ?? AU[step]) + ") never came up"); else return; }
  if (now() - tOk < T[step]) return;
  if (AU[step] != null) auditScreen(AU[step]);
  if (N[step] != null) { shotSize[N[step]] = new Vector2Int(curW, curH); ScreenCapture.CaptureScreenshot(dir + N[step] + ".png"); sec.Add(N[step].Substring(0, 2) + ":" + (now() - start).ToString("0.0")); }
  step++; tOk = -1; t0 = now();
  if (step >= A.Count) { stage = 2; EditorApplication.isPlaying = false; return; }
  var act = A[step]; int fr = Time.frameCount; if (act != null) { EditorApplication.CallbackFunction go = null; int mine = step; tOk = double.MaxValue;
    go = () => { if (EditorApplication.isPlaying && Time.frameCount <= fr + 1) { EditorApplication.QueuePlayerLoopUpdate(); return; } EditorApplication.update -= go; if (stage != 1 || step != mine) return; tOk = -1; t0 = now();
      try { act(); } catch (Exception e) { fail = "step " + mine + ": " + (e.InnerException ?? e); stage = 2; EditorApplication.isPlaying = false; } };
    EditorApplication.update += go; }
} catch (Exception e) { fail = "" + (e.InnerException ?? e); if (stage < 2) { stage = 2; EditorApplication.isPlaying = false; } else { stage = 3; EditorApplication.update -= cb; System.IO.File.AppendAllText(log, "ERR " + fail + "\n"); } } };
System.IO.File.WriteAllText(bak, orig);
var s0 = mk(13, 1240, 2, "wreck", null);
s0.shop.offer.giftDay = CityBlast.GuardedClock.Day(DateTimeOffset.UtcNow.ToUnixTimeSeconds(), (int)TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow).TotalSeconds);
PlayerPrefs.SetString(KEY, JsonUtility.ToJson(s0)); PlayerPrefs.Save();
QualitySettings.SetQualityLevel(2, false); setRes(gi1320, W, H, TOP, BOT); setCurrency(false); Application.logMessageReceived += onLog; EditorApplication.update += cb; EditorApplication.isPlaying = true;
return "tour started (U-351): " + N.FindAll(n => n != null).Count + " pictures + " + AU.FindAll(a => a != null).Count + " audited screens; wait for DONE in " + log;
