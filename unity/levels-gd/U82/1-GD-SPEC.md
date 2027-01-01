# Màn 82 · Terrace Ministry · phiếu (U-301, lô L81–L90)

Bậc **Thường (N)**, sau màn Nghỉ L81. Bài **L4 phá trên gỡ dưới**. Slot 82. Kiểu nhà mới `g7uMinistry82`, `g7uGlassHall82` (file `lv/K82-terrace.js`). Không cơ chế mới, không toà xanh, không thùng đỏ.
Trạng thái: **ĐẠT trên web** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Toà bộ đá vôi giật bậc, đối xứng: tháp giữa 60 m ở phía sau, hai khối bậc thang có vườn trên mái hai bên, sảnh kính thấp ở góc trước. Giữa thân tháp có một tầng trống: bốn cột tròn đỡ cả nửa trên |
| Thử đầu tiên | Bắn chân tháp. Chân là tường dày, mỗi trụ cần hai, ba quả nên tốn |
| Khoảnh khắc "à" | Tầng trống ở ngay trên mái hai khối bậc thang: gãy hai cột là nửa trên tháp rơi xuống bậc |
| Khoảnh khắc đã mắt | Nửa tháp ngã xuống vườn mái, đè khối bậc thang sụp theo |
| `ftip` (thua) | **Top first, then the steps.** (5 từ) |
| `dud` | "Drop the tower on a terrace!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng | Cao | Khối lượng |
|---|---|---|---|---|
| C tháp giữa | (−5.7, −5.7) | 9 × 9 m; từ tầng trống lên 8.2 × 8.2 m | 60 m, tầng trống ở 28–34.5 m | 53 % |
| A khối bậc thang | (7.3, −5.7) | 8 × 9 m | 26 m | 22 % |
| B khối bậc thang | (−5.7, 7.3) | 9 × 8 m | 26 m | 22 % |
| G sảnh kính | (6.6, 6.6) | 6.8 × 6.8 m | 9 m | 2 % |
Đối xứng qua đường chéo về phía camera. Khe C–A và C–B 4.5 m. Góc xa nhất 15.2 m.
Khác màn bên: L81 là mười nhà quanh sân; L83 là bốn khối nối đuôi. Khác L56, L66 (giật bậc một phía) ở tầng trống giữa thân tháp.

## 3. Vật liệu và bảng màu
Đá vôi `#E6DCC8`, `#F3ECDD`, chân `#A99B80`; khung đồng thau nâu `#7A6144`; kính lục xám `#4C6663`; vườn mái `#6E9F57`; chóp đồng `#7FA892`; cửa sáng `#FFE0A0`.
Chịu lực: C tám trụ bê tông 1.6 m ở tầng trệt (`stiff-tip`, hai trụ kề nhau mất thì ngã, `pierTnt` 1.85); bốn cột tầng trống 1.3 m, mỗi cột hai quả; A và B trụ 1.1 m, một quả (`weak-tip`); G khung kính.

## 4. Lời giải mẫu
Đợt 1 (4 TNT): hai cột tầng trống mặt +x của C, mỗi cột 2 quả. Nửa trên rơi về phía A.
Đợt 2 (8 TNT): 2 quả ở chân B mặt +z, 3 + 3 quả ở hai trụ mặt +x của C.

## 5. Số đo (web, bot có lệch tay)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 109 | 232 | 28 | 0 gãy, trôi 0.004 m | 39.3 % → 98.9 % (4 + 8 TNT, hai đợt) | 5/6 | 5/6 | 6/6 |
Cộng 16/18 = 89 % (`blind 6`, dải Thường 70–90 %). TNT dùng trung bình: moi 18, thuong 24, gioi 24. Hai lượt thua dừng ở 29 %: tháp giữa còn nguyên.
Các bản trước: `pierTnt` 1.3 thì ai cũng thắng; 1.75 với khe 3.3 m thì vai giỏi 1/6, vì chân tháp ngã ra sau đá gãy vài trụ khối B, B kẹt lại nửa đứng nửa gãy. Nới khe lên 4.5 m thì hết kẹt.

## 6. Tự phá
- 20 quả dồn một trụ của C: 5.7 %. Ba quả một trụ của C: 1.4 %. Mỗi cột tầng trống một quả cộng một quả ở B: 14.2 %. Không có lối thắng rẻ một điểm.
- 13 quả đặt đúng cả bốn chỗ trong một đợt thì thắng ngay (98.9 %): người đã hiểu màn có thể xong trong một đợt.
- Phần sót: sảnh kính G chỉ nặng 2 %, không quyết định thắng thua.
- (Các số ở mục này đo ở bản khe 3.3 m, `pierTnt` 1.75, trước bản cuối.)

## 7. Rủi ro khi sang Unity
- Hai quả chồng ở một cột tầng trống thành một vụ lớn: nửa trên có thể rơi thẳng xuống nóc dưới rồi đứng lại. Nếu vậy giảm `log.tnt` hoặc thu cột còn 1.1 m.
- Khối bậc thang A, B sập nhờ vật nặng rơi lên mái: kiểm lực va trên Unity; nếu mái đỡ được thì hạ số tầng lõi từ 2 xuống 1 khối dày.
- Chân C có tám trụ: nổ chồng dễ làm đứt mối nối tầng trệt dù trụ còn; kiểm 3 quả một chỗ không tự đổ.

## 8. Gợi ý art
1. Toà bộ bằng đá vôi sáng, nẹp đứng đều, khung cửa đồng nâu; vườn xanh trên hai bậc là màu nhấn.
2. Tầng trống giữa tháp phải tối và thoáng, bốn cột tròn sáng màu để nhìn ra ngay chỗ yếu.
3. Sảnh kính trước thấp, mái kính nhọn, bên trong sáng ấm; chóp đồng lục trên đỉnh tháp.
