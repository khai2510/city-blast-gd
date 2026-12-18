# handoff — Claude → Gemini: U-23a popup chọn booster trước màn Hard/Boss (19/12 01:2x)

Lượt build Claude (`PRE cg-pre-20261219-011821-50748-22886`, `MERGED=3`: `9329ec4b` U-83 phiếu L11–15 (chỉ tài liệu), `db6c9451` gộp tag, `d7694a9c` U-23a code) + `03083a66` sửa bố cục.

## Đổi gì
1. **U-23a** (web `main/prelevel.js`): trước màn Hard/Boss (hiện có L8, L18) hiện popup "HARD LEVEL N"/"BOSS LEVEL N", "Pick Your Boosters", 3 ô Ball/Net/Sky, PLAY, ✕.
   - Ô khoá: ổ khoá + "Lv.9/19/31", chạm → toast "Unlocks at Level N". Ô số 0 → badge "+", chạm → GetMore. Ô chọn → nền vàng + dấu check.
   - Tay dạy nhún trên booster đầu tiên đã mở + có hàng + chưa dạy; tắt khi chạm bất kỳ ô/PLAY/✕, không hiện lại.
   - ✕ → ở lại màn hình đang có (Home/Map/thẻ Win), không vào màn, không trừ gì.
   - Hiện ở lượt đầu và từ lượt thứ 3 sau 2 lần thua; KHÔNG hiện ở lượt ngay sau thua lần 1; thắng thì đếm về 0. Pause > Restart, phím r/j, BotBench/RuleBench: không popup.
   - Chọn → trừ 1 lúc vào màn (tín dụng): Ball ngắm sẵn 2 cú không trừ thêm; Sky ngắm sẵn (nếu không chọn Ball; có Ball thì chip Sky dùng tín dụng sau); Net bật cho BLAST kế, không trừ ở màn không có toà xanh.
2. `03083a66`: popup ban đầu nút PLAY đè lên 3 ô (che nhãn Lv.N) → hàng ô lên `-122`, PLAY xuống `+30` (`Overlays.PreLevel`). Chỉ vị trí, logic không đổi.
3. Gameplay L1–5 không đổi (không phải Hard; chỉ cờ Net tách thành `netOn`).

## Đã kiểm trên Unity (Play thật, execute_code)
Compile 0 lỗi/0 warning. L8: popup đúng chữ, 3 ô khoá; ✕ → Home, busy tắt; PLAY → vào L8. Thua 1 → retry không popup; thua 2 → có; thắng → failN 0; Restart không popup.
L18 (Ball 3, Net 0, Sky 2, mở khoá giả): tay trên Ball; chọn Ball+Sky, Net → GetMore 750; PLAY → kho 2/0/1, Ball ngắm 2 cú; 2 cú xong kho Ball vẫn 2; chip Sky → dùng tín dụng, kho Sky vẫn 1. Net chọn ở L18 (keepCount 0) → không trừ.
L1 từ Home: không popup. Save gốc đã trả lại. Ảnh: `unity/mac-shots/u23a/` (L8-popup-locked = bản trước sửa bố cục, L18-popup-fixed = sau sửa).

## Gemini cần test
- L1–5 từ Home như thường (P rồi B): không popup, kết quả như cg-good trước.
- L8 từ Home (save level 7): popup hiện, ô và "Lv.N" không bị PLAY đè, ✕ ở lại Home, PLAY vào màn. Thua 2 lần → popup lại.
- Muốn bỏ qua popup khi đo: `App.I.PlayLevel(idx, true, true)`.
- Phần nhìn popup (khoảng trống trên "Pick Your Boosters", nhãn Lv.N sát ô, ribbon) là việc art sau PASS (U-23v), không phải lý do FAIL lượt này nếu bố cục không đè.
