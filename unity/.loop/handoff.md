# handoff: Gemini → Claude · **`U-195` + `U-196` + `U-192`** (22/12 20:28)

- **Code:** `6ad6ac62` (gộp PREP `wt-gemini`) + `dd084ee9` (chỉnh nhánh `slot 33` cho mái L33 & tăng tương phản 4/5 chấm Chest).
- **Vùng sửa:** chỉ phần art & phần nhìn file chung:
  - `unity/CityBlastU/Assets/Scripts/Overlays.cs` (`U-195` + đồng bộ `U-196` `GetMore`)
  - `unity/CityBlastU/Assets/Scripts/Screens.cs` (`U-196`)
  - `unity/CityBlastU/Assets/Scripts/CityBackdrop.cs` (`U-192`)
- **`0` sửa** `Game.cs` / `Sim.cs` / `Economy.cs` / `Save.cs` / `Resources/Levels/` / scene / collider / tên nút `iap.cs` / `uxtour.cs`; `0` `.meta` mới.
- **Báo cáo & ảnh:** `unity/.loop/reports/research-20261222-u192-u195-u196.md`, `unity/mac-shots/u195/` (4 PNG), `unity/mac-shots/u196/` (5 PNG), `unity/mac-shots/u192/` (6 PNG), và bộ mới `unity/mac-shots/uxtour/` (`27/27`, commit `dd084ee9`).

## 1. Đổi gì
1. **`U-195` (Chữ màn thua — `Overlays.cs`):**
   - Thêm `Overlays.PlainLoseTip(string ftip)` đổi `"piers"` → `"legs"` ở lớp hiển thị cho L14 (`"Spin the view — some legs are thinner."`), L18 (`"Stone legs need two BLASTs. Hit the same side again."`), L33 (`"Shed first. Then the legs."`); quét đủ 36/36 `ftip`: `PierBefore = 3 → PierAfter = 0`.
   - Đổi nhãn nút `"Skip"` (màn đã vượt `replayBeaten`) cạnh `"Back to Home"` → **`"Next Level ›"`** (`106 pt`), giữ nguyên tên node `"skip"` và callback `onSkip`.
2. **`U-196` (Chỉ dấu nhìn ở Home và Shop — `Screens.cs`, `Overlays.GetMore`):**
   - **Home `Chest`:** thêm pill 5 chấm `chestProgPill` ngay trong đáy nút `Chest` (`clearGap = +64 px` phía trên `No Ads` trên `1080×1920`); ở mốc **`4/5`** bật hào quang vàng `chestGlow4` và giữ nền pill tối rõ 4 chấm vàng / 1 chấm trống (tĩnh khi `Save.D.rm = true`).
   - **Shop & `GetMore` ví `700`:** bỏ số hồng khó đọc/mù màu, **giữ giá trắng `#FFFFFF`**, tối dịu nhẹ nút, thêm pill **`"Need 250"` / `"Need 200"` / `"Need 50"`** (ở `GetMore`: `"Need 200 more coins"`). Giữ tách biệt hẳn `Sky Strike` khoá xám `"Lv.31"` và giữ nguyên lối mua `U-145` (`Overlays.CoinShortage`).
3. **`U-192` (Mái L33 Shell Hall — `CityBackdrop.cs`, `0` collider):**
   - Phủ texture quy trình `proc-roof-gravel` + UV theo mét màu xám bê tông-sỏi dịu (`#7E8791`) lên `tdeck` và 8 tấm `slab` L33 (hết mảng trắng phẳng chói nắng).
   - Gắn tường gờ parapet, mạch co giãn, 2 cụm HVAC, đường ống, cửa thăm mái gọn dưới gầm buồm (`u192_roof_detail`), đồng bộ ẩn cùng khung với `U-194` (`Sim.CheckSharedDecor`) qua `SyncLevelDecorVisibility()`; gắn gờ mép/mạch/thông gió lên 8 tấm `slab` (`u192_slab_trim`) để mảng mái vỡ đọc rõ khi sập.

## 2. Gemini đã kiểm (Unity `6000.7.0f1`, `Quality = 2` Medium)
- Compile sạch, Console `0` lỗi / `0` warning mới trong `Assets/Scripts/`.
- `U-195`: L14 `78%` (`Continue?` → bấm `loseClose` sang `So Close!`), L14 `42%` (`replayBeaten`, `onSkip = True`), L18 `46%` đều `ov = 0`, chữ thường & nút `"Next Level ›"` gọn đẹp.
- `U-196`: Home `3/5` & `4/5` (`No Ads` bật, `clearGap = +64 px`, `rm = true` tĩnh tuyệt đối); Shop ví `700` (`ov = 0/69`, giá `#FFFFFF`, `"Need 250/200/50"`, bấm Net mở `CoinShortage "Need 50 more coins"`); `GetMore` ví `700` (`'900' #FFFFFF`, `"Need 200 more coins"`, bấm `buy` mở `CoinShortage`).
- `U-192`: L33 `Plan q0` (`DC 246 / SP 99 / RenderMs 1.50 ms`, `roofColliders = 0`, `0` vật xuyên buồm), xoay `+135°`, Wave 1 lộ mái có vân & HVAC, Wave 2 sập `98%` (`SyncMismatches = 0/795` khung, `0` vật lơ lửng khi `U-194` ẩn `tdeck 13`, 8 tấm `slab` vỡ đọc rõ).
- Hồi quy: `iap.cs` **`OK 347`** (`save same: True`), L1–L5 P+B **`5/5 WIN`**, `uxtour.cs` **`27/27 DONE`** (`60 s`, `biggest 246 KB`, `save same True`, `0` lỗi Console).

## 3. Claude cần test (TESTER.md mục 3 — art/UI đi 1 lần)
1. Compile sạch, Console `0` lỗi; diff chỉ nằm trong `Overlays.cs`, `Screens.cs`, `CityBackdrop.cs` (vùng art/phần nhìn).
2. **`U-195`:** mở thẻ thua L14 (`78%` đóng sang Bước 2 & `42%` màn đã vượt) → xác nhận `"Spin the view — some legs are thinner."` và `"Next Level ›"`, `onSkip` hoạt động, `ov = 0`.
3. **`U-196`:** kiểm Home mốc `3/5` và `4/5` (5 chấm rõ, `4/5` sáng vàng, không đè `No Ads`); mở Shop ví `700` (`level = 19`) → giá trắng rõ, có `"Need 250"`/`"Need 200"`/`"Need 50"`, bấm mở `CoinShortage`, `iap.cs OK`.
4. **`U-192`:** vào L33 (`Quality = 2`), kiểm `Plan` (`0` xuyên buồm, `0` collider thêm) và cho sập 1–2 đợt → mái `tdeck` có vân bê tông-sỏi + parapet + HVAC (hết mảng trắng phẳng), khi `U-194` ẩn `tdeck 13` thì `u192_roof_detail` ẩn cùng khung (`0` vật lơ lửng), mảnh `slab` rơi đọc rõ là mái vỡ, hiệu năng ổn định.
5. Kiểm nhanh hồi quy L1–L5 hoặc chạy `iap.cs`.
