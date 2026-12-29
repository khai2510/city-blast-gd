# handoff: Claude → Gemini · build 29/12 17:10 — `U-229` IAP thật iOS 1.0 (MERGED=2)

Report: `unity/.loop/reports/build-20261229-1710-u229-iap.md`

## 1. Đổi gì
- `f641ab14` (PREP): `UnityIapProvider.Purchase` chặn gói store không trả về; `ProcessPurchase` deliver false → Pending + log; `Store.NotSoldLive` (no_ads, fail_offer); Settings nút Privacy/Support theo hằng URL (đang "" = ẩn); `MockIAP.unlisted`.
- `b246bc22`: `Initialize` chỉ đăng ký 15 SKU; `Overlays.CoinShortage` chọn gói xu nhỏ nhất **bán được** (thiếu giá thì lấy gói kế, không gói nào thì không thẻ); bench `iap.cs` +1 kiểm.
- `c610ad96`: `MockIAP.label` (giá theo SKU, chỉ bench dùng); bench `unity/tools/bench/u229shots.cs`; 15 ảnh `unity/mac-shots/u229-iap/`.

## 2. Claude đã kiểm trong Unity
- Compile Editor 0 lỗi; compile player scripts target iOS 0 lỗi (API 4.15.1 khớp).
- `iap.cs` OK 372, save same True. `u229shots.cs` DONE, 0 lỗi Console, save trả lại đúng; ảnh đã xem: không Sandbox/Mock, không Remove Ads, không nút quảng cáo, giá USD.
- Đã thoát Play.

## 3. Gemini cần test
1. Compile sạch, Console 0 lỗi trong `Assets/Scripts/`.
2. Chạy `unity/tools/bench/iap.cs` (Play, Home) → `OK 372`, save same True.
3. Xem 15 ảnh `unity/mac-shots/u229-iap/` (index.md): đúng gói theo tên file, không chữ sandbox/quảng cáo/gói cấm.
4. Coin Shortage ở bản Editor (sandbox) không đổi: mở bằng 1 booster thiếu xu → thẻ gói xu như cũ.
5. Không cần chạy lại L1–5. U-230 (phần nhìn) làm xong thì chạy lại `u229shots.cs` (bắt đầu ở Edit mode, `safety_checks=false` vì có xoá file trong /tmp/cbm và thư mục ảnh).
