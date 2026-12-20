# U30 · Lift Bridge (Slot 30 · L30 · BOSS · 2 THÁP 2 HƯỚNG) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U30/1-GD-SPEC.md` (U-83 / U-76, bậc **Boss** — chốt trọn chặng bê tông 21–30 + mốc Rương `5/5`, tổng hợp U-99 **#06 hai cụm chia bom** + **#05 toà xanh chặn hướng thuận** + **#09 thùng đỏ** + **#04 mặt khuất xoay camera**, không `layer7`, không `hit7`, toà đặt thẳng trên đất, 30 TNT).
Bãi vàng: tâm `(−1, 1)`, bán kính `r = 20 m` (kiểm toán góc xa nhất: `T1 (4.0, −13.0)` = `14.87 m`, `T2 (−6.0, 10.0)` = `10.30 m`, `S (−4.0, −5.0)` = `6.71 m`, `Q (−15.5, 11.0)` = `17.61 m`, `B (5.5, 18.0)` = `18.20 m`, **`Y (13.5, −13.0)` = `20.16 m` (+0.16 m vượt `r = 20 m` — xem phương án chỉnh 0.5 m tại §4)**).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`)
| File | Nội dung |
|---|---|
| `lift-bridge-concept.png` | Phối cảnh diorama 3/4 nắng sáng cầu nâng cảng thế kỷ 20: hai tháp nâng bê tông-đá cao 62 m đội buồng máy mái dốc đỏ sẫm + bánh xe đối trọng tròn, nối đỉnh bằng dầm cao và treo nhịp cầu phẳng ở giữa; tháp phải T1 lộ cột + 4 thùng đỏ đai vàng cạnh xưởng cảng gạch Y; tháp trái T2 chân ốp đá xám kín mặt trước bên kho bến Q; nhà điều hành xanh B nằm nổi bật ngay tiền cảnh dưới cầu |
| `lift-bridge-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: **vẽ đủ cả 2 mặt** — **Mặt trước (`+X/+Z`, góc mở)** gồm `T2` chân ốp đá kín, nhà xanh `B` `8 m` dưới nhịp cầu `S` `14 m` & dầm đỉnh `58 m`, `T1` lộ cột `+x` + 4 thùng đỏ + xưởng `Y` `16 m`; đặt cạnh **Mặt sau `T2` (`−X`, xoay ¼ vòng)** lộ 3 cột trần (`6 TNT`) + kho bến `Q` `15 m` |
| `lift-bridge-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): cầu nâng cảng 2 tháp 62 m mái dốc đỏ + bánh xe đối trọng + nhịp cầu treo + xưởng Y + kho Q + nhà xanh B |
| `lift-bridge-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): cổng âu thuyền hai tháp + nhà máy bơm |
| `lift-bridge-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): ga cáp treo hai trụ chữ A + nhà ga |
| `lift-bridge-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px`: hai cụm độc lập — Đợt 1 châm 4 thùng `+x` hạ `T1 → Y` (kéo nhịp `S` rơi, không kéo `T2`); Đợt 2 xoay ¼ vòng sang `−x` đánh 3 cột trần hạ `T2 → Q`; tránh đánh `T2` từ `+z` đè nhà xanh `B` (OOPS) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Cầu nâng cảng hai tháp bê tông-đá 62 m mái dốc đỏ + Bánh xe đối trọng + Nhịp cầu treo S + Xưởng Y + Kho Q + Nhà xanh B, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Cầu nâng cảng hai tháp + Xưởng & Kho** | **Biểu tượng Boss cực uy lực, đọc rõ 2 chân tháp khác nhau & nhịp cầu treo ở 393 px** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Cổng âu thuyền hai tháp + Nhà máy bơm | Thiếu dầm nối đỉnh & bánh xe đối trọng; cửa van giữa che nhà xanh B | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Ga cáp treo hai trụ chữ A + Nhà ga | Không có nhịp cầu sàn phẳng rơi; chân chữ A khó tách mặt kín/hở | 3 | 4 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Hình bóng Boss xứng tầm khép lại Lô 5 & mốc L30:** Hai tháp đôi `62 m` nối bằng dầm đỉnh `58 m` + bánh xe đối trọng tròn + mái buồng máy đỏ sẫm và nhịp cầu phẳng `14 m` bắc ngang trên nhà điều hành xanh `B` tạo thành một công trình biểu tượng đọc ra "Lift Bridge" trong 1 giây ở cỡ điện thoại `393 px`.
2. **Tương phản 2 chân tháp dẫn lối tự nhiên không cần chữ:** `T1` chân hở có 4 thùng đỏ đai vàng sáng rực mời người chơi phá cụm 1 chỉ bằng 2 TNT; `T2` bọc đá xám kín mặt `+x/+z` (cùng mép cột trần `−x` hé nhẹ) mời người chơi xoay ¼ vòng sang mặt sau để hạ `T2` về phía kho `Q`, hoàn toàn tránh nhà xanh `B`.
3. **Loại PA2 & PA3:** PA2 làm bít khoảng giữa cầu và che mất nhà xanh `B`; PA3 đánh mất khoảnh khắc wow nhịp cầu treo bị giật rơi xuống kênh.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### T1 · Tháp nâng 1 (cụm thùng đỏ) — Tâm `(0.0, −9.0)`, cao **62.0 m**, ~115 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt mở (4 cột góc) | `0.0 → 9.0` | `8.0 × 8.0`, cột **`pierTnt = 3`** | Bê tông `BaseRule n = 2`; 2 TNT châm 4 thùng `+x` gãy gọn 2 cột `+x` (tiết kiệm 4 TNT so với đánh cột) |
| Thân tháp + Buồng máy & Bánh xe | `9.0 → 62.0` | `8.0 × 8.0` · buồng máy mái dốc `56–62 m` | Bê tông xám sáng + buồng máy mái dốc đỏ sẫm + bánh xe đối trọng tròn (decor) |
| 4 Thùng đỏ (`tank`) | `(4.8, −12.0)` & `(4.8, −6.0)` | 2 cặp `r = 1.1 m, h = 2.4 m` | `key "tank"` (`#FF3B30`, `U-107`), khe `0.5 m` sát 2 cột `+x` của `T1` |

### T2 · Tháp nâng 2 (mặt khuất `−x`) — Tâm `(−2.0, 6.0)`, cao **62.0 m**, ~120 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt bất đối xứng (`+x/+z` kín, `−x` hở) | `0.0 → 11.0` (đá ốp) / `9.0` (cột `−x`) | `8.0 × 8.0`: mặt `+x/+z` **ốp đá dày thật** chắn tầm BT `1.8 m`; mặt `−x` lộ **3 cột trần `pierTnt = 3`** | Xoay ¼ vòng sang `−x`, đặt `2 TNT × 3 cột = 6 TNT` đẩy `T2` đổ `−x` đè `Q`; để mép cột `−x` hé nhẹ ở góc mở (§8) |
| Thân tháp + Buồng máy & Bánh xe | `11.0 → 62.0` | `8.0 × 8.0` · buồng máy mái dốc `56–62 m` | Khớp đối xứng `T1` |

### S · Nhịp cầu treo & Dầm nối đỉnh — Tâm `(−1.0, −1.5)`, ~35 khối
| Phần | Cao độ `y` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Nhịp cầu sàn phẳng S | `12.7 → 15.5` (tâm `14 m`) | `6.0 × 7.0` | Bê tông (`~8 %` khối lượng), bond 2 đầu yếu → rơi khi `T1` đổ, **không kéo `T2`** (`≥ 9/10`) |
| Dầm nối đỉnh | `56.3 → 58.5` | `6.0 × 7.0` | Bê tông thanh nối đỉnh đọc ra "cầu nâng", bond yếu không kéo `T2` |

### Y, Q, B · Xưởng cảng, Kho bến & Nhà điều hành xanh (`keep`) — ~150 khối tổng
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Vật liệu & vai |
|---|---|---|---|---|
| Y · Xưởng cảng | `(10.0, −8.0)` *(hoặc `x = 9.5`, xem §4)* | `7.0 × 10.0` (khe `T1–Y = 2.5 m`) | `16.0` | Gạch `weak-tip` (`~15 %`), `T1` ngả `+x` đè + dọn Đ3 |
| Q · Kho bến | `(−12.0, 6.0)` | `7.0 × 10.0` (khe `T2–Q = 2.5 m`) | `15.0` | Bê tông `stiff-tip` `pierTnt = 2` (`~15 %`), `T2` ngả `−x` đè + dọn Đ3 |
| B · Nhà điều hành xanh | `(2.0, 16.0)` | `7.0 × 4.0` (khe `T2–B = 4.0 m`) | `8.0` | `keep` (`0 %` hỏng; nới `z = 17` nếu cú thử 1–2 quả đã OOPS §8) |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông + đá + thùng đỏ + toà xanh)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân 2 tháp T1/T2 & Nhịp S | `concrete` / `pier` | Thân `#CBD5E1` · cột `#94A3B8` · buồng máy `#94A3B8` · mái đỏ sẫm `#991B1B` | Mái đỏ sẫm + bánh xe `#475569` cực nổi trên nền Boss cam-vàng |
| Đá ốp chân mặt `+x/+z` T2 | `stone` | `#A8A29E` · mạch đá `#78716C` | Tạo cảm giác bọc giáp nặng kín khác hẳn chân mở T1 |
| Xưởng Y & Kho Q | `bk` / `concrete` | `Y` gạch `#BA4F37` · `Q` bê tông mát `#BAC4CE` | Phân tách 2 cụm trái/phải ngay khi xoay camera |
| 4 Thùng đỏ T1 | `tank` | **Bắt buộc `#FF3B30`** (shader `isBarrel`) | Tâm điểm thị giác cho cụm 1 ở góc mở `q0` |
| Nhà điều hành B | `keep` | Xanh bảo vệ `#3B82F6` | Nổi bật ngay trung tâm tiền cảnh dưới cầu |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **PHÁT HIỆN BÃI VÀNG (`Pad (−1, 1) r = 20 m`, U-52):** Với toạ độ spec `Y (10, −8) 7×10`, góc xa nhất `(13.5, −13.0)` cách tâm `(−1, 1)` đúng `sqrt(14.5² + 14.0²) = ` **`20.16 m`** (vượt `r = 20 m` đúng `+0.16 m`). Đề xuất chỉnh nhẹ 1 trong 2 cách không đổi bố cục:
  1. Dịch tâm Pad sang **`(−0.5, 1.0)`** (`r = 20 m`): `Y = 19.80 m`, `Q = 18.03 m`, `B = 18.03 m`, `T1 = 14.71 m` → **100 % sạch bãi**; hoặc
  2. Dịch `Y` sang **`(9.5, −8.0)`** (hoặc rộng `6.5 m` giữ khe `T1–Y = 2.25 m`): `Y = 19.80 m ≤ 20 m`.
- **Khung Plan `1080×1920` (§8):** Đo khung trước khi chỉnh bom; nếu tràn biên, thu khe `T1–T2` từ `7 → 5 m` (nhịp `S` `5 m`) và kéo `Y/Q` vào `1 m` trước khi hạ chiều cao `62 m`.
- **Gợi ý không chữ mặt sau `T2` (§8):** Để lộ một mép cột trần `−x` ở cạnh trái `T2` từ góc mở `45°` để dẫn mắt người chơi tự xoay.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Cầu nâng đôi + nhịp treo + nhà xanh ở giữa + 2 chân tháp đối lập đọc tức thì |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Dầm nối đỉnh, buồng máy mái dốc đỏ + bánh xe đối trọng, chân ốp đá vs thùng đỏ |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Hai tháp đôi 62 m tạo uy thế xứng đáng Boss chốt mốc L30 |
| Không phải đồ chơi / hộp xếp | **5/5** | Công trình hạ tầng cảng biển cổ điển hùng vĩ và độc đáo |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng L30 trong Unity |
