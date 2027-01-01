// U-344(2) (PREP 01/01 23:06): the wait from the last BLAST to the Lose card when nothing is left to play (no TNT, no booster).
// The BODY of an MCP execute_code call (Play mode, Home on screen, no level open). Not in Assets. C# 6. Load it with the reflection
// loader (memory: bench-loader-reflection). No LivesConfig (off for the run), no boosters (stock 0, all unlocked, every lesson done).
// Jobs: /tmp/cbm/u344-jobs.txt, one batch a line "<positions> <runs> [mode] [knobs]", positions "31-51" or "31,32,40" (play positions,
// not file numbers), default "31-51 2 shadow" (42 tries; a loaded machine runs a level's world at ~1/7 of real time, ~100 s a try: then
// split it, "31-41 2 shadow" and "42-51 2 shadow" in two calls). knobs (PREP 02/01): "LoseRestV=0.08,LoseHold=1.5", Game's float
// statics whose names start with Lose (LoseAfter LoseHold LoseRestV LoseStillV LoseFallV LoseFallW LoseMoveV LoseKeepV LoseReachT
// LosePad LoseKeepPad LoseKeepCreep LoseEdgeDrop LoseEdgeTilt; PREP 02/01 03:xx, each back to the rule of the build of 02/01 01:2x:
// LoseJitter=0 no average motion, LoseMargLoose=1 a marginal part awake makes its building loose, LoseFallH=-1 a body coming down
// stops the rule, LoseHard7=0 hard7 levels keep the old wait; the guards of the third review, 100 = off: LoseBondU=0.8 bond peak,
// LoseCrushF=0.5 crush peak, LoseDrift=0.02 / LoseDriftDeg=0.5 creep during the hold, LoseJitterV=0.5 fastest jitter; of the fourth
// (PREP 02/01 05:xx): LoseShowV=1 a block or fragment above the ground line whose fastest point is faster than this stops the rule ("falling": the card never comes
// while a building is still coming down; 100 = off), LoseGuardV=0 the speed floor of the rubble near a protected piece or a drum
// (0.1 = the third review), LoseHit=1 an impact since the last check (0 = off); of the fifth (PREP 02/01 06:xx): LoseAccel=1 a
// half-down part's drift over the hold carried on at a constant acceleration (0 = at its rate only), LoseBudget=1 the fragment budget
// counts every block rubble may break and a sunk part may rest on a fragment at any depth (0 = the fourth review's)), set for that
// batch only and put back at the end
// (Game.LoseDefaults also puts them back on every Play). mode shadow = Game.earlyLoseShadow: the old wait decides the end and the
// rule only notes when it would have opened the card (Game.earlyLoseAt), so each try gives both times and whether the end it waited
// for is the loss the rule called; on = the rule live (the card comes when it holds); off = Game.earlyLose false (the wait before
// U-344). rshadow / ron: the same, and the first Lose card that offers Play On takes it (free, Game.RescueAd: +TNT, one more wave,
// Game.rescued), the new TNT go on random taps, BLAST: that end is a line of its own ("[rescued]"), with the card's Play On side gone;
// it counts as one more try in the batch line (tries, lose, p95, held, CHANGED pool both ends). Only shadow / rshadow test the
// result: in on / ron the rule opens the card, so the early key and the end key come from the same frame (CHANGED 0 by construction).
// A try: all the level's TNT in ONE BLAST, placed by strategy r % 3: 0 random taps on the target buildings, 1 random taps on their
// lowest 4 m, 2 the first half of the level's plan + the rest at random (near misses: the late falls the rule must not cut).
// Seeded (position * 100 + r). If the wave ends back in Plan (a TNT did not place), the rest goes on random taps, BLAST (<= 3 waves).
// Writes /tmp/cbm/u344.txt: "map ..." first, then one line a try
//   "<pos> L<slot> r<k> s<strategy> <WIN|LOSE|OOPS> pct <p> w<n> | full <s> early <s|-> | real full <s> early <s|-> [CHANGED] [mode] why <w>"
// (seconds after the last BLAST, game time; real = EditorApplication time; why = held, ok (settled at the last check, not yet for
// LoseHold s), none (the rule never ran: the wave ended first, or something was left to play) or the last reason LoseSettled
// said no: hard7 (LoseHard7 0) timer oops falling (a body above the ground line faster than LoseShowV, or LoseFallH < 0) "keep
// moves" "keep drift" "keep hit" "keep bond" "drum moves" "drum drift" "drum hit" "near keep" "near drum" "budget keep" "budget
// drum" "loose near keep" "loose near drum" "keep limit" "keep latent" score "pct may cross" "stand may cross"; then "| info" =
// Game.loseInfo of the last check: bound (the score if every loose building and marginal part came down), lo (the score if every
// part that may right itself did and every part down by the ground line were pushed back over it), now (the score then), loose
// buildings / buildings, marginal parts, rubble on the move, falling bodies, downed piers; "| fastest fall <body> y v"; "| loose
// <bid> <why> <body> v <v>" for up to 8 loose buildings (why: r part not still, d part drifting during the hold, h an impact since
// the last check, u bond peak over LoseBondU, c crush peak over LoseCrushF, g marginal awake (a pier, or any with LoseMargLoose 1),
// m rubble reaching a part, p downed pier not still, q rubble reaching a pier, b a part resting on a fragment while the fragment
// budget is short, x reached by the loose building named next); "timer <n> next +<s> s" when one is due); a try the rule held in
// also gets "| card <early> -> <end> pct <early %>": Game.earlyLoseCard (Game.LoseCardKey when it held: "c<n>" the sides of the
// Play On / near-loss / "So Close!" lines, "s<standing>/<buildings> <bid of the ring>") and Game.loseEndCard, the same key Lose
// stored for the card it opened (its pct, StillStanding then),
// one "batch" line per batch:
//   "batch <line>: tries n, lose n, p95 new <s> max <s> (game), p95 new <s> (real), early held n, CHANGED n"
// new = early if the rule held first, else full. CHANGED = the rule held but the try did not end as that loss (a win or an OOPS
// came later, or the card's key changed: another side of a pct line, another "still standing" line or ring): must be 0 (QUEUE U-344:
// no try ends otherwise than with the full wait). p95 new <= 8 s. "DONE" last.
// The real save (PlayerPrefs + Save.D), LivesConfig.On and the Game flags are put back at the end. Stop: "stop" in /tmp/cbm/u344-stop.txt.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF); var fBusy = typeof(CityBlast.App).GetField("busy", BF);
var fStock = tG.GetField("stock", BF); var fLose = tG.GetField("lose", BF); var fClear = tG.GetField("clearR", BF); var fPct = tG.GetField("pct", BF);
var fWave = tG.GetField("wave", BF); var fLastBlast = tG.GetField("lastBlastT", BF);
var mPlace = tG.GetMethod("Place", BF); var mBlast = tG.GetMethod("Blast", BF); var mEnd = tG.GetMethod("EndTutor", BF);
var fEarlyAt = tG.GetField("earlyLoseAt", BF); var fEarly = tG.GetField("earlyLose", BF | System.Reflection.BindingFlags.Static); var fShadow = tG.GetField("earlyLoseShadow", BF | System.Reflection.BindingFlags.Static);
var fWhy = tG.GetField("loseWhy", BF); var fInfo = tG.GetField("loseInfo", BF); var fDiag = tG.GetField("LoseDiag", BF | System.Reflection.BindingFlags.Static);
var fEarlyPct = tG.GetField("earlyLosePct", BF); var fEarlyCard = tG.GetField("earlyLoseCard", BF); var fEndCard = tG.GetField("loseEndCard", BF);
var mRescueAd = tG.GetMethod("RescueAd", BF); var fRescued = tG.GetField("rescued", BF);
foreach (var o in new object[] { fGame, fBusy, fStock, fLose, fClear, fPct, fWave, fLastBlast, mPlace, mBlast, mEnd, fEarlyAt, fEarly, fShadow, fWhy, fInfo, fDiag, fEarlyPct, fEarlyCard, fEndCard, mRescueAd, fRescued })
  if (o == null) return "a member was renamed (or U-344 is not compiled in): read the GetField / GetMethod lines";
if (CityBlast.App.I == null || !EditorApplication.isPlaying) return "enter Play first";
string outp = "/tmp/cbm/u344.txt", jf = "/tmp/cbm/u344-jobs.txt", sf = "/tmp/cbm/u344-stop.txt";
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, ""); if (System.IO.File.Exists(sf)) System.IO.File.Delete(sf);
System.Action<string> W = s => System.IO.File.AppendAllText(outp, s + "\n");
var inv = System.Globalization.CultureInfo.InvariantCulture;
System.Func<double, string> F2 = v => v.ToString("0.00", inv);
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
System.IO.File.WriteAllText("/tmp/cbm/u344-save.txt", save0);
bool lives0 = CityBlast.LivesConfig.On, early0 = (bool)fEarly.GetValue(null), shadow0 = (bool)fShadow.GetValue(null), diag0 = (bool)fDiag.GetValue(null);
// the tries: (position, run, batch)
var lines = System.IO.File.Exists(jf) ? System.IO.File.ReadAllLines(jf) : new[] { "31-51 2 shadow" };
var tPos = new List<int>(); var tRun = new List<int>(); var tBatch = new List<int>(); var bMode = new List<string>(); var bText = new List<string>();
int nLv = CityBlast.App.I.levels.Count;
// the Lose* knobs: their values now (put back at the end and before every try), each batch's own
var knobF = new Dictionary<string, System.Reflection.FieldInfo>(); var knob0 = new Dictionary<string, float>();
foreach (var f in tG.GetFields(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public))
  if (f.FieldType == typeof(float) && f.Name.StartsWith("Lose")) { knobF[f.Name] = f; knob0[f.Name] = (float)f.GetValue(null); }
var bKnobs = new List<List<KeyValuePair<string, float>>>();
System.Action knobsBack = () => { foreach (var kv in knob0) knobF[kv.Key].SetValue(null, kv.Value); };
foreach (var ln in lines) {
  var p = ln.Trim().Split(new[] { ' ', '\t' }, System.StringSplitOptions.RemoveEmptyEntries); if (p.Length < 2) continue;
  int runs; if (!int.TryParse(p[1], out runs) || runs < 1) continue;
  var ps = new List<int>();
  foreach (var part in p[0].Split(',')) { var ab = part.Split('-'); int a, b; if (!int.TryParse(ab[0], out a)) continue; b = a; if (ab.Length > 1) int.TryParse(ab[1], out b); for (int q = a; q <= b; q++) if (q >= 1 && q <= nLv) ps.Add(q); }
  if (ps.Count == 0) continue;
  var kn = new List<KeyValuePair<string, float>>();
  if (p.Length > 3) foreach (var kw in p[3].Split(',')) { var kp = kw.Split('='); float kvv;
    if (kp.Length != 2 || !knobF.ContainsKey(kp[0]) || !float.TryParse(kp[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out kvv)) return "bad knob '" + kw + "' in: " + ln.Trim() + " (knobs: " + string.Join(" ", new List<string>(knobF.Keys).ToArray()) + ")";
    kn.Add(new KeyValuePair<string, float>(kp[0], kvv)); }
  bKnobs.Add(kn);
  bMode.Add(p.Length > 2 ? p[2] : "shadow"); bText.Add(ln.Trim());
  foreach (var q in ps) for (int r = 0; r < runs; r++) { tPos.Add(q); tRun.Add(r); tBatch.Add(bMode.Count - 1); } }
if (tPos.Count == 0) return "no job in " + jf;
CityBlast.LivesConfig.On = false;   // after the job lines: a bad line returns with nothing changed
{ var sb = new System.Text.StringBuilder("map"); for (int i = 0; i < nLv; i++) sb.Append(" " + (i + 1) + "=L" + CityBlast.App.I.levels[i].slot); W(sb.ToString()); }
// per batch: new waits of the LOSE tries (game, real), held count, changed count, tries
var bNewG = new List<List<double>>(); var bNewR = new List<List<double>>(); var bHeld = new List<int>(); var bChanged = new List<int>(); var bTries = new List<int>(); var bMax = new List<double>();
for (int i = 0; i < bMode.Count; i++) { bNewG.Add(new List<double>()); bNewR.Add(new List<double>()); bHeld.Add(0); bChanged.Add(0); bTries.Add(0); bMax.Add(0); }
System.Func<List<double>, double> p95 = l => { if (l.Count == 0) return -1; var s = new List<double>(l); s.Sort(); return s[Mathf.Clamp(Mathf.CeilToInt(0.95f * s.Count) - 1, 0, s.Count - 1)]; };
System.Action<int> batchLine = bi => W("batch " + bText[bi] + ": tries " + bTries[bi] + ", lose " + bNewG[bi].Count + ", p95 new " + F2(p95(bNewG[bi])) + " max " + F2(bMax[bi]) + " (game), p95 new " + F2(p95(bNewR[bi])) + " (real), early held " + bHeld[bi] + ", CHANGED " + bChanged[bi]);
System.Func<double> now = () => EditorApplication.timeSinceStartup;
System.Func<CityBlast.Game> game = () => fGame.GetValue(CityBlast.App.I) as CityBlast.Game;
System.Action restore = () => { PlayerPrefs.SetString(key0, save0); PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0);
  CityBlast.LivesConfig.On = lives0; fEarly.SetValue(null, early0); fShadow.SetValue(null, shadow0); fDiag.SetValue(null, diag0); knobsBack(); };
// random taps on target members until the stock is out (low: hit point under 4 m)
System.Func<CityBlast.Game, System.Random, bool, int> taps = (g, rnd, low) => {
  var cam = Camera.main; var byRb = new Dictionary<Rigidbody, CityBlast.Member>(); int placed = 0;
  foreach (var m in g.sim.blocks) if (m.rb != null && !byRb.ContainsKey(m.rb)) byRb[m.rb] = m;
  for (int tr = 0; tr < 5000 && (int)fStock.GetValue(g) > 0; tr++) {
    RaycastHit h; var ray = cam.ScreenPointToRay(new Vector3((float)rnd.NextDouble() * cam.pixelWidth, (float)rnd.NextDouble() * cam.pixelHeight, 0f));
    if (!Physics.Raycast(ray, out h, 500f) || h.collider.attachedRigidbody == null) continue;
    if (low && h.point.y > 4f) continue;
    CityBlast.Member hit; if (!byRb.TryGetValue(h.collider.attachedRigidbody, out hit)) continue;
    if (hit.anchor || hit.keep || hit.prop || hit.dead) continue;
    if ((bool)mPlace.Invoke(g, new object[] { hit, h.point, h.normal })) placed++; }
  return placed; };
System.Func<CityBlast.Game, int> planHalf = g => { int placed = 0, half = (g.L.plan.Count + 1) / 2;
  for (int i = 0; i < half && (int)fStock.GetValue(g) > 0; i++) { var kv = g.L.plan[i]; var m = g.sim.blocks[kv.Key]; if (m.dead || m.rb == null) continue;
    var pw = m.P + m.Q * (Quaternion.Inverse(m.d.q) * (kv.Value - m.d.p)); var n = pw - m.P; n.y = 0;
    if ((bool)mPlace.Invoke(g, new object[] { m, pw, n.sqrMagnitude > 1e-6f ? n.normalized : Vector3.forward })) placed++; }
  return placed; };
int k = 0, stage = 0, waves = 0, wCap = 3, placedN = 0, resc = 0; double t0 = 0, tTry = 0, blastR = -1, earlyR = -1, cardR = -1; float blastG = -1, cardG = -1; System.Random rng = null;
EditorApplication.CallbackFunction cb = null;
cb = () => {
  try {
  if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
  EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
  bool stop = System.IO.File.Exists(sf);
  if (k >= tPos.Count || stop) {
    for (int bi = 0; bi < bMode.Count; bi++) batchLine(bi);
    restore(); CityBlast.App.I.GoHome(0, true, true); System.IO.File.Delete("/tmp/cbm/u344-save.txt");
    W(stop ? "STOPPED" : "DONE"); EditorApplication.update -= cb; return; }
  int pos = tPos[k], run = tRun[k], bt = tBatch[k]; string mode = bMode[bt];
  bool rMode = mode.StartsWith("r"); string bMd = rMode ? mode.Substring(1) : mode;
  if (stage == 0) {
    if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
    var d = CityBlast.Save.D;
    foreach (var bd in CityBlast.Boosters.All) { CityBlast.SaveData.Set(d.bseen, bd.key, 1); CityBlast.SaveData.Set(d.bst, bd.key, 0); }
    foreach (var it in CityBlast.Intros.All) { var mk = d.Intro(it.id); mk.c = 1; mk.f = 1; }
    d.Intro("rotate").f = 1; d.pick = new CityBlast.PickHold(); d.resc = new CityBlast.RescueHold(); CityBlast.Save.Write();
    fEarly.SetValue(null, bMd != "off"); fShadow.SetValue(null, bMd == "shadow"); fDiag.SetValue(null, true);
    knobsBack(); foreach (var kv in bKnobs[bt]) knobF[kv.Key].SetValue(null, kv.Value);
    rng = new System.Random(pos * 100 + run); waves = 0; wCap = 3; placedN = 0; resc = 0; blastR = earlyR = cardR = -1; blastG = cardG = -1;
    CityBlast.App.I.PlayLevel(pos - 1, true, true); t0 = tTry = now(); stage = 1; return; }
  var g = game();
  if (now() - tTry > (rMode ? 360 : 180)) { W(pos + " r" + run + " TIMEOUT stage " + stage + (g != null ? " phase " + g.phase : "")); k++; stage = 0; return; }
  if (g == null || g.levelIdx != pos - 1 || g.sim == null || g.L == null) return;
  // 1 (and back in Plan with TNT left): place, BLAST
  if (stage == 1 || (stage == 2 && g.phase == CityBlast.Game.Phase.Plan && waves < wCap)) {
    if (g.phase != CityBlast.Game.Phase.Plan || (bool)fBusy.GetValue(CityBlast.App.I) || now() - t0 < 1.0) return;
    mEnd.Invoke(g, null);
    int st = run % 3;
    if (waves == 0 && st == 2) placedN += planHalf(g);
    placedN += taps(g, rng, waves == 0 && st == 1);
    if (placedN == 0 && waves == 0) { W(pos + " r" + run + " NOPLACE"); k++; stage = 0; return; }
    mBlast.Invoke(g, null); waves++; stage = 2; t0 = now(); blastR = now(); earlyR = -1; return; }
  if (stage == 2) {
    float lb = (float)fLastBlast.GetValue(g), ea = (float)fEarlyAt.GetValue(g);
    if (earlyR < 0 && ea >= 0 && ea >= lb) earlyR = now();
    if (g.phase != CityBlast.Game.Phase.Done) return;
    cardR = now(); cardG = g.sim.gameT;
    float pct = (float)fPct.GetValue(g), coll = g.sim.Collateral();
    bool win = fClear.GetValue(g) != null, oops = !win && coll > g.L.keepMax;
    string res = win ? "WIN" : oops ? "OOPS" : "LOSE";
    bool held = ea >= 0 && ea >= lb;
    double full = cardG - lb, early = held ? ea - lb : -1;
    double fullR = cardR - blastR, earlyRs = held && earlyR >= 0 ? earlyR - blastR : -1;
    string cardE = held ? ((fEarlyCard.GetValue(g) as string) ?? "") : "", cardF = held && res == "LOSE" ? ((fEndCard.GetValue(g) as string) ?? "") : "";
    float pctE = (float)fEarlyPct.GetValue(g);
    bool changed = held && (res != "LOSE" || cardE != cardF);
    string why = held ? "held" : (fWhy.GetValue(g) as string) ?? ""; if (why == "") why = "none";
    string info = (fInfo.GetValue(g) as string) ?? "";
    bTries[bt]++; if (held) bHeld[bt]++; if (changed) bChanged[bt]++;
    if (res == "LOSE") { double ng = held ? Mathf.Min((float)early, (float)full) : full, nr = held && earlyRs >= 0 ? earlyRs : fullR; bNewG[bt].Add(ng); bNewR[bt].Add(nr); if (ng > bMax[bt]) bMax[bt] = ng; }
    W(pos + " L" + g.L.slot + " r" + run + " s" + (run % 3) + " " + res + " pct " + F2(pct * 100) + " w" + waves + " | full " + F2(full) + " early " + (held ? F2(early) : "-") + " | real full " + F2(fullR) + " early " + (earlyRs >= 0 ? F2(earlyRs) : "-") + (changed ? " CHANGED" : "") + " [" + mode + (resc > 0 ? " rescued" : "") + "] why " + why + (info != "" ? " | info " + info : "") + (held ? " | card " + cardE + " -> " + (cardF != "" ? cardF : res) + " pct " + F2(pctE * 100) : ""));
    // rshadow / ron: the first Lose card that offers Play On (Game.Lose: not rescued, >= RescueMinPct) takes it, free; the new TNT
    // go on random taps and BLAST (stage 1), that end is the next line
    // (Lose's own test too: a block left to place on, else the card has no Play On; PREP 02/01 06:xx review)
    bool placeable = g.sim.blocks.Exists(b => !b.dead && !b.anchor && !b.keep && b.rb != null);
    if (rMode && resc == 0 && res == "LOSE" && placeable && fLose.GetValue(g) != null && !(bool)fRescued.GetValue(g) && CityBlast.UI.PctInt(pct) >= CityBlast.Economy.RescueMinPct) {
      mRescueAd.Invoke(g, null); resc = 1;
      // the continuation gets its own up to 3 waves (else one that lands back in Plan after 3 waves stalls till the timeout)
      if (g.phase == CityBlast.Game.Phase.Plan && (int)fStock.GetValue(g) > 0) { stage = 1; wCap = waves + 3; t0 = now(); return; }
      W(pos + " r" + run + " RESCUE did not go back to Plan (phase " + g.phase + ")"); }
    stage = 3; t0 = now(); return; }
  if (stage == 3 && now() - t0 > 0.6) { k++; stage = 0; }
  } catch (System.Exception e) { W("ERR " + e); restore(); EditorApplication.update -= cb; }
};
EditorApplication.update += cb;
return "u344 on: " + tPos.Count + " tries, " + bMode.Count + " batch(es); save in /tmp/cbm/u344-save.txt until DONE";
