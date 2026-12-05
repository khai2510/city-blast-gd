# Màn 5 · Red Barn · spec

Chặng gỗ (màn 1–10). Bậc: Thường (màn dạy). Figma: file "City Blast — Level Designs", trang "Màn 05 · Red Barn" (ảnh: `red-barn-fig.png`).

## Thẻ màn

| Mục | Nội dung |
|---|---|
| Cảm giác | "Mình điều khiển được cú đổ." |
| Ấn tượng | Chuồng đỏ 17,8 m ngã chéo về phía sau-phải, đè đổ liên tiếp 3 silo thẳng hàng. |
| Bài học | Nhắm hướng đổ: phá hai chân cạnh nhau phía nào thì toà ngã về phía đó. |
| Lần thử đầu thất bại | Phá chân trái hoặc trước: chuồng ngã ra bãi trống, 3 silo còn nguyên. Người chơi thấy silo đứng và hiểu phải cho chuồng ngã về phía silo. |
| Công trình | Chuồng gambrel kiểu Hà Lan trên tầng trệt chân gỗ; silo gỗ ghép thanh có đai sắt và nắp vòm. |
| Bố cục | Chuồng ở trước-trái (trục camera). Ba silo trên một đường chéo lùi về sau-phải, nằm trong tầm ngã của chuồng; silo sau nằm trong tầm ngã của silo trước. |
| Cơ chế | Luật nghiêng (đã có). Không cơ chế mới. |
| Bom và cách thắng | 12 TNT. Đúng cách: 2 (chuồng) + 0–4 (silo sót) ≈ 4–8 quả. Sai hướng: 2 + 3 × 2 = 8 quả và không còn chuỗi, cộng quả hụt → thiếu. |
| Cần kiểm tra | Chuồng ngã chéo có đè đúng S1, S2; S2 có đè S3; một chân silo không làm đổ silo. |
| Tester kiểm thêm | Đổ sai hướng (chân trái/trước trước tiên) thì không đạt 80% với số bom còn lại theo kịch bản bot giỏi. |

## Tham khảo (B2a)

| Kiểu công trình | Lấy gì | Nguồn |
|---|---|---|
| Chuồng gambrel kiểu Hà Lan | mái hai độ dốc, cửa cỏ khô chéo chữ X, chòi thông gió trên nóc | landscape.uvm.edu (barn styles) |
| Chuồng dựa dốc Pennsylvania | chụp cỏ khô ở đỉnh hồi | pa.gov, PHMC field guide (barn types) |
| Chuồng tròn kiểu Shaker | (không dùng: lặp dáng tròn với màn 4) | wikipedia.org/wiki/Round_barn |
| Silo gỗ ghép thanh | thân ván đứng, đai sắt, nắp vòm | dahp.wa.gov (Heritage Barn Register types) |

Chỉ lấy cảm hứng: không tên thật, không logo, không dựng y hệt.

## Vật liệu (B2b)

| Phần | Vật liệu engine | Màu |
|---|---|---|
| Chân chuồng 3×3 (bỏ cột giữa), giằng chéo | `wpost` (1 quả / chân) | nâu gỗ đậm |
| Đế cột | đá, trang trí trên đế | xám đá |
| Vách 3 tầng chuồng | `wwall`, ván đứng | đỏ chuồng, viền trắng |
| Cửa cỏ chéo X, cửa sổ, chụp cỏ khô | trang trí trên vách | trắng |
| Mái gambrel, chòi, chong chóng | thân mái nhẹ `g7roofL` + trang trí | xám đá phiến, trắng |
| Chân silo 4 cột, giằng | `wpost` | nâu gỗ |
| Thân silo 3 tầng ngắn | `wwall` + 16 thanh ván + đai sắt (trang trí) | gỗ mật ong, đai xám |
| Nắp silo | thân mái nhẹ, vòm | xám than |

## Phương án (B2c)

| Phương án | Cấu trúc bài học | Vật liệu | Đồ sộ | Cảm giác | Khác màn kề | Tổng |
|---|---|---|---|---|---|---|
| **A · Chuồng gambrel trên chân gỗ (chọn)** | 5 | 5 | 4 | 5 | 3 | **22** |
| B · Chuồng dựa dốc, tầng nhô | 3 | 5 | 4 | 4 | 4 | 20 |
| C · Chuồng tròn 12 cạnh | 3 | 5 | 4 | 4 | 2 | 18 |

Lý do chọn A: chân lộ hết nên hướng đổ đọc được ngay; silo thẳng hàng đúng tầm ngã. Lấy thêm từ B: chụp cỏ khô ở đỉnh hồi. Ảnh: `opt-a.jpg`, `opt-b.jpg`, `opt-c.jpg`.

## Kích thước và tọa độ (B2d, mét; +z là phía camera)

| Toà | Tâm (x, z) | Kích thước | Chiều cao | Ghi chú |
|---|---|---|---|---|
| A chuồng | (-6, 0) | 12 × 11,2 (hx 6, hz 5,6) | 17,8 (chân 4,6 + 3 tầng × 4,2 + mái) | 8 chân lưới 3×3 bỏ cột giữa, cách 5,5–5,6 m; đế `stiff-tip` reach 1,6 |
| S1 silo | (5, -10) | đường kính 7,2 (r 3,6; cùng cỡ cho cả 3) | 10,5 (59%) | 4 chân cách 7,2 m; cần 2 chân cạnh nhau |
| S2 silo | (11, -16) | như S1 | 10,5 | |
| S3 silo | (17, -22) | như S1 | 10,5 | |

Bãi vàng: tâm (3, -8), r 24. Không còn nhà phía trước (không có vai trong bài học).
