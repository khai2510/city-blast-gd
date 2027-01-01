# Màn 72 · Observatory Hall · phiếu (U-301, lô L71–L80)

Bậc **Thường (N)**. Bài **L4**: phá trên, gỡ dưới. Slot file 72. Kiểu nhà mới trong `lv/K72-obs.js`: `g7uObsBase72` (khối đế bát giác), `g7uObsHall72` (hành lang kính + tháp vòm), `g7uObsWing72` (toà phụ). Không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 72** (nhịp khó 01/01 trưa: 72 là Thường, không đổi chỗ).
**CHƯA ĐẠT: 17/18 = 94 %, dễ hơn dải Thường (70–90 %) đúng một lượt.** Đo 01/01 chiều với vết nứt giữ nguyên giữa các đợt như Unity. Mọi cổng kiểm khác đạt, vai giỏi không kém vai mới. Chưa thử trên Unity.
Bản cũ đo lại được 18/18 (quá dễ) nên đã siết kết cấu, không bớt bom: góc tầng trệt hai toà phụ dày 1.5 m xây đá khối, trụ đế và trụ hành lang chắc thêm, khối đế thấp lại 1 m. Đã thử 13 biến thể sau 11:35, vượt mức ba vòng, nên dừng ở đây.
Bước kế tiếp, chưa thử: trụ hành lang `pierTnt` 1.8 → 2.6 (ba quả một trụ) và dày 1.15 → 1.25 m; lời giải mẫu 3 + 3 quả vẫn đúng.
Sửa lỗi dựng (01/01 chiều): ở bản cũ, khoảng 40 mối nối của tháp đã gãy lúc vừa vào màn, trước khi người chơi bắn; `check` không báo vì nó chỉ đếm từ sau lúc đó. Lý do là sàn bát giác ghép ba mảnh, mảnh bên chỉ tựa một cặp trụ nên bị xoay. Nay mỗi sàn là hai dải bắt chéo chồng lên nhau, dải nào cũng có trụ ở cả hai đầu: 0 mối gãy lúc vào màn.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Đài quan sát cao 60 m: tháp tám cạnh đội vòm đồng xanh có kính viễn vọng, đứng trên khối đế đá tám trụ rất to; giữa đế và tháp là một vòng hành lang kính trụ mảnh viền vàng. Hai toà phụ mái vòm nhỏ ở hai bên |
| Thử đầu tiên | Bắn chân khối đế hoặc rải mỗi trụ một quả. Trụ đế và góc đá của hai toà phụ cần ba quả một chỗ, bắn rải thì gần như không đổi |
| Vì sao chưa được | Chỗ yếu không ở dưới đất mà ở vòng kính trên cao: trụ hành lang mảnh bằng nửa trụ đế |
| Khoảnh khắc đã mắt | Cắt hành lang về phía toà phụ A: cả tháp 53 m trượt khỏi đế, ngã đè A; đế còn trơ lại như cái bục trống |
| Vì sao có thể chưa xong | Tháp ngã xong mới được 62–69 %. Toà phụ không bị đè phải dồn ba quả vào đúng một góc đá, và thường phải gỡ thêm vài trụ đế |
| `ftip` (thua) | **Break the thin ring first.** (5 từ) |
| `dud` | "Look higher. Find the thin ring." |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Tháp ở góc sau, hai toà phụ nằm đúng hai hướng tháp có thể ngã (x+ và z+), nhìn từ góc mở là bố cục đối xứng hai bên.
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| P (đế bát giác, 8 trụ 1.6 m) | −5.5, −5.5 | bán kính 5.8 m | 0–7 m |
| T (hành lang 5 m + 7 tầng + vòm) | −5.5, −5.5 | bán kính 5.4 m | 7–60.2 m |
| A (toà phụ) | 10, −5.5 | 6.4 × 6.4 m | 18.4 m |
| B (toà phụ) | −5.5, 10 | 6.4 × 6.4 m | 18.4 m |
Góc xa nhất 16.8 m. Khác màn bên: L71 là phố chữ U mười nhà thấp, L73 là ngõ sáu nhà máy với dây thùng đỏ.

## 3. Vật liệu và bảng màu
Bê tông ốp đá kem `#E7DDC8` / `#C9BCA2`, tường `#F3EBDC`, vòm đồng xanh `#4E9A8C`, viền vàng `#E8B23A`, kính ngọc.
Chịu lực: trụ hành lang 1.15 m, `pierTnt 1.8` (hai quả một trụ), luật `stiff-tip` cần mất hai trụ cạnh nhau; trụ đế 1.6 m `pierTnt 2.6` (ba quả), không có luật sập dây chuyền (`none`); toà phụ bốn góc tầng trệt 1.5 m xây đá khối như khối đế, `weak-tip`, `pierTnt 2.6` (ba quả vào một góc là ngã).

## 4. Lời giải mẫu (18 TNT, hai lượt)
1. Hành lang mặt x+: 3 + 3 quả vào hai trụ cạnh nhau. Tháp ngã x+ về phía A.
2. Hai toà phụ: A mặt z+ 3 quả, B mặt x+ 3 quả vào góc đá trước. Khối đế mặt x+: 3 + 3 quả.
Đường khác: phá hai trụ đế mặt x+ trước (2 %, tháp chưa ngã), rồi hai trụ đế mặt z+ cùng hai toà phụ: 90 %, cũng 18 TNT.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 188 | 386 | 26 | 0 gãy (kể cả lúc vào màn), trôi 0.050 m | 68.9 → 90.5 % (6 + 12) | 5/6 (TB 23.5 TNT) | 6/6 (TB 22.5 TNT) | 6/6 (TB 24.0 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **17/18 = 94 %** (dải Thường 70–90 %). Lượt thua duy nhất (vai mới, 24 %) là rải mỗi trụ một quả nên tháp chưa ngã. Không ai thắng trong đợt đầu.

## 6. Tự phá
- Một quả vào trụ hành lang: dưới 1 %. Dồn bom lên hành lang ở lượt đầu: tháp ngã, được 62–69 %, chưa thắng.
- Đánh thẳng vào trụ đế cũng hạ được tháp (đế sập kéo tháp theo): có hai đường giải, đường "nhìn lên cao" cho điểm sớm hơn.
- Phần sót là khối đế cao 7 m: trống bốn phía, góc nào cũng bắn tới. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- Luật nền chạy ở tầng của tháp (sàn 1), không ở mặt đất: cần kiểm importer giữ đúng nhóm luật của `T` và tháp đứng yên trên đế 10 giây.
- Hành lang mảnh giữa hai khối nặng giống tầng chuyển của L40 (từng không ổn trên PhysX). Nếu lung lay: tăng trụ hành lang 1.15 lên 1.3 m, giữ `pierTnt`. Đếm cả mối gãy lúc vào màn, không chỉ sau khi đứng yên.
- Đỉnh tháp nghiêng 5 cm khi đứng yên trên web, sát ngưỡng 0.05 m của `check`.
- Nếu tháp vỡ tại chỗ thay vì ngã: thêm `shove 7, shoveAll 1` cho `T`.

## 8. Gợi ý art
1. Đài quan sát đá kem, vòm đồng xanh có khe mở và ống kính vàng hướng về người chơi; đế đá thô khối lớn, tương phản rõ với vòng kính mảnh sáng đèn.
2. Vòng hành lang là điểm sáng nhất màn: kính ngọc, nẹp vàng, đèn bên trong, để người chơi tự nhận ra chỗ mảnh.
3. Hai toà phụ cùng bộ vật liệu, vòm nhỏ; nền sân tròn lát đá hình mặt trời, không chữ.
