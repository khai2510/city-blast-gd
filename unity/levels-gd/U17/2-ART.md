# U17 · Brewery Yard (Slot 17 · L17) — Hồ sơ bản vẽ kiến trúc (U-91 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U17/1-GD-SPEC.md` (U-83 / U-76, bậc **Thường** — ôn xoay camera + toà xanh bảo vệ, toà đặt thẳng trên đất, vật liệu chắc, 24 TNT).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (kiểm toán góc xa nhất: `M2 (−9, −16)` = **`17.49 m ≤ 18 m`**, `K (−8.5, 11)` = `14.71 m`, `M1 (11.5, −7)` = `12.97 m`, `T (−8, −6.5)` = `9.71 m`; `0` chồng khối).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `brewery-yard-concept.png` | Phối cảnh diorama 3/4 nắng sáng: tháp nấu bia gạch nâu đỏ viền vàng đội chòi mái đồng xanh có cửa chớp thông gió & ống khói nhỏ; hai nhà ủ mạch nha gạch mái gỗ có chóp thông gió hình nón ở bên phải & phía sau; quán XANH bảo vệ mái hiên sọc đỏ-trắng + thùng gỗ nằm ngay trước sân |
| `brewery-yard-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 15 px`: tháp nấu T `45 m` (`0–38` thân + `38–45` chòi đồng nặng) + nhà ủ `M1/M2` `15 m` + quán XANH `K` `9 m` (keep) |
| `brewery-yard-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp nấu bia mái đồng xanh + 2 nhà ủ chóp thông gió nón + quán XANH (`keep`) |
| `brewery-yard-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp xay bột chóp gỗ + 2 kho bột mái ngói + tiệm bánh xanh (`keep`) |
| `brewery-yard-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp nhà máy dệt đỉnh phẳng + 2 xưởng + nhà trẻ xanh (`keep`) |
| `brewery-yard-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: ghi rõ **2 hướng đúng (`+x → M1` thấy ngay VÀ mặt khuất `−z → M2` cần xoay)**, **bẫy `+z → K` quán XANH `(−4, 8.5)` → OOPS!**, khe đồng đều `3.5 m` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp nấu bia gạch nâu đỏ đội chòi mái đồng xanh + 2 Nhà ủ chóp nón + Quán XANH bảo vệ, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp nấu bia + 2 nhà ủ chóp nón + quán xanh** | **Xưởng bia gạch thế kỷ 19 (công nghiệp cao tầng rõ dáng)** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp xay bột + 2 kho bột + tiệm bánh xanh | Khác biệt thấp hơn | 4 | 5 | 4 | 2 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp nhà máy dệt + 2 xưởng + nhà trẻ xanh | Trùng chủ đề L7 | 3 | 4 | 4 | 3 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đầu chòi đồng xanh + chóp thông gió nón đọc ngay ở `393 px`:** khối chòi đồng patina nặng trên đỉnh `38–45 m` kết hợp hai hàng chóp thông gió hình nón trên `M1/M2` tạo nét công nghiệp cổ điển duy nhất trong cả 20 màn đầu.
2. **Tương phản bảo vệ tối đa:** quán XANH `K` (`keep`) sơn xanh ngọc tươi đặt ngay phía `+z` trước mặt tiền cửa vòm đẹp nhất của tháp gạch nâu đỏ — buộc người chơi cân nhắc né `+z` để chọn 1 trong 2 hướng đúng (`+x` hoặc xoay `−z`).
3. **Loại PA2 & PA3:** PA2 kho mái ngói thường thiếu điểm nhấn đỉnh mái; PA3 lặp lại chủ đề xưởng dệt của L7 `Mill Chimneys`.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### T · Tháp nấu bia (`g7uBrewhouse`) — Tâm `(−4.0, −2.0)`, cao **45.0 m**, ~110 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Tầng trệt mở & thân gạch | `0.0 → 38.0` | `8.0 × 9.0` (đặt thẳng `y = 0`) | Tầng trệt mở 3×3 trụ (`openSkin`, `stiff-tip`, `n = 1`, `pierTnt = 4`), lõi gạch ẩn `g7uBrCore` + vỏ gạch nâu đỏ `bk` viền đá vàng kem + cửa vòm cao | `bgT0..T2` |
| Chòi mái đồng xanh nặng | `38.0 → 45.0` | `6.7 × 7.4` + mái vòm chòi đồng & ống khói thấp | Nhóm bond riêng **nặng (`×1.5` density)** rơi đập dọc nóc nhà ủ + cửa chớp thông gió | `bgT3` (rời riêng) |

### M1, M2 · Hai nhà ủ mạch nha (`g7uMaltHouse`) — Cao **15.0 m**, ~55 khối/nhà
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao tường → mái (m) | Vật liệu & vai |
|---|---|---|---|---|
| M1 · Nhà ủ phải (`+x`) | `(7.5, −2.0)` | `8.0 × 10.0` (khe từ T = `3.5 m`) | `0 → 11.0` tường + `11.0 → 15.0` mái & 2 chóp nón | Gạch `stiff-tip` (`reach 1.6`, `pierTnt 3`), mái gỗ + 2 chóp thông gió nón decor |
| M2 · Nhà ủ sau (`−z`) | `(−4.0, −13.0)` | `10.0 × 6.0` (khe từ T = `3.5 m`) | `0 → 11.0` tường + `11.0 → 15.0` mái & 2 chóp nón | Gạch `stiff-tip`, đích khi người chơi chọn xoay ¼ vòng đổ `−z` |

### K · Quán XANH bảo vệ (`keep`) — Tâm `(−4.0, 8.5)`, cao **9.0 m**, ~35 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Quán 2 tầng xanh ngọc | `0.0 → 6.8` tường + `6.8 → 9.0` mái | `9.0 × 5.0` (khe từ T = `3.5 m`) | `keep` (`keepMax = 0.05`, `keep.name` `"the café"` hoặc `"the pub"`), mái hiên sọc + thùng gỗ decor |

## 3. Bảng màu & vật liệu (sRGB, chặng gạch + gỗ)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân tháp nấu T | `bk` / `g7uBrCore` | `#A64532` | Gạch nâu đỏ đậm, lõi vỡ ra mảnh gạch nâu đỏ |
| Viền góc & khung vòm T | `stone` / decor | `#E8D4A8` | Đá kem vàng ấm, tạo nét cổ điển |
| Chòi mái đồng xanh T | `g7uBrHead` / decor | `#3E826C` (lì, `spec 0.08`) | Tông đồng cổ sẫm/lì, tách biệt hẳn với màu xanh ngọc tươi của `keep` |
| Nhà ủ M1 / M2 & chóp nón | `bk` / `g7uShin` / decor | `#C86646` · `#BC583A` / mái `#9A5B36` / chóp `#D6C7B2` | Tách hai sắc gạch để đọc rõ độ sâu |
| Quán XANH bảo vệ K | `keep` (`isKeep`) | Giữ nguyên shader xanh `isKeep` | Luôn giữ 100 % nổi bật, không retint đè `isKeep` |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi & khe:** `Pad (0, −1) r = 18 m` — `M2 = 17.49 m`, `K = 14.71 m`, `M1 = 12.97 m`, `T = 9.71 m` (0 vi phạm bãi, 0 chồng khối; 3 khe từ T đều đúng `3.5 m`).
- **Tách màu chòi đồng T vs toà xanh K:** Ở `U-43` (skin), giữ chòi đồng T ở sắc đồng patina rêu-xám lì `#3E826C` để không bao giờ bị nhầm là khối `keep` ở màn `393 px`.
- **Khung hình `keep`:** `K` nằm cùng trục `x = −4` với `T`, sát cụm trung tâm nên ít nguy cơ cắt biên (vẫn cần kiểm viewport `x 0.05–0.95, y 0.10–0.90` trên `1080×1920`).

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp nấu chòi đồng 45 m + chóp nón 2 nhà ủ + quán XANH hiên sọc phân vai trong 1 giây |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Chòi mái đồng cửa chớp, chóp thông gió hình nón trên M1/M2, quán xanh mái hiên sọc + thùng gỗ |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | T 45 m (≥ 45 m chặng gạch), M1/M2 15 m, K 9 m gọn thấp |
| Không phải đồ chơi / hộp xếp | **5/5** | Quần thể xưởng bia thế kỷ 19 giàu chi tiết công nghiệp, 0 nhãn hiệu thật |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
