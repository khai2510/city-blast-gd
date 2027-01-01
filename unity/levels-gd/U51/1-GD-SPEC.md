# Màn 51 · Lantern Street · phiếu (U-301, lô L51–L60)

Bậc **Nghỉ (R)**, ngay sau Boss L50. Bài: không. Slot 51. Kiểu nhà mới `g7uLantern51` (file `lv/K51-lantern.js`), không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Một phố cổ: 10 ngôi nhà mái nhọn đứng hai bên đường lát đá, đèn lồng sáng. Tầng trệt là cửa hàng tường gạch mỏng, các tầng trên khung gỗ |
| Thử đầu tiên | Đặt mỗi nhà một quả ở chân. Đúng ngay: nhà nào trúng chân là đổ |
| Khoảnh khắc đã mắt | Hai nhà cao ở giữa ngã chéo qua đường, mái ngói và đèn lồng văng kín phố; từng cặp nhà sụp theo |
| Vì sao có thể chưa xong lượt đầu | Dồn nhiều quả vào ít nhà: còn nhà chưa ai đụng. Lượt sau dọn tiếp |
| `ftip` (thua) | **Every house has a weak foot.** (6 từ) |
| `dud` | "Every shop storey is thin!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Hai dãy đối mặt qua đường chạy dọc trục x, rộng 9.8 m. Mỗi dãy: cặp nhà chung tường – nhà cao đứng riêng trên trục giữa – cặp nhà chung tường. Đối xứng qua hai trục, mái đổi màu xen kẽ.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| A1, A3 (mỗi toà 2 nhà) | ∓9.5, −7.2 | 8.4 × 4.6 m | 16.6 m |
| A2 | 0, −7.2 | 4.6 × 4.6 m | 22 m |
| B1, B3 (mỗi toà 2 nhà) | ∓9.5, +7.2 | 8.4 × 4.6 m | 16.6 m |
| B2 | 0, +7.2 | 4.6 × 4.6 m | 22 m |
Khe giữa hai toà cùng dãy 3.0 m. Góc xa nhất 16.9 m (bãi bán kính 19 m).
Khác màn bên: L49 là bốn nhà xoáy quanh một tháp; L52 là khối góc phố chữ L có tháp.

## 3. Vật liệu và bảng màu
Tầng trệt gạch `#C9583A` trụ 0.9 m, nẹp đá `#E6D9BD`. Tầng trên: khung gỗ nâu `#6B4630`, vữa 6 màu ấm (`#F2E3C6`, `#F0D48A`, `#E6B596`, `#D98C5F`, `#C9D2B4`, `#E9C9A0`). Mái đỏ gạch `#8E4636` và đá phiến `#55606E`. Cửa `#3F5F57`, đèn lồng cam, đường lát đá `#B3A791`.
Chịu lực: trụ gạch tầng trệt vỡ với 1 TNT (`weak-tip`, `pierTnt 1`, `shove 1.5`); tầng trên cứng để ngã nguyên nhà.

## 4. Lời giải mẫu
6 TNT, một đợt: 1 quả vào trụ giữa mặt ra đường của từng toà (A1, A2, A3, B1, B2, B3).

## 5. Số đo (web)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 272 | 582 | 32 | 0 gãy, trôi 0.001 m | 94.9 % (6 TNT, một đợt) | 6/6 (TB 11.7 TNT) | 6/6 (TB 27.0 TNT) | 6/6 (TB 25.5 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **18/18 = 100 %** (dải Nghỉ 90–100 %). Với 28 TNT là 16/18: vai thường dồn 4 quả một chỗ nên còn nhà chưa ai đụng, vì vậy tăng lên 32.
Tham khảo (bot cũ không lệch tay, 28 TNT, luật nổ mô phỏng kiểu Unity: máu không hồi giữa các đợt, nổ chồng thành một vụ lớn): 11/12.

## 6. Tự phá
- Dồn cả 32 TNT vào tường một nhà: 8 %. Một quả vào nhà giữa: 23 %. Không có lối thắng rẻ một điểm.
- Bắn bừa quanh chân nhà thì thắng (vai mới, 12 TNT): đúng ý màn Nghỉ.
- Không có phần sót ngoài tầm: mọi nhà đều chạm được ở góc mở hoặc sau một lần xoay. Không có toà xanh nên mảnh văng không gây thua.

## 7. Rủi ro khi sang Unity
- Hai nhà trong một cặp chung tường và chung mái đôi; nếu nổ chồng ×4 làm đứt mối nối tầng trệt thì nửa cặp có thể đổ riêng. Vẫn thắng được, chỉ cần kiểm nhìn có tự nhiên không.
- Mái là 3 tấm nhẹ xếp bậc, ngói vẽ nghiêng phủ ngoài: kiểm không lộ bậc ở góc nhìn thấp.
- Nếu Unity thắng dưới 9/10: giảm trụ trệt từ 0.9 xuống 0.8 m trước, không đổi số TNT.

## 8. Gợi ý art
1. Phố cổ khung gỗ buổi chập tối: vữa ấm nhiều màu, cửa sổ sáng, đèn lồng cam treo giữa đường.
2. Mái ngói hai màu xen kẽ (đỏ gạch, xám đá), ống khói gạch có chóp đá; mỗi nhà một cửa gỗ xanh rêu.
3. Nền đá cuội, viền vỉa hè sáng; ngoài bãi chỉ có bồn hoa thấp, không cột cao che nhà.
