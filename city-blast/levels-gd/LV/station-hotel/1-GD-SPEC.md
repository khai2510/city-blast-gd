# Màn 16 · Station Hotel · phiếu (RULES.md v1, D-blast-LVPROC3 lane B)

Chặng: gạch. Bậc: **Thường (N)** + thẻ mở khoá **xoay camera** (Lịch v2: slot 16). Slot: 16 (dữ liệu gốc và tên cũ "Doorstop Corner").
Hình chốt: tờ chặng `CH12-20` màn 16 phương án **A** (Khai đồng ý 08/12) + ART-BRIEF Level Art (`art/layout-16.png`) → `station-hotel-fig.png`. Ba thay đổi chống chép theo brief: tháp giữa hai khối khách sạn, một mái vòm, chóp 4 mặt thấp không chóp nhọn.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | **L1 · Ngắm hướng đổ, nhìn ra sau:** xoay camera, phá hai chân mặt sau của tháp đồng hồ, tháp đổ về sau đè nhà kho hàng. |
| Cảm giác | Nhà ga gạch đỏ sọc đá vàng: hàng khách sạn có tháp đồng hồ ở giữa, sân ga mái vòm kính phía sau bên phải. |
| Ấn tượng | Tháp đồng hồ 46 m ngả về sau, đập xuống nhà kho hàng giấu phía sau. |
| Lần thử đầu thất bại vì | Chỉ nổ mặt trước nhìn thấy được: tháp đổ về trước ra bãi trống, nhà kho phía sau còn nguyên. |
| Bom | 22 TNT (RULES §3 > 20). |
| Dải thắng lần đầu | 80–90 % (Thường, D ≈ 15). |
| Mới trong màn này | xoay camera (thẻ có sẵn ở slot 16). |

## 2. Kiến trúc (RULES §4)
| Mục | Nội dung |
|---|---|
| Phong cách + thời kỳ | Nhà ga Victoria gạch đỏ sọc đá vàng (polychrome), cảm hứng chung, không chép, không chữ. |
| 3 chi tiết đặc trưng | 1. dải đá vàng ngang mỗi tầng + tầng trệt đá có hàng cửa vòm · 2. tháp đồng hồ: cổng vòm xuyên chân, ban công đá ở tầng đồng hồ, chóp 4 mặt thấp + lan can · 3. sân ga mái vòm kính sườn xám trên tường cuốn gạch. |
| Toà | A tháp 12 tầng 45,8 m · B/C khách sạn 6 tầng 23 m (11 × 9 m, 3 chân mỗi mặt) · D sân ga 3 tầng cao 17 m (12 × 16 m) · E kho hàng 4 tầng 15,8 m (sau tháp) · F nhà tín hiệu 5 tầng 19,4 m. |
| Khác màn kề | 15: chữ U, gạch đỏ trơn, đầu hồi bậc thang, L7. 16: chữ L, polychrome, mái vòm kính, L1 nhìn ra sau. |

## 3. Bố cục (không yaw riêng)
| Toà | Bộ dựng (`wsbStation`) | x | z |
|---|---|---|---|
| A tháp đồng hồ | tower, 7 × 7 m, ns 12 | −6 | 4 |
| B / C khách sạn | hotel 11 × 9 m, 3 chân/mặt, ns 6 | −16,5 / 4,5 | 4 |
| D sân ga | shed 12 × 16 m, ns 3, mái vòm kính | 19 | −4 |
| E kho hàng | hotel 10 × 9 m, ns 4 (sau tháp: phải xoay camera mới thấy chân) | −6 | −13 |
| F nhà tín hiệu | lodge 6 × 6 m, ns 5 | −18,5 | −12 |
Bãi r 27 (tâm 2, −3). 354 khối.

## 4. Vòng chỉnh (LVPROC3: tối đa 4)
| Vòng | Đổi gì | Cổng 3 (khối / game) | Cổng 4 (khối / game) | Bot thường | TNT dùng |
|---|---|---|---|---|---|
| 1 | dựng theo brief + 3 chân/mặt cho khách sạn, kho hàng | **49 / 45** ✓ | **86 / 71** ✗ (1 điểm) | **10/10** | **74 %** |
| 2 | sân ga 4 tầng | 56 / 49 ✗ | 90 / 75 ✗ | 9/10 | 71 % |
| 3 | + nhà tín hiệu G sau khách sạn C | 44 ✓ | 79 ✓ | 6/10 ✗ (G khuất, không ai phá) | 72 % |
| 4 | G ra góc trước phải | 57 / 49 ✗ | 81 ✓ | 9/10 | 84 % ✗ |
Chốt **vòng 1** (chỉ trượt cổng 4 một điểm), dời nhà tín hiệu F vào bãi (x −20 → −18,5; không đổi độ khó).

## 5. Bảng cổng (RULES §9) — chốt (vòng 1 + F vào bãi), `lv.js check` · PARK (cổng 3, 4)
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình | có | spec + `station-hotel-fig.png` | ĐẠT |
| A | kiến trúc | exit 0 | A 45,8 m ≥ 45; B/C 23, F 19,4, D 17, E 15,8 ≥ 15; 354 khối; bãi r 27; yaw 0; bố cục khác 15, 17; bài học khác 17 | ĐẠT |
| 1 | đứng yên | 0 % | 0 % | ĐẠT |
| 3 | 3 quả tốt nhất | < 50 % | 50 % khối (44 % game) | **TRƯỢT** (bằng ngưỡng) |
| 4 | nửa số bom | < 85 % | 92 % khối (69 % game) | **TRƯỢT** |
| 6 | bot thường | 80–90 % (+10) | 10/10 | ĐẠT |
| 7 | TNT dùng | 70–80 % | 71 % | ĐẠT |
| 11 | phê | sập lớn, dây chuyền | sập lớn 58–67 %; A → C 100 % | ĐẠT |
| 8 | tester AI ≥ 3 | 75–100 %, phê ≥ 4 | 5/5 thắng (89, 87, 97, 89, 93 %); phê 3,4 | TRƯỢT (phê) |
Ghi chú: cổng 3/4 dao động 5–10 điểm theo vị trí một toà nhỏ (F x −20 → −18,5: cổng 4 86 → 92 %), nên coi các số này có sai số ±5.

## 6. Xem lại (Lead 10/12: spread ≥ 70 %, tester lần đầu ≥ 2/3, phê ≥ 3,7; chỉ xung quanh, ≤ 2 vòng; sau ?wip=1)
Bot spread (mọi TNT một đợt, đều mọi toà, tầng thấp) trên bản gộp: **67 %** — kho hàng E (5/45) và nhà tín hiệu F (0/46) khuất sau khách sạn, không bao giờ bị chạm.
| Vòng | Đổi gì | Spread | Bot thường | TNT dùng | Cổng 3 | Cổng 4 | Bãi |
|---|---|---|---|---|---|---|---|
| gộp | — | 67 % | 10/10 | 71 % | 50 / 44 | 92 / 69 | r 27 |
| V1 | nhà tín hiệu F ra góc trước phải (26, 10) | **81 %** | 9/10 | 61 % ✗ | 62 / 56 | 91 / 73 | F ra ngoài |
| V2 | F thành văn phòng ga 8 × 8 m, 3 chân mỗi mặt, ns 4, ở (24, 10); bãi r 31 | **72 %** ✓ | **10/10** | **70 %** | 53 / 48 | 90 / 77 | ok (r 31) |
Kho hàng E vẫn khuất sau tháp (đó là bài học xoay camera). V2 tester AI: 2/3 (91, 79, 96 %), phê 3,7 → đạt cả 3 mục tiêu của Lead; **V2 đưa lên** (chỉ slot 16).
