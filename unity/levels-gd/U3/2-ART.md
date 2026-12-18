# U3 · Clock House (Slot 3 · L3) — Hồ sơ bản vẽ kiến trúc (U-41 · U-49 · U-59)

Nguồn spec: `unity/levels-gd/U3/1-GD-SPEC.md` (đã cập nhật U-46) · Kiểm che khuất: `unity/levels-gd/occ45.py` (lộ **8/8** chân ở cả hai dấu 45°, góc xa nhất **16.45 m** ≤ 17.7 m).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 22 px`)
| File | Nội dung |
|---|---|
| `clock-house-concept.png` | Phối cảnh diorama 3/4: tổ hợp hội trường chữ U ván trắng ngà, mái đỏ son, tháp đồng hồ trắng đứng trên 4 chân xanh-xám đậm lộ hoàn toàn trước sân rộng |
| `clock-house-elevation.png` | **Mặt đứng phương án chọn (PA2)**, tỷ lệ `1 m = 22 px`: tháp đồng hồ 4 trụ góc + tầng đồng hồ nhô & lồng chuông 30 m (`LANDMARKS.md #1`), hội trường 15 m có cửa mái & ban công, 2 cánh 13 m có mái hiên |
| `clock-house-elevation-opt1.png` | Mặt đứng PA1 (bản U-41 gốc): tháp đồng hồ chóp nhọn đơn 5 m (đối chiếu P2) |
| `clock-house-elevation-opt2.png` | Mặt đứng PA2 (**CHỌN**): tháp đồng hồ 4 trụ góc, tầng đồng hồ nhô có 4 chóp góc & chóp 2 nấc có lồng chuông (`LANDMARKS.md #1`) |
| `clock-house-elevation-opt3.png` | Mặt đứng PA3: hội trường cổ điển mặt tiền cột & mái vòm (`LANDMARKS.md #10`) + tháp đỉnh vòm (đối chiếu P2) |
| `clock-house-plan.png` | Mặt bằng tỷ lệ `1 m = 22 px`: bố cục chữ U, khe 1 m giữa chân sau T và vách A, 8 điểm TNT mẫu, mũi tên đổ T → A gãy đôi |

## Phương án chọn

**Chọn: Phương án 2 (PA2 — Tháp đồng hồ kiểu tháp đồng hồ lớn cổ điển có 4 trụ góc, tầng đồng hồ nhô & lồng chuông trên cổng 4 chân sẫm + Hội trường chữ U, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| PA1 (`-opt1.png`) · Tháp đồng hồ ván trắng chóp đỏ đơn | Hội trường xứ lạnh (chóp đơn) | 5 | 5 | 4 | 5 | **19/20** | So sánh |
| **PA2 (`-opt2.png`) · Tháp đồng hồ 4 trụ góc + tầng đồng hồ nhô + lồng chuông** | **#1 Tháp đồng hồ cổ điển kiểu London (bản gỗ xứ lạnh)** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA3 (`-opt3.png`) · Sảnh Opera mặt tiền nhiều cột + mái vòm | #10 Nhà hát opera mặt tiền cột & mái vòm | 3 | 4 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA2:**
1. **Nhận diện ngay công trình nổi tiếng (`LANDMARKS.md #1`) ở 393 px (U-59):** nâng cấp thân tháp PA1 bằng 4 trụ góc gỗ ốp nổi, tầng đồng hồ nhô gờ `6.2×6.2 m` có 4 chóp góc, và chóp đỏ 2 nấc có lồng chuông phát sáng ấm trên đỉnh — người chơi nhận ra ngay dáng tháp đồng hồ biểu tượng từ xa, đồng thời vẫn giữ bảng màu trắng ngà – đỏ son – chân xanh xám đậm rất tươi của thẻ màn và `clock-house-concept.png`.
2. **Bảo toàn 100 % bài học & toạ độ U-46:** 4 chân cổng sẫm `5.5×7 m` vẫn tách trước vách trắng A đúng `1.0 m`, lộ `8/8` chân ở cả 2 dấu góc 45°, sân trước trống hoàn toàn.
3. **Loại PA3 vì nhiễu mục tiêu:** hàng cột trải dọc mặt tiền hội trường A cạnh tranh thị giác trực tiếp với 4 chân tháp T, làm yếu bài học *"Blast the clock tower's legs, not its walls."*

## 2. Kích thước dựng hình (mét) cho builder U-42 (theo PA2 chọn)

### T · Tháp đồng hồ trên cổng 4 chân (`g7uClockHall`, `bg`/id riêng) — Tâm `(0, 1.5)`, cao **30.0 m**, ~100 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 4 chân cổng sẫm | `0.0 → 6.0` | Chân `0.90 × 0.90` tại `(±2.75, −2.0)` và `(±2.75, +5.0)` (nhịp **5.5 × 7.0 m** > 5 m) | `wpost` (**TRỤ CHỊU LỰC**, tách trước vách trắng A đúng **1.0 m** để không chạm nhầm) | `bgT1` |
| Dầm cổng & thanh chống chéo | `4.0 → 6.3` | Khung dầm `6.3 × 7.6` + thanh chống chéo về thân & về vách A | `wpost` + decor | `bgT1` |
| 3 tầng thân tháp ván trắng + 4 trụ góc (PA2) | `6.0 → 19.5` | `5.6 × 5.6` (3 tầng × `4.5 m`), gờ phân tầng ở `y = 10.6, 15.1, 19.3 m`, **4 trụ góc ốp nổi** `#3D4D5E` + cửa sổ vòm tầng trên | `wwall`/`mdW` (**KHÔNG chịu lực** — TNT lên vách chỉ bung ván) | `bgT2` (rời trên cổng) |
| **Tầng đồng hồ nhô gờ + 4 chóp góc (PA2)** | `19.5 → 24.5` | `6.2 × 6.2` (nhô `0.3 m` mỗi phía), 4 mặt đồng hồ tròn Ø `3.1 m` (**không số, không chữ, không logo**) + 4 chóp góc đỏ cao tới `26.2 m` | `wwall` + decor mặt đồng hồ trắng viền đen, 12 chấm, 2 kim | `bgT2` |
| **Chóp 2 nấc đỏ + lồng chuông (PA2)** | `24.5 → 30.0` | Nấc dưới vát `5.8 → 2.8 m` (`24.5..27.1 m`) + lồng chuông `2.5 × 2.5 m` (`27.1..28.4 m`) + chóp đỉnh `28.4..30.0 m` + kim thu lôi `30.8 m` | `g7roofL` (khối nặng đập xuyên giữa mái A) + decor lồng chuông | `bgT2` |

### A · Hội trường ván trắng (`g7uClockHall`) — Tâm `(0, −7.5)`, cao **15.0 m**, ~125 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Khung cột + vách 2 tầng | `0.0 → 10.0` | `16.0 × 9.0` (X `−8.0..+8.0`, Z `−12.0..−3.0`); cột sẫm lộ ở 4 góc & nhịp `5.5 m`; cửa sổ vòm tầng 2 | `wpost` (cột sẫm) + `wwall` (ván trắng **không chịu lực**) | `bgA` |
| Ban công gỗ tầng 2 (decor) | `4.7 → 6.0` | Chạy dọc mặt tiền hai bên tháp (Z = `−3.0 → −2.2`) | Decor gắn mặt tiền tầng 2 | `bgA` |
| Mái hông đỏ son + 2 cửa mái | `10.0 → 15.0` | Đáy `17.2 × 9.8`, nóc ngang `12.4 m` ở `y = 15.0` + 2 cửa mái (`dormer`, `1.5 × 2.6 m`) đối xứng ở `x = ±5.3 m` | `g7roofL` (bị tháp T đập gãy đôi ở giữa) + decor | `bgA` |

### B, C · Hai nhà cánh đối xứng (`g7uWing`) — Tâm `(±13.0, 2.0)`, cao **13.0 m**, ~48 khối/cánh
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Thân 2 tầng ván trắng | `0.0 → 9.0` | `5.0 × 7.0` (Z `−1.5..+5.5`); 2 cột góc trước tại `(±13 ± 2.5, 5.5)` lộ 100 % | `wpost` + `wwall` (2 TNT ở 2 cột trước) | `bgB` / `bgC` |
| Mái hiên nhỏ quay vào sân (PA2) | `0.0 → 4.3` | Hiên decor rộng `1.5 m` quay vào sân (không vượt quá mặt trong `x = ±9.0 m`, không che chân T) | Decor gắn thân cánh | `bgB` / `bgC` |
| Mái dốc đỏ son | `9.0 → 13.0` | Đáy `6.0 × 7.6`, sống mái dọc Z | `g7roofL` | `bgB` / `bgC` |

## 3. Bảng màu & vật liệu (sRGB, chỉ gỗ)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| 4 chân cổng T & khung trụ góc/cửa | `wpost` | `#3D4D5E` (xanh-xám đậm, bão hoà thấp) | Tương phản cực mạnh với vách trắng để mắt đọc ngay chân chịu lực |
| Vách ván ngang hội trường/tháp/cánh | `wwall` / `mdW` | `#F4EFE2` – `#FAF6EC` (trắng ngà ấm, không dùng `#FFFFFF`) | Đúng `STYLE-GUIDE.md`: `#FFF` dành riêng cho viền nhà bảo vệ |
| Mái tôn đứng đỏ son & chóp 2 nấc | `g7roofL` | `#C63E30` (đỏ son ấm) | Rất nổi bật trên nền trời xanh và vách ngà |
| Kính cửa sổ & lồng chuông | `glass` | Cửa `#6C97AE` (opaque); lồng chuông `#FFD97A` | Theo `STYLE-GUIDE.md` |
| Mặt đồng hồ | decor | Nền `#FFFDF8`, viền & kim `#2B2140` | **Tuyệt đối không số, không chữ, không logo** |

## 4. Lưu ý dựng cho Claude (U-42)
- **Giải bài toán chạm nhầm của L3 cũ bằng kiến trúc:** sân trước hoàn toàn trống (không sạp/bục che chân), 2 chân sau T nằm ở `z = −2.0` cách vách trắng A (`z = −3.0`) đúng `1.0 m`, và cánh B/C đặt ở `z = 2.0` (chỉ được phép trong khoảng `z = 0.5..2.0`, `z ≥ 3` sẽ che chân).
- **Khe A–B/C = `2.5 m`** theo X (`x = ±8.0` đến `±10.5`). Mái hiên trang trí của B/C giữ gọn ≤ 1.2 m và không có collider cản tia chạm chân T.
- **Tương phản đọc ngay bài học:** 10 TNT đặt lên vách trắng (A + thân T + cánh) phải ra **< 50 %** và tháp T vẫn đứng; 2 TNT vào 2 chân sau T làm tháp đổ thẳng về `−Z` đập xuyên giữa mái hội trường A.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 4 chân xanh-xám đậm tương phản cực mạnh với vách trắng ngà; mặt đồng hồ & chóp đỏ 2 nấc đọc ra tức thì |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Cổng 4 chân sẫm tách vách 1 m, tầng đồng hồ nhô 4 mặt + 4 chóp góc + lồng chuông, ban công gỗ + 2 cửa mái đối xứng |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp 30 m (đạt mốc ≥ 30 m chặng gỗ) vươn gấp đôi hội trường 15 m, 2 cánh 13 m tạo khung chữ U trang trọng |
| Không phải đồ chơi / hộp xếp | **5/5** | Dáng tháp đồng hồ biểu tượng (`LANDMARKS.md #1`) kết hợp hội trường gỗ thế kỷ 19 chỉn chu, không logo/số/chữ |
| Ảnh game khớp bản vẽ | *Chờ U-42/U-43* | Chấm chính thức ở U-51 sau khi dựng trong Unity |
