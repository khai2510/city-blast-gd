# U11 · Clock Spire (Slot 11 · L11) — Hồ sơ bản vẽ kiến trúc (U-88 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U11/1-GD-SPEC.md` (U-83 / U-76, bậc Nghỉ, toà đặt thẳng trên đất, vật liệu chắc, 22 TNT).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (góc xa nhất: `R3 (17.0, −6.0)` ≈ `17.7 m ≤ 18 m`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `clock-spire-concept.png` | Phối cảnh diorama 3/4 nắng sáng: tháp đồng hồ Gothic gạch ấm có trụ góc đá kem, 2 mặt đồng hồ lớn viền vàng, phòng chuông & chóp nhọn mái slate + 4 chóp con, đứng đầu dãy 3 nhà phố gạch đỏ mái ngói & mái hiên sọc |
| `clock-spire-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 15 px`: tháp C `46 m` (`0–34` thân + `34–40` phòng đồng hồ/chuông nặng + `40–46` chóp slate) + dãy phố `R1–R3` (`16 / 15 / 15 m`) |
| `clock-spire-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp đồng hồ Gothic (`LANDMARKS.md #1`) + dãy 3 nhà phố gạch |
| `clock-spire-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp đồng hồ toà thị chính Bắc Âu (gạch đỏ trơn, đỉnh đồng xanh) + chợ mái dốc |
| `clock-spire-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp chuông nhà ga gạch vàng (1 mặt đồng hồ) + mái hiên sân ga |
| `clock-spire-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: tháp C ở `(−12, −1)` đổ `+X` dọc dãy `R1–R3`, 4 TNT mặt `+X` (đợt 1), mũi tên hướng đổ đúng `+X` vs bài sai `+Z`, camera `45° (+X, +Z)` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp đồng hồ Gothic gạch ấm viền trụ đá kem + Dãy 3 nhà phố gạch mái ngói, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp đồng hồ Gothic + 3 nhà phố gạch** | **#1 Tháp đồng hồ gạch vuông mái chóp** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp thị chính Bắc Âu + chợ mái dốc | Khác biệt thấp hơn | 4 | 5 | 4 | 2 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp nhà ga gạch vàng + mái hiên cột | Không có | 3 | 4 | 4 | 3 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Nhận diện tức thì ở `393 px` (RULES §4):** khối mặt đồng hồ phình sáng viền vàng + chóp nhọn đá phiến kèm 4 chóp con trên nền trời xanh đọc ra ngay trong `< 1 giây`, tách hẳn với L10 (`Twin Bridge`) và L12 (`Tiered Pagoda`).
2. **Đúng cảm giác màn nghỉ sập dây chuyền 15–25 s:** khối đồng hồ/chuông nặng ở độ cao `34–40 m` tạo mô-men lớn khi ngã `+X`, đập liên tiếp qua 3 mái nhà phố `R1 → R2 → R3` rất đã mắt.
3. **Loại PA2 & PA3:** PA2 thân gạch trơn thiếu mặt đồng hồ lớn và chợ 1 khối mất cảm giác "đập từng mái nhà một"; PA3 dùng mái hiên cột mảnh dễ lẫn với bài học cột cũ (`L1–L2`).

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### C · Tháp đồng hồ Gothic (`g7uClockSpire`) — Tâm `(−12.0, −1.0)`, cao **46.0 m**, ~110 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Đế & thân tháp 3 đoạn | `0.0 → 34.0` | `8.0 × 9.0` (đặt thẳng `y = 0`, chênh 1 m chống lệch đổ) | Lõi `g7uBkCore` ẩn (3×3 cột mỗi đoạn, `n = 1`) + vỏ gạch `bk` + 4 trụ góc đá kem (decor + `bk` hp nâng) + cửa sổ vòm nhọn | `bgC0..C2` (3 khúc) |
| Khối đồng hồ & phòng chuông | `34.0 → 40.0` | `8.6 × 9.6` (phình nhẹ 0.3 m/phía) | Lõi gạch nặng (**density cao** như đầu L9 `g7uWgHead`) + 2 mặt đồng hồ tròn kem viền vàng (decor mặt `+X`/`+Z`) | `bgC3` (rời riêng) |
| Chóp nhọn mái slate + 4 chóp con | `40.0 → 46.0` | Đáy `8.2 × 9.2` thu nhọn đỉnh `46.0 m` | Decor mái đá phiến `#4A586A` + 4 chóp góc con (không làm lệch trọng tâm lúc Plan) | gắn `bgC3` |

### R1, R2, R3 · Dãy 3 nhà phố gạch (`g7uBrickHouse`) — Cao **16 / 15 / 15 m**, ~45 khối/nhà
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao tường → mái (m) | Vật liệu & vai |
|---|---|---|---|---|
| R1 · Nhà phố 1 | `(−1.5, −1.0)` | `8.0 × 9.0` (khe từ C = `2.5 m`) | `0 → 12.4` tường + `12.4 → 16.0` mái | Gạch nhẹ (`bk`), mái gỗ ngói `g7uShin` + mái hiên sọc (decor) |
| R2 · Nhà phố 2 | `(6.5, −1.5)` | `7.0 × 8.0` (khe `0.5–1.0 m`) | `0 → 11.4` tường + `11.4 → 15.0` mái | Gạch sáng hơn tách lớp + mái ngói đỏ |
| R3 · Nhà phố 3 | `(13.5, −2.0)` | `7.0 × 8.0` | `0 → 11.4` tường + `11.4 → 15.0` mái | Gạch trầm cuối dãy + mái ngói đỏ (dọn đợt 2 nếu còn) |

## 3. Bảng màu & vật liệu (sRGB, chặng gỗ + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân tháp đồng hồ C | `bk` / `g7uBkCore` | `#C25C3E` | Gạch đỏ ấm, lõi vỡ ra mảnh gạch đỏ |
| Trụ góc & phào đá kem | `stone` / decor | `#EAE2D0` | Tách khối sắc nét trên nền trời |
| Mặt đồng hồ & viền vàng | decor | `#FCF6E6` / `#C49A3E` | Đọc rõ ở 393 px trên 2 mặt lộ `+X`/`+Z` |
| Chóp nhọn & 4 chóp con | decor (`slate`) | `#4A586A` (lì, `spec 0.04`) | Khử lóa bạc |
| Dãy nhà phố R1–R3 | `bk` / `bkw` | `#CD6849` · `#DC7C58` · `#A94D35` | 3 sắc độ tách từng căn |
| Mái ngói & mái hiên | `g7uShin` / decor | `#C45634` / sọc `#D0392E` + `#F7F4EC` | Giữ ấm áp đồng bộ khu phố gạch |

## 4. Lưu ý dựng cho Claude (U-83)
- **Kiểm độ xa cú đổ trên PhysX:** khoảng cách tâm C–R1 = `10.5 m` (khe `2.5 m`), cả dãy tới tâm R3 = `25.5 m` (`0.55 × 46 m`). Nếu Unity vỡ ngắn, giảm hp lõi C hoặc tăng nhẹ khối lượng `bgC3` để phòng chuông quét qua R2/R3.
- **Kiểm khung Plan `1080×1920`:** chóp `46 m` nếu chạm `y > 0.90` thì hạ thân `34 → 30 m` (tổng `42 m`), giữ nguyên bố cục mặt bằng.
- **Tổng khối:** ~245 khối (`≤ 450`), 0 cổng chân, 0 keep/barrels, 0 tên thật/logo.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp vuông cao 46 m có 2 mặt đồng hồ sáng & chóp slate nổi bật cạnh dãy 3 nhà thấp |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Mặt đồng hồ viền vàng, trụ góc đá kem + cửa sổ vòm nhọn, chóp slate 4 chóp con + mái hiên sọc |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp 46 m (≥ 45 m chặng gạch), dãy nhà 15–16 m, tỷ lệ chuẩn |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc tháp đồng hồ Gothic cổ điển (`LANDMARKS.md #1`) |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
