# Màn 53 · Mill Lofts · phiếu (U-301, lô L51–L60)

Bậc **Thường (N)**. Bài **L2 đổ chùm**. Slot 53. Kiểu nhà mới `g7uMill53` (file `lv/K53-mill.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CHƯA vào game** (build 01/01 10:3x): Unity bot mù 30/30, trên dải Thường 7–9/10 (§9). JSON xuất thử cất ở `/tmp/u301b/L53/parked/`.
Trước: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Ba xưởng gạch cũ đứng song song, mỗi xưởng lùi một bậc so với xưởng trước. Xưởng xa nhất có tháp căn hộ 62 m, hai xưởng trước mái răng cưa thấp |
| Thử đầu tiên | Đánh đầu hồi xưởng đang chìa ra, hoặc đánh xưởng gần nhất |
| Vì sao chưa được | Tháp ngã dọc theo chính nó hoặc ngã ra ngoài (≈ 57 %), hai xưởng thấp còn đứng |
| Cách hay | Đánh đầu chìa ra của mặt trong xưởng tháp: tháp nằm ngang qua cả hai xưởng kia |
| Khoảnh khắc đã mắt | Một cú đổ nối ba: tháp đè xưởng giữa, đầu tháp quét xưởng cuối, mái răng cưa nát theo hàng |
| `ftip` (thua) | **Drop the tallest across the rest.** (6 từ) |
| `dud` | "One of them can take the rest!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| A xưởng có tháp (xa nhất) | −10.9, 3.6 | 5.8 × 13 m, tháp 5.8 × 6.2 m phía sau | 61.6 m |
| B xưởng giữa | 0.6, 0 | 5.8 × 13 m | 24.2 m |
| C xưởng gần | 10.9, −3.6 | 5.8 × 13 m | 19.0 m |
Mỗi xưởng lùi 3.6 m: nhờ vậy đầu z+ của mặt trong xưởng A lộ ra ở góc mở. Khe 5.7 m và 4.5 m. Góc xa nhất 17.8 m (bãi bán kính 19 m). Khối lượng: A 55 %, B 25 %, C 20 %. Chỉ còn sót: A = 27 %, B = 69 %, C = 76 %.
Khác màn bên: L52 là chữ L có tháp ở góc gần; L54 là hai tháp đôi đối xứng.

## 3. Vật liệu và bảng màu
Gạch `#A94E38`, trụ tường `#7D3628`, vòm cửa `#C26B4E`, nẹp đá `#D9CDB6`, tầng trệt xưởng A bê tông `#B7B3AB`, mái tôn `#525B60`, kính mái `#8FB4B8`, cửa kho `#3E6A62`, cửa sổ sáng `#FFC466`.
Chịu lực: xưởng A trụ bê tông 1.7 m (`stiff-tip reach 1.25`, `pierTnt 1.42`, `shove 5`, `shoveAll 1`); B và C trụ gạch 1.25 m (`pierTnt 1.6`, `shove 1.5`).

## 4. Lời giải mẫu
Đợt 1: 2 + 2 quả ở hai trụ đầu z+ của mặt trong xưởng A. Đợt 2: 2 quả mỗi trụ ở hai trụ giữa của B và C nếu còn đứng.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 223 | 512 | 28 | 0 gãy, trôi 0.007 m | 83.1 → 87.8 % | 5/6 (TB 18.3 TNT) | 6/6 (TB 18.8 TNT) | 5/6 (TB 27 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %). Ván thua kết thúc trong khoảng 70–84 %: 1/2. Chỉ riêng đợt 1 (4 quả đúng chỗ) đã được 83 %, nên đợt 2 chỉ là dọn nốt.

## 6. Tự phá
- Dồn cả 28 TNT vào tường xưởng A: 1 %. Một trụ bị dồn hết bom thì không đổ (phải mất hai trụ cạnh nhau).
- Đánh lưng xưởng A (mặt khuất): tháp ngã ra ngoài, ≈ 57 %, còn hơn 20 TNT để sửa.
- Không toà xanh. Sau khi tháp nằm xuống, chân B và C vẫn chạm được từ góc kia.

## 7. Rủi ro khi sang Unity
- Trên Unity máu không hồi giữa các đợt nên người bắn rải dễ thắng hơn. Nếu thắng trên 9/10: tăng `pierTnt` xưởng A lên 2.
- Tháp rơi ngang qua hai nhà: kiểm tháp không vỡ vụn ngay khi chạm B (cần còn đủ dài để quét tới C).
- Tầng trệt A có tường bê tông dài: nổ chồng ×4 có thể làm đứt mối nối tường trước trụ, kiểm đổ có đúng hướng không.

## 8. Gợi ý art
1. Khu xưởng dệt cũ thành căn hộ: gạch đỏ sậm, cửa sổ vòm nhiều ô, trụ tường nổi.
2. Mái răng cưa kính xanh nhạt ở hai xưởng thấp bắt sáng, đối với khối tháp sẫm phía sau.
3. Sân bốc hàng lát đá, bậc dỡ hàng và mái che sắt ở các cửa kho; không vật cao giữa ba xưởng.

## 9. Số Unity (build 01/01 10:3x, JSON xuất từ bản gộp `wt-levels`, thử ở vị trí 50; KHÔNG nộp)
- Xuất `L53.json` exit 0: 223 khối / 512 mối nối, 28 TNT.
- Đứng yên 10 s: 512 / 512. Khung 1080×1920: x 0.211–0.792, y 0.220–0.878 (đạt, mép dưới sát 0.90).
- Lời giải: **3/3 thắng ngay đợt 1 chỉ với 4 quả ở A** (87.1 / 88.7 / 87.4 %; A 58/58, B 71–75/90, C 52–55/72). Web: 83.1 → 87.8 % qua 2 đợt.
- Bot mù `BotBench 50` 10 × 3 vai: **moi 10/10** (19.2 TNT, TB 97 %), **thuong 10/10** (15.6 TNT, **7/10 thắng đợt 1**), **gioi 10/10** (24.0 TNT). Trên dải Thường 7–9/10 → rút khỏi lượt.
- Giống L52: bot Unity (không lệch tay) thắng hết, bot web `NOISE=1` 16/18. Chờ Lead chọn thước đo (NEEDS_REVIEW 10:3x).
