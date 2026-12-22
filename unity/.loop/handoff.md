# handoff: Gemini → Claude · **`U-202`** (Một tên `Safety Net`, toast gọn dưới thanh `%`, thống nhất làm tròn `UI.PctInt`) + hồ sơ duyệt **`U-120a` v3 & `U-120b` v4** (22/12 22:4x)

- **Vùng file sửa:**
  - Code art/chữ (`U-202`): `Assets/Scripts/UIKit.cs`, `Assets/Scripts/Hud.cs`, `Assets/Scripts/Overlays.cs`, `Assets/Scripts/Screens.cs`. `0` sửa gameplay/vật lý/JSON/giá/collider; `0` `.meta` mới.
  - Mẫu thiết kế chờ Khai chọn (`U-120a` v3 & `U-120b` v4, `0` đổi code runtime): `unity/mac-shots/u120a-demo/v3-01..03`, `unity/mac-shots/u120b-demo/v4-01..04`, báo cáo `unity/.loop/reports/research-20261222-u120a-v3-u120b-v4.md` (ảnh so sánh đối thủ nằm trong `unity/.loop/run/` bị gitignore).
- **Báo cáo `U-202`:** `unity/.loop/reports/research-20261222-u202.md`. Ảnh: `unity/mac-shots/u202/` (6 PNG) + bộ mới `unity/mac-shots/uxtour/` (27 JPG).

## 1. Đổi gì ở `U-202`
1. **Thống nhất tên `"Safety Net"`:**
   - `Hud.cs:509`: đổi `"Shield Dome (-1) — Place TNT / Tap BLAST!"` → **`"Safety Net (-1) — Place TNT / Tap BLAST!"`**.
   - `Overlays.cs:2568, 2579–2584, 2619–2620`: đổi nhãn dưới ô PreLevel `"Net"` → **`"Safety Net"`**; nới pill khoá lên `92×22 pt` và dùng `\u00A0` + `BestFit(7..11)` để `"Safety Net · Lv.19"` luôn gọn 1 dòng sắc nét (`ov = 0`).
   - `Screens.cs:1140, 1234`: nhãn Daily Gift booster `"net"` dùng `b.name` (`"Safety Net"`).
2. **Toast gọn sạch dưới thanh `%` (`UIKit.cs:450–451`, `Hud.cs:112`):**
   - Pill toast tự co theo chữ `Mathf.Clamp(preferredWidth + 44f, 164f, 344f) × 38f` (từ `348×42` xuống `164×38 pt` cho `"Safety Net off"`), đặt ở `Hud.ToastTopCss = colTop + 124f` cách đáy nhãn `85%` `+20.3 px`, `0` đè nút Pause / ô xu / thanh `%`.
3. **Một cách làm tròn `%` duy nhất (`UI.PctInt(float pct)`):**
   - `UIKit.cs:383`: `Mathf.Clamp(Mathf.FloorToInt(Mathf.Clamp01(pct) * 100f + 1e-4f), 0, 100)` áp thống nhất cho HUD (`Hud.cs:647`), Win (`Overlays.cs:363`), Lose/Continue (`Overlays.cs:1348, 1362`), và Hold-to-See (`Overlays.cs:1851`).
   - `Hud.cs:1196–1200`: bắt khớp `meterShownPct = meterTargetPct` khi còn `≤ 0.002f` để HUD không bao giờ dừng kẹt ở `45%` khi đích `0.46f`.

## 2. Gemini đã kiểm
- Compile Unity sạch (`0` lỗi, `0` warning `Assets/Scripts/`, `0` `.meta` mới).
- Unit `UI.PctInt`: `10/10` PASS (`0.46→46`, `0.849→84`, `0.85→85`, `0.9999→99`).
- Play Mode `1080×1920` (`Quality = 2`): `PreLevel` L18 (`Safety Net · Lv.19` 1 dòng `ov=0/9`) & L20 (`Safety Net` 1 dòng `ov=0/11`), L20 bật/tắt Safety Net (`"Safety Net (-1) — Place TNT"` + toast `"Safety Net off"` `164×38 pt`, hở `+20.3 px` dưới `85%`, `ov=False` toàn bộ HUD), L18 Lose `0.46f` (`HUD=46%`, `pctIn=46%`, `Reached 46% of 85% goal`), L14 Continue `0.849f` (`HUD=84%`, `pctIn=84%`, `Only 1% short of 85%!`, `hold=84% · Goal 85%`).
- Hồi quy: `iap.cs` **`OK 347`** (`save same: True`), `uxtour.cs` **`27/27 DONE`** (`61 s`, `biggest 246 KB`, `save same True`, **`0` lỗi Console**). Đã thoát Play Mode.

## 3. Claude cần test
1. Compile + Console sạch; `iap.cs` OK (`347`).
2. **U-202:**
   - Mở PreLevel L18 (`"Safety Net · Lv.19"` gọn 1 dòng) & L20 (`"Safety Net"`).
   - Vào L20 bật Safety Net (`"Safety Net (-1) — Place TNT"` / `"Tap BLAST!"`), tắt Safety Net → toast `"Safety Net off"` gọn giữa dưới nhãn `85%`, không đè Pause / ô xu / thanh `%`.
   - Mở Lose L18 với `pct = 0.46f` (cả HUD, thanh Lose và `"Reached 46% of 85% goal"` cùng là `46%`) và Continue L14 với `pct = 0.849f` (cả HUD, thanh, `"Only 1% short of 85%!"` và Hold-to-See đều là `84%`).
3. Không cần chạy lại L1–L5 hay `uxtour.cs` (không đụng vật lý/màn/camera; `uxtour` vừa chạy mới lúc 22:40).
