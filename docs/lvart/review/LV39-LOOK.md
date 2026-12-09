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
