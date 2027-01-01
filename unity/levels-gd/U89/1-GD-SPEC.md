# Màn 89 · Safe Harbour · phiếu (U-301, lô L81–L90)

**ĐANG DỞ (01/01, tạm dừng 12:51).** Mọi mục bên dưới mô tả bản trước, chưa sửa theo file mới. Bản đó đo lại với vết nứt giữ giữa các đợt (như Unity), `blind 4`: moi 4/4, thuong 3/4, gioi 4/4 = 92 % (chưa tính luật nhà xanh), quá dễ so với dải Thường 70–90 %.
File `lv/L89.js` đã đổi (lần chỉnh 1 trong 3), **chưa đo**: trụ dày hơn (tháp 1.9, toà phụ 1.7, kho bến 1.6 m); `pierTnt` tháp 2.8, toà phụ 2.4, kho bến 2.8; vẫn 26 TNT; lời giải 6 + 6 TNT.
Bước kế: `lv.sh 89 blind 6` (cần 70–90 %), đo thêm một lần có tính luật nhà xanh, rồi `check`, `export`, sửa các mục dưới.


Bậc **Thường (N)**, sau màn Nghỉ L88, trước Boss L90. Bài **L7 tránh nhà xanh**. Slot 89. Kiểu nhà mới `g7uHarbour89`, `g7uQuay89`, `g7uBasin89` (file `lv/K89-harbour.js`). Có một bệnh viện xanh (`keep6`), không thùng đỏ.
Trạng thái: **ĐANG DỞ, CHƯA ĐẠT** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Cảng nhỏ: tháp trụ sở trắng 60 m có đèn hiệu trên đỉnh, toà phụ 34 m bên trái, nhà kho bến hai gian bên phải, bến nước có thuyền ở giữa. Bệnh viện xanh ở góc trái gần camera, đứng chếch trước toà phụ |
| Thử đầu tiên | Bắn toà phụ ở mặt trước vì gần và thấp. Nó ngã về trước, trúng bệnh viện: thua |
| Khoảnh khắc "à" | Cho tháp ngã ngang sang trái: nó đè luôn toà phụ, cách bệnh viện cả một khoảng sân |
| Khoảnh khắc đã mắt | Tháp trắng nằm đè toà phụ, đèn hiệu văng ra mép bến |
| `ftip` (thua) | **Never push it toward the blue.** (6 từ) |
| `dud` | "Lay the tower on its annex!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng | Cao | Khối lượng |
|---|---|---|---|---|
| T tháp trụ sở | (2.2, −7.6) | 8 × 8 m | 60 m | 52 % |
| M toà phụ | (−8.2, −7.8) | 6.8 × 6.8 m | 34 m | 24 % |
| H1, H2 nhà kho bến | (11.0, −7.4), (11.0, 0.4) | 5.2 × 7.2 m | 14 m | 12 % mỗi gian |
| Bệnh viện xanh | (−12.4, 8.6) | 2 × 3 nhịp, 3 tầng | – | không tính điểm |
Bệnh viện cách mặt trước toà phụ 10 m và lệch ra ngoài, chỉ trùng một góc với đường ngã của toà phụ; cách tháp 14 m. Góc xa nhất 17.5 m. Bến nước, thuyền, cọc neo là trang trí.
Khác màn bên: L88 là hai dãy chung cư bên sông; L90 là nhà ga giữa hai tháp. Khác L45, L63 (nhà xanh sát hoặc sau toà chính): ở đây nhà xanh ở góc xa, chỉ nằm trên một đường ngã sai.

## 3. Vật liệu và bảng màu
Thép trắng `#F1EFE8`, xám `#C4C6C2`, khung chéo thép `#59666C`; vạch cam `#E07A35` ở tháp, lục `#4F8F7C` ở toà phụ; gạch kho `#B0543E`; kính xám lục `#58706E`; nước bến lục xám `#7FAE9F`. Xanh dương chỉ có ở bệnh viện.
Chịu lực: T tám trụ 1.4 m bọc đai thép (`stiff-tip`, hai trụ kề nhau, `pierTnt` 1.6); M như vậy, trụ 1.3 m, `pierTnt` 1.5; kho bến trụ gạch (`weak-tip`, một trụ, một quả).

## 4. Lời giải mẫu
Đợt 1 (6 TNT): T mặt −x, 3 + 3 quả ở hai trụ kề nhau: tháp ngã sang trái, đè toà phụ.
Đợt 2: một quả ở chân mỗi gian kho, mặt +z.

## 5. Số đo (web, bot có lệch tay)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 133 | 267 | 26 | 0 gãy, trôi 0.003 m | 81.0 % → 93.4 % (6 + 2 TNT, hai đợt) | 4/6 | 4/6 | 6/6 |
Cộng 14/18 = 78 % (`blind 6`, dải Thường 70–90 %). TNT dùng trung bình: moi 20, thuong 17, gioi 21.
`blind 6` chỉ tính phần trăm, không tính nhà xanh bị chạm là thua. Đo lại cùng 18 lượt có tính luật nhà xanh (vỡ quá 5 % là thua): moi 4/6, thuong 3/6, gioi 6/6 = 13/18 = 72 %, vẫn trong dải. Trong năm lượt thua, bốn lượt là vì nhà xanh.

## 6. Tự phá
- 20 quả dồn một trụ của tháp: 3.6 %. Không có lối thắng rẻ một điểm.
- Cú bẫy: toà phụ 3 + 3 quả ở mặt trước thì ngã trúng bệnh viện, vỡ 5/29 mảnh, thua ngay. Đúng ý bài.
- Lời giải mẫu: bệnh viện 0/29 mảnh bị chạm ở cả hai đợt.
- Tháp ngã thẳng ra trước (3 + 3 quả mặt +z) không chạm bệnh viện, được khoảng 53 %: an toàn nhưng còn phải lo toà phụ.
- Bốn bản: bệnh viện 3 × 3 nhịp thẳng hàng với toà phụ thì một phần ba lượt thua vì xanh, khó hơn bậc Thường; lùi toà phụ ra sau thì mảnh văng xa hơn, tệ hơn (22 mảnh); bản cuối thu bệnh viện còn 2 × 3 nhịp và dời ra góc.

## 7. Rủi ro khi sang Unity
- Mảnh văng ngược về nhà xanh là lỗi đã gặp ở L45: chạy lời giải 10 lượt, đếm số lượt bệnh viện bị chạm trước khi xét độ khó. Nếu quá 1/10 thì bỏ nhà xanh, màn vẫn đứng được (bản không nhà xanh đã đo trên web).
- Toà phụ có thể ngã chéo về trước khi tháp đè lệch: nếu gặp, dời toà phụ thêm 1 m về −z.
- Khung chéo thép ngoài thân là trang trí, không chịu lực: kiểm không lơ lửng khi lõi vỡ.

## 8. Gợi ý art
1. Cảng buổi sáng: tháp trắng khung chéo thép ngoài, vạch cam mảnh, đèn hiệu trên đỉnh là điểm nhấn.
2. Kho bến gạch đỏ mái vòm, cửa kéo cao hai màu; bến nước lục xám, hai thuyền nhỏ có buồm kem.
3. Bệnh viện là vật xanh dương duy nhất trong màn, để trống sân quanh nó cho mắt thấy khoảng cách an toàn.
