// U-307(b) the Home Boosters button waits for the first booster: the BODY of an MCP execute_code call (Play mode, after App
// started, Home on screen, no level open). Not in Assets. C# 6. One call, one frame: made-up saves, Screens.ShowHome each time.
// Cases: fresh save at L6 and at L9 (no booster open): hidden; the L9 card's flag (bseen wreck): shown; a save past L9 that never
// had the flag (build 105 style) after Intros.QuietGrants, as App.Awake runs it: shown; only +3 TNT open (not a Boosters item): hidden.
// The real save (PlayerPrefs string + Save.D) is put back at the end. Writes /tmp/cbm/u307b.txt, returns "FAIL n/all" or "OK all".
var outp = new System.Text.StringBuilder(); int bad = 0, all = 0;
Action<string, string, string> check = (name, got, want) => { all++; bool ok = got == want; if (!ok) bad++; outp.Append((ok ? "ok   " : "FAIL ") + name + " | " + got + (ok ? "" : " | want " + want) + "\n"); };
string KEY = CityBlast.Save.Key, orig = PlayerPrefs.GetString(KEY, ""); bool had = PlayerPrefs.HasKey(KEY); string d0 = JsonUtility.ToJson(CityBlast.Save.D);
Func<Transform, string, Transform> deep = null;
deep = (t, n) => { if (t == null) return null; if (t.name == n) return t; for (int i = 0; i < t.childCount; i++) { var r = deep(t.GetChild(i), n); if (r != null) return r; } return null; };
Func<string> shown = () => { var t = deep(CityBlast.UI.root, "side_Boosters"); return t == null ? "missing" : t.gameObject.activeInHierarchy ? "shown" : "hidden"; };
Action<CityBlast.SaveData> home = d => { d.tutv = CityBlast.Save.TUT_V; CityBlast.Save.D = d; CityBlast.Save.Write(); CityBlast.Screens.I.ShowHome(); };
try {
  if (CityBlast.App.I.InLevel) return "open Home first (a level is on)";
  var d = new CityBlast.SaveData(); d.level = 5; d.coins = 500; home(d);
  check("fresh save, next L6", shown(), "hidden");
  d = new CityBlast.SaveData(); d.level = 8; d.coins = 500; home(d);
  check("next L9, card not seen", shown(), "hidden");
  CityBlast.SaveData.Set(CityBlast.Save.D.bseen, "wreck", 1); CityBlast.SaveData.Set(CityBlast.Save.D.bst, "wreck", 2); CityBlast.Save.Write(); CityBlast.Screens.I.ShowHome();
  check("after the L9 card (wreck open)", shown(), "shown");
  d = new CityBlast.SaveData(); d.level = 19; d.coins = 500; CityBlast.Save.D = d; CityBlast.Intros.QuietGrants(d.level + 1); home(CityBlast.Save.D);
  check("old save past L9, no flag, after QuietGrants", shown(), "shown");
  check("  its Ball / Net stock", CityBlast.Boosters.Stock("wreck") + " / " + CityBlast.Boosters.Stock("net"), "2 / 2");
  d = new CityBlast.SaveData(); d.level = 11; d.coins = 500; CityBlast.SaveData.Set(d.bseen, "tnt3", 1); home(d);
  check("only +3 TNT open (not in Boosters.All)", shown(), "hidden");
} catch (Exception e) { bad++; outp.Append("EXC " + e + "\n"); }
finally {
  if (had) PlayerPrefs.SetString(KEY, orig); else PlayerPrefs.DeleteKey(KEY);
  PlayerPrefs.Save(); CityBlast.Save.D = JsonUtility.FromJson<CityBlast.SaveData>(d0); CityBlast.Screens.I.ShowHome();
}
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText("/tmp/cbm/u307b.txt", outp.ToString());
return (bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all) + "\n" + outp;
