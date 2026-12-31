// U-265 (rewarded ads, no SDK): the BODY of an MCP execute_code call (Play mode, after App started). Not in Assets.
// Run it TWICE, >= 2 s apart: run 1 checks the switch, the release build, every FakeAds event order and starts a "closed mid-ad"
// ad (its answer comes after RewardedOnce.GraceSec 1.5 s); run 2 sees /tmp/cbm/u265.pending = "1" and checks that answer + the busy guard.
// Puts Services.Ads / RewardedOn / Store.asRelease back. Writes /tmp/cbm/u265.txt, returns "FAIL n/all" or "OK all".
var outp = new System.Text.StringBuilder(); int bad = 0, all = 0;
Action<string, string, string> check = (name, got, want) => { all++; bool ok = got == want; if (!ok) bad++; outp.Append((ok ? "ok   " : "FAIL ") + name + " | " + got + (ok ? "" : " | want " + want) + "\n"); };
string pend = "/tmp/cbm/u265.pending"; System.IO.Directory.CreateDirectory("/tmp/cbm");
var ads0 = CityBlast.Services.Ads; bool on0 = CityBlast.Services.RewardedOn, rel0 = CityBlast.Store.asRelease;
Func<string> cbs = () => { var s = new System.Text.StringBuilder(); foreach (var l in CityBlast.Services.log) if (l.StartsWith("u265_cb:")) s.Append(l.Substring(8)); return s.ToString(); };
Func<string, int> nlog = p => { int n = 0; foreach (var l in CityBlast.Services.log) if (l.StartsWith(p)) n++; return n; };
Action<string> show = pl => CityBlast.MockAds.ShowRewarded(pl, "test", ok => CityBlast.Services.Log("u265_cb:" + (ok ? "T" : "F")));
try {
  if (System.IO.File.Exists(pend) && System.IO.File.ReadAllText(pend) == "1") {
    // run 2: the ad closed mid-way answered once, false, and freed the busy guard
    System.IO.File.WriteAllText(pend, "0");
    check("close early: one answer, no reward", cbs(), "F");
    check("close early: busy freed", "" + CityBlast.MockAds.RewardedBusy, "False");
    check("close early: second tap ignored while open", "" + nlog("rv_busy:t_close"), "1");
    check("close early: logged cancel", "" + nlog("rv_cancel:t_close"), "1");
    check("release flags restored", "" + CityBlast.Services.RewardedOn + CityBlast.Store.asRelease + (CityBlast.Services.Ads is CityBlast.StubAds), "FalseFalseTrue");
  } else {
    CityBlast.Services.log.Clear();
    check("default switch OFF", "" + CityBlast.Services.RewardedOnDefault + CityBlast.Services.RewardedOn, "FalseFalse");
    // release build, no SDK: no rewarded button anywhere
    CityBlast.Store.asRelease = true; CityBlast.Services.Ads = new CityBlast.StubAds(); CityBlast.Services.RewardedOn = false;
    check("release, stub: available", "" + CityBlast.MockAds.RewardedAvailable(), "False");
    check("release: booster +1 offered", "" + CityBlast.OfferTiming.RvBooster(20, true, 0, CityBlast.MockAds.RewardedAvailable(), false), "False");
    // release build, SDK set but switch OFF: still nothing, the SDK is never asked
    var fk = new CityBlast.FakeAds(CityBlast.FakeAds.Mode.Complete); CityBlast.Services.Ads = fk;
    check("release, sdk, switch off: available", "" + CityBlast.MockAds.RewardedAvailable(), "False");
    show("t_off");
    check("switch off: tap answers no reward, sdk not shown", cbs() + fk.shows, "F0");
    CityBlast.Services.log.Clear();
    // switch ON
    CityBlast.Services.RewardedOn = true;
    check("switch on: available", "" + CityBlast.MockAds.RewardedAvailable(), "True");
    check("booster +1: stock 0", "" + CityBlast.OfferTiming.RvBooster(20, true, 0, CityBlast.MockAds.RewardedAvailable(), false), "True");
    check("booster +1: stock 2 / used this try", "" + CityBlast.OfferTiming.RvBooster(20, true, 2, true, false) + CityBlast.OfferTiming.RvBooster(20, true, 0, true, true), "FalseFalse");
    show("t_ok"); check("complete: one reward", cbs() + fk.shows, "T1"); CityBlast.Services.log.Clear();
    fk.mode = CityBlast.FakeAds.Mode.DoubleReward; show("t_dbl"); check("double reward + double close: one reward", cbs(), "T"); CityBlast.Services.log.Clear();
    fk.mode = CityBlast.FakeAds.Mode.LateReward; show("t_late"); check("reward after close (grace): one reward", cbs(), "T"); CityBlast.Services.log.Clear();
    fk.mode = CityBlast.FakeAds.Mode.Error; show("t_err"); check("error: one answer, no reward", cbs(), "F");
    check("error: busy freed", "" + CityBlast.MockAds.RewardedBusy, "False"); CityBlast.Services.log.Clear();
    fk.mode = CityBlast.FakeAds.Mode.NoFill;
    check("no fill: available", "" + CityBlast.MockAds.RewardedAvailable(), "False");
    check("no fill: win/lose/booster buttons", "" + CityBlast.OfferTiming.RvBooster(20, true, 0, CityBlast.MockAds.RewardedAvailable(), false), "False");
    // closed mid-ad: no answer yet (grace), the guard blocks a second ad
    fk.mode = CityBlast.FakeAds.Mode.CloseEarly; fk.shows = 0;
    show("t_close"); show("t_close");
    check("close early: no answer inside grace", cbs(), "");
    check("close early: busy, 1 ad shown", "" + CityBlast.MockAds.RewardedBusy + fk.shows, "True1");
    System.IO.File.WriteAllText(pend, "1");
    outp.Append("(run again in >= 2 s for the close-early answer)\n");
  }
} catch (Exception e) { bad++; outp.Append("EXC " + e + "\n"); }
finally { CityBlast.Services.Ads = ads0; CityBlast.Services.RewardedOn = on0; CityBlast.Store.asRelease = rel0; }
System.IO.File.WriteAllText("/tmp/cbm/u265.txt", outp.ToString());
return (bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all) + "\n" + outp;
