# Màn 14 · Crescent Row · phiếu (RULES.md v1, D-blast-LVPROC3 lane B)

Chặng: gạch. Bậc: **Thường (N)**. Slot: 14 (dữ liệu gốc và tên cũ "Old Tock Row").
Phiếu: lane B viết → Lead duyệt (LVPROC3). Hình chốt: tờ chặng `CH12-20/CH12-20-sheet.jpg` màn 14 phương án **B** (Khai đồng ý 08/12) + ART-BRIEF Level Art (`art/layout-14.png`) → `crescent-row-fig.png`.

## 1. Thẻ màn
| Mục | Nội dung |
|---|---|
| Bài học 1 câu | **L1 · Ngắm hướng đổ** (+ dây chuyền): phá hai chân một bên tháp, tháp đổ ngang vào dãy nhà liền vách, dãy đổ theo. |
| Cảm giác | Vòng cung nhà phố Georgian gạch vàng quanh bãi cỏ bầu dục, giữa là toà tháp đồng hồ có portico 4 cột. |
| Ấn tượng | Tháp 45 m đổ ngang, các nhà liền vách ngã nối nhau dọc vòng cung. |
| Lần thử đầu thất bại vì | Nổ chân trước tháp: tháp đổ xuống bãi cỏ (không trúng nhà nào), còn phải phá từng nhà. |
| Bom | 22 TNT (RULES §3 > 20). Mục tiêu TNT dùng khi thắng 70–80 %. |
| Dải thắng lần đầu | 80–90 % (Thường, D ≈ 15: sau 13, trước 15 Nghỉ). |
| Mới trong màn này | không (gạch; bãi cỏ, lối sỏi = mặt đất trang trí). |

## 2. Kiến trúc (RULES §4)
| Mục | Nội dung |
|---|---|
| Phong cách + thời kỳ | Dãy nhà vòng cung Georgian cuối thế kỷ 18 – đầu 19 (cảm hứng chung, không chép, không tên thật). |
| Dáng nhìn từ xa | Vòng cung giật cấp đối xứng, cao nhất ở giữa (tháp đồng hồ mái vòm). |
| 3 chi tiết đặc trưng | 1. portico 4 cột trắng + trán tường tam giác · 2. tầng đồng hồ 4 mặt trơn + vòm đá phiến + đèn lồng trắng · 3. mái mansard đá phiến có cửa mái, ống khói đỏ, ban công sắt tầng 2. |
| Toà chính | A tháp 12 tầng, 9 × 9 m, ≥ 45 m. |
| Toà phụ | B/C 6 tầng ≈ 23 m · D/E 6 tầng ≈ 23 m · F/G nhà đầu vòng cung 5 tầng ≈ 19 m (cửa vòm lớn mặt bên). |
| Vật liệu | gạch (trụ `bk`, tường `bkw`, sàn `mdB`), mái nhẹ `g7roofL`; đá kem, đá phiến, sắt đen = trang trí. |
| Khác màn kề | 13: Gothic gạch đỏ, trục + kênh, L2. 14: Georgian gạch vàng, vòng cung, L1 + dây chuyền. 15: chữ U + toà xanh. |

## 3. Bố cục (đối xứng, không yaw riêng)
| Toà | Bộ dựng | x | z |
|---|---|---|---|
| A tháp | `wsbCrescentTower` hx 4,5, ns 12 | 0 | −14 |
| B / C | `wsbTerrace` 6 × 7 m | ∓7,5 | −11,5 |
| D / E | `wsbTerrace` 7,5 × 7 m (sẫm) | ∓14,25 | −6,5 |
| F / G | `wsbTerrace` 3,2 × 7 m, đầu vòng cung | ∓19,6 | 0,5 |
Nhà liền vách theo x (khe 0–0,5 m): không che chân nhau, khối xa trục gần camera hơn.
