# Yếu tố xuất hiện trước mốc ra mắt (D-blast-LAUNCH): phương án cho Khai (09/12)

Nguồn số: `src/g7hard/audit-live.js` chạy trên game sống ws-level (sweep 09/12, 58 màn, 0 lỗi trang); `check-order.js` = PASS.

## 1. Bộ kiểm đang dùng lịch mở khoá cũ

`audit-live.js` còn bảng mốc ngày 24/11: kính 20, cầu thang/nhiều đợt 35, thép 40, khối nặng 50. Lịch v2 Khai chốt 07/12 (thẻ trong `patch.js` INTRO_AT) là:
- kính chỉ là trang trí, không có thẻ;
- thẻ "nhiều đợt" ở màn 33;
- thẻ "thép" ở màn 36;
- khối nặng không có thẻ, mốc vẫn 50.

| Màn | Bậc | Yếu tố | Theo bảng cũ | Theo lịch v2 |
|---|---|---|---|---|
| 16 Doorstop Corner | Thường | kính | vi phạm (20) | đạt (kính = trang trí) |
| 17 Bathhouse | Thường | kính | vi phạm (20) | đạt |
| 31 Star Dome | Thường | nhiều đợt | vi phạm (35) | **vi phạm** (thẻ ở 33) |
| 33 Shell Hall | Nghỉ | nhiều đợt | vi phạm (35) | đạt (màn có thẻ) |
| 36 Harbour Crane | Nghỉ | thép | vi phạm (40) | đạt (màn có thẻ) |
| 37 Radio Mast | Thường | thép | vi phạm (40) | đạt (sau thẻ 36) |
| 38 Parachute Tower | Thường | thép | vi phạm (40) | đạt |
| 49 Long Legs | Thường | khối nặng | vi phạm (50) | **vi phạm** (mốc 50) |

Kết luận: theo lịch v2 chỉ còn **2 vi phạm thật**: màn 31 (nhiều đợt trước thẻ) và màn 49 (khối nặng trước mốc 50). Màn Khó/Boss được miễn như cũ.

## 2. Phương án

| | Làm gì | Vi phạm còn | Nhịp Khó/Nghỉ | check-order |
|---|---|---|---|---|
| **A** | Giữ thứ tự. Chỉ sửa bảng mốc trong bộ kiểm theo lịch v2 | 2 (31, 49) | không đổi | PASS |
| **B (khuyến nghị)** | Giữ thứ tự. Sửa bảng mốc theo v2; dời thẻ "nhiều đợt" từ 33 về 31 (Star Dome dạy đúng "mở vỏ trước, rồi phá lõi"); ghi mốc khối nặng là 49 | 0 | không đổi | PASS |
| **C** (đề xuất của Lead) | Đổi chỗ 37, 38 ra sau 40; đổi 49 ra sau 50 | 1 (31) | **hỏng**: 49↔50 đặt Boss Big Bow (SH) ngay sau Siêu khó 48 Five Eaves → hai màn Khó liền nhau (cấm, RULES §6). Dời 37/38 không cần, vì theo v2 hai màn này đã đạt | PASS |

Khuyến nghị **B**: không đổi thứ tự màn, không đổi nhịp. Chỉ dời một thẻ đã có và chỉnh hai con số mốc, không thêm yếu tố mới. Thẻ và mốc là quyết định của Khai, nên cần Khai đồng ý.
