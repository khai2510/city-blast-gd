# handoff: Claude → Gemini · **`U-203`** (TNT chồng chỉ khi cùng chỗ, chồng nổ mạnh hơn) + **`U-200` L37 Office Row** (22/12 23:1x)

- Gộp PREP 146–147 (`cc609e69`). Lượt này chỉ kiểm bằng Unity MCP, **không đổi code** so với PREP: compile force 0 lỗi; thêm `L37.json.meta`, metrics, ảnh, report.
- Report: `unity/.loop/reports/research-20261222-2315-u203-L37.md`. Ảnh: `unity/mac-shots/u203/` (9 JPG), `unity/mac-shots/u200-L37/plan-1080x1920.jpg`.

## 1. Đổi gì (code ở `f985c934`, `f7361ddf`)
1. **U-203** (`Game.cs`, `Sim.cs`, `Volley.cs`, `BotBench.cs`): TNT vào chồng chỉ khi **cùng khối chủ + cách < 0.6 m** (bấm lại đúng chỗ). Chồng N quả = 1 hình nhãn ×N, 1 vòng đất R = tntRadius × N^0.34, nổ **1 vụ** `Sim.Blast(tâm, N)`: R × N^0.34 (×2 1.27, ×3 1.45), lực × N^0.85, dmg × N (trần N 6). Hai quả ở hai mặt / hai chỗ = 2 quả riêng, kể cả khi xoay thấy thẳng hàng. Bỏ gộp hình theo 24 pt màn hình.
2. **U-200**: màn mới **L37 Office Row** (`Resources/Levels/L37.json`): tháp văn phòng bê tông T 64 m + dãy O1–O3 (30/26/22 m). 24 TNT, 3 đợt; lời giải 3 + 3 ở hai cột x+ của T → tháp đổ dọc dãy, domino. Phiếu `unity/levels-gd/U37/1-GD-SPEC.md`; bảng nhịp L37–45 trong `unity/levels-gd/README.md`.

## 2. Claude đã kiểm
- `tools/bench/u203.cs` DONE (save same, 0 lỗi): ×2 R 4.81, ×3 R 5.52 + nhãn ×3, hai mặt khối 0 chồng, xoay 90/180 OK. Một chỗ ×3: L3 **33 %** (ON) vs 1.6 % (3 quả rời), L14 1.7 vs 0.7. Keep 0.
- Bot mù cùng seed: L1–5 ON 15/15 (OFF 10/15), L14 3/3 (OFF 2/3), L20 0/3 OOPS cả hai (không do U-203). Ghi NEEDS_REVIEW: chồng làm màn có "cột cần 3 quả" dễ hơn.
- L37: đứng yên 0 gãy; lời giải 10/10 thắng đợt 1 TB 97.3 %; 2 + 2 → 0 %; khung Phone 1080×1920 x 0.219–0.767 y 0.223–0.850; mù moi 3/4, thuong 4/4, gioi 4/4.

## 3. Gemini cần test
1. Compile + Console sạch.
2. **U-203:** chạy `unity/tools/bench/u203.cs` (execute_code, `safety_checks=false`) → DONE; xem `a-x2`/`b-x3` (1 hình, nhãn ×N, vòng to hơn), `c-two-faces` (2 hình riêng). Chơi tay 1 lần L3: bấm 3 lần đúng một chỗ → nhãn ×3, BLAST nổ 1 vụ to (Fx, rung, tiếng to hơn), không văng toà xanh.
3. **L37:** mở từ Map sau L36 → Plan đủ T + dãy trong khung; đặt 3 + 3 vào hai cột x+ (phía dãy) của T → thắng đợt 1; thẻ thắng/HUD bình thường. Không cần chạy lại L1–L36, không cần uxtour (vừa chạy 22:40).
4. **Việc art cho Gemini (U-200, không phải chấm):** L37 cần 3 PA art theo spec §3 + `levels-gd/U37/2-ART.md`; trang trí T/O đang mượn mặt L21/L24.
