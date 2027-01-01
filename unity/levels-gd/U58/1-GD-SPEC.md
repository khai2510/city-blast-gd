# Màn 58 · Paper District · phiếu (U-301, lô L51–L60)

Bậc **Nghỉ (R)**, sau L57 Khó. Bài: không. Slot 58. Kiểu nhà mới `g7uPaper58` (file `lv/K58-paper.js`), không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | 11 nhà in gạch cao gầy ghép thành ba dãy 3 – 5 – 3, từ góc mở nhìn là ba hàng chéo đều. Các dãy thấp dần về phía người chơi nên thấy hết mái, nhà chính giữa cao hơn một tầng; mỗi nhà một biển hiệu vẽ (quyển sách, tờ giấy, giọt mực, bánh xe in) |
| Thử đầu tiên | Một quả ở chân nhà gần nhất. Cả dãy trước ngã ra đường |
| Vì sao có thể chưa xong lượt đầu | Đánh từ dãy trước thì dãy đó ngã ra chỗ trống; sót một dãy là chưa đủ điểm |
| Cách hay | Xoay máy, đặt bom ở chân trước của dãy sau cùng: nó ngã lên dãy giữa, dãy giữa ngã lên dãy trước |
| Khoảnh khắc đã mắt | Ba dãy nhà ngã nối nhau như ba kệ sách: domino cả khu phố, biển hiệu và ống khói rơi theo |
| `ftip` (thua) | **Tip one house onto the next.** (6 từ) |
| `dud` | "Slim houses tip easily!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Ba dãy song song trục z, mặt phố nhìn về +x. Nhà trong dãy ghép sát, so le 0.4 m, có gờ đá ở chỗ giáp.
| Dãy | x | z từng nhà | Cao |
|---|---|---|---|
| B dãy sau, 3 nhà | −10.8 | −5, 0, 5 | 21.6 m |
| M dãy giữa, 5 nhà | 0 | −10, −5, 0, 5, 10 | 20.1 m, nhà giữa 25.3 m |
| F dãy trước, 3 nhà | 10.8 | −5, 0, 5 | 18 m |
Mỗi nhà 4.8 × 4.8 m, đường giữa hai dãy 6 m (nhà cao hơn đường nên ngã là tới dãy bên). Góc xa nhất 15.7 m (bãi bán kính 19 m). Khối lượng: M 48 %, B 29 %, F 23 %. Chỉ còn sót: M = 31 %, B = 48 %, F = 57 %.
Khác màn bên: L57 là khối văn phòng che nhà giao dịch; L59 là văn phòng với kho thùng đỏ. Khác L51 (hai dãy nhà khung gỗ đối mặt nhau): ở đây ba dãy gạch cùng nhìn một hướng, thấp dần.

## 3. Vật liệu và bảng màu
Gạch bốn màu `#B65C44`, `#C9835A`, `#9C4B3C`, `#D3A06B`; đá `#E5D8BF`; kính `#55757E`, đèn `#FFCB7A`; giấy `#F4EBD7`; mực `#33363B`; biển đỏ `#B9493A`, xanh lá `#5E7F5A`, vàng đất `#D39A3F`.
Chịu lực: trụ gạch trệt 0.9 m vỡ với 1 TNT (`weak-tip`, `pierTnt 1`, `shove 2.5`): mất một chân là cả hàng chân phía đó gãy lần lượt, dãy nhà ngã quanh hàng chân sau. Tầng trên cứng (máu khối ×3) để ngã nguyên khối. Tường và cửa hàng tầng trệt là hình vẽ gắn vào trụ, không phải khối riêng, để không có mảng tường nào chống lại dãy đang ngã. Theo công thức nổ, một quả đặt giữa cửa hàng vẫn đủ phá trụ hai bên (146 so với máu 133).

## 4. Lời giải mẫu
3 TNT, một đợt: một quả ở chân mặt phố (x+) của mỗi dãy B, M, F. Cách ít nhất: 1 TNT ở chân mặt phố dãy B.

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 345 | 740 | 32 | 0 gãy, trôi 0.005 m | 92 % (3 TNT) | 6/6 (TB 10 TNT) | 6/6 (TB 23.2 TNT) | 6/6 (TB 25.2 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **18/18 = 100 %** (dải Nghỉ 90–100 %). Thắng ngay đợt 1: 5/18.

## 6. Tự phá
- **Có một lối thắng bằng 1 quả:** chân mặt phố dãy B, cả ba dãy đổ domino, 91.9 %. Giữ lại có chủ ý: đây là màn nghỉ, chỗ đó khuất ở góc mở, và là phần thưởng đúng với chữ `ftip`. Nếu không muốn: đổi dãy B sang `stiff-tip` (cần hai chân cạnh nhau).
- Rải hết bom lên tường dãy B: 2.8 %.
- Bản trước xếp nhà chéo góc: vai thường 3/6 khi chia năm cụm; gộp ba hàng thì 18/18 nhưng nhà tụt thẳng xuống một tầng rồi đứng yên, nhìn rất hụt. Xếp lại thành dãy thẳng để cả dãy ngã thật (đo từng nhà: mái cả 11 nhà đều xuống sát đất).
- Không toà xanh. Dãy trước che chân dãy sau ở góc mở, xoay một lần là thấy.

## 7. Rủi ro khi sang Unity
- Domino phụ thuộc nền vật lý: kiểm dãy B ngã có đẩy được dãy M không. Nếu không, màn vẫn thắng được bằng một quả cho mỗi dãy.
- Mỗi dãy là một nhóm trụ (`bg` chung): kiểm Unity đọc đúng nhóm, mất một trụ thì cả dãy ngã chứ không chỉ một nhà.
- Bom ở đầu hồi (mặt z) làm dãy sập dọc từ đầu đó, không ngã ngang: vẫn đổ nhưng kém đẹp hơn.
- Tường trệt là hình vẽ của trụ: kiểm chạm vào giữa cửa hàng thì quả TNT bám đúng mặt tiền và tính cho trụ gần nhất.
- 345 khối, dưới trần 400 của màn Nghỉ; lúc ba dãy cùng ngã là lúc nặng nhất, đo khung hình ở đó.

## 8. Gợi ý art
1. Phố nhà in cũ: gạch bốn màu, cửa sổ nhiều ô, hơi mực và giấy; nắng chiều.
2. Biển hiệu vẽ tay to trên tầng cao, hình rất đơn giản, không chữ.
3. Kiện giấy trắng trước cửa dãy trước; đường giữa các dãy trống để thấy nhà ngã.
