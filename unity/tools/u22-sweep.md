# U-22 quét 36 màn — cách chạy (chuẩn bị PREP 17/12, chưa chạy trong Unity)

Mục tiêu (QUEUE U-22): vào từng màn qua `App.PlayLevel`, chạy plan web + BLAST (P+B); màn plan web không thắng thì tự đặt thêm,
ghi WIN/LOSE, %, collateral (keep), số wave, TNT dùng, exception, thời gian sập. **Không chỉnh độ khó.**
Kết quả: `unity/.loop/reports/sweep-<YYYYMMDD-HHMM>.md`, đủ 36 dòng, màn LOSE có ghi chú vì sao.

## 0. Bảng nền (không cần Unity)
`python3 -I unity/tools/u22-levels.py > /tmp/u22-levels.md` → tier, TNT, keep, rules, số TNT plan, kết quả plan web lúc export.
Màn plan web **không** thắng trong 1 wave lúc export (cần tự đặt thêm ở wave 2+): L7, L13, L14 (lose), L15, L16, L17 (0 %),
L18 (không có plan), L19 (98 % nhưng lose: keep), L25 (0 %), L27. Các màn này dự kiến dùng auto-đặt; ghi rõ "auto" trong bảng.

## 1. Chuẩn bị (1 lần)
1. Compile sạch, vào Play, `EditorApplication.isPaused = true` (vòng play trong lượt relay hay đứng: chạy frame bằng `Step()`).
2. Sao lưu save: `PlayerPrefs.GetString(Save.Key)` (JSON, xem `Save.cs`; nếu `Key` không public thì đọc qua reflection) vào EditorPrefs `u22.saveBak` (không dùng `replay` của execute_code:
   chạy lại snippet 0 sẽ ghi đè bản sao lưu). Đặt `Save.D.level = 36` để không vướng bài học L1/L2 và không đổi tiến độ rương thật.
3. `EditorPrefs.DeleteKey("u22.rows")`.

## 2. Mỗi màn: gọi snippet dưới, `LV` = số màn, `START = true` lần đầu, rồi `START = false` tới khi trả về `DONE`
Snippet dùng `Vector3`/`Mathf`: nếu execute_code không có sẵn `using UnityEngine;` thì thêm tiền tố `UnityEngine.`. Mỗi lần gọi ≤ `MAX` = 1400 step (giới hạn timeout MCP; 1 màn / lần gọi). Sau mỗi màn `read_console` lọc Exception, ghi vào bảng.

```csharp
// ---- U-22 sweep step (LV 1..36). START=true: (re)start the level. Each call advances <= MAX frames.
int LV = 1; bool START = true; int MAX = 1400; int AUTO = 4;
var BF = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
var app = CityBlast.App.I;
if (app == null) return "no App (enter Play mode)";
UnityEditor.EditorApplication.isPaused = true;
var tG = typeof(CityBlast.Game);
var fGame = typeof(CityBlast.App).GetField("game", BF);
var fWave = tG.GetField("wave", BF); var fStock = tG.GetField("stock", BF); var fCharges = tG.GetField("charges", BF);
var fFirst = tG.GetField("firstBlastT", BF);
var mPlan = tG.GetMethod("PlacePlan", BF); var mBlast = tG.GetMethod("Blast", BF); var mPlace = tG.GetMethod("Place", BF);
string K = "u22.L" + LV + ".";
if (START)
{
    UnityEditor.EditorPrefs.SetString(K + "log", ""); UnityEditor.EditorPrefs.SetInt(K + "placedAt", -1);
    UnityEditor.EditorPrefs.SetInt(K + "steps", 0); UnityEditor.EditorPrefs.SetInt(K + "tnt", 0); UnityEditor.EditorPrefs.SetInt(K + "restarted", 0);
    UnityEditor.EditorPrefs.SetInt(K + "planned", 0);
    app.PlayLevel(LV - 1, true);   // retry=true: no intro cards (they wait for a tap)
}
var log = new System.Text.StringBuilder(UnityEditor.EditorPrefs.GetString(K + "log", ""));
int total = UnityEditor.EditorPrefs.GetInt(K + "steps", 0), placedAt = UnityEditor.EditorPrefs.GetInt(K + "placedAt", -1);
int tnt = UnityEditor.EditorPrefs.GetInt(K + "tnt", 0);
int steps = 0; string end = null;
CityBlast.Game g = null;
while (steps < MAX)
{
    g = (CityBlast.Game)fGame.GetValue(app);
    bool ours = g != null && g.L != null && g.levelIdx == LV - 1 && g.sim != null;
    if (ours && g.phase == CityBlast.Game.Phase.Done) { end = "DONE"; break; }
    // first PlayLevel after entering Play sometimes sits in Build (notes U-31): restart once
    if (ours && g.phase == CityBlast.Game.Phase.Build && total > 300 && UnityEditor.EditorPrefs.GetInt(K + "restarted", 0) == 0)
    { UnityEditor.EditorPrefs.SetInt(K + "restarted", 1); app.PlayLevel(LV - 1, true); log.Append("restart(build stuck) "); }
    if (ours && g.phase == CityBlast.Game.Phase.Plan)
    {
        int wave = (int)fWave.GetValue(g), stock = (int)fStock.GetValue(g);
        int live = 0; foreach (var c in (System.Collections.IList)fCharges.GetValue(g)) if (!(bool)c.GetType().GetField("fired").GetValue(c)) live++;
        if (live == 0)
        {
            int n0 = stock; string how;
            if (wave == 1 && g.L.plan.Count > 0 && UnityEditor.EditorPrefs.GetInt(K + "planned", 0) == 0)
            { mPlan.Invoke(g, null); UnityEditor.EditorPrefs.SetInt(K + "planned", 1); how = "plan"; n0 = g.L.plan.Count; }
            else
            {   // auto: lowest still-standing members (not keep/anchor/prop), >= 2.5 m apart, >= 3 m from any keep block
                how = "auto";
                var keeps = g.sim.blocks.FindAll(b => b.keep && !b.dead);
                var cand = g.sim.blocks.FindAll(b => !b.dead && !b.anchor && !b.keep && !b.prop && b.rb != null && b.go != null
                    && b.spawn.y - b.P.y < 1f && !keeps.Exists(k => Vector3.Distance(k.P, b.P) < 3f));
                cand.Sort((a, b) => a.P.y.CompareTo(b.P.y));
                var picked = new System.Collections.Generic.List<CityBlast.Member>();
                foreach (var m in cand)
                {
                    if (picked.Count >= Mathf.Min(AUTO, stock)) break;
                    if (picked.Exists(p => Vector3.Distance(p.P, m.P) < 2.5f)) continue;
                    picked.Add(m);
                }
                var ctr = new Vector3(g.L.padX, 0, g.L.padZ);
                foreach (var m in picked)
                {
                    var nrm = m.P - ctr; nrm.y = 0; nrm = nrm.sqrMagnitude > 1e-4f ? nrm.normalized : Vector3.forward;
                    mPlace.Invoke(g, new object[] { m, m.P + nrm * m.half.x, nrm });
                }
            }
            int placed = Mathf.Max(0, stock - (int)fStock.GetValue(g)); if (how == "plan") placed = n0;
            if (placed == 0) { end = "DONE(no TNT/target left)"; break; }
            tnt += placed; placedAt = total;
            log.Append("w" + wave + ":" + how + " " + placed + " TNT @" + g.sim.gameT.ToString("0.0") + "s; ");
        }
        else if (placedAt < 0) placedAt = total;
        else if (total - placedAt >= 60) { mBlast.Invoke(g, null); placedAt = -1; }
    }
    UnityEditor.EditorApplication.Step(); steps++; total++;
}
UnityEditor.EditorPrefs.SetString(K + "log", log.ToString()); UnityEditor.EditorPrefs.SetInt(K + "steps", total);
UnityEditor.EditorPrefs.SetInt(K + "placedAt", placedAt); UnityEditor.EditorPrefs.SetInt(K + "tnt", tnt);
if (g == null || g.sim == null) return "L" + LV + " no game yet, steps " + total;
float pct = g.sim.Score(), coll = g.sim.Collateral(), first = (float)fFirst.GetValue(g);
string res = pct >= g.L.target && coll <= g.L.keepMax ? "WIN" : "LOSE";
string row = "| " + LV + " | " + g.L.name + " | " + (end != null ? res : "running") + " | " + (pct * 100).ToString("0.0") + " | " + (coll * 100).ToString("0.0")
    + " | " + (int)fWave.GetValue(g) + " | " + tnt + " | " + (first >= 0 ? (g.sim.gameT - first).ToString("0.0") : "-") + " | " + total + " | " + log + " |";
if (end != null) UnityEditor.EditorPrefs.SetString("u22.rows", UnityEditor.EditorPrefs.GetString("u22.rows", "") + row + "\n");
return (end ?? "RUNNING (call again with START=false)") + "  phase " + g.phase + "\n" + row;
```

Cột của `row`: Lv | Tên | kết quả | % | keep hỏng % | wave | TNT đặt | sập (gameT từ nổ đầu tới hết, s) | step | nhật ký đặt.
In tất cả: `return UnityEditor.EditorPrefs.GetString("u22.rows", "");`

Ghi chú khi chạy:
- "TNT đặt" ở màn plan = số TNT trong plan web (PlacePlan nâng `stock` lên đủ plan); auto chỉ đặt từ `stock` còn lại.
- `retry=true` bỏ thẻ "New:" và cảnh mở màn; nếu cần ảnh mở màn thì chạy lại riêng màn đó với `PlayLevel(i)` + bấm thẻ.
- LOSE thì ghi vì sao: keep > 5 % (OOPS), hết TNT, plan web đã không thắng lúc export (bảng nền), hay vật lý U-31 làm chắc hơn web.
  Nếu auto thua mà người chơi có cách thắng rõ (vd đặt chân hrc của L18 theo `layer7`), thử tay 1 lần qua `Place` và ghi cách đặt.
- Sau khi quét: `Save` trả về bản sao lưu, so từng byte; thoát Play.

## 3. Report
`unity/.loop/reports/sweep-<YYYYMMDD-HHMM>.md`: commit, phương pháp (Step, retry=true, plan/auto), bảng 36 dòng
(+ cột web plan lúc export từ bảng nền), exception theo màn, tóm tắt: số màn WIN 1 wave bằng plan, số màn cần auto, màn LOSE và lý do,
màn lệch web > 5 điểm. Không đổi độ khó; việc sửa (nếu có) ghi thành dòng QUEUE mới cho Lead.
