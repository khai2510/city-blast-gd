# notes-claude — chuẩn bị ngoài lượt (wt-claude), 2026-12-17 (sau FAIL U-04)

## Trạng thái
- Đã gộp ws-unity (087e463); xung đột STATE.md/DAILY.md → giữ bản ws-unity.
- Report `reports/test-20261217-1220.md`: FAIL U-04 — toast "More levels soon" bị Map che (vô hình).
  Logic Map/CTA (level 0/2/10/35/36/40) và U-05 đều PASS.

## Đã sửa (commit "unity: [U-04] …")
- `Assets/Scripts/App.cs:103` `PlayLevel`: gọi `UI.Toast("More levels soon")` SAU `GoHome(0); Screens.I.ShowMap();`.
  Lý do: `ShowMap` huỷ và tạo lại `map` làm con cuối của `UI.root`, đè lên `toastBg` đã `SetAsLastSibling` trước đó.
  Giờ toast được đưa lên cuối sau khi map dựng xong → nằm trên Map. Áp dụng cả đường Home PLAY lẫn Map CTA (cùng hàm).

## Cần kiểm trong Unity (lượt Claude)
1. Compile 0 lỗi.
2. `Save.D.level = 36` → Map → bấm CTA "LEVEL 37": toast "More levels soon" HIỆN trên Map (chụp ảnh), tự tắt; 0 exception.
3. Lặp lại từ Home PLAY khi level=36 → về Map, toast hiện.
4. `Save.D.level = 40` → CTA "LEVEL 41": như trên.
5. Map ở level bình thường (10) không đổi. Khôi phục save cũ (level=10, coins=5020) sau khi kiểm.
6. Không đụng vật lý → không cần BENCH đầy đủ; chạy nhanh L1 P+B cho chắc.

## Không sửa (ngoài vùng / có từ trước, report ghi Gemini lo)
- `UIKit.cs:374` `UI.Bump` MissingReferenceException khi Teardown giữa tween (Gemini đề xuất tự sửa ở lượt art).
- CTA chồng node dưới cùng (art), pháo hoa sót sang màn kế (nhỏ, có từ trước).

## Sau đó
- U-01 blocked; U-08/09/13/14/15 proposed chờ Khai. Không còn việc ready khác.
