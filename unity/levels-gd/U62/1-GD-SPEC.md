# Màn 62 · Ribbon House · phiếu (U-301)

**Bậc:** Thường. **Bài:** L2 "đổ dây chuyền": đẩy từ đầu dãy thì cả dãy ngã, đẩy giữa dãy thì đầu cao còn đứng.
**Chữ:** `tip` trống · `dud` "Which end falls into the others?" · `ftip` **"Push the row from its end."** (6 từ).

## Người chơi thấy gì
Một chung cư dài cong nhẹ, ban công trắng chạy liền như dải ruy băng, mái xuống thấp dần từ trái qua phải. Nhìn kỹ dưới chân thấy năm đoạn rời: bốn đoạn thấp đứng trên cột trắng mảnh, đoạn cao nhất ở đầu xa đứng trên hai cột đá to có đai. Thử đầu tiên: bắn mấy cột mảnh gần mình. Các đoạn thấp ngã, đầu cao vẫn đứng, người chơi dừng quanh 35–45 %. Nhận ra: đầu cao cần cả hai cột, cột thứ hai ở mặt sau nên phải xoay máy. Cắt đủ hai cột thì đầu cao ngã vào đoạn kế và năm đoạn đổ lần lượt. Khoảnh khắc đẹp: dãy nhà ngã nối nhau như một hàng sách.
Khác màn kề: L61 khối chợ nhà thấp, L63 tháp gạch và trường xanh. Khác L66 (khách sạn giật bậc, một khối liền, nổ dưới đầu nặng): ở đây năm đoạn rời ngã nối nhau.

## Bố cục (toạ độ web)
Năm đoạn dọc trục x, bước 7.0 m, khe 2.6 m (ban công che khe), lệch z theo cung võng 3.2 m. Bãi (0, 0) r 20, góc xa nhất 17.1 m.
| Đoạn | A | B | C | D | E |
|---|---|---|---|---|---|
| (x, z) | (−14, −1.6) | (−7, 0.8) | (0, 1.6) | (7, 0.8) | (14, −1.6) |
| Cao (m) | 62 | 57 | 52 | 47 | 42 |
| Hai cột phía x+ | to 1.9 m | mảnh 1.0 m | mảnh 1.0 m | mảnh 1.0 m | mảnh 1.0 m |
Mỗi đoạn 4.4 × 8 m.

## Kết cấu và màu
Kiểu mới `g7uRibbon62` (`lv/K62-ribbon.js`): tầng trệt 7 m gồm lõi cầu thang dày 1.2 × 3.8 m ở phía x− (hai tấm, 8 TNT một tấm), hai cột ở phía x+ (đoạn A 5 TNT một cột, các đoạn khác 2 TNT), kính cửa hàng chỉ là hình. Phía trên 5–6 đoạn lõi rỗng, hai khối một tầng.
Luật chân: A `stiff-tip` `reach 4` (mất cả hai cột mới ngả), B–E `weak-tip` (mất một cột là ngả), `shove 2`, `pierTnt` A 4.6, B–E 1.8; lõi cầu thang có máu riêng `hpK`.
Màu: tường đầu hồi chuyển dần `#DF7650` → `#E8925A` → `#EDA95F` → `#F0BE70` → `#F2CF86`, ban công `#FBF7EC`, kính xanh ngọc `#5E8F92`. Không xanh dương.

## Lời giải
10 quả ở đợt 1 (42 % số TNT): 5 quả mỗi cột to của đoạn A. Web: 90.9 %. Cách rẻ hơn không có: 4 quả mỗi cột không đủ.

## Số đo (web)
| Khối | Mối nối | TNT | Lời giải | Mù 6 lượt `moi` | `thuong` | `gioi` |
|---|---|---|---|---|---|---|
| 106 | 126 | 24 | 90.9 % | 6/6 (TB 90.2) | 4/6 (TB 75.2) | 5/6 (TB 81.5) |
Đứng yên 8 s: 0 gãy, lệch 0.014.
Đo với `KEEPHP=1` (vết nứt giữ giữa các đợt như Unity). Tổng 15/18 = 83 %, đúng dải Thường; TNT dùng trung bình 18.4/24 = 77 %. Vai `gioi` kém `moi` 1 lượt.
Bắn một cột của từng đoạn (2 quả): B 44.7 %, C 36.4 %, D 18.1 %, E 9.8 %; đoạn A mất một cột thì vẫn đứng (0.8 %).
Tự phá: dồn 12 quả vào một cột to của A: 0.8 %. 4 quả mỗi cột to: 0 %. Đẩy B trước (2 quả) rồi 10 quả vào hai cột của A: 44.7 → 98.7 %, vẫn thắng nhưng mất hai đợt và 12 quả.
Lối rẻ còn sót (quét thêm 01/01 chiều): 6 quả dồn một chỗ trên thân hoặc cột nhà B, C hay thân A thắng 87–93 % ở 6 trong 124 cách thử, 8 quả ở 14 trong 48 cách (ví dụ 4 + 4 quả vào hai cột mảnh của B: 90 %). Lý do: gốc nhà B văng ngược, đập gãy chân A. Đã thử thân chắc 12 TNT, mối nối `core`, nặng hơn 1.5–2.5 lần: vẫn còn 6–10 cách và bot lên 17/18. Nới khe A–B từ 2.6 lên 4.0 m: còn 4 trong 105 cách, nhưng A ngã có lúc hụt B nên bot còn 12/18 (67 %, dưới dải). Giữ khe 2.6 m. Ba vai bot không bắn vào thân nên không đo được lối này; khi sang Unity cần thử riêng cách 4 + 4 quả vào B.

## Rủi ro khi sang Unity
- Chuỗi dựa vào cột mảnh gãy khi đoạn bên dựa sang (chịu nén `c`). Unity có thể chỉ nghiêng rồi tựa nhau: xem đoạn B, C có gục hẳn không. Nếu tựa nhau thì giảm cột mảnh còn 0.9 m, không tăng TNT.
- Các đoạn cách nhau 2.6 m, ban công trang trí chồng lên nhau ở khe: kiểm hình lúc đổ.
- Đứng yên: mỗi đoạn chỉ có lõi và hai cột, lệch trên web 0.014.
- Mảnh của đoạn B văng ngược có thể làm nứt cột đoạn A (trên web có): chấp nhận được, chỉ làm màn dễ hơn chút.

## Gợi ý art
1. Dải ban công trắng liền mạch là nét chính, chậu cây xanh rủ cách tầng.
2. Tường đầu hồi chuyển màu từ đất nung sang vàng mơ theo dãy để đọc ra thứ tự ngã.
3. Đoạn cao nhất đứng trên hai cột đá to có đai, các đoạn khác trên cột trắng mảnh: nhìn là biết chỗ nào tốn bom.
