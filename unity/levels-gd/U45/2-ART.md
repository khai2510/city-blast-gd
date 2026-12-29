# U45 · Glass Keep (Slot 45 · L45 · KHÓ · KHU 5) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U45/1-GD-SPEC.md` (bậc **Khó (H)**, Khu 5 chặng **bê tông + kính**, ngay sau Thường `L44 Arcade Front` và trước Nghỉ `L46 Night Market`; bài học **L7 lái tránh** · catalog U-99 **#05 nhà xanh chặn hướng đổ thuận** + **#07 đế rộng 3×2 phá đồng bộ hai trụ kề cùng mặt**; **không dùng `layer7`**, lớp vỏ kính 2 lớp giữ làm **hình**; `30 TNT`, lời giải mẫu ≈ `10 TNT` trong `2` đợt: Đợt 1 = `3+3 TNT` cặp trụ `z+` giữa + góc `x+`, Đợt 2 = `2+2 TNT` vào toà góc `B`; `1` nhà xanh bảo vệ `K`, `0` thùng nổ, không thẻ mới).
Bãi vàng §4: tâm `(0, 0)`, bán kính `r = 19 m` (`G` `15×9 m` tại `(−4.0, −6.0)` → góc xa nhất `(−11.5, −10.5)` = **`15.57 m ≤ 17.7 m`**; `A` `9×6 m` tại `(−7.0, +5.5)` → góc xa nhất `(−11.5, +8.5)` = **`14.30 m ≤ 17.7 m`**; `B` `5×5 m` tại `(+8.0, +10.5)` → góc xa nhất `(+10.5, +13.0)` = **`16.71 m ≤ 17.7 m`**; `K` `6×6 m` tại `(+9.5, −7.0)` → góc xa nhất `(+12.5, −10.0)` = **`16.01 m ≤ 17.7 m`** — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211` (`0` cột trần)**: tầng trệt tháp `G` dùng sảnh kính cửa hàng `gwall { shop: ['x+', 'z+'] }` lùi sâu giữa `6` trụ bê tông `pw 2.0, gh 10 m` (có tường kính thật nhưng trụ vẫn đọc rõ 2 hàng); `A`, `B`, `K` đều đặt trên đất với tường tầng trệt đầy đủ.
Tuân thủ **khế ước màu `STYLE-GUIDE §0`** (**0** sơn/kính xanh dương đậm trên `G/A/B` — xanh dương `#2F56C4 / #D9E8FF` độc quyền cho nhà xanh `K`; **0** tên thật/logo) và **Gate 10 chống lặp hình** (tách hoàn toàn khỏi thương xá ấm–xanh rừng `L44 Arcade Front`, khác hẳn `L23 Teal Curtain` ngọc lam đậm lõi tối, và mở nhịp trước chợ đêm vòng cung đèn lồng ấm `L46 Night Market`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`, mỗi ảnh `≤ 867 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `glass-keep-concept.png` | Phối cảnh diorama 3/4 nắng sáng (`768×768`, `867 KB`): tháp văn phòng lăng kính vỏ đôi `G` (`64 m`, kính bạc–ngọc lam sáng `#85BBB7 / #9CC7C4` + khung nhôm bạch kim dày nổi `#DCE4EB` + lõi bê tông ấm `#B6ABA0` thấy mờ bên trong + đỉnh vát cân xứng + sảnh kính lùi lộ hàng trụ bê tông sáng), nhà xanh bảo vệ `K` (`6×6×6 m`, tường `#D9E8FF` + mái `#2F56C4` viền vàng) đứng sát mặt phải `+x`, dãy văn phòng thấp đá kem `A` (`15 m`, cửa sổ băng ngang) trước mặt `+z`, và toà góc đá cát `B` (`15 m`, mái hiên xám đá) ở góc phố `+x+z`; `0` chữ/logo, `0` xanh dương đậm trên `G/A/B` *(lưu ý tỷ lệ concept: đế sảnh vẽ theo lưới mặt đứng để gợi chất kiến trúc; số trụ dựng chuẩn `3×2 = 6` trụ theo `elevation` & `plan`)* |
| `glass-keep-elevation.png` | **Mặt đứng phương án chọn (PA1)** (`1800×1120`, `1 m = 10.5 px`, `513 KB`): mặt cắt đứng dọc `−Z → +Z` (`G` `64 m` + khe `4 m` + `A` `15 m` + mũi tên Đợt 1 `3+3 TNT`), khung mặt đứng tiền cảnh `+Z` theo trục `X` (`G` `15 m` `3` trụ trước + khe `3 m` + nhà xanh `K` `6 m` + bẫy OOPS `+X` + toà góc `B` `15 m`), bảng vai trò/màu sRGB, thẻ màn và tóm tắt phát hiện `occ45` |
| `glass-keep-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**, `20/20`, `513 KB`): lăng kính vỏ đôi bạc–ngọc lam sáng `#85BBB7` + khung bạch kim `#DCE4EB` + lõi bê tông ấm `#B6ABA0` tách biệt 100 % với nhà xanh `K` và `L23 Teal Curtain` |
| `glass-keep-elevation-opt2.png` | Mặt đứng PA2 (không chọn P2, `13/20`, `328 KB`): tháp kính xanh dương Cobalt `#2563EB / #1E40AF` mái bằng — **vi phạm khế ước màu `STYLE-GUIDE §0`** vì trùng sắc với nhà xanh bảo vệ `K` (`#2F56C4`) đứng ngay sát cạnh `3 m`, làm nhiễu trực giác tránh OOPS và đục che lõi bê tông |
| `glass-keep-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2, `14/20`, `280 KB`): tháp bê tông lam đứng dày `#94A3B8 / #CBD5E1` — che kín `> 70 %` mặt kính, đánh mất khoảnh khắc wow *"lớp kính mặt dựng vỡ tung trước"*, làm mờ hàng `6` trụ đế `3×2` và lặp ngôn ngữ lam xám của `L37`/`L42` |
| `glass-keep-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` theo **toạ độ §4** (`468 KB`): `G (−4.0, −6.0)` `15×9 m` đủ `6` trụ `2.0×2.0 m` (đánh dấu cặp đúng `3T` `z+`, trụ góc quyết định `x+z+`, bẫy `x+z−`), `A (−7.0, +5.5)` `9×6 m`, `B (+8.0, +10.5)` `5×5 m`, `K (+9.5, −7.0)` `6×6 m`, hai dải đổ `+Z` / `+X`, tia nhìn `45°` chứng minh **`B` đang nằm đúng tâm tia tới trụ `G:z+_mid`** và khung đứt tím gợi ý vị trí `B' (−14.0, +0.5)` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp Lăng Kính Vỏ Đôi Kính Bạc–Ngọc Lam Sáng `#85BBB7` + Khung Bạch Kim `#DCE4EB` + Lõi Bê Tông Ấm `#B6ABA0` `64 m`, Cạnh Nhà Xanh `K` `6 m` & Văn Phòng Đá Kem/Cát `A/B` `15 m`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Lăng kính vỏ đôi bạch kim–ngọc lam sáng & lõi BT ấm** | **Tách bạch 100 % nhà xanh `K` ở `393 px`; thấy mờ lõi bê tông sau vỏ kính sáng; đọc rõ `6` trụ `3×2` giữa sảnh kính lùi; khác hẳn `L23 Teal Curtain`** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA3 (`-opt3.png`) · Tháp bê tông lam đứng dày che kính | Lam bê tông chiếm `> 70 %` mặt đứng làm mất bản sắc Glass Keep & khoảnh khắc vỡ kính, đế nặng làm mờ `6` trụ `3×2`, lặp ngôn ngữ `L37`/`L42` | 3 | 4 | 4 | 3 | **14/20** | So sánh |
| PA2 (`-opt2.png`) · Tháp kính xanh dương Cobalt mái bằng | Trùng họ màu xanh dương với nhà bảo vệ `K` cách `3 m` (vi phạm `STYLE-GUIDE §0`), gây nhiễu trực giác tránh OOPS, kính đục che lõi & hộp thẳng đơn điệu | 2 | 4 | 4 | 3 | **13/20** | Không chọn |

**Lý do chọn PA1:**
1. **Giữ trọn độc quyền màu xanh dương cho nhà bảo vệ `K` (`STYLE-GUIDE §0`):** Tháp `G` dùng kính **bạc–ngọc lam nhạt `#85BBB7 / #9CC7C4`** kết hợp khung **nhôm bạch kim sáng `#DCE4EB`** và lõi **bê tông ấm `#B6ABA0`**; `A` và `B` dùng đá kem/đá cát ấm (`#EAE2D2 / #DDD0BC`). Nhờ đó nhà xanh `K` (`#2F56C4 / #D9E8FF`) nổi bật tức thì ở sát mặt phải `+x` dù chỉ cao `6 m`.
2. **Tách biệt rõ rệt khỏi `L23 Teal Curtain`:**

| Tiêu chí | `L23 Teal Curtain` (Thường) | `L45 Glass Keep` PA1 (Khó) |
|---|---|---|
| Tông kính & khung | Ngọc lam đậm `#2C8B8A`, phào nhôm mảnh mỗi 4 tầng | **Kính bạc–ngọc lam sáng `#85BBB7 / #9CC7C4`, khung bạch kim dày nổi `#DCE4EB` mọi tầng** |
| Lõi bên trong | Lõi tối đục, không lộ cấu trúc 2 lớp | **Lõi bê tông ấm `#B6ABA0` thấy mờ rõ sau lớp kính ngoài** |
| Hình bóng đỉnh | Đỉnh vát chéo 1 phía cao dần về `−x` | **Đỉnh vát lăng kính cân xứng (`58 → 64 m`) có viền bạch kim** |
| Tầng trệt (`U-211`) | 4 cột trần hở (`gh 7 m`, không tường sảnh) | **Sảnh kính cửa hàng `gwall shop x+/z+` (`gh 10 m`, `0` cột trần) lộ `6` trụ mảnh `3×2`** |
| Bối cảnh xung quanh | 2 đế kem–gạch đối xứng, `0` nhà xanh | **Nhà xanh `K` sát bên phải `+x` (`3 m`) + văn phòng `A` phía trước + toà góc `B`** |

3. **Đọc ngay bài toán chọn cặp trụ `3×2` (`#05 + #07`) trong 1 giây ở `393 px`:** Sảnh kính lùi màu xanh-than đậm `#2E4E56` làm bật lên `6` trụ bê tông sáng mảnh (`pw 2.0 m`, `gh 10 m`), cho thấy rõ trụ góc gần nhất `(x+ z+)` thuộc cả hai mặt — chọn cặp mặt trước (`z+`) đổ ra `A`, chọn cặp mặt phải (`x+`) đè ngay nhà xanh `K`.

## 2. Kích thước dựng hình (mét) khớp 100 % `U45/1-GD-SPEC.md` (§2, §4)

### G · Tháp văn phòng kính vỏ đôi — Tâm `(−4.0, −6.0)`, `15.0 (x) × 9.0 (z) m`, cao **64.0 m**, ~62 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Đế 6 trụ & sảnh kính (`U-211`)** | `0.0 → 10.0` | `15.0 × 9.0` (`gx 3, gz 2`, `pw 2.0 m`, `gh 10.0 m`, nhịp `x 6.5–7.5 m`, `z 7.0–9.0 m`) | `g7uPilotis P.curt`, `stiff-tip reach 1.1 pierTnt 3`, Unity `shove 7 + shoveAll`; `gwall { shop: ['x+', 'z+'] }` lùi sâu (`0` cột trần `U-211`). Tâm 6 trụ: `x ∈ {−10.5, −4.0, +2.5}`, `z ∈ {−9.5, −2.5}`. |
| **Thân 7 tầng vỏ kính + lõi BT** | `10.0 → 58.0` | `15.0 × 9.0` (`ns 7`, `~6.85 m`/tầng; lõi trong `~10×5 m`) | Lớp vỏ kính bạc–ngọc lam sáng `#85BBB7 / #9CC7C4` + khung bạch kim dày `#DCE4EB` + lõi bê tông ấm `#B6ABA0` thấy mờ bên trong (tách key vỏ kính riêng để `Fx.Glass` vỡ trước khi tháp ngả). |
| **Đỉnh vát lăng kính cân xứng** | `58.0 → 64.0` | Vát đều `4` mặt từ `15×9 m` lên `12×6 m` | Khung đỉnh bạch kim `#DCE4EB` + mặt kính sáng `#CFE8E6`, tạo hình bóng thanh thoát, khác hẳn đỉnh vát xiên `L23`. |

### A · Dãy văn phòng thấp — Tâm `(−7.0, +5.5)`, `9.0 (x) × 6.0 (z) m`, cao **15.0 m**, ~24 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **3 tầng văn phòng mái bằng** | `0.0 → 15.0` | `9.0 × 6.0` (`x: −11.5…−2.5`, `z: +2.5…+8.5`, `fh 5.0, ns 3`) | `g7uBrickHouse flat brittle`, `weak-tip pierTnt 2`; tường đá vôi kem sáng `#EAE2D2`, cửa sổ băng ngang xanh-than `#4A5D66`, diềm mái đá `#D5CBB8`. Nằm trọn trong dải đổ `+Z` của `G` (khe `4.0 m`). |

### B · Toà góc phố — Tâm `(+8.0, +10.5)`, `5.0 (x) × 5.0 (z) m`, cao **15.0 m**, ~14 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **3 tầng góc phố & mái hiên** | `0.0 → 15.0` | `5.0 × 5.0` (`x: +5.5…+10.5`, `z: +8.0…+13.0`, `fh 5.0, ns 3`) | `g7uBrickHouse flat brittle`, `weak-tip pierTnt 2`; mặt tiền đá cát ấm `#DDD0BC`, cửa sổ vuông gọn & mái hiên tầng trệt xám đá `#4C5866`. Nằm ngoài dải đổ `+Z` (`2.0 m`) — là việc riêng Đợt 2 (`2+2 TNT`). *(Xem phát hiện che khuất `occ45` ở §3 & §5 bên dưới!)* |

### K · Nhà xanh bảo vệ (`keep`) — Tâm `(+9.5, −7.0)`, `6.0 (x) × 6.0 (z) m`, cao **6.0 m**, CẤM CHẠM
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Văn phòng 2 tầng bảo vệ** | `0.0 → 6.0` | `6.0 × 6.0` (`x: +6.5…+12.5`, `z: −10.0…−4.0`, `floors 2`) | `keep6 cx 3 cz 3 floors 2`, `keepMax 0.05`; tường xanh dương nhạt `#D9E8FF`, mái bằng xanh hoàng gia `#2F56C4`, khiên vàng. Nằm trọn trong dải đổ `+X` (khe `3.0 m` → OOPS chắc chắn) và nằm ngoài dải `+Z` đúng `3.0 m`. |

## 3. Kiểm toán che khuất `occ45` & Bãi vàng (`U-52`) — PHÁT HIỆN QUAN TRỌNG CHO CLAUDE (`U-236`)
- **Bãi vàng (`Pad (0, 0)`, `r = 19 m`, biên an toàn `≤ 17.7 m`):**
  - `G`: `15.57 m` · `A`: `14.30 m` · `B`: `16.71 m` · `K`: `16.01 m` → **4/4 toà đạt `≤ 17.7 m`**.
- **Kiểm toán chiếu tia `45°` ở góc mở `q0 (+X, +Z, pitch = 0.36 rad ≈ 20.6°, D = ∞ / 60 / 90 / 130 m)`:**
  - **`G:z+_x+` `(3.5, −1.5)` (trụ góc quyết định):** **LỘ 100 %** trên toàn chiều cao `y = 0.6…9.5 m` ở mọi `D` ✓.
  - **`G:x+_z−` `(3.5, −9.5)` (trụ bẫy mặt bên):** bị `K` (`6 m`) che phần chân `y ≤ 4.0 m`, **LỘ HOÀN TOÀN phần trên `y = 4.0…9.5 m` (`D 60/90`) & `y = 5.0…9.5 m` (`D 130/∞`)** — khớp đúng chủ ý §4 (bẫy phải với tới được ở góc mở) ✓.
  - **`G:z+_x−` `(−10.5, −1.5)` (trụ góc trái):** khuất `100 %` sau `A` (`15 m`) — đã dự liệu và chấp nhận trong §4 ✓.
  - **CẢNH BÁO `G:z+_mid` `(−4.0, −1.5)` (trụ giữa mặt trước — trụ chính của lời giải Đợt 1):** bị **`B` `(8.0, 10.5, 5×5×15 m)` CHE KÍN 100 % (`y = 0.6…9.5 m`, mọi `D = ∞/60/90/130`)!**
    - *Nguyên nhân hình học:* `B − G:z+_mid = (+8.0 − (−4.0), +10.5 − (−1.5)) = (+12.0, +12.0)` — tâm toà `B` nằm **chính giữa tia nhìn `45°` `z = x + 2.5`** (ở §4 phiếu mới kiểm tra tránh `A` mà chưa giao cắt với `B`; ở khoảng cách ngang `16.97 m`, tia `y = 0..8.6 m` nâng thêm `6.38 m` chạm đúng mặt `B` cao `15 m`).
    - *2 hướng chỉnh siêu gọn cho Claude khi dựng web `U45` (giữ nguyên 100 % kiến trúc, bảng màu PA1 và bài học):*
      1. **Gợi ý 1 (nhỏ nhất — giữ nguyên vị trí `B (8.0, 10.5)`):** hạ `B` xuống `2` tầng `H = 10 m` (có thể mở rộng `6×6×10 m` giữ tỷ trọng `~14 %`, `far = 17.41 m ≤ 17.7 m`) → **`G:z+_mid` lộ hoàn toàn phần trên `y = 5.0…9.5 m`** ở mọi `D` (đặt bom trực tiếp ở `q0` giống hệt cách chạm trụ bẫy `x+_z−` phía trên `K`).
      2. **Gợi ý 2 (sạch 100 % từ mặt đất):** dời `B'` sang góc trái **`(−14.0, +0.5)`** (`5×5×15 m`, `far = 16.77 m ≤ 17.7 m`, ngoài cả hai dải đổ `+Z` và `+X`, cách `G` `2.5 m` & `A` `2.5 m`) → **cả `G:z+_mid` lẫn `G:z+_x+` lộ `100 %` (`y = 1…9.5 m`, mọi `D`)**, đồng thời giữ nguyên độ lộ phần trên của trụ bẫy `G:x+_z−`!

## 4. Bảng màu & vật liệu (sRGB, chặng bê tông + kính, tương thích `CityBackdrop.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Vỏ kính ngoài `G` (`10–64 m`) | Mặt dựng kính đôi (`glass`/`shell`) | `tx-glass` (`WindowGlass`) | `#85BBB7` · sáng `#9CC7C4` · đỉnh `#CFE8E6` | Kính bạc–ngọc lam sáng, **0** xanh dương đậm |
| Khung nhôm mô-đun & viền đỉnh `G` | Khung đứng/đai tầng bạch kim | `tx-steel` / `tx-concrete` | `#DCE4EB` · bóng `#B8C7D4` | Nổi sắc nét ở `393 px`, phân biệt hẳn `L23` |
| Lõi bê tông trong & 6 trụ đế `G` | Kết cấu chịu lực (`core`/`pier`) | `tx-concrete` / `tx-pier` | Lõi `#B6ABA0` · 6 trụ `#D5CEC4` | Lõi ấm lộ mờ sau kính; trụ sáng bật trên sảnh tối |
| Sảnh kính tầng trệt `G` (`gwall.shop`) | Cửa hàng sảnh lùi (`0–10 m`) | `tx-glass` (`WindowGlass`) | `#2E4E56` | Xanh-than trầm lùi sâu làm bật 6 trụ `3×2` |
| Dãy văn phòng thấp `A` (`15 m`) | Mặt tiền đá sáng + kính băng | `tx-stone` + `WindowGlass` | Tường `#EAE2D2` · kính `#4A5D66` | Tông ấm sạch, làm nền rõ cho tháp kính đổ đè |
| Toà góc phố `B` (`15 m`) | Mặt tiền đá cát + mái hiên | `tx-stone` / `tx-brick` | Tường `#DDD0BC` · hiên `#4C5866` | Tách nhẹ sắc ấm khỏi `A`, không dùng gạch đỏ |
| Nhà xanh bảo vệ `K` (`6 m`) | `keep6` có sẵn | Material `keep` sẵn có | Tường `#D9E8FF` · mái `#2F56C4` | **Duy nhất** mang sắc xanh dương trên toàn màn |

## 5. Lưu ý phối hợp cho builder & skin Unity (`U-236` / `U-237`)
1. **Xử lý che khuất `B → G:z+_mid` trước khi xuất `L45.json`:** chọn Gợi ý 1 (`B` hạ `H = 10 m` tại `(8.0, 10.5)`) hoặc Gợi ý 2 (`B'` tại `(−14.0, +0.5)`), chạy lại `occ45` xác nhận cả 2 trụ cặp đúng (`z+_mid`, `z+_x+`) và 2 trụ cặp bẫy (`x+_z+`, `x+_z−`) đều với tới được ở `q0`.
2. **Cổng chữ `m6gate.py` (`≤ 6` từ từ `L37+`):** `ftip` trong `U45/1-GD-SPEC.md §1` đang là `"Tip it away from the blue house."` (`7` từ) — Claude lưu ý rút gọn xuống `≤ 6` từ (ví dụ `"Tip away from the blue house."`, `6` từ) để qua sạch cổng chữ `m6gate.py`!
3. **Tách key vật liệu vỏ kính & lõi bê tông (`U45 §3`):** trên `g7uPilotis P.curt` giữ key riêng cho lớp vỏ kính ngoài (`glass`/`shell`) và lõi bê tông (`core`/`pier`) để khi triển khai skin `U-237` trong `CityBackdrop.cs` + `Fx.cs` (sau khi `L45.json` PASS), cú ngã Đợt 1 bật mưa mảnh kính `Fx.Glass` lấp lánh trước khi lộ lõi bê tông ấm (`0` đổi vật lý/collider).

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp lăng kính bạc–bạch kim tách bạch 100 % khỏi nhà xanh `K` (`#2F56C4`) sát bên phải và cặp văn phòng đá kem/cát `A/B`; 6 trụ `3×2` đọc rõ trên nền sảnh kính tối |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Mặt dựng kính đôi lộ lõi bê tông ấm + hệ khung bạch kim nổi + đỉnh vát lăng kính cân xứng + sảnh kính 6 trụ `U-211` + dãy cửa sổ băng ngang `A` + mái hiên góc phố `B` |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp `64 m` cao gấp `4.27×` dãy văn phòng `15 m` và `10.67×` nhà xanh `6 m` (đạt chuẩn `≥ 60 m` Khu 5), tạo cảm giác hồi hộp "sượt qua nhà xanh 3 m" cực rõ |
| Không phải đồ chơi / hộp xếp | **5/5** | Ngôn ngữ cao ốc văn phòng vỏ kính kép hiện đại mạch lạc, khác hẳn `L23 Teal Curtain` và `L44 Arcade Front`, `0` cột trần `U-211`, `0` tên thật/logo |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm sau khi Claude dựng, kiểm & chốt `L45.json` trên Unity |
