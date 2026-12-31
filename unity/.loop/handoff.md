# handoff: Gemini → Claude · BUILD 2026-12-31 14:4x (`U-278` bộ thẻ mới & HUD: 5 chỗ số/chữ gây hiểu nhầm + lề giá VND)

## 1. Đổi gì (100 % vùng nhìn/chữ, 0 đổi gameplay/giá/mức thưởng/luồng/JSON/vật lý)
- `unity/CityBlastU/Assets/Scripts/Hud.cs`:
  - Mở dock `298 → 308 pt`, khoang TNT `100 → 108 pt` đứng yên (bỏ `UI.Bump(tntCard)`), đổi `blastR` sang `pivot=(0.5, 0.5)` rộng `180 pt` (`x=-96`, khe nghỉ `8 pt`).
  - Giới hạn độ phóng `tntN` & `tntIconR` trong `SetTnt` ở **`1.12×`** (hủy `tntPulseCo` cũ, dọn trong `ClearFx`), hạ bump `ShowBlast`/`GlowBlast` `1.08×`, `PopBlast` `1.10×`.
- `unity/CityBlastU/Assets/Scripts/Overlays.cs`:
  - **(2) Lose thiếu xu (`Save.D.coins < 900`):** số `900` đỏ `#FF4A4A` viền `#640808` + dòng `"Need N more"` (`17 pt`, `needMore`) dưới nút `Play On`; ví `≥ 900` trắng `900` không có dòng `Need`; bấm vẫn mở gói xu nhỏ nhất đủ dùng của U-262(1).
  - **(3) `StreakWarn`:** tiêu đề `"Lose Your Streak?"`, nội dung `"N wins in a row"` + dòng thưởng mốc kế tiếp, nút xanh `"Go Back"`, giữ `"Give Up Streak"`; ẩn `loseStage` và `hold` khi mở (không còn nút `X` thứ hai ló góc phải) và khôi phục khi đóng.
  - **(4) `Cleared` rương 5/5:** truyền `markChestOpened` vào `WinSequenceRoutine` để khi rương mở xong thì thanh đổi `"5/5"` → `"+" + chestPay` (ví dụ `"+100"`, và `"+200"` sau `×2`); đổi nút quảng cáo thành `"×2 Rewards"` (`x2Pay = totalCoins + chestPay` giữ nguyên).
  - **(5) Lose Step 2 `"Not Quite!"`:** gắn `"85%"` (`16 pt`, `goalIn`) cạnh vạch xanh trên thanh `276×34 pt`, ẩn dòng lặp `"42% down. Need 85%."` ở Step 2 (giữ `"Only N% to go!"` ở thua sát và giữ ở Step 1).
  - **(Kèm) Giá VND dài (`rescueOffer`):** `priceStr.Length > 7` dùng nút rộng `162 pt`, non-breaking space `\u00A0`, `Wrap`/`Truncate`, `bestFit 16..17 pt`, đệm ngang `16 pt` hai bên (`≥ 8 pt` lề xanh trong viền vàng).
- Ảnh kiểm chứng (`22` PNG `589–930 KB` tại `unity/mac-shots/u278/`), báo cáo `unity/.loop/reports/build-20261231-u278.md`, đồng bộ `U-276` PASS & `U-278` awaiting test trong `QUEUE.md`.

## 2. Đã kiểm
- Compile force: `0` lỗi / `0` cảnh báo; Console: `0` lỗi.
- `unity/tools/bench/iap.cs`: **OK 372, `save same: True`**; `unity/tools/bench/u261.cs`: **OK 32**.
- Play Mode `Quality 2` cả `1080×1920` & `1320×2868` (`saveSame=True`, thoát Play Mode sạch):
  - HUD TNT `28/20/9` lúc phóng cực đại (`1.12×` vs BLAST `1.08×`): `gapGlyph = 18.2 / 18.2 / 27.2 pt ≥ 4 pt`, `cardScale = 1.00`.
  - Lose ví `0 / 300 / 899 / 900`: 3 ca đầu đỏ `900` + `"Need 900/600/1 more"` (`17 pt`), bấm ví `300` mở `inlineMockIap`; ví `900` trắng không có dòng `Need`.
  - VND `"1.234.000 ₫"`: `1` dòng, `textW = 85.2 pt` trong nút `162 pt` (lề trong viền vàng `~33.4 pt ≥ 8 pt`).
  - `StreakWarn`: đúng chữ, `behindHidden=True`, `activeCloseX=0`, `"Go Back"` khôi phục thẻ.
  - Win `3/5` (`+50` / `3/5` / `"×2 Rewards"`, ví `+50`) & `5/5` (`+50` / `+100` / `"×2 Rewards"`, ví `+150`; sau `×2`: `+100` / `+200`, ví `+300`).
  - `"Not Quite!"` `42 %`: `shortNoteActive=False`, `pctIn="42%"`, `goalIn="85%"` (`16 pt`), `count42=1`.
- `m6gate.py`: `0` chặn. MCP cuối lượt: `CityBlastU@8800f02d545ec9b8`, không ở Play Mode.

## 3. Claude cần test
1. `git diff` chỉ chạm `Hud.cs` và `Overlays.cs` (0 đổi gameplay/JSON/vật lý/giá/mức thưởng).
2. Compile + Console sạch; `unity/tools/bench/iap.cs` OK (`save same: True`).
3. Kiểm trên Play Mode (`1080×1920` & `1320×2868`) các ca của `U-278`:
   - HUD TNT `9 / 20 / 28` lúc phóng to (`≤ 1.12×`) cách mép `BLAST!` `≥ 4 pt`, không bị cắt.
   - Lose ví `0 / 300 / 899 / 900` (ba ca đầu số `900` đỏ + `"Need N more"` `≥ 16 pt`, bấm vẫn mở gói xu; ví `900` trắng) + giá VND `"1.234.000 ₫"` lề `≥ 8 pt`.
   - `StreakWarn`: tiêu đề `"Lose Your Streak?"`, `"4 wins in a row"` + dòng thưởng, `"Go Back"` / `"Give Up Streak"`, không còn `X` thứ hai ló phía sau.
   - Win `3/5` và `5/5`: tổng số trên thẻ = mức ví tăng (`5/5` sau khi rương mở ghi `"+100"` thay `"5/5"`), nút quảng cáo `"×2 Rewards"` cộng đúng `x2Pay`.
   - `"Not Quite!"` `42 %`: không lặp `42%`, có `"85%"` cạnh vạch xanh.
4. Không đổi level/JSON/vật lý → không cần chạy lại L1–L5. Lưu ý `uxtour/index.md` (kiểm mốc > 3 giờ nếu cần).
