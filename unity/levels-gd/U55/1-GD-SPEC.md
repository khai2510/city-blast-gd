# Màn 55 · Garden Flats · phiếu (U-301, lô L51–L60)

Bậc **rất dễ** (bot mù ≥ 9/10). Bài: không. Slot file 55. Kiểu nhà mới `g7uGarden55` (file `lv/K55-garden.js`), không cơ chế mới, không toà xanh, không thùng đỏ.
**Vị trí trong game: 59**, màn rất dễ ngay trước Siêu khó 60 (nhịp khó 01/01 trưa). Tên file vẫn theo số 55. Nhà và bố cục giữ nguyên.
Trạng thái: **ĐẠT trên web** (01/01 chiều). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | 9 căn chung cư thấp, ban công đầy hoa, xếp vòng quanh một sân vườn vuông có hồ tròn. Góc gần người chơi để trống nên nhìn thẳng được vào sân |
| Thử đầu tiên | Một quả ở chân mỗi khối. Đúng ngay |
| Khoảnh khắc đã mắt | Cả dãy nhà ngã nguyên khối, chậu hoa và kính ban công bay theo; một đợt rải đúng là cả vòng nhà cùng đổ |
| Vì sao có thể chưa xong lượt đầu | Dồn nhiều quả vào một dãy; hai dãy cổng phía trước đứng riêng nên không ai đẩy tới |
| `ftip` (thua) | **Spread out. Each block falls easily.** (6 từ) |
| `dud` | "Every block has a weak foot!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
Vòng nhà quanh sân: 1 khối góc và 4 dãy, mỗi dãy 2 căn chung tường nên ngã cùng nhau. Khe giữa các dãy 2.3 m. Đối xứng qua đường chéo.
| Toà | x, z | Mặt bằng (x × z) | Cao |
|---|---|---|---|
| K khối góc xa, 5 tầng | −10.1, −10.1 | 4.5 × 4.5 m | 19.6 m |
| N dãy sau bên phải | 0, −10.1 | 11.2 × 4.5 m | 15.7 m |
| L dãy sau bên trái | −10.1, 0 | 4.5 × 11.2 m | 15.7 m |
| E dãy cổng phải | 10.1, −6.75 | 4.5 × 11.2 m | 15.7 m |
| S dãy cổng trái | −6.75, 10.1 | 11.2 × 4.5 m | 15.7 m |
Góc xa nhất 17.8 m (bãi bán kính 19 m). Sân vườn 15.2 × 15.2 m là trang trí, cây cao dưới 2.3 m, không chặn bom. Khối lượng: K 14 %, mỗi dãy 21.5 %.
Khác màn bên: vị trí 58 là khối văn phòng với kho thùng đỏ; vị trí 60 là một tháp lớn có các cánh thấp áp vào chân.

## 3. Vật liệu và bảng màu
Gạch ba màu ấm `#C9694A`, `#E0B983`, `#D98B66`; dải sàn, tầng trệt và ban công trắng `#F1ECE1`; kính `#6FA3AD`; lá `#6FA052`, hoa `#E58A7A` và `#F0C75A`; cỏ `#8DB965`, lối đi `#E3D6BC`.
Chịu lực: trụ gạch trệt 0.95 m vỡ với 1 TNT (`weak-tip`, `pierTnt 1`, `shove 2`; bốn dãy có `hold 0`); mất một trụ là cả dãy ngã; tầng trên cứng hơn để ngã nguyên khối.

## 4. Lời giải mẫu
5 TNT, một đợt: một quả ở chân mỗi dãy và khối góc.

## 5. Số đo (web, `KEEPHP=1`: vết nứt giữ giữa các đợt như Unity)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 274 | 652 | 32 | 0 gãy, trôi 0.004 m | 91.4 % (5 TNT) | 6/6 (TB 11.7 TNT) | 6/6 (TB 23.5 TNT) | 6/6 (TB 25.8 TNT) |
Chơi mù có độ lệch tay, 18 lượt: **18/18 = 100 %** (cần ≥ 90 %). Thắng ngay đợt 1: 2/18.
Điểm cuối từng ván: moi 86, 95, 95, 97, 97, 93 · thuong 99, 90, 97, 87, 98, 95 · gioi 97, 97, 99, 97, 98, 89.

## 6. Tự phá
- Dồn cả 32 TNT vào tường một dãy: 16.4 %. Một quả vào một khối: 14.6 %. Không có lối thắng rẻ một điểm.
- Bản đầu có 9 khối rời: người bắn chùm hết bom trước khi đi hết 9 khối (moi 6/6, thuong 1/6, gioi 2/6). Ghép đôi thành dãy chung tường thì cả ba vai đều qua.
- Không có phần sót ngoài tầm: dãy nào cũng chạm được ở góc mở hoặc sau một lần xoay. Không có toà xanh nên mảnh văng không gây thua.

## 7. Rủi ro khi sang Unity
- Mỗi dãy hai căn đã đặt `hold 0` ngay từ web: trên Unity, cặp nhà ở Lantern Street giữ `hold 2.5` thì tựa lại trên hàng trụ sau như công-xôn (37.5 %, 3/3 lần).
- Dãy dài 11 m, thấp: nếu Unity thả dãy sụp tại chỗ thay vì ngã thì vẫn tính điểm, nhưng cần xem nhà có tụt thẳng xuống rồi đứng yên không.
- 274 khối, dưới trần 450.
- Ban công và chậu cây là trang trí gắn vào tường: kiểm chúng rời ra khi tường vỡ.

## 8. Gợi ý art
1. Khu chung cư vườn buổi sáng: gạch ấm, ban công trắng, hoa và dây leo ở mọi tầng.
2. Sân giữa xanh mát, hồ tròn, lối đi chữ thập, cây thấp; đây là điểm nhìn chính nên giữ thoáng.
3. Mái mỗi căn một kiểu: giàn gỗ, nhà kính nhỏ, bồn hoa; không vật cao che dãy sau.
