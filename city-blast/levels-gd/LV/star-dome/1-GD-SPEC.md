# Màn 31 · Star Dome · phiếu (lane C, LVPROC3) — WIP, tắt mặc định (?wip=1)
Bậc Thường (thẻ Sky Strike). Bài học: "Open the shell first. The core still counts." Kiến trúc: Level Art PICK-31 A + 31c.
| Toà | Bộ dựng | x | z | Cao |
|---|---|---|---|---|
| T lõi tháp quan sát | wsGateTower 6 × 6 m, chân 1,2 m, 15 tầng × 3,7 | 0 | 0 | 60,5 m |
| F, K hai nửa vòm (trước/sau) | mass 4 bậc giật cấp, rộng 42 m | 0 | ±7,2 | 17,8 m |
| B, C nhà phụ | wsBlock concrete nx 3 | ±25,75 | 9 | 15,6 m |
| P, Q phòng trưng bày (31c) | wsBlock brick nx 3 | ±19,5 | 16,5 | 15,6 m |
Chân lõi chỉ chạm được khi nửa vòm trước đã đổ (bài học).
| Vòng | Đổi | Kết quả |
|---|---|---|
| r1 | TNT 21, lõi 5,2 m | dùng 84 %, đứng yên 2,4 % (lõi lún), 3 quả 38 %, nửa 100 % |
| r2 | lõi 6 m chân 1,2 m, nửa vòm z ±7,2, TNT 22 | đứng yên 0 %, dùng 88 % (bot cần gần hết bom) |
| r3 | TNT 26 | **dùng 79 % (đạt)**, 3 quả 34 % (đạt), bot thường 10/10, đứng yên 0 %; nửa bom 100 % theo khối lượng (game 93 %) trượt; 659 khối (cảnh báo) |
Theo Lead 09/12: để sau ?wip=1 như 34c (cổng 4; mẫu "tháp 60 m cạnh khối 16 m" chờ Khai).

Perf (physprof PERF-1124, máy cloud này, 09/12, cùng lượt so sánh): 31 = 659 khối, đỉnh 16,4 ms/bước, TB 9,0 · 29 (đang chạy) 459 khối, 8,7 / 3,9 · 32 485 khối, 8,9 / 3,5 · 36 268 khối, 5,3 / 2,3. 31 tốn gấp ~2 lần 29 → trước khi bật cần giảm khối (vòm 2 × 153: bớt 1 bậc hoặc bay 4,2) hoặc đo trên iPhone 11 (RULES §4 ≤ 8 ms/bước).

r4 (cắt vòm: 3 bậc, nhịp 5,25 m, nửa vòm z ±8,4): 497 khối (r3 659), physprof đỉnh 10,75 ms/bước (r3 16,4; cùng lượt 29 = 9,1), TB 5,4; dùng 87 % ở TNT 26.
r5 TNT 29: dùng 82 % (dải 70–80, lố 2), 3 quả 43 %, đứng yên 0 %, nửa bom 97 % game. Dừng theo Lead (chờ Khai), để sau ?wip=1.

Lưu ý (Lead 10/12): play.js cũ coi mọi thẻ dạy là đã xem → tester AI ở trên KHÔNG thấy thẻ mở khoá và booster bị khoá. Số tester AI của màn này chưa tính thẻ dạy; đo lại khi màn tới lượt (play.js đã sửa trên next). (31 = thẻ Sky Strike; số tester là r3 TNT 26, không phải r5.)
