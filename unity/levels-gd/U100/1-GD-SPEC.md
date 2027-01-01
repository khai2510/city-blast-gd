# Màn 100 · City Crown · phiếu (U-301)

Bậc: **Siêu khó, Boss (B)**. Bài: **L6 dồn bom vào chỗ cứng + L2 đổ chùm**. Web: **CHƯA ĐẠT trên máy chấm chính thức:** `blind 6` (01/01 tối) 3/18 = 17 %, dưới dải 30–50 %. Sáu ván trong đó bị máy chấm cắt ngang; chạy lại cùng hạt giống và chờ mỗi đợt kết thúc như game thật thì được **8/18 = 44 %, trong dải** (mục 5). Cần Lead chọn cách chốt. Chưa chạy Unity.

**Vị trí trong game: 100**, màn cuối và lớn nhất, đứng sau màn rất dễ 99 (Confetti Row). Siết 01/01 tối bằng kết cấu, không bớt bom: trụ granit của bệ từ ba lên **bốn quả**; sáu toà nhỏ cao thêm một tầng, rộng từ 5.0 lên 5.4 m và dịch vào gần tháp 0.2 m. Đã chỉnh 6 lần, quá mức 5 lần của đề bài một lần, nên dừng ở bản này.

## 1. Người chơi thấy gì
- **Cảm giác:** toà tháp lớn nhất game, 85 m, ba tầng kết cấu đội vương miện vàng, sáu toà nhỏ đứng hầu quanh chân.
- **Ấn tượng:** cả thân tháp 85 m nghiêng nguyên khối rồi nằm dài qua vòng toà nhỏ, vương miện đập xuống ngoài mép bãi, ba thùng đỏ nổ dưới bụng tháp.
- **Thử đầu tiên:** góc trước của bệ để trống, ba trụ đá lộ ra. Một quả mỗi trụ chỉ làm nứt.
- **Vì sao thua:** tháp đã nằm (62–70 %) nhưng còn hai, ba toà nhỏ mà hết bom; người mới rải đều thì tháp nằm muộn hoặc không nằm.
- **Câu thua (`ftip`):** "Lay the crown across the ring." · `dud`: "Granite: stack them on one pier!"

## 2. Bố cục (toạ độ web)
| Toà | x | z | Mặt bằng | Cao |
|---|---|---|---|---|
| T tháp vương miện | 0 | 0 | bệ 12.4 × 12.4 m, thân 10.4 m, đỉnh 7.4 m | 84.8 m |
| A gạch | −6.4 | +12.4 | 5.4 × 5.4 m | 22.4 m |
| B đá | +1.4 | +12.4 | 5.4 × 5.4 m | 22.4 m |
| C kính | +12.4 | +1.4 | 5.4 × 5.4 m | 22.4 m |
| D gạch | +12.4 | −6.4 | 5.4 × 5.4 m | 22.4 m |
| E đá | −12.4 | −2.6 | 5.4 × 5.4 m | 27.8 m |
| F kính | −2.6 | −12.4 | 5.4 × 5.4 m | 27.8 m |

Ba thùng đỏ ở (7.6, 7.6), (−7.6, 7.6), (7.6, −7.6): nổ làm pháo hoa khi tháp đè xuống, sức phá nhỏ.
Vòng hở ở góc trước nên góc mở màn thấy ba trụ bệ; các toà nhỏ cố ý che bớt chân tháp, xoay máy mới thấy đủ. Bãi (0, 0) r 18, góc xa nhất 17.6 m.
Khác màn kề và L40–L50: màn 99 (Confetti Row) là hai dãy phố thấp, màn 98 (The Overture) bốn tháp ống một hàng; ở đây một tháp giữa vòng sáu toà.

## 3. Kết cấu và vật liệu
- Kit `K100-crown.js`: `g7uCrown100` (tháp) và `g7uHerald100` (toà nhỏ, `hw 2.7`, bốn hoặc năm tầng tính cả tầng trệt).
- Tháp: bệ đá ba tầng (bê tông, trụ trệt 2.6 m ốp granit, mặt tiền cửa hàng gắn trên trụ), tầng cột vàng hở, bốn tầng khung thép thanh ruby, năm tầng kính, vương miện nạm đá.
- Toà nhỏ: bốn trụ granit dày 1.9 m, cửa ở giữa, thân gạch, đá hoặc thép kính, mái chóp vàng.
- Luật đế T: `stiff-tip`, `reach 1.3`, `shove 1.5`, `hold 2.5`, `pierTnt 3.8` (bốn quả một trụ), `force`. Toà nhỏ: `weak`, `shove 1.5`, `pierTnt 3.6` (bốn quả một trụ, mất một trụ là đổ), `force`.
- Khối lượng: T 59 %, A 5 %, B 6 %, C 8 %, D 5 %, E 7 %, F 9 %.
- Màu: ngà F1E3C6, vàng E8B23E, ruby A3343F, granit 6B5F5C, gạch B55A42, đá DCC7A4.

## 4. Lời giải
- Đợt 1 (8 TNT): `T:z+` trụ 1 và 2, mỗi trụ bốn quả → 63.9 %, tháp nằm qua A và B.
- Đợt 2 (16 TNT): `C:x+`, `D:x+`, `E:z+`, `F:x+` trụ 0, mỗi toà bốn quả → 88.9 %.
- Còn 14 TNT cho lần đặt lệch.

## 5. Số đo web
| Mục | Số |
|---|---|
| Khối / liên kết | 406 / 888 (1757 mảnh trang trí) |
| Đứng yên 8 giây | 0 gãy, lệch 0.030 m |
| TNT | 38 |
| Lời giải đợt 1 / đợt 2 | 63.9 % / 88.9 % |
| Sai cách (rải bom lên tường bệ tháp) | 59.5 % (8 TNT) |
| Chơi mù `moi` (`blind 6`, NOISE=1, KEEPHP=1) | 0/6, TB 49.2 %, dùng 38.0 TNT; ván thua 12, 15, 56, 68, 71, 72 % |
| Chơi mù `thuong` | 2/6, TB 77.3 %, dùng 35.7 TNT; ván thua 67, 67, 72, 77 % |
| Chơi mù `gioi` | 1/6, TB 73.3 %, dùng 33.2 TNT; ván thua 64, 66, 66, 70, 84.8 % |

Cả ba vai 3/18 (17 %). Ván thua sát nút (70–85 %): 6/15, trong đó một ván bị cắt ngang.

**Vì sao hai con số lệch nhau.** `blind.js` chờ mỗi đợt đúng 16 giây; đợt chưa lắng thì lần bắn kế bị từ chối và bot dừng, tính là thua. Trong 15 ván thua chính thức có 6 ván như vậy (`gioi` 4, `thuong` 2): chỉ ghi được một đợt, tháp đã nằm, còn hơn 20 quả chưa bắn. Theo mã, một đợt dừng muộn nhất 10 giây sau tiếng nổ cuối, nên chỉ thùng đỏ nổ muộn dưới tháp mới kéo quá 16 giây.
Chạy lại trên máy mô phỏng Node của tôi, cùng hạt giống, chờ tới khi đợt kết thúc: `moi` 0/6 (TB 49.2 %), `thuong` 4/6 (TB 84.1 %), `gioi` 4/6 (TB 86.9 %) = **8/18 (44 %)**. Đây không phải số của máy chấm chính thức.
Hai cách chốt, tôi chưa làm vì hết lượt chỉnh: (a) cho `blind.js` chờ hết đợt rồi chấm lại, không đổi màn; (b) bỏ ba thùng đỏ (`DR100=none`, chưa đo).

Tự phá: dồn cả 38 quả vào một trụ bệ được 3.4 %, vào một trụ toà C được 4.6 %. Mối nối gãy lúc vào màn: 0/888.
Lối thắng rẻ: quét 20 chỗ đặt 12 quả quanh tháp, không chỗ nào thắng (cao nhất 64.8 %). Tháp cộng một toà nhỏ (12 quả) 69.1 %, cộng hai toà (16 quả) 73.1 %; muốn thắng trong một đợt cần 24 quả (63 %), được 87.1 %.

## 6. Rủi ro khi sang Unity
- Đợt 1 có thể kéo dài trên 16 giây vì thùng đỏ nổ muộn dưới tháp: xem người chơi có phải chờ quá lâu trước khi bắn tiếp không.
- Lệch khi đứng yên đo được 0.030–0.045 m (ngưỡng 0.05): nếu Unity rung hơn, bớt một tầng kính.
- Tháp phải ngả nguyên khối. Trụ granit trong Unity đứt liên kết sớm thì tháp sụp thẳng và mất cú nằm dài.
- Nếu Unity khó hơn web: hạ `pierTnt` của T về 3.1 (ba quả; đo trên máy mô phỏng, cùng lúc gom ba thùng ra góc trước: 12/18), đừng thêm bom.
- Mặt tiền cửa hàng là hình gắn trên trụ góc, không phải khối: bấm vào kính có thể trúng trụ phía sau.
- 406 khối và 1757 mảnh trang trí: đo khung hình lúc tháp nằm.

## 7. Gợi ý vẽ cho Gemini
1. Vương miện vàng bóng, đá ruby và ngọc trai to, đọc được từ xa; vòm ruby ở giữa.
2. Ba tầng thân khác chất: đá ngà có cửa sổ viền vàng, khung thép thanh ruby, thân kính cột vàng; tầng cột vàng hở là khe sáng ngăn bệ với thân.
3. Sáu toà nhỏ cùng mái chóp vàng, thân ba chất khác nhau; chân granit sẫm và dày, mái hiên đỏ.
