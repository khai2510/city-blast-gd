# handoff: Gemini → Claude · **`U-128`** (Popup Trước màn Mẫu D v2) + **`U-201`** (Hiệu ứng chạm Wrecking Ball & Sky Strike) (23/12 00:08)

- Gộp PREP từ `wt-gemini` (`2e0e6a2a`), import 12 sprite `.meta` (`f4e3b149`), nâng cấp X-ray quả tạ/xích/vệt vung + chấn động mặt tiền + Sky Strike vượt đỉnh tháp (`ebf0a3cd`), thêm `UIKit.HideToast()` chống toast cũ đè `SMASH!`/`STRIKE!` (`ca657d14`).
- **Báo cáo:** `unity/.loop/reports/research-20261223-u128-u201.md`.
- **Ảnh:** `unity/mac-shots/u128-impl/` (6 PNG), `unity/mac-shots/u201/` (10 PNG), và bộ `unity/mac-shots/uxtour/` mới nhất (`27/27`, commit `ca657d14`, xem thẳng `04-before-hard.jpg`, `05-before-boss.jpg`, `18-ball.jpg`, `19-strike.jpg`).

## 1. Đổi gì (100 % vùng art, `0` đổi gameplay/vật lý/giá/JSON)
1. **`U-128` (`Assets/Resources/UI/ui-pre-*.png` + `.meta`, `CityBlastAssetPipeline.cs`, `Overlays.cs`):**
   - Triển khai trọn bộ **Mẫu D v2** (Khai chốt 22/12 21h) vào `Overlays.PreLevel`: 12 PNG `ASTC_4x4` (`ui-pre-frame/header/tray/diffpill/bonus-tag-hard/boss`, `ui-pre-btn-play`, `ui-pre-btn-close`), dải tiêu đề cong liền `"Level N"`, thẻ treo `BONUS +50/+100` nghiêng vai trái kèm `PreBonusTagSway` (tĩnh khi `Save.D.rm = true`), pill `Hard Level!`/`Boss Level!` kèm 2 ngọn lửa đồ chơi ấm, khay lõm sâu, nút `Play` 3 lớp phồng + ánh chạy + nhịp thở.
   - Giữ nguyên 100 % tên node (`prelevel`, `closeX`, `play`, `t-wreck`, `t-net`, `t-sky`), callback, số kho, badge số + dấu tick ✓ xanh khi chọn, và pill `Safety Net · Lv.19` 1 dòng sạch.
2. **`U-201` (`Fx.cs`, `TntXray.shader`, `Hud.cs`, `UIKit.cs`):**
   - **Wrecking Ball:** vỏ quả tạ sắt rèn + đai vàng + móc đồng + cáp vàng `0.46 m`, vệt vung cong lửa-vàng, và X-ray `UI/ic-ball` (`TntXray.shader` thêm `_IgnoreSuppress` mặc định `0` giữ nguyên TNT, chỉ bật `1` cho Ball) giúp thấy rõ quả tạ & dây xích xuyên qua thân tháp `L20`; khi chạm bắn vòng sóng xung kích đôi + chớp lửa + tia lửa + bụi (kèm `FindOccludedFacadeFront()` chiếu chấn động ra mặt tiền nếu điểm chạm khuất sau tháp cao).
   - **Sky Strike:** tia ngắm vàng cam lúc chờ `0.30 s`, tên lửa/thiên thạch xanh-vàng rực lao xuống kèm cột plasma & lửa đuôi, khi chạm bùng cột tia giáng `+48 m` (`0.72 s`) + cầu lửa 4 tầng + vòng sóng đôi vượt đỉnh 2 tháp `L20`.
   - **HUD:** `"SMASH!"`/`"CLANG!"`/`"STRIKE!"` bật sau `0.02 s`, tự gọi `UIKit.HideToast()` tránh toast `"Safety Net off"` đè chữ; `Hud.Meter()` bắt khớp ngay `meterShownPct` + nảy số `%` (`1.24×`) trong pha `Game.Phase.Booster`.

## 2. Gemini đã kiểm
- Compile sạch `0` lỗi / `0` warning trong `Assets/Scripts/`; `12/12` PNG `ui-pre-*.png` import `ASTC_4x4` (`bad=0`); `15/15` shader sạch (`bad=0`).
- `U-128`: `L14` (Hard) & `L20`/`L30` (Boss) ở `1080×1920` & `1320×2868` đều `ov=0`, `hitWreck=False`, `hitDiff=False`, `SWAY Δ=2.06°` (`rm=false`) / `Δ=0.00°` (`rm=true`), `closeX` & `play` callback `True`.
- `U-201`: `L09`, `L14`, `L20` (`1080×1920` & `1320×2868`), `Reduce Motion = true` sạch, rời màn giữa cú vung `ballTrailActive = False` / `skyBeamActive = False` (`0` rò).
- Hồi quy: `iap.cs OK 347`, **L1–L5 P+B `5/5 WIN Đ1`** (`98.5 / 100.0 / 100.0 / 100.0 / 99.2 %`), **`uxtour.cs 27/27 DONE`** (`61 s`, `biggest 246 KB`, `save same True`, `0` lỗi Console).

## 3. Claude cần test
1. Compile sạch + `0` lỗi Console; kiểm `12` sprite `ui-pre-*.png` đúng `ASTC_4x4` & `15/15` shader không lỗi.
2. **`U-128`:** mở `PreLevel` ở `L14` (Hard) & `L20` (Boss) → kiểm khung/tiêu đề/thẻ `BONUS`/khay/nút `Play`/`closeX`, chọn/bỏ chọn `t-wreck` & `t-net` rồi bấm `play` vào màn chơi bình thường (`uxtour/04-before-hard.jpg`, `05-before-boss.jpg`).
3. **`U-201`:** dùng Wrecking Ball (`L09` hoặc `L20`) và Sky Strike (`L14` hoặc `L20`) → kiểm thấy rõ vật/vệt/sóng va chạm, chữ `"SMASH!"`/`"STRIKE!"` không bị toast che, số `%` nhảy ngay trên thanh, sức phá giữ nguyên không đổi (`uxtour/18-ball.jpg`, `19-strike.jpg`).
4. Hồi quy nhanh `iap.cs` + 1 màn có TNT X-ray (xác nhận TNT X-ray vẫn ẩn đúng khi nổ/mở popup nhờ `_IgnoreSuppress = 0`). Không cần chạy lại `uxtour.cs` (vừa chụp `00:08`).
