// U-261 player groups / ceilings: the BODY of an MCP execute_code call (any mode). Not in Assets. Pure OfferTiming logic on made-up
// states ("save giả từng nhóm"): no Save, no clock, no UI touched. Numbers typed by hand (not read from Economy.cs).
// Writes /tmp/cbm/u261.txt, returns "FAIL n/all" or "OK all".
var outp = new System.Text.StringBuilder(); int bad = 0, all = 0;
Action<string, string, string> check = (name, got, want) => { all++; bool ok = got == want; if (!ok) bad++; outp.Append((ok ? "ok   " : "FAIL ") + name + " | " + got + (ok ? "" : " | want " + want) + "\n"); };
long T0 = 1800000000L; int D0 = (int)(T0 / 86400);
Func<int, long, int, CityBlast.OfferCtx> ctx = (beaten, now, sess) => new CityBlast.OfferCtx {
  beaten = beaten, now = now, day = (int)(now / 86400), canSell = true, boostersOpen = 1, piggy = 0, piggyCap = 5000, sess = sess };
Func<CityBlast.OfferPick, string> pk = p => p.kind == CityBlast.OfferKind.None ? "none" : p.kind + ":" + (p.id ?? "");
try {
  // N1: 8 beaten, nothing
  var s = new CityBlast.OfferState(); var c = ctx(8, T0, 1);
  check("N1 L8 Home", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "none");
  // L10 Home (Next via Home): Starter opens, then not again in the same session
  s = new CityBlast.OfferState(); c = ctx(10, T0, 2);
  check("L10 Home Starter", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "Timed:starter");
  s.starter.done = true; c = ctx(20, T0 + 7200, 2);
  check("same session, Builder due", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "none");
  c = ctx(20, T0 + 7200, 3);
  check("next session Builder", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "Timed:progress_1");
  // 2 per day: a third pack on the same day waits
  s.progress1.done = true; c = ctx(30, T0 + 4 * 3600, 4);
  bool sameDay = (int)((T0 + 4 * 3600) / 86400) == (int)(T0 / 86400);
  check("3rd pack same day", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), sameDay ? "none" : "Timed:progress_2");
  c = ctx(30, T0 + 26 * 3600, 5);
  check("next day Master", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "Timed:progress_2");
  // N5: one real purchase 1 h ago -> quiet; 73 h ago -> ok
  s = new CityBlast.OfferState(); c = ctx(10, T0, 6); c.livePays = 1; c.lastPayT = T0 - 3600;
  check("N5 1h after first buy", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "none");
  c.lastPayT = T0 - 73 * 3600;
  check("N5 73h after first buy", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "Timed:starter");
  // N6: 3 purchases, last pack 2 h ago -> waits 3 days
  s = new CityBlast.OfferState(); s.lastPop = T0 - 7200; c = ctx(10, T0, 7); c.livePays = 3; c.lastPayT = T0 - 10 * 86400;
  check("N6 2h after a pack", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "none");
  s.lastPop = T0 - 3 * 86400 - 1;
  check("N6 3d after a pack", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "Timed:starter");
  // pending purchase -> nothing by itself
  s = new CityBlast.OfferState(); c = ctx(10, T0, 8); c.buying = true;
  check("buying", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "none");
  // N7: back after 3 days -> gift, that session sells nothing (Home nor Lose card); not again within 14 days
  s = new CityBlast.OfferState(); s.lastSeenDay = D0 - 3;
  check("N7 back 3d", CityBlast.OfferTiming.OnSession(ref s, D0, 9, 12).ToString(), "True");
  c = ctx(12, T0, 9);
  check("N7 session Home", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "none");
  check("N7 session Lose packs", CityBlast.OfferTiming.Rescue(ref s, 12, 0.8f, false, true, true, true, 9, D0).Length.ToString(), "0");
  s.lastSeenDay = D0 + 2;
  check("N7 again 5d later (<14)", CityBlast.OfferTiming.OnSession(ref s, D0 + 5, 10, 12).ToString(), "False");
  var s2 = new CityBlast.OfferState(); s2.lastSeenDay = D0 - 2;
  check("away 2d", CityBlast.OfferTiming.OnSession(ref s2, D0, 11, 12).ToString(), "False");
  var s3 = new CityBlast.OfferState();
  check("first session ever", CityBlast.OfferTiming.OnSession(ref s3, D0, 1, 0).ToString() + " first" + (s3.firstDay == D0), "False firstTrue");
  // Piggy: asks once at 3,000, again when full
  s = new CityBlast.OfferState(); s.starter.done = true; s.progress1.done = true; s.progress2.done = true;
  c = ctx(22, T0, 12); c.piggy = 3000;
  check("piggy 3000", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "Piggy:piggy_bank");
  c = ctx(24, T0 + 2 * 86400, 13); c.piggy = 3300;
  check("piggy 3300 again", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "none");
  c = ctx(34, T0 + 4 * 86400, 14); c.piggy = 5000;
  check("piggy full", pk(CityBlast.OfferTiming.OnHome(ref s, ref c)), "Piggy:piggy_bank");
  // Lose card packs: near loss only, not on L32/33/35/36, 2 per session, Mega first from the 2nd near loss in a row
  s = new CityBlast.OfferState();
  CityBlast.OfferTiming.NoteLoss(ref s, 12, 0.65f, false);
  check("pack at 65%", CityBlast.OfferTiming.Rescue(ref s, 12, 0.65f, false, true, true, true, 20, D0).Length.ToString(), "0");
  CityBlast.OfferTiming.NoteLoss(ref s, 12, 0.75f, false);
  check("pack at 75%", string.Join(",", CityBlast.OfferTiming.Rescue(ref s, 12, 0.75f, false, true, true, true, 20, D0)), "rescue_pack,rescue_mega");
  CityBlast.OfferTiming.NoteLoss(ref s, 12, 0.78f, false);
  check("2nd near loss Mega first", string.Join(",", CityBlast.OfferTiming.Rescue(ref s, 12, 0.78f, false, true, true, true, 20, D0)), "rescue_mega,rescue_pack");
  CityBlast.OfferTiming.NoteLoss(ref s, 12, 0.80f, false);
  check("3rd card this session", CityBlast.OfferTiming.Rescue(ref s, 12, 0.80f, false, true, true, true, 20, D0).Length.ToString(), "0");
  check("next session", CityBlast.OfferTiming.Rescue(ref s, 12, 0.80f, false, true, true, true, 21, D0).Length.ToString(), "2");
  var s4 = new CityBlast.OfferState();
  check("L33 off", CityBlast.OfferTiming.Rescue(ref s4, 33, 0.80f, false, true, true, true, 20, D0).Length.ToString(), "0");
  check("L34 on", CityBlast.OfferTiming.Rescue(ref s4, 34, 0.80f, false, true, true, true, 20, D0).Length.ToString(), "2");
  check("OOPS", CityBlast.OfferTiming.Rescue(ref s4, 34, 0.80f, true, true, true, true, 20, D0).Length.ToString(), "0");
  CityBlast.OfferTiming.NoteWin(ref s, 12);
  check("win ends row", s.nearN.ToString(), "0");
  // U-273: N1 free rescue is gone (no method, no const); the first near loss is like every later one
  check("no FreeRescue", (typeof(CityBlast.OfferTiming).GetMethod("FreeRescue") == null).ToString()
    + (typeof(CityBlast.Economy).GetField("FreeRescueFromLevel") == null), "TrueTrue");
  var s5 = new CityBlast.OfferState();
  CityBlast.OfferTiming.NoteLoss(ref s5, 12, 0.75f, false);
  check("first near loss L12 packs", CityBlast.OfferTiming.Rescue(ref s5, 12, 0.75f, false, true, true, true, 30, D0).Length.ToString() + " used" + s5.freeRescueUsed, "2 usedFalse");
  // Next via Home
  check("NextViaHome", "" + CityBlast.OfferConfig.NextViaHome(10) + CityBlast.OfferConfig.NextViaHome(20) + CityBlast.OfferConfig.NextViaHome(30) + CityBlast.OfferConfig.NextViaHome(11) + CityBlast.OfferConfig.NextViaHome(40), "TrueTrueTrueFalseFalse");
} catch (Exception e) { bad++; outp.Append("EXC " + e + "\n"); }
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText("/tmp/cbm/u261.txt", outp.ToString());
return (bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all) + "\n" + outp;
