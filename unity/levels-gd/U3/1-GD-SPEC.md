# Màn 3 · Clock House · phiếu (U-40, làm lại L3 cho bản Unity)

Chặng: gỗ. Bậc: Dễ, T (dạy). Slot: 3. Thay `L03.json` "Market Hall".
Phiếu: Claude (lead) viết 17/12 → **Lead duyệt, gửi Khai** → Figma (U-41) → dựng (U-42).

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | **Blast the clock tower's legs, not its walls.** (giữ nguyên câu báo thua của L3) |
| Cảm giác | "Tháp đồng hồ trắng đứng trên bốn chân ngay trước cửa. Vách gỗ chỉ là vỏ; chân mới là thứ giữ tháp." |
| Ấn tượng / khoảnh khắc "phê" | tháp đồng hồ ngả ra sau, chóp đỏ và tầng đồng hồ đập xuyên giữa mái hội trường, hội trường gãy đôi, hai nửa gập vào chỗ gãy |
| Lần thử đầu thất bại vì | đặt TNT lên vách trắng của hội trường / thân tháp: ván bung, mái hở, tháp vẫn đứng (L3 cũ: 75 % lần thua là TNT lên vách) |
| Bom | **10 TNT**. Thắng mẫu: 8 TNT |
| Dải thắng lần đầu | T: 80–90 % (cổng 3/4/7 không áp) |
| Mới trong màn này | không |

## 2. Kiến trúc
| Mục | Nội dung |
|---|---|
| Cảm hứng (không sao chép) | hội trường gỗ ốp ván trắng kiểu phương Tây cuối thế kỷ 19 ở xứ lạnh, mái đỏ dốc, tháp đồng hồ nhỏ nhô trên cửa chính (kiểu tháp đồng hồ gỗ nổi tiếng ở một thành phố phương Bắc Nhật Bản). Tháp ở đây được nâng lên 30 m và đứng trên 4 chân lộ ra thành cổng vào |
| Phong cách + thời kỳ | Victorian / American stick style bằng gỗ, 1870–1890; ván ngang trắng, viền cửa xanh xám, mái tôn đỏ |
| Dáng nhìn từ xa | một dải nhà dài trắng, mái đỏ, chính giữa vươn lên một tháp vuông trắng có 4 mặt đồng hồ và mái chóp đỏ |
| 3 chi tiết đặc trưng | 1. cổng 4 chân sẫm dưới tháp (chân + chống chéo, đi xuyên qua được) · 2. tầng đồng hồ 4 mặt tròn trắng viền đen · 3. hàng cửa sổ đứng cao + ban công gỗ tầng 2 dọc mặt tiền |
| Tầng / chiều cao toà chính | tháp: chân 6 m + 3 tầng thân (3 × 5 m) + tầng đồng hồ 4 m + chóp 5 m = **30 m**. Hội trường 2 tầng + mái = 15 m |
| Toà phụ | 2 **nhà cánh gỗ** đối xứng ở hai đầu, quay vuông góc ra trước (bố cục chữ U), 13 m |
| Vật liệu | chỉ gỗ. Màu: ván trắng ngà, mái đỏ son, chân tháp + khung cửa xanh xám đậm |
| Ảnh tham khảo | (1) hội trường gỗ trắng mái đỏ có tháp đồng hồ nhỏ; (2) cổng tháp có 4 chân gỗ; (3) nhà cánh gỗ trắng có hiên. Link ở repo riêng |
| Khác màn kề | L2: tháp kim sẫm Đông Âu đứng riêng, trục chữ T. L4: hải đăng khung gỗ lục giác trên đê, 2 nhà gạch. U3 là mặt tiền dài đối xứng chữ U, tháp gắn giữa |

## 3. Phương án vẽ (chọn 1)
| Phương án | Bài học | Kiến trúc | Đồ sộ | Cảm giác | Khác màn kề | Tổng |
|---|---|---|---|---|---|---|
| **a. Hội trường ván trắng + tháp đồng hồ trên cổng 4 chân** | 5 (chân sẫm tách khỏi vách trắng) | 5 | 4 | 5 | 5 | **24** ✔ |
| b. Chợ có tháp đồng hồ ở giữa quảng trường (như L3 cũ) | 4 (chân bị sạp che, L3 cũ) | 4 | 4 | 4 | 3 | 19 |
| c. Ga xe lửa gỗ có tháp đồng hồ ở đầu hồi | 4 | 4 | 3 | 4 | 4 | 19 |

## 4. Bố cục và tọa độ
Đối xứng qua trục z. Hội trường A chạy dọc trục x ở phía sau, tháp T gắn giữa mặt tiền, chân tháp chìa ra trước 6 m (cổng),
hai cánh B/C ở hai đầu quay ra trước. **Không có gì đứng trước chân tháp** (L3 cũ: sạp che chân, tester đặt nhầm lên vách).
Ở góc xoay 45°, cánh gần camera đứng lệch sang bên, không che chân tháp (khoảng 7 m từ chân tháp tới mép trong cánh).

| Toà | Bộ dựng (đề xuất) | x | z | Kích thước | Cao | Vật liệu |
|---|---|---|---|---|---|---|
| A Hội trường | `g7uClockHall` (mới) | 0 | −7.5 | 18 × 9 m | 15 m | gỗ |
| T Tháp đồng hồ (thuộc A, `bg` riêng) | trong `g7uClockHall` | 0 | −0.25 | chân 5.5 × 5.5 m (z −3 … 2.5) | 30 m | gỗ |
| B Cánh trái | `g7uWing` (mới) | −12.5 | 4 | 5 × 9 m (dọc z) | 13 m | gỗ |
| C Cánh phải | `g7uWing` | 12.5 | 4 | 5 × 9 m | 13 m | gỗ |
Pad tâm (0, 0), r 25; góc xa nhất ≈ 17.2 m (cánh). Khe: hội trường (x ±9, z −12 … −3) – cánh (x 10 … 15, z −0.5 … 8.5) ≥ 2.5 m theo z, 1 m theo x (chéo, không chạm). Tháp cao 30 m đổ ra sau từ z −3 phủ hết bề sâu hội trường (9 m). Tháp được tính là một toà để chấm (id riêng, như "A" có bid riêng) nếu builder cho phép;
không thì gộp vào A. Thân: A ≈ 120, T ≈ 90, B/C ≈ 45 → ≈ 300.

## 5. Kết cấu theo bài học
- T: 4 chân cách 5.5 m (> 5 m, mỗi TNT 1 chân). Hai chân sau nằm ngay mép vách hội trường nhưng **là cột sẫm riêng**, không phải vách.
  Luật nghiêng: 2 chân cạnh nhau một mặt → tháp đổ về mặt đó. Thân tháp + tầng đồng hồ + chóp là khối rời trên cổng.
- Vách trắng của A và thân tháp (`wwall`/`mdW`) **không chịu lực**: TNT lên vách bung ván và kính, không làm tháp hay hội trường sập.
  Đây là chỗ đặt "độ khó" của bài học; chỗ khác để dễ.
- A: khung cột gỗ trong vách (cột lộ ở chân tường, sẫm như chân tháp, cách 5.5 m): 2 TNT ở 2 cột cạnh nhau một đầu → hội trường gãy và đổ về đầu đó.
- B, C: 2 TNT mỗi cánh (2 cột góc cùng mặt).

## 6. Khoảnh khắc nhận ra
1. TNT lên vách trắng (chỗ to, dễ chạm nhất): ván bay, lộ khung, không đổ → "vách chỉ là vỏ".
2. TNT ở chân sẫm dưới tháp: tháp ngả → "chân tháp mới giữ tháp" (đúng câu báo thua).
3. Bẻ 2 chân sau: tháp ngả vào giữa hội trường, hội trường gãy đôi → "tháp đổ có ích". Bẻ 2 chân bên: tháp nằm dọc sân và quật vào một cánh (cũng có ích, ít hơn).

## 7. Chuỗi wow (thắng mẫu, 1 lần BLAST, 8 TNT)
1. 2 TNT ở 2 chân sau của T (sát vách trắng, nhưng là cột sẫm); 2 TNT ở 2 cột chân trước đầu phải của A (dự phòng); 2 TNT mỗi cánh B, C.
2. B, C sụp ra ngoài; tháp ngả ra sau, chóp đỏ và tầng đồng hồ đập xuyên giữa mái hội trường.
3. Hội trường gãy đôi ở giữa, hai nửa gập vào chỗ gãy; nửa phải đổ hẳn nhờ 2 cột đã gãy.
8/10 TNT = 80 %. Nếu cú đè đủ mạnh thì A không cần TNT: 6/10.

## 8. Tester (bài riêng)
| Bài | Ngưỡng |
|---|---|
| đứng yên 8 s | 0 gãy, 0 % |
| thắng mẫu (8 TNT, 1 BLAST) | ≥ 85 % |
| sai bài học: 10 TNT lên vách (A + thân tháp + vách cánh) | < 50 %, tháp còn đứng |
| đúng: 2 chân tháp cùng mặt | tháp đổ (T sập ≥ 80 %); 2 chân sau → A mất ≥ 40 % |
| người chơi thường lần đầu, không xoay camera | T: 80–90 %; chân tháp chạm được từ góc mở màn |
| Unity (vật lý U-31) | thân tháp gãy thành 2–4 khúc lớn, không thành tấm |

## 9. Bảng cổng (RULES §9) — điền khi dựng
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình chốt | có, đã duyệt | | |
| A | lv.js check | exit 0 | | |
| 1 | đứng yên | 0 gãy, 0 % | | |
| 2 | 1 TNT | không đổ toà cần nhiều quả | | |
| 3 / 4 / 7 | | n/a (T) | | |
| 5 | sai bài học | < 80 % (đặt < 50 %) | | |
| 6 | bot thường lần đầu (≥ 10) | 80–90 % | | |
| 8 | tester AI (≥ 3) | dải bậc, phê ≥ 4/5 | | |
| 9 | perf | ≤ 450 khối | | |
| 10 | điểm kiến trúc | mỗi mục ≥ 4 | | |
| 11 | phê | sập lớn ≥ 50 %, dây chuyền T → A | | |

## 10. Điểm mở
- L3 cũ (LVPROC3 10/12) bế tắc vì người chơi không thấy chân tháp trước lần nổ đầu. U3 giải bằng kiến trúc: chân sẫm lộ, không gì đứng trước, vách trắng tương phản.
  Không thêm gợi ý (RULES §7).
- Mặt đồng hồ: không số, không chữ, không logo.
