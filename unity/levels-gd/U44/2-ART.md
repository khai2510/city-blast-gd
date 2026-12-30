# U44 · Arcade Front (Slot 44 · L44 · THƯỜNG · KHU 5) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U44/1-GD-SPEC.md` (bậc **Thường (N)**, Khu 5 chặng **bê tông + đá**, ngay sau Thường `L43 Fuel Yard` và trước Khó `L45 Glass Keep`; bài học **L3 phá trước, mở sau** · kết cấu U-99 **#03 lớp chắn trước** — dãy thương xá 2 tầng kín che hoàn toàn chân tháp bách hoá `62 m` ở góc mở; `28 TNT`, lời giải mẫu ≈ `7 TNT` `2` đợt, `0` nhà xanh `keep`, `0` thùng nổ, không thẻ mới).
Bãi vàng §4: tâm `(0, 0)`, bán kính `r = 19 m` (`T` `8×8 m` tại `(−7.0, −6.5)` → góc xa nhất `(−11.0, −10.5)` cách tâm **`15.21 m ≤ 17.7 m`**; `A` `25×7 m` tại `(+0.5, +3.5)` → góc xa nhất `(+13.0, +7.0)` cách tâm **`14.76 m ≤ 17.7 m`** và `(−12.0, +7.0)` cách tâm **`13.89 m ≤ 17.7 m`**; khe `T–A = 2.5 m` (`z: −2.5…0.0`); phố trống hạ cánh `+Z` `x: −12…+15 m`, `z: +7…+18 m` chỉ chứa đá lát và vài cột đèn thấp `kd ≤ 1 m` — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211` (`0` cột trần)**: cả `T` (tầng trệt sảnh vòm cao `10 m` có tường kính cửa hàng `gwall { shop: ['x+', 'z+'] }`) lẫn `A` (dãy cửa hàng 2 tầng mặt tiền kín, **không** `P.open` để không hở tia nhìn tới chân tháp) đều có tường tầng trệt thật vì `L42 Back Court` đã dùng suất cột trần duy nhất (`1/10`) của lô `L40–L49`.
Tuân thủ **khế ước màu `STYLE-GUIDE §0`** (**0** sơn/kính xanh dương bảo vệ `keep`, **0** gạch đỏ/thùng nổ, **0** tên thật/logo) và **Gate 10 chống lặp hình** (chuyển nhịp hoàn toàn từ công nghiệp bê tông lạnh–vàng `L43 Fuel Yard` sang thương xá di sản vôi vàng–mái hiên xanh rừng & tháp Art Deco kem–đồng `L44 Arcade Front`, trước tháp kính bạch kim–ngọc lam `L45 Glass Keep`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`, mỗi ảnh `≤ 703 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `arcade-front-concept.png` | Phối cảnh diorama 3/4 nắng sáng (`768×768`, `703 KB`): dãy thương xá 2 tầng `A` (`25×7×18 m`, `6` khoang vòm đá vôi vàng rơm `#DFC697`, `6` mái hiên dốc xanh lá rừng `#2F6E56`, mái ngói đá phiến `#5A636E`) chạy ngang tiền cảnh, che kín hoàn toàn chân tháp bách hoá Art Deco `T` (`8×8×62 m`, đá kem `#F0E8D8`, trụ ốp gờ đồng dọc `#B3874C`, kính xanh teal trầm `#2B4D60`, giật bậc 2 cấp + chóp đèn lồng đồng–kính) vươn cao phía sau; phía trước là phố lát đá trống rộng (`+Z`) chỉ có vài cọc đèn thấp `≤ 1 m`; `0` xanh dương, `0` gạch đỏ, `0` chữ/logo |
| `arcade-front-elevation.png` | **Mặt đứng phương án chọn (PA1)** (`1800×1120`, `1 m = 10.5 px`, `446 KB`): mặt cắt đứng dọc trục `−Z → +Z` thể hiện đầy đủ `T` (`62 m`, sảnh vòm `gh 10 m`), khe `2.5 m`, `A` (`15 m` thân + `3 m` mái dốc = `18 m`, mái hiên xanh rừng mặt `+Z`), phố trống hạ cánh `z +7…+18 m`, tia nhìn camera mở `(+X, +Z · 20.6°)` chứng minh `0/4` trụ `T` lộ, khung mặt đứng tiền cảnh `6` khoang và sơ đồ nhịp phá `2` đợt (`Đ1` dọn `A` `3 TNT` → `Đ2` đẩy `T` `2+2 TNT` ≥ `90 %`) |
| `arcade-front-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**, `20/20`, `446 KB`): thương xá vòm cổ điển đá vôi vàng `#DFC697` + mái hiên xanh rừng `#2F6E56` + ngói `#5A636E` che chân tháp Art Deco đá kem `#F0E8D8` + gờ đồng `#B3874C` |
| `arcade-front-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2, `14/20`, `274 KB`): trung tâm thương mại hộp phẳng `15 m` & tháp khối bê tông trơn `62 m` đồng tông xám `#CBD5E1/#94A3B8` — dính thành 1 khối ở góc 45° tại `393 px`, khó đọc ranh giới 2 lớp `#03`, dáng hộp đồ chơi (`RULES §4`) và lặp tông lạnh `L43`/`L45` |
| `arcade-front-elevation-opt3.png` | Mặt đứng PA3 (không chọn P2, `13/20`, `287 KB`): phố gạch đỏ `#C2563C` mái hiên đỏ–trắng cũ & tháp đồng hồ gạch `#B85038` đỉnh chóp nhọn — trùng lặp mạnh hình bóng/màu với `L3`/`L10`/`L11`/`L41`, lệch chặng bê tông + đá Khu 5 và bỏ phí mái hiên xanh rừng `P.awn` |
| `arcade-front-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` theo **toạ độ §4** (`383 KB`): `T (−7.0, −6.5)` `8×8 m` (`4` trụ góc `2.0×2.0 m`, sảnh kính `x+/z+`), khe `2.5 m`, `A (+0.5, +3.5)` `25×7 m` (`nx = 6` khoang kín, dải mái hiên xanh rừng `z+`, kéo dài tới `x = +13` vượt mép `x+` của `T` `16 m`), phố trống `+Z`, tia nhìn `45°` cắt `A` tại `x ≈ +5.5` (`h` che `10.5 m > gh 10 m`), hướng đổ `Đ1`/`Đ2` cùng đường tắt xoay camera vai giỏi |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Thương Xá Vòm Cổ Điển 2 Tầng Đá Vôi Vàng–Mái Hiên Xanh Rừng `18 m` Che Chân Tháp Bách Hoá Art Deco Đá Kem–Gờ Đồng `62 m`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Thương xá vòm cổ điển + mái hiên xanh rừng & tháp Art Deco kem–đồng** | **Tách tiền/hậu cảnh sắc nét ở `393 px` bằng dải mái hiên `#2F6E56` + mái ngói `#5A636E`; 6 khoang vòm gợi ý đặt 3 TNT Đ1; tháp Art Deco giật bậc + chóp đèn lồng giàu bản sắc** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Trung tâm thương mại hộp phẳng & tháp hộp bê tông trơn | Cả hai khối cùng xám phẳng `#CBD5E1/#94A3B8` dễ dính làm 1 khối ở góc 45°, thiếu giật bậc/mái dốc, lặp tông lạnh giữa `L43` & `L45` | 3 | 4 | 4 | 3 | **14/20** | So sánh |
| PA3 (`-opt3.png`) · Phố gạch đỏ mái hiên đỏ & tháp đồng hồ đỉnh nhọn | Trùng lặp hình bóng & bảng màu `L3`/`L10`/`L11`/`L41`, lệch chặng bê tông + đá Khu 5, bỏ phí mái hiên xanh rừng `P.awn` | 4 | 2 | 4 | 3 | **13/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc ngay cơ chế `#03` (lớp chắn trước) & nhịp `2` đợt trong 1 giây ở `393 px`:** Hàng mái hiên xanh lá rừng `#2F6E56` + mái ngói đá phiến `#5A636E` tạo đường cắt ngang dứt khoát giữa dãy thương xá vàng rơm thấp dài (`18 m`) ở tiền cảnh và tháp bách hoá Art Deco kem sáng (`62 m`) vươn cao phía sau. Người chơi lập tức hiểu chân tháp nằm sau dãy cửa hàng, phải dọn `A` trước (`Đợt 1`) rồi mới hạ `T` (`Đợt 2`).
2. **Đạt tuyệt đối `U-211` (`0` cột trần) & thông số vật lý `U-236`:** `T` dùng sảnh vòm cao `10 m` (`gwall { shop: ['x+', 'z+'] }`, trụ góc `pw 2.0`, `gh 10`, `pw/gh = 0.20` đảm bảo `m6phys 44:S` đạt `OK(tipped) 6/6`); `A` dùng `g7uMarket` `2` tầng tường kín (`ns 2`, `fh 7.5`, `nx 6`, **không** `open`) để tia nhìn góc mở không lọt tới chân `T`, và `6` khoang mặt tiền đều nhau gợi ý trực giác `3` vị trí đặt TNT (hai đầu + giữa).
3. **Tách biệt Gate 10 toàn lô `L40–L49`:** Sắc vôi vàng + xanh rừng + kem đồng tạo khoảng nghỉ ấm-tươi độc nhất trên toàn lô (không màn nào khác dùng mái hiên xanh lá rừng), tách biệt hoàn toàn giữa `L43 Fuel Yard` (bê tông lạnh–thép–vàng) và `L45 Glass Keep` (kính bạch kim–ngọc lam).

## 2. Kích thước dựng hình (mét) khớp 100 % `U44/1-GD-SPEC.md` (§2, §4)

### T · Tháp bách hoá Art Deco — Tâm `(−7.0, −6.5)`, `8.0 (x) × 8.0 (z) m`, cao **62.0 m**, ~60–65 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Sảnh vòm tầng trệt (bị che ở q0)** | `0.0 → 10.0` | `8.0 × 8.0` (`2×2` trụ góc `pw 2.0`, `gh 10.0 m`) | `g7uPilotis` `stiff-tip pierTnt 2`, `ns 7`, Unity `reach 1.25`, `shove 7 + shoveAll`; `gwall { shop: ['x+', 'z+'] }` cửa kính vòm cao (`0` cột trần `U-211`). Tâm 4 trụ góc: `(−10.0, −9.5)`, `(−10.0, −3.5)`, `(−4.0, −9.5)`, `(−4.0, −3.5)`. |
| **Thân tháp Art Deco** | `10.0 → 44.0` | `8.0 × 8.0` | Đá kem sáng `#F0E8D8`, hệ trụ ốp gờ đồng cổ `#B3874C` chạy đứng liên tục suốt thân, cửa sổ kính xanh teal trầm `#2B4D60` (`0` xanh dương `keep`), đai ngang đồng ở `y = 10 m` & `44 m`. |
| **Giật bậc 2 cấp & chóp đèn lồng** | `44.0 → 62.0` | Bậc 1 `6.4×6.4` (`44–52 m`), Bậc 2 `4.6×4.6` (`52–57 m`), Chóp `2.4×2.4` (`57–62 m`) | Giật bậc Art Deco cân xứng viền đồng `#B3874C`, đỉnh đội chóp đèn lồng đồng–kính văng dài tới cuối phố `+Z` khi tháp ngã ở Đợt 2. |

### A · Dãy thương xá vòm 2 tầng — Tâm `(+0.5, +3.5)`, `25.0 (x) × 7.0 (z) m`, cao **18.0 m** (`15 m` thân + `3 m` mái), ~35–40 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Tầng 1 mặt tiền cửa hàng & mái hiên** | `0.0 → 7.5` | `25.0 × 7.0` (`x: −12…+13`, `z: 0…+7`, `nx = 6` khoang ≈ `4.17 m`) | `g7uMarket` `ns 2`, `fh 7.5`, `nx 6`, **không** `open`, `weak-tip pierTnt 1`; tường đá vôi vàng rơm `#DFC697`, `7` trụ mặt tiền `z+` (`x = −12.0, −7.83, −3.67, +0.50, +4.67, +8.83, +13.0`), `6` mái hiên dốc xanh lá rừng `#2F6E56` (cần tham số `P.awn` trong builder web). |
| **Tầng 2 hàng vòm cuốn** | `7.5 → 15.0` | `25.0 × 7.0` | Tường kín đá vôi vàng rơm `#DFC697`, vòm cuốn trang trí đôi trên mỗi khoang tường, gờ chỉ phân tầng `#BFA373`. Cao độ `15.0 m` chắn hoàn toàn tia nhìn `45°` xuống sảnh `10 m` của `T`. Mặt sau `z−` đơn giản (không cần chi tiết nặng). |
| **Mái dốc ngói đá phiến** | `15.0 → 18.0` | `25.0 × 7.0`, sống mái dọc `X` (`rh 3.0 m`) | Mái `gable` ngói đá phiến `#5A636E`, đổ dồn ra phố `+Z` ở Đợt 1 (`ROOF_MK` nặng về `+Z` riêng cho `A` nếu cần chống văng ngược `−Z`). |

### Khe cách ly & Phố hạ cánh `+Z` (`0 %` khối lượng)
- **Khe `T–A` (`z: −2.5 → 0.0`, rộng `2.5 m`):** Lớn hơn tầm nổ bê tông (`1.8 m`) để Đợt 1 dọn `A` giữ `0` bond `T` vỡ và không vùi trụ `z+` của `T`.
- **Phố trống `+Z` (`x: −12…+15 m`, `z: +7…+18 m`, cao `≤ 1.0 m`):** Nền lát đá sáng sạch sẽ + vài cột đèn/cọc phố thấp `≤ 1 m` (`kd` trang trí, `0` collider/vật lý) tạo vùng hạ cánh thoáng đãng cho cả `A` (Đợt 1) lẫn `T` `62 m` (Đợt 2).

## 3. Kiểm toán che khuất `occ45` & Bãi vàng (`U-52`)
- **Bãi vàng (`Pad (0, 0)`, `r = 19 m`, biên an toàn `≤ 17.7 m`):**
  - `T (−7.0, −6.5)` `8×8 m` (`x: −11…−3, z: −10.5…−2.5`): góc xa nhất `(−11.0, −10.5)` cách tâm bãi **`15.21 m ≤ 17.7 m`** (đạt).
  - `A (+0.5, +3.5)` `25×7 m` (`x: −12…+13, z: 0…+7`): góc xa nhất `(+13.0, +7.0)` cách tâm bãi **`14.76 m ≤ 17.7 m`**; góc `(−12.0, +7.0)` cách tâm **`13.89 m ≤ 17.7 m`** (đạt).
- **Kiểm toán che khuất `occ45.py` ở góc mở `(+X, +Z, pitch = 0.36 rad ≈ 20.6°, D = ∞/60/90/130 m)`:**
  - **Trụ `T` ở mở màn `q0`:** **`0/4` trụ `T` lộ** (kiểm cả chuẩn `y = 0.6/1.0/1.6 m` lẫn toàn bộ chiều cao sảnh `y = 1.0, 3.0, 5.0, 8.0, 9.5 m` — mọi mẫu đều bị `A:body` `15 m` che kín 100 %!). Nhờ `A` kéo dài tới `x = +13` (vượt mép `x+` của `T` `16 m`), tia nhìn `45°` từ trụ xa nhất phía phải `(−4.0, −9.5)` cắt mặt sau `A` (`z = 0`) tại `x ≈ +5.5`, tường `15 m` che tới `h ≈ 10.5 m > gh 10 m`. *(Khi chạy `occ45` nhớ ghi `u42.legs: ['A']` theo `U44/1-GD-SPEC §5.1`.)*
  - **Trụ mặt tiền `A` ở mở màn `q0`:** **`7/7` trụ mặt tiền `z+` của `A` lộ 100 %** ở mọi khoảng cách `D` (đặt ngay `3` TNT ở hai đầu + giữa mà không cần xoay camera).
  - **Sau Đợt 1 (`A` đổ ngả `+Z` thành đống `h ≤ 1.5 m`):** **`2/2` trụ `z+` của `T`** `(−10.0, −3.5)` & `(−4.0, −3.5)` **LỘ 100 %** từ `y = 2.0 → 8.0 m` ở mọi `D` (`∞/60/90/130 m`), sẵn sàng đặt `2 + 2 TNT` cho Đợt 2.
  - **Đường tắt xoay camera (`−X / −Z`):** mặt lưng của `T` lộ khi xoay camera — vai Giỏi có thể đánh `T` ngả ra sau cùng lúc với `A` trong `1` đợt (cho phép như `L42`).

## 4. Bảng màu & vật liệu (sRGB, chặng bê tông + đá, tương thích `CityBackdrop.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Tường dãy thương xá `A` (2 tầng) | Mặt tiền thương xá vòm | `tx-stone` | `#DFC697` · gờ `#BFA373` | Vôi vàng rơm ấm, nổi bật ở tiền cảnh |
| Mái hiên tầng 1 `A` (mặt `+Z`) | Mái hiên cửa hàng (`P.awn`) | `tx-wood` / `tx-stone` | `#2F6E56` · viền `#1E4D3B` | Xanh lá rừng độc nhất lô L40–49 (cần `P.awn` web) |
| Mái dốc ngói `A` (`rh 3 m`) | Mái `gable` đá phiến | `tx-stone` / `tx-concrete` | `#5A636E` | Cắt ranh giới ngang sắc giữa `A` & `T` |
| Thân tháp `T` (`62 m`, giật bậc) | Đá bách hoá Art Deco | `tx-concrete` / `tx-stone` | `#F0E8D8` · đế `#E6DAC4` | Sáng kem thanh lịch, tách khỏi vàng rơm `A` |
| Trụ ốp dọc, đai tầng & chóp đèn lồng `T` | Chi tiết đồng cổ | `tx-steel` / `tx-pier` | `#B3874C` | Tạo trục đứng Art Deco rõ ở `393 px` |
| Cửa sổ kính `T` & `A` | Mặt kính cửa hàng & tháp | `tx-glass` (`WindowGlass`) | `#2B4D60` | Xanh teal trầm — **0** xanh dương bảo vệ `keep` |

## 5. Lưu ý phối hợp cho builder & skin Unity (`U-236` / `U-237`)
1. **Tham số màu mái hiên `P.awn` trên `g7uMarket` (`U44/1-GD-SPEC §2`):** Builder web cần thêm tham số tuỳ chọn `P.awn` (chỉ trang trí; mặc định giữ sọc đỏ/trắng `K10.awnR/awnW` để **không** đổi hình `L6–L10`), truyền `#2F6E56` (xanh lá rừng) cho `L44`.
2. **Tinh chỉnh kết cấu khi đo web/Unity (§5.1–§5.2):** Nếu thử nghiệm lộ `≥ 1` trụ `T` ở `q0` → nâng `fh 7.5 → 8` hoặc giảm khe `2.5 → 2.0 m` (không hạ `gh 10 m`); nếu `A` vỡ văng ngược `−Z` vào chân `T` → bật `ROOF_MK` nặng về `+Z` riêng cho `A` hoặc thử `nx 6 → 5`. Ngôn ngữ kiến trúc & bảng màu PA1 giữ nguyên 100 % với mọi tinh chỉnh này.
3. **Skin `U-237` trong `CityBackdrop.cs` + `Fx.cs` (sau khi Claude chốt `L44.json` PASS):** Phủ đúng bảng màu vôi vàng `#DFC697` + mái hiên xanh rừng `#2F6E56` + ngói `#5A636E` cho `A`, đá kem `#F0E8D8` + gờ đồng đứng `#B3874C` + kính `#2B4D60` cho `T`, cộng dải lát phố/cột đèn thấp `≤ 1 m` (`0` collider, `0` đổi vật lý/JSON).

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Phân tầng tiền cảnh (`A` vôi vàng + mái hiên xanh rừng + ngói xám) và hậu cảnh (`T` Art Deco kem–đồng `62 m`) đọc ra ngay cơ chế `#03` trong 1 giây, không cần chữ |
| Chi tiết đặc trưng (≥ 3) | **5/5** | 6 khoang vòm cuốn + 6 mái hiên xanh rừng + mái dốc ngói đá phiến trên `A`; trụ gờ đồng dọc suốt thân + giật bậc 2 cấp + chóp đèn lồng đồng–kính + sảnh vòm cao `10 m` trên `T` |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp `62 m` cao gấp `3.44×` dãy thương xá `18 m` (đạt chuẩn `≥ 60 m` Khu 5), tạo khoảnh khắc Đợt 2 đổ trùm dài ra cuối phố `+Z` đầy uy lực |
| Không phải đồ chơi / hộp xếp | **5/5** | Ngôn ngữ thương xá châu Âu cổ điển đối diện bách hoá Art Deco mạch lạc, tuân tuyệt đối `U-211` (`0` cột trần), `0` tên thật/logo, `0` màu xanh dương `keep` |
| Ảnh game khớp bản vẽ | **5/5** | **25/25 P4 (30/12 23:0x):** `CityBackdrop.cs` (`isArcadeFront`) + `Fx.cs` (`MatClass.Stone`), `0` đổi vật lý/collider/JSON; thương xá `A` vôi vàng `#DFC697` + `6` mái hiên xanh lá rừng `#2F6E56` + ngói đá phiến `#5A636E` + 2 đầu hồi cổ điển + phố lát đá & cọc đèn thấp che kín sảnh `T` ở `q0`; tháp Art Deco `T` đá kem `#F0E8D8` + gờ đồng dọc `#B3874C` + kính teal `#2B4D60` + chóp đèn lồng 2 bậc; khung `1080p` `q0..q3` & `1320p` `5/5` PASS (`q0 x=0.273..0.669 y=0.179..0.879`), `u237=31 extraCol=0`, `SP=63/DC=105` (đỉnh `83/152`), lời giải 2 đợt `WIN 100.00 %`, `0` hộp gạch đỏ khi vỡ; ảnh `unity/mac-shots/u237-L44/` |
