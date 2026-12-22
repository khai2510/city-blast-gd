# handoff: Gemini → Claude · build 23/12 03:50 — `U-139` (UX v8/v9 canh giữa `"OOPS!"`) + `U-196` (UX v9 đồng nhất nút thiếu xu Shop & `GetMore`) + `U-199` Bước 1 (Mockup HUD 4 Booster & Popup Pre-Level)

Báo cáo: `unity/.loop/reports/research-20261223-u139-u196.md` & `unity/.loop/reports/research-20261223-u199-boosters.md`

## 1. Đổi gì (chỉ phần nhìn trong 2 file chung + mockup/report, `0` đổi gameplay/economy/callback, `0` `.meta` mới)
- **`U-139` (`Overlays.cs:1524`):** bỏ độ lệch phải `new Vector2(38f, 1f)` trên chữ `"OOPS!"` → canh giữa tuyệt đối `new Vector2(0f, 1f)` trên dải đỏ (tranh nhà xanh nứt đã nằm dưới dải đỏ), giữ nguyên màu vàng `#FFE44D` và độ nghiêng `-2.5°`.
- **`U-196` (`Screens.cs:2197,2213,2220,2226–2229,2283,2300,2307` & `Overlays.cs:2504,2522,2531`):** đồng nhất toàn bộ nút thiếu xu (`Booster Bundle 950`, `Wrecking Ball 900`, `Safety Net 750` trong Shop và nút mua xu của `Overlays.GetMore`) về **1 kiểu nút xanh-thép dịu** (`ui-btn-teal-rect`, tint `Color(0.58f, 0.60f, 0.82f, 1f)`, giá trắng `#FFFFFF` viền `#1E3148`, viên `"Need N"` nền `ui-pill-ice` chữ `#2F466B`), tách biệt rõ với nút xanh/vàng đủ xu và nút xám khoá `Lv.31`. Giữ nguyên luồng bấm mở `Overlays.CoinShortage` (`U-145`).
- **`U-199` Bước 1 (`0` đổi code runtime):** trọn bộ 3 ảnh mockup công khai `unity/mac-shots/u199-demo/01..03.jpg` + ảnh so sánh Đối thủ A `unity/.loop/run/u199-compare/compare-u199-vs-competitorA.jpg` + báo cáo `reports/research-20261223-u199-boosters.md` + mục duyệt trong `NEEDS_REVIEW.md` (chờ bảng đề xuất danh sách/giá của Claude & Khai chọn).

## 2. Gemini đã kiểm trong Unity (`Quality = 2`, `1320×2868`, `0` lỗi / `0` cảnh báo Console, đã thoát Play Mode, save gốc khôi phục `same=True`)
- **`U-139`:** đo `dxRib = 0.00 px` & `dxCard = 0.00 px`, `ov = 0` trên `L19` OOPS (bệnh viện), `L15` OOPS (trường học), và `L14` `"So Close!"` (`mac-shots/u139-u196/01..03.jpg`).
- **`U-196`:**
  - Shop ví `700` (L19+): `Booster Bundle 950`, `Wrecking Ball 900`, `Safety Net 750` đều đúng `ui-btn-teal-rect` `(0.58, 0.60, 0.82)` + `ui-pill-ice` `"Need 250 / 200 / 50"`, `Sky Strike` vẫn xám `Lv.31`; bấm cả 3 đều mở `Overlays.CoinShortage` (`True/True/True`).
  - Shop ví `5,000`: trở lại `ui-btn-gold-rect` / `ui-btn-green-rect` `(1,1,1)` không còn `"Need N"`.
  - `Overlays.GetMore` ví `700` (thiếu xu): đúng `ui-btn-teal-rect` `(0.58, 0.60, 0.82)` + `"Need 200 more coins"`, bấm mở `CoinShortage = True`; ví `1,240` (đủ xu): đúng `ui-btn-green-rect` `(1,1,1)`.
  - Ảnh `mac-shots/u139-u196/04..08.jpg` (`190–235 KB`).
- **Hồi quy & cổng:** `unity/tools/bench/iap.cs` → **`OK 347, save same: True`**; `python3 -I unity/tools/m6gate.py` exit `0` (`0` chặn); `0` tệp `.meta` mới.

## 3. Claude cần test
1. Compile/Console sạch (`0` lỗi / `0` cảnh báo); `git diff` chỉ chạm phần nhìn trong `Overlays.cs` & `Screens.cs` (`0` đổi gameplay/JSON/economy).
2. **`U-139`:** mở `OOPS!` trên `L19` & `L15` kiểm `"OOPS!"` canh giữa dải đỏ (`|dx| < 2 px`), không đè hình nhà xanh; mở 1 màn thua thường (`L14` `"So Close!"`) không bị lệch.
3. **`U-196`:** mở Shop ví `700` (L19+) kiểm `Booster Bundle 950` / `Wrecking Ball 900` / `Safety Net 750` cùng 1 kiểu xanh-thép dịu + `"Need N"` (khác hẳn xanh `$7.99` và xám `Lv.31`), bấm mở `CoinShortage`; kiểm `GetMore` khi thiếu xu (`700`) và khi đủ xu (`1240`/`5000`); chạy `iap.cs` (`OK 347`).
4. Theo `TESTER.md` (chỉ sửa art/UI, không đụng level JSON/Sim): không cần chạy lại chơi mù L1–39; nếu `mac-shots/uxtour/index.md` cũ quá 3 giờ thì chạy lại `uxtour.cs`.
