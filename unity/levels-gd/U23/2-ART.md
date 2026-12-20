# U23 · Teal Curtain (Slot 23 · L23 · THƯỜNG) — Hồ sơ bản vẽ kiến trúc (U-106 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U23/1-GD-SPEC.md` (U-83 / U-76, bậc **Thường (N)** — chặng bê tông + kính decor, cơ chế U-99 **#07 đế rộng phá đồng bộ cùng cạnh `BaseRule n = 3`**, toà đặt thẳng trên đất, 24 TNT).
Bãi vàng: tâm `(0, 2)`, bán kính `r = 19 m` (kiểm toán góc xa nhất: `G (±8, −11)` = `15.26 m`, `A (−10.5, 14)` = `15.95 m`, `B (11.0, 14)` = **`16.28 m ≤ 19 m`**; `0` chồng khối).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 15 px`)
| File | Nội dung |
|---|---|
| `teal-curtain-concept.png` | Phối cảnh diorama 3/4 nắng sáng khu trung tâm: tháp văn phòng kính xanh ngọc 64 m đỉnh vát chéo có phào nhôm sáng mỗi 4 tầng, đứng trên đế 2 tầng lộ 4 cột bê tông dày; phía trước qua lối đi bộ là 2 khối đế thương mại 3 tầng màu kem-gạch |
| `teal-curtain-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: tháp kính `G` `64 m` (đế 4 cột bê tông 7 m + 18 tầng kính xanh ngọc + đỉnh vát chéo 1.2 m) + 2 khối đế thương mại `A, B` `15 m` |
| `teal-curtain-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp kính xanh ngọc đỉnh vát + đế 4 cột bê tông + 2 khối đế kem-gạch |
| `teal-curtain-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp kính giật bậc xoắn nhẹ mỗi 4 tầng + quảng trường mái kính |
| `teal-curtain-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp kính đôi nối cầu cao + dãy cửa hàng |
| `teal-curtain-plan.png` | Mặt bằng tỷ lệ `1 m = 15 px`: `G` `(0, −6)` `16×10 m` có 4 cột `+z` cách nhau `4.0–4.5 m` (`BaseRule n = 3` cùng mặt `+z` → 6–8 TNT đổ `+z` đè `A + B`), hướng sai `+x` ra sân trống (`~55 %`) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp kính xanh ngọc đỉnh vát chéo 64 m trên đế 4 cột bê tông + 2 khối đế thương mại kem-gạch 15 m, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp kính xanh ngọc đỉnh vát + 2 đế kem-gạch** | **Tháp kính hiện đại nổi bật rõ ràng ở 393 px** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp giật bậc xoắn nhẹ + mái kính | Dễ trùng L13 Deco Steps; đế kính trùng màu tháp | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp đôi nối cầu + dãy cửa hàng | Trùng ý L10 Twin Bridge, dễ hiểu nhầm 2 tháp | 3 | 4 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Dạy trực quan "hàng chân cùng mặt" (U-99 #07):** Đế 2 tầng cao `7 m` lộ **4 cột bê tông sáng** nổi bật trên nền sảnh kính tối và đối lập hẳn với thân kính xanh ngọc bên trên — mắt người chơi lập tức đọc ra "1 hàng 4 chân phải phá đồng bộ".
2. **Mưa kính vỡ cực phê:** Mặt dựng kính xanh ngọc lớn (`16 × 56 m`) có phào nhôm sáng mỗi 4 tầng kích hoạt mạnh `WindowGlass.shader` và mưa mảnh kính `Fx.EmitWindowGlassShatter` khi tháp gập `+z` đè `A + B`.
3. **Loại PA2 & PA3:** PA2 mái kính ở khối đế trùng sắc xanh với tháp chính; PA3 hai tháp nối cầu làm loãng mục tiêu đổ duy nhất một tháp `G`.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### G · Tháp kính xanh ngọc — Tâm `(0.0, −6.0)`, cao **64.0 m**, ~185 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Đế cột bê tông 2 tầng (`+z` 4 cột) | `0.0 → 7.0` | `16.0 × 10.0`, 4 cột mặt `+z` tại `x = −6.5 / −2.0 / +2.0 / +6.5` (tâm–tâm `4.0–4.5 m`) | Bê tông `stiff-tip` `pierTnt = 2`, **`BaseRule n = 3`** trên mặt `+z` (6–8 TNT cùng đợt đổ `+z`) |
| 18 tầng mặt dựng kính + lõi bê tông | `7.0 → 62.8` | `16.0 × 10.0` (`18 × 3.1 m`), phào nhôm mỗi 4 tầng | Lõi bê tông bền, mặt kính xanh ngọc decor (kích `WindowGlass` + mưa kính `Fx`) |
| Đỉnh vát chéo + giàn đèn | `60.5 → 64.0` | Mái nghiêng cao dần về `−x` | Khung nhôm sáng + giàn đèn kỹ thuật decor |

### A, B · Hai khối đế thương mại — Cao **15.0 m**, ~60 khối/toà
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Vật liệu & vai |
|---|---|---|---|---|
| A · Đế trái | `(−6.0, 9.0)` | `9.0 × 10.0` | `15.0` (3 tầng) | Đá kem + gạch `weak-tip` (`pierTnt = 2`), `G` đè sập ≥ 80 % |
| B · Đế phải | `(6.5, 9.0)` | `9.0 × 10.0` | `15.0` (3 tầng) | Đá kem + gạch `weak-tip` (`pierTnt = 2`), `G` đè sập ≥ 80 % |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông + kính)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| 4 cột đế & lõi G | `concrete` / `pier` | Cột `#B4B8BC` · dầm chuyển `#CBD5E1` · sảnh tối `#2E4A56` | Cột sáng tách rõ trên nền sảnh tối |
| Mặt dựng kính G | `glass` (decor) | Kính xanh ngọc `#2C8B8A` · nan đứng `#7DD3CC` · phào nhôm `#E2E8F0` | Phản chiếu trời `WindowGlass.shader`, bắn mảnh kính lấp lánh |
| Đế thương mại A, B | `stone` + `bk` | Khung đá kem `#E6DEC8` · mảng gạch ấm `#C8684A` · kính tầng trệt `#4A6878` | Tông ấm tương phản mạnh với tháp kính lạnh |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi (`Pad (0, 2) r = 19 m`):** `G = 15.26 m`, `A = 15.95 m`, `B = 16.28 m` (dư biên rất thoáng `≥ 2.7 m`).
- **Chống che khuất 45° (`occ45`):** `A, B` cao `15 m` nằm trước đế `G` `7 m` (khe `G–A/B = 5.0 m`, khe `A–B = 3.5 m`). Nếu `occ45` phát hiện `B` che chân `x = +2.0 / +6.5` của `G` ở góc `45°` → mở rộng khe `A–B` thành `5.0 m` (`A x = −7.0`, `B x = +7.0`) hoặc lùi `A, B` ra `z = 10.0–10.5` (góc xa nhất `17.5 m ≤ 19 m`).
- **Khung y trên (64 m · §8):** Nếu đỉnh `64 m` vượt `y = 0.90` trên `Phone 1080×1920` → hạ `18 → 17` tầng (`61 m`).

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp kính xanh ngọc đỉnh vát nổi bật tuyệt đối cạnh 2 khối đế kem-gạch |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Mặt kính xanh ngọc liền ô + phào nhôm 4 tầng, đỉnh vát giàn đèn, đế 2 tầng 4 cột bê tông |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | G 64 m (cao nhất tới L23), đế A/B 15 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc cao ốc kính đô thị hiện đại sắc nét |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng L23 trong Unity |
