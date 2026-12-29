# U45 · Glass Keep (Slot 45 · L45 · KHÓ · KHU 5) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U45/1-GD-SPEC.md` (bậc **Khó (H)**, Khu 5 chặng **bê tông + kính**, ngay sau Thường `L44 Arcade Front` và trước Nghỉ `L46 Night Market`; bài học **L7 lái tránh** · kết cấu U-99 **#05 nhà xanh chặn hướng đổ thuận** + **#07 đế rộng `3 × 2` trụ, phá đồng bộ hai trụ kề cùng mặt**; **không** dùng `layer7` tránh lỗi L18 — "vỏ kính 2 lớp" chỉ làm hình ảnh + Fx mảnh vỡ kính; `30 TNT`, lời giải mẫu ≈ `10 TNT` `2` đợt hoặc `1` đợt vai giỏi, `1` nhà xanh `keep`, `0` thùng nổ, không thẻ mới).
Bãi vàng §4: tâm `(0, 0)`, bán kính `r = 19 m` (`G` `15×9 m` tại `(−4.0, −6.0)` → góc xa nhất `(−11.5, −10.5)` cách tâm **`15.57 m ≤ 17.7 m`**; `A` `9×6 m` tại `(−7.0, +5.5)` → góc xa nhất `(−11.5, +8.5)` cách tâm **`14.30 m ≤ 17.7 m`**; `B` `5×5 m` tại `(+8.0, +10.5)` → góc xa nhất `(+10.5, +13.0)` cách tâm **`16.71 m ≤ 17.7 m`**; `K` `6×6 m` tại `(+9.5, −7.0)` → góc xa nhất `(+12.5, −10.0)` cách tâm **`16.01 m ≤ 17.7 m`**; khe `G–K = 3.0 m`, khe `G–A = 4.0 m`, `B` cách dải đổ `+Z` `2.0 m` — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211` (`0` cột trần)**: tầng trệt `G` (`gh 10 m`) có sảnh kính cửa hàng lùi vào giữa `6` trụ chịu lực (`gwall { shop: ['x+', 'z+'] }`), cả `A` (`15 m`), `B` (`15 m`) và `K` (`6 m`) đều có tường tầng trệt thật vì `L42 Back Court` đã dùng suất cột trần duy nhất (`1/10`) của lô `L40–L49`.
Tuân thủ **khế ước màu `STYLE-GUIDE §0`**: **DUY NHẤT nhà xanh `K`** mang xanh dương hoàng gia (`#D9E8FF` tường + `#2F56C4` mái + khiên vàng); toàn bộ `G`, `A`, `B` tuyệt đối **0** xanh dương đậm, **0** gạch đỏ bão hoà, **0** tên thật/logo. Tách biệt **Gate 10** khỏi `L23 Teal Curtain` (kính ngọc lam đậm + lõi tối) bằng kính bạc–ngọc lam sáng + khung bạch kim nổi + lõi ấm, và chuyển nhịp rõ giữa thương xá vôi vàng–hiên xanh rừng `L44` và chợ đêm vòng cung đèn lồng ấm `L46`.

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`, mỗi ảnh `≤ 851 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `glass-keep-concept.png` | Phối cảnh diorama 3/4 nắng sáng bệ tròn (`768×768`, `851 KB`): tháp lăng kính văn phòng vỏ đôi `G` (`15×9×64 m`, kính bạc–ngọc lam sáng `#85BBB7 / #9CC7C4`, khung nhôm bạch kim nổi `#DCE4EB`, lõi bê tông ấm `#B6ABA0` thấy mờ bên trong, đỉnh vát lăng kính, tầng trệt sảnh kính lùi giữa hàng trụ chịu lực `0` cột trần `U-211`); sát bên phải (`+X`) là nhà xanh bảo vệ `K` nhỏ (`6×6×6 m`, tường `#D9E8FF`, mái xanh `#2F56C4`); ngay phía trước (`+Z`) là dãy văn phòng thấp `A` (`9×6×15 m`, đá vôi sáng `#EAE3D5` + băng kính ngang); góc phải phía trước là toà góc phố `B` (`5×5×15 m`, đá cát `#DFD2BE` + mái hiên than `#525C68`); `0` xanh dương trên `G/A/B`, `0` chữ/logo |
| `glass-keep-elevation.png` | **Mặt đứng phương án chọn (PA1)** (`1800×1120`, `1 m = 10.5 px`, `523 KB`): mặt đứng trục `−X → +X` đặt `G` (`15 m` rộng, `64 m` cao, `gh 10 m`, `3` trụ lộ hàng trước, vỏ kính bạc–ngọc lam + khung bạch kim + lõi ấm thấy mờ + vát đỉnh) cạnh khe `3 m` và nhà xanh `K` (`6 m`) minh hoạ bẫy OOPS `+X`, kèm mặt cắt dọc trục đổ đúng `−Z → +Z` (`G → 4 m → A 15 m` & `B 15 m` ngoài dải), nhịp phá `2` đợt (`10 TNT / 30 TNT`) và bảng vai trò/màu sRGB |
| `glass-keep-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**, `20/20`, `523 KB`): lăng kính vỏ đôi kính bạc–ngọc lam sáng `#85BBB7 / #9CC7C4` + khung nhôm bạch kim `#DCE4EB` + lõi bê tông ấm `#B6ABA0` đứng cạnh nhà xanh `K` (`#2F56C4`) |
| `glass-keep-elevation-opt2.png` | Mặt đứng PA2 (**LOẠI** P2, `12/20`, `268 KB`): tháp kính xanh cobalt đậm `#2852B8 / #1E3A8A` — vi phạm khế ước màu `STYLE-GUIDE §0` (trùng tông mái nhà bảo vệ `K` `#2F56C4` ở `393 px`, che tối lõi ấm, lặp sắc đậm của `L23 Teal Curtain`) |
| `glass-keep-elevation-opt3.png` | Mặt đứng PA3 (không chọn P2, `13/20`, `244 KB`): tháp bê tông lam đứng dày `#9CA3AF` — che kín gần `70 %` diện tích kính, đánh mất hoàn toàn bản sắc *"Glass Keep"* và khoảnh khắc wow *"vỏ kính vỡ tung trước"*, lặp tông bê tông xám với `L21`/`L42`/`L48` |
| `glass-keep-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` theo **toạ độ §4** (`447 KB`): `G (−4.0, −6.0)` `15×9 m` với đủ `6` trụ `3×2` (`2.0×2.0 m`), dải đổ đúng `+Z` (xanh lá) qua `A (−7.0, +5.5)`, dải bẫy `+X` (đỏ) đè `K (+9.5, −7.0)`, toà góc `B (+8.0, +10.5)` ngoài cả 2 dải, tia nhìn `45°` từ camera mở `(+X, +Z)` và khung phát hiện kiểm toán `occ45` cho toà `B` (`p11`) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Lăng Kính Vỏ Đôi Bạch Kim–Ngọc Lam Sáng `64 m` & Lõi Bê Tông Ấm Sát Nhà Xanh Bảo Vệ `K`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Lăng kính vỏ đôi kính bạc–ngọc lam sáng + khung bạch kim & lõi bê tông ấm** | **Tách biệt hoàn toàn khỏi nhà xanh `K` (`#2F56C4`) và `L23` ở `393 px`; nhìn rõ 2 lớp vỏ kính–lõi ấm và 6 trụ đế `3×2` qua sảnh kính lùi; đỉnh vát lăng kính sang trọng** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp kính xanh cobalt đậm `#2852B8` | Trùng phổ màu mái nhà bảo vệ `K` (`#2F56C4`) vi phạm `STYLE-GUIDE §0`, nuốt nhận diện OOPS ở `393 px`, che tối lõi ấm và lặp tông đậm `L23` | 3 | 3 | 4 | 2 | **12/20** | Loại |
| PA3 (`-opt3.png`) · Tháp bê tông lam đứng dày `#9CA3AF` | Che kín lớp kính (mất wow *"vỏ kính vỡ tung trước"*), dáng hộp nặng lặp hình bóng `L21`/`L42`/`L48`, làm rối cụm 6 trụ tầng trệt | 4 | 3 | 4 | 2 | **13/20** | Không chọn |

**Lý do chọn PA1:**
1. **Bảo vệ tuyệt đối khế ước màu `STYLE-GUIDE §0` & tốc độ đọc bài học `L7` (`#05` + `#07`):** Sắc kính bạc–ngọc lam sáng (`#85BBB7 / #9CC7C4`) cùng khung bạch kim (`#DCE4EB`) làm nhà xanh bảo vệ `K` (`#2F56C4`) bật lên như tín hiệu cấm duy nhất trên màn hình `393 px`. Hàng trụ bê tông ấm `#B6ABA0` nổi rõ trước lớp kính sảnh lùi (`gwall shop x+/z+`) giúp người chơi đếm ngay 2 hàng trụ (`3` trụ mặt `z+`, `2` trụ mặt `x+`) và hiểu trụ góc `(x+ z+)` dùng chung quyết định hướng ngã sống/chết.
2. **Truyền tải đúng khoảnh khắc wow 2 lớp mà không cần `layer7`:** Vỏ kính sáng trong suốt để lộ mờ lõi bê tông ấm phía trong, tách biệt rõ nét với `L23 Teal Curtain` (ngọc lam đậm, lõi tối). Khi `2` trụ mặt `z+` gãy đồng bộ, lớp vỏ kính nổ tung thành mảnh kính lấp lánh (`Fx.cs`) ngay trước khi tháp ngã chậm sượt qua `K` `3 m` và đè phẳng `A`.
3. **Đạt `U-211` (`0` cột trần) & tách nhịp Gate 10 toàn lô `L40–L49`:** Cả 4 công trình đều có tường/sảnh tầng trệt thật; sắc kính bạc–bạch kim trong trẻo tạo cao trào thị giác lạnh-sắc cho màn Khó `L45`, nằm gọn giữa thương xá di sản vôi vàng–hiên xanh rừng `L44` và chợ đêm vòng cung đèn lồng ấm `L46`.

## 2. Kích thước dựng hình (mét) khớp 100 % `U45/1-GD-SPEC.md` (§2, §4)

### G · Tháp Kính Vỏ Đôi (Lăng Kính Văn Phòng) — Tâm `(−4.0, −6.0)`, `15.0 (x) × 9.0 (z) m`, cao **64.0 m**, ~62 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Sảnh kính tầng trệt & 6 trụ chịu lực (`3×2`)** | `0.0 → 10.0` | `15.0 × 9.0` (`gx 3, gz 2`, `pw 2.0`, `gh 10.0 m`) | `g7uPilotis P.curt` `stiff-tip reach 1.1 pierTnt 3`, `ns 7`, Unity `shove 7 + shoveAll`; tường kính sảnh lùi `gwall { shop: ['x+', 'z+'] }` (`0` cột trần `U-211`). 6 trụ bê tông ấm `#B6ABA0` (tâm nằm gọn trong `15×9`: `x ∈ {−10.5, −4.0, +2.5}`, `z ∈ {−9.5, −2.5}`; nhịp spec `x = 7.5 m`, `z = 9 m ≥ 5.5 m`). Trụ góc `(x+ z+)` dùng chung cả 2 mặt. |
| **Thân tháp vỏ kính đôi & lõi bê tông** | `10.0 → 56.0` | `15.0 × 9.0` (`7` tầng thân, ~`6.57 m`/tầng) | Vỏ ngoài kính bạc–ngọc lam sáng `#85BBB7 / #9CC7C4` chia mô-đun `6` ô mặt dài × `4` ô mặt ngắn bằng khung nhôm bạch kim dày nổi `#DCE4EB` + chốt neo sàn; lõi bê tông ấm `#B6ABA0` thấy mờ sau kính. Key vật liệu vỏ kính riêng để `Fx` bật mảnh kính vỡ Đợt 1. |
| **Đỉnh vát góc lăng kính** | `56.0 → 64.0` | Vát lăng kính thu hẹp dần đỉnh `15.0×9.0 → 10.5×6.5 m` | Khối đỉnh vát chéo khung bạch kim + kính sáng tạo hình bóng nhận diện riêng biệt (khác hộp phẳng `L23`), không cần chi tiết nặng ở mặt lưng `x− / z−`. |

### A · Dãy Văn Phòng Thấp — Tâm `(−7.0, +5.5)`, `9.0 (x) × 6.0 (z) m`, cao **15.0 m**, ~24 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **3 tầng văn phòng mái bằng** | `0.0 → 15.0` | `9.0 × 6.0` (`x: −11.5…−2.5`, `z: +2.5…+8.5`) | `g7uBrickHouse flat brittle` `fh 5 ns 3`, `weak-tip pierTnt 2`; tường đá vôi sáng `#EAE3D5`, cửa sổ băng ngang kính xám than `#4F5D66` (`0` xanh dương), viền mái phẳng. Vai: **đích đổ đúng (`+Z`)** — nằm trọn trong dải đổ `+Z` của `G` (khe `G–A = 4.0 m`). |

### B · Toà Góc Phố — Tâm `(+8.0, +10.5)`, `5.0 (x) × 5.0 (z) m`, cao **15.0 m** *(xem lưu ý `occ45` §3 & §5)*, ~14 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **3 tầng góc phố & mái hiên trệt** | `0.0 → 15.0` | `5.0 × 5.0` (`x: +5.5…+10.5`, `z: +8.0…+13.0`) | `g7uBrickHouse flat brittle` `fh 5 ns 3`, `weak-tip pierTnt 2`; đá cát ấm `#DFD2BE`, cửa sổ chữ nhật gọn + mái hiên cửa hàng màu xám than `#525C68` (`0` xanh dương/đỏ). Vai: **việc riêng (#06 nhẹ)** ngoài cả dải `+Z` (`+2.0 m`) lẫn dải `+X` — bỏ quên `B` chỉ đạt ≈ `82 %` (thua sát). |

### K · Nhà Xanh Bảo Vệ (`keep`) — Tâm `(+9.5, −7.0)`, `6.0 (x) × 6.0 (z) m`, cao **6.0 m** (`0 %` điểm, `keepMax 0.05`)
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Văn phòng 2 tầng bảo vệ** | `0.0 → 6.0` | `6.0 × 6.0` (`x: +6.5…+12.5`, `z: −10.0…−4.0`) | `keep6 cx 3 cz 3 floors 2`, `keepMax 0.05`; tường xanh nhạt `#D9E8FF`, mái xanh dương hoàng gia `#2F56C4` + khiên vàng sẵn có của game. Nằm trọn trong dải đổ `+X` (khe `G–K = 3.0 m` → cặp bẫy `x+` gây **OOPS ≥ 5/5**) và nằm ngoài dải `+Z` **`3.0 m`** (sượt an toàn). |

## 3. Kiểm toán che khuất `occ45` & Bãi vàng (`U-52`)
- **Bãi vàng (`Pad (0, 0)`, `r = 19 m`, biên an toàn `≤ 17.7 m`):**
  - `G (−4.0, −6.0)` `15×9 m`: góc xa nhất `(−11.5, −10.5)` = **`15.57 m ≤ 17.7 m`** (đạt).
  - `A (−7.0, +5.5)` `9×6 m`: góc xa nhất `(−11.5, +8.5)` = **`14.30 m ≤ 17.7 m`** (đạt).
  - `B (+8.0, +10.5)` `5×5 m`: góc xa nhất `(+10.5, +13.0)` = **`16.71 m ≤ 17.7 m`** (đạt).
  - `K (+9.5, −7.0)` `6×6 m`: góc xa nhất `(+12.5, −10.0)` = **`16.01 m ≤ 17.7 m`** (đạt).
- **Kiểm toán che khuất `occ45.py` ở góc mở `(+X, +Z, pitch = 0.36 rad ≈ 20.6°, D = ∞/60/90/130 m)`:**
  - **Trụ góc `G:p21 (x+ z+)` (`+2.5, −2.5` hoặc `+3.5, −1.5`):** tia `z = x − 5.0` lọt hoàn toàn dưới `B` → **LỘ 100 % (`9/9`, `y = 1.0..9.0 m`)** ở mọi `D`.
  - **Trụ bẫy `G:p20 (x+ z−)` (`+2.5, −9.5` hoặc `+3.5, −10.5`):** tia cắt `K (6 m)` che chân `y ≤ 3.5 m`, nhưng **phần trên `y = 4.5..9.0 m` LỘ `6/9`** ở mọi `D` (khớp đúng dự tính `§4`: bẫy vẫn với tới được ở góc mở).
  - **Trụ xa `G:p01 (x− z+)` (`−10.5, −2.5`):** khuất sau `A (15 m)` (`0/9`) — chấp nhận như `L23` vì cặp bài học là giữa + góc `x+`.
  - **⚠️ PHÁT HIỆN QUAN TRỌNG CHO CLAUDE (`U-236`) tại trụ giữa `G:p11 (−4.0, −2.5 / −1.5)`:** tia `45°` đi theo `z = x + 1.5..2.5` **đâm xuyên chính tâm toà `B (+8.0, +10.5)`** (`10.5 = 8.0 + 2.5`)! Ở khoảng cách ngang `d ≈ 13.4–17.0 m`, tia `pitch 0.36` chỉ nâng cao thêm `+5.1..6.4 m < 15.0 m` nên với `B` cao `15 m`, **`B` che kín `G:p11` `0/9` (`y = 1.0..9.0 m`) ở mọi `D` tại `q0`**!
    - **Khuyến nghị sửa gọn nhất khi dựng web (giữ nguyên toạ độ mặt bằng & `far = 16.71 m ≤ 17.7 m`):** hạ `B` từ `3` tầng (`15 m`) xuống **`2` tầng `10 m` (có thể mở nhẹ mặt bằng `6×6 m` ở `(+8.0, +10.5)` để giữ nguyên `~14 %` khối lượng, `far = 17.41 m ≤ 17.7 m`)** → `occ45` đo lại xác nhận **`G:p11` lập tức LỘ `5/9` (`y = 5.0..9.0 m`, nửa trên trụ `gh 10 m`)**, `G:p21` giữ **`9/9`**, `G:p20` giữ **`6/9`**, đặt cặp trụ đúng ngay từ `q0` mà không bắt người chơi xoay camera! Ngôn ngữ kiến trúc và bảng màu PA1 giữ nguyên 100 % với cả `B` `15 m` lẫn `10 m`.

## 4. Bảng màu & vật liệu (sRGB, chặng bê tông + kính, tương thích `CityBackdrop.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Vỏ kính mặt dựng `G` (`10–64 m`) | Vỏ kính đôi ngoài (`WindowGlass`) | `tx-glass` | `#85BBB7` / `#9CC7C4` | Bạc–ngọc lam sáng (khác hẳn `L23` đậm), key riêng cho Fx kính vỡ |
| Khung nhôm & chốt neo `G` | Hệ thanh đứng/ngang + vát đỉnh | `tx-steel` / `tx-concrete` | `#DCE4EB` | Bạch kim sáng nổi rõ lưới mô-đun ở `393 px` |
| Lõi chịu lực & 6 trụ sảnh `G` | Trụ `gh 10 m` + lõi ẩn sau kính | `tx-concrete` / `tx-pier` | `#B6ABA0` | Bê tông xám ấm, hiện mờ sau kính & lộ rõ khi vỡ |
| Dãy văn phòng thấp `A` (`15 m`) | Tường đá vôi + băng kính ngang | `tx-stone` + `tx-glass` | `#EAE3D5` · kính `#4F5D66` | Sáng sạch, tương phản thấp hơn `G`, `0` xanh dương |
| Toà góc phố `B` (`15 m` / `10 m`) | Tường đá cát + mái hiên trệt | `tx-stone` + `tx-wood` | `#DFD2BE` · hiên `#525C68` | Tách biệt rõ vai "việc riêng" góc phố, `0` xanh dương/đỏ |
| Nhà xanh bảo vệ `K` (`6 m`) | `keep6` có sẵn | Mặc định `keep` | `#D9E8FF` · mái `#2F56C4` | Màu xanh dương duy nhất trên toàn màn (`STYLE-GUIDE §0`) |

## 5. Lưu ý phối hợp cho builder & skin Unity (`U-236` / `U-237`)
1. **Xử lý che khuất `B → G:p11` (`occ45` §3):** Trước khi xuất `L45.json`, Claude kiểm `occ45` trên `G:p11`; khuyến nghị hạ `B` xuống `10 m` (`ns 2`, `6×6×10` nếu cần giữ `~14 %` khối lượng) để `G:p11` lộ `y = 5..9 m` ngay ở góc mở `q0` mà không phá dải đổ `+Z`/`+X` hay biên bãi `17.7 m`.
2. **Đặt key vật liệu riêng cho lớp vỏ kính ngoài của `G`:** Giữ nguyên vật lý `g7uPilotis P.curt` (`0` đổi collider/HP), chỉ gắn key trang trí vỏ kính riêng (ví dụ phân biệt vỏ kính ngoài vs lõi bê tông) để ở bước skin `U-237` (`CityBackdrop.cs` + `Fx.cs`) có thể phủ kính bạc–ngọc lam `#85BBB7 / #9CC7C4` + khung bạch kim `#DCE4EB` và bật hiệu ứng mảnh kính lấp lánh khi tháp nghiêng ở Đợt 1.
3. **Kiểm mảnh lõi nảy ngược sang `K` (§5.7):** Đo `10` lượt lời giải mẫu Đợt 1 (`+Z`) đảm bảo `0` OOPS do mảnh lõi đá ngược `+X` sang `K` (bài học `L26`); nếu cần dời `K` `x +1` (`khe 4 m`, `far = 16.77 m ≤ 17.7 m`), hình khối PA1 giữ nguyên 100 %.

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp kính bạc–bạch kim `64 m` sáng nổi bật hoàn toàn khỏi nhà xanh bảo vệ `K` (`#2F56C4`) và 2 khối đá sáng thấp `A/B`; 6 trụ sảnh đọc ngay thành 2 mặt `3×2` |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Mặt dựng kính vỏ đôi chia mô-đun khung bạch kim + chốt neo sàn + lõi bê tông ấm thấy mờ sau kính + đỉnh vát lăng kính + sảnh kính lùi `10 m` + cửa sổ băng ngang `A` + mái hiên góc `B` |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp `64 m` cao gấp `4.27×` `A/B` (`15 m`) và `10.67×` nhà xanh `K` (`6 m`), đạt chuẩn `≥ 60 m` Khu 5, tạo cảm giác hồi hộp khi tháp sượt qua `K` `3 m` |
| Không phải đồ chơi / hộp xếp | **5/5** | Ngôn ngữ trụ sở văn phòng vỏ kính kép đương đại sắc nét, tách hẳn `L23` và `L44`/`L46`, tuân tuyệt đối `U-211` (`0` cột trần) & `STYLE-GUIDE §0`, `0` tên thật/logo |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm sau khi Claude dựng, kiểm & chốt `L45.json` trên Unity |
