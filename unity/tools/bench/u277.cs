// U-277 (no Safety Net on a level without a blue building): the BODY of an MCP execute_code call (Play mode, after App
// started). Not in Assets. Reads every Levels/Lxx.json: LevelData.HasKeep must match the list in QUEUE U-277 and Sim's
// rule (keep && !anchor). The HUD / pick card are checked by hand (notes-claude PREP 282). No save change.
// Writes /tmp/cbm/u277.txt, returns "FAIL n/all" or "OK all".
var outp = new System.Text.StringBuilder(); int bad = 0, all = 0;
Action<string, string, string> check = (name, got, want) => { all++; bool ok = got == want; if (!ok) bad++; outp.Append((ok ? "ok   " : "FAIL ") + name + " | " + got + (ok ? "" : " | want " + want) + "\n"); };
try {
  var keepOn = new System.Collections.Generic.List<string>();
  int nLv = 0;
  for (int s = 1; s <= 60; s++)
  {
    if (UnityEngine.Resources.Load<UnityEngine.TextAsset>("Levels/L" + s.ToString("00")) == null) continue;
    var L = CityBlast.LevelData.Load(s); nLv++;
    int k = 0; foreach (var b in L.blocks) if (b.keep && !b.anchor) k++;
    if ((k > 0) != L.HasKeep) check("HasKeep L" + s, "" + L.HasKeep, "" + (k > 0));
    if (L.HasKeep) keepOn.Add("" + s);
  }
  check("levels read", "" + (nLv > 0), "True");
  check("levels with blue", string.Join(",", keepOn.ToArray()), "15,17,19,20,26,28,30,33,35,40");
} catch (Exception e) { bad++; outp.Append("EXC " + e + "\n"); }
System.IO.Directory.CreateDirectory("/tmp/cbm"); System.IO.File.WriteAllText("/tmp/cbm/u277.txt", outp.ToString());
return (bad > 0 ? "FAIL " + bad + "/" + all : "OK " + all) + "\n" + outp;
