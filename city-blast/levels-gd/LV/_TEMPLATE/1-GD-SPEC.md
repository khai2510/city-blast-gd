# Màn NN · <Tên> · phiếu (RULES.md v1)

Chặng: <gỗ/gạch/bê tông…>. Bậc: <Dễ/Thường/Dạy/Nghỉ/Hard/Super Hard/Boss>. Slot: NN.
Phiếu: Lead viết → **Khai duyệt** (ngày, mã) → mới vẽ phương án → mới dựng (RULES §10).

## 1. Thẻ màn (Lead viết, Khai duyệt)
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | |
| Cảm giác | |
| Ấn tượng / khoảnh khắc "phê" | (cái người chơi sẽ nhớ; phải thấy được trong ảnh/clip, RULES §8) |
| Lần thử đầu thất bại vì | (cách chơi sai tự nhiên nhất) |
| Bom | N TNT (RULES §3); TNT dùng khi thắng mục tiêu: x–y |
| Dải thắng lần đầu | (RULES §2 theo bậc) |
| Mới trong màn này | không / 1 thứ theo lịch mở khoá (RULES §5) |

## 2. Kiến trúc (RULES §4)
| Mục | Nội dung |
|---|---|
| Phong cách + thời kỳ | |
| Dáng nhìn từ xa | |
| 3 chi tiết đặc trưng | 1. · 2. · 3. |
| Tầng / chiều cao toà chính | ≥ … m (tối thiểu chặng) |
| Toà phụ | số toà, chiều cao (≥ 12/15 m), kiến trúc mỗi toà |
| Vật liệu | |
| Ảnh tham khảo (2–3) | |
| Khác màn kề | kiến trúc / bố cục / bài học khác màn NN−1 và NN+1 thế nào |

## 3. Phương án vẽ (3, chọn 1)
| Phương án | Bài học | Kiến trúc | Đồ sộ | Cảm giác | Khác màn kề | Tổng |
|---|---|---|---|---|---|---|

## 4. Bố cục và tọa độ
Trục / đối xứng / hàng (RULES §6). Không yaw riêng cho màn (CAM-ONE).
| Toà | Bộ dựng | x | z | Cao | Vật liệu |
|---|---|---|---|---|---|

## 5. Bảng cổng (RULES §9) — số đo, không ghi "ok"
| # | Cổng | Ngưỡng | Kết quả | Đạt |
|---|---|---|---|---|
| 0 | phiếu + hình chốt | có, đã duyệt | | |
| A | lv.js check | exit 0 | | |
| 1 | đứng yên | 0 gãy, 0 % | | |
| 2 | 1 TNT | không đổ toà cần nhiều quả | | |
| 3 | 3 quả tốt nhất | < 50 % | | |
| 4 | nửa số bom | < 85 % | | |
| 5 | sai bài học | < 80 % | | |
| 6 | bot thường lần đầu (≥ 10) | dải bậc | | |
| 7 | TNT dùng khi thắng | dải bậc | | |
| 8 | tester AI (≥ 3) | dải bậc, phê ≥ 4/5 | | |
| 9 | perf / physprof | | | |
| 10 | điểm kiến trúc (người chấm độc lập) | mỗi mục ≥ 4 | | |
| 11 | phê (RULES §8) | sập lớn ≥ 50 %, có dây chuyền | | |

Vòng chỉnh: 1 / 2 (tối đa 2, RULES §10). Lead kiểm lại: <commit, ngày, kết quả>.

## 6. Bài học ghi lại
(Khai chê gì → dòng LEARNINGS §5 + phép đo lv.js mới)
