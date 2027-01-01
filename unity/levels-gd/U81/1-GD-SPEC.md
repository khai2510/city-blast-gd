# Màn 81 · Lamp Square · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, vị trí 81, ngay sau màn Siêu khó L80 (theo nhịp khó mới ngày 01/01, không còn bậc Nghỉ). Bài: không. Slot 81. Kiểu nhà mới `g7uLampHouse81`, `g7uLampPair81`, `g7uLampPlaza81` (file `lv/K81-lamps.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CHƯA ĐẠT: quá dễ cho bậc Thường, 18/18 = 100 % (dải 70–90 %).** Toà và mọi cổng khác không lỗi; lượt này Lead chỉ giao đo lại nên chưa đổi độ chắc, đề xuất có số đo ở mục 5 (01/01, đo với vết nứt giữ giữa các đợt như Unity). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Quảng trường lát đá có cột đèn lớn ở giữa, mười ngôi nhà gạch đứng quanh ba phía, phía camera để trống. Mỗi nhà đội một lồng đèn kính sáng trên mái |
| Thử đầu tiên | Mỗi nhà một quả ở cửa hàng tầng trệt. Đúng ngay: trúng chân là cả nhà đổ |
| Khoảnh khắc đã mắt | Nhà cao nhất ở góc trong ngã vào nhà kế, cả vòng nhà sụp lần lượt về hai phía, lồng đèn rơi xuống sân |
| Vì sao có thể chưa xong lượt đầu | Dồn nhiều quả vào ít nhà nên còn một nhà chưa ai đụng; một nhà đứng là chỉ được 50–60 % |
| `ftip` (thua) | **Start with the back houses.** (5 từ) |
| `dud` | "Push each house onto the next!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Hai dãy soi gương qua đường chéo, cùng xuất phát từ góc trong: A chạy +z rồi rẽ +x, B chạy +x rồi rẽ +z.
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| A1 · B1 | (−12.5, −7.6) · (−7.6, −12.5) | 4.4 × 4.4 | 22.4 m |
| A2 · B2 | (−12.5, 0) · (0, −12.5) | 4.4 × 4.4 | 21.2 m |
| A3 · B3 | (−12.5, 7.6) · (7.6, −12.5) | 4.4 × 4.4 | 19.8 m |
| A4 · B4 (mỗi toà 2 nhà chung tường) | (−4.4, 12.5) · (12.5, −4.4) | 8.8 × 4.4 | 19.4 / 18 m |
Khe giữa hai nhà 3.2 m. Góc xa nhất 17.7 m. Sân tròn bán kính 8.4 m, sáu đèn nhỏ quanh đèn lớn (trang trí, không tính điểm).
Khác màn bên: L80 là khối thép dài, L82 là một toà bậc thang. Khác các màn phố nhà dân khác: L46 là cung chữ V, L51 và L91 là hai dãy thẳng.

## 3. Vật liệu và bảng màu
Tường gạch 4 màu `#B4553D`, `#C98452`, `#9E4A3C`, `#D29B5E`; nẹp góc, gờ kem `#F3EBDC`; mái đá phiến `#5F6872`; mái hiên sọc xanh lá `#3F7A5B`, đỏ `#9C3B3B`, vàng `#C9872F`; kính sáng `#FFDB7A`; lát đá `#E3D6BC`.
Chịu lực: 4 trụ gạch 1.1 m mỗi nhà, hai mặt phía camera là kính thật. `weak-tip`, `pierTnt 1`, `shove 2`: một quả trúng trụ là nhà ngã về phía đó. Tầng trên mỗi tầng một khối (`g7uDoHead`) để ngã nguyên nhà rồi vỡ vụn.

## 4. Lời giải mẫu
4 TNT, một đợt: A1 mặt +z, B1 mặt +x (hai nhà góc trong, mỗi nhà đẩy tiếp hai nhà), A4 mặt +z, B4 mặt +x (hai cặp cuối).

## 5. Số đo (web, bot có lệch tay)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 131 | 250 | 32 | 0 gãy, trôi 0.032 m | 90.5 % (4 TNT, một đợt) | 6/6 | 6/6 | 6/6 |
Cộng 18/18 = 100 % (`blind 6`, đo lại 01/01; dải Thường 70–90 %). TNT dùng trung bình: moi 11.2, thuong 27, gioi 26.5. Lời giải mẫu thắng ngay trong một đợt với 4 trong 32 quả. Gãy lúc vào màn: 0.
**Đề xuất (đã đo, chưa áp dụng):** `pierTnt` 1 → 2.3 và trụ trệt 1.1 → 1.4 m cho 15/18 = 83 % (moi 5/6, thuong 4/6, gioi 6/6; TNT dùng 28–30 trong 32). Khi đó mỗi nhà cần hai quả và dây chuyền không còn chạy (bốn chỗ cũ, mỗi chỗ hai quả, chỉ 51.8 %), nên lời giải mẫu đổi thành 16 quả hai đợt (22.6 → 90.3 %), `dud` và `ftip` phải viết lại. 16 quả đó dồn một đợt vẫn thắng (91.8 %), đúng nửa số bom. Hai mức khác đã đo: 2.0 cho 17/18, 2.6 cho 12/18.

## 6. Tự phá
- 14 quả dồn một chỗ ở A1: 12–21 %. Một quả tốt nhất: 34.3 %. Ba quả tốt nhất thử được: 54 %. Không có lối thắng rẻ một điểm. (Hai số 14 quả và ba quả đo ở bản ngay trước bản cuối, khi hai nhà chung tường còn hở 0.1 m.)
- Bắn mỗi nhà một quả thì thắng với 10–15 TNT: quá nhẹ cho bậc Thường.
- Mọi nhà chạm được ngay ở góc mở; không có phần sót ngoài tầm.

## 7. Rủi ro khi sang Unity
- Dây chuyền phụ thuộc nhà vỡ vụn khi chạm nhà kế (`shatter 5`). Nếu Unity nhà đổ nguyên khối rồi tựa nhau: kéo khe 3.2 m xuống 2.6 m trước, không bớt TNT.
- Trụ gạch rộng/cao = 0.2, mối nối tầng trệt ít (6–8 mối một nhà): nổ chồng ×4 có thể làm nhà đổ thẳng thay vì ngã. Vẫn thắng, chỉ kiểm nhìn.
- Màu tường là hộp trang trí ốc ngoài thân, không phải `tint` (bản xuất không mang `tint`).

## 8. Gợi ý art
1. Phố đèn lồng lúc chập tối: gạch ấm nhiều màu, kính cửa hàng và lồng đèn trên mái phát sáng vàng.
2. Mái đá phiến bốn dốc có cửa sổ mái; mái hiên sọc hai màu, ban công sắt đen mảnh.
3. Sân đá tròn hai tông, cột đèn lớn ở giữa là điểm nhấn; ngoài bãi chỉ trồng bụi thấp.
