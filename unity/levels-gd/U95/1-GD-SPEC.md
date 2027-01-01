# Màn 95 · Festival Blocks · phiếu (U-301)

Bậc: **Thường (N)**. Bài: không dạy gì mới. Web: **đạt dải Thường** trên máy chấm chính thức (01/01 tối): 14/18 = 78 %, nhưng **CHƯA ĐẠT luật lối thắng rẻ**: còn một lối 8 quả (31 %) thắng ngay đợt 1, xem mục 5. Chưa chạy Unity.

**Vị trí trong game: 91** (tệp vẫn là L95), màn đầu tiên sau Siêu khó 90. Nhịp khó 01/01 trưa bỏ bậc Nghỉ. Bản cũ thắng 18/18 và chỉ cần 4 quả, nên siết bằng kết cấu thấy được, không bớt bom: chân gạch 0.9 m (một quả) đổi thành **trụ đá dày 1.3 m, ba quả một trụ**, và hai dãy tách nhau một ngõ 3 m.

## 1. Người chơi thấy gì
- **Cảm giác:** quảng trường ngày hội. Mười toà gạch sơn màu, mặt kính sáng đèn, trên mái có lều và giàn cây, chân là hàng trụ đá.
- **Ấn tượng:** hai dãy nhà cùng ngả vào quảng trường từ hai phía.
- **Thử đầu tiên:** rải mỗi trụ một quả. Trụ đá chỉ nứt, đợt sau mới gãy.
- **Vì sao thua:** một dãy đã nằm mà hết bom cho dãy kia.
- **Điều tự khám phá:** dãy nào mất hai trụ cạnh nhau là đổ cả dãy; dồn bom vào hai trụ cạnh nhau rẻ hơn rải đều.
- **Câu thua (`ftip`):** "Drop both rows into the square." · `dud`: "Two piers side by side!"

## 2. Bố cục (toạ độ web)
| Dãy | Tâm (x, z) | Mặt bằng (x × z) | Số toà | Cao |
|---|---|---|---|---|
| A dọc trục x | (+1.1, −8.6) | 24.6 × 5.2 m | 6 | 20–26 m |
| B dọc trục z | (−8.6, +5.2) | 5.2 × 16.4 m | 4 | 20–26 m |

Hai dãy vuông góc, cách nhau một ngõ 3 m ở góc trong, ôm một quảng trường trống. Nhìn từ góc mở màn (45°) cả cụm là một hình thoi, hai mặt kính đều lộ hết chân. Bãi (0, 0) r 18, góc xa nhất 17.5 m.
Khác màn kề và L39–L50: màn 90 (Grand Terminal) là nhà ga lớn, màn 92 (Split Tower) là tháp đôi 62 m. L39 lưới 9 toà, L46 cung 7 gian; ở đây hai dãy ngã chéo nhau vào một chỗ.

## 3. Kết cấu và vật liệu
- Kit `K95-festival.js`, kiểu `g7uFest95`: trụ tầng trệt bằng đá (`gp 1.3`, `gm` bê tông), trụ trên bằng gạch 0.9 m dùng chung giữa hai toà, mặt quảng trường bằng kính, mặt sau tường gạch, sàn gạch thép, mái nhẹ có lều hoặc giàn cây.
- Luật đế: `stiff-tip` với `hold 0`, `reach 1.6`, `shove 2`. `pierTnt 2.7` (ba quả một trụ). Mất hai trụ cạnh nhau thì cả dãy đổ.
- Ngõ 3 m: bán kính nổ của TNT là 3.8 m. Khi hai dãy còn sát nhau (0.5 m), tám quả ở góc phá luôn trụ đầu của dãy kia và thắng trong một đợt; tách ra thì mỗi dãy phải đánh riêng.
- Màu: gạch C8553D, vàng F2C14E, xanh lá 8FBF8A, cam E58F65, hồng D9667B, kem F4E1B5, trụ đá xám ấm. Viền trắng ngà FFF9EC. Không dùng xanh dương.

## 4. Lời giải
12 TNT (46 %), một đợt: `A:z+` trụ 1, 2 và `B:x+` trụ 4, 5, mỗi trụ ba quả → 97.7 %.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 256 / 610 (1108 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.004 m |
| TNT | 26 |
| Lời giải đợt 1 | 97.7 % |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1) | 4/6, TB 72.6 %, dùng 24.7 TNT; ván thua 29, 33 % |
| Chơi mù `thuong` | 4/6, TB 77.5 %, dùng 24.5 TNT; ván thua 36, 37 % |
| Chơi mù `gioi` | 6/6, TB 98.0 %, dùng 23.7 TNT |

Cả ba vai 14/18 (78 %). Ván thua sát nút (70–84 %): 0/4.
Tự phá: dồn cả 26 quả vào một trụ được 0.8 %. Tám quả vào nhà góc của dãy A (hai trụ, hoặc ô kính ở giữa) chỉ đổ dãy A: 35–36 %. Mối nối gãy lúc vào màn: 0/610.

**Lối thắng rẻ còn lại:** mỗi dãy chọn hai trụ cạnh nhau, mỗi trụ 2 quả, tổng 8 quả (31 %) thắng ngay đợt 1 với 97.1 %. Hai trụ cách nhau 4.1 m nên bom ở trụ này góp thêm khoảng 0.5 quả cho trụ kia, đủ bù quả thứ ba. Luật màn Thường muốn đợt 1 không thắng được với 1/3 số bom (8.7 quả) trở xuống. Đã hết 4 lần chỉnh nên dừng ở bản này; hướng sửa, chưa đo: `pierTnt 3.0` để 2 quả cộng 0.5 không đủ gãy trụ.

## 6. Rủi ro khi sang Unity
- Mỗi trụ đá cần ba quả. Nếu Unity khó hơn web: hạ `pierTnt` của dãy B về 1.8 (hai quả; đo trên máy mô phỏng: 17/18), đừng thêm bom.
- Đo lại lối 8 TNT dồn vào nhà góc của dãy A: trên Unity bom ở góc không được phá cả hai dãy.
- `hold 0` là bắt buộc: có bản lề thì nửa xa của dãy đứng lại khi dãy ngã dọc.
- Trụ đá rộng hơn trụ gạch bên trên: đo lún khi đứng yên.

## 7. Gợi ý vẽ cho Gemini
1. Mỗi toà một màu gạch sơn, khung kính trắng, mái hiên sọc hai màu chạy liền dưới tầng hai.
2. Hàng trụ đá xám ấm có mạch ngang, to và thô hơn hẳn phần gạch trên: nhìn là biết chỗ cứng.
3. Lều hội trên mái có chóp vàng; quảng trường lát hình thoi hai tông cát, để trống giữa sân, ngõ nhỏ ở góc trong có dây cờ.
