# Màn 80 · Iron Parliament · phiếu (U-301, lô L71–L80)

Bậc **Siêu khó / Boss (B)**. Bài **L6 + L2**: dồn bom chỗ cứng, đổ chùm. Slot file 80. Kiểu nhà mới trong `lv/K80-iron.js`: `g7uParlTower80` (tháp gân sắt), `g7uParlWing80` (cánh đá trên chân thép), `g7uParlBlock80` (nửa khối dài, hai gian). Không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 80** (nhịp khó 01/01 trưa: số tròn chục là Siêu khó).
**CHƯA ĐẠT: vai giỏi 2/6 thua vai mới 4/6.** Tổng 6/18 = 33 %, đúng dải (30–50 %) và khó hơn hai màn Khó trong nhóm (L74 8/18, L77 9/18), đo 01/01 chiều với vết nứt giữ nguyên giữa các đợt như Unity. Bản cũ đo lại theo cách này là 11/18 = 61 %, quá dễ. Mọi cổng kiểm khác đạt. Chưa thử trên Unity.
Lý do: chân thép hai cánh chỉ cần hai quả, vai giỏi luôn đặt bốn quả một chỗ nên phí một nửa, tới nửa khối dài cuối cùng thì hết bom (dừng ở 60–77 %). Vai mới rải đều, vết nứt cộng dồn nên không phí quả nào.
Đã hết ba vòng chỉnh sau 11:35, không vòng nào bớt bom: (1) chân tháp 2.3 m `pierTnt` 2.6; (2) chân tháp 2.5 m 3.2, khối dài 1.95 m 2.5: cả hai 9/12; (3) chân tháp 2.6 m 4.0, khối dài 2.0 m 3.0: 6/18, là bản này.
Bước kế tiếp, chưa thử: chân thép hai cánh dày thêm (0.8 → 0.95 m) và cần bốn quả một chân, để dồn bốn quả là vừa đủ.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một cung nghị viện mặt bằng chữ E: khối dài phía sau, tháp gân sắt 66 m giữa sân, hai cánh đá mái vòm kính đặt trên chân thép ở hai đầu |
| Thử đầu tiên | Hạ tháp: hai chân đá cạnh nhau là tháp đổ, mỗi chân bốn quả |
| Vì sao chưa được | Tháp nằm xuống mới được hơn nửa điểm (53 %): cả khối dài phía sau vẫn đứng, cánh trái đứng trên chân thép, mỗi chân phải hai quả |
| Khoảnh khắc đã mắt | Tháp sắt 66 m ngã ngang sân, bổ vào mái vòm kính của cánh phải; rồi cánh trái quỵ ra trước khi mất hai chân thép cạnh nhau; cuối cùng hai nửa khối dài ngã ra sau cùng lúc |
| Vì sao thua sát | Tháp và hai cánh xong mà còn một nửa khối dài đứng thì dừng ở khoảng 75–77 % |
| `ftip` (thua) | **Two charges for every steel leg.** (6 từ) |
| `dud` | "Steel legs need two each." |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| T, tháp giữa sân | 0, 3.5 | 7.2 × 7.2 m | 66 m (thân 62 m) |
| W1, cánh trái | −11.2, 0.8 | 6.0 × 8.4 m | 17.6 m |
| W2, cánh phải | 11.2, 0.8 | 6.0 × 8.4 m | 17.6 m |
| B1, B2, hai nửa khối dài | ∓6.62, −6.6 | 13.2 × 5.2 m mỗi nửa, 2 gian | 15.2 m |
Góc xa nhất 16.1 m. Khác màn bên: L79 là toà báo và hai xưởng in, L81 là mười nhà quanh quảng trường. Khác L40 (tháp cạnh hội trường và thư viện): ở đây năm khối thành một cung chữ E đối xứng, có chân thép.

## 3. Vật liệu và bảng màu
Đá kem `#E2D9C6` / `#F3EDDF`, gân sắt xanh đen `#3F4A46`, mái đồng rêu `#5E8C7C`, kính mái vòm `#7FA9A6`, chóp vàng `#D9A441`.
Chịu lực: bốn chân tháp bê tông 2.6 m `pierTnt 4` (bốn quả một chân), `stiff-tip`, `reach 1.5`, `shove 4`; chân cánh bằng thép thật của game (mỗi chân 2 quả), `stiff-tip`, `reach 1.45`: mất hai chân cạnh nhau là cánh ngã; hai nửa khối dài trụ đá 2.0 m có đai, `weak-tip`, `pierTnt 3`: dồn đủ ba quả vào một trụ là nửa đó ngã.

## 4. Lời giải mẫu (24 TNT, ba lượt)
1. Tháp mặt x+: 4 + 4 quả vào hai chân phải. Tháp ngã sang phải, đè cánh phải: 53 %.
2. Cánh trái mặt z+: 2 + 2 quả vào hai chân thép phía trước. Cánh ngã ra trước: 64.5 %.
3. Xoay ra sau lưng: 4 quả vào trụ giữa của mỗi nửa khối dài, hai nửa ngã ra sau; 2 + 2 quả vào phần còn lại của cánh phải: 96.2 %.
Lối rẻ nhất tìm được: 18 TNT, hai lượt, 88.5 % (lượt hai gộp cánh trái và 3 + 3 quả ở hai nửa khối dài).
Cách khác: bắn khối dài từ mặt trước, nhưng nửa trái chỉ ngã được khi cánh trái đã xuống (cánh còn đứng thì nó tựa vào).

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 139 | 290 | 36 | 0 gãy, trôi 0.003 m | 53.0 → 64.5 → 96.2 % (8 + 4 + 12) | 4/6 (TB 35.2 TNT, điểm TB 84 %) | 0/6 (TB 36.0 TNT, điểm TB 64 %) | 2/6 (TB 35.5 TNT, điểm TB 77 %) |
Chơi mù có độ lệch tay, 18 lượt: **6/18 = 33 %** (dải Siêu khó 30–50 %). Trong mười hai lượt thua: tám lượt dừng ở 70–81 %, bốn lượt dưới 70 %.

## 6. Tự phá
- Một quả một chân tháp: dưới 1 %. Tám quả đúng chỗ: 53 %. Không ai thắng trong hai đợt đầu.
- Dồn hết bom vào tháp: tháp đổ nhưng còn ba toà, dừng ở khoảng 53–58 %.
- Cánh trái còn đứng mà bắn mặt trước khối dài thì nửa trái tựa vào cánh, không đổ: thấy được, và là lý do phải làm theo thứ tự.
- Không có toà xanh. Phần sót (gốc cánh phải cao 11–14 m) trống mặt trước và mặt phải, bắn tới được.

## 7. Rủi ro khi sang Unity
- Chân thép: trên Unity mối nối tầng trệt dễ đứt khi nổ chồng dù chân còn nguyên. Đo riêng cánh W1: một quả một chân không được làm cả cánh sập.
- Luật sập của cánh đặt trên chân thép (`force: 1`): kiểm Unity có nhận `force` cho thép không; không nhận thì cánh chỉ sập khi mất đủ chân.
- Nửa khối dài tựa vào cánh trái: trên PhysX có thể kẹt lâu hơn; bắn từ sau lưng là lối chắc.
- Tháp ngã trúng mái vòm: mái kính là hình vẽ bám khối mái nhẹ, kiểm không để lại vòm lơ lửng.

## 8. Gợi ý art
1. Cung nghị viện sắt và đá: tháp giữa có bốn gân sắt chạy suốt, vương miện sắt hở trên đỉnh, đồng hồ không số; là màn Boss nên tháp phải nổi nhất mười màn.
2. Hai cánh mái vòm kính sáng đèn bên trong, chân thép sơn xanh đen có đinh tán lớn: nhìn là biết cứng hơn đá.
3. Khối dài đá kem, trụ to, mái đồng rêu; sân lát đá hai màu dẫn mắt vào chân tháp. Không chữ, không cờ.
