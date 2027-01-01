# Màn 95 · Festival Blocks · phiếu (U-301)

Bậc: **Thường (N)**. Bài: không dạy gì mới. Web: **đạt dải Thường** (02/01): 16/18 = 89 %, sát mép trên, nhưng **CHƯA ĐẠT luật lối thắng rẻ**: còn một lối 8 quả (31 %) thắng ngay đợt 1, xem mục 5. Chưa chạy Unity.

**Vị trí trong game: 91** (tệp vẫn là L95), màn đầu tiên sau Siêu khó 90. Nhịp khó 01/01 trưa bỏ bậc Nghỉ. Bản cũ thắng 18/18 và chỉ cần 4 quả, nên siết bằng kết cấu thấy được, không bớt bom: chân gạch 0.9 m (một quả) đổi thành **trụ đá dày 1.3 m, ba quả một trụ**, và hai dãy tách nhau một ngõ 3 m.

## 1. Người chơi thấy gì
- **Cảm giác:** quảng trường ngày hội. Tám toà gạch sơn màu, mặt kính sáng đèn, trên mái có lều và giàn cây, chân là hàng trụ đá.
- **Ấn tượng:** hai dãy nhà cùng ngả vào quảng trường từ hai phía.
- **Thử đầu tiên:** rải mỗi trụ một quả. Trụ đá chỉ nứt, đợt sau mới gãy.
- **Vì sao thua:** một dãy đã nằm mà hết bom cho dãy kia.
- **Điều tự khám phá:** dãy nào mất hai trụ cạnh nhau là đổ cả dãy; dồn bom vào hai trụ cạnh nhau rẻ hơn rải đều.
- **Câu thua (`ftip`):** "Drop both rows into the square." · `dud`: "Two piers side by side!"

## 2. Bố cục (toạ độ web)
| Dãy | Tâm (x, z) | Mặt bằng (x × z) | Số toà | Cao |
|---|---|---|---|---|
| A dọc trục x | (+0.3, −8.6) | 23 × 5.2 m, mỗi toà 4.6 m | 5 | 20–26 m |
| B dọc trục z | (−8.6, +3.9) | 5.2 × 13.8 m, mỗi toà 4.6 m | 3 | 20–26 m |

Hai dãy vuông góc, cách nhau một ngõ 3 m ở góc trong, ôm một quảng trường trống. Nhìn từ góc mở màn (45°) cả cụm là một hình thoi, hai mặt kính đều lộ hết chân. Bãi (0, 0) r 18, góc xa nhất 16.3 m.
Khác màn kề và L39–L50: màn 90 (Grand Terminal) là nhà ga lớn, màn 92 (Split Tower) là tháp đôi 62 m. L39 lưới 9 toà, L46 cung 7 gian; ở đây hai dãy ngã chéo nhau vào một chỗ.

## 3. Kết cấu và vật liệu
- Kit `K95-festival.js`, kiểu `g7uFest95`: trụ tầng trệt bằng đá (`gp 1.3`, `gm` bê tông), trụ trên bằng gạch 0.9 m dùng chung giữa hai toà, mặt quảng trường bằng kính, mặt sau tường gạch, sàn gạch thép, mái nhẹ có lều hoặc giàn cây.
- Luật đế: `stiff-tip` với `hold 0`, `reach 2.6`, `shove 2`. `pierTnt 2.7` (ba quả một trụ). Mất hai trụ cạnh nhau, hoặc hai trụ cách nhau một trụ, thì cả dãy đổ.
- Ngõ 3 m: bán kính nổ của TNT là 3.8 m. Khi hai dãy còn sát nhau (0.5 m), tám quả ở góc phá luôn trụ đầu của dãy kia và thắng trong một đợt; tách ra thì mỗi dãy phải đánh riêng.
- Màu: gạch C8553D, vàng F2C14E, xanh lá 8FBF8A, cam E58F65, hồng D9667B, kem F4E1B5, trụ đá xám ấm. Viền trắng ngà FFF9EC. Không dùng xanh dương.

## 4. Lời giải
12 TNT (46 %), một đợt: `A:z+` trụ 1, 2 và `B:x+` hai trụ cuối, mỗi trụ ba quả → 96.7 %.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 214 / 500 |
| Đứng yên 8 giây | 0 gãy, lệch 0.004 m |
| TNT | 26 |
| Lời giải đợt 1 | 96.7 % |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1, có xoay) | 6/6, TB 93.3 %, dùng 21.5 TNT |
| Chơi mù `thuong` | 4/6, TB 83.1 %, dùng 23.2 TNT; ván thua 39, 68 % |
| Chơi mù `gioi` | 6/6, TB 98.2 %, dùng 22.3 TNT |

Cả ba vai 16/18 (89 %). Ván thua sát nút (70–84 %): 0/2. Nửa số bom (13 quả) rải ngẫu nhiên 40 cách: cao nhất 23.9 %.
Tự phá: dồn cả 26 quả vào một trụ được 0.8 %. Tám quả vào nhà góc của dãy A (hai trụ, hoặc ô kính ở giữa) chỉ đổ dãy A: 35–36 %. Mối nối gãy lúc vào màn: 0/500.

**Lối thắng rẻ còn lại:** một chồng 4 quả vào giữa gian đầu mỗi dãy, tổng 8 quả (31 %), thắng ngay đợt 1 với 95.7–97.3 %. Ở gian đầu hai trụ đứng gần nhau hơn (khoảng 4 m) nên một chồng ở giữa làm gãy cả hai. Lối cũ 2 + 2 quả ở hai trụ cạnh nhau thì đã hết (0.3–1.1 %), chồng 4 quả ở các gian giữa cũng không thắng (1–22 %). Dò ngẫu nhiên 78 cách 8 quả không thấy lối này; tìm ra khi bắn thẳng vào từng gian.
Ba lần chỉnh 02/01: (1) `pierTnt` 3.0: 10/18, quá khó; (2) gian rộng 4.6 m, 5 + 3 toà, `pierTnt` 2.6: 11/18; (3) `pierTnt` 2.7, `reach` 2.6: 16/18, là bản này. Hết lượt nên dừng.
**Bước kế tiếp, chưa đo:** đẩy trụ đầu hồi ra ngoài 0.5 m cho gian đầu rộng bằng gian giữa; không tăng máu.

## 6. Rủi ro khi sang Unity
- Mỗi trụ đá cần ba quả. Nếu Unity khó hơn web: hạ `pierTnt` của dãy B về 1.8 (hai quả; đo trên máy mô phỏng: 17/18), đừng thêm bom.
- Đo lại lối 8 TNT dồn vào nhà góc của dãy A: trên Unity bom ở góc không được phá cả hai dãy.
- `hold 0` là bắt buộc: có bản lề thì nửa xa của dãy đứng lại khi dãy ngã dọc.
- Trụ đá rộng hơn trụ gạch bên trên: đo lún khi đứng yên.

## 7. Gợi ý vẽ cho Gemini
1. Mỗi toà một màu gạch sơn, khung kính trắng, mái hiên sọc hai màu chạy liền dưới tầng hai.
2. Hàng trụ đá xám ấm có mạch ngang, to và thô hơn hẳn phần gạch trên: nhìn là biết chỗ cứng.
3. Lều hội trên mái có chóp vàng; quảng trường lát hình thoi hai tông cát, để trống giữa sân, ngõ nhỏ ở góc trong có dây cờ.
