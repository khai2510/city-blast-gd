# Màn 84 · Four Keys · phiếu (U-301, lô L81–L90)

**ĐANG DỞ (01/01, tạm dừng 12:51).** Mọi mục bên dưới mô tả bản trước, chưa sửa theo file mới. Bản đó đo lại với vết nứt giữ giữa các đợt (như Unity), `blind 4`: moi 4/4, thuong 3/4, gioi 2/4 = 75 %, quá dễ so với dải Khó 30–50 %.
File `lv/L84.js` đã đổi (lần chỉnh 1 trong 3), **chưa đo**: 30 TNT; C còn 13 m, D còn 20 m; trụ dày hơn (A 2.0, B 1.9, C 1.6, D 1.7 m); `pierTnt` A, B 2.5 và C, D 2.8; lời giải 6 + 6 + 12 TNT.
Bước kế: `lv.sh 84 blind 6` (cần 30–50 %, vai giỏi không thua người mới, lượt thua phần lớn ở 70–84 %), rồi `check`, `export`, sửa các mục dưới.


**CHƯA ĐẠT: lượt thua dừng thấp hơn mốc sát nút.** Tỉ lệ thắng 8/18 = 44 % nằm trong dải Khó, đứng yên và lời giải mẫu đều qua, nhưng chỉ 4 trong 10 lượt thua dừng ở 70–84 %; bốn lượt ở 64 % (còn cả C và D), hai lượt ở 4 % và 22 %. Đã hết 4 vòng chỉnh nên giữ bản này.
Cách sửa gợi ý: hạ C, D từ 26–28 m xuống khoảng 20 m. Khi còn cả hai toà thì điểm tính theo công thức lên khoảng 72 % (chưa đo); phải kiểm lại cú ngã đè vì toà thấp khó đổ hơn.

Bậc **Khó (H)**. Bài **L1 ngắm hướng đổ**. Slot 84. Kiểu nhà mới `g7uKey84`, `g7uKeyCourt84` (file `lv/K84-keys.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐANG DỞ, CHƯA ĐẠT** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Bốn toà bê tông quây một sân trống. Mỗi toà bọc thép tán đinh ba mặt ở tầng trệt, chỉ một mặt mở: sảnh kính, cột trần, và một dải màu chạy từ sảnh lên tận nóc. Bốn dải màu quay về bốn hướng khác nhau |
| Thử đầu tiên | Bắn mặt gần mình nhất. Trúng mặt thép thì hai quả không suy suyển |
| Khoảnh khắc "à" | Dải màu chỉ mặt yếu, và mặt yếu nào cũng quay về phía toà mà nó đè được |
| Khoảnh khắc đã mắt | Toà vàng 62 m ngã đè toà tím, toà cam 46 m ngã đè toà lục |
| `ftip` (thua) | **Drop each tower on its neighbor.** (6 từ) |
| `dud` | "The open side shows the way!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng | Cao | Mặt mở | Ngã vào | Khối lượng |
|---|---|---|---|---|---|---|
| A (dải vàng) | (−9.2, −8.1) | 7.6 × 7.6 m | 62 m | +z | D | 42 % |
| B (dải cam) | (1.4, −7.6) | 7.0 × 7.0 m | 46 m | +x | C | 28 % |
| C (dải lục) | (11.0, −7.6) | 6.2 × 6.2 m | 26 m | −x | – | 14 % |
| D (dải tím) | (−9.2, 6.4) | 6.6 × 6.6 m | 28 m | −z | – | 16 % |
Góc trước bên phải là sân trống lát đá. Góc xa nhất 17.7 m.
Mặt mở của A thấy ngay ở góc mở, của B thấy qua khe cạnh C; của C và D quay vào trong, phải xoay.
Khác màn bên: L83 là hai cánh so le thẳng hàng; L85 là sáu cụm nhà dệt.

## 3. Vật liệu và bảng màu
Bê tông `#DCD5C6`, `#EFEAE0`; thép tán đinh `#48525A`, `#2F373D`, đinh `#7D8992`; kính `#4D6468`; bốn dải: vàng `#E8B23A`, cam `#E0644A`, lục `#6AA564`, tím `#9A6DB0`.
Chịu lực: tám trụ bê tông mỗi toà, `stiff-tip`: hai trụ kề nhau mất thì toà ngã về phía đó. Cột trần ở mặt mở `pierTnt` 1.5 ở A, B và 1.7 ở C, D (hai quả một cột); trụ bọc thép nhân 1.5 ở A, B và 2.6 ở C, D (b.hpK), nhìn thấy bằng tấm thép và nẹp dày.

## 4. Lời giải mẫu
Đợt 1 (6 TNT): A mặt +z, 3 + 3 quả ở hai cột mở kề nhau: A ngã đè D. Còn 40 %.
Đợt 2 (6 TNT): B mặt +x, 3 + 3 quả: B ngã đè C. Lên 83 %.
Đợt 3 (8 TNT): 4 quả vào chân D còn sót (mặt +x), 4 quả vào chân C còn sót (mặt +z). Xong 97 %.

## 5. Số đo (web, bot có lệch tay)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 125 | 264 | 28 | 0 gãy, trôi 0.003 m | 40.2 % → 83.4 % → 97.2 % (6 + 6 + 8 TNT, ba đợt) | 2/6 | 4/6 | 2/6 |
Cộng 8/18 = 44 % (`blind 6`, dải Khó 30–50 %). TNT dùng trung bình: moi 26, thuong 25, gioi 28. Mười lượt thua: tám lượt dừng ở 64–75 % (còn một hoặc hai toà thấp), hai lượt ở 4 % và 22 %.
Các bản trước: bốn mặt bền như nhau (`pierTnt` 3) thì 3/8, người mới kẹt ở 2–4 %; mặt mở mềm hẳn với 30 TNT thì 9/14, quá dễ. Bản cuối bớt 2 TNT và chắc thêm C, D một chút.

## 6. Tự phá
- 20 quả dồn một cột của A: 3.4 %. Ba quả một cột của C: 2.2 %. Không có lối thắng rẻ một điểm.
- Mặt thép của A phía B vẫn gãy nếu đặt 2 + 2 quả thật chuẩn: A ngã lên B, B lên C, được 67 %. Đây là đường thứ hai, vẫn là bài ngắm hướng, và vẫn phải lo toà D.
- 15 quả đặt đúng cả ba mặt trong một đợt thì thắng ngay (94 %).
- Hay bực nhất: toà thấp bị đè còn lại chân cao 7 m, phải tốn thêm 3–4 quả. Chân còn lại nhìn thấy được, không khuất.
- (Các số ở mục này đo ở bản 30 TNT, `pierTnt` C, D 1.5–1.7.)

## 7. Rủi ro khi sang Unity
- Độ bền trụ thép đã nhân sẵn vào `hp` của từng trụ trong bản xuất (A, B: 406 so với 271; C, D: 832 so với 320) và Unity đọc thẳng `hp`, không cần trường riêng.
- Web hồi đầy độ bền mọi trụ còn đứng trước mỗi lần nổ, Unity thì giữ nguyên vết thương (đọc từ mã hai bên, chưa chạy thử): bom lẻ rải qua nhiều đợt sẽ cộng dồn trên Unity, nên màn có thể dễ hơn số đo web. Đo lại tỉ lệ thắng trên Unity trước khi chốt bậc.
- Bốn quả chồng thành một vụ có thể làm đứt mối nối tầng trệt dù trụ thép còn: kiểm một chồng 4 quả ở mặt thép của A không làm A tự đổ.
- A ngã đè D để lại chân D cao 7 m: nếu Unity còn nhiều hơn thì hạ D xuống 24 m.

## 8. Gợi ý art
1. Bốn toà cùng kiểu, chỉ khác màu dải dọc và hướng dải: dải phải đậm, liền từ sảnh lên nóc, nhìn xa vẫn rõ.
2. Mặt bọc thép tối, tấm tán đinh và nẹp chéo dày; mặt mở sáng đèn, kính trong, cột bê tông trần.
3. Sân lát đá sáng có vạch kẻ cùng màu dải chỉ về toà sẽ bị đè; vài bồn cây thấp.
