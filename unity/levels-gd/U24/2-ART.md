# U24 · Civic Steps (Slot 24 · L24 · KHÓ) — Hồ sơ bản vẽ kiến trúc (U-106 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U24/1-GD-SPEC.md` (U-83 / U-76, bậc **Khó (H)** — spike `x4` chặng 21–30, kết hợp cơ chế U-99 **#04 điểm yếu mặt khuất `−x` (xoay camera)** + **#03 bệ cầu thang đá chắn mặt mở `+x`**, không dùng `layer7`, toà đặt thẳng trên đất, 26 TNT).
Bãi vàng: tâm `(−1, 1)`, bán kính `r = 20 m` (kiểm toán góc xa nhất: `C (7, −7)` = `11.31 m`, `S (13, −9)` = `17.20 m`, `O1 (−15.5, −8.5)` = **`17.33 m ≤ 20 m`**, `O2 (−15.0, 11.0)` = `17.20 m ≤ 20 m`; `0` chồng khối).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.5 px`)
| File | Nội dung |
|---|---|
| `civic-steps-concept.png` | Phối cảnh diorama 3/4 nắng sáng quảng trường thị chính: tháp hộp bê tông kiến trúc 62 m có vành mái đua dày & đồng hồ mặt trơn, mặt tiền dính bệ cầu thang đá 3 tầng rộng có cột cờ trống (0 cờ), phía sau hé lộ hàng cột pilotis trần và 2 khối văn phòng phụ |
| `civic-steps-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: **vẽ đủ cả 2 mặt** — **Mặt trước (`+x`, kín đặc)** với bệ cầu thang đá `S` `10 m` + cột cờ trống chắn kín chân, đặt cạnh **Mặt sau (`−x`, xoay camera)** lộ rõ 4 cột pilotis trần (`0–7 m`, `BaseRule n = 3`) + 2 khối văn phòng `O1` (`18 m`) & `O2` (`16 m`) |
| `civic-steps-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): thị chính tháp hộp bê tông + bệ cầu thang đá kín mặt trước + 4 cột pilotis trần mặt sau |
| `civic-steps-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): toà án hàng cột vuông mặt trước + sân sau cột trần |
| `civic-steps-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): thư viện thành phố khối đá đặc mặt trước + giàn cột sau |
| `civic-steps-plan.png` | Mặt bằng tỷ lệ `1 m = 14.5 px`: mặt mở `+x` bị `S` (`6×18 m`) chắn nổ (khe tới cột `C ≥ 2.2 m`); xoay sang mặt khuất `−x` đánh 3/4 cột trần (`6 TNT`) → `C` ngả `−x` đè `O1 + O2`; đánh hông `+z` đổ ra đường trống (`~55–65 %`) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Thị chính tháp hộp bê tông 62 m + Bệ cầu thang đá kín mặt trước `+x` + 4 cột pilotis trần mặt sau `−x` + 2 khối văn phòng sau `O1/O2`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Thị chính tháp hộp + Bệ cầu thang đá trước + Cột trần sau** | **Uy nghi, tương phản kín/hở rõ nhất ở 393 px** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Toà án cột vuông mặt trước + cột trần sau | Hàng cột trước làm mờ tương phản kín/hở | 3 | 5 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Thư viện khối đá đặc + giàn cột sau | Hộp trơn thiếu điểm nhấn bệ thang & cột cờ | 4 | 4 | 4 | 3 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Tương phản kín/hở đọc ngay trong 1 giây khi xoay (U-99 #04 + #03):** Mặt trước `+x` là mảng bậc thang đá `S` đặc rộng `18 m` cao `10 m` + cột cờ trống chắn kín hoàn toàn (tín hiệu thị giác: *"mặt này dày, tốn bom"*); xoay ra mặt sau `−x` lập tức thấy **4 cột pilotis trần** cao `7 m` trên nền bóng râm sâu + 2 khối văn phòng `O1/O2` nằm ngay hướng đổ `−x`.
2. **Tạo dấu ấn mạnh cho màn KHÓ (vignette tím Slot 24):** Khối hộp bê tông `62 m` có vành mái đua dày tạo hình khối vuông vức uy lực, đối lập hoàn toàn với tháp kính mềm L23 và cổng thành đá L18.
3. **Loại PA2 & PA3:** PA2 có hàng cột vuông mặt tiền khiến người chơi tưởng mặt trước cũng đánh cột được; PA3 thiếu chi tiết kiến trúc đặc trưng.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### C · Tháp thị chính bê tông — Tâm `(2.0, 0.0)`, cao **62.0 m**, ~165 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt–2 (bất đối xứng trước/sau) | `0.0 → 7.0` (sau) / `10.0` (trước) | `10.0 × 14.0`: mặt `−x` lộ **4 cột bê tông** tại `z = −5.0 / −1.7 / +1.7 / +5.0`; mặt `+x/±z` tường bê tông lõi dày | Mặt `−x`: **`BaseRule n = 3`**, `pierTnt = 2` (6 TNT Đợt 1 đổ `−x`). Tường `+x/±z` & lõi tầng 1–2 dày chống rải kiểu L18 (cần ≥ 4 TNT/cột) |
| Thân tháp văn phòng | `10.0 → 58.0` | `10.0 × 14.0`, lưới ô cửa sâu + đồng hồ mặt trơn (`y ≈ 50 m`, mặt `+x`) | Bê tông kiến trúc xám lạnh |
| Vành mái đua dày | `58.0 → 62.0` | `11.6 × 15.6` (đua `0.8 m` quanh chu vi) + hộp kỹ thuật mái | Bê tông xám đậm hơn thân tạo khối đỉnh nặng |

### S · Bệ cầu thang đá mặt trước — Tâm `(10.0, 0.0)`, cao **10.0 m**, ~55 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Bệ thang đá đặc + cột cờ trống | `0.0 → 10.0` | `6.0 × 18.0` dính mặt `+x` của `C` (khe tới cột chịu lực `C ≥ 2.2 m`) | Khối đá nặng chắn tầm nổ BT `1.8 m` (U-99 #03); 4 cột cờ kim loại trống (decor, 0 cờ) |

### O1, O2 · Hai khối văn phòng sau — Cao **18.0 m / 16.0 m**, ~55 khối/toà
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Vật liệu & vai |
|---|---|---|---|---|
| O1 · Văn phòng sau 1 | `(−11.0, −4.0)` | `9.0 × 9.0` | `18.0` | Bê tông `stiff-tip` (`pierTnt = 2`), `C` ngả `−x` đè + dọn Đ2 |
| O2 · Văn phòng sau 2 | `(−11.0, 7.0)` *(hoặc `z = 8.0–8.5`)* | `8.0 × 8.0` | `16.0` | Bê tông `stiff-tip` (`pierTnt = 2`), đặt nhô `+z` để **lộ 1 mép qua cạnh `C`** ngay ở góc mở màn 45° |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông + đá)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân tháp C & vành mái | `concrete` | Thân `#C7C9CC` · vành mái `#A6ABB2` · cửa sâu `#3F4D5C` | Sắc xám kiến trúc sắc nét trên nền tím Hard |
| 4 cột pilotis mặt `−x` | `pier` / `concrete` | Cột `#9CA3AF` · hốc sảnh sau `#2B3542` | Tương phản mạnh cột sáng / bóng tối để đọc ngay khi xoay |
| Bệ cầu thang đá S | `stone` | Bậc thang `#D6D3CD` · tường cánh `#B5B0A6` | Đá sáng nặng, không hở lỗ |
| Khối văn phòng O1, O2 | `concrete` | `#BAC4CE` · cửa kính ngang `#475569` | Hơi mát hơn `C` để tách lớp ở góc xoay |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi (`Pad (−1, 1) r = 20 m`):** `C = 11.31 m`, `S = 17.20 m`, `O1 = 17.33 m`, `O2 = 17.20 m` (0 vi phạm bãi; nếu dời `O1/O2` ra `x = −12` để khe `C–O = 4.5 m` và `O2 z = 8.5`, góc xa nhất `18.3 m ≤ 20 m`).
- **Tín hiệu góc mở (`+X, +Z`, §8):** Giữ `O2` ở `z = 7–8.5` để mép trước-trái của `O2` lộ rõ qua cạnh `C` trên khung mở màn `1080×1920`, mời người chơi tự xoay ra sau mà không cần chữ gợi ý.
- **Đo BotBench mù 3 hồ sơ (`U-97`):** Xác nhận bot không xoay (`moi`) `0–30 %`, bot thường có xoay `30–50 %`, rải 26 TNT trước/hông `< 85 %`.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tương phản cực mạnh giữa mặt tiền bậc thang đá kín và mặt sau 4 cột pilotis |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Bệ cầu thang đá rộng + cột cờ trống, vành mái đua dày + đồng hồ mặt trơn, mặt sau cột pilotis |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | C 62 m, O1/O2 18/16 m, bệ S 10 m cân đối |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc hành chính bê tông hiện đại đậm chất màn Khó |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng L24 trong Unity |
