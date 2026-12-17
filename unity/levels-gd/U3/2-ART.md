# U3 · Clock House (Slot 3 · L3) — Hồ sơ bản vẽ kiến trúc (U-41)

Nguồn spec: `unity/levels-gd/U3/1-GD-SPEC.md` (đã cập nhật U-46) · Kiểm che khuất: `unity/levels-gd/occ45.py` (lộ **8/8** chân ở cả hai dấu 45°, góc xa nhất **16.45 m** ≤ 17.7 m).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 22 px`)
| File | Nội dung |
|---|---|
| `clock-house-concept.png` | Phối cảnh diorama 3/4: tổ hợp hội trường chữ U ván trắng ngà, mái đỏ son, tháp đồng hồ trắng đứng trên 4 chân xanh-xám đậm lộ hoàn toàn trước sân rộng |
| `clock-house-elevation.png` | Mặt đứng tỷ lệ `1 m = 22 px`: tháp T 30 m (6+15+4+5 m), hội trường A 15 m, cánh B/C 13 m, tương phản chân sẫm vs vách trắng |
| `clock-house-plan.png` | Mặt bằng tỷ lệ `1 m = 22 px`: bố cục chữ U, khe 1 m giữa chân sau T và vách A, 8 điểm TNT mẫu, mũi tên đổ T → A gãy đôi |

## 2. Kích thước dựng hình (mét) cho builder U-42

### T · Tháp đồng hồ trên cổng 4 chân (`g7uClockHall`, `bg`/id riêng) — Tâm `(0, 1.5)`, cao **30.0 m**, ~90 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 4 chân cổng sẫm | `0.0 → 6.0` | Chân `0.85 × 0.85` tại `(±2.75, −2.0)` và `(±2.75, +5.0)` (nhịp **5.5 × 7.0 m** > 5 m) | `wpost` (**TRỤ CHỊU LỰC**, tách trước vách trắng A đúng **1.0 m** để không chạm nhầm) | `bgT1` |
| Dầm cổng & thanh chống chéo | `3.8 → 6.3` | Khung dầm `6.2 × 7.6` + thanh chống chéo về thân & về vách A | `wpost` + decor | `bgT1` |
| 3 tầng thân tháp ván trắng | `6.0 → 21.0` | `5.5 × 5.5` (3 tầng × `5.0 m`), gờ phân tầng ở `y = 11, 16 m`, cửa sổ đứng viền xanh-xám | `wwall`/`mdW` (**KHÔNG chịu lực** — TNT lên vách chỉ bung ván) | `bgT2` (rời trên cổng) |
| Tầng đồng hồ (4 mặt) | `21.0 → 25.0` | `5.8 × 5.8`, 4 mặt đồng hồ tròn Ø `2.9 m` ở 4 hướng (**không số, không chữ, không logo**) | `wwall` + decor mặt đồng hồ trắng viền đen, 12 chấm, 2 kim | `bgT2` |
| Chóp mái đỏ son | `25.0 → 30.0` | Đáy `6.6 × 6.6` thuôn thành chóp vuông ở `y = 30.0` + cột thu lôi nhỏ `30.8 m` | `g7roofL` (khối nặng đập xuyên giữa mái A) | `bgT2` |

### A · Hội trường ván trắng (`g7uClockHall`) — Tâm `(0, −7.5)`, cao **15.0 m**, ~120 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Khung cột + vách 2 tầng | `0.0 → 10.0` | `16.0 × 9.0` (X `−8.0..+8.0`, Z `−12.0..−3.0`); cột sẫm lộ ở 4 góc & nhịp `5.5 m` | `wpost` (cột sẫm) + `wwall` (ván trắng **không chịu lực**) | `bgA` |
| Ban công gỗ tầng 2 (decor) | `4.6 → 6.1` | Chạy dọc mặt tiền hai bên tháp (Z = `−3.0 → −2.2`) | Decor gắn mặt tiền tầng 2 | `bgA` |
| Mái hông đỏ son | `10.0 → 15.0` | Đáy `17.0 × 9.8`, nóc ngang dài `12.4 m` ở `y = 15.0` + 2 cửa mái nhỏ (decor) | `g7roofL` (bị tháp T đập gãy đôi ở giữa) | `bgA` |

### B, C · Hai nhà cánh đối xứng (`g7uWing`) — Tâm `(±13.0, 2.0)`, cao **13.0 m**, ~45 khối/cánh
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Thân 2 tầng ván trắng | `0.0 → 9.0` | `5.0 × 7.0` (Z `−1.5..+5.5`); 2 cột góc trước tại `(±13 ± 2.5, 5.5)` lộ 100 % | `wpost` + `wwall` (2 TNT ở 2 cột trước) | `bgB` / `bgC` |
| Mái dốc đỏ son | `9.0 → 13.0` | Đáy `6.0 × 7.6`, sống mái dọc Z | `g7roofL` | `bgB` / `bgC` |

## 3. Bảng màu & vật liệu (sRGB, chỉ gỗ)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| 4 chân cổng T & khung cửa/cột lộ | `wpost` | `#3E4E60` (xanh-xám đậm, bão hoà thấp) | Tương phản cực mạnh với vách trắng để mắt đọc ngay chân chịu lực |
| Vách ván ngang hội trường/tháp/cánh | `wwall` / `mdW` | `#F5F0E4` (trắng ngà ấm, không dùng `#FFFFFF`) | Đúng `STYLE-GUIDE.md`: `#FFF` dành riêng cho viền nhà bảo vệ |
| Mái tôn đứng đỏ son | `g7roofL` | `#C63E30` (đỏ son ấm) | Rất nổi bật trên nền trời xanh và vách ngà |
| Kính cửa sổ | `glass` | `#6F9DB5` (opaque theo `STYLE-GUIDE.md`) | — |
| Mặt đồng hồ | decor | Nền `#FFFDF8`, viền & kim `#2B2140` | **Tuyệt đối không số, không chữ, không logo** |

## 4. Lưu ý dựng cho Claude (U-42)
- **Giải bài toán chạm nhầm của L3 cũ bằng kiến trúc:** sân trước hoàn toàn trống (không sạp/bục che chân), 2 chân sau T nằm ở `z = −2.0` cách vách trắng A (`z = −3.0`) đúng `1.0 m`, và cánh B/C đặt ở `z = 2.0` (chỉ được phép trong khoảng `z = 0.5..2.0`, `z ≥ 3` sẽ che chân).
- **Khe A–B/C = `2.5 m`** theo X (`x = ±8.0` đến `±10.5`).
- **Tương phản đọc ngay bài học:** 10 TNT đặt lên vách trắng (A + thân T + cánh) phải ra **< 50 %** và tháp T vẫn đứng; 2 TNT vào 2 chân sau T làm tháp đổ thẳng về `−Z` đập xuyên giữa mái hội trường A.
