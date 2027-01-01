# Màn 65 · Painter's Row · phiếu (U-301)

**Bậc:** Nghỉ (sau màn Khó L64). **Bài:** không dạy gì mới. Cảm giác: "một góc ngõ chạm ba nhà, một quả là ba nhà đổ".
**Chữ:** `tip` trống · `dud` "One corner touches three houses!" · `ftip` **"One corner touches three houses."** (5 từ).

## Người chơi thấy gì
Chín nhà xưởng vẽ gạch sơn chín màu, cửa kính xưởng cao, vệt sơn loang trên tường đầu hồi, mái kính hắt sáng xiên. Thử đầu tiên: bấm vào chân nhà hàng trước, mỗi quả một nhà. Nhà đổ ra ngoài, hàng sau còn nguyên. Xoay máy thấy ngõ giữa: hàng sau lệch nửa nhà, nên một góc ngõ giáp ba nhà. Khoảnh khắc đẹp: hai hàng nhà gục vào ngõ, kính mái trượt xuống.
Khác màn kề: L64 ba tháp bê tông, L66 một khách sạn giật bậc. Khác L61: nhà gạch mái kính phẳng chứ không phải nhà gỗ mái dốc, hai hàng so le chứ không thẳng cột.

## Bố cục (toạ độ web)
Hai hàng so le, ngõ 2.0 m chạy theo x, bước nhà 5.2 m, khe 0.8 m. Nhà 4.4 × 5.2 m. Bãi (0, 0) r 19, góc xa nhất 14.0 m.
| Hàng | z | x | Cao |
|---|---|---|---|
| A (gần camera, 5 nhà) | +3.6 | −10.4 · −5.2 · 0 · 5.2 · 10.4 | 17.6 · 19.1 · 18.6 · 18.1 · 17.6 |
| B (xa, 4 nhà) | −3.6 | −7.8 · −2.6 · 2.6 · 7.8 | 19.1 · 18.6 · 18.1 · 17.6 |
Mặt tiền A quay z+, B quay z−.

## Kết cấu và màu
Kiểu mới `g7uStudio65` (`lv/K65-studio.js`): tầng trệt 6 cột gạch trên tấm kê đá nhỏ + 3 tường + sàn; hai tầng trên, mỗi tầng 4 cột + 3 tường + 1 tấm kính + sàn; một khối mái nhẹ. Cả nhà buộc thành một hộp, đứng rời trên tấm kê nên bị xô là đổ cả khối; gạch vỡ khi bị va từ 3.5 m/s.
Luật chân: `weak-tip`, `pierTnt 1`, `shove 7`.
Màu tường: `#E8735A`, `#F2B84B`, `#8CBF9A`, `#EFA3A0`, `#F6E3BE`, `#C7634F`, `#B79AC8`, `#E9975B`, `#6FAE97`; viền `#FFFAEE`; kính `#6FA3A0`; vệt sơn 6 màu `#E8503A` `#F6B232` `#7DB249` `#F08A9C` `#8E6BB0` `#3FA58C`. Không xanh dương.

## Lời giải
6 quả ở đợt 1, mỗi quả một cột quay ra ngõ: A1, A2, A4, A5, B1, B3. Web: 97.1 %.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Dồn vào 1 cột | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|---|
| 342 | 567 | 34 | 97.1 % (6 quả) | 38.6 % | 6/6 (TB 98.1) | 5/6 (TB 90.3) | 6/6 (TB 95.6) |
Đứng yên 8 s: 0 gãy, lệch 0.002.
Một lượt `thuong` thua ở 53 %: bắn thiếu quả rồi dồn cả đợt cuối vào hai nhà. Với 30 TNT vai `gioi` chỉ thắng 4/6 nên đã nâng lên 34.
Tự phá: bắn bừa vẫn thắng, đúng ý màn Nghỉ. Dồn hết vào một cột không thắng. Không nhà xanh nên không OOPS. Không có phần sót ngoài tầm với.

## Rủi ro khi sang Unity
- 342 khối, màn nặng nhất trong lô: đo khung hình lúc đổ trên máy thật trước khi chốt.
- Kính tầng trên là khối thật. Nếu kính hút nổ làm gãy cột cạnh (bẫy L45) thì đổi kính thành phần trang trí.
- Giữ `shatter 3.5` của `bk` / `bkw` trong bảng `defs` của JSON; mất số này thì nhà đứng cạnh không gãy theo.
- `shove 7` chỉ đẩy sàn tầng trệt; nếu đổ kém hơn web thì thử `shoveAll 1`.

## Gợi ý art
1. Phố hoạ sĩ buổi trưa: tường sơn no màu, cửa kính xưởng cao có bậu cây, vệt sơn loang ở đầu hồi.
2. Mái kính xiên là nét riêng của màn này: kính xanh ngọc, nan trắng, hắt sáng.
3. Ngõ giữa lát đá nhạt, vài giá vẽ và thùng sơn nhỏ sát chân tường, không che cột.
