# Màn 90 · Grand Terminal · phiếu (U-301, lô L81–L90)

**ĐANG DỞ (01/01, tạm dừng 12:51).** Mọi mục bên dưới mô tả bản trước, chưa sửa theo file mới. Bản đó đo lại với vết nứt giữ giữa các đợt (như Unity), `blind 4`: 10/12 = 83 %, quá dễ so với dải Boss 30–50 %.
File `lv/L90.js` đã đổi (lần chỉnh 1 trong 3): trụ hai tháp dày 1.9 m, kho 1.5 m; `pierTnt` tháp 2.5, sảnh 3.2, kho 2; mặt quảng trường của sảnh bền gấp 4; vẫn 32 TNT.
**Đã đo tỉ lệ thắng, trong dải:** `blind 6` moi 2/6, thuong 2/6, gioi 5/6 = 9/18 = 50 %. Chín lượt thua: bảy lượt ở 73–77 %, hai lượt ở 68 %. Đứng yên 8 giây: 0 gãy, trôi 0.004 m; 129 khối, 250 mối nối.
**Chưa qua `check`:** lời giải mẫu chỉ lên 80.1 % (45.9 → 73.8 → 80.1), khớp với trường hợp còn sót kho hàng. Đã thêm 2 quả vào chân kho ở đợt 3 (4 + 12 + 8 TNT), chưa chạy lại.
Bước kế: `lv.sh 90 check`, nếu qua thì `export` và sửa các mục dưới.


Bậc **Boss (B)**, kết lô L81–L90. Bài **L5 thứ tự nổ + L4 phá trên gỡ dưới**. Slot 90. Kiểu nhà mới `g7uHeadTower90`, `g7uGrandHall90`, `g7uGoods90`, `g7uStation90` (file `lv/K90-terminal.js`). Có thùng đỏ (`tank`), không toà xanh.
Trạng thái: **ĐANG DỞ, CHƯA ĐẠT** (01/01). Chưa thử trên Unity.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Nhìn vào thấy | Nhà ga lớn: sảnh dài mái vòm kính nằm giữa hai tháp đồng hồ. Mỗi tháp có một tầng trống ở giữa thân, đỡ một đầu tháp nặng có đồng hồ bốn mặt. Mặt quảng trường của sảnh là trụ thép tán đinh rất dày |
| Thử đầu tiên | Hạ hai tháp bằng chân: được 65–75 %, sảnh ga vẫn đứng. Bắn một trụ thép mặt trước thì dồn bao nhiêu cũng không đổ |
| Khoảnh khắc "à" | Xoay ra sau: phía đường tàu trụ sảnh là bê tông trần, yếu hơn, lại có một hàng thùng đỏ đứng ngay cạnh |
| Khoảnh khắc đã mắt | Đầu tháp cao rơi ngang qua mái vòm, hất luôn đầu tháp thấp; rồi cả hàng thùng đỏ nổ dây chuyền sau sảnh |
| `ftip` (thua) | **Hit the hall from the tracks.** (6 từ) |
| `dud` | "The plaza side is solid steel!" |

## 2. Bố cục (toạ độ web; góc mở nhìn từ +x +z)
| Toà | x, z | Mặt bằng (x × z) | Cao | Khối lượng |
|---|---|---|---|---|
| A tháp đồng hồ cao | (−11.6, −0.8) | 7.6 × 7.6 m | 60 m, tầng trống 27–32.5 m | 33 % |
| B tháp đồng hồ thấp | (11.6, −0.8) | 7.6 × 7.6 m | 47 m, tầng trống 22–27.5 m | 27 % |
| H sảnh ga | (0, −0.8) | 14 × 10 m | 17.5 m | 26 % |
| G kho hàng | (0, −12) | 12 × 5.2 m | 15.5 m | 14 % |
| Sáu thùng đỏ | z −7.5, x từ −4.6 đến 4.6 | – | 2 m | – |
Góc xa nhất 16.1 m. Quảng trường trước, đường ray, đèn, bồn cây là trang trí.
Khác màn bên: L89 là trụ sở cảng có bệnh viện xanh; L91 là hai dãy nhà phố. Khác L54 (hai tháp sau, hầm thấp trước), L70 (một tháp đỉnh nặng giữa bốn toà), L80 (khối dài, tháp giữa): ở đây sảnh nằm giữa hai tháp, hai đầu tháp đều rơi vào giữa.

## 3. Vật liệu và bảng màu
Đá kem `#EADFC6`, `#F6EEDC`, `#B8A888`; thép lục đậm `#2F5B4C`, `#4F8A73`; đồng `#D0A042`; kính `#5A7871`, `#86A89C`; mặt đồng hồ `#FFF6DF`; gạch kho `#A9563C`; thùng đỏ giữ màu chuẩn.
Chịu lực: A, B tám trụ 1.5 m (`stiff-tip`, hai trụ kề nhau, `pierTnt` 1.4); bốn cột tầng trống 1.5 TNT mỗi cột; H mười trụ 1.9 m (`stiff-tip`, phải mất hai trụ kề nhau, `pierTnt` 3.3; trụ bê tông trần phía đường tàu nhân 0.8); G trụ gạch một quả.

## 4. Lời giải mẫu
Đợt 1 (4 TNT): tầng trống của A, mặt +x, 2 + 2 quả ở hai cột phía sảnh: đầu tháp cao rơi ngang qua mái sảnh và hất luôn đầu tháp thấp. Lên 50 %.
Đợt 2 (12 TNT): sảnh ga mặt −z, 3 + 3 quả ở hai trụ giữa cạnh hàng thùng đỏ, thùng nổ dây chuyền và kéo cả kho hàng; thân B mặt +z, 3 + 3 quả. Lên 87.6 %.
Dự phòng (6 TNT): chân A mặt +z, 3 + 3 quả, nếu thân A còn đứng.

## 5. Số đo (web, bot có lệch tay)
| Khối | Mối nối | TNT | Đứng yên 8 giây | Lời giải | moi | thuong | gioi |
|---|---|---|---|---|---|---|---|
| 129 | 250 | 32 | 0 gãy, trôi 0.005 m | 50.4 % → 87.6 % (4 + 12 TNT, hai đợt; 6 quả dự phòng không cần tới) | 0/6 | 2/6 | 6/6 |
Cộng 8/18 = 44 % (`blind 6`, dải Boss 30–50 %). TNT dùng trung bình: moi 32, thuong 31, gioi 28. Cả mười lượt thua đều dừng ở 72–77 %, đúng dải sát nút 70–84 %.

## 6. Tự phá
- Bốn quả ở một trụ mặt sau của sảnh: 9 % (chỉ kho hàng đổ vì thùng đỏ). 2 quả rải hai trụ: 8 %. 4 quả (2 + 2) đúng hai trụ mặt sau cạnh thùng đỏ: cả sảnh và kho, 20 %. Đây là điểm yếu giấu phía sau, phải xoay mới thấy.
- Mặt quảng trường cần 3 + 3 quả ở hai trụ thép kề nhau (15 %); 20 quả dồn một trụ thép chỉ được 10 %.
- 4 quả ở tầng trống của A hất cả hai đầu tháp: 50 %. Là khoảnh khắc chính, không đủ thắng.
- Chân hai tháp mềm: mặt +z mỗi tháp 1 + 1 quả là cả hai tháp đổ, 4 quả được 65 %. Cộng thêm 4 quả ở mặt sau của sảnh thì người thuộc màn có thể thắng bằng khoảng 8 quả (suy từ hai phép thử riêng, chưa chạy gộp). Người mới không thấy vì điểm yếu của sảnh nằm phía sau.
- Nổ hết trong một đợt: ở bản sảnh trước, 14 quả đặt đúng cả bốn chỗ được 96–99.7 %, cao hơn mốc "nửa số bom < 85 %" của RULES mục 9; bản cuối chưa đo lại.
- Sáu thùng đỏ không tự hạ được sảnh: thiếu bom chồng thì chỉ kho hàng đổ.
- Hay bực nhất: còn mỗi sảnh ga ở 72–75 % mà chỉ còn vài quả. Cả mười lượt thua đều rơi vào cảnh này, nên `dud` nói mặt quảng trường là thép và `ftip` chỉ sang phía đường tàu.

## 7. Rủi ro khi sang Unity
- Đầu tháp rơi vào mái vòm là khoảnh khắc chính: kiểm nó ngã về phía sảnh chứ không rơi thẳng xuống thân tháp. Nếu rơi thẳng, thu cột tầng trống còn 1.0 m.
- Sáu thùng đỏ nổ dây chuyền cách nhau 0.1 giây: Unity phải nối đủ sáu thùng, và sức nổ 200 / bán kính 3 m như web.
- Độ bền trụ sảnh đã nhân sẵn vào `hp` của từng trụ trong bản xuất (mặt quảng trường 714, phía đường tàu 571) và Unity đọc thẳng `hp`, không cần trường riêng.
- Web hồi đầy độ bền mọi trụ còn đứng trước mỗi lần nổ, Unity thì giữ nguyên vết thương (đọc từ mã hai bên, chưa chạy thử): bom lẻ rải qua nhiều đợt sẽ cộng dồn trên Unity, nên màn có thể dễ hơn số đo web. Đo lại tỉ lệ thắng trên Unity trước khi chốt bậc.
- Tháp và sảnh cách nhau 0.8 m: nổ chân tháp có thể làm đứt mối nối tầng trệt của sảnh; nếu vậy nới lên 1.4 m.

## 8. Gợi ý art
1. Nhà ga cổ sang trọng: đá kem, thép lục đậm tán đinh, chi tiết đồng; cửa vòm lớn có đồng hồ ở giữa.
2. Mái vòm kính có sống thép và dải sáng dọc đỉnh; hai đầu tháp bằng kính và thép, đồng hồ sáng bốn mặt.
3. Phía sau: đường ray, kho gạch mái lục, hàng thùng đỏ đứng gọn cạnh trụ trần để thấy ngay hai thứ liên quan nhau.
