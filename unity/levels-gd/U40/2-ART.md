# U40 · Twin Stage (Slot 40 · L40 · BOSS · THÁP CHUYỂN TẦNG) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U40/1-GD-SPEC.md` (bậc **Boss (B)**, cuối khu 4 chặng bê tông + thép, sau `L39` Nghỉ Block Party và trước `L41` Nghỉ Harbour Hall; kết cấu catalog U-99 **#13 sàn chuyển tầng** `U-99c` + **#05 nhà xanh chắn hướng đổ dễ**; `32 TNT`, `0` thùng đỏ, bài học `L4 phá trên`).
Bãi vàng §4: tâm `(0, 0)`, bán kính `r = 19 m` (`T` đế `12×12` tại `(−4, −2)` → `12.81 m`, `T` sàn chuyển `13×13` → `13.51 m`, `S` `11×6` tại `(−4, 11)` → `16.92 m`, `K` `6×6` tại `(10, −2)` → `13.93 m`; góc xa nhất **`16.92 m ≤ 17.7 m`** — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211`** (0 cột trần tầng trệt: cả đế `T` và sảnh `S` dùng tường + sảnh kính kín `P.gwall`), **khế ước màu `STYLE-GUIDE §0`** (không kính/sơn xanh dương trên `T` và `S`, giữ xanh dương độc quyền cho nhà xanh bảo vệ `K`) và **Gate 10 chống lặp hình** (từ 9 khối gạch thấp đa sắc của `L39` sang 1 đại tháp `64 m` đá travertine–đồng–kính rêu chia 2 chặng rõ rệt).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`, mỗi ảnh `≤ 470 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `twin-stage-concept.png` | Phối cảnh diorama 3/4 nắng sáng (`+X, +Z`): đại tháp `T` (`64 m`) chia 2 tầng kết cấu rõ rệt bằng sàn chuyển đồng sẫm đua dày `3 m` (`28–31 m`) nằm ngay trên tầng kỹ thuật lùi sâu (`24–28 m`) lộ rõ 4 trụ bê tông sáng; phía `+Z` là sảnh hội nghị `S` (`20 m`, thấp hơn `24 m` nên không che tầng kỹ thuật) cùng chất liệu travertine–đồng; phía `+X` là thư viện xanh bảo vệ `K` (`9 m`, tường xanh nhạt + mái xanh dương đậm + khiên vàng) |
| `twin-stage-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: đủ `T` (`64 m`, phân lớp đế `0–24 m` / tầng kỹ thuật `24–28 m` / sàn chuyển `28–31 m` / nửa trên `31–64 m`), `S` (`20 m`, đường gióng `24 m` chứng minh không che tầng kỹ thuật) và `K` (`9 m`, bẫy `+X`) |
| `twin-stage-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): đế đá travertine kem `#E4D8C4` + 4 trụ tầng kỹ thuật lộ sáng `#ECE6DA` + sàn chuyển đồng đua `#7B5D3F` viền sâm-panh `#C8B08E` + thân trên kính rêu `#2D5A68` vây `#D4B57E` + sảnh `S` đồng bộ + thư viện xanh `K` |
| `twin-stage-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tầng chuyển giàn treo thép xám chì `#475569` + thân kính khói (lặp ngôn ngữ thép tối `L38`, thanh giằng chéo làm mờ hình ảnh 4 trụ rời) |
| `twin-stage-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp bậc thang đá xám đồng sắc `#B2B7BE` / `#9AA0A8` (sàn chuyển `#13` chìm vào thân, khó đọc trong 1 giây ở `393 px`) |
| `twin-stage-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` theo **toạ độ §4**: `T (−4, −2)` (đế `12×12`, sàn chuyển `13×13`, nửa trên `9×9`, 4 trụ tầng kỹ thuật `1.4×1.4` ở `(−8.3/+0.3, −6.3/+2.3)`), `S (−4, +11)` `11×6`, `K (+10, −2)` `6×6`, Pad `(0, 0) r = 19 m`, khe `T–S = 4 m` (đường đổ `+Z` thắng), khe `T–K = 5 m` (bẫy `+X` → OOPS) và kiểm toán tia camera 45° `occ45` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Cao ốc Bệ Chuyển Tầng Đá Travertine Kem – Sàn Đồng Đua 3 m – Thân Kính Rêu Vây Sâm-Panh `64 m` + Sảnh `S` `20 m` đồng bộ + Thư viện Xanh `K` `9 m`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Đá travertine + sàn đồng đua + kính rêu vây sâm-panh** | **Đọc ngay 2 chặng & 4 trụ mảnh dưới sàn chuyển trong 1 giây ở 393 px; 0 xanh dương trên T/S; khác hẳn L39 & L38** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tầng chuyển giàn treo thép xám chì | Lặp ngôn ngữ thép tối giằng chéo của `L38 Braced Tower` trong cùng Khu 4; giằng chéo che mờ hình ảnh 4 trụ mảnh | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp bậc thang đá xám đồng sắc | Toàn tháp đơn sắc xám khiến băng sàn chuyển `28–31 m` kém tương phản, khó đọc điểm phá trên ở cỡ 393 px | 3 | 4 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc cơ chế `#13` trong 1 giây ở cỡ điện thoại (`393 px`):** Băng sàn chuyển dày `3 m` (`28–31 m`, đua `+1.5 m` mỗi phía) mang màu đồng-nâu sẫm `#7B5D3F` viền sâm-panh sáng `#C8B08E` cắt ngang rõ rệt giữa khối đế travertine sáng ấm `#E4D8C4` và thân trên kính rêu `#2D5A68`. Ngay dưới gầm sàn là khoảng lõm tối `#26313D` làm bật **4 trụ góc bê tông mảnh `1.4 m`** màu sáng `#ECE6DA`, tự nhiên dẫn mắt người chơi lên phá tầng `24–28 m` mà không cần chữ chỉ dẫn.
2. **Bảo toàn tuyệt đối màu ngữ nghĩa nhà xanh `K` (`STYLE-GUIDE §0`):** Toàn bộ `T` và `S` sử dụng bảng màu đá kem–đồng–kính rêu–sâm-panh (`0` sắc xanh dương), giúp thư viện `K` (`#D9E8FF / #2F56C4` + khiên vàng) ở phía `+X` nổi bật ngay lập tức như vùng cấm đụng.
3. **Loại PA2 & PA3:** PA2 trùng lặp mạnh ngôn ngữ giàn thép tối với `L38` (ngay sát trong Khu 4); PA3 quá đồng màu làm mất độ rõ của tầng chuyển `#13`.

## 2. Kích thước dựng hình (mét) cho builder U-236 (theo PA1 chọn & toạ độ §4)

### T · Tháp chuyển tầng chủ lực — Tâm `(−4.0, −2.0)`, cao **64.0 m**, ~80 % khối lượng
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Đế dưới (`lower`)** | `0.0 → 24.0` | `12.0 × 12.0` | 4 trụ góc bê tông `2.4 m` + tường tầng trệt kín + sảnh kính 2 tầng (`P.gwall`, **0 cột trần U-211**), `stiff-tip pierTnt 3`, 3 đoạn thân + lõi `3 × 3 m` (~45 % khối lượng). Đánh mặt `+X` → ngã đè `K` (**OOPS**). |
| **Tầng kỹ thuật (`mech`)** | `24.0 → 28.0` | `10.0 × 10.0` (lùi `1.0 m`) | **4 trụ góc mảnh `1.4 × 1.4 m`** (`pierTnt 2`) tại tâm `(−8.3, −6.3)`, `(−8.3, +2.3)`, `(+0.3, −6.3)`, `(+0.3, +2.3)` + lõi `2 × 2 m` (`chp 6`) bọc lam tối. Đợt 1 đặt `2+2+2+2` (8 TNT) gãy toàn tầng. |
| **Sàn chuyển tầng (`slab`)** | `28.0 → 31.0` | `13.0 × 13.0` (đua `+1.5 m`, dày `3.0 m`) | 1 khối bê tông nguyên khối `hp ×4` (~5 % khối lượng), bọc gờ đồng `#7B5D3F` viền `#C8B08E`; khi 4 trụ kỹ thuật gãy thì rơi thẳng `4 m` đè vỡ đế (`landShatter`). |
| **Nửa trên (`upper`)** | `31.0 → 64.0` | `9.0 × 9.0` (`31–59 m`), thu bậc `7.8 × 7.8` (`59–62 m`), phòng máy `5.2 × 5.2` (`62–64 m`) | 4 trụ góc + 4 đoạn thân (`stiff-tip pierTnt 2`, ~30 % khối lượng), kính rêu `#2D5A68` + vây dọc sâm-panh `#D4B57E`. Đợt 2 đặt `2+2` mặt `+Z` để ngã `+Z` đè sảnh `S`. |

### S & K · Sảnh hội nghị & Thư viện xanh bảo vệ — toạ độ §4
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Tầng trệt (`U-211`) & vai |
|---|---|---|---|---|
| **S · Sảnh hội nghị** | `(−4.0, +11.0)` | `11.0 × 6.0` (khe `T–S = 4.0 m`) | `20.0` | `g7uPilotis band` có tường tầng trệt kín + kính ngang (`U-211`, 0 cột trần), 3 đoạn, `pierTnt 2` (~20 % khối lượng). Cao `20 m < 24 m` nên **không che tầng kỹ thuật**; đón cú ngã `+Z` của `T` ở Đợt 2. |
| **K · Thư viện xanh (`keep`)** | `(+10.0, −2.0)` | `6.0 × 6.0` (khe `T–K = 5.0 m`) | `9.0` | Khối `keep: true`, `keepMax = 5 %` mặc định; đứng ngay hướng ngã dễ `+X` của `T` để tạo bẫy OOPS rõ ràng; thấp `9 m` nên không che chân đế `+X` hay tầng kỹ thuật. |

## 3. Kiểm toán che khuất `occ45` & Bãi vàng (`U-52`)
- **Bãi vàng (`Pad r = 19 m`):** góc xa nhất là góc tây-nam của `S (−9.5, 14.0)` = **`16.92 m`** (`≤ 17.7 m`, sạch 100 % U-52).
- **Che khuất tầng kỹ thuật `24–28 m` (`pitch = 0.36 rad`, `D ∈ {∞, 60, 90, 130 m}`):**
  - **Cam mở màn web `+X+Z` (Unity `U-12a`):** lộ **`3/4` trụ** — `M11 (+0.3, +2.3)`: `67–89 %`, `M10 (+0.3, −6.3)`: `67–78 %`, `M01 (−8.3, +2.3)`: `67–78 %` (chỉ `M00` góc khuất sau lưng bị lõi/sàn tự che). Đạt **`2/2` cặp `+X`** và **`2/2` cặp `+Z`**.
  - **Cam dấu ngược `−X+Z`:** lộ **`3/4` trụ** (`M00`, `M01`, `M11`) → đạt yêu cầu §4 (`≥ 1` trụ mỗi cặp `+x`/`+z` ở cả hai dấu).

## 4. Bảng màu & vật liệu (sRGB, chặng bê tông + thép, tương thích `CityBackdrop.cs`)
| Bộ phận | Key đề xuất cho builder | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Đế dưới `T` & tường `S` | `lower` / `stone` | `tx-stone` | `#E4D8C4` · viền `#B8A58B` | Đá travertine kem ấm, giữ tầng trệt đặc-kính `U-211` |
| 4 trụ tầng kỹ thuật `T` | `mechPier` / `pier` | `tx-concrete` | `#ECE6DA` (lõi lam `#26313D`) | Sáng bật trên nền lam tối để mời đặt `2+2+2+2` |
| Sàn chuyển tầng `T` & viền mái `S` | `slab` / `trim` | `tx-steel` / `tx-concrete` | `#7B5D3F` · gờ `#C8B08E` | Băng đồng sẫm dày `3 m` đọc ngay trong 1 giây |
| Thân trên `T` | `upper` / `glass` | `tx-glass` / `tx-steel` | Kính rêu `#2D5A68` · vây `#D4B57E` | **Tuyệt đối không xanh dương**; tách rõ với đế kem |
| Thư viện bảo vệ `K` | `keep` (có sẵn) | `tx-concrete` | Tường `#D9E8FF` · mái `#2F56C4` | Chuẩn nhà xanh `keep` + khiên vàng `STYLE-GUIDE §0` |

## 5. Lưu ý phối hợp cho builder Claude (`U-236`)
1. **Tách key vật liệu rõ trên `T`:** giữ key riêng cho `lower` (đế `0–24 m`), `mech` (`24–28 m`), `slab` (`28–31 m`) và `upper` (`31–64 m`) (hoặc đặt tag/sub-building tương ứng trong `L40.json`) để ở lượt skin `U-237` sau khi chốt `L40.json`, `CityBackdrop.cs` phủ đúng 2 tông travertine–đồng–kính rêu mà không đụng vật lý/JSON.
2. **Dự phòng `#01 + #05 + #06` (nếu `#13` trượt cổng PhysX §7.1):** giữ nguyên bảng màu travertine–đồng–kính rêu–sâm-panh và toạ độ `T / S / K` này để không phá ma trận chống lặp Gate 10 của lô `L40–L49`.

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Đại tháp `64 m` chia đôi bằng băng đồng đua `3 m` trên 4 trụ sáng đọc tức thì; nhà xanh `K` tách màu tuyệt đối |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Sảnh kính 2 tầng travertine, tầng kỹ thuật lam tối 4 trụ lộ, sàn chuyển đồng đua viền sâm-panh, vây kính rêu + mái giật bậc |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp Boss `64 m` sừng sững bên sảnh `20 m` và thư viện `9 m`, xứng tầm chốt Khu 4 |
| Không phải đồ chơi / hộp xếp | **5/5** | Cao ốc đô thị chuyển tầng thật, 0 cột trần tầng trệt (`U-211`), không tên thật/logo |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm sau khi Claude dựng & chốt `L40.json` trên Unity |
