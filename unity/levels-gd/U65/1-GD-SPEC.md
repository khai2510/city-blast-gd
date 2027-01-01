# Màn 65 · Painter's Row · phiếu (U-301)

**Bậc:** Thường (nhịp khó 01/01 13:55; trước đó là màn Nghỉ, cùng mặt bằng nhưng hai hàng cao bằng nhau và chân yếu). **Bài:** L3 "dọn hàng trước rồi mở hàng sau" + L5 "thứ tự nổ": nổ hai hàng cùng lúc thì chúng tựa nhau mà đứng.
**Chữ:** `tip` trống · `dud` "They lean on each other!" · `ftip` **"Clear one row, then the other."** (6 từ).

## Người chơi thấy gì
Chín nhà xưởng vẽ gạch sơn chín màu, cửa kính xưởng cao, vệt sơn loang trên tường đầu hồi, mái kính hắt sáng xiên. Năm nhà thấp đứng hàng trước, bốn nhà cao hơn một tầng đứng hàng sau trên chân cột to, giữa là một ngõ hẹp. Thử đầu tiên: rải bom khắp nơi. Nhà hai bên ngõ cùng ngả vào ngõ, chạm đầu nhau và tựa vào nhau mà đứng, nhìn vừa buồn cười vừa tức. Nhận ra: mỗi lần chỉ hạ một hàng. Hàng trước đổ ra phía mình, để lại khoảng trống, rồi hàng sau ngả vào đúng chỗ đó. Khoảnh khắc đẹp: cả dãy nhà cao gục xuống đống gạch nhiều màu, kính mái trượt theo.
Khác màn kề: L64 ba tháp bê tông, L66 một khách sạn giật bậc. Khác L61: ở đó nhà cứng xen giữa nhà yếu và chặn chuỗi; ở đây nhà cứng đứng thành một hàng sau lưng hàng yếu, phải dọn từng hàng.

## Bố cục (toạ độ web)
Hai hàng so le, ngõ 2.0 m chạy theo x, bước nhà 5.2 m, khe 0.8 m. Nhà 4.4 × 5.2 m. Bãi (0, 0) r 19, góc xa nhất 14 m.
| Hàng | z | x | Cao |
|---|---|---|---|
| A (gần camera, 5 nhà) | +3.6 | −10.4 · −5.2 · 0 · 5.2 · 10.4 | 17.6 · 19.1 · 18.6 · 18.1 · 17.6 |
| B (xa, 4 nhà) | −3.6 | −7.8 · −2.6 · 2.6 · 7.8 | 24.8 · 24.1 · 23.3 · 22.6 |
Mặt tiền A quay z+, B quay z−. Cả khu đều thấp nên không có toà ≥ 60 m: ngoại lệ của luật chung, giữ vì lệnh là đổi bậc mà không dựng lại toà.

## Kết cấu và màu
Kiểu `g7uStudio65` (`lv/K65-studio.js`): tầng trệt 6 cột gạch trên tấm kê đá nhỏ + 3 tường + sàn; hai tầng trên (hàng B ba tầng), mỗi tầng 4 cột + 3 tường + 1 tấm kính + sàn; một khối mái nhẹ. Cả nhà buộc thành một hộp, đứng rời trên tấm kê nên bị xô là đổ cả khối; gạch vỡ khi bị va từ 3.5 m/s.
- Hàng A: cột góc 0.85 m, 2 TNT một cột (`pierTnt 1.5`).
- Hàng B: cột góc 1.3 m, 4 TNT một cột (`pierTnt 3.6`), cao hơn một tầng.
Luật chân: `weak-tip`, `shove 7`: mất một cột góc là nhà ngả về phía đó.
Màu tường: `#E8735A`, `#F2B84B`, `#8CBF9A`, `#EFA3A0`, `#F6E3BE`, `#C7634F`, `#B79AC8`, `#E9975B`, `#6FAE97`; viền `#FFFAEE`; kính `#6FA3A0`; vệt sơn 6 màu `#E8503A` `#F6B232` `#7DB249` `#F08A9C` `#8E6BB0` `#3FA58C`. Không xanh dương.

## Lời giải
Hai đợt, 26 quả (72 % số TNT). Đợt 1: 10 quả, mỗi nhà hàng trước 2 quả vào một cột góc mặt phố, cả hàng đổ về phía camera. Đợt 2: 16 quả, mỗi nhà hàng sau 4 quả vào một cột góc phía ngõ, hàng sau ngả vào chỗ trống. Web: 27 → 98.1 %. Ở đợt 2 bắn cột phía lưng của hàng sau cũng được (27 → 98.2 %).

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Dồn vào 1 cột | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|---|
| 378 | 647 | 36 | 27 → 98.1 % | 5.4 % | 6/6 (TB 91.9) | 4/6 (TB 79.3) | 6/6 (TB 92.5) |
Đo với `KEEPHP=1`. Tổng 16/18 = 89 %, sát mép trên của dải Thường; không ai thắng ở đợt 1 (cao nhất 43 %). TNT dùng trung bình 28.6/36 = 80 %. Hai lượt thua của `thuong` dừng ở 52 % và 62 %.
Đứng yên 8 s: 0 gãy, lệch 0.004.
Tự phá: chỉ bắn từ ngõ, mỗi nhà hàng sau 4 quả (16 quả, 44 % số TNT): cột bên phải 95 %, cột bên trái 16 %, tức là hên xui vì hai hàng có thể tựa nhau mà đứng; đây là cách rẻ nhất tìm được. Nổ cả hai hàng vào ngõ một lượt (26 quả): 97 %. Hạ hàng sau trước rồi hàng trước (26 quả): 41 → 65 %, một nhà hàng trước nằm tựa vào đống gạch. Hàng sau mỗi cột 3 quả: không nhà nào đổ. 36 quả dồn một cột hàng sau: 6 %. Quét 24 chỗ tầng trệt của B2 và A3, mỗi chỗ 12 quả (một phần ba số TNT): cao nhất 42 %. Không nhà xanh nên không OOPS.

## Rủi ro khi sang Unity
- 378 khối, màn nặng nhất trong lô: đo khung hình lúc đổ trên máy thật trước khi chốt.
- Ngõ hẹp 2 m: hai nhà đối diện cùng ngả vào ngõ có thể tựa nhau mà đứng. Web có vài cách bắn bị kẹt như vậy; nếu Unity kẹt nhiều hơn thì hạ ngưỡng vỡ của gạch từ 3.5 xuống 3 m/s, không nới ngõ.
- Kính tầng trên là khối thật. Nếu kính hút nổ làm gãy cột cạnh (bẫy L45) thì đổi kính thành phần trang trí.
- Giữ `shatter 3.5` của `bk` / `bkw` trong bảng `defs` của JSON; mất số này thì nhà đứng cạnh không gãy theo.
- `shove 7` chỉ đẩy sàn tầng trệt; nếu đổ kém hơn web thì thử `shoveAll 1`.

## Gợi ý art
1. Phố hoạ sĩ buổi trưa: tường sơn no màu, cửa kính xưởng cao có bậu cây, vệt sơn loang ở đầu hồi.
2. Hàng sau cao hơn một tầng và chân cột to hơn hẳn: bọc đá sáng quanh chân cột để thấy ngay từ lúc hàng trước đổ.
3. Mái kính xiên là nét riêng của màn này: kính xanh ngọc, nan trắng, hắt sáng. Ngõ giữa lát đá nhạt, vài giá vẽ sát chân tường, không che cột.
