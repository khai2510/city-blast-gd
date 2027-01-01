# Màn 77 · Chapel Watch · phiếu (U-301, lô L71–L80)

Bậc **Khó (H)**. Bài **L7 + L1**: tránh nhà xanh, ngắm hướng đổ. Slot file 77. Kiểu nhà mới trong `lv/K77-watch.js`: `g7uWatch77` (tháp canh đá), `g7uLodge77` (nhà cổng đá). Nhà xanh dùng kiểu `keep6` có sẵn trong game. Không cơ chế mới, không thùng đỏ.
**Vị trí trong game: 77** (nhịp khó 01/01 trưa: vị trí 77 là Khó, không đổi chỗ).
**CHƯA ĐẠT: vai giỏi 2/6 thua vai mới 4/6.** Tổng 9/18 = 50 %, đúng mép trên dải Khó (30–50 %), đo 01/01 chiều với vết nứt giữ nguyên giữa các đợt như Unity. Mọi cổng kiểm khác đạt. Chưa thử trên Unity.
Lý do: cả bốn lượt thua của vai giỏi là thua ngay vì tháp trái đổ trúng nhà xanh (đọc từ mã thua của game), không lượt nào thua vì thiếu bom. Vai này luôn đánh toà cao nhất trước, tức là tháp trái, và không biết tránh nhà xanh; người chơi thật thì thấy nhà xanh.
Đã hết ba vòng chỉnh sau 11:35: (1) chân tháp và chân nhà cổng `pierTnt` 2.6: 8/12; (2) chân tháp 2.0 m `pierTnt` 3.2, nhà cổng 3.0: 9/18, là bản này; (3) nhà cổng sáu chân: 8/12, vai mới 4/4, bỏ.
Bước kế tiếp, chưa thử: đổi chiều cao hai tháp (tháp phải 62 m, tháp trái 56 m), để toà cao nhất là tháp ngã được thẳng vào nhà cổng, còn tháp cạnh nhà xanh thành việc thứ hai.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Hai tháp canh đá mảnh cao 62 m và 56 m đứng hai góc sau, một nhà cổng đá ở giữa phía trước, một nhà xanh nhỏ bên trái |
| Thử đầu tiên | Bắn chân tháp trái ở mặt gần nhất |
| Vì sao chưa được | Mặt gần của tháp trái hướng thẳng ra nhà xanh: cắt hai chân mặt đó là tháp đè nhà xanh, thua ngay |
| Khoảnh khắc đã mắt | Tháp phải 56 m ngã ra trước, bổ xuống mái nhà cổng, hai tầng đá sập theo; rồi tháp trái 62 m ngã dọc phía sau sân, đè lên gốc tháp kia |
| Vì sao thua sát | Hai tháp đổ xong mới được 81 %. Nhà cổng chân đá dày, cần ba quả một chân ở hai chân cạnh nhau |
| `ftip` (thua) | **Aim every fall before you blast.** (6 từ) |
| `dud` | "Look at the legs, then aim." |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| A, tháp canh trái | −9, −9 | 6.6 × 6.6 m | 62 m |
| B, tháp canh phải | 9, −9 | 6.6 × 6.6 m | 56 m |
| C, nhà cổng | 8.2, 9.4 | 7.8 × 6.8 m | 15.1 m |
| Nhà xanh | −12.5, 8.2 | 3.3 × 6.0 m, 3 tầng | 11.6 m |
Đường ngã an toàn của A (về x+) cách nhà xanh 10 m. Đường ngã của A về z+ đi qua nhà xanh: đây là bẫy duy nhất và nhìn thấy được. B cách C 11.6 m: đủ đà để bổ xuống mái. Góc xa nhất 17.6 m (nhà xanh 19 m). Ở góc mở, nhà cổng che chân gần của tháp A; xoay một nấc là thấy.
Khác màn bên: L76 là chồng sổ nghiêng, L78 là mười một nhà mái đồng. Khác L48 (hai tháp): ở đây hai tháp phải ngã hai hướng khác nhau và có nhà xanh.

## 3. Vật liệu và bảng màu
Đá kem `#E6DCC6` xen khối đá sẫm, mái ngói hồng nâu và mái đồng xanh rêu `#4F6B5E`, kính chuông vàng nhạt; nhà xanh giữ màu xanh dương của game (màu xanh dương chỉ dùng cho nhà bảo vệ).
Chịu lực: chân tháp bê tông 2.0 m `pierTnt 3.2` (ba quả một chân), `stiff-tip`, `reach 1.5`, `hold 6` (bản lề chân sau giữ lâu để tháp ngã nguyên khối), `shove 4`; chân nhà cổng `stiff-tip`, `pierTnt 3`, `shove 2`. Hai tầng nhà cổng xây bằng trụ, tường và sàn rời từng tấm nên tháp rơi trúng là vỡ.

## 4. Lời giải mẫu (18 TNT, ba lượt)
1. Tháp B mặt z+: 3 + 3 quả. B ngã ra trước, trúng nhà cổng: 25 %.
2. Tháp A mặt x+: 3 + 3 quả. A ngã dọc phía sau sân, không chạm nhà xanh: 81 %.
3. Nhà cổng mặt x+: 3 + 3 quả vào hai chân: 97 %.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 130 | 245 | 30 | 0 gãy, trôi 0.004 m | 25.3 → 81.3 → 93.3 % (6 + 6 + 6) | 4/6 (TB 25.5 TNT) | 3/6 (TB 29.0 TNT) | 2/6 (TB 21.3 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **9/18 = 50 %** (dải Khó 30–50 %). Trong chín lượt thua: sáu lượt vì đè nhà xanh (giỏi 4, mới 2), ba lượt của vai thường vì hết bom (34 %, 38 %, 82 %).

## 6. Tự phá
- Một quả một chân: 0 %. Sáu quả đúng chỗ: 25 %, không có lối thắng rẻ, không ai thắng trong đợt đầu.
- Cắt hai chân mặt z+ của tháp A: tháp đè nhà xanh, thua. Đây là bài học, thấy được trước khi bắn.
- Phần sót chỉ còn nhà cổng, đứng phía trước, góc nào cũng bắn tới.

## 7. Rủi ro khi sang Unity
- Nhà xanh: L47 từng phải bỏ nhà xanh vì mảnh văng trên Unity. Đo OOPS 10 lượt chơi đúng trước khi giữ; trúng từ 1 lượt thì bỏ nhà xanh, màn vẫn đủ bài ngắm hướng.
- Tháp mảnh 6.6 m cao 62 m: kiểm đứng yên 10 giây và hướng ngã lệch; nếu tháp xoay khi ngã thì thêm `shove 7, shoveAll 1`.
- Chân nhà cổng ngắn và dày dễ vụn tại chỗ trên PhysX (bài học L45–L48).

## 8. Gợi ý art
1. Hai tháp canh đá thời xưa: khối đá góc xen kẽ sáng sẫm, cửa sổ hẹp, tầng chuông vòm sáng đèn vàng, mái chóp dốc; một mái ngói hồng, một mái đồng rêu để phân biệt.
2. Nhà xanh muốn mang dáng nhà nguyện: cần hình mới trên nền kiểu bảo vệ có sẵn (engine chỉ có trường học và bệnh viện). Đây là đề nghị art, chưa làm trong bản web.
3. Nhà cổng đá nặng, mái bốn dốc, chân to ốp đá sẫm cho thấy phải dồn bom. Không chữ.
