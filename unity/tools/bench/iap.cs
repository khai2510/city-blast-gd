// U-129a purchase table: the BODY of an MCP execute_code call (Play mode, on Home, no level open). Not in Assets. Ran 21/12.
// Every product x every way a checkout can end, on the misbehaving MockIAP; coins / boosters / flags before and after against numbers typed here
// by hand (not read from Economy.cs). Then the build without any SDK: no way to a free reward. Writes /tmp/cbm/iap.txt, returns "FAIL n" or "OK n".
// One call, one frame. The save is put back byte for byte; backup also in /tmp/cbm/iap-save.txt.
string KEY = CityBlast.Save.Key; string orig = PlayerPrefs.GetString(KEY, "");
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText("/tmp/cbm/iap-save.txt", orig);
var SB = BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public;
var outp = new System.Text.StringBuilder(); int bad = 0, all = 0;
var iap0 = CityBlast.Services.IAP; var ads0 = CityBlast.Services.Ads; var D0 = CityBlast.Save.D;
// the guarded clock is read again by the Home screen after the save: the only field allowed to differ
Func<string, string> noClock = j => System.Text.RegularExpressions.Regex.Replace(j, "\"clock\":\\{[^}]*\\}", "");
Action relaunch = () => { typeof(CityBlast.Store).GetMethod("ResetStatics", SB).Invoke(null, null); CityBlast.Store.Init(); };
// lv = levels beaten; ball / net opened, 1 of each in stock; 700 coins; piggy bank holds 2000
Action<int, bool, bool> fresh = (lv, ball, net) => {
  var d = new CityBlast.SaveData(); d.level = lv; d.coins = 700; d.shop.pk = new List<int> { 2000, lv };
  if (ball) { CityBlast.SaveData.Set(d.bseen, "wreck", 1); CityBlast.SaveData.Set(d.bst, "wreck", 1); }
  if (net) { CityBlast.SaveData.Set(d.bseen, "net", 1); CityBlast.SaveData.Set(d.bst, "net", 1); }
  CityBlast.Save.D = d; CityBlast.Save.Write(); };
Func<string> state = () => { var d = CityBlast.Save.D; return "c" + d.coins + " b" + CityBlast.SaveData.Get(d.bst, "wreck") + CityBlast.SaveData.Get(d.bst, "net") + CityBlast.SaveData.Get(d.bst, "sky")
  + " open" + CityBlast.SaveData.Get(d.bseen, "wreck") + CityBlast.SaveData.Get(d.bseen, "net") + CityBlast.SaveData.Get(d.bseen, "sky") + (d.shop.noAds ? " noads" : "") + (d.shop.starter ? " starter" : "") + " pig" + d.shop.pk[0]; };
Action<string, string, string> check = (name, got, want) => { all++; bool ok = got == want; if (!ok) bad++; outp.Append((ok ? "ok   " : "FAIL ") + name + " | " + got + (ok ? "" : " | want " + want) + "\n"); };
try {
  // what one delivery must leave, from "c700 b110 open110 pig2000" (Ball + Net opened). fail_offer: 1500 + 900 (the price of one rescue, spent by the open Lose card); rescue_mega 1500 + 900 since U-173
  var want = new Dictionary<string, string> {
    { "coins_1", "c1700 b110 open110 pig2000" }, { "coins_2", "c3500 b110 open110 pig2000" }, { "coins_3", "c6900 b110 open110 pig2000" },
    { "coins_4", "c14700 b110 open110 pig2000" }, { "coins_5", "c24700 b110 open110 pig2000" }, { "coins_6", "c48700 b110 open110 pig2000" },
    { "coins_7", "c100700 b110 open110 pig2000" },
    { "starter", "c2200 b330 open110 starter pig2000" }, { "fail_offer", "c3100 b210 open110 pig2000" },
    { "rescue_pack", "c2600 b210 open110 pig2000" }, { "rescue_mega", "c3100 b330 open110 pig2000" },
    { "progress_1", "c1900 b220 open110 pig2000" }, { "progress_2", "c2500 b330 open110 pig2000" },
    { "no_ads", "c700 b110 open110 noads pig2000" },
    { "piggy_bank", "c2700 b110 open110 pig0" }, { "bundle_small", "c3200 b330 open110 pig2000" }, { "bundle_mega", "c5200 b440 open110 pig2000" } };
  string none = "c700 b110 open110 pig2000";
  if (CityBlast.Iap.All.Count != want.Count) { bad++; outp.Append("FAIL products " + CityBlast.Iap.All.Count + "\n"); }
  foreach (var p in CityBlast.Iap.All) {
    string id = p.id, w = want[id];
    foreach (var mode in new[] { "ok", "twice", "cancel", "fail", "pending", "late", "killed" }) {
      var m = new CityBlast.MockIAP { mode = mode }; CityBlast.Services.IAP = m; relaunch(); fresh(19, true, true);
      int thanks = 0; CityBlast.Store.Buy(id, null, () => thanks++);
      bool now = mode == "ok" || mode == "twice", never = mode == "cancel" || mode == "fail";
      check(id + " " + mode, state() + " thanks" + thanks, (now ? w : none) + " thanks" + (now ? 1 : 0));
      if (now) { check(id + " " + mode + " saved", noClock(PlayerPrefs.GetString(KEY, "")) == noClock(JsonUtility.ToJson(CityBlast.Save.D)) ? "saved" : "not saved", "saved"); continue; }
      if (never) { m.mode = "ok"; CityBlast.Store.Buy(id, null, () => thanks++); check(id + " again after " + mode, state(), w); continue; }
      if (mode != "killed") { CityBlast.Store.Buy(id, null, null); check(id + " tap again while " + mode, m.open.Count.ToString(), "1"); }
      // the app is closed and opened again: the save comes from disk, the store hands the open transaction over
      CityBlast.Save.Load(); relaunch(); m.Flush(); check(id + " " + mode + " > next launch", state() + " open" + m.open.Count, w + " open0");
      CityBlast.Save.Load(); m.open.Clear(); m.Flush(); check(id + " " + mode + " > launch after that", state(), w); }
  }
  // paid, granted, then the app dies before the store hears "finished": the same transaction again
  { string got = null; var m = new CityBlast.MockIAP { mode = "killed" }; CityBlast.Services.IAP = m; relaunch(); fresh(19, true, true); CityBlast.Store.Buy("coins_1", null, null);
    var t = m.open[0]; m.Flush(); got = state(); m.open.Add(t); CityBlast.Save.Load(); relaunch(); m.Flush(); check("same transaction handed over again", got + " / " + state() + " open" + m.open.Count, want["coins_1"] + " / " + want["coins_1"] + " open0"); }
  // two different payments for the same pack: both count
  { var m = new CityBlast.MockIAP(); CityBlast.Services.IAP = m; relaunch(); fresh(19, true, true); CityBlast.Store.Buy("coins_1", null, null); CityBlast.Store.Buy("coins_1", null, null); check("coins_1 bought twice", state(), "c2700 b110 open110 pig2000"); }
  // packs never open a booster: nothing opened / only the Ball opened
  foreach (var id in new[] { "bundle_small", "bundle_mega", "starter", "fail_offer" }) {
    int each = id == "bundle_mega" ? 3 : id == "fail_offer" ? 0 : 2, ball = id == "fail_offer" ? 1 : each, c = id == "bundle_small" ? 3200 : id == "bundle_mega" ? 5200 : id == "starter" ? 2200 : 3100;
    CityBlast.Services.IAP = new CityBlast.MockIAP(); relaunch(); fresh(10, true, false); CityBlast.Store.Buy(id, null, null);
    check(id + " with only the Ball", state(), "c" + c + " b" + (1 + ball) + "00 open100" + (id == "starter" ? " starter" : "") + " pig2000");
    CityBlast.Services.IAP = new CityBlast.MockIAP(); relaunch(); fresh(3, false, false); CityBlast.Store.Buy(id, null, null);
    check(id + " with none", state(), "c" + c + " b000 open000" + (id == "starter" ? " starter" : "") + " pig2000"); }
  // restore: owned / not owned / no network / no network but already off
  foreach (var c in new[] { "owned", "none", "offline", "offline+had" }) {
    var m = new CityBlast.MockIAP { restoreOk = !c.StartsWith("offline") }; if (c == "owned") m.owned.Add(CityBlast.Screens.StoreSku("no_ads")); CityBlast.Services.IAP = m; relaunch(); fresh(19, true, true);
    if (c == "offline+had") CityBlast.Save.D.shop.noAds = true; CityBlast.Store.Restore(); check("restore " + c, state(), c == "owned" || c == "offline+had" ? want["no_ads"] : none); }
  check("live price", CityBlast.Store.Price("coins_1"), "1.234.000 ₫");

  // the build with no SDK at all
  CityBlast.Services.IAP = new CityBlast.StubIAP(); CityBlast.Services.Ads = new CityBlast.StubAds(); relaunch(); CityBlast.Store.asRelease = true; fresh(19, true, true);
  check("no SDK price", CityBlast.Store.Price("coins_1"), "—");
  foreach (var p in CityBlast.Iap.All) { bool sheet = false; CityBlast.Store.Buy(p.id, x => sheet = true, null); check("no SDK buy " + p.id, state() + sheet, none + "False"); }
  CityBlast.Store.Restore(); check("no SDK restore", state(), none);
  bool paid = false; CityBlast.MockAds.ShowRewarded("bench", "", x => paid = x); check("no SDK rewarded ad", paid.ToString(), "False");
  Func<RectTransform, string, int> live = (r, n) => { int k = 0; foreach (var b in r.GetComponentsInChildren<UnityEngine.UI.Button>(true)) if (b.name == n && b.gameObject.activeInHierarchy) k++; return k; };
  foreach (int lv in new[] { 1, 4, 5, 12, 20 }) { var r = CityBlast.Overlays.Cleared(lv, 0.95f, 20, 0, 1, null, null);
    foreach (var b in r.GetComponentsInChildren<UnityEngine.UI.Button>(true)) if (b.name == "claim2x") b.onClick.Invoke();   // even a tap on the hidden button gives nothing
    check("no SDK win card L" + lv, "x2 " + live(r, "claim2x") + " next " + live(r, "next") + " " + state(), "x2 0 next 1 " + none); UnityEngine.Object.DestroyImmediate(r.gameObject); }
  { var lc = CityBlast.Overlays.Lose(12, 0.78f, null, null, true, false, () => { }, null, null, null); check("no SDK lose card, 700 coins", "ad " + live(lc.r, "rescueRv") + " rescue " + live(lc.r, "rescue"), "ad 0 rescue 0"); UnityEngine.Object.DestroyImmediate(lc.r.gameObject);
    CityBlast.Save.D.coins = 900; lc = CityBlast.Overlays.Lose(12, 0.78f, null, null, true, false, () => { }, null, null, null); check("no SDK lose card, 900 coins", "ad " + live(lc.r, "rescueRv") + " rescue " + live(lc.r, "rescue"), "ad 0 rescue 1"); UnityEngine.Object.DestroyImmediate(lc.r.gameObject); }
  // the Shop: a closed booster and the packs before the first booster are not for sale
  Func<string> shop = () => { CityBlast.Screens.I.ShowShop(); var r = (RectTransform)typeof(CityBlast.Screens).GetField("shop", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(CityBlast.Screens.I);
    string s = ""; foreach (var n in new[] { "iap_bundle_small", "iap_bundle_mega", "bst_wreck", "bst_net", "bst_sky" }) foreach (var t in r.GetComponentsInChildren<RectTransform>(true)) if (t.name == n) { foreach (var b in t.GetComponentsInChildren<UnityEngine.UI.Button>(true)) { if (b.name == "locked") { s += "L"; b.onClick.Invoke(); } else s += "$"; } } return s; };
  CityBlast.Store.asRelease = false;   // U-228: the booster/bundle table is the Editor (sandbox) Shop; the release Shop is checked below
  fresh(3, false, false); check("shop at level 4", shop() + " " + state(), "LLLLL c700 b000 open000 pig2000");
  fresh(10, true, false); check("shop at level 11", shop() + " " + state(), "$$$LL c700 b100 open100 pig2000");
  // U-228: release build without store package / ad SDK: no pack card (iap_*), no Remove Ads, no Restore, no store status line, no wallet "+"
  CityBlast.Store.asRelease = true;
  Func<string> iapCards = () => { CityBlast.Screens.I.ShowShop(); var r = (RectTransform)typeof(CityBlast.Screens).GetField("shop", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(CityBlast.Screens.I);
    int k = 0; foreach (var t in r.GetComponentsInChildren<RectTransform>(true)) if (t.name.StartsWith("iap_") || t.name == "shopFooter" || t.name == "footNote") k++; return "iap " + k; };
  fresh(10, true, false); check("release shop at level 11", iapCards() + " " + shop() + " " + state(), "iap 0 $LL c700 b100 open100 pig2000");
  check("release flags", "sell " + CityBlast.Store.Sellable("coins_1") + " noads " + CityBlast.Store.NoAdsForSale + " restore " + CityBlast.Store.CanRestore + " rescue " + CityBlast.Store.SellableOnly(new[] { "rescue_pack", "rescue_mega" }).Length, "sell False noads False restore False rescue 0");
  CityBlast.Store.asRelease = false; fresh(10, true, false);
  check("sandbox flags", "sell " + CityBlast.Store.Sellable("coins_1") + " noads " + CityBlast.Store.NoAdsForSale + " restore " + CityBlast.Store.CanRestore, "sell True noads True restore True");
  // U-229: the live store (iOS 1.0): a pack without a store price is hidden; Remove Ads and the old Fail Offer are never sold live
  { var m = new CityBlast.MockIAP(); m.unlisted.Add(CityBlast.Screens.StoreSku("coins_7")); CityBlast.Services.IAP = m; relaunch(); fresh(19, true, true);
    check("live 1.0 sellable", "c1 " + CityBlast.Store.Sellable("coins_1") + " c7 " + CityBlast.Store.Sellable("coins_7") + " noads " + CityBlast.Store.Sellable("no_ads") + " fail " + CityBlast.Store.Sellable("fail_offer") + " noadsSale " + CityBlast.Store.NoAdsForSale + " restore " + CityBlast.Store.CanRestore, "c1 True c7 False noads False fail False noadsSale False restore True");
    // U-229: Coin Shortage offers the smallest pack the store sells (coins_1 unlisted -> coins_2), no pack card when none is sold
    Func<string> shortage = () => { CityBlast.Overlays.CoinShortage(1000, "bench", null); var s = CityBlast.UI.root.Find("coinShortage"); string a = "none";
      if (s != null) { foreach (var t in s.GetComponentsInChildren<UnityEngine.UI.Text>(true)) if (t.name == "amt" && t.transform.parent.parent.parent.name == "shortagePack") a = t.text; UnityEngine.Object.DestroyImmediate(s.gameObject); } return a; };
    m.unlisted.Add(CityBlast.Screens.StoreSku("coins_1")); string sh1 = shortage();
    foreach (var c in CityBlast.Iap.Coins) m.unlisted.Add(CityBlast.Screens.StoreSku(c.id)); string sh0 = shortage();
    check("live shortage pack", sh1 + " / " + sh0, "+2,800 Coins / none"); }
} catch (Exception e) { bad++; outp.Append("ERR " + e + "\n"); }
finally {
  CityBlast.Services.IAP = iap0; CityBlast.Services.Ads = ads0; relaunch(); CityBlast.Save.D = D0; PlayerPrefs.SetString(KEY, orig); PlayerPrefs.Save();
  if (CityBlast.Hud.I != null) CityBlast.Hud.I.Hide(false); CityBlast.Screens.I.ShowHome();
}
System.IO.File.WriteAllText("/tmp/cbm/iap.txt", outp.ToString());
return (bad > 0 ? "FAIL " + bad + " of " : "OK ") + all + ", save same: " + (PlayerPrefs.GetString(KEY, "") == orig) + "\n" + string.Join("\n", outp.ToString().Split('\n').Where(l => l.StartsWith("FAIL") || l.StartsWith("ERR")).ToArray());
