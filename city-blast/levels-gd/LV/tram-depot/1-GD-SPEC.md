# Màn 25 · Tram Depot · phiếu (RULES.md v1, lane C, D-blast-LVPROC3)

Chặng: bê tông (21–30). Bậc: **Dạy (thẻ thùng đỏ)**, dải Thường. Slot: 25.
Kiến trúc: Level Art phương án C (`docs/lvart/ch21-30/PICK-25.md`, ws-lvart e7c9c81), tờ chặng CH21-30 đã duyệt (Lead, LVPROC3).

## 0. Trước (đo 09/12, ws-lv-c)
Bot thường 10/10 lần đầu, TNT dùng 76 %, TNT 11 (§3 cần > 20), toà cao nhất ~20 m (chặng bê tông cần ≥ 60 m).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | Thùng đỏ tự nổ: một quả cạnh thùng là có thêm cú nổ miễn phí (mã: thùng) |
| Cảm giác | xưởng tàu điện: tháp văn phòng bê tông bắc qua lối tàu, hai kho gạch mái răng cưa hai bên |
| Ấn tượng | 1 quả cạnh hàng thùng dưới cổng → 4 thùng nổ dây chuyền → tháp 63 m đổ thẳng về phía trước dọc lối tàu |
| Lần thử đầu thất bại vì | (màn dạy: hiếm thua) rải bom lên tháp thay vì dùng thùng → thiếu bom cho hai kho |
| Bom | 21 TNT. Lời giải lưu 15 (1 cạnh thùng + 7 chân trước mỗi kho) → 97 % |
| Dải | thắng lần đầu 80–90 %, TNT dùng 70–80 % |
| Mới | thùng đỏ (mở ở 25 theo lịch, thẻ có sẵn) |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Phong cách | kho tàu điện 1920s: tháp văn phòng depot bê tông + kho gạch mái răng cưa |
| Dáng từ xa | dãy mái răng cưa ngang + một tháp đứng giữa, có cổng ở chân |
| 3 chi tiết | cổng tàu 9 m với vòm dưới dầm chuyển + đường ray; khung góc sẫm, gờ sáng mỗi tầng, cửa sổ băng; mái răng cưa kính hướng bắc + cửa vòm lớn tầng trệt kho |
| Toà chính | T tháp-cổng: 2 chân bê tông 1,6 m (x ∓4,7), cổng 9 m + 15 tầng × 3,6 m → **63,6 m** (bộ dựng mới `wsGateTower`, lane C) |
| Toà phụ | W, E kho gạch 4 tầng **18,8 m**, 25 × 16 m, 7 × 2 chân (bộ dựng mới `wsSawShed`) |
| Thùng | 4 thùng một hàng ngang trước cổng (x −3,3 … 3,3, z 4,7), chạm hai chân trước |
| Khác màn kề | 24 Library (cổ điển đối xứng, lane B) · 26 Rail Terminus (vòm parabol + tháp đồng hồ): khác dáng, khác bài |
| Đổi so với phương án | thùng từ "2 thùng giữa 2 chân" thành hàng 4 thùng trước cổng: bản đầu tháp đổ ngang đè cả 2 kho (2 TNT = 96 %); đổ về trước thì kho phải tự phá |

## 4. Bố cục và tọa độ (không yaw riêng)
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|
| T | wsGateTower hx 5,5 hz 4,5 gh 9 ns 15 | 0 | 1 | 63,6 m | bê tông |
| W | wsSawShed hx 12,5 hz 8 ns 4 nx 7 | −18,6 | 1 | 18,8 m | gạch |
| E | wsSawShed (như W) | 18,6 | 1 | 18,8 m | gạch |
Bãi r 33. Đế: T stiff-tip (2 chân kề), còn lại weak.

## 5. Bảng cổng (RULES §9) — r3, PARKED 09/12 (lv.js check, bot 10 casual + 3 expert, gate.js 30/30)
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình chốt | có | phiếu + phương án C của Level Art (opt-25.png); lv.js không thấy `tram-depot-fig.png` | trượt (tên file) |
| A | lv.js check | exit 0 | exit 1 (5 mục) | trượt |
| A | toà chính ≥ 60 m · toà phụ ≥ 15 m | | T 63,6 m · W/E 18,8 m | đạt |
| 1 | đứng yên | 0 % | 0 % | đạt |
| 2 | 1 TNT | — | 1 TNT cạnh hàng thùng → tháp đổ (đúng bài học) | đạt |
| 3 | 3 quả tốt nhất (theo khối lượng) | < 50 % | 100 % (game 96 %): chân sau tháp + chân kho → tháp đổ ngang đè kho | **trượt** |
| 4 | nửa số bom (10) | < 85 % | 100 % (game 94 %) | **trượt** |
| 6 | bot thường lần đầu | 80–90 % (+10 cho Dạy) | 10/10 | đạt (lv.js) |
| 7 | TNT dùng khi thắng | 70–80 % | TB 60 % (48–67) | **trượt** |
| 9 | khối | ≤ 450 | 407 | đạt |
| 11 | sập lớn · dây chuyền | ≥ 50 % · có | 93–97 % · T → W 100 % | đạt |
| 8, 10 | tester AI · điểm kiến trúc | | chưa chạy / chưa chấm | — |

Vòng: r1 thùng giữa 2 chân (2 TNT = 96 %, tháp đổ ngang đè 2 kho) → r2 hàng 4 thùng trước cổng, tháp đổ về trước; kho 25 m × 7 chân → r3 kho 8 chân.
Vì sao dừng: tháp 63 m đứng giữa 2 kho thì đổ ngang hướng nào cũng đè kho (cổng 3/4). Làm chân tháp cứng hơn (pierTnt 2–4) thì thùng không còn đánh đổ được tháp (mất bài học). Bot thường thắng trong 1 đợt (~0,6 × 21 = 13 quả) nên TNT dùng ≈ 60 %: muốn 70–80 % thì màn phải cần > 15 quả thật (thêm toà/chân). Đề xuất cho Level Art: kho đặt TRƯỚC/SAU tháp theo trục lối tàu, hoặc tháp lệch một đầu (phương án A) để đổ ngang không đè gì.

### Vòng 4 (Lead 09/12: kho dọc theo lối tàu) — không đạt, giữ bản r3
Kho dời ra sau-trái / sau-phải (x ±19, z −14, ngoài dải đổ ngang z −3,5…5,5 và dải đổ ngược |x| < 5,5), đế kho stiff.
gate.js: 3 quả tốt nhất vẫn 94 % (theo khối lượng 100 %); nửa bom 96 %. Bot thường thắng với 10–11 / 21 (≈ 50 %, tệ hơn r3 60 %): tháp 63 m đổ ngược / chéo, mảnh vỡ vẫn tới kho. **Park hẳn ở r3** (bản đã gộp next).

### Vòng 4 lần 2 (Lead 10/12: dãy xưởng thẳng hàng đường tàu) — không đạt, giữ bản r3 (WIP ?wip=1 only)
4 kho 14 × 16 m, 23 m, hai hàng dọc lối tàu (x ±14, z −15 / +17), đế stiff pierTnt 2 (2 chân × 2 TNT). 405 khối.
- Tháp riêng 1 TNT: 44 % (r3: 52,5 %), không chạm kho (probe).
- lv.js check (check-r4.txt): cổng 3 **34 %** theo khối lượng (r3 100 %), cổng 4 **69 %** (r3 100 %): lần đầu đạt. Cổng 7 TNT dùng 85 % (dải 70–80; r3 60 %). Cổng 6 10/10, sập lớn 63 %, bố cục khác 24/26.
- Thử phụ: kho "weak" → cổng 3 80 %; 2 kho sau "stiff" thường → cổng 4 85 %. Bỏ.
- Tester AI 1 (camera chơi, xéo trước-phải): **thắng 94 % với 6/21 TNT**, phê 3. Tháp đổ về trước vào lối 14 m giữa 2 kho trước, đè cả hai (đợt 1 = 72 %); kho trước-phải che hàng thùng và chân tháp. Tester 2/3 không chạy (đã trượt rõ).
- Kết luận: tháp 63 m đổ về trước thì kho trước phải cách lối ≥ 12 m (bãi > 33) hoặc bỏ kho trước. Hết vòng.
Trạng thái (gửi Lead ghi LEVEL-STATUS): giữ r3; cổng trượt r3: 3, 4, 7, A.
