# U44 · Arcade Front (Slot 44 · L44 · THƯỜNG · KHU 5) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U44/1-GD-SPEC.md` (bậc **Thường (N)**, Khu 5 chặng **bê tông + đá**, ngay sau Thường `L43 Fuel Yard` và trước Khó `L45 Glass Keep`; bài học **L3 phá trước, mở sau** · catalog U-99 **#03 lớp chắn trước** — dãy thương xá 2 tầng đứng chắn hoàn toàn chân tháp ở góc mở; `28 TNT`, lời giải mẫu ≈ `7 TNT` trong `2` đợt: Đợt 1 ≈ `3 TNT` dọn dãy trước, Đợt 2 = `4 TNT` hạ tháp `62 m`; `0` nhà xanh `keep`, `0` thùng đỏ, `0` thẻ mới).
Bãi vàng §4: tâm `(0, 0)`, bán kính `r = 19 m` (`T` `8×8 m` tại `(−7.0, −6.5)` → góc xa nhất `(−11.0, −10.5)` cách tâm **`15.21 m ≤ 17.7 m`**; `A` `25×7 m` tại `(+0.5, +3.5)` → góc xa nhất `(+13.0, +7.0)` cách tâm **`14.76 m ≤ 17.7 m`**; khe `T–A = 2.5 m` (`z: −2.5 → 0.0`); phố trống hạ cánh `+Z` `x: −12…+15 m`, `z: +7…+18 m` chỉ chứa nền lát và vài cột đèn thấp `kd ≤ 1 m` — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211` (`0` cột trần)**: cả `T` lẫn `A` đều dùng tầng trệt **có tường** (`T` sảnh vòm kính cao `gwall { shop: ['x+', 'z+'] }`; `A` mặt tiền 2 tầng cửa hàng tường kín `g7uMarket`, **KHÔNG `open`**) vì `L42 Back Court` đã dùng suất cột trần duy nhất (`1/10`) của lô `L40–L49`.
Tuân thủ **khế ước màu `STYLE-GUIDE §0`** (`0` sơn/kính xanh dương sáng của nhà `keep`, `0` tên thật/chữ/logo, tách biệt sọc đỏ-trắng cũ để không rối mắt gần TNT) và **Gate 10 chống lặp hình** (chuyển sắc ấm áp hoàn toàn từ công nghiệp lạnh–vàng `L43 Fuel Yard` sang thương xá di sản vôi vàng–xanh rừng & tháp Art Deco kem–đồng `L44 Arcade Front`, trước khi sang tháp kính bạch kim lạnh `L45 Glass Keep`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`, mỗi ảnh `< 1 MB`)
| File | Nội dung |
|---|---|
| `arcade-front-concept.png` | Phối cảnh diorama 3/4 nắng sáng (`≤ 1 MB`): dãy thương xá 2 tầng vòm cổ điển đá vôi vàng rơm `#DFC697`, tường kín `6` gian không nhìn xuyên, mái hiên xanh rừng `#2F6E56` mặt `+Z`, mái ngói đá phiến `#5A636E` đứng chắn trọn tầng trệt của tháp bách hoá Art Deco `62 m` đá kem `#F0E8D8` + trụ ốp gờ đồng `#B3874C` + cửa kính xanh trầm `#2B4D60` + giật bậc 2 lần + chóp đèn lồng; phố lát trống phía trước có cột đèn thấp `≤ 1 m`, `0` chữ/logo, `0` nhà xanh, `0` thùng đỏ |
| `arcade-front-elevation.png` | **Mặt đứng phương án chọn (PA1)** (`1800×1120`, `1 m = 10.5 px`): mặt cắt đứng dọc trục `−Z → +Z` thể hiện đầy đủ `T` (`62 m`, `gh 10 m`, `pw 2.0 m`), khe `2.5 m`, `A` (`15 m` tường 2 tầng + `3 m` mái dốc = `18 m`), tia camera mở `20.6°` bị tường `A` chặn kín `0/4` trụ `T`, phố trống `z +7…+18 m`, khung minh hoạ mặt tiền `+Z` `6` gian kín với mái hiên xanh rừng và sơ đồ nhịp 2 đợt (`Đ1 dọn A` → `Đ2 hạ T ≥ 90 %`) |
| `arcade-front-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**, `20/20`): thương xá vòm cổ điển vôi vàng `#DFC697` + mái hiên xanh rừng `#2F6E56` + ngói đá phiến `#5A636E` & tháp bách hoá Art Deco `62 m` kem `#F0E8D8` + gờ đồng `#B3874C` |
| `arcade-front-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2, `14/20`): trung tâm thương mại hộp bê tông phẳng `16 m` `#C2CAD3` & tháp hộp trơn `62 m` `#CFD5DC` — hai khối hộp đồng màu xám dính liền thành 1 khối ở góc `45°` (`393 px`), thiếu mái hiên dẫn hướng `+Z` và trùng bảng màu xám lạnh giữa `L43` và `L45` |
| `arcade-front-elevation-opt3.png` | Mặt đứng PA3 (không chọn P2, `13/20`): phố gạch đỏ `16 m` mái hiên sọc đỏ-trắng `#D1684A` & tháp đồng hồ gạch đỏ `56 m` `#C45A3F` — trùng lặp nặng ngôn ngữ Khu 1–2 (`L6/L10/L11`), lệch chặng Khu 5 bê tông + đá, tháp hụt chuẩn `60 m` (`56 m`) và tường thấp `13.5 m` làm yếu độ che chân `T` |
| `arcade-front-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` theo **toạ độ §4**: `T (−7.0, −6.5)` `8×8 m` (`4` trụ góc `2×2 m`), khe `2.5 m`, `A (+0.5, +3.5)` `25×7 m` (`6` gian, `7` trụ mặt tiền `z+`, `3` điểm TNT Đợt 1), phố trống `z +7…+18 m`, Pad `(0, 0) r = 19 m`, tia camera `45° (+X, +Z)` chứng minh cánh `A` kéo tới `x = +13 m` chặn kín `0/4` trụ `T` và hướng đổ 2 đợt `+Z` kèm đường tắt xoay cam vai giỏi (`−X/−Z`) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Thương Xá Vòm Cổ Điển Vôi Vàng–Xanh Rừng `18 m` Che Kín Chân Tháp Bách Hoá Art Deco Kem–Đồng `62 m`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Thương xá vôi vàng + mái hiên xanh rừng & Tháp Art Deco kem–đồng 62 m** | **Tách 2 lớp tiền–hậu cảnh trong 1 giây ở `393 px`; tương phản hình dáng (vòm thấp dài vs tháp giật bậc + chóp đèn lồng) & bảng màu ấm–rừng tách biệt `L43` và `L45`** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Thương mại hộp phẳng & tháp hộp trơn xám-bạc | Hộp mái bằng đồng sắc xám dính liền thành 1 khối ở góc `45°`, thiếu cá tính `RULES §4` và trùng tông lạnh `L43`/`L45` | 3 | 3 | 3 | 2 | **14/20** | So sánh |
| PA3 (`-opt3.png`) · Phố gạch đỏ sọc đỏ-trắng & tháp đồng hồ 56 m | Lặp nặng `L6/L10/L11`, sai chặng Khu 5 bê tông + đá, hụt chiều cao chuẩn `≥ 60 m` (`56 m`) và tường thấp làm yếu che chân `T` | 3 | 2 | 2 | 3 | **13/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc bài học `L3` (*"phá trước, mở sau"*) trong 1 giây ở `393 px`:** Hàng mái hiên xanh rừng `#2F6E56` chạy ngang mặt tiền đá vôi vàng `#DFC697` cùng mái ngói đá phiến `#5A636E` khoá chặt dãy `A` thành một bức màn thấp, dài, đặc ở tiền cảnh. Phía sau nó, thân tháp Art Deco kem sáng `#F0E8D8` có gờ đồng `#B3874C` vươn cao gấp `3.4×` nhưng mất hút phần chân sau mái ngói — người chơi đánh thử thân trên bị vỡ vụn nhẹ (`3–8 %`) là hiểu ngay phải dọn dãy thương xá trước.
2. **Đạt tuyệt đối `occ45` (`0/4` trụ `T` lộ ở `q0`), `U-211` (`0` cột trần) & thông số vật lý `U-236`:** Tường `A` cao `15 m` (`2 × 7.5 m`) cộng mái `3 m`, kéo dài tới `x = +13 m` chặn kín `100 %` tia nhìn góc mở `45°` tới cả `4/4` trụ `T` (kể cả trụ `x+ z−` ở `y = 9 m`). Cả 2 toà đều có tầng trệt có tường kín/sảnh kính thật; tỷ lệ trụ `T` `pw/gh = 2.0/10.0 = 0.20` bám đúng bài học `L40/L41` cho `m6phys 44:S` đạt `6/6 OK(tipped)`.
3. **Nhịp chuyển sắc Gate 10 hoàn hảo giữa `L43` và `L45`:** Tạo khoảng thở di sản ấm áp–xanh lá rừng ngay giữa hai màn tông lạnh (`L43` bê tông lạnh–thép và `L45` kính bạc–ngọc lam).

## 2. Kích thước dựng hình (mét) khớp 100 % `U44/1-GD-SPEC.md` (§2, §4)

### T · Tháp bách hoá Art Deco — Tâm `(−7.0, −6.5)`, `8.0 (x) × 8.0 (z) m`, cao **62.0 m**, ~60–65 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Tầng trệt sảnh vòm cao** | `0.0 → 10.0` | `8.0 × 8.0` (`2×2` trụ góc `pw 2.0`, `gh 10.0 m`) | `g7uPilotis`, `stiff-tip pierTnt 2`, `gwall { shop: ['x+', 'z+'] }` sảnh vòm cửa kính trầm (`0` cột trần `U-211`), Unity `reach 1.25, shove 7 + shoveAll`. 4 trụ góc tại `(−10, −9.5)`, `(−4, −9.5)`, `(−10, −3.5)`, `(−4, −3.5)`. |
| **Thân tháp chính Art Deco** | `10.0 → 42.0` | `8.0 × 8.0` (`ns 7`) | Đá kem `#F0E8D8`, trụ ốp gờ đồng cổ `#B3874C` chạy đứng liên tục, ô cửa kính xanh trầm `#2B4D60`. |
| **Giật bậc 1 & 2** | `42.0 → 57.0` | `6.4 × 6.4` (`42→52 m`) · `4.6 × 4.6` (`52→57 m`) | Giật bậc 2 lần đặc trưng Art Deco, viền phào đồng `#B3874C` tại mỗi cấp giật. |
| **Chóp đèn lồng đỉnh** | `57.0 → 62.0` | `2.6 × 2.6` (`kd` trang trí gắn đỉnh) | Lồng kính hổ phách ấm `#E6C27A` bọc sườn đồng `#B3874C`, tạo khoảnh khắc wow văng tới cuối phố khi tháp ngã `+Z`. |

### A · Dãy thương xá 2 tầng — Tâm `(+0.5, +3.5)`, `25.0 (x) × 7.0 (z) m`, cao **18.0 m**, ~35–40 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Tầng 1 & 2 mặt tiền cửa hàng** | `0.0 → 15.0` | `25.0 × 7.0` (`ns 2`, `fh 7.5 m`, `nx 6` gian ≈ `4.17 m`) | `g7uMarket`, **KHÔNG `open`** (tường kín có vòm cuốn trang trí trên từng ô, tuyệt đối không tạo lỗ hở nhìn xuyên chân `T`), `weak-tip pierTnt 1`. Đá vôi vàng rơm `#DFC697`, kính cửa hàng tối kín `#233540`. |
| **Hàng mái hiên mặt `+Z`** | `4.5 → 6.5` | Dài `25.0 m`, đua `+1.5 m` về `+Z` (`kd`) | Xanh lá rừng `#2F6E56` (nhấn sọc `#235441`/viền kem). Builder thêm tham số `P.awn` vào `g7uMarket` (mặc định sọc đỏ/trắng giữ nguyên cho `L6–L10`). |
| **Mái dốc ngói đá phiến** | `15.0 → 18.0` | `25.0 × 7.0`, `gable rh 3.0 m` dọc trục `X` | Ngói đá phiến `#5A636E`, bổ sung `3 m` che đỉnh tầng trệt `T` và tạo cảnh mái ngói đổ dồn ra phố ở Đợt 1. |

### Phố trống `+Z` — `x: −12.0…+15.0 m`, `z: +7.0…+18.0 m`, cao **≤ 1.0 m** (`0 %` khối lượng)
- Nền lát đá sáng `#DDD7CC`, bó vỉa `#B8B1A4`, vài cột đèn trang trí thấp (`kd ≤ 1 m`, không collider/không khối vật lý) để giữ vùng hạ cánh sạch cho cả `A` (Đợt 1) lẫn `T` (Đợt 2).

## 3. Kiểm toán che khuất `occ45` & Bãi vàng (`U-52`)
- **Bãi vàng (`Pad (0, 0)`, `r = 19 m`, biên an toàn `≤ 17.7 m`):**
  - `T (−7.0, −6.5)` `8×8 m` (`x: −11…−3, z: −10.5…−2.5`): góc xa nhất `(−11.0, −10.5)` cách tâm bãi **`15.21 m ≤ 17.7 m`** (đạt).
  - `A (+0.5, +3.5)` `25×7 m` (`x: −12…+13, z: 0…+7`): góc xa nhất `(+13.0, +7.0)` cách tâm bãi **`14.76 m ≤ 17.7 m`** (đạt).
  - Khe `T–A = 2.5 m` (`z: −2.5 → 0.0`, lớn hơn tầm nổ bê tông `1.8 m` để Đợt 1 không làm gãy bond `T`).
- **Kiểm toán che khuất `occ45.py` (pitch `0.36 rad`, `D = ∞, 60, 90, 130 m`):**
  - **Trước Đợt 1 (`q0 +X, +Z`):** `T` lộ **`0/4` trụ** (`0.0 %` tại mọi `D`, kể cả kiểm mở rộng ở `y = 1.0, 5.0, 9.0 m` — tất cả bị `A:body` `15 m` chặn hoàn toàn đúng thiết kế L3); `A` lộ **`7/7` trụ mặt tiền `z+`** (`100 %` đặt bom ngay không cần xoay).
  - **Sau Đợt 1 (`A` đổ `+Z` xuống đống mảnh `≤ 1.5 m`):** `2/2` trụ `z+` của `T` (`(−10, −3.5)` & `(−4, −3.5)`) lộ **`100 %`** tại `y = 2.5, 5.0, 8.0 m` ở mọi `D`.
  - **Khi xoay camera (`−X, +Z`):** `2/4` trụ `x−` của `T` lộ ra, khớp §5.6 cho phép vai giỏi đánh `1` đợt (`2+2` trụ `x−` của `T` + `3` trụ `A`).

## 4. Bảng màu & vật liệu (sRGB, chặng bê tông + đá Khu 5, tương thích `CityBackdrop.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Tường thương xá `A` (2 tầng) | Mặt tiền đá vôi 6 gian | `tx-stone` / `tx-concrete` | `#DFC697` · vòm `#C4A56E` | Ấm, nổi bật tiền cảnh, tách biệt hoàn toàn với `T` |
| Mái hiên mặt `+Z` của `A` | Tham số `P.awn` mới | `tx-wood` / `tx-concrete` | `#2F6E56` · nhấn `#235441` | Xanh lá rừng sang trọng, không trùng đỏ TNT hay xanh dương `keep` |
| Mái dốc ngói `A` | Mái `gable` dọc `X` | `tx-stone` / `tx-concrete` | `#5A636E` | Ngói đá phiến trung tính, tạo đường chân trời gọn giữa `A` và `T` |
| Thân tháp Art Deco `T` | Tường đá kem + 2 cấp giật | `tx-concrete` / `tx-stone` | `#F0E8D8` · trụ trệt `#D6C7AB` | Sáng, uy nghi, tách rõ phía sau mái ngói `#5A636E` |
| Gờ đứng, phào giật bậc & chóp `T` | Trang trí Art Deco `kd` | `tx-steel` / `tx-pier` | `#B3874C` · đèn lồng `#E6C27A` | Nhấn chiều cao `62 m` ở `393 px`, `0` chói gắt |
| Cửa kính `T` & kính cửa hàng `A` | `WindowGlass` / kính tối | `tx-glass` | `T` `#2B4D60` · `A` `#233540` | Xanh trầm sẫm, cách xa tuyệt đối sắc xanh dương bảo vệ `keep` |

## 5. Lưu ý phối hợp cho builder & skin Unity (`U-236` / `U-237`)
1. **Dựng web (`U-236`):** Thêm tham số màu mái hiên `P.awn` vào `g7uMarket` (chỉ trang trí, mặc định giữ nguyên sọc đỏ/trắng cho `L6–L10`), ghi `u42.legs: ['A']` và `occInfo: 'L44: T piers hidden behind the shop row A by design (L3)'`. Nếu Đợt 1 mảnh `A` văng ngược `−Z` vùi chân `T`, dùng `ROOF_MK` dồn nặng mái về `+Z` hoặc `nx 6 → 5`.
2. **Skin `U-237` trong `CityBackdrop.cs` (sau khi Claude chốt `L44.json` PASS):** Tách sạch skin `A` (vôi vàng `#DFC697` + mái hiên xanh rừng `#2F6E56` + ngói đá phiến `#5A636E`) và `T` (kem `#F0E8D8` + trụ ốp gờ đồng `#B3874C` + kính trầm `#2B4D60` + đèn lồng đỉnh `kd` `0 collider`), giữ `0` đổi vật lý/JSON.

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Phân tầng tiền–hậu cảnh tức thì: dãy thương xá vôi vàng–mái hiên xanh rừng chắn kín chân tháp Art Deco kem–đồng `62 m` phía sau |
| Chi tiết đặc trưng (≥ 3) | **5/5** | 6 gian vòm cuốn + hàng mái hiên xanh rừng + mái ngói đá phiến trên `A`; trụ ốp gờ đồng chạy dọc + 2 cấp giật bậc + chóp đèn lồng + sảnh vòm cao trên `T`; cột đèn thấp phố `+Z` |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp `62 m` vươn gấp `3.4×` dãy `18 m`, chuẩn đồ sộ Khu 5 (`≥ 60 m`), tạo cao trào mạnh khi đổ đè lên đống thương xá |
| Không phải đồ chơi / hộp xếp | **5/5** | Ngôn ngữ kiến trúc thương xá châu Âu thế kỷ 19 + Art Deco 1930 mạch lạc, tuân tuyệt đối `U-211` (`0` cột trần), `0` tên thật/logo |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm sau khi Claude dựng, kiểm & chốt `L44.json` trên Unity |
