# U27 · Crown Exchange (Slot 27 · L27 · THƯỜNG · VƯƠNG MIỆN LỆCH) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U27/1-GD-SPEC.md` (U-83 / U-76, bậc **Thường (N)** — nghỉ toà xanh 1 màn, kết hợp cơ chế U-99 **#11 mái nặng lệch tâm** + **#08 khối phụ to trước mặt vs lõi nhỏ**, không thẻ mới, toà đặt thẳng trên đất, 24 TNT).
Bãi vàng: tâm `(0, 3)`, bán kính `r = 19 m` (kiểm toán góc xa nhất: `X thân (−12.5, −5.0)` = `14.84 m`, `X vương miện (−12.5, −5.0)` = `14.84 m`, `G (13.0, −4.5)` = `15.01 m`, `A (14.0, 15.0)` = **`18.44 m ≤ 19 m`**; `0` chồng khối, `0` vi phạm bãi).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.5 px`)
| File | Nội dung |
|---|---|
| `crown-exchange-concept.png` | Phối cảnh diorama 3/4 nắng sáng quảng trường tài chính: tháp bê tông 64 m lưới ô cửa vuông + 4 cột góc mở + khối vương miện bê tông đặc nặng đua hẳn `+5 m` sang phải với bóng đổ đậm bên dưới, sảnh kính phẳng rộng thấp G nằm ngay dưới phần đua, và nhà phụ A phía trước-phải |
| `crown-exchange-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: tháp giao dịch `X` `64 m` (54 m thân + 10 m vương miện đặc đua `+5 m` hướng `+x`, khe cửa đứng & bóng đổ đậm), sảnh kính `G` `12 m` (`14 m` dài), nhà phụ `A` `16 m` |
| `crown-exchange-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): toà giao dịch vương miện bê tông đặc đua lệch `+5 m` + sảnh kính rộng phẳng + nhà phụ |
| `crown-exchange-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): toà báo chí tầng đỉnh đua hai bậc lệch + nhà in thấp |
| `crown-exchange-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): khách sạn tháp bể bơi treo đua một phía + sảnh hội nghị |
| `crown-exchange-plan.png` | Mặt bằng tỷ lệ `1 m = 14.5 px`: hình chiếu vương miện đua lệch (`x ∈ [−12.5, +1.5]`) vươn `2.5 m` phía trên sảnh kính `G`; đánh 2 cột `+x` dưới phần đua kéo `X` gập nhanh quét dọc `G` → mép `A` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Toà giao dịch vương miện bê tông đặc đua lệch `+5 m` 64 m + Sảnh kính phẳng rộng 12 m + Nhà phụ 16 m, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp giao dịch vương miện đặc + Sảnh kính** | **Tương phản khối đỉnh đặc nặng vs sảnh kính nhẹ cực mạnh ở 393 px** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Toà báo chí đua hai bậc + Nhà in | Nhà in đặc kém tương phản nhẹ/nặng; hai bậc trùng nét L13 | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Khách sạn bể bơi treo + Sảnh hội nghị | Bể bơi mảnh trông nhẹ, làm mờ tín hiệu "đỉnh nặng kéo đổ" | 3 | 4 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Tín hiệu thị giác "đỉnh nặng kéo lệch" không cần chữ (U-99 #11):** Khối vương miện bê tông đặc cao `10 m` đua hẳn `+5 m` về phía `+x` (cùng bóng đổ tối phía dưới gầm đua) khiến người chơi ở cỡ `393 px` cảm nhận ngay trọng tâm dồn sang phải và muốn đặt TNT ngay dưới 2 cột `+x`.
2. **Tương phản vật liệu nặng / nhẹ cho khoảnh khắc "phê" (U-99 #08):** Sảnh kính `G` rộng `14×9 m` trong suốt nằm thẳng dưới phần vương miện đua — vừa đóng vai mồi bẫy nhẹ (`24 %` khối lượng) vừa tạo dải kính vỡ ngoạn mục khi khối vương miện 64 m đập xuống.
3. **Loại PA2 & PA3:** PA2 mất chất kính vỡ đặc trưng của thẻ màn; PA3 làm đỉnh mỏng đi ngược lại thông điệp "The heavy top pulls".

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### X · Tháp giao dịch vương miện lệch — Tâm thân `(−8.0, 0.0)`, cao **64.0 m**, ~165 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt mở (4 cột góc) | `0.0 → 8.0` | `9.0 × 10.0`, cột góc `2.0 × 2.0` | Bê tông **`pierTnt = 2`**, `BaseRule n = 2` (4 TNT `+x` đủ gập; có thể lên `pierTnt = 3` nếu bot > 90 % §8) |
| Sàn chuyển tầng 1 dày | `8.0 → 10.5` | `9.0 × 10.0` | Bê tông lõi dày ngăn TNT chân sảnh `G` ăn lan qua đầu cột `X` |
| Thân tháp lưới ô cửa vuông | `10.5 → 54.0` | `9.0 × 10.0` | Bê tông xám ấm, lưới ô cửa sổ vuông đều 4 cột |
| Khối vương miện đua lệch | `54.0 → 64.0` | `14.0 × 10.0`, tâm `(−5.5, 0.0)` (đua **`+5.0 m`** sang `+x`) | **Bê tông đặc có khối lượng thật** (không decor), khe cửa đứng; nếu tự nghiêng lúc đứng yên 8 s thì rút đua `5.0 → 3.5 m` (§8) |

### G · Sảnh kính rộng — Tâm `(6.0, 0.0)`, cao **12.0 m**, ~105 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Sảnh kính phẳng 1 tầng | `0.0 → 12.0` | `14.0 × 9.0` (khe `X–G = 2.5 m`, vương miện đua phía trên `2.5 m`) | Khung bê tông nhẹ + kính decor `WindowGlass` `brittle` (`~24 %` khối lượng) |

### A · Nhà phụ — Tâm `(10.0, 11.0)`, cao **16.0 m**, ~70 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Khối nhà phụ bê tông | `0.0 → 16.0` | `8.0 × 8.0` (khe `G–A = 2.5 m`) | Bê tông `stiff-tip` `pierTnt = 2` (`~18 %` khối lượng; bỏ sót còn ~82 %, dọn bằng 4 TNT Đ2) |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông + kính)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân tháp X | `concrete` | `#D6D3CD` · ô cửa sâu `#334155` · cột `#94A3B8` | Xám ấm trung tính |
| Khối vương miện đua | `concrete` | `#9CA3AF` · gờ đáy `#64748B` | Hơi sẫm và đặc hơn thân để nhấn mạnh cảm giác nặng đầu |
| Sảnh kính G | `glass` | `#7DD3FC` / `#0284C7` (`WindowGlass`) · mái `#CBD5E1` | Phản chiếu sáng trong, đọc rõ là khối nhẹ |
| Nhà phụ A | `concrete` | `#BAC4CE` · cửa `#475569` | Tách nhẹ sắc độ khỏi X |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi (`Pad (0, 3) r = 19 m`):** `X = 14.84 m`, `G = 15.01 m`, `A = 18.44 m ≤ 19 m` (0 vi phạm bãi).
- **Kiểm toán khe & occ45:** `X–G = 2.5 m`, `G–A = 2.5 m`; cả 2 cột `+x` của `X` lộ ở góc mở 45°.
- **Lưu ý PhysX (§8):** Kiểm cổng 1 đứng yên 8 s kỹ vì vương miện đua `+5 m` có khối lượng thật — nếu tự nghiêng thì giảm đua xuống `3.5 m`, không dùng giằng ẩn.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Hình bóng chữ Γ (hammerhead) lệch phải + sảnh kính rộng sáng đọc ngay lập tức |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Vương miện đua khe cửa đứng + bóng gầm, lưới cửa vuông đều, sảnh kính cột mảnh |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp X 64 m vươn cao hùng vĩ trên sảnh 12 m & nhà phụ 16 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc tài chính hậu hiện đại giàu cá tính |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng L27 trong Unity |
