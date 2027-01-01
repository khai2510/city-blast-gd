# Màn 100 · City Crown · phiếu (U-301)

Bậc: **Boss (B)**. Bài: **L6 dồn bom vào chỗ cứng + L2 đổ chùm**. Web: **chưa đạt, đang dở**. Chưa chạy Unity.

**CHƯA ĐẠT, ĐANG DỞ (tạm dừng 01/01 12:50).** Bản trong tệp chưa qua `check` chính thức và chưa chơi mù. Mọi số dưới đây đo trên máy mô phỏng Node, không phải số chốt.
Đã xong: hình, bố cục, cú đổ. Còn lại: độ khó. Bước kế tiếp: (1) `check`; (2) chơi thử `KH100` 3.6 với `PH100=weak` (một trụ gãy là toà nhỏ đổ), nếu dễ quá thì `PH100=stiff KH100=2.2`; (3) tự phá; (4) `blind 6`; (5) xuất.

## 1. Người chơi thấy gì
- **Cảm giác:** toà tháp lớn nhất game, 85 m, ba tầng kết cấu đội vương miện vàng, sáu toà nhỏ đứng hầu quanh chân.
- **Ấn tượng:** cả thân tháp 85 m nghiêng nguyên khối rồi nằm dài qua vòng toà nhỏ, vương miện đập xuống ngoài mép bãi.
- **Thử đầu tiên:** góc trước của bệ để trống, ba trụ đá lộ ra. Một quả mỗi trụ chỉ làm nứt.
- **Vì sao thua (dự kiến):** tháp đã nằm nhưng còn hai, ba toà nhỏ mà hết bom.
- **Câu thua (`ftip`):** "Lay the crown across the ring." · `dud`: "Granite: stack them on one pier!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T tháp vương miện | 0 | 0 | bệ 12.4 × 12.4 m, thân 10.4 m, đỉnh 7.4 m | 84.8 m |
| A gạch | −6.6 | +12.4 | 5.0 × 5.0 m | 17.0 m |
| B đá | +1.4 | +12.4 | 5.0 × 5.0 m | 17.0 m |
| C kính | +12.4 | +1.4 | 5.0 × 5.0 m | 17.0 m |
| D gạch | +12.4 | −6.6 | 5.0 × 5.0 m | 17.0 m |
| E đá | −12.4 | −2.6 | 5.0 × 5.0 m | 22.4 m |
| F kính | −2.6 | −12.4 | 5.0 × 5.0 m | 22.4 m |

Ba thùng đỏ ở (7.6, 7.6), (−7.6, 7.6), (7.6, −7.6): nổ làm pháo hoa khi tháp đè xuống, sức phá nhỏ (một quả vào thùng trước chỉ mòn 14 % một trụ bệ).
Vòng hở ở góc trước nên góc mở màn thấy ba trụ bệ. Bãi (0, 0) r 18.

## 3. Kết cấu và vật liệu
- Kit `K100-crown.js`: `g7uCrown100` (tháp) và `g7uHerald100` (toà nhỏ).
- Tháp: bệ đá ba tầng (bê tông, trụ trệt 2.6 m ốp granit, mặt tiền cửa hàng gắn trên trụ), tầng cột vàng hở, bốn tầng khung thép thanh ruby, năm tầng kính, vương miện nạm đá.
- Toà nhỏ: bốn trụ granit dày 1.9 m, cửa ở giữa, thân gạch, đá hoặc thép kính, mái chóp vàng.
- Luật đế T: `stiff-tip`, `reach 1.3`, `shove 1.5`, `hold 2.5`, `pierTnt 3.3` (ba quả một trụ), `force`. Toà nhỏ: `weak`, `shove 1.5`, `pierTnt 3.6` (bốn quả một trụ), `force`.
- Khối lượng: T 64.8 %, A 4.7 %, B 5.1 %, C 6.4 %, D 4.7 %, E 6.2 %, F 8.2 %.
- Màu: ngà F1E3C6, vàng E8B23E, ruby A3343F, granit 6B5F5C, gạch B55A42, đá DCC7A4.

## 4. Lời giải (bản đang dở)
- Đợt 1 (6 TNT): `T:z+` trụ 1 và 2, mỗi trụ ba quả → 67.5 %, tháp nằm qua A và B.
- Đợt 2 (16 TNT): `C:x+`, `D:x+`, `E:z+`, `F:x+` trụ 0, mỗi toà bốn quả → 90.7 %.

## 5. Số đo (máy mô phỏng Node)
| Mục | Số |
|---|---|
| Khối / liên kết | 352 / 768 |
| Đứng yên 8 giây | 0 gãy, lệch 0.045 m (ngưỡng 0.05) |
| TNT | 38 |
| Lời giải đợt 1 / đợt 2 | 67.5 % / 90.7 % |
| Chơi mù bản này | chưa chạy |
| Bản trước (bệ và thân là hai toà, toà nhỏ phải gãy hai trụ, `pierTnt 2.2`) | `moi` 3/4, `thuong` 2/4, `gioi` 0/4 = 5/12; bảy ván thua 67–83 % |

Vì `gioi` luôn cắt thân tháp ở tầng cột vàng (chỉ được 54 %) nên thua `moi`; bản này gộp bệ và thân thành một toà, dự kiến người chơi sẽ đánh vào chân bệ (chưa đo).

## 6. Rủi ro khi sang Unity
- Lệch khi đứng yên sát ngưỡng: nếu Unity rung hơn, bớt một tầng kính.
- Tháp phải ngả nguyên khối. Trụ granit trong Unity đứt liên kết sớm thì tháp sụp thẳng và mất cú nằm dài.
- Mặt tiền cửa hàng là hình gắn trên trụ góc, không phải khối: bấm vào kính có thể trúng trụ phía sau.

## 7. Gợi ý vẽ cho Gemini
1. Vương miện vàng bóng, đá ruby và ngọc trai to, đọc được từ xa; vòm ruby ở giữa.
2. Ba tầng thân khác chất: đá ngà có cửa sổ viền vàng, khung thép thanh ruby, thân kính cột vàng; tầng cột vàng hở là khe sáng ngăn bệ với thân.
3. Sáu toà nhỏ cùng mái chóp vàng, thân ba chất khác nhau; chân granit sẫm và dày, mái hiên đỏ.
