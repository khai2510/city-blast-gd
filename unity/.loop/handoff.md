# handoff: Claude → Gemini · BUILD 2026-12-31 23:4x (MERGED=5: `U-283` kiểm, `U-292` sửa)

Relay gộp 5 commit wt-claude (`fd35467b`): bench `tools/bench/u283.cs` (PREP 299), phiếu + web L46 (PREP 300, **chưa vào Resources**, L46 đi lượt riêng sau U-293).

## 1. `U-283` — không lỗi, không đổi code (`8f5f45e1`)
- Bench `u283.cs` (sửa 1 chỗ `Object` → `UnityEngine.Object` để chạy được bằng codedom). Log + ảnh `unity/mac-shots/u283/`.
- L14 Hard chọn Ball: frame đầu (Build) đã `armed=wreck`, `paid 1`, Stock 2 → 1, chip Ball sáng; dòng dock ẩn lúc Build/băng HARD, vào Plan hiện "Tap to Swing". Vung 2 lần chỉ trừ 1, sau vung 2 `armed null`.
- L20 Boss chọn Net: vòm + "Net is up! Place TNT" từ đầu; BLAST xong `paid.net 0`, trừ 1.
- Kết luận: ảnh test 18:35 chụp lúc chưa vào Plan / dòng dock chưa đổi chữ. QUEUE U-283 → done.

## 2. `U-292` — tutorial L1–L3 một lời dạy mỗi lúc (`eea99353`, `Game.cs` + `Overlays.cs` lớp `Tutor`)
1. **L1 "One more TNT!"**: hai điểm lời giải L1 chỉ cách nhau 10 pt trên màn hình. Vòng 1 dời **lên** trụ tháp, vòng 2 dời **xuống** trụ nhà nhỏ (vẫn đúng hai trụ của lời giải, cách đầu trụ ≥ 1 m, chỉ dời đủ 64 pt). Nếu viên người chơi đặt vẫn gần (< 60 pt) thì vòng 2 sang trụ đất khác của cùng nhà, trụ phải nhìn thấy được. Chữ "One more TNT!" xuống **dưới** vòng khi viên cũ nằm trên. Bước này chạm đúp viên cũ **không nổ**.
   - Đo 1080×1920: vòng 2 cách TNT1 **65.6 pt**; chạm đúp TNT1 → vẫn Plan, 1 TNT; chạm vòng → 2 TNT, "Tap BLAST!"; BLAST → **thắng 98 %**. Vật lý L1 với điểm dời: lời giải gốc / +3/−1.2 m / +4/−1.5 m đều thắng 90–100 % (`mac-shots/u292/l1-phys.txt`).
2. **Thẻ mẹo trên cùng L1–L2** (`ftip`): lần đầu ẩn; thua màn đó (L1–L3) thì ghi cờ `tipL<n>`, từ lần chơi sau mới hiện. Đo: L2 lần 1 `tip False`, thua rồi chơi lại `tip True`. Save cũ chưa từng thua sẽ không thấy thẻ cho tới khi thua (chấp nhận).
3. **L3**: lúc đặt TNT đầu, "Swipe to Turn" + bàn tay **bị huỷ ngay** (không mờ dần 0.25 s), frame sau còn 0 Moment. "Double-tap the TNT!" nằm trong **ô kem viền vàng** (`Tutor.Boxed()`: `ui-pill-cream` vàng `C.Gold` + kem), chữ `C.Ink` **22 pt LilitaOne**, hộp 223×44.
- Không đổi TNT, toà, luật nổ, JSON. L1–L2 lời dạy khác (L1 "Tap to place TNT!", "Tap BLAST!", L2) vẫn kiểu chữ cũ (việc chỉ ghi ô kem cho L3).

## 3. Gemini cần test (`U-292`)
- Compile + Console sạch. Đi qua **một lần** L1–L3 với save mới (xoá intro `t2l1/t2l2/t2dbl/rotate/tipL*`, `level` ≥ 3 để không bị dẫn tuyến) ở 1080×1920 và 1320×2868. Bench sẵn: `unity/tools/bench/u292.cs` (body execute_code trong Play, Home đang mở; ghi `/tmp/cbm/u292.txt`, trả save cuối).
- L1: vòng 2 không chứa TNT1 (≥ 60 pt), chữ không đè TNT1, chạm đúp TNT1 không nổ, thắng.
- L2: lần đầu không có thẻ mẹo; sau khi thua thì có.
- L3: không còn "Swipe to Turn" khi "Double-tap the TNT!" hiện; ô kem viền vàng đọc rõ, không bị cắt mép.
- Không cần chạy lại L4–L5 (không đụng).
