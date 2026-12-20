# U22 · Shell Hall (Slot 22 · L22 · THƯỜNG) — Hồ sơ bản vẽ kiến trúc (U-106 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U22/1-GD-SPEC.md` (U-83 / U-76, bậc **Thường (N)** — chặng bê tông + gạch, cơ chế U-99 **#06 chia quỹ bom 2 cụm**, toà đặt thẳng trên đất, 22 TNT).
Bãi vàng: tâm `(0, 2)`, bán kính `r = 19 m` (kiểm toán góc xa nhất: `T (−11.5, −9.5)` = `16.26 m`, `S (13.5, −11.0)` = **`18.74 m ≤ 19 m`**, `F (−12.0, 15.5)` = `18.06 m ≤ 19 m`; `0` chồng khối).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 11 px`, mặt bằng `1 m = 15 px`)
| File | Nội dung |
|---|---|
| `shell-hall-concept.png` | Phối cảnh diorama 3/4 nắng sáng khu bến cảng: tháp khách sạn phiến bê tông 60 m ban công ngang liền dải + khung biển mái trống, nhà hát 3 vỏ sò bê tông trắng cánh buồm 20 m trên bệ đá, và ga phà gạch đỏ mái gấp răng cưa 16 m cách qua quảng trường lát đá |
| `shell-hall-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 11 px`: tháp khách sạn `T` `60 m` (trệt mở 6 m + 17 tầng ban công + mái 1.3 m) · nhà hát vỏ sò `S` `20 m` · ga phà mái gấp `F` `16 m` |
| `shell-hall-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): khách sạn phiến bê tông + nhà hát 3 vỏ sò trắng + ga phà mái gấp răng cưa |
| `shell-hall-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp văn phòng ban công bo tròn + phòng hoà nhạc mái sóng + kho cảng |
| `shell-hall-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp căn hộ mặt lưới + bảo tàng mái vòm đơn + nhà chờ tàu mái bằng |
| `shell-hall-plan.png` | Mặt bằng tỷ lệ `1 m = 15 px`: `T` đổ `+x → S` (Đ1: 4 TNT 2 cột `+x`), `F` cụm riêng ở `+z` đổ `+z` ra bến (Đ2: 6 TNT 3 cột `+z`, `BaseRule n = 3`), khe `T–S = 5.0 m`, `T–F = 5.0 m` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp khách sạn phiến bê tông 60 m + Nhà hát 3 vỏ sò trắng 20 m + Ga phà gạch mái gấp 16 m, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Khách sạn phiến + Nhà hát 3 vỏ sò + Ga phà mái gấp** | **Khu bến cảng hiện đại nhận diện ngay ở 393 px** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Văn phòng bo tròn + Mái sóng + Kho cảng | Tông xám trùng nhau giữa 3 cụm | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Căn hộ lưới + Vòm đơn + Nhà chờ mái bằng | Vòm đơn trùng nhịp L14 Dome Opera | 4 | 4 | 4 | 3 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Phân tách 2 cụm rõ bằng mắt (U-99 #06):** 3 màu và 3 kiểu mái hoàn toàn khác nhau — tháp `T` xám-kem ngang phẳng, nhà hát `S` 3 vỏ sò trắng buồm, ga phà `F` gạch đỏ ấm mái gấp xám xanh tách qua khoảng sân lát đá. Người chơi lập tức hiểu phải chừa bom cho `F`.
2. **Đọc rõ cột bê tông chịu lực:** Cả `T` (hàng cột `+x` lộ 6 m) và `F` (4 cột `+z` lộ 5.5 m) đều kế thừa bài học bê tông `pierTnt = 2` từ L21.
3. **Loại PA2 & PA3:** PA2 3 cụm đều mang sắc xám bạc kém tách lớp; PA3 vòm đơn trùng nét với L14 và nhà chờ mái bằng quá phẳng.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### T · Tháp khách sạn phiến bê tông — Tâm `(−7.0, −3.0)`, cao **60.0 m**, ~160 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt mở (cột góc bê tông) | `0.0 → 6.0` | `9.0 × 13.0`, hàng cột `+x` 3 cột tại `z = −8.5 / −3.0 / +2.5` | Bê tông `stiff-tip` `pierTnt = 2` (2 cột kề × 2 TNT = 4 TNT đổ `+x`) |
| 17 tầng phòng + ban công ngang | `6.0 → 58.7` | `9.0 × 13.0` (`17 × 3.1 m`), ban công đua `0.45 m` | Lõi + tường bê tông xám sáng, cửa sổ kính ngang decor |
| Mái & khung biển trống | `58.7 → 60.0` (+ khung `3.5 m` decor) | `9.0 × 13.0` | Mái bằng bê tông + khung biển trống (0 chữ) |

### S · Nhà hát 3 vỏ sò trắng — Tâm `(8.0, −5.0)`, cao **20.0 m**, ~90 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Bệ đá terrace | `0.0 → 4.0` | `11.0 × 12.0` | Bê tông/đá `weak-tip` |
| 3 vỏ sò trắng + lõi kính | `4.0 → 20.0` | 3 vòm chồng lệch (cao `20 / 17.5 / 14.5 m`) | Lõi bê tông `weak-tip`, vỏ sò trắng decor gắn khối (hoặc khối thật nếu gộp `kd` U-104) |

### F · Ga phà mái gấp răng cưa — Tâm `(−4.0, 12.0)`, cao **16.0 m**, ~95 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt 4 cột bê tông mặt `+z` | `0.0 → 5.5` | `16.0 × 7.0`, 4 cột `+z` (`x = −10 / −6 / −2 / +2`, `gap ≥ 4–5 m`) | Bê tông `stiff-tip` `pierTnt = 2`, **`BaseRule n = 3`** (6 TNT Đợt 2 đổ `+z`) |
| Thân gạch + dải kính & mái gấp | `5.5 → 16.0` | `16.0 × 7.0` (`5.5–12.5` tường gạch + kính; `12.5–16.0` 5 nhịp mái gấp) | Tường gạch ấm + kính dài + mái gấp xám xanh |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân & cột tháp T | `concrete` / `pier` | `#D4D0C8` · cột `#A8A49C` · ban công `#ECE8DF` | Tông bê tông sáng tương phản cửa kính xanh xám `#4A6B82` |
| 3 vỏ sò trắng S | `stone` / `concrete` | Vỏ `#F6F3EC` · lõi kính `#3B5C73` · bệ `#C7BCA6` | Đọc sáng nổi bật giữa bãi cát và tháp xám |
| Ga phà F | `bk` + `concrete` + mái | Gạch `#C45B40` · cột `#9CA3AF` · mái `#5E6E7D` · kính `#6EA2C2` | Màu gạch ấm tách hẳn cụm 2 khỏi cụm 1 |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi (`Pad (0, 2) r = 19 m`):** `T = 16.26 m`, `S = 18.74 m`, `F = 18.06 m` (0 vi phạm bãi, khe `T–S = 5.0 m`, `T–F = 5.0 m`).
- **Tia 45° (`+X, +Z`):** `F` lệch về `−x` (`x = −4`) để không che 2 cột `+x` của `T` (`z = −3, +2.5`).
- **Dự phòng khung Phone 1080×1920 (§8):** Nếu `F` dài `16 m` chạm mép trái `x < 0.05` → rút `F` thành `14 × 7 m`, dời `z = 11` (`F` góc xa nhất `16.40 m ≤ 19 m`).

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 3 cụm khác hẳn dáng & màu (tháp ngang · 3 vỏ sò buồm · ga gạch mái gấp) |
| Chi tiết đặc trưng (≥ 3) | **5/5** | 3 vỏ sò chồng lệch, ban công ngang liền dải + khung biển trống, mái gấp răng cưa + dải kính |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | T 60 m (≥ 60 m chặng bê tông), S 20 m, F 16 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc bến cảng hiện đại giàu tương phản vật liệu |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng L22 trong Unity |
