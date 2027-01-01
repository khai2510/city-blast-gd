// U-318 play order + difficulty curve of the two competitors: the BODY of an MCP execute_code call (Play mode, after App started,
// and after a Play restart if a Lxx.json changed: App caches the levels at start). Not in Assets. C# 6. Reads only: no save written,
// no level played. Writes /tmp/cbm/u318.txt (the checks, then one row per position: slot, name, tier, Hard / Boss, TNT, win coins,
// blue building, the taught materials it is the first to use), returns "FAIL n/all" or "OK all".
// Wanted (QUEUE U-318): no Hard before 20; Hard at 24, 27, 34, 37 (44, 47 wait for the report's pick; 20 is still Boss); Boss 20, 30, 40;
// 8, 14, 18 are Normal; 27 <-> 28, 34 <-> 35, 37 <-> 38 swapped; every material card before its first use; card positions not Hard.
var outp = new System.Text.StringBuilder(); int bad = 0, all = 0;
Action<string, string, string> check = (name, got, want) => { all++; bool ok = got == want; if (!ok) bad++; outp.Append((ok ? "ok   " : "FAIL ") + name + " | " + got + (ok ? "" : " | want " + want) + "\n"); };
var table = new System.Text.StringBuilder();
try {
  var files = CityBlast.LevelData.FileSlots; var path = CityBlast.LevelData.Slots; var lv = CityBlast.App.I.levels;
  var sorted = (int[])path.Clone(); Array.Sort(sorted);
  check("path = every file once", string.Join(",", sorted), string.Join(",", files));
  check("App levels = path", "" + lv.Count, "" + path.Length);
  bool same = true; for (int i = 0; i < path.Length && i < lv.Count; i++) if (lv[i].slot != path[i]) same = false;
  check("App slot per position", same.ToString(), "True");
  // the three swaps, and their neighbours untouched (position, slot)
  int[] want = { 26, 26, 27, 28, 28, 27, 29, 29, 33, 33, 34, 35, 35, 34, 36, 36, 37, 38, 38, 37, 39, 39, 47, 47, 48, 49, 49, 51 };
  for (int i = 0; i < want.Length; i += 2) check("SlotAt(" + want[i] + ")", "" + CityBlast.LevelData.SlotAt(want[i]), "" + want[i + 1]);
  check("IndexOfSlot(28)", "" + CityBlast.LevelData.IndexOfSlot(28), "26");
  check("IndexOfSlot(27)", "" + CityBlast.LevelData.IndexOfSlot(27), "27");
  check("SlotAt(out of range)", "" + CityBlast.LevelData.SlotAt(999), "999");

  // the level data App loaded at start (no second parse of 49 files); a slot missing there is loaded here
  var fData = typeof(CityBlast.App).GetField("data", BindingFlags.NonPublic | BindingFlags.Instance);
  var data = fData != null ? fData.GetValue(CityBlast.App.I) as Dictionary<int, CityBlast.LevelData> : null;
  Func<int, CityBlast.LevelData> at = i => { CityBlast.LevelData L; if (data != null && data.TryGetValue(i, out L) && L != null) return L; return CityBlast.LevelData.Load(lv[i].slot); };

  // taught materials: the "New:" card at its position (Economy.cs Intros) must come at or before the first level using it
  string[] mk = { "brick", "blue building", "concrete", "barrels", "steel" }; int[] card = { 4, 15, 21, 25, 36 }; int[] first = { 0, 0, 0, 0, 0 };
  var hardAt = new List<int>(); var bossAt = new List<int>();
  table.Append("pos | slot | name | tier | H/B | TNT | coins | keep | first use\n");
  for (int i = 0; i < lv.Count; i++) {
    var li = lv[i]; var L = at(i);
    if (li.boss) bossAt.Add(i + 1); else if (li.hard) hardAt.Add(i + 1);
    string news = "", tier = L != null ? L.tier : "?"; int tnt = L != null ? L.tnt : -1; bool keep = L != null && L.HasKeep;
    if (L != null) {
      var used = new HashSet<string>(); foreach (var b in L.blocks) used.Add(b.key);
      bool vol = false; foreach (var k in used) { CityBlast.MatDef m; if (L.mats.TryGetValue(k, out m) && m.isVolatile) vol = true; }
      bool[] has = { used.Contains("bk"), keep, used.Contains("concrete"), vol, used.Contains("steel") };
      for (int q = 0; q < mk.Length; q++) if (has[q] && first[q] == 0) { first[q] = i + 1; news += (news.Length > 0 ? ", " : "") + mk[q]; }
    }
    table.Append((i + 1) + " | L" + li.slot + " | " + li.name + " | " + tier + " | " + (li.boss ? "Boss" : li.hard ? "Hard" : "-") + " | " + tnt + " | "
      + CityBlast.Economy.WinCoins(li) + " | " + (keep ? "keep" : "") + " | " + news + "\n");
  }
  for (int q = 0; q < mk.Length; q++) check("first " + mk[q] + " (card at " + card[q] + ")", first[q] >= card[q] ? "after the card" : "at " + first[q], "after the card");

  // the curve
  int firstHard = hardAt.Count > 0 ? hardAt[0] : 999, firstBoss = bossAt.Count > 0 ? bossAt[0] : 999;
  check("no Hard / Boss before 20", (Math.Min(firstHard, firstBoss) >= 20).ToString(), "True");
  check("Hard positions", string.Join(",", hardAt), "24,27,34,37");
  check("Boss positions", string.Join(",", bossAt), "20,30,40");
  foreach (var p in new[] { 8, 14, 18, 28, 35, 38 }) check("pos " + p + " Normal, 20 coins", (lv[p - 1].hard || lv[p - 1].boss ? "Hard/Boss " : "Normal ") + CityBlast.Economy.WinCoins(lv[p - 1]), "Normal 20");
  foreach (var p in new[] { 24, 27, 34, 37 }) check("pos " + p + " Hard, 50 coins", (lv[p - 1].boss ? "Boss " : lv[p - 1].hard ? "Hard " : "Normal ") + CityBlast.Economy.WinCoins(lv[p - 1]), "Hard 50");
  foreach (var p in new[] { 9, 19, 29, 39, 49 }) if (p <= lv.Count) check("tail 9: pos " + p + " not Hard", (lv[p - 1].hard || lv[p - 1].boss).ToString(), "False");

  // a card never shows on a Hard / Boss level (Intros.Due): no card or booster unlock may sit on one
  foreach (var d in CityBlast.Intros.All) {
    if (d.how != "new" && d.how != "unlock") continue;
    if (d.at < 1 || d.at > lv.Count) continue;
    check("card " + d.id + " at " + d.at + " on a Normal level", (lv[d.at - 1].hard || lv[d.at - 1].boss ? "Hard/Boss" : "Normal"), "Normal");
  }
  foreach (var b in CityBlast.Boosters.All) check("booster " + b.key + " opens at", "" + b.unlockAt, b.key == "wreck" ? "9" : b.key == "net" ? "19" : b.key == "sky" ? "31" : "?");
} catch (Exception e) { bad++; outp.Append("EXC " + e + "\n"); }
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText("/tmp/cbm/u318.txt", outp.ToString() + "\n" + table.ToString());
return (bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all) + "\n" + outp + "\n" + table;
