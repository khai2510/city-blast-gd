# Màn 72 · Observatory Hall · phiếu (U-301, lô L71–L80)

Bậc **Thường (N)**. Bài **L4**: phá trên, gỡ dưới. Slot file 72. Kiểu nhà mới trong `lv/K72-obs.js`: `g7uObsBase72` (khối đế bát giác), `g7uObsHall72` (hành lang kính + tháp vòm), `g7uObsWing72` (toà phụ). Không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 72** (nhịp khó 01/01 trưa: 72 là Thường, không đổi chỗ).
**ĐẠT trên web (02/01):** chơi mù 16/18 = 89 % (dải 70–90 %, sát mép trên), không còn lối thắng rẻ. Đo với vết nứt giữ giữa các đợt và vai mới biết xoay như BotBench. Chưa thử trên Unity.
Đổi so với bản 17/18, không bớt bom: trụ hành lang cần ba quả (`pierTnt` 1.8 → 2.6); khối đế to hơn (trụ 1.6 → 1.75 m, sàn mái 0.5 → 0.7 m) nên nặng 16.8 % số điểm thay vì 15.1 %: hạ tháp và hai toà phụ mà bỏ khối đế thì dừng ở khoảng 82 %. Đổi lại trụ đế chỉ cần hai quả.
Sửa lỗi dựng (01/01 chiều): ở bản cũ, khoảng 40 mối nối của tháp đã gãy lúc vừa vào màn, trước khi người chơi bắn; `check` không báo vì nó chỉ đếm từ sau lúc đó. Lý do là sàn bát giác ghép ba mảnh, mảnh bên chỉ tựa một cặp trụ nên bị xoay. Nay mỗi sàn là hai dải bắt chéo chồng lên nhau, dải nào cũng có trụ ở cả hai đầu: 0 mối gãy lúc vào màn.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Đài quan sát cao 60 m: tháp tám cạnh đội vòm đồng xanh có kính viễn vọng, đứng trên khối đế đá tám trụ rất to; giữa đế và tháp là một vòng hành lang kính trụ mảnh viền vàng. Hai toà phụ mái vòm nhỏ ở hai bên |
| Thử đầu tiên | Bắn chân khối đế hoặc rải mỗi trụ một quả. Góc đá của hai toà phụ cần ba quả một chỗ, trụ đế hai quả, bắn rải thì gần như không đổi |
| Vì sao chưa được | Chỗ yếu không ở dưới đất mà ở vòng kính trên cao: trụ hành lang mảnh bằng nửa trụ đế |
| Khoảnh khắc đã mắt | Cắt hành lang về phía toà phụ A: cả tháp 53 m trượt khỏi đế, ngã đè A; đế còn trơ lại như cái bục trống |
| Vì sao có thể chưa xong | Tháp ngã xong mới được 62–69 %. Toà phụ không bị đè phải dồn ba quả vào đúng một góc đá, và thường phải gỡ thêm vài trụ đế |
| `ftip` (thua) | **Break the thin ring first.** (5 từ) |
| `dud` | "Look higher. Find the thin ring." |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Tháp ở góc sau, hai toà phụ nằm đúng hai hướng tháp có thể ngã (x+ và z+), nhìn từ góc mở là bố cục đối xứng hai bên.
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| P (đế bát giác, 8 trụ 1.75 m) | −5.5, −5.5 | bán kính 5.8 m | 0–7 m |
| T (hành lang 5 m + 7 tầng + vòm) | −5.5, −5.5 | bán kính 5.4 m | 7–60.2 m |
| A (toà phụ) | 10, −5.5 | 6.4 × 6.4 m | 18.4 m |
| B (toà phụ) | −5.5, 10 | 6.4 × 6.4 m | 18.4 m |
Góc xa nhất 16.8 m. Khác màn bên: L71 là phố chữ U mười nhà thấp, L73 là ngõ sáu nhà máy với dây thùng đỏ.

## 3. Vật liệu và bảng màu
Bê tông ốp đá kem `#E7DDC8` / `#C9BCA2`, tường `#F3EBDC`, vòm đồng xanh `#4E9A8C`, viền vàng `#E8B23A`, kính ngọc.
Chịu lực: trụ hành lang 1.15 m, `pierTnt 2.6` (ba quả một trụ), luật `stiff-tip` cần mất hai trụ cạnh nhau; trụ đế 1.75 m `pierTnt 2.2` (hai quả), không có luật sập dây chuyền (`none`); toà phụ bốn góc tầng trệt 1.5 m xây đá khối như khối đế, `weak-tip`, `pierTnt 2.6` (ba quả vào một góc là ngã).

## 4. Lời giải mẫu (20 TNT, hai lượt)
1. Hành lang mặt x+: 3 + 3 quả vào hai trụ cạnh nhau. Tháp ngã x+: 54.6 %.
2. Hai toà phụ: A mặt z+ 3 quả, B mặt x+ 3 quả vào góc đá trước. Khối đế: mặt x+ 2 + 2 quả, mặt z+ 2 + 2 quả: 86 %.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 188 | 380 | 26 | 0 gãy, trôi 0.047 m | 54.6 → 86 % (6 + 14) | 4/6 (TB 21.7 TNT) | 6/6 (TB 23.5 TNT) | 6/6 (TB 25 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %). Hai lượt thua đều của vai mới: 25 % (tháp chưa ngã) và 82.5 % (còn khối đế). Không ai thắng trong đợt đầu.

## 6. Tự phá
- Một quả vào trụ hành lang: dưới 1 %. Dồn bom lên hành lang ở lượt đầu: tháp ngã, được 55–75 %, chưa thắng.
- **Lối rẻ:** toà phụ A ngã vào trong kéo đổ cả tháp (4 quả được 64–71 %), thêm toà B 3 quả là hết phần trên. Trước đây 7 quả như vậy thắng 86 %; nay dừng ở 80–82.8 % (83 cách đặt 7–8 quả, 0 cách thắng). Nửa số bom (13 quả) rải ngẫu nhiên 40 cách: cao nhất 71.6 %, 0 cách thắng.
- Đánh thẳng vào trụ đế cũng hạ được tháp (đế sập kéo tháp theo): có hai đường giải, đường "nhìn lên cao" cho điểm sớm hơn.
- Phần sót là khối đế cao 7 m: trống bốn phía, góc nào cũng bắn tới. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- Luật nền chạy ở tầng của tháp (sàn 1), không ở mặt đất: cần kiểm importer giữ đúng nhóm luật của `T` và tháp đứng yên trên đế 10 giây.
- Hành lang mảnh giữa hai khối nặng giống tầng chuyển của L40 (từng không ổn trên PhysX). Nếu lung lay: tăng trụ hành lang 1.15 lên 1.3 m, giữ `pierTnt`. Đếm cả mối gãy lúc vào màn, không chỉ sau khi đứng yên.
- Đỉnh tháp nghiêng 5 cm khi đứng yên trên web, sát ngưỡng 0.05 m của `check`.
- Trụ hành lang mảnh cần ba quả, trụ đế to chỉ cần hai quả: ngược với cảm giác "mảnh là yếu". Nếu người chơi thấy lạ thì đổi trụ đế về `pierTnt` 2.6 và đo lại.
- Vạch thắng hở 2 điểm: nếu trên Unity mảnh đế vỡ nhiều hơn, lối 7 quả có thể thắng lại. Đo lối này trước.
- Nếu tháp vỡ tại chỗ thay vì ngã: thêm `shove 7, shoveAll 1` cho `T`.

## 8. Gợi ý art
1. Đài quan sát đá kem, vòm đồng xanh có khe mở và ống kính vàng hướng về người chơi; đế đá thô khối lớn, tương phản rõ với vòng kính mảnh sáng đèn.
2. Vòng hành lang là điểm sáng nhất màn: kính ngọc, nẹp vàng, đèn bên trong, để người chơi tự nhận ra chỗ mảnh.
3. Hai toà phụ cùng bộ vật liệu, vòm nhỏ; nền sân tròn lát đá hình mặt trời, không chữ.

## 9. Số Unity (build 02/01 04:5x–05:5x, JSON xưởng trùng byte, `play.cs` / `m6phys.cs`; KHÔNG nộp, gỡ trong lượt, số đủ ở `unity/.loop/reports/build-20270102-u301-L71-L99.md`)
- Vị trí 54, commit màn `1ef1bce2`. Khung 1320×2868 (lúc mở màn của các lượt thử) x 0.180–0.820, y 0.256–0.854.
- **Lối rẻ thắng đợt 1 (một đợt):** `cheap8` (8/26) **WIN 86.3 %**, `cheap7a` (7/26) **WIN 85.3 %**, `cheap7b` (7/26) **WIN 86.4 %** (web 90.2 / 84.4 / 84.2). Cả ba: A 28/28, B 28/28, T 115/115, P 0–3/14. Đúng rủi ro §7 ("lối 7 quả có thể thắng lại"): vạch hở 2 điểm trên web, Unity vỡ thêm 1–2 điểm.
- Lời giải cắt ≤ 1/3: `Yw6` LOSE 65.9 %, `Yw8` LOSE 66.4 %. Không chạy tiếp (lời giải, bot mù, m6phys) vì đã trượt.
- Gợi ý: lối A + B kéo tháp phải dừng dưới 85 % với ≤ 8 quả trên Unity với khoảng an toàn ≥ 5 điểm (web hiện 80–82.8 % là chưa đủ).
