// U-343 (the game goes on past the last level: LevelLoop.cs): the BODY of an MCP execute_code call (Play mode, App started). Not
// in Assets. C# 6. Three jobs:
//   A  the real path (App.levels, N levels), LevelLoop's own rules on a state of the bench: 20 seeds x 500 positions past N, the
//      player having won every level. Each pick in the group of its position's tier (Super Hard = boss, Hard = hard, Rest =
//      JSON tier R, Easy / Normal = the others), its flags matching; never the level just before; a group with more levels than
//      its positions in 15 in a row never brings one back within 15; every group goes round all of its levels before one
//      comes back; the same seed gives the same 500 again, another seed another order.
//   B  a build going from 100 to 120 levels (made-up list on the curve, slots 1-120): players on 95, 100, 101 (nothing tried
//      there), 101 (a loop level tried there: kept) and 130. Before 101: 101-120 in order at 101-120, the loop from 121. The
//      kept one: it at 101, 102-120 as the path, L101 at the first Normal position from 121. On 130: each new level once, at the
//      first positions of its group from 130 on, in play order. Everywhere: never the level just before, the tier's group.
//   C  the game on the real save (put back at the end, also on an error; LevelLoop.On set back): off = as before (Info past
//      the last level null, SlotAt(999) 999); on, with a save at the end (level = N, no loop state, every level won): Info(N)
//      a level of the tier of N+1, SlotAt agrees, the seed drawn and saved, the same level after a save reload; Play starts
//      position N+1 on it (HUD "Level N+1", LoopState.at / slot), Home says "Level N+1", a second Play keeps it, a win
//      (Game.Win) moves on: the record has it, the next position a different level of its tier, the Map shows both nodes.
// Writes /tmp/cbm/u343.txt: "ok"/"FAIL" lines and notes, "OK n" or "FAIL bad/all", "DONE" last; shot /tmp/cbm/u343-map.png.
Application.runInBackground = true;
var BF = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public;
var fBusy = typeof(CityBlast.App).GetField("busy", BF); var mWin = typeof(CityBlast.Game).GetMethod("Win", BF);
var fHome = typeof(CityBlast.Screens).GetField("home", BF); var fMap = typeof(CityBlast.Screens).GetField("map", BF);
var fOff = typeof(CityBlast.Screens).GetField("mapChapterOffset", BF);
foreach (var o in new object[] { fBusy, mWin, fHome, fMap, fOff }) if (o == null) return "a private member was renamed: read the GetField / GetMethod lines";
string outp = "/tmp/cbm/u343.txt"; System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText(outp, "");
System.Action<string> W = wLine => System.IO.File.AppendAllText(outp, wLine + "\n");
int bad = 0, all = 0;
System.Action<string, bool, string> check = (cName, cOk, cGot) => { all++; if (!cOk) bad++; W((cOk ? "ok   " : "FAIL ") + cName + " | " + cGot); };
string key0 = CityBlast.Save.Key, save0 = PlayerPrefs.GetString(key0, ""), d0 = JsonUtility.ToJson(CityBlast.Save.D);
bool on0 = CityBlast.LevelLoop.On;
System.Action restore = () => {
  CityBlast.LevelLoop.On = on0;
  if (string.IsNullOrEmpty(save0)) PlayerPrefs.DeleteKey(key0); else PlayerPrefs.SetString(key0, save0);
  PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); };
int G = CityBlast.LevelLoop.Groups;
// the level's own class, as LevelLoop.Path reads it (Easy and Normal: the same class)
System.Func<CityBlast.LevelInfo, int> cls = cLi => cLi.boss ? CityBlast.LevelLoop.Super : cLi.hard ? CityBlast.LevelLoop.Hard : cLi.tier == "R" ? CityBlast.LevelLoop.Rest : CityBlast.LevelLoop.Normal;
System.Func<int, int> asCls = cGrp => cGrp == CityBlast.LevelLoop.Easy ? CityBlast.LevelLoop.Normal : cGrp;
// one player on a path from position rFrom, rCount positions, each tried then won (the rules App.PlayRun and Game.Win follow):
// the path index played at each position
System.Func<CityBlast.LevelLoop.Path, CityBlast.LoopState, HashSet<int>, int, int, List<int>> run = (rPath, rSt, rWon, rFrom, rCount) => {
  var rRes = new List<int>();
  for (int rp = rFrom; rp < rFrom + rCount; rp++) {
    int rIx = CityBlast.LevelLoop.Resolve(rPath, rSt, rWon.Contains, rp, rp);
    rRes.Add(rIx); if (rIx < 0) continue;
    CityBlast.LevelLoop.Begin(rPath, rSt, rp, rp, rIx);
    if (rp > rPath.n || rSt.at == rp) CityBlast.LevelLoop.Won(rPath, rSt, rp, rIx);
    rWon.Add(rPath.slots[rIx]); }
  return rRes; };

// ---------------------------------------------------------------- A
try {
  var lvA = CityBlast.App.I.levels; var pathA = new CityBlast.LevelLoop.Path(lvA); int N = pathA.n;
  string gsz = ""; for (int g = 0; g < G; g++) gsz += CityBlast.LevelLoop.GroupName[g] + " " + pathA.members[g].Count + "  ";
  W("A: path N = " + N + ", groups " + gsz);
  var wmax = new int[G];   // most positions of a group among 15 in a row past N
  for (int a0 = N + 1; a0 <= N + 40; a0++) { var cntW = new int[G]; for (int q = a0; q < a0 + 15; q++) { int gq = pathA.GroupAt(q); if (gq >= 0) cntW[gq]++; } for (int g = 0; g < G; g++) wmax[g] = Mathf.Max(wmax[g], cntW[g]); }
  string tmap = "";
  for (int t = 0; t < G; t++) { int pT = N + 1; while (CityBlast.LevelLoop.TierAt(pT) != t) pT++; int gT = pathA.GroupAt(pT); tmap += CityBlast.LevelLoop.GroupName[t] + "->" + (gT >= 0 ? CityBlast.LevelLoop.GroupName[gT] + " (max " + wmax[gT] + " in 15)" : "none") + "  "; }
  W("A: tier -> group " + tmap);
  string easyL = ""; foreach (int ix in pathA.members[CityBlast.LevelLoop.Easy]) easyL += "L" + pathA.slots[ix] + "@" + (ix + 1) + " ";
  W("A: Easy group (tail 1): " + easyL);
  int nNeg = 0, nGroup = 0, nFlag = 0, nPrev = 0, nGap = 0, nRound = 0, nHow = 0, nFall = 0; string first = "";
  var minGap = new int[G]; for (int g = 0; g < G; g++) minGap[g] = 99999;
  string seq1 = null, seq2 = null;
  for (int sd = 1; sd <= 21; sd++) {   // 21 = seed 1 again
    var stA = new CityBlast.LoopState(); stA.seed = (sd == 21 ? 1 : sd) * 7919 + 13;
    var wonA = new HashSet<int>(); for (int q = 0; q < N; q++) wonA.Add(pathA.slots[q]);
    var lastAt = new Dictionary<int, int>(); for (int q = Mathf.Max(1, N - 14); q <= N; q++) lastAt[pathA.slots[q - 1]] = q;
    var picks = new List<int>[G]; for (int g = 0; g < G; g++) picks[g] = new List<int>();
    int prevSlot = pathA.slots[N - 1]; var sbA = new System.Text.StringBuilder(); var head = new System.Text.StringBuilder();
    for (int p = N + 1; p <= N + 500; p++) {
      string how; int ip = CityBlast.LevelLoop.Pick(pathA, stA, wonA.Contains, p, out how);
      int ix = CityBlast.LevelLoop.Resolve(pathA, stA, wonA.Contains, p, p);
      if (ix < 0 || ip != ix) { nNeg++; if (first == "") first = "seed " + sd + " p " + p + ": index " + ix + " / pick " + ip; continue; }
      int slot = pathA.slots[ix], gx = pathA.group[ix], ge = pathA.GroupAt(p);
      sbA.Append(slot).Append(',');
      if (p <= N + 30) head.Append(p).Append(':').Append(slot).Append(' ');
      if (how != "round") nHow++;
      if (ge != CityBlast.LevelLoop.TierAt(p)) nFall++;
      if (gx != ge) { nGroup++; if (first == "") first = "seed " + sd + " p " + p + ": group " + gx + " want " + ge; }
      if (ge >= 0 && cls(lvA[ix]) != asCls(ge)) { nFlag++; if (first == "") first = "seed " + sd + " p " + p + ": L" + slot + " flags not of " + CityBlast.LevelLoop.GroupName[ge]; }
      if (slot == prevSlot) { nPrev++; if (first == "") first = "seed " + sd + " p " + p + ": L" + slot + " twice in a row"; }
      int la;
      if (lastAt.TryGetValue(slot, out la) && gx >= 0) {
        minGap[gx] = Mathf.Min(minGap[gx], p - la);
        if (p - la <= CityBlast.LevelLoop.Window && pathA.members[gx].Count > wmax[gx]) { nGap++; if (first == "") first = "seed " + sd + " p " + p + ": L" + slot + " again after " + (p - la); } }
      if (gx >= 0) picks[gx].Add(slot);
      lastAt[slot] = p; prevSlot = slot;
      CityBlast.LevelLoop.Begin(pathA, stA, p, p, ix); CityBlast.LevelLoop.Won(pathA, stA, p, ix); wonA.Add(slot); }
    for (int g = 0; g < G; g++) {   // rounds: each block of |g| picks is the whole group once
      int sz = pathA.members[g].Count; if (sz == 0) continue;
      for (int b0 = 0; b0 + sz <= picks[g].Count; b0 += sz) {
        var blk = new HashSet<int>(picks[g].GetRange(b0, sz));
        if (blk.Count != sz) { nRound++; if (first == "") first = "seed " + sd + " group " + CityBlast.LevelLoop.GroupName[g] + " round at pick " + b0 + " has " + blk.Count + " of " + sz; } } }
    if (sd == 1) { seq1 = sbA.ToString(); W("A: seed 1, position:level past " + N + ": " + head); }
    if (sd == 21) seq2 = sbA.ToString(); }
  string gaps = ""; for (int g = 0; g < G; g++) gaps += CityBlast.LevelLoop.GroupName[g] + " " + (minGap[g] == 99999 ? "-" : "" + minGap[g]) + "  ";
  W("A: shortest gap between two plays of a level, by group: " + gaps + (nFall > 0 ? " (positions on a borrowed group: " + nFall + ")" : ""));
  check("A every position has a level", nNeg == 0, nNeg + (first != "" ? " (first: " + first + ")" : ""));
  check("A 100 % in the group of the tier", nGroup == 0 && nFlag == 0, "group " + nGroup + ", flags " + nFlag + (first != "" ? " (first: " + first + ")" : ""));
  check("A never the level just before", nPrev == 0, "" + nPrev);
  check("A no level back within 15 positions (groups bigger than their positions in 15)", nGap == 0, "" + nGap);
  check("A every group goes round all of its levels before one comes back", nRound == 0, "" + nRound);
  check("A the draw only (every level won: nothing new)", nHow == 0, "" + nHow);
  check("A the same seed gives the same 500", seq1 != null && seq1 == seq2, seq1 == seq2 ? "same" : "different");
  var stO = new CityBlast.LoopState(); stO.seed = 99991; var wonO = new HashSet<int>(); for (int q = 0; q < N; q++) wonO.Add(pathA.slots[q]);
  var other = run(pathA, stO, wonO, N + 1, 500); var sbO = new System.Text.StringBuilder();
  foreach (int ix in other) sbO.Append(ix >= 0 ? pathA.slots[ix] : -1).Append(',');
  check("A another seed, another order", sbO.ToString() != seq1, "");
} catch (System.Exception e) { bad++; all++; W("FAIL A: " + e); }

// ---------------------------------------------------------------- B
try {
  System.Func<int, List<CityBlast.LevelInfo>> mk = mkN => {
    var lst = new List<CityBlast.LevelInfo>();
    for (int mq = 1; mq <= mkN; mq++) {
      int tq = CityBlast.LevelLoop.TierAt(mq);
      lst.Add(new CityBlast.LevelInfo { slot = mq, name = "S" + mq, tier = mq <= 20 ? "T" : tq == CityBlast.LevelLoop.Rest ? "R" : "N",
        hard = mq > 20 && tq == CityBlast.LevelLoop.Hard, boss = mq > 20 && tq == CityBlast.LevelLoop.Super }); }
    return lst; };
  var p100 = new CityBlast.LevelLoop.Path(mk(100)); var p120 = new CityBlast.LevelLoop.Path(mk(120));
  int[] curs = { 95, 100, 101, 101, 130 }; bool[] tried = { false, false, false, true, false };
  for (int pi = 0; pi < curs.Length; pi++) {
    int c = curs[pi]; string who = "B player on " + c + (tried[pi] ? " (a loop level tried there)" : "");
    var stP = new CityBlast.LoopState(); stP.seed = 4242 + pi; var wonP = new HashSet<int>();
    run(p100, stP, wonP, 1, c - 1);   // 1 .. c-1 won on the build of 100
    int kept = 0;
    if (tried[pi]) { int ik = CityBlast.LevelLoop.Resolve(p100, stP, wonP.Contains, c, c); CityBlast.LevelLoop.Begin(p100, stP, c, c, ik); kept = p100.slots[ik]; }
    var got = run(p120, stP, wonP, c, 300);   // the build of 120 from c on
    int nPrevB = 0, nGrpB = 0;
    for (int k = 0; k < got.Count; k++) {
      int p = c + k, ix = got[k]; if (ix < 0) { nGrpB++; continue; }
      if (k > 0 && got[k - 1] >= 0 && p120.slots[got[k - 1]] == p120.slots[ix]) nPrevB++;
      if (p > 120 && p120.group[ix] != p120.GroupAt(p)) nGrpB++; }
    check(who + ": never twice in a row, the tier's group past 120", nPrevB == 0 && nGrpB == 0, "twice " + nPrevB + ", group " + nGrpB);
    var firstAt = new Dictionary<int, int>();
    for (int k = 0; k < got.Count; k++) { if (got[k] < 0) continue; int sl = p120.slots[got[k]]; if (!firstAt.ContainsKey(sl)) firstAt[sl] = c + k; }
    if (c <= 101 && !tried[pi]) {
      bool inOrder = true; string badAt = "";
      for (int p = c; p <= 120; p++) { int ix = got[p - c]; if (ix < 0 || p120.slots[ix] != p) { inOrder = false; if (badAt == "") badAt = "at " + p + " L" + (ix >= 0 ? p120.slots[ix] : -1); } }
      check(who + ": " + c + "-120 the path (101-120 the new levels in order), the loop from 121", inOrder, inOrder ? "yes" : badAt);
    } else if (tried[pi]) {
      bool okK = got[0] >= 0 && p120.slots[got[0]] == kept;
      bool okP = true; for (int p = 102; p <= 120; p++) if (got[p - c] < 0 || p120.slots[got[p - c]] != p) okP = false;
      int g101 = p120.group[100], want = 121; while (p120.GroupAt(want) != g101) want++;
      int at101; firstAt.TryGetValue(101, out at101);
      check(who + ": kept L" + kept + " at 101, 102-120 the path, L101 at " + want + " (first " + CityBlast.LevelLoop.GroupName[g101] + " position past 120)", okK && okP && at101 == want, "kept " + okK + ", path " + okP + ", L101 at " + at101);
    } else {
      bool okN = true; string badN = "";
      for (int g = 0; g < G; g++) {
        var newG = new List<int>(); foreach (int ix in p120.members[g]) if (ix >= 100) newG.Add(p120.slots[ix]);
        int pos = c, k2 = 0;
        while (k2 < newG.Count && pos < c + got.Count) {
          if (p120.GroupAt(pos) == g) { int ix = got[pos - c]; int sl = ix >= 0 ? p120.slots[ix] : -1; if (sl != newG[k2]) { okN = false; if (badN == "") badN = "at " + pos + " L" + sl + " want L" + newG[k2]; } k2++; }
          pos++; }
        if (k2 < newG.Count) { okN = false; if (badN == "") badN = CityBlast.LevelLoop.GroupName[g] + " ran out"; } }
      check(who + ": each new level at the first positions of its group from 130, in play order", okN, okN ? "yes" : badN);
    }
    int lastNew = 0; foreach (var kv in firstAt) if (kv.Key >= 101 && kv.Key <= 120) lastNew = Mathf.Max(lastNew, kv.Value);
    bool once = true; string badO = "";
    for (int sl = 101; sl <= 120; sl++) {
      if (!firstAt.ContainsKey(sl)) { once = false; if (badO == "") badO = "L" + sl + " never"; continue; }
      int cntS = 0; for (int k = 0; k < got.Count && c + k <= lastNew; k++) if (got[k] >= 0 && p120.slots[got[k]] == sl) cntS++;
      if (cntS != 1) { once = false; if (badO == "") badO = "L" + sl + " " + cntS + " times before the last new one"; } }
    check(who + ": every new level once, before the last new one has come (by " + lastNew + ")", once, once ? "yes" : badO);
  }
} catch (System.Exception e) { bad++; all++; W("FAIL B: " + e); }

// ---------------------------------------------------------------- C (staged: the game runs between the steps)
int stage = 0, N0 = CityBlast.App.I.levels.Count, slot1 = 0; double t0 = EditorApplication.timeSinceStartup;
EditorApplication.CallbackFunction cb = null;
System.Action dropCards = () => { foreach (var cn in new[] { "cleared", "lose", "offerModal", "chestModal", "dailyModal" }) { var ct = CityBlast.UI.root != null ? CityBlast.UI.root.Find(cn) : null; if (ct != null) UnityEngine.Object.DestroyImmediate(ct.gameObject); } };
System.Action finish = () => {
  try { dropCards(); restore(); if (CityBlast.App.I != null) CityBlast.App.I.GoHome(0, true, true); } catch (System.Exception) { }
  W(bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all); W("DONE"); EditorApplication.update -= cb; };
System.Func<CityBlast.Game> gameNow = () => CityBlast.App.I != null ? CityBlast.App.I.GetComponentInChildren<CityBlast.Game>() : null;
System.Func<string> homeLevel = () => {
  var hm = fHome.GetValue(CityBlast.Screens.I) as RectTransform; if (hm == null) return "(no home)";
  foreach (var hx in hm.GetComponentsInChildren<UnityEngine.UI.Text>(false)) if (hx.text.StartsWith("Level ") || hx.text == "New Levels Soon") return hx.text;
  return "(no play line)"; };
cb = () => {
  try {
    if (!EditorApplication.isPlaying) { EditorApplication.update -= cb; return; }
    EditorApplication.isPaused = false; EditorApplication.QueuePlayerLoopUpdate();
    double dt = EditorApplication.timeSinceStartup - t0;
    if (stage == 0) {
      if ((bool)fBusy.GetValue(CityBlast.App.I)) return;
      CityBlast.LevelLoop.On = false;
      CityBlast.Save.D.level = N0;
      var offInf = CityBlast.App.I.Info(N0);
      check("C off: nothing past the last level, SlotAt as before", offInf == null && CityBlast.LevelData.SlotAt(999) == 999, "Info " + (offInf == null ? "null" : "L" + offInf.slot) + ", SlotAt(999) " + CityBlast.LevelData.SlotAt(999));
      CityBlast.LevelLoop.On = true;
      CityBlast.Save.D.loop = new CityBlast.LoopState();
      foreach (var bli in CityBlast.App.I.levels) CityBlast.SaveData.Set(CityBlast.Save.D.bp, bli.slot.ToString(), 900);
      CityBlast.Save.Write();
      var inf = CityBlast.App.I.Info(N0); var pathC = CityBlast.LevelLoop.Bound; int ixC = CityBlast.LevelLoop.IndexAt(N0);
      slot1 = inf != null ? inf.slot : 0;
      check("C on: position " + (N0 + 1) + " has a level of its tier", inf != null && ixC >= 0 && pathC.group[ixC] == pathC.GroupAt(N0 + 1), inf != null ? "L" + inf.slot + " " + inf.name + " (" + CityBlast.LevelLoop.GroupName[pathC.GroupAt(N0 + 1)] + ")" : "null");
      check("C on: SlotAt agrees", CityBlast.LevelData.SlotAt(N0 + 1) == slot1, "" + CityBlast.LevelData.SlotAt(N0 + 1));
      int sd0 = CityBlast.Save.D.loop.seed; string saved = PlayerPrefs.GetString(key0, "");
      check("C on: the seed is drawn and saved", sd0 != 0 && saved.Contains("\"seed\":" + sd0), "seed " + sd0);
      CityBlast.Save.Load();
      var inf2 = CityBlast.App.I.Info(N0);
      check("C on: the same level after the save is read again (the app closed and opened)", inf2 != null && inf2.slot == slot1 && CityBlast.Save.D.loop.seed == sd0, inf2 != null ? "L" + inf2.slot : "null");
      CityBlast.App.I.PlayLevel(N0, false, true); t0 = EditorApplication.timeSinceStartup; stage = 1; return; }
    if (stage == 1 || stage == 3) {
      if (dt < 1.5 || (bool)fBusy.GetValue(CityBlast.App.I)) return;
      var gm = gameNow();
      string hudL = CityBlast.Hud.I != null ? CityBlast.Hud.I.CurrentLevelLabel : null;
      bool okG = gm != null && gm.levelIdx == N0 && gm.L != null && gm.L.slot == slot1;
      string gotG = (gm != null ? "idx " + gm.levelIdx + " L" + (gm.L != null ? gm.L.slot : -1) : "no game") + ", HUD '" + hudL + "'";
      if (stage == 1) {
        check("C Play: position " + (N0 + 1) + " on L" + slot1 + ", HUD says Level " + (N0 + 1), okG && hudL != null && hudL.Contains("Level " + (N0 + 1)), gotG);
        check("C Play: the level is kept for the position", CityBlast.Save.D.loop.at == N0 + 1 && CityBlast.Save.D.loop.slot == slot1, "at " + CityBlast.Save.D.loop.at + " slot " + CityBlast.Save.D.loop.slot);
        CityBlast.App.I.GoHome(0, false, true); t0 = EditorApplication.timeSinceStartup; stage = 2; return; }
      check("C Play again: the same level (kept)", okG, gotG);
      if (gm == null) { finish(); return; }
      mWin.Invoke(gm, null); t0 = EditorApplication.timeSinceStartup; stage = 4; return; }
    if (stage == 2) {
      if (dt < 1.0) return;
      string hl = homeLevel();
      check("C Home: 'Level " + (N0 + 1) + "', no 'New Levels Soon'", hl == "Level " + (N0 + 1), hl);
      CityBlast.App.I.PlayLevel(N0, false, true); t0 = EditorApplication.timeSinceStartup; stage = 3; return; }
    if (stage == 4) {
      if (dt < 1.2) return;
      var stC = CityBlast.Save.D.loop;
      check("C win: level count moved on, the record has the position, nothing kept", CityBlast.Save.D.level == N0 + 1 && CityBlast.LevelLoop.WonSlotAt(stC, N0 + 1) == slot1 && stC.at == 0, "level " + CityBlast.Save.D.level + ", record L" + CityBlast.LevelLoop.WonSlotAt(stC, N0 + 1) + ", at " + stC.at);
      var pastI = CityBlast.App.I.Info(N0); var nextI = CityBlast.App.I.Info(N0 + 1); var pathW = CityBlast.LevelLoop.Bound; int ixN = CityBlast.LevelLoop.IndexAt(N0 + 1);
      check("C win: position " + (N0 + 1) + " still gives L" + slot1 + " (a replay plays it)", pastI != null && pastI.slot == slot1, pastI != null ? "L" + pastI.slot : "null");
      check("C win: position " + (N0 + 2) + " a different level of its tier", nextI != null && nextI.slot != slot1 && ixN >= 0 && pathW.group[ixN] == pathW.GroupAt(N0 + 2), nextI != null ? "L" + nextI.slot + " " + nextI.name + " (" + CityBlast.LevelLoop.GroupName[pathW.GroupAt(N0 + 2)] + ")" : "null");
      dropCards(); CityBlast.App.I.GoHome(0, false, true); fOff.SetValue(CityBlast.Screens.I, 0); CityBlast.Screens.I.ShowMap();
      t0 = EditorApplication.timeSinceStartup; stage = 5; return; }
    if (stage == 5) {
      if (dt < 1.0) return;
      var mp = fMap.GetValue(CityBlast.Screens.I) as RectTransform;
      Transform nDone = null, nCur = null, nNext = null;
      if (mp != null) foreach (var tr in mp.GetComponentsInChildren<Transform>(true)) { if (tr.name == "node" + N0) nDone = tr; if (tr.name == "node" + (N0 + 1)) nCur = tr; if (tr.name == "node" + (N0 + 2)) nNext = tr; }
      string lbl = ""; if (nDone != null) { var lt = nDone.Find("lbl/t"); var ltx = lt != null ? lt.GetComponent<UnityEngine.UI.Text>() : null; if (ltx != null) lbl = ltx.text; }
      var doneI = CityBlast.App.I.Info(N0); string wantL = doneI != null ? doneI.name : "?";
      check("C Map: nodes " + (N0 + 1) + " (done, '" + wantL + "'), " + (N0 + 2) + " (to play), " + (N0 + 3) + " (locked)", nDone != null && nCur != null && nNext != null && lbl == wantL, "done " + (nDone != null) + " '" + lbl + "', to play " + (nCur != null) + ", locked " + (nNext != null));
      ScreenCapture.CaptureScreenshot("/tmp/cbm/u343-map.png");
      t0 = EditorApplication.timeSinceStartup; stage = 6; return; }
    if (stage == 6) { if (dt < 0.6) return; finish(); return; }
  } catch (System.Exception e) { bad++; all++; W("FAIL C (stage " + stage + "): " + e); finish(); }
};
EditorApplication.update += cb;
return "A, B done; C running (" + N0 + " levels) -> " + outp;
