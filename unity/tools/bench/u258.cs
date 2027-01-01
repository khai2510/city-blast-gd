// U-258 step 1 (level order list, best/bp per slot): the BODY of an MCP execute_code call (Play mode, after App started). Not in Assets.
// Uses a made-up build-105 save (cv 6, bp keyed by index) and puts the real save back (PlayerPrefs string + Save.D) at the end.
// Writes /tmp/cbm/u258.txt, returns "FAIL n/all" or "OK all".
var outp = new System.Text.StringBuilder(); int bad = 0, all = 0;
Action<string, string, string> check = (name, got, want) => { all++; bool ok = got == want; if (!ok) bad++; outp.Append((ok ? "ok   " : "FAIL ") + name + " | " + got + (ok ? "" : " | want " + want) + "\n"); };
string key = CityBlast.Save.Key, orig = UnityEngine.PlayerPrefs.GetString(key, "");
string origD = UnityEngine.JsonUtility.ToJson(CityBlast.Save.D);
try {
  var files = CityBlast.LevelData.FileSlots; var path = CityBlast.LevelData.Slots;
  var sortedPath = (int[])path.Clone(); Array.Sort(sortedPath);   // U-318: Order is set (27 <-> 28, 34 <-> 35, 37 <-> 38), see u318.cs
  check("path = every file once", string.Join(",", sortedPath), string.Join(",", files));
  check("App levels = path", "" + CityBlast.App.I.levels.Count, "" + path.Length);
  bool same = true; for (int i = 0; i < path.Length; i++) if (CityBlast.App.I.levels[i].slot != path[i]) same = false;
  check("App slot per position", same.ToString(), "True");
  check("SlotAt(33)", "" + CityBlast.LevelData.SlotAt(33), "33");
  check("SlotAt(out of range)", "" + CityBlast.LevelData.SlotAt(999), "999");
  check("IndexOfSlot(33)", "" + CityBlast.LevelData.IndexOfSlot(33), "32");
  // build 105 save: cv 6, bp by index
  var d6 = new CityBlast.SaveData(); d6.cv = 6; d6.level = 31; d6.coins = 1234;
  CityBlast.SaveData.Set(d6.bp, "0", 800); CityBlast.SaveData.Set(d6.bp, "30", 905); CityBlast.SaveData.Set(d6.bp, "999", 5);
  CityBlast.SaveData.Set(d6.best, "4", 700);
  UnityEngine.PlayerPrefs.SetString(key, UnityEngine.JsonUtility.ToJson(d6));
  CityBlast.Save.Load(); var D = CityBlast.Save.D;
  check("cv", "" + D.cv, "7");
  check("level kept", "" + D.level, "31");
  check("coins kept", "" + D.coins, "1234");
  check("bp idx0 -> slot " + files[0], "" + CityBlast.SaveData.Get(D.bp, files[0].ToString()), "800");
  check("bp idx30 -> slot " + files[30], "" + CityBlast.SaveData.Get(D.bp, files[30].ToString()), "905");
  check("bp out of range dropped", "" + D.bp.Count, "2");
  check("best idx4 -> slot " + files[4], "" + CityBlast.SaveData.Get(D.best, files[4].ToString()), "700");
  // a second load does not move keys again
  CityBlast.Save.Load(); D = CityBlast.Save.D;
  check("reload bp slot " + files[30], "" + CityBlast.SaveData.Get(D.bp, files[30].ToString()), "905");
  check("reload bp count", "" + D.bp.Count, "2");
  // fresh save is cv 7
  check("new SaveData cv", "" + new CityBlast.SaveData().cv, "7");
  // rescue-pack-off list names files: slot wins over position
  var s = new CityBlast.OfferState(); int day = 20000;
  check("Rescue pos 12 slot 33 off", "" + CityBlast.OfferTiming.Rescue(ref s, 12, 0.8f, false, true, true, true, 20, day, 33).Length, "0");
  var s2 = new CityBlast.OfferState();
  check("Rescue pos 33 slot 12 on", "" + CityBlast.OfferTiming.Rescue(ref s2, 33, 0.8f, false, true, true, true, 20, day, 12).Length, "2");
} catch (Exception e) { bad++; outp.Append("EXC " + e + "\n"); }
finally {
  if (string.IsNullOrEmpty(orig)) UnityEngine.PlayerPrefs.DeleteKey(key); else UnityEngine.PlayerPrefs.SetString(key, orig);
  UnityEngine.PlayerPrefs.Save();
  CityBlast.Save.D = UnityEngine.JsonUtility.FromJson<CityBlast.SaveData>(origD);
}
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText("/tmp/cbm/u258.txt", outp.ToString());
return (bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all) + "\n" + outp;
