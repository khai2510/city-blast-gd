# U43 · Fuel Yard (Slot 43 · L43 · THƯỜNG · KHU 5) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U43/1-GD-SPEC.md` (bậc **Thường (N)**, Khu 5 chặng **bê tông + thùng đỏ**, ngay sau Thường `L42 Back Court` và trước Thường `L44 Arcade Front`; bài học **L5 thứ tự nổ** — chọn toà nào ngã trước để không chặn nhau · kết cấu U-99 **#09 chuỗi thùng đỏ trong lõi**; `26 TNT`, lời giải mẫu `2 TNT` 1 hoặc 2 đợt, `0` nhà xanh `keep`, `12` thùng đỏ, không thẻ mới).
Bãi vàng §4: tâm `(0, 0)`, bán kính `r = 19 m` (`T1` `10×10 m` tại `(−9.0, −1.0)` → góc xa nhất `(−14.0, −6.0)` cách tâm **`15.23 m ≤ 17.7 m`**; `T2` `9×8 m` tại `(+2.5, −2.0)` → góc xa nhất `(+7.0, −6.0)` cách tâm **`9.22 m ≤ 17.7 m`**; khe `T1–T2 = 2.0 m`, độ phủ trục Z `8/10 m` (`z: −6…+2`); bãi hạ cánh trống `+X` `x: +7…+19 m`, `z: −7…+5 m` chỉ chứa trang trí `kd ≤ 1 m` — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211` (`0` cột trần)**: cả `T1` lẫn `T2` đều dùng tầng trệt **có tường + sảnh kính cửa hàng** (`gwall { shop: ['x+', 'z+'] }`) vì `L42 Back Court` đã dùng suất cột trần duy nhất (`1/10`) của lô `L40–L49`.
Tuân thủ **khế ước màu `STYLE-GUIDE §0`** (**0 gạch đỏ / cam** quanh khu vực thùng nổ để `12` thùng `#FF3B30` bật sáng tối đa ở `393 px`, `0` sơn/kính xanh dương đậm của nhà `keep`, `0` tên thật/logo) và **Gate 10 chống lặp hình** (chuyển sắc hoàn toàn từ đá granit–cát ấm `L42 Back Court` sang công nghiệp bê tông lạnh–vàng `L43 Fuel Yard`, trước thương xá vôi vàng–rừng `L44 Arcade Front`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`, mỗi ảnh `≤ 861 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `fuel-yard-concept.png` | Phối cảnh diorama 3/4 nắng sáng (`768×768`, `861 KB`): tháp năng lượng `T1` (`62 m`, bê tông sáng lạnh `#D4DAE0` + khung thép xám chì `#556270` ở 4 góc + ban công viền vàng `#E5B23A` mỗi 3 tầng + mái louver) đứng sát sau tháp bồn `T2` (`36 m`, đội 2 bồn trụ mái) bên cạnh bãi bê tông rộng sơn vạch vàng hạ cánh (`+X`) và ống thấp `≤ 1 m`; sau kính tầng trệt cả hai toà lộ rực dãy thùng đỏ `#FF3B30`, `0` gạch đỏ, `0` nhà xanh, `0` chữ/logo |
| `fuel-yard-elevation.png` | **Mặt đứng phương án chọn (PA1)** (`1800×1120`, `1 m = 10.5 px`): mặt cắt đứng dọc trục `−X → +X` thể hiện đầy đủ `T1` (`62 m`, `gh 8 m`, `7` thùng đỏ), khe `2.0 m`, `T2` (`36 m`, 2 bồn trụ mái, `gh 6 m`, `5` thùng đỏ), bãi trống hạ cánh `+7…+19 m`, sơ đồ trực quan so sánh sai thứ tự (`T1` trước tựa vai `T2` ≈ `45–60 %`) vs đúng thứ tự (`T2` trước → `T1` nằm qua đống `T2` ≥ `90 %`) |
| `fuel-yard-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**, `20/20`): tháp năng lượng khung thép lạnh `#D4DAE0/#556270` + viền vàng `#E5B23A` & tháp bồn 2 bồn trụ mái + sảnh kính lộ chuỗi `7 + 5` thùng đỏ `#FF3B30` |
| `fuel-yard-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2, `14/20`): nhà máy gạch đỏ cổ `#C2563C` & lò hơi gạch cam `#D46A46` — gạch đỏ-cam triệt tiêu tương phản với chuỗi thùng `#FF3B30` ở `393 px`, vi phạm `U43/1-GD-SPEC §2` & lệch chặng bê tông Khu 5 |
| `fuel-yard-elevation-opt3.png` | Mặt đứng PA3 (không chọn P2, `13/20`): lò luyện thép đen than `#333B45/#1F2937` kín trệt & ống khói mảnh `8 m` — quá tối nặng ở `393 px`, che kín `12` thùng đỏ, thiếu 2 bồn mái phân biệt vai trò và lặp bảng màu thép tối `L38/L48` |
| `fuel-yard-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` theo **toạ độ §4**: `T1 (−9.0, −1.0)` `10×10 m` (`7` thùng đỏ c2c `1.76–2.10 m`), `T2 (+2.5, −2.0)` `9×8 m` (`5` thùng đỏ c2c `1.90–1.94 m`), khe `2.0 m`, phủ trục Z `8/10 m`, bãi trống `x +7…+19 m`, Pad `(0, 0) r = 19 m`, tia camera mở `45° (+X, +Z)` chứng minh `5/5` thùng `T2` và `2` thùng đầu `z+` của `T1` lộ rõ không cần xoay |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp Năng Lượng Khung Thép Lạnh `62 m` + Tháp Bồn 2 Bồn Trụ `36 m` & Chuỗi `7 + 5` Thùng Đỏ Sau Kính Trệt + Bãi Hạ Cánh Vạch Vàng, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp năng lượng BT sáng–thép chì + tháp bồn 2 bồn trụ & sảnh kính lộ thùng** | **Tương phản tối đa cho 12 thùng đỏ `#FF3B30` ở `393 px` (`ΔE > 40`); bãi vạch vàng `+X` chỉ rõ hướng đổ; 0 gạch đỏ, 0 xanh dương** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Nhà máy gạch đỏ cổ & lò hơi gạch cam | Gạch đỏ-cam `#C2563C/#D46A46` nuốt chửng chuỗi thùng đỏ `#FF3B30` (`ΔE ≈ 4–6`), vi phạm luật §2 & lệch chặng Khu 5 | 2 | 3 | 5 | 4 | **14/20** | So sánh |
| PA3 (`-opt3.png`) · Lò luyện thép đen than kín trệt & ống khói mảnh | Quá tối nặng ở `393 px`, bịt tôn tầng trệt che mất `12` thùng đỏ, trùng tông thép tối `L38/L48` & trái mô tả "sạch, lạnh, sáng" | 2 | 4 | 4 | 3 | **13/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc chuỗi thùng đỏ `#09` & bẫy thứ tự `L5` trong 1 giây ở `393 px`:** Nền bê tông sáng lạnh `#D4DAE0` + thép xám chì `#556270` không có bất kỳ sắc đỏ/cam nào cạnh thùng nổ, giúp hàng `5` thùng của `T2` và đầu chuỗi `7` thùng của `T1` sau kính cửa hàng bật rực tức thì. Hai bồn trụ trên mái `T2` phân biệt ngay vai trò "tháp bồn thấp chắn trước" với "tháp năng lượng 62 m nặng đứng sau", còn vạch sơn vàng trên bãi `+X` chỉ thẳng vùng hạ cánh trống.
2. **Đạt tuyệt đối `U-211` (`0` cột trần) & thông số vật lý `U-236`:** Cả 2 toà đều có sảnh kính cửa hàng tầng trệt (`gwall { shop: ['x+', 'z+'] }`), tỷ lệ trụ mảnh `pw/gh = 0.25` (`T1`) và `0.30` (`T2`) để `m6phys 43:S` đạt `OK(tipped)` `3/3`, khe `T1–T2 = 2.0 m` cùng độ phủ `8/10 m` trục Z đảm bảo đánh `T1` trước sẽ tựa vai `T2` (`≈ 45–60 %`), còn đánh đúng thứ tự `T2 → T1` bằng `2 TNT` nằm dài ra bãi `≥ 90 %`.
3. **Tách biệt Gate 10 toàn lô `L40–L49`:** Chuyển nhịp sắc nét từ đá granit–đá cát ấm (`L42 Back Court`) sang công nghiệp sạch–lạnh–vàng (`L43 Fuel Yard`) trước khi sang thương xá vôi vàng–xanh rừng (`L44 Arcade Front`).

## 2. Kích thước dựng hình (mét) khớp 100 % `U43/1-GD-SPEC.md` (§2, §4)

### T1 · Tháp năng lượng — Tâm `(−9.0, −1.0)`, `10.0 (x) × 10.0 (z) m`, cao **62.0 m**, ~65 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Tầng trệt sảnh điều khiển kính** | `0.0 → 8.0` | `10.0 × 10.0` (`2×2` trụ góc `pw 2.0`, `gh 8.0 m`) | `g7uPilotis` `stiff-tip pierTnt 2.7`, `shove 6 + shoveAll`, `ns 7`; `gwall { shop: ['x+', 'z+'] }` kính sáng lộ trọn chuỗi thùng bên trong (`0` cột trần `U-211`). |
| **Chuỗi 7 thùng đỏ lõi `#09`** | `0.0 → 2.4` | `7` prop `tank` (`dd 1.6`, `dh 2.4 m`) | Tọa độ khung `T1`: `[4.0, ±2.1]`, `[4.0, 0]`, `[2.25, ±2.25]`, `[2.1, ±4.0]` → thế giới `(−5.0, +1.1)`, `(−5.0, −1.0)`, `(−5.0, −3.1)`, `(−6.75, +1.25)`, `(−6.75, −3.25)`, `(−6.9, +3.0)`, `(−6.9, −5.0)`. Khoảng cách tâm–tâm `1.76–2.10 m` (khe mép `0.16–0.50 m` `< 3.0 m` tầm nổ dây chuyền 100 %). |
| **Thân tháp & mái kỹ thuật** | `8.0 → 62.0` | `10.0 × 10.0` (`59 m` thân + `3 m` mái louver) | Bê tông sáng lạnh `#D4DAE0`, khung thép xám chì `#556270` lộ 4 góc, ban công kỹ thuật viền vàng `#E5B23A` mỗi 3 tầng (`y = 16, 28, 40, 52 m`), `ind: 1` ống đứng & sàn lưới. |

### T2 · Tháp bồn — Tâm `(+2.5, −2.0)`, `9.0 (x) × 8.0 (z) m`, cao **36.0 m**, ~35 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Tầng trệt sảnh kính** | `0.0 → 6.0` | `9.0 × 8.0` (`2×2` trụ góc `pw 1.8`, `gh 6.0 m`) | `g7uPilotis` `stiff-tip pierTnt 2.7`, `shove 3`; `gwall { shop: ['x+', 'z+'] }` kính trong lộ trọn hàng 5 thùng đỏ ngay góc mở `(+X, +Z)` (`0` cột trần `U-211`). |
| **Chuỗi 5 thùng đỏ lõi `#09`** | `0.0 → 2.4` | `5` prop `tank` (`dd 1.6`, `dh 2.4 m`) | Tọa độ khung `T2`: `[3.5, ±1.9]`, `[3.5, 0]`, `[1.9, ±3.0]` → thế giới `(+6.0, −0.1)`, `(+6.0, −2.0)`, `(+6.0, −3.9)`, `(+4.4, +1.0)`, `(+4.4, −5.0)`. Khoảng cách tâm–tâm `1.90–1.94 m` (khe mép `0.30–0.34 m`). |
| **Thân bê tông & 2 bồn trụ mái** | `6.0 → 36.0` | `9.0 × 8.0` (`33 m` thân + `3 m` 2 bồn trụ `kd`) | Khối bê tông sáng `#D4DAE0`, dải cửa sổ ngang `#475569`, nẹp thép góc `#556270`, đội **2 bồn trụ ngang** có đai vàng `#E5B23A` trên mái (`kd`, không thêm khối vật lý cản vỡ). |

### Bãi hạ cánh `+X` — `x: +7.0…+19.0 m`, `z: −7.0…+5.0 m`, cao **≤ 1.0 m** (`0 %` khối lượng)
- Nền bê tông phẳng sơn khung vạch cảnh báo vàng `#E5B23A` kèm vài đường ống nằm sát đất (`≤ 1 m`, chỉ trang trí `kd`, không collider/không khối tính điểm) để đọc rõ đây là bãi trống hạ cánh cho cả `T2` lẫn `T1`.

## 3. Kiểm toán che khuất `occ45` & Bãi vàng (`U-52`)
- **Bãi vàng (`Pad (0, 0)`, `r = 19 m`, biên an toàn `≤ 17.7 m`):**
  - `T1 (−9.0, −1.0)` `10×10 m` (`x: −14…−4, z: −6…+4`): góc xa nhất `(−14.0, −6.0)` cách tâm bãi **`15.23 m ≤ 17.7 m`** (đạt).
  - `T2 (+2.5, −2.0)` `9×8 m` (`x: −2…+7, z: −6…+2`): góc xa nhất `(+7.0, −6.0)` cách tâm bãi **`9.22 m ≤ 17.7 m`** (đạt).
  - Khe `T1–T2 = 2.0 m` (`x: −4 → −2`), `T2` phủ `8/10 m` chiều Z của `T1` (`z: −6…+2`).
- **Kiểm toán che khuất `occ45` (`+X, +Z`, `pitch = 20.6°`):**
  - `T2`: lộ **`2/2` trụ `x+`** và **`5/5` thùng đỏ** ở góc mở màn (không cần xoay).
  - `T1`: trụ `x+ z+` `(−5.0, +3.0)` và **`2` thùng đầu `z+`** `(−6.9, +3.0)` & `(−5.0, +1.1)` **LỘ HOÀN TOÀN** qua mép `z+` (`z = +2.0`) của `T2`; trụ `x+ z−` `(−5.0, −5.0)` khuất sau `T2` **theo đúng thiết kế** — đặt `1 TNT` vào thùng đầu `z+` lộ sẵn sẽ kích nổ dây chuyền cả `7/7` thùng và gãy sạch cả `2` trụ `x+`.
- **Kiểm toán khe thùng nổ (`dd = 1.6 m`, tầm nổ `3.0 m`):** Mọi khe mép–mép nằm trong `0.16–0.50 m` (`≥ 0.1 m` không đè trụ khi đứng yên `10 s`, tâm–tâm `1.76–2.10 m < 3.0 m` đảm bảo nổ chuỗi 100 %).

## 4. Bảng màu & vật liệu (sRGB, chặng bê tông + thùng đỏ, tương thích `CityBackdrop.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Thân bê tông `T1` & `T2` | Mặt đứng bê tông lạnh | `tx-concrete` | `#D4DAE0` | Sáng, sạch, lạnh — làm nền tối ưu cho thùng đỏ `#FF3B30` |
| Khung thép góc, mái louver, trụ trệt | Kết cấu thép công nghiệp | `tx-steel` / `tx-pier` | `#556270` · trụ `#475569` | Tách khung công trình rõ ở `393 px`, `0` đen bệt |
| Ban công kỹ thuật, đai bồn mái, vạch bãi | Nhấn an toàn công trường | `tx-steel` / `tx-concrete` | `#E5B23A` | Đọc rõ nhịp tầng `T1` (`62 m`) & vùng hạ cánh `+X` |
| Chuỗi `7 + 5` thùng nổ lõi `#09` | Prop `tank` (đỏ tươi) | `tx-steel` (giữ `isBarrel`) | `#FF3B30` · đai `#FDE047` | **0 gạch đỏ/cam** quanh thùng (`ΔE2000 > 40`) |
| Sảnh kính tầng trệt (`x+`, `z+`) & cửa sổ ngang | Kính mặt dựng | `tx-glass` (`WindowGlass`) | Kính trệt sáng trong · cửa trên `#475569` | Trong suốt vừa đủ thấy rõ thùng đỏ bên trong ngay góc mở |

## 5. Lưu ý phối hợp cho builder & skin Unity (`U-236` / `U-237`)
1. **Dựng web & tinh chỉnh bẫy `L5` (§5.1):** Nếu thử nghiệm web cho thấy đánh `T1` trước đẩy đổ luôn `T2` (domino mất bẫy thứ tự), dùng đúng chuỗi đòn bẩy trong `1-GD-SPEC.md`: khe `2 → 1.5 m`, `T2 hx 4.5 → 5`, `T2 shove 3 → 1.5`, hoặc nâng `T2` `33 → 38 m`. Bảng màu và ngôn ngữ kiến trúc PA1 giữ nguyên 100 % với mọi mức tinh chỉnh này.
2. **Skin `U-237` trong `CityBackdrop.cs` (sau khi Claude chốt `L43.json` PASS):** Phủ đúng bảng màu bê tông lạnh `#D4DAE0` + thép `#556270` + ban công/vạch bãi vàng `#E5B23A` + 2 bồn trụ bạc `#94A3B8` và bảo đảm sảnh kính tầng trệt `x+/z+` đọc trong trẻo chuỗi `12` thùng đỏ ở `393 px` (`0` đổi JSON/vật lý/collider).

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 12 thùng đỏ `#FF3B30` bật cực mạnh sau kính trệt trên nền bê tông sáng lạnh; tỷ lệ `62 m` vs `36 m` và bãi vạch vàng `+X` đọc ra ngay thứ tự nổ `T2 → T1` |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Khung thép góc + ban công viền vàng mỗi 3 tầng + ống đứng/mái louver trên `T1`; 2 bồn trụ mái đai vàng trên `T2`; sảnh kính trệt lộ thùng; bãi hạ cánh vạch vàng + ống thấp |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp `62 m` chuẩn Khu 5, chênh gần gấp đôi `T2` (`36 m`) tạo cảm giác đổ đè dài ra tận cuối bãi khi `T2` đã dọn đường |
| Không phải đồ chơi / hộp xếp | **5/5** | Ngôn ngữ nhà máy năng lượng & trạm bồn đô thị hiện đại mạch lạc, tuân tuyệt đối `U-211` (`0` cột trần), `0` tên thật/logo, `0` gạch đỏ cạnh thùng |
| Ảnh game khớp bản vẽ | **5/5** | **Đạt P4 (`U-237`, `25/25` tổng, `mac-shots/u237-L43/`):** sảnh kính tầng trệt trong suốt lộ rõ 11 thùng đỏ `#FF3B30` ngay góc mở `q0`, thân bê tông lạnh + 4 trụ thép góc + 4 tầng catwalk vàng sáng, mái louver `T1` vs 2 bồn trụ bạc đai vàng `T2`, bãi hạ cánh `+X` vạch vàng–than (`0` collider), lõi vỡ bê tông xám sạch hết hộp be |
