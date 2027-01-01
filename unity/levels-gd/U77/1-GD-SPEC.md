# Màn 77 · Chapel Watch · phiếu (U-301, lô L71–L80)

Bậc **Khó (H)**. Bài **L7 + L1**: tránh nhà xanh, ngắm hướng đổ. Slot file 77. Kiểu nhà mới trong `lv/K77-watch.js`: `g7uWatch77` (tháp canh đá), `g7uLodge77` (nhà cổng đá). Nhà xanh dùng kiểu `keep6` có sẵn trong game. Không cơ chế mới, không thùng đỏ.
**Vị trí trong game: 77** (nhịp khó 01/01 trưa: vị trí 77 là Khó, không đổi chỗ).
**CHƯA ĐẠT một điều kiện: ván thua không sát nút** (0/12 ván thua ở 70–84 %, đề bài muốn phần lớn). Các số khác đạt (02/01): chơi mù 6/18 = 33 % (dải 30–50 %, nửa dưới), vai giỏi 4/6, vai thường 2/6, vai mới 0/6. Đo với vết nứt giữ giữa các đợt và vai mới biết xoay như BotBench. Chưa thử trên Unity.
Lý do đổi: bản trước vai giỏi 2/6 thua vai mới 4/6 vì tháp cao nhất đứng cạnh nhà xanh. Nay **đổi chỗ đứng**: hai tháp ở hai góc trái trước và phải sau, nhà xanh ở góc trái sau, giữa hai tháp; nhà cổng ở mép phải. Chân tháp cần bốn quả thay vì ba. Không bớt bom.
**Vì sao hụt:** ván thua dừng ở 8–41 % (một tháp chưa ngã), không phải 70–84 % như đề bài muốn; một tháp nặng 30–50 % số điểm nên khó có ván thua sát. Đã hết ba lần chỉnh. **Bước kế tiếp, chưa đo:** thêm một, hai nhà thấp để mỗi tháp chỉ còn khoảng một phần ba số điểm.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Hai tháp canh đá mảnh cao 62 m và 56 m đứng chéo nhau hai bên, một nhà cổng đá ở mép phải, một nhà xanh nhỏ ở góc sau giữa hai tháp |
| Thử đầu tiên | Chia đều bom cho chân hai tháp: ba quả một chân chỉ nứt |
| Vì sao chưa được | Mỗi chân tháp cần bốn quả. Mặt sau của tháp trái và mặt trái của tháp phải đều hướng ra nhà xanh: cắt hai chân mặt đó là tháp đè nhà xanh, thua ngay |
| Khoảnh khắc đã mắt | Tháp phải 56 m ngã ra trước dọc mép sân; rồi tháp trái 62 m ngã ngang qua cả sân trước mặt người chơi |
| Vì sao thua sát | Hai tháp đổ xong mới được 81 %. Nhà cổng chân đá dày, cần ba quả một chân ở hai chân cạnh nhau; đánh lệch một tháp là hết bom |
| `ftip` (thua) | **Aim every fall before you blast.** (6 từ) |
| `dud` | "Look at the legs, then aim." |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| A, tháp canh trái (phía trước) | −9, 9 | 6.6 × 6.6 m | 62 m |
| B, tháp canh phải (phía sau) | 9, −9 | 6.6 × 6.6 m | 56 m |
| C, nhà cổng | 11.5, 2 | 7.8 × 6.8 m | 15.1 m |
| Nhà xanh | −12, −10.2 | 3.3 × 6.0 m, 3 tầng | 11.6 m |
Đường ngã an toàn: A về x+ (ngang sân trước), B về z+ (dọc mép phải). Bẫy: A về z− và B về x− đều đi qua nhà xanh, nhìn thấy được trước khi bắn. Hai tháp xa nhau 25 m nên đánh tháp này không nứt tháp kia.
Khác màn bên: L76 là chồng sổ nghiêng, L78 là mười một nhà mái đồng. Khác L48 (hai tháp): ở đây hai tháp phải ngã hai hướng khác nhau và có nhà xanh.

## 3. Vật liệu và bảng màu
Đá kem `#E6DCC6` xen khối đá sẫm, mái ngói hồng nâu và mái đồng xanh rêu `#4F6B5E`, kính chuông vàng nhạt; nhà xanh giữ màu xanh dương của game (màu xanh dương chỉ dùng cho nhà bảo vệ).
Chịu lực: chân tháp bê tông 2.0 m `pierTnt 3.6` (bốn quả một chân), `stiff-tip`, `reach 1.5`, `hold 6` (bản lề chân sau giữ lâu để tháp ngã nguyên khối), `shove 4`; chân nhà cổng `stiff-tip`, `pierTnt 3.4` (ba quả một chân), `shove 2`. Hai tầng nhà cổng xây bằng trụ, tường và sàn rời từng tấm nên tháp rơi trúng là vỡ.

## 4. Lời giải mẫu (22 TNT, ba lượt)
1. Tháp B mặt z+: 4 + 4 quả. B ngã ra trước: 25 %.
2. Tháp A mặt x+: 4 + 4 quả. A ngã ngang sân trước, không chạm nhà xanh: 81.2 %.
3. Nhà cổng mặt x+: 3 + 3 quả vào hai chân: 93.8 %.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 130 | 245 | 30 | 0 gãy, trôi 0.004 m | 25 → 81.2 → 93.8 % (8 + 8 + 6) | 0/6 (TB 30 TNT, điểm TB 34 %) | 2/6 (TB 30 TNT, điểm TB 49 %) | 4/6 (TB 29 TNT, điểm TB 77 %) |
Chơi mù có độ lệch tay, 18 lượt: **6/18 = 33 %** (dải Khó 30–50 %). Mười hai lượt thua đều vì hết bom khi còn một tháp đứng (8–41 %), không lượt nào đè nhà xanh.
Các mức đã đo cùng bố cục: chân tháp 3.2, nhà cổng 3.0 cho 12/18 (quá dễ); **3.6 và 3.4 cho 6/18 (bản này)**.

## 6. Tự phá
- Một quả một chân: 0 %. Dò 95 cách đặt 10 quả (1/3 số bom) trong một đợt: cao nhất 30.2 %, 0 cách thắng. Nửa số bom (15 quả) rải ngẫu nhiên 40 cách: 0 %.
- Cắt hai chân mặt z− của tháp A, hoặc mặt x− của tháp B: tháp đè nhà xanh, thua. Đây là bài học, thấy được trước khi bắn.
- Phần sót chỉ còn nhà cổng, đứng ở mép phải, góc nào cũng bắn tới.

## 7. Rủi ro khi sang Unity
- Nhà xanh: L47 từng phải bỏ nhà xanh vì mảnh văng trên Unity. Đo OOPS 10 lượt chơi đúng trước khi giữ; trúng từ 1 lượt thì bỏ nhà xanh, màn vẫn đủ bài ngắm hướng.
- Tháp mảnh 6.6 m cao 62 m: kiểm đứng yên 10 giây và hướng ngã lệch; nếu tháp xoay khi ngã thì thêm `shove 7, shoveAll 1`.
- Nếu Unity khó hơn web: hạ `pierTnt` chân tháp về 3.2 (ba quả; web 12/18) trước, không thêm bom.
- Chân nhà cổng ngắn và dày dễ vụn tại chỗ trên PhysX (bài học L45–L48).

## 8. Gợi ý art
1. Hai tháp canh đá thời xưa: khối đá góc xen kẽ sáng sẫm, cửa sổ hẹp, tầng chuông vòm sáng đèn vàng, mái chóp dốc; một mái ngói hồng, một mái đồng rêu để phân biệt.
2. Nhà xanh muốn mang dáng nhà nguyện: cần hình mới trên nền kiểu bảo vệ có sẵn (engine chỉ có trường học và bệnh viện). Đây là đề nghị art, chưa làm trong bản web.
3. Nhà cổng đá nặng, mái bốn dốc, chân to ốp đá sẫm cho thấy phải dồn bom. Không chữ.
