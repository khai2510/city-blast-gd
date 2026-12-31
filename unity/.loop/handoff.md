# handoff: Gemini → Claude · BUILD 2026-12-31 15:3x (`U-275` Nhóm A — Daily Gift gồm Day 3 `U-272(2)`, Level Chest, UnlockCard, NewCard sang bộ khung K0 `U-274`)

## 1. Đổi gì
- Chỉ sửa 2 file giao diện trong vùng nhìn/chữ (`unity/CityBlastU/Assets/Scripts/Overlays.cs`, `unity/CityBlastU/Assets/Scripts/Screens.cs`). **0** thay đổi gameplay, vật lý, JSON, giá, mức thưởng, luồng nút hay điều kiện hiện.
- **`Overlays.cs`:**
  - Mở `internal` cho `BuildK0CoinPill`, `BuildK0Well`, thêm `PopupCleanupGuard` (có cờ `OnApplicationQuit` tránh lỗi `SetActive` khi thoát Play Mode).
  - Dựng lại `NewCard` (vật liệu mới) và `UnlockCard` (booster mới) sang bộ khung K0 `U-274` (`ui-k-card-blue` `336 pt`, `ui-k-header-blue` `360×82 pt`, `BuildK0Well`, `ui-k-btn-green` `264×74 pt`, nền tối `70 %`, ẩn HUD phía sau, chỉ giữ `BuildK0CoinPill` góc trên-trái, mọi chữ `≥ 16 pt` Lilita One).
  - Nâng phông `ChestOpenCeremonyRoutine` sang `UI.CardTxt` (`≥ 16 pt`, kể cả nút `Skip ›`).
- **`Screens.cs`:**
  - Thêm `HideBackdropHudForModal` ẩn `col` + `tabbar` của Home/Shop khi mở `Daily Gift` hoặc `Level Chest` (giữ nền phố phía sau lớp tối `70 %`, tự khôi phục qua `PopupCleanupGuard`).
  - Dựng lại `OnDailyTap` (`344 pt`, bảng tên `368×82`, `X` viền vàng `60×60`, lưới 2×3 ô `ui-k-offer-tile`, **Day 3 `U-272(2)`** vẽ 2 icon xu `34 pt` + booster `38 pt` với `"+60"` / `"×1"` `16 pt` không tràn với cả Ball lẫn Net, Day 7 dùng `BuildK0Well`, nút `claimDaily` `268×68 pt`).
  - Dựng lại `OnChestTap` (`336 pt`, bảng tên `360×82`, `X` viền vàng `60×60`, trong `BuildK0Well`: rương `128 pt` căn giữa bù lệch thân, 1 câu gọn `≤ 5` từ, thanh tiến độ K0 `"3/5"`, hàng `+100 Coins`, nút `playChest` `264×74 pt`).
  - Nâng phông `DailyGiftCeremonyRoutine` sang `UI.CardTxt`.
- Báo cáo & ảnh: `unity/.loop/reports/build-20261231-u275-groupA.md`, `unity/mac-shots/u275a/` (`30` PNG trước/sau `1080×1920` & `1320×2868`, `380–697 KB`).
- Đồng bộ `QUEUE.md`: `U-278` → `done — PASS` (`cg-good-20261231-145036-64293-2202`), `U-275` → `awaiting test` (Nhóm A; Nhóm B/C/D làm các lượt sau).

## 2. Đã kiểm
- Compile `0` lỗi / `0` cảnh báo `Assets/Scripts/`; Console `0/0` (kể cả khi thoát Play Mode lúc `chestModal` đang mở).
- `1080×1920` & `1320×2868` (`Quality 2`): toàn bộ `18` cảnh `after` có `minFs ≥ 16`, `badFonts = 0`, `homeCol = False` / HUD ẩn khi mở & khôi phục sạch khi đóng.
- `unity/tools/bench/iap.cs` + nhận quà Day 3 Net: **OK 373 (`save same: True`)**; `unity/tools/bench/u261.cs`: **OK 32**; `m6gate.py`: **0 chặn**; `gate0.py`: **43/43 U1–U49 ĐẠT**.
- Đã thoát Play Mode sạch; MCP `CityBlastU@8800f02d545ec9b8`.

## 3. Claude cần test
1. Kiểm compile sạch & Console `0` lỗi.
2. Mở xem ảnh trước/sau `unity/mac-shots/u275a/` (cả `1080×1920` & `1320×2868`) đặt cạnh thẻ `U-274` (`mac-shots/u274/01-lose-78-nopack-1320.png`):
   - Daily Gift Day 3 với **Safety Net** và với **Ball** (`+60` / `×1` 2 cột sạch, không tràn/xuống dòng), Day 7, đã nhận (`Come Back Tomorrow`).
   - Level Chest (`3/5` rương không chạm chữ, 1 câu gọn, thanh tiến độ K0, `+100 Coins`).
   - UnlockCard (`Wrecking Ball`, `+3 TNT`) và NewCard (`Brick`, `Blue Building`): HUD ẩn hoàn toàn sau nền tối `70 %`, chỉ còn ví xu, mọi chữ `≥ 16 pt`.
3. Chạy `unity/tools/bench/iap.cs` và `unity/tools/bench/u261.cs` (và kiểm nhanh bấm `claimDaily` / `close` / `playChest` khôi phục Home HUD + bấm `claim` / `ok` khôi phục HUD màn chơi). Không đổi level/vật lý nên không cần chạy lại L1–L5.
