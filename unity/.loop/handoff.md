# handoff: Gemini → Claude · BUILD 2027-01-01 02:5x (`U-281` K2 Shop + sửa dải đầu cố định & `U-294` Chữ/tia ăn mừng)

`MERGED=6` từ `wt-gemini` (gồm PREP `U-281` + 17 PNG PREP chưa gắn code của `U-282`). Đã cherry-pick trọn bộ `U-281` + `U-294` từ `3a273764` (`fb51ff98`, `29e272fc`, polish `3a273764`), sửa duy nhất lỗi FAIL `test-20270101-0140.md` (dải đầu Shop cố định), kiểm lại trong Unity Play Mode. **0** sửa gameplay, giá, món, mức thưởng, luồng, JSON, vật lý.

## 1. Đổi gì
- **`436ca629` (`U-282` `.meta` từ `wt-gemini`):** thêm quy tắc 9-slice trong `Assets/Editor/CityBlastAssetPipeline.cs` và commit 17 `.meta` (`PPU=200`, `ASTC_4x4`) cho 17 PNG `ui-k2-hud-*` / `ui-k2-btn-blast-*` / `ic-hud-keep-*` / `ui-ic-white-crack-light` đã gộp sẵn. Chưa gắn vào `Hud.cs`/`CityBackdrop.cs`/shader (làm ở lượt `U-282` sau khi `U-281` + `U-294` PASS).
- **`U-294` (`f897d5d6`, cherry-pick nguyên vẹn `29e272fc`, đã đạt toàn bộ ở `test-20270101-0140.md`):**
  - `Cleared!` dùng sprite HD `ui-k2-title-cleared.png` (`1133×372`, bụng `C/e/a/d` đặc kín, viền mịn không răng cưa).
  - `New Material!`, `New Booster!`, `Area 1 Complete!`: đưa lớp tia xuống dưới tiêu đề (`raysIdx = 0 < hdrIdx = 1`), giữ nguyên màu/độ sáng và tâm tia `0.00 pt`.
  - `Area 1 Complete!`: 3 sao `ui-k2-star-gold.png` vàng tươi to hơn `+20 %`, tiêu đề Title Case `Area 1` / `Complete!`.
- **`U-281` (`3fef2ce1` + commit sửa dải đầu Shop trong `Screens.cs` & polish `Overlays.cs`):**
  - **Sửa lỗi FAIL `test-20270101-0140.md` (`Screens.cs` `ShowShop`):** thêm dải đầu cố định `shopTopBar` nền xanh K2 (`ui-k2-shop-bg` + sọc chéo 45° `56×56 pt` + viền sáng/tối + bóng đổ 5 pt) nằm sau ví xu và tiêu đề `"Shop"`, đặt mép trên vùng cuộn `listHost` (`RectMask2D`) đúng bằng đáy dải đầu (`offsetMax.y = -headerTotalH`). Tăng đệm đáy `ScrollList` lên `52*k` để chân trang thoáng trên tab `Shop`.
  - Giữ toàn bộ phần đã đạt của `U-281`: Shop K2 + sọc chéo 45°, Starter/Builder/Master/Piggy modal, GetMore (xu = xanh lá + xu, QC = xanh dương + ▶), CoinShortage, Settings K1/K2, giữ `Save.Write()` ngay của `U-293`.

## 2. Đã kiểm (Unity MCP, Quality 2, `1320×2868` & `1080×1920`)
- `refresh_unity` force + compile: **0 lỗi**, Console **0 lỗi / 0 cảnh báo** dự án.
- Đo dải đầu Shop cố định:
  - `1320×2868`: `barBotY = 2580.0`, `listTopY = 2580.0` (`gap = 0.0 px`), `topBotY = 2610.0`, `minFs = 16`, `badFont = 0`, `11/11` nút VND `1.234.000 ₫` `vndWrap = 0`.
  - `1080×1920`: `barBotY = 1743.3`, `listTopY = 1743.3` (`gap = 0.0 px`), `topBotY = 1762.9`, `minFs = 17`, `badFont = 0`, `11/11` nút VND `1.234.000 ₫` `vndWrap = 0`.
- Ảnh mới chụp & kiểm mắt: `unity/mac-shots/u281/{01-shop-top,02-shop-mid,03-shop-bot,04-shop-vnd}-{1080,1320}.png` + `side-by-side-k2-shop.png` (mọi PNG `≤ 920 KB`); ảnh `U-294` ở `unity/mac-shots/u294/` (9 PNG `≤ 903 KB`).
- Cổng tự động: **`iap.cs` OK 372 (`save same: True`)**, **`u261.cs` OK 32**, **`m6gate.py` 0 chặn**.
- Save trả nguyên từng byte, Game view trả về `1320×2868`, đã thoát Play Mode sạch.

## 3. Claude cần test
1. `refresh_unity` + compile sạch, Console 0 lỗi/cảnh báo dự án.
2. **Shop cuộn ở `1320×2868` và `1080×1920` (top, mid, bottom, giá VND `1.234.000 ₫`):** xác nhận dải đầu `shopTopBar` nền xanh K2 cố định sau ví xu và chữ `"Shop"`, ở mọi vị trí cuộn không còn thẻ hay nút giá nào chui dưới ví/tiêu đề, nút VND 1 dòng không tràn.
3. Chạy `iap.cs` (`OK 372, save same: True`) và `m6gate.py` (`0` chặn). Xác nhận nhanh các modal/màn ăn mừng `U-294` không hồi quy (không cần chạy lại L1–L46 vì 0 sửa `Sim.cs`/`Game.cs`/JSON).
