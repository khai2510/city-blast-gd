# Màn 53 · Mill Lofts · phiếu (U-301, lô L51–L60; bản làm lại 01/01 trưa)

Bậc **Thường (N)**. Bài **L2 đổ chùm**. Slot 53. Kiểu nhà mới `g7uMill53` (file `lv/K53-mill.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Bản này chưa thử trên Unity.
Vì sao làm lại: bản đầu (tháp ở xưởng ngoài cùng, ngã qua cả hai xưởng kia) trên Unity chơi mù thắng 30/30 và lời giải thắng ngay đợt 1 với 4 quả. Bản này đặt tháp ở **xưởng giữa**: tháp ngã bên nào thì đè một xưởng bên đó, xưởng còn lại phải trả bằng đợt thứ hai. Trụ dày lên thấy rõ, số bom tăng từ 28 lên 30.
Bản đầu trên Unity (build 01/01 10:3x): CHƯA vào game, bot mù 30/30 trên dải Thường 7–9/10 (§9); JSON xuất thử cất ở `/tmp/u301b/L53/parked/`.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Ba xưởng gạch cũ xếp bậc thang. Xưởng giữa mọc lên một tháp căn hộ 60 m; xưởng trái thấp, xưởng phải cao hơn một tầng, cả hai mái răng cưa |
| Thử đầu tiên | Đánh mặt đang lộ ra của tháp |
| Vì sao chưa được | Tháp ngã và đè nát một xưởng, rất đã, nhưng xưởng bên kia còn nguyên (≈ 60–70 %) |
| Cách hay | Đánh mặt khuất của tháp cho nó đè xưởng trái, để dành hơn nửa số bom cho hai trụ cạnh nhau của xưởng phải |
| Khoảnh khắc đã mắt | Tháp nằm ngang qua cả một xưởng, mái răng cưa nát theo hàng |
| `ftip` (thua) | **Save TNT for the last mill.** (6 từ) |
| `dud` | "One of them can take another!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| A xưởng giữa có tháp | 0, 0 | 5.8 × 13 m, tháp 5.8 × 6.2 m ở đầu z+ | 60.4 m |
| B xưởng trái | −10.9, 3.6 | 5.8 × 13 m | 18.9 m |
| C xưởng phải | 10.9, −3.6 | 5.8 × 13 m | 23.6 m |
Khe giữa các xưởng 5.1 m. Mỗi xưởng lùi 3.6 m nên một đầu của mỗi mặt trong vẫn lộ ra ở góc mở. Góc xa nhất 17.8 m (bãi bán kính 19 m). Khối lượng: A 55 %, C 25 %, B 20 %. Chỉ còn sót: A = 27 %, C = 69 %, B = 75 %.
Khác màn bên: vị trí 52 là chữ L có tháp ở góc gần; vị trí 54 là tháp chân thép cạnh nhà thấp mặt đặc mặt rỗng (Steel Exchange).

## 3. Vật liệu và bảng màu
Gạch `#A94E38`, trụ tường `#7D3628`, vòm cửa `#C26B4E`, nẹp đá `#D9CDB6`, tầng trệt xưởng A bê tông `#B7B3AB`, mái tôn `#525B60`, kính mái `#8FB4B8`, cửa kho `#3E6A62`, cửa sổ sáng `#FFC466`.
Chịu lực (mỗi xưởng 6 trụ, mất hai trụ cạnh nhau mới đổ): A trụ bê tông **2.0 m**, 3 quả một trụ (`stiff-tip reach 1.55`, `pierTnt 3.2`, `shove 5`, `shoveAll 1`); C trụ gạch 1.7 m, 3 quả một trụ (`reach 1.45`, `pierTnt 2.7`); B trụ gạch 1.5 m, 2 quả một trụ (`reach 1.45`, `pierTnt 2.3`). Trụ càng to càng cần nhiều bom.

## 4. Lời giải mẫu
Đợt 1: 3 + 3 quả ở hai trụ cạnh nhau của mặt x− xưởng A (phía đầu có tháp): tháp ngã qua B. Đợt 2: 3 + 3 quả ở hai trụ mặt x+ của C. Hết 12 trong 30 quả; đợt 1 không đủ thắng.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 183 | 432 | 30 | 0 gãy, trôi 0.007 m | 60.9 → 88.2 % | 11/12 (TB 28.5 TNT) | 7/12 (TB 27.5 TNT) | 11/12 (TB 16.8 TNT) |
Chơi mù có độ lệch tay, 36 lượt: **29/36 = 81 %** (dải Thường 70–90 %). Thắng ngay đợt 1: 8/36. Ván thua kết thúc trong khoảng 70–84 %: 3/7.
Điểm cuối từng ván: moi 97, 88, 93, 90, 92, 99, 95, 30, 93, 91, 92, 90 · thuong 8, 70, 87, 93, 60, 85, 75, 86, 86, 94, 93, 70 · gioi 90, 93, 87, 87, 87, 64, 99, 87, 87, 87, 87, 87.
Chạy thử với luật nổ của Unity (chồng N quả: sát thương × N, bán kính × N^0.34; tay không lệch), 6 lượt: thắng 6/6, trung bình moi 27 quả, thuong 24 quả, gioi 12 quả (gioi thắng ngay đợt 1 với 91 %). Lời giải mẫu thì không thắng ở đợt 1.
36 lượt này gồm cả 18 lượt đầu (14/18). Điểm cần để ý: vai giỏi thắng ngay đợt 1 ở 8/12 lượt, lúc đó đã dùng 12 trên 30 quả (40 %), chia ba chồng bốn quả, đánh từ phía sau.

## 6. Tự phá
- Dồn cả 30 TNT vào tường xưởng A: 0.5 %. Một trụ bị dồn hết bom thì không đổ (phải mất hai trụ cạnh nhau).
- Tháp ngã bên nào cũng được một xưởng, nên không có cú đánh nào "phí" hẳn; khác nhau ở chỗ phần còn lại đắt hay rẻ.
- Không hạ tháp mà chỉ hạ hai xưởng: khoảng 28 % (tính từ khối lượng).
- Không toà xanh. Sau khi tháp nằm xuống, chân xưởng còn lại vẫn chạm được từ phía ngoài.

## 7. Rủi ro khi sang Unity
- Chơi mù trên Unity không lệch tay. Nếu vẫn thắng trên 9/10: tăng trụ C lên 2 m, `pierTnt 3.3`. Không tăng A: tháp là phần thưởng, phải đổ được.
- Kiểm tháp ngã hẳn sang hai bên (không dọc theo nhà) và mảnh không văng quá xưởng bên kia.
- `reach` × khe ngang phải lớn hơn khoảng cách hai trụ dọc mặt dài (A 5.55 m, B 5.75 m, C 5.65 m). Bản thử để bằng nhau là tháp không đổ (3.5 %).
- Xưởng bị đè phải có trụ vừa phải: bản thử trụ 2.3 m (`pierTnt 3.9`) thì tháp đè xong vẫn còn hai tầng dưới đứng nguyên, lời giải chỉ được 79 %.

## 8. Gợi ý art
1. Khu xưởng dệt cũ thành căn hộ: gạch đỏ sậm, cửa sổ vòm nhiều ô, trụ tường nổi; tầng trệt của tháp là bê tông thô.
2. Trụ tháp to và thô nhất, rồi tới xưởng phải, rồi xưởng trái: người chơi nhìn là biết chỗ nào cần dồn.
3. Sân bốc hàng lát đá, bậc dỡ hàng và mái che sắt ở các cửa kho; không vật cao giữa ba xưởng.

## 9. Số Unity (build 01/01 10:3x, JSON xuất từ bản gộp `wt-levels`, thử ở vị trí 50; KHÔNG nộp)
- Xuất `L53.json` exit 0: 223 khối / 512 mối nối, 28 TNT.
- Đứng yên 10 s: 512 / 512. Khung 1080×1920: x 0.211–0.792, y 0.220–0.878 (đạt, mép dưới sát 0.90).
- Lời giải: **3/3 thắng ngay đợt 1 chỉ với 4 quả ở A** (87.1 / 88.7 / 87.4 %; A 58/58, B 71–75/90, C 52–55/72). Web: 83.1 → 87.8 % qua 2 đợt.
- Bot mù `BotBench 50` 10 × 3 vai: **moi 10/10** (19.2 TNT, TB 97 %), **thuong 10/10** (15.6 TNT, **7/10 thắng đợt 1**), **gioi 10/10** (24.0 TNT). Trên dải Thường 7–9/10 → rút khỏi lượt.
- Giống L52: bot Unity (không lệch tay) thắng hết, bot web `NOISE=1` 16/18. Chờ Lead chọn thước đo (NEEDS_REVIEW 10:3x).
