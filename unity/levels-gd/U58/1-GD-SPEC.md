# Màn 58 · Paper District · phiếu (U-301, lô L51–L60)

Bậc **Thường (N)** từ 01/01 trưa (trước đó Nghỉ). Bài **L2 đổ chùm**. Slot file 58. Kiểu nhà mới `g7uPaper58` (file `lv/K58-paper.js`), không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 55** (nhịp khó 01/01 trưa: 55 là Thường, 59 là màn rất dễ). Tên file vẫn theo số 58. Nhà và bố cục giữ nguyên; chỉ dày trụ trệt từ 0.9 lên 1.45 m (dãy giữa 1.6 m) và mỗi dãy phải mất hai chân cạnh nhau mới ngã.
Trạng thái: **ĐẠT trên web** (01/01 chiều). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | 11 nhà in gạch cao gầy ghép thành ba dãy 3 – 5 – 3, từ góc mở nhìn là ba hàng chéo đều. Các dãy thấp dần về phía người chơi nên thấy hết mái, nhà chính giữa cao hơn một tầng; mỗi nhà một biển hiệu vẽ (quyển sách, tờ giấy, giọt mực, bánh xe in) |
| Thử đầu tiên | Một quả ở chân nhà gần nhất. Trụ nứt, dãy nhà vẫn đứng |
| Vì sao có thể chưa xong lượt đầu | Rải mỗi chân một quả thì không chân nào gãy; đánh xong dãy trước mà hết bom thì hai dãy sau còn nguyên |
| Cách hay | Đánh vào **chỗ hai nhà giáp nhau**: hai chân đứng cách nhau 1.6 m, mỗi chân hai quả là cả dãy ngã. Dãy sau ngã lên dãy giữa |
| Khoảnh khắc đã mắt | Ba dãy nhà ngã nối nhau như ba kệ sách: domino cả khu phố, biển hiệu và ống khói rơi theo |
| `ftip` (thua) | **Hit where two houses meet.** (5 từ) |
| `dud` | "Take two feet side by side!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Ba dãy song song trục z, mặt phố nhìn về +x. Nhà trong dãy ghép sát, so le 0.4 m, có gờ đá ở chỗ giáp.
| Dãy | x | z từng nhà | Cao |
|---|---|---|---|
| B dãy sau, 3 nhà | −10.8 | −5, 0, 5 | 21.6 m |
| M dãy giữa, 5 nhà | 0 | −10, −5, 0, 5, 10 | 20.1 m, nhà giữa 25.3 m |
| F dãy trước, 3 nhà | 10.8 | −5, 0, 5 | 18 m |
Mỗi nhà 4.8 × 4.8 m, đường giữa hai dãy 6 m (nhà cao hơn đường nên ngã là tới dãy bên). Góc xa nhất 15.7 m (bãi bán kính 19 m). Khối lượng: M 48 %, B 28 %, F 24 %. Chỉ còn sót: M = 31 %, B = 49 %, F = 57 %.
Khác màn bên: vị trí 54 là tháp chân thép cạnh nhà thấp mặt đặc mặt rỗng; vị trí 56 là nhà hát trên một trục. Khác L51 (hai dãy nhà khung gỗ đối mặt nhau): ở đây ba dãy gạch cùng nhìn một hướng, thấp dần.

## 3. Vật liệu và bảng màu
Gạch bốn màu `#B65C44`, `#C9835A`, `#9C4B3C`, `#D3A06B`; đá `#E5D8BF`; kính `#55757E`, đèn `#FFCB7A`; giấy `#F4EBD7`; mực `#33363B`; biển đỏ `#B9493A`, xanh lá `#5E7F5A`, vàng đất `#D39A3F`.
Chịu lực: trụ gạch trệt 1.45 m (`stiff-tip`, `reach 2.6`, `hold 0`, `shove 2.5`, `pierTnt 2.9`: 3 quả một chân); dãy giữa to nhất nên chân dày nhất, 1.6 m, `pierTnt 3.4` (4 quả một chân). Mất hai chân cạnh nhau (cùng một nhà, hoặc hai chân ở chỗ hai nhà giáp nhau) thì cả hàng chân phía đó gãy lần lượt, dãy nhà ngã về phía đó. Tầng trên cứng (máu khối ×3) để ngã nguyên khối. Tường và cửa hàng tầng trệt là hình vẽ gắn vào trụ, không phải khối riêng, để không có mảng tường nào chống lại dãy đang ngã.

## 4. Lời giải mẫu
14 TNT, hai đợt, đều ở mặt phố (x+), vào hai chân ở chỗ hai nhà giáp nhau. Đợt 1: dãy B và dãy M, mỗi dãy 2 + 2 quả. Đợt 2: dãy F 3 + 3 quả. Với 2 + 2 quả ở dãy F, có lần đo F vẫn đứng sau khi dãy M đã ngã (57 %), nên lời giải dùng ba quả một chân.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải (đợt 1 → 2) | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 345 | 740 | 32 | 0 gãy, trôi 0.004 m | 50.6 → 92.9 % | 3/6 (TB 30.2 TNT) | 6/6 (TB 31 TNT) | 6/6 (TB 29.2 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **15/18 = 83 %** (dải Thường 70–90 %). Thắng ngay đợt 1: 0/18.
Điểm cuối từng ván: moi 52, 47, 97, 94, 49, 99 · thuong 95, 98, 94, 96, 93, 96 · gioi 96, 92, 94, 95, 97, 97.
Bản Nghỉ trước đó (trụ 0.9 m, mất một chân là ngã): 18/18, có lối thắng bằng 1 quả.

## 6. Tự phá
- Lối thắng bằng 1 quả của bản Nghỉ đã hết: một quả đúng chân giờ được 0 %. Ít bom nhất là 2 + 2 quả ở chỗ hai nhà giáp nhau cho mỗi dãy, tức khoảng 12–14 quả (38–44 % số bom).
- Rải hết bom lên tường dãy B: 2.3 %.
- Bản trước xếp nhà chéo góc: vai thường 3/6 khi chia năm cụm; gộp ba hàng thì 18/18 nhưng nhà tụt thẳng xuống một tầng rồi đứng yên, nhìn rất hụt. Xếp lại thành dãy thẳng để cả dãy ngã thật (đo từng nhà: mái cả 11 nhà đều xuống sát đất).
- Không toà xanh. Dãy trước che chân dãy sau ở góc mở, xoay một lần là thấy.

## 7. Rủi ro khi sang Unity
- Domino phụ thuộc nền vật lý: kiểm dãy B ngã có đẩy được dãy M không. Nếu không, màn vẫn thắng được bằng một chồng bom cho mỗi dãy.
- Mỗi dãy là một nhóm trụ (`bg` chung): kiểm Unity đọc đúng nhóm, mất hai chân cạnh nhau thì cả dãy ngã chứ không chỉ một nhà. Đã đặt `hold 0` ngay từ web vì trên Unity hàng chân sau giữ `hold 2.5` thì nhà tựa lại như công-xôn (gặp ở Lantern Street).
- Bot mù trên Unity không lệch tay nên dễ thắng hơn số ở đây. Nếu thắng trên 9/10: dãy trước cũng lên 1.6 m, `pierTnt 3.4`; dưới 7/10: dãy giữa về 1.45 m, `pierTnt 2.9` (bản này đo trên web được 17/18). Không đổi số TNT.
- Bom ở đầu hồi (mặt z) làm dãy sập dọc từ đầu đó, không ngã ngang: vẫn đổ nhưng kém đẹp hơn.
- Tường trệt là hình vẽ của trụ: kiểm chạm vào giữa cửa hàng thì quả TNT bám đúng mặt tiền và tính cho trụ gần nhất.
- 345 khối, dưới trần 450; lúc ba dãy cùng ngã là lúc nặng nhất, đo khung hình ở đó.

## 8. Gợi ý art
1. Phố nhà in cũ: gạch bốn màu, cửa sổ nhiều ô, hơi mực và giấy; nắng chiều.
2. Biển hiệu vẽ tay to trên tầng cao, hình rất đơn giản, không chữ.
3. Kiện giấy trắng trước cửa dãy trước; đường giữa các dãy trống để thấy nhà ngã.
