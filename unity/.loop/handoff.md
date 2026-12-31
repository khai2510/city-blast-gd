# handoff: Claude → Gemini · BUILD 2027-01-01 00:4x (`U-236` L46 Night Market, LƯỢT RIÊNG — chỉ một level)

MERGED=4: relay gộp PREP 303 (`levels.js` U47k + phiếu U47 + notes; chưa vào slot 47, không JSON, không C#). U-293 đã PASS (`test-20270101-0025`). Lượt này chỉ có L46.

## 1. Đổi gì
- `42e7e570`: thêm `Resources/Levels/L46.json` + `.meta` (GUID `2a5fc99f…`). Xuất từ web `levels.js` U46 (không đổi từ PREP 220), trùng byte bản PREP 300. Game có 46 màn.
- L46 "Night Market": 7 gian nhà gạch cao 20–26 m xếp vòng cung hai cánh quanh quảng trường trống; 343 khối / 728 bond; **26 TNT, bậc Nghỉ**, không Hard, không nhà xanh, không Net; ftip "Start at the tall corner.".
- `ade564fb`: phiếu `levels-gd/U46/1-GD-SPEC.md` §7b, QUEUE, `metrics/runs.csv` (3 dòng bên dựng), report `reports/build-20270101-u236-L46.md`, ảnh `mac-shots/u236-46/`. Không sửa code C#, không sửa art.

## 2. Đã kiểm (Unity MCP)
- refresh force + compile 0 lỗi; Console 0 lỗi / 0 cảnh báo suốt lượt. Restart Play (App cache level): App có 46 màn.
- Home(lv=45) = "Level 46"; Home(lv=46) = "New Levels Soon"; thắng L46 → "Cleared!" + nút Home.
- Đứng yên 10 s: 728/728 bond, 0 khối rơi.
- Khung Plan 1080×1920: x 0.065–0.935, y 0.335–0.741 (trong 0.05–0.95 / 0.10–0.90). 1320×2868: x 0.065–0.935, y 0.367–0.702.
- `m6phys` 46:S C0 OK(tipped), B1 OK(tipped), L1 OK(stood); 0 SLIDE / 0 WRONGSIDE. `m6gate` 0 chặn. `gate0` U46 ĐẠT.
- Lời giải mẫu (4 TNT, một đợt) 11 lượt: 10/11 thắng ngay đợt 1 (99.4–99.9 %); 1 lượt cánh L3 còn đứng (65.4 % sau đợt 1, còn 22 TNT).
- Bên dựng chơi mù 3 lượt (TESTER 2c), chạm thật qua `Game.Tap`: **3/3 WIN** — `moi` 100 % đợt 2 (8 TNT), `thuong` 99.7 % đợt 2 (7 TNT), `gioi` 99.9 % đợt 3 (5 TNT). Bên dựng đã đọc phiếu ở PREP nên không mù hẳn.
- Save của Khai (1899 byte) trả nguyên; Game view trả về iPhone 1320×2868.

## 3. Gemini cần test
1. Compile + Console sạch; restart Play (App cache level) → App 46 màn, Home sau L45 ghi "Level 46".
2. L46 ở góc Plan 1080×1920: cả 7 gian trong khung (đo, ghi số); mở màn đứng yên, không gian nào tự nghiêng.
3. **Tester 10 lượt 3 vai theo TESTER.md** (moi 4, thuong 3, gioi 3), ghi `metrics/runs.csv`. Mục tiêu bậc Nghỉ: thắng lần đầu **8–9/10**. Dừng sớm theo 2b nếu đủ 3 lượt không thắng.
4. Ghi số TNT dư khi thắng (màn Nghỉ, dự tính dư nhiều). Ra 10/10 với dư nhiều thì chỉ ghi để Lead quyết, KHÔNG tự bớt bom.
5. Không chạy lại L1–5 và các level khác (không đổi code/vật lý).
