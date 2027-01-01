# Màn 80 · Iron Parliament · phiếu (U-301, lô L71–L80)

Bậc **Boss (B)**. Bài **L6 + L2**: dồn bom chỗ cứng, đổ chùm. Slot 80. Kiểu nhà mới trong `lv/K80-iron.js`: `g7uParlTower80` (tháp gân sắt), `g7uParlWing80` (cánh đá trên chân thép), `g7uParlBlock80` (nửa khối dài, hai gian). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CẦN ĐO LẠI (tạm dừng 01/01 12:50).** Số trong phiếu đạt dải theo cách đo cũ (mỗi lần BLAST hồi đầy độ bền). Cách mới giữ vết nứt giữa các đợt như Unity, màn thường dễ hơn; chưa đo lại nên chưa tính là đạt. Bước kế tiếp: `lv.sh 80 blind 4`; lệch dải thì siết kết cấu, tối đa 3 vòng. Lưu ý (số cũ): chỉ 4 trong 12 lượt thua dừng ở 70–84 %, phần lớn thua sớm hơn (56–69 %). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một cung nghị viện mặt bằng chữ E: khối dài phía sau, tháp gân sắt 66 m giữa sân, hai cánh đá mái vòm kính đặt trên chân thép ở hai đầu |
| Thử đầu tiên | Hạ tháp: hai chân đá cạnh nhau là tháp đổ |
| Vì sao chưa được | Tháp nằm xuống mới được hơn nửa điểm (54 %): cả khối dài phía sau vẫn đứng, cánh trái đứng trên chân thép, mỗi chân phải hai quả |
| Khoảnh khắc đã mắt | Tháp sắt 66 m ngã ngang sân, bổ vào mái vòm kính của cánh phải; rồi cánh trái quỵ ra trước khi mất hai chân thép cạnh nhau; cuối cùng hai nửa khối dài ngã ra sau cùng lúc |
| Vì sao thua sát | Tháp và hai cánh xong mà còn một nửa khối dài đứng thì dừng ở khoảng 69–79 % |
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
Chịu lực: bốn chân tháp bê tông 2 m `pierTnt 1.3`, `stiff-tip`, `reach 1.5`, `shove 4`; chân cánh bằng thép thật của game (mỗi chân 2 quả), `stiff-tip`, `reach 1.45`: mất hai chân cạnh nhau là cánh ngã; hai nửa khối dài trụ đá 1.7 m có đai, `weak-tip`, `pierTnt 2`: dồn đủ bom vào một trụ là nửa đó ngã.

## 4. Lời giải mẫu (14 TNT)
1. Tháp mặt x+: 2 + 2 quả vào hai chân phải. Tháp ngã sang phải, đè cánh phải (55–64 % cánh đó): 53.9 %.
2. Cánh trái mặt z+: 2 + 2 quả vào hai chân thép phía trước. Cánh ngã ra trước: 66.2 %.
3. Xoay ra sau lưng: 3 quả vào trụ giữa của mỗi nửa khối dài. Hai nửa ngã ra sau: 87.6 %.
Cách khác: bắn khối dài từ mặt trước, nhưng nửa trái chỉ ngã được khi cánh trái đã xuống (cánh còn đứng thì nó tựa vào).

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 139 | 290 | 36 | 0 gãy, trôi 0.004 m | 53.9 → 66.2 → 87.6 % (4 + 4 + 6) | 1/6 (TB 34.7 TNT, điểm TB 67 %) | 2/6 (TB 36.0 TNT, điểm TB 79 %) | 3/6 (TB 35.5 TNT, điểm TB 79 %) |
Chơi mù có độ lệch tay, 18 lượt: **6/18 = 33 %** (dải Boss 30–50 %).

## 6. Tự phá
- Một quả một chân tháp: 0.9 %. Bốn quả đúng chỗ: 53.9 %. Không ai thắng trong đợt đầu.
- Dồn hết bom vào tháp: tháp đổ nhưng còn ba toà, dừng ở khoảng 54 %.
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
