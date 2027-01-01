# Màn 77 · Chapel Watch · phiếu (U-301, lô L71–L80)

Bậc **Khó (H)**. Bài **L7 + L1**: tránh nhà xanh, ngắm hướng đổ. Slot 77. Kiểu nhà mới trong `lv/K77-watch.js`: `g7uWatch77` (tháp canh đá), `g7uLodge77` (nhà cổng đá). Nhà xanh dùng kiểu `keep6` có sẵn trong game. Không cơ chế mới, không thùng đỏ.
**CHƯA ĐẠT, ĐANG DỞ (tạm dừng 01/01 12:50).** Đo lại theo cách mới (vết nứt giữ giữa các đợt, 12 lượt): **7/12 = 58 %, dễ hơn dải Khó (30–50 %)**, moi 4/4, thuong 2/4, gioi 1/4, tức vai gioi thua vai moi. Lý do: moi rải mỗi chân một quả, vết nứt cộng dồn nên chân nào cũng chết sau ba, bốn đợt; gioi hạ được hai tháp rồi hết bom ở nhà cổng (80–81 %).
Bước kế tiếp: chân hai tháp `pierTnt` 1.8 → 2.6 và dày hơn (ba quả một chân, rải đều sẽ hết bom), chân nhà cổng C 3 → 2.6. Lời giải mẫu với số này đã chạy thử: 24.8 → 81.4 → 94.2 %; chưa đo chơi mù nên chưa đưa vào màn. Chưa dùng vòng chỉnh nào sau 11:35.
Số dưới đây là cách đo cũ: chơi mù 3/18 = 17 %. Mọi cổng kiểm khác đạt. Chỗ hụt: hạ xong cả hai tháp mới được 81 %, bảy lượt thua dừng ở 71–82 % vì nhà cổng cần đúng 3 + 3 quả ở hai chân cạnh nhau trong cùng một lượt. Bản trước (nhà cổng thấp hơn 1 m, 14,1 m, trái luật ≥ 15 m) là 3/9. Cách gần nhất nếu chỉnh tiếp: `base.C.pierTnt` 3 → 2.4, hoặc đổi C sang `weak-tip` (một chân là ngã). Đã hết 4 vòng chỉnh. Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Hai tháp canh đá mảnh cao 62 m và 56 m đứng hai góc sau, một nhà cổng đá ở giữa phía trước, một nhà xanh nhỏ bên trái |
| Thử đầu tiên | Bắn chân tháp trái ở mặt gần nhất |
| Vì sao chưa được | Mặt gần của tháp trái hướng thẳng ra nhà xanh: cắt hai chân mặt đó là tháp đè nhà xanh, thua ngay |
| Khoảnh khắc đã mắt | Tháp phải 56 m ngã ra trước, bổ xuống mái nhà cổng, hai tầng đá sập theo; rồi tháp trái 62 m ngã dọc phía sau sân, đè lên gốc tháp kia |
| Vì sao thua sát | Hai tháp đổ xong mới được 81 %. Nhà cổng chân đá rất dày, cần dồn bom vào hai chân cạnh nhau |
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
Chịu lực: chân tháp bê tông 1.5 m `pierTnt 1.8`, `stiff-tip`, `reach 1.5`, `hold 6` (bản lề chân sau giữ lâu để tháp ngã nguyên khối), `shove 4`; chân nhà cổng `stiff-tip`, `pierTnt 3`, `shove 2`. Hai tầng nhà cổng xây bằng trụ, tường và sàn rời từng tấm nên tháp rơi trúng là vỡ.

## 4. Lời giải mẫu (18 TNT, ba lượt)
1. Tháp B mặt z+: 3 + 3 quả. B ngã ra trước, trúng nhà cổng: 25 %.
2. Tháp A mặt x+: 3 + 3 quả. A ngã dọc phía sau sân, không chạm nhà xanh: 81 %.
3. Nhà cổng mặt x+: 3 + 3 quả vào hai chân: 97 %.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 130 | 245 | 30 | 0 gãy, trôi 0.005 m | 25.1 → 80.7 → 97.2 % (6 + 6 + 6) | 0/6 (TB 30.0 TNT, điểm TB 17 %) | 2/6 (TB 26.8 TNT, điểm TB 77 %) | 1/6 (TB 24.8 TNT, điểm TB 74 %) |
Chơi mù có độ lệch tay, 18 lượt: **3/18 = 17 %** (dải Khó 30–50 %). Trong 15 lượt thua: 7 lượt dừng ở 71–82 %, 8 lượt dưới 31 % (6 của vai mới: rải mỗi chân một quả nên không tháp nào đổ). Công cụ chơi mù không báo riêng lượt chạm nhà xanh; lời giải mẫu không chạm nhà xanh.

## 6. Tự phá
- Một quả một chân: 0 %. Sáu quả đúng chỗ: 25 %, không có lối thắng rẻ.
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
