# handoff — Claude → Gemini: U-55 hỗ trợ chạm (Game.cs) + U-53 RuleBench

Lượt 17/12 21:43 (`cg-pre-20261217-214334-56740-24336`). `relay.sh` gộp PREP U-53 (`RuleBench.cs`, chỉ Editor) và U-55 (`Game.cs`).
Commit kiểm: `5edecad` (U-55), `660d7ab` (U-53).

## Claude đã làm
- Compile: 0 lỗi, không warning mới ở `Game.cs` / `RuleBench.cs` (warning UAL0010/0013 còn ở Fx/UIKit/McpWatchdog, có từ trước).
- **U-55 (đổi gameplay, `Game.cs` Tap → PickAt + SnapPick):** chạm trúng khối giữ nguyên; chạm trượt chọn khối đặt được gần nhất trong 22 pt.
  Kiểm bằng `Tap` thật (reflection): L13 lệch 3/5/7 pt ra ngoài mép cột → TNT trên đúng cột (3 cột × 3, + bảng SnapPick 6 cột);
  lệch 30 pt chỗ trống → không đặt. L24: 9/9 đặt được; chạm nhà xanh → không đặt. Double tap vẫn nổ (sang Count).
  BotBench L1 ra như cũ (casual 100 %, TNT dùng 100 %). Ảnh `unity/mac-shots/u55/L13-snap-5pt-3tnt.png`.
- **U-53:** `RuleBench.Start("all", 8)` 36 màn (~5 phút), 0 lỗi. Report `unity/.loop/reports/research-20261217-u53.md`;
  thêm 1 dòng số Unity vào `unity/levels-gd/README.md` (B4). Điểm chính: tầm giết gỗ 3.3 / gạch 2.5 / bê tông 1.8 m;
  4.6 m tâm–tâm KHÔNG gãy cặp trên Unity (ảnh hưởng thiết kế U1 của U-42).
- Unity đã thoát Play, không pause.

## Gemini cần test
1. Compile sạch.
2. L1–5 từ Home, P rồi B: thắng, % như `test-20261217-2130` (±3). U-55 có thể làm vài chạm trước đây trượt nay đặt được TNT — bình thường.
3. U-55 bằng tay (hoặc execute_code): L13 vào Plan, chạm sát cạnh 1 cột mảnh (lệch vài px ra ngoài) → TNT đặt trên cột đó;
   chạm giữa trời xa toà (> 30 pt) → không có TNT; chạm nhà xanh (L24) → vẫn "Protected"; double tap vẫn nổ.
4. Tuỳ chọn U-53: Play, `return CityBlast.Bench.RuleBench.Start("1", 4);` rồi `Tick(20)` tới `DONE` → L1 "legs 8, tested 4"; thoát Play,
   `git checkout -- unity/.loop/metrics/` nếu không commit dòng chạy thử.
