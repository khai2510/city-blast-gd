# L39 Sky Steps (Boss): chân thép + mép toà xanh (Level Art, 09/12 21:45)
Vấn đề (AI tester, thua xa 45–49 %): tháp thép đen Q "không thấy chân nào đã đứt"; 2 lần nổ trúng toà xanh (được bảo vệ).

| | Trước | Sau (lvart, chỉ nhìn) |
|---|---|---|
| 4 chân thép tầng trệt của Q | đen trên nền tháp đen, không tách ra được | dải sọc vàng `#FFB400` / mực `#2B2140` (4 vạch) quanh mỗi chân, như L50; gắn vào chính chân đó → chân bị cắt mang dải đi theo (thành mảnh vụn), chân còn dải đứng thẳng = chân còn |
| Toà xanh | chân toà sát chân tháp kính, mép không rõ | bó vỉa kem `#F3EEE4` 0,4 m quanh nền toà (cách 0,5 m) trên mặt đất |

`lv39-before-after.png` (trái trước / phải sau). Vật lý: lvart bật / tắt: spawn e1eb759b2ee3, rest 7a09bf4d1c5f; 58/58 màn bật = tắt.
Chưa làm (không phải trang trí): hiện vết nứt / máu của chân thép bị nổ mà chưa đứt (hp 300) → việc của Feel nếu cần.
Đo lại AI tester là việc của Level.

## Vòng 2 (21:55, Lead: tester tìm ra chân nhưng không biết chân nào đã đứt)
- Mỗi chân thép đứng trên một **bệ bê tông** `#8A8478` cao 0,5 m có **mép vàng** `#FFB400`, gắn vào **nền đất** (Q_base, không bao giờ di chuyển), không gắn vào chân.
- Chân bị cắt bay đi (mang dải sọc theo), bệ ở lại trơ trống → "bệ trống mép vàng = chân đã mất". Chân còn = bệ có chân sọc đứng trên.
- Dải sọc trên chân nâng lên 0,15 m để bắt đầu trên mặt bệ. `lv39-footings.png`.
- Không thêm hiệu ứng hay phần tử giao diện; bệ chân là chi tiết kiến trúc (như đệm đá của L7).
- Đề xuất cần Khai (KHÔNG làm): nếu sau đo vẫn khó, hiện "vết cắt" (đầu thép cụt sáng) ở chỗ chân đứt → hiệu ứng mới, của Feel.
- Vật lý: bật = tắt (e1eb759b2ee3 / 7a09bf4d1c5f); 58/58 màn.

## Vòng 10/12 (Lead: chân thép không thấy từ góc mở màn, tester 0/3)
- Nguyên nhân: 2 chân sau nằm đúng sau 2 chân trước (cùng x −14,3 / −11,7; z −4,3 sau −1,6). Màn ở danh sách yaw0, camera nhìn thẳng, nên chân sau gần như bị che hết.
- Đổi (chỉ phần nhìn): dải sọc ôm sát chân (+0,04, trước +0,14); chân sau sọc trắng/đen thay vì vàng/đen.
- Kết quả (`lv39-legs-before-after.jpg`): một vệt sọc trắng của chân sau ló ra cạnh mỗi chân trước. Có cải thiện nhưng **nhỏ**: phần nhìn chỉ làm được đến đây.
- Vật lý: spawn `e1eb759b2ee3`, rest `7a09bf4d1c5f`, trùng hash cũ; cả 58 màn 0 khác.
- Đề xuất (ngoài phần nhìn): bỏ L39 khỏi danh sách yaw0 (`wslv-lane-d.js`), mở màn yaw ≈ 0,35 như L14/L32, để 4 chân tách ra.

## Lưới 3×2 của Level (ws-level bc37355, Lead duyệt 10/12)
- Chỉ 3 chân thép hàng trước nhận sọc vàng/đen + đế; chân bê tông phía sau không có gì (`lv39-grid3x2-before-after.jpg`: trái lvart tắt, phải lvart c4a5e1c).
- Sửa c4a5e1c: phép chia chân trước/sau cần lệch ≥ 0,5 m (một hàng thép: sai số làm tròn đã làm chân trước nhận màu chân sau).
- Vật lý bản bc37355: lvart bật = tắt, spawn `b2de05aedc89`, rest `fce4de271fb2`.
