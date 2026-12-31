// U-263 (+3 TNT pre-level booster, opens at 12): the BODY of an MCP execute_code call (Play mode, after App started). Not in Assets.
// Table checks + Intros.QuietGrants on the live save with tnt3 wiped; puts the real save back (PlayerPrefs string + Save.D) at the end.
// The card / pick / TNT count are checked by hand in Play (notes-claude PREP 281). Writes /tmp/cbm/u263.txt, returns "FAIL n/all" or "OK all".
var outp = new System.Text.StringBuilder(); int bad = 0, all = 0;
Action<string, string, string> check = (name, got, want) => { all++; bool ok = got == want; if (!ok) bad++; outp.Append((ok ? "ok   " : "FAIL ") + name + " | " + got + (ok ? "" : " | want " + want) + "\n"); };
string key = CityBlast.Save.Key, orig = UnityEngine.PlayerPrefs.GetString(key, "");
string origD = UnityEngine.JsonUtility.ToJson(CityBlast.Save.D);
try {
  var t = CityBlast.Boosters.Tnt3;
  check("def", t.key + "|" + t.name + "|" + t.icon + "|" + t.unlockAt, "tnt3|+3 TNT|ic-tnt3|12");
  check("PreTnt", "" + CityBlast.Economy.PreTnt, "3");
  bool inAll = false; foreach (var b in CityBlast.Boosters.All) if (b.key == "tnt3") inAll = true;
  check("not in All (HUD/Shop/packs)", "" + inAll, "False");
  var keys = new System.Collections.Generic.List<string>(); foreach (var b in CityBlast.Boosters.Pick) keys.Add(b.key);
  check("Pick order", string.Join(",", keys.ToArray()), "tnt3,wreck,net,sky");
  check("Get(tnt3)", "" + (CityBlast.Boosters.Get("tnt3") == t), "True");
  string intro = "none"; foreach (var d in CityBlast.Intros.All) if (d.id == "tnt3") intro = d.how + "@" + d.at;
  check("intro", intro, "unlock@12");
  check("Due L12 (normal)", "" + CityBlast.Intros.Due(12, false).Exists(d => d.id == "tnt3"), "" + !CityBlast.Save.D.IntroDone("tnt3"));
  check("Sprites", "" + (UnityEngine.Resources.Load<UnityEngine.Sprite>("UI/ic-tnt3") != null) + (UnityEngine.Resources.Load<UnityEngine.Texture2D>("Cards/art-tnt3") != null), "TrueTrue");
  // quiet grant: wipe tnt3, a player on L12 (not past it) gets nothing, one on L13 gets 2 with the card marked done
  CityBlast.SaveData.Set(CityBlast.Save.D.bseen, "tnt3", 0); CityBlast.SaveData.Set(CityBlast.Save.D.bst, "tnt3", 0);
  var m = CityBlast.Save.D.Intro("tnt3"); m.c = 0; m.f = 0;
  CityBlast.Intros.QuietGrants(12);
  check("quiet at 12", "" + CityBlast.Boosters.Unlocked("tnt3") + CityBlast.Boosters.Stock("tnt3"), "False0");
  CityBlast.Intros.QuietGrants(13);
  check("quiet at 13", "" + CityBlast.Boosters.Unlocked("tnt3") + CityBlast.Boosters.Stock("tnt3") + " c" + CityBlast.Save.D.Intro("tnt3").c + " f" + CityBlast.Save.D.Intro("tnt3").f, "True2 c1 f1");
} catch (Exception e) { bad++; outp.Append("EXC " + e + "\n"); }
finally {
  if (string.IsNullOrEmpty(orig)) UnityEngine.PlayerPrefs.DeleteKey(key); else UnityEngine.PlayerPrefs.SetString(key, orig);
  UnityEngine.PlayerPrefs.Save();
  CityBlast.Save.D = UnityEngine.JsonUtility.FromJson<CityBlast.SaveData>(origD);
}
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText("/tmp/cbm/u263.txt", outp.ToString());
return (bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all) + "\n" + outp;
