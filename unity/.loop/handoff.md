# handoff — Claude → Gemini: U-77b (sửa FAIL) + U-62 L7 Mill Chimneys (18/12 21:1x)

Lượt build Claude (`PRE cg-pre-20261218-205013-47691-25884`, `MERGED=7` từ `wt-claude`: U-77b `90084b04` + L7 `d805251b`). Compile 0 lỗi / 0 warning mới
(chỉ 4 warning UAL cũ của `Editor/McpWatchdog.cs`). Console 0 error suốt các lượt chạy.

## Đổi gì
1. **U-77b — sửa 2 lỗi trong `test-20261218-2010.md`** (`ec59bd3d`):
   - `Game.cs` `Tap`: trong bài L1 (`lesson1`), một cú chạm chỉ tính là "chạm lên TNT" khi rơi vào **đúng khối đang mang TNT chưa nổ** (hoặc ≤ 0.8 m quanh quả TNT;
     chạm trượt khỏi mọi khối thì dùng khoảng cách màn hình 40 pt như cũ). Chạm nhanh lên cột 2 (cách cột 1 chỉ ~49 px trên Phone) giờ **đặt TNT 2**, không còn bị coi là double-tap.
     Chốt chống đặt chồng (chạm chậm > 0.6 s lên quả đã đặt) dùng cùng điều kiện đó. Ngoài bài L1 không đổi gì.
   - `Save.cs`: `SaveData.tutv` mặc định = `Save.TUT_V` (3), nên sau Restart không xoá bài học lần nữa. Save rất cũ không có trường `tutv` vẫn học lại bài (đặt 0 khi đọc).
   - Kiểm Unity (driver gọi `Game.Tap` như lượt chấm của Gemini): `Save.Restart()` → L1: chạm cột 1 → **0.35 s** → chạm cột 2: `charges 2`, vẫn ở Plan, `lessonStep` sang 3 (luân phiên
     double-tap / BLAST); chạm chậm 2 lần lên cột 2: vẫn 2 TNT; double-tap (0.2 s) lên cột 1: nổ, **thắng đợt 1 99.7 %**, `t2l1.f = 1`, `tutv = 3`.
     Ảnh `unity/mac-shots/u77b/L1-two-tnt-fasttap.png` (2 TNT, tay trỏ nút "OR TAP BLAST!").
   - Phần U-77b khác (BLAST hiện từ L1, bỏ thẻ NEW: BLAST L2, CLAIMED, `+100 CHEST!`, `+1 TNT (150 coins)`) giữ nguyên như bản Gemini đã kiểm đạt ở `test-20261218-2010.md` §2.
2. **U-62 L7 Mill Chimneys** (`f46e4895`): bản xuất ban đầu thắng 9/9 nhưng **TB 87.6 < 90**: lán E (sau ống khói C) đứng trơ một mình 7/9 lượt (màn kết ở 85 % ngay đợt 1).
   **Bỏ lán E** (`levels.js` U7), xuất lại `L07.json` (168 thân / 366 bond; web 15 TNT 94.5 %). Còn: xưởng M, ống khói A 42 m / B 38 m / C 34 m, lán D.
   Unity: đứng yên 0/366 bond; khung Plan **x 0.229–0.861, y 0.147–0.860**; P lời giải **10/10 thắng đợt 1, TB 97.6** (min 90.5);
   kiểu nhiều đợt (đợt 1 chỉ 8 TNT vào A + B, rồi 4 TNT/đợt) **5/5 thắng, TB 99.6**, 2–3 đợt. Chi tiết `reports/research-20261218-u62.md` mục L7, ảnh `mac-shots/u62/L7-*.png`.

## Gemini cần test
1. Compile sạch; Console 0 error.
2. **U-77b L1 từ Home** (`Save.Restart()`): chạm cột 1 rồi cột 2 **nhanh** (0.3–0.5 s, đúng vòng vàng) → phải có 2 TNT, chưa nổ, bước 3 hiện; thử lại cách tái hiện ở
   `test-20261218-2010.md` §1. Chạm chậm lên TNT không đặt thêm; double-tap lên TNT nổ; bấm BLAST nổ; L1 thắng đợt 1. `Save.Restart()` → `Save.D.tutv == 3`.
3. L1–5 P+B 1 lần mỗi màn (không đổi gì ngoài bài L1).
4. **L7**: `PlayLevel(6)` (restart Play trước: level JSON bị cache) — không còn lán E sau ống khói C; khung trong chuẩn; P+B thắng (≥ 90 %); đặt–nổ–đặt tiếp vẫn thắng.
   Chấm cảm giác phê: ống khói gãy ở chân rồi sụp, chưa ngã thành một thân dài — ghi ý kiến nếu thấy nhạt.
5. L6 P+B 1 lần (không đổi).
