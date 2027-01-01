# Màn 72 · Observatory Hall · phiếu (U-301, lô L71–L80)

Bậc **Thường (N)**. Bài **L4**: phá trên, gỡ dưới. Slot 72. Kiểu nhà mới trong `lv/K72-obs.js`: `g7uObsBase72` (khối đế bát giác), `g7uObsHall72` (hành lang kính + tháp vòm), `g7uObsWing72` (toà phụ). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **CẦN ĐO LẠI (tạm dừng 01/01 12:50).** Số trong phiếu đạt dải theo cách đo cũ (mỗi lần BLAST hồi đầy độ bền). Cách mới giữ vết nứt giữa các đợt như Unity, màn thường dễ hơn; chưa đo lại nên chưa tính là đạt. Bước kế tiếp: `lv.sh 72 blind 4`; lệch dải thì siết kết cấu, tối đa 3 vòng. Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Đài quan sát cao 60 m: tháp tám cạnh đội vòm đồng xanh có kính viễn vọng, đứng trên khối đế đá tám trụ rất to; giữa đế và tháp là một vòng hành lang kính trụ mảnh viền vàng. Hai toà phụ mái vòm nhỏ ở hai bên |
| Thử đầu tiên | Bắn chân khối đế. Trụ đế dày, mỗi trụ cần 2–3 quả, bắn rải thì đế gần như không đổi |
| Vì sao chưa được | Chỗ yếu không ở dưới đất mà ở vòng kính trên cao: trụ hành lang mảnh bằng nửa trụ đế |
| Khoảnh khắc đã mắt | Cắt hành lang về phía toà phụ A: cả tháp 47 m trượt khỏi đế, ngã đè A; đế còn trơ lại như cái bục trống |
| Vì sao có thể chưa xong | Hạ tháp và hai toà phụ xong mới được 79–84 %; phải gỡ thêm khối đế |
| `ftip` (thua) | **Break the thin ring first.** (5 từ) |
| `dud` | "Look higher. Find the thin ring." |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Tháp ở góc sau, hai toà phụ nằm đúng hai hướng tháp có thể ngã (x+ và z+), nhìn từ góc mở là bố cục đối xứng hai bên.
| Toà | x, z | Mặt bằng | Cao |
|---|---|---|---|
| P (đế bát giác, 8 trụ 1.6 m) | −5.5, −5.5 | bán kính 5.8 m | 0–8 m |
| T (hành lang 5 m + 7 tầng + vòm) | −5.5, −5.5 | bán kính 5.4 m | 8–60.1 m |
| A (toà phụ) | 10, −5.5 | 6.4 × 6.4 m | 18.4 m |
| B (toà phụ) | −5.5, 10 | 6.4 × 6.4 m | 18.4 m |
Góc xa nhất 16.8 m. Khác màn bên: L71 là phố chữ U mười nhà thấp, L73 là ngõ sáu nhà máy với dây thùng đỏ.

## 3. Vật liệu và bảng màu
Bê tông ốp đá kem `#E7DDC8` / `#C9BCA2`, tường `#F3EBDC`, vòm đồng xanh `#4E9A8C`, viền vàng `#E8B23A`, kính ngọc.
Chịu lực: trụ hành lang 1.05 m, `pierTnt 0.7` (một quả đặt giữa hai trụ làm vỡ cả hai), luật `stiff-tip` cần mất hai trụ cạnh nhau; trụ đế 1.6 m `pierTnt 2`, không có luật sập dây chuyền (`none`); toà phụ `weak-tip`, `pierTnt 1.2`.

## 4. Lời giải mẫu (19 TNT, bốn lượt)
1. Hành lang mặt x+: 2 + 2 quả vào hai trụ cạnh nhau. Tháp ngã x+ đè A.
2. Toà B: 3 quả vào trụ góc trước.
3. Khối đế mặt x+: 3 + 3 quả.
4. Khối đế: 3 + 3 quả vào hai trụ còn lại gần nhất, sàn đế sập.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 197 | 358 | 26 | 0 gãy, trôi 0.045 m | 62.3 → 78.9 → 81.1 → 94.3 % (4 + 3 + 6 + 6 = 19 TNT) | 4/6 (TB 17.2 TNT) | 6/6 (TB 21.7 TNT) | 6/6 (TB 20.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **16/18 = 89 %** (dải Thường 70–90 %), dùng trung bình 76 % số TNT, một lượt thắng ngay đợt đầu. Hai lượt thua của vai mới dừng ở 84–85 %: còn đúng khối đế, mỗi chỗ chỉ đặt một quả nên trụ đế không vỡ.

## 6. Tự phá
- Một quả vào trụ hành lang: 0.6 %. Dồn 12 quả vào một chỗ trên hành lang: tháp ngã, được 62–72 %, chưa thắng.
- Vai thường đánh thẳng vào trụ đế cũng hạ được tháp (đế sập kéo tháp theo) với 9–11 TNT: có hai đường giải, đường "nhìn lên cao" rẻ hơn.
- Phần sót là khối đế cao 8 m: trống bốn phía, góc nào cũng bắn tới. Không có toà xanh.

## 7. Rủi ro khi sang Unity
- Luật nền chạy ở tầng của tháp (sàn 1), không ở mặt đất: cần kiểm importer giữ đúng nhóm luật của `T` và tháp đứng yên trên đế 10 giây.
- Hành lang mảnh giữa hai khối nặng giống tầng chuyển của L40 (từng không ổn trên PhysX). Nếu lung lay: tăng trụ hành lang 1.05 lên 1.2 m, giữ `pierTnt`.
- Nếu tháp vỡ tại chỗ thay vì ngã: thêm `shove 7, shoveAll 1` cho `T`.

## 8. Gợi ý art
1. Đài quan sát đá kem, vòm đồng xanh có khe mở và ống kính vàng hướng về người chơi; đế đá thô khối lớn, tương phản rõ với vòng kính mảnh sáng đèn.
2. Vòng hành lang là điểm sáng nhất màn: kính ngọc, nẹp vàng, đèn bên trong, để người chơi tự nhận ra chỗ mảnh.
3. Hai toà phụ cùng bộ vật liệu, vòm nhỏ; nền sân tròn lát đá hình mặt trời, không chữ.
