# Chân dễ đọc (L3, L5, L7, L8, L44) + nền xanh dương (GD-42) · 10/12

## 1. Chân dễ đọc, cờ `?lvlegs=1` (mặc định TẮT, Lead quyết)
Chỉ đổi màu, không vật mới, không viền, không gì riêng ở chỗ đặt TNT. Hash vật lý không đổi (cờ tắt = bản cũ; 58 màn 0 khác).
- 3 / 5 / 7 / 8: cột chân gỗ tầng trệt (wpost, chạm đất, cao > 2 m) cùng thanh giằng của nó chuyển sang màu gỗ tẩm dầu sẫm `#3E2C20`. Trước đó chân cùng màu nâu `#8a5a33` với thân nhà (ở L7 chân còn SÁNG hơn tường).
- 44: dải lõi trên bục (đã có, chỉ ở các tầng bục) và lõi chuyển màu than; tấm bê tông của bục nhạt hơn.

Số đo: tỉ lệ tương phản (WCAG) giữa độ sáng trung vị của điểm ảnh chân và của điểm ảnh tường các tầng trên, ở góc mở màn 393 px. Mặt nạ lấy bằng `?lvlegdbg=1/2` (tô chân đen / trắng, tường xanh lơ); công cụ ở `docs/lvart/tools/`.

| Màn | Cờ tắt | Cờ bật | Ảnh |
|---|---|---|---|
| 7 Grain Elevators | 1,22 | **1,80** | `legs-l7-before-after.jpg` |
| 5 Red Barn | 1,75 | **2,82** | `legs-l5-…` |
| 8 Coaling Tower | 1,56 | **2,53** | `legs-l8-…` |
| 3 Market Hall | 3,20 | **4,83** | `legs-l3-…` |
| 44 Glass Spine | 3,01 | **3,86** | `legs-l44-…` |

Giới hạn: L7 chân vẫn mỏng (≈ 5 px), màu chỉ giúp đến 1,8. L44: lõi tầng trệt vẫn sau mặt tiền cửa hàng; dải sẫm chỉ ở tầng bục trên. Muốn hơn nữa phải đổi khối (Level).

## 2. GD-42 nền xanh dương dưới toà cần phá (bật thẳng, chỉ đổi màu nền)
Quét L1–14 (decor của các khối nền, màu xanh dương):
- **L4 Lighthouse**: E, F đứng trên ô `#4c8db0` (màu ô toà được bảo vệ) → lát đá trung tính `#B9B2A6`. `gd42-l4-before-after.jpg`.
- **L6 Seaside Pier**: nước dưới cả 6 toà cùng `#4c8db0` → nước biển xám-xanh rêu `#4F7C78` (giữ ý cầu cảng). `gd42-l6-before-after.jpg`.
- L13 Canal Warehouses: kênh `#3f7f86` xanh ngọc, khác màu ô bảo vệ → để nguyên.
- Còn lại (1–3, 5, 7–12, 14): không có nền xanh.
- Lưu ý L6: chính 3 toà cầu cảng sơn xanh dương; nếu tester vẫn né thì cân nhắc đổi màu thân toà.
Vật lý: 58 màn 0 khác.

## 3. Lead duyệt 10/12 (2c4fde5)
- Chân dễ đọc **bật mặc định** cho L3, L5, L7, L8; `?lvlegs=0` để tắt. L44 vẫn chỉ với `?lvlegs=1` (Level chạy tester).
- L6: tường / mái 3 toà cầu cảng `#3d8cb0` (xanh dương như ô bảo vệ) → xanh xô thơm `#6B8A5E`. `gd42-l6-houses-before-after.jpg` (trái: trước, giữa: sau, phải: L7 mặc định mới).
- Vật lý: 58 màn 0 khác so với bản trước (spawn/rest).
