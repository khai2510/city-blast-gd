# Màn 7 · Grain Elevators · spec

Chặng gỗ. Bậc: nghỉ ("phá đã tay"). Figma: file "City Blast — Level Designs", trang "Màn 07 · Grain Elevators". Ảnh: `grain-elevators-fig.png`, `game-open.png`.

## Thẻ màn

| Mục | Nội dung |
|---|---|
| Cảm giác | "Mình vừa hạ cả một rừng tháp." |
| Ấn tượng | Mở màn là một bức tường 12 tháp cao kín khung; mỗi quả bom hạ một tháp, tháp ngã đè tháp bên cạnh. |
| Bài học | Không có (màn nghỉ trước màn khó 8). |
| Lần thử đầu thất bại | Hiếm. |
| Công trình | Tháp chứa ngũ cốc bằng gỗ ở ga xe lửa: thân vuông bọc ván màu, dải bảng trắng, nhà đầu tháp có chòi, ống xả. |
| Bố cục | Hai hàng 6 tháp so le dọc trục x, xoay góc nhìn yaw -0,6 cho hàng lùi chéo. Hàng trước thấp hơn, hàng sau cao hơn. |
| Cơ chế | Luật nghiêng, đế `weak-tip` (1 quả một tháp). Không cơ chế mới. |
| Bom và cách thắng | 13 TNT. Cao hơn dải gỗ 10–11 vì có 12 tháp; ghi lại để Khai chốt. |
| Cần kiểm tra | Số khối cả màn ≤ 450 (đo được 381). Khoảng cách tháp: 6,2 m thì nửa bom đạt 96% (quá dễ), 6,6 m thì 3 quả đạt 85%; chọn 7 m. |
| Tester kiểm thêm | Bot thường thắng từ 8/10. |

## Tham khảo (B2a)

Tháp chứa ngũ cốc bằng gỗ dọc đường sắt vùng đồng bằng: thân cao bọc ván, nhà đầu tháp, ống xả nghiêng. Chỉ lấy cảm hứng.

## Vật liệu (B2b)

| Phần | Vật liệu engine | Màu |
|---|---|---|
| 4 chân, giằng chéo, đế đá | `wpost` + trang trí | nâu gỗ, xám đá |
| Thân 2–3 tầng | `wwall` ván đứng | đỏ chuồng / vàng đất / xanh xám / xám (xen kẽ) |
| Dải bảng, thang | trang trí trên vách | trắng, đen |
| Nhà đầu tháp, chòi, ống xả | thân mái nhẹ + trang trí | màu thân, xám đá phiến, sắt |

## Phương án (B2c)

| Phương án | Cấu trúc bài học | Vật liệu | Đồ sộ | Cảm giác | Khác màn kề | Tổng |
|---|---|---|---|---|---|---|
| **A · 12 tháp ngũ cốc hai hàng (chọn)** | 5 | 5 | 4 | 5 | 4 | **23** |
| B · 12 chòi canh lưới 3×4 | 4 | 5 | 3 | 4 | 2 (lặp chòi canh màn 10) | 18 |
| C · 12 kho cảng vòng cung | 4 | 5 | 4 | 4 | 3 (lặp chủ đề biển màn 6) | 20 |

## Toà và tọa độ (mét)

| Hàng | z | x | Bộ dựng | Cao |
|---|---|---|---|---|
| Trước (6 tháp) | 7 | -17,5 … 17,5, cách 7 | wsElevator ns 2–3, sh 5,6 | 15,7–21,3 |
| Sau (6 tháp) | -11 | -14 … 21, cách 7 | wsElevator ns 3, sh 5,0–5,6 | 19,5–21,3 |

Bãi vàng: tâm (1,5, -2), r 25. Yaw -0,6.

## Kết quả đo (B4)

| Cổng | Kết quả |
|---|---|
| Đứng yên | 0% |
| 3 quả tốt nhất | 48% (đạt) |
| Nửa số bom | 63% (đạt) |
| Bot thường 10 lượt | 10/10 |
| Chiều cao | 15,7–21,3 m (dải "phá đã tay" 15–25) |
| Số khối | 381 (≤ 450) |
| Tester AI | chưa chạy |
