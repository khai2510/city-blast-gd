# L13 Canal Warehouses: lượt soát nhìn chính thức + cổng 10 (Level Art, 09/12 19:50)
Bản: next aaf400e (lane B; tháp 48 m, 22 TNT). Camera chuẩn 393×852.

| Mục | Kết quả |
|---|---|
| Điểm yếu thấy | CÓ: chân tháp lộ trong khe giữa B và C, ở cuối kênh |
| Vật lý giữ nguyên | lvart bật / tắt: spawn 6c4ad5e82160, rest 029974c77fb0; 58/58 màn bật = tắt |
| Trước / sau | `lv13-before-after.png` (slot 13 cũ → mới), `lv13-decor-before-after.png` (trang trí lvart: trái tắt, phải bật) |

## Cổng 10 (người chấm độc lập; mỗi vòng dùng một agent mới)
| Vòng | Đọc | Chi tiết | Tỷ lệ | Không đồ chơi | Khớp hình | Kết quả |
|---|---|---|---|---|---|---|
| bản lane B | 4 | 2 | 3 | 3 | 3 | TRƯỢT |
| lvart r1 | 4 | 3 | 3 | 3 | 4 | TRƯỢT |
| lvart r2 (cuối) | 4 | 3 | 3 | 3 | 4 | TRƯỢT |

## Chỉnh nhìn lvart (r1 + r2, chỉ bề ngoài)
- tháp: dải đá kem mỗi 3 tầng; gờ đỉnh kem; trụ góc gạch sẫm theo tầng; cửa sổ hoa hồng tròn (vòng kem, kính sẫm, chữ thập) thay ô cửa vuông; chân đá granite sẫm có gờ kem; cửa vòm cao viền kem ở mặt kênh; mũ 4 tháp góc to 1,7 lần
- kho: gạch ấm hơn một nấc so với tháp; gờ bậc đầu hồi kem dày hơn
- chóp đồng xanh để nguyên (đổi màu từng mảnh làm vỡ chóp → bỏ)

## Giới hạn do bố cục / cấu trúc / camera (không sửa bằng trang trí)
1. Camera nhìn dọc kênh nên chỉ thấy đầu hồi rộng 7 m của kho; tường dài có cửa nâng hàng + dầm tời quay ngang, không thấy (chi tiết 3).
2. Tháp vuông 12 × 12 m, 13 tầng như nhau: thân trông như khối hộp (bề rộng cần cho bài "quét").
3. Kênh là dải nền phẳng: không có kè, không có độ sâu; cầu chờ Khai.
4. Khoảng 35 % màn hình dưới là cỏ (camera, fx1237).
Đã dùng 2 vòng chỉnh nhìn = hết hạn mức (RULES §10.4).

## Dấu TNT trên gạch đỏ (Lead 19:36, next b8a7592, camera B, dấu 25 px)
Đo trên ảnh 393 px (2x), dấu TNT ở thân tháp và gạch ngay bên cạnh:
| Phương án | Tương phản dấu vs nền |
|---|---|
| hiện tại | TNT (191,71,60) vs gạch (143,93,77): **1,08 : 1** (gần như cùng độ sáng) |
| `?lookrim=1` (có sẵn, D-blast-TF6 đang tắt) | viền trắng quanh dấu vs gạch: **5,5 : 1** (`lv13-tnt-contrast-rim.png` trái tắt / phải bật) |
| gạch sẫm hơn (lvart tint bk/bkw) | không đổi (1,09): gạch có vân, bỏ qua tint; phải đổi màu từng mảnh trang trí ở cả 7 toà → nhiều rủi ro, ít lợi |
Đề xuất: bật lại viền của dấu (chỉ phần viền sprite của K4, không phải viền khối) cho mọi màn. Đây là quyết định của Khai (TF6).
