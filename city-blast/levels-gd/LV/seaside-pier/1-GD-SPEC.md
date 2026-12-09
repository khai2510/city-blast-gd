# Màn 6 · Seaside Pier · spec

Chặng gỗ. Bậc: Thường. Figma: file "City Blast — Level Designs", trang "Màn 06 · Seaside Pier". Ảnh: `seaside-pier-fig.png`, `game-open.png`.

## Thẻ màn

| Mục | Nội dung |
|---|---|
| Cảm giác | "Chọn đúng phía, một cú quét đổ cả hai toà." |
| Ấn tượng | Nhà hát vòm 27,8 m giữa cầu tàu ngã sang bên, đè sập nhà tắm biển cao nhất. |
| Bài học | Chọn phía đổ để quét được nhiều nhất. (Thẻ gốc là "khởi động chuỗi domino"; đo trong engine cho thấy nhà gỗ nhẹ ngã vào nhau không làm nhà sau đổ, nên đổi sang cú quét của toà nặng.) |
| Lần thử đầu thất bại | Phá rời từng nhà: 5 toà × 2 quả = 10 quả, vừa hết bom, không còn chỗ sai. |
| Công trình | Nhà tắm biển kiểu Victoria trên cọc gỗ (ván trắng, viền xanh/đỏ, mái che sọc, mái hồi dốc); nhà hát cầu tàu có vòm xanh và 4 tháp góc. |
| Bố cục | Một cầu tàu thẳng hàng theo trục x, xoay góc nhìn yaw -0,6 cho hàng lùi chéo vào khung dọc. Nhà vòm đứng giữa: bên trái 3 nhà tắm, bên phải nhà tắm cao nhất. |
| Cơ chế | Luật nghiêng (đã có). Không cơ chế mới. |
| Bom và cách thắng | 10 TNT. Đúng cách: nhà vòm 2 + 3 nhà còn lại × 2 = 8 quả. Phá rời: 10 quả. |
| Cần kiểm tra | Chuỗi domino giữa các nhà gỗ: không lan (đã đo); cú quét của nhà vòm: lan sang 1 nhà mỗi phía. |
| Tester kiểm thêm | Phá rời từng nhà không được dư bom. |

## Tham khảo (B2a)

Cầu tàu nghỉ mát và nhà tắm biển cuối thế kỷ 19 ở các thị trấn ven biển: nhà gỗ trên cọc, mái che sọc, nhà hát vòm ở đầu cầu. Chỉ lấy cảm hứng, không tên thật, không dựng y hệt.

## Vật liệu (B2b)

| Phần | Vật liệu engine | Màu |
|---|---|---|
| Cọc 2×2 (cách 5 m) | `wpost` | nâu gỗ |
| Vách các tầng | `wwall`, ván ngang | trắng, kem |
| Viền góc, mái che sọc, lan can | trang trí trên vách | xanh biển hoặc đỏ, trắng |
| Mái hồi | thân mái nhẹ + trang trí | xanh biển hoặc đỏ |
| Nhà hát vòm | bộ dựng nhà cầu tàu có sẵn (cọc 2×2 lớn, 6 tầng, vòm, 4 tháp góc) | trắng, vòm xanh ngọc |
| Mặt nước, sàn cầu | trang trí trên đế | xanh nước, gỗ |

## Phương án (B2c)

| Phương án | Cấu trúc bài học | Vật liệu | Đồ sộ | Cảm giác | Khác màn kề | Tổng |
|---|---|---|---|---|---|---|
| A · Tháp trượt sọc đỏ trắng | 5 | 5 | 4 | 5 | 3 (lặp sọc của hải đăng màn 4) | 22 |
| **B · Nhà tắm biển kiểu Victoria (chọn)** | 4 | 5 | 4 | 5 | 5 | **23** |
| C · Chòi cứu hộ + hải đăng | 5 | 5 | 3 | 4 | 2 (lặp hải đăng) | 19 |

## Toà và tọa độ (mét)

| Toà | Bộ dựng | Tâm x | Cao | Đế |
|---|---|---|---|---|
| B nhà tắm 2 tầng | wsBathHouse ns 2, hx 3 | -25 | 11,3 | stiff-tip |
| C nhà tắm 3 tầng | wsBathHouse ns 3 | -17 | 14,7 | stiff-tip |
| D nhà tắm 4 tầng | wsBathHouse ns 4 | -9 | 18,1 | stiff-tip |
| A nhà hát vòm | wsPierPavilion pn 2, pw 1,4, ns 6 | 4 | 27,8 | stiff-tip, shove 2 |
| E nhà tắm 5 tầng | wsBathHouse ns 5 | 18,5 | 21,5 | stiff-tip |

Mọi toà ở z = 0. Bãi vàng: tâm (-3,5, 0), r 25. Yaw màn -0,6.

## Kết quả đo (B4)

| Cổng | Kết quả |
|---|---|
| Đứng yên | 0% |
| 3 quả tốt nhất | 49% (đạt, < 50%) |
| Nửa số bom | 54% (đạt, < 85%) |
| Bot thường 10 lượt | thắng 10/10 lần đầu (trên dải 80–90%: hơi dễ) |
| Bot giỏi | thắng, dùng 9/10 quả |
| Chiều cao | cao nhất 27,8 m (dải gỗ 25–40), thấp nhất 11,3 m (≥ 10) |
| Tester AI | chưa chạy |
