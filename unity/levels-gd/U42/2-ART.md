# U42 · Back Court (Slot 42 · L42 · THƯỜNG · KHU 5) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U42/1-GD-SPEC.md` (bậc **Thường (N)**, Khu 5 chặng bê tông + đá, ngay sau Nghỉ `L41 Harbour Hall` và trước Thường `L43 Fuel Yard`; kết cấu U-99 **#04 mặt khuất (xoay camera 180°)** + **#03 lớp chắn trước (nhà gác cổng)**; `26 TNT`, lời giải `4 TNT`, `0` nhà xanh `keep`, `0` thùng đỏ, không thẻ mới).
Bãi vàng §4: tâm `(0, −1.0)`, bán kính `r = 19 m` (`T` `10×8 m` tại `(0, +1.5)` → `8.20 m`; `F` `9×4 m` tại `(0, +11.0)` → `14.71 m`; `W1`/`W2` `7×9 m` tại `(±4.5, −10.0)` → `15.69 m`; khe `T–F = 3.5 m`, khe `T–W = 3.0 m`, ngõ `W1–W2 = 2.0 m`; góc xa nhất theo spec **`16.7 m ≤ 17.7 m`** — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211` (ngoại lệ duy nhất `1/10` trong lô `L40–L49`)**: chỉ mặt sau (`x−`, `z−`) của tháp `T` mở **2 cột trần bê tông `gh 9 m`** ôm lõi kính hổ phách; hai mặt góc mở (`x+`, `z+`) dùng tường đá granit rãnh đứng kín tới đất (`gwall { shop: [], faces: ['x+', 'z+'] }`), cửa sổ 5 màn `m6gate` hợp lệ (`L43–L46` không dùng cột trần).
Tuân thủ **khế ước màu `STYLE-GUIDE §0`** (`0` sơn/kính xanh dương trên `T`/`F`/`W`, `0` tên thật/logo) và **Gate 10 chống lặp hình** (tách biệt hẳn `L41 Harbour Hall` gạch cảng ấm–vòm đồng ngọc phía trước và `L43 Fuel Yard` khung thép lạnh–thùng đỏ kế tiếp).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`, mỗi ảnh `≤ 825 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `back-court-concept.png` | Phối cảnh diorama 3/4 nắng sáng (`768×768`, `825 KB`): thể hiện đồng thời độ tương phản cực mạnh giữa **mặt trước kín–lạnh** của toà lưu trữ `T` (`62 m`, tường đá granit rãnh đứng `#8D8B86`/`#6F7378` kín tới đất + nhà gác cổng `F` `10 m` chắn phía trước) và **sân sau mở–ấm** (`T` lộ 2 cột trần bê tông `#C2B7A3` cao `9 m` ôm lõi kính hổ phách `#D99B43`, đối diện hai cánh sân sau đá cát `#E5D5B8` có dải cửa sổ ngang `#6A5A44` và ngõ `2 m` ở giữa) |
| `back-court-elevation.png` | **Mặt đứng phương án chọn (PA1)** (`1800×1120`, `1 m = 10.5 px`): mặt cắt đứng dọc trục `−Z → +Z` thể hiện đủ `W1/W2` (`20 / 18 m`, khe `3 m`), `T` (`62 m`, phân đôi rõ mặt sau `z−` cột trần `gh 9 m` + lõi hổ phách với mặt trước `z+` tường granit kín `gwall`), `F` (`10 m`, khe `3.5 m`), mũi tên đổ thắng `−Z` (`2+2 TNT` cột `z−` → `93.2 % Đ1`) và khung minh hoạ góc nhìn sau từ `−Z` xuyên ngõ `2 m` |
| `back-court-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**, `20/20`): toà lưu trữ mặt đá granit kín–lạnh `#8D8B86/#6F7378` & sân sau đá cát mở–ấm `#E5D5B8` với 2 cột trần bê tông `#C2B7A3` ôm lõi kính hổ phách `#D99B43` |
| `back-court-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2, `15/20`): bảo tàng tường cong bê tông xám nguội `#8C949E` & hai cánh bê tông trơn `#A6ACB2` — tường cong làm mờ trục hướng đổ `−Z`, lõi kính xám mất điểm neo thị giác qua ngõ `2 m` và dễ trùng tông lạnh của `L43 Fuel Yard` |
| `back-court-elevation-opt3.png` | Mặt đứng PA3 (không chọn P2, `12/20`): boong-ke bê tông nặng thấp `44 m` (vi phạm chuẩn cao `≥ 60 m` Khu 5) + nhà kho gỗ mái dốc `16/14 m` (lệch chặng bê tông + đá, khối lượng cánh nhẹ làm tụt `%` Đ1) + chốt gác `11 m` vượt trần `≤ 10 m` |
| `back-court-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` theo **toạ độ §4**: `T (0, +1.5)` `10×8 m` (viền đen dày `gwall` mặt `x+/z+`, 2 cột trần `×2` mặt `z−` kẹp lõi hổ phách), `F (0, +11.0)` `9×4 m`, `W1 (−4.5, −10.0)` & `W2 (+4.5, −10.0)` `7×9 m`, ngõ `2 m` thẳng tâm `T`, Pad `(0, −1) r = 19 m`, hướng đổ thắng `−Z` (`93.2 % Đ1`) vs hướng sai `+X` (`64.8 %`) / `+Z` (`64.1 %`), tia camera mở `45°` và tia xoay `180°` từ `−Z` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Toà Lưu Trữ Mặt Đá Granit Kín `62 m` & Sân Sau Cột Trần `9 m` Lõi Hổ Phách + Hai Cánh Đá Cát `20 / 18 m`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Toà lưu trữ granit kín + sân sau cột trần lõi hổ phách & cánh đá cát** | **Tương phản tối đa mặt phố tối–kín ↔ sân sau sáng–ấm ở `393 px`; nhìn xuyên ngõ `2 m` thấy ngay 2 cột trần & lõi hổ phách; `0` xanh dương** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Bảo tàng tường cong bê tông xám + cánh xám trơn | Dáng bo cong làm yếu cạnh hướng đổ `−Z`; đơn sắc xám làm chìm tương phản mặt trước/sau và gần tông `L43` | 3 | 4 | 4 | 4 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Boong-ke bê tông thấp `44 m` + nhà kho gỗ phụ | Chỉ `44 m` (thiếu `18 m` so chuẩn `≥ 60 m` Khu 5), nhà kho gỗ lệch chặng và chốt gác `11 m` vượt trần `≤ 10 m` | 3 | 3 | 3 | 3 | **12/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc bài học `#04` (xoay camera) không cần chữ ở cỡ điện thoại (`393 px`):** Từ góc mở `(+X, +Z)`, người chơi thấy ngay bức tường đá granit xám lạnh kín mít tới đất kèm nhà gác cổng thấp `10 m` chắn trước (`#03`); chỉ cần xoay `½` vòng về phía `−Z`, toàn bộ sân sau bừng sáng bằng đá cát ấm `#E5D5B8`, ngõ `2 m` giữa `W1–W2` dẫn thẳng mắt vào **2 cột trần bê tông `9 m`** ôm **lõi kính hổ phách `#D99B43`**.
2. **Đạt chuẩn `U-211` (ngoại lệ `1/10`) & tối ưu kết cấu đã kiểm web (§5):** Khớp 100 % `g7uPilotis` `2×2` trụ `pw 2.0`, `gh 9`, `gwall { shop: [], faces: ['x+', 'z+'] }` (`88` khối / `160` bond / `936` trang trí, đứng yên `0` bond), lời giải `2+2 TNT` mặt `z−` đạt **`93.2 %` Đ1** (spread 20 lượt TB `92.5 %`, min `88.5 %`), đánh sai hướng `x+/z+/x−` dừng `64.1–66.2 %` để Đ2 dọn 2 cánh vẫn thắng trong `26 TNT`.
3. **Tách biệt rõ `L24 Civic Steps` & `Gate 10` toàn lô:** Nhẹ hơn `L24` (`4 TNT` vs `6 TNT`, mặt sau `z−`, sân sau 2 cánh thay bậc đá), chuyển sắc mạch lạc từ cảng gạch ấm–đồng ngọc `L41` sang đá granit–cát–hổ phách `L42` trước khi bước vào tháp kỹ thuật lạnh–thùng đỏ `L43`.

## 2. Kích thước dựng hình (mét) khớp 100 % `U42/1-GD-SPEC.md` (§2, §4, §5)

### T · Toà lưu trữ chủ lực — Tâm `(0.0, +1.5)`, `10.0 (x) × 8.0 (z) m`, cao **62.0 m**, ~65 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Tầng trệt mặt trước (`x+`, `z+`)** | `0.0 → 9.0` | Phủ kín 2 mặt góc mở (`gwall faces: ['x+', 'z+']`) | Tường đá granit rãnh đứng kín tới đất `#8D8B86`/`#6F7378`, gần như không lỗ mở, tạo ấn tượng pháo đài kín khiến người chơi muốn xoay kiểm tra mặt sau. |
| **Tầng trệt mặt sau (`x−`, `z−`)** | `0.0 → 9.0` | 2 cột trần bê tông `pw 2.0 × 2.0 m`, `gh 9.0 m` | **Ngoại lệ cột trần duy nhất `1/10` của L40–49 (`U-211`)**: `g7uPilotis` `2×2` trụ `stiff-tip pierTnt 2`, `shove 6 + shoveAll`. Ở giữa 2 cột `z−` đặt khối lõi kính hổ phách `#D99B43` sáng ấm. Đặt `2+2 TNT` vào 2 cột `z−` để đổ `−Z` quét `W1 + W2`. |
| **Thân tháp & mái** | `9.0 → 62.0` | `10.0 × 8.0` (`59 m` thân + `3 m` mái/chóp) | Mặt trước rãnh đá granit dọc kẹp đai ngang đá cát mảnh `#E5D5B8`; mặt sau mở mảng đá cát sáng `#D6C7AE`/`#E5D5B8` có ô cửa sổ sâu giúp đọc rõ độ tương phản 2 mặt ở mọi góc xoay. |

### F · Nhà gác cổng (lớp chắn #03) — Tâm `(0.0, +11.0)`, `9.0 (x) × 4.0 (z) m`, cao **10.0 m**, ~5 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Khối gác cổng kín** | `0.0 → 10.0` | `9.0 (x: −4.5…+4.5) × 4.0 (z: +9.0…+13.0)` | `g7uPilotis office`, `2×2` trụ, tường đá kín 4 mặt `#6F7378`/`#8D8B86`, mái phẳng gờ dày, `weak-tip pierTnt 1`. Cao đúng `10 m` (không che thân tháp `62 m` ở góc mở); rung sập theo Đ1 (`100 %`) hoặc dọn nhanh bằng `2 TNT`. |

### W1 & W2 · Hai cánh sân sau — `W1 (−4.5, −10.0)` cao **20.0 m** (16 %) · `W2 (+4.5, −10.0)` cao **18.0 m** (14 %)
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Cánh trái `W1` & cánh phải `W2`** | `0.0 → 20.0` / `18.0` | Mỗi cánh `7.0 × 9.0 m` (`z: −14.5…−5.5`) | `g7uPilotis band`, `2×2` trụ, tường tầng trệt + kính mặt `z+` nhìn ra sân sau, `weak-tip pierTnt 2`. Vỏ đá cát sáng `#E5D5B8`, dải cửa sổ ngang `#6A5A44`. Cách nhau đúng **ngõ `2.0 m`** (`x: −1.0…+1.0`) thẳng tâm `T` để nhìn xuyên vào lõi hổ phách khi xoay `180°`. |

## 3. Kiểm toán che khuất `occ45` & Bãi vàng (`U-52`)
- **Bãi vàng (`Pad (0, −1.0)`, `r = 19 m`):**
  - `T (0, +1.5)` `10×8 m`: góc xa nhất `(±5.0, +5.5)` cách tâm bãi `8.20 m ≤ 17.7 m`.
  - `F (0, +11.0)` `9×4 m`: góc xa nhất `(±4.5, +13.0)` cách tâm bãi `14.71 m ≤ 17.7 m`.
  - `W1`/`W2 (±4.5, −10.0)` `7×9 m`: góc xa nhất `(±8.0, −14.5)` cách tâm bãi `15.69 m ≤ 17.7 m` (theo spec §4 tính cả biên trang trí: **`16.7 m ≤ 17.7 m`** — **100 % sạch bãi**).
  - Khe `T–F = 3.5 m` (`z: 5.5 → 9.0`), khe `T–W = 3.0 m` (`z: −5.5 → −2.5`), ngõ `W1–W2 = 2.0 m` (`x: −1.0 → +1.0`).
- **Che khuất `occ45` (`pitch = 20.6°`):**
  - Ở góc mở `(+X, +Z)`: hàng `z+` của `T` đứng sau `F` (`web 3/4`, `unity-old 3/4`), còn 2 cột trần bài học mặt `z−` **chủ đích khuất theo cơ chế `#04`** → buộc người chơi xoay camera `180°` nhìn từ `−Z` xuyên qua ngõ `2 m` để thấy trọn 2 cột và lõi hổ phách.

## 4. Bảng màu & vật liệu (sRGB, chặng bê tông + đá, tương thích `CityBackdrop.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Mặt trước kín `T` (`x+`, `z+`) & nhà gác `F` | Đá granit rãnh đứng | `tx-stone` / `tx-concrete` | `#8D8B86` · tối `#6F7378` | Tối–lạnh–kín, đánh dấu mặt cứng không phải điểm đặt bom |
| Mặt sau `T` & hai cánh sân sau `W1`/`W2` | Đá cát sáng | `tx-stone` | `#E5D5B8` · viền `#D6C7AE` | Sáng–ấm, tách bạch rõ với mặt phố granit |
| 2 cột trần tầng trệt `T` (`z−`, `gh 9 m`) | Bê tông sáng lộ thiên | `tx-pier` / `tx-concrete` | `#C2B7A3` | Sáng hơn nền bóng sân sau để dễ bấm đặt `2+2 TNT` ở `393 px` |
| Lõi kính sau tầng trệt `T` | Kính hổ phách ấm | `tx-glass` | `#D99B43` · viền `#92400E` | Điểm neo thị giác soi xuyên qua ngõ `2 m` khi xoay `180°` |
| Dải cửa sổ ngang `W1`/`W2` | Kính đồng sẫm | `tx-glass` | `#6A5A44` | **0 xanh dương** (`STYLE-GUIDE §0`), hoà hợp bảng màu đá cát |

## 5. Lưu ý phối hợp cho skin Unity (`U-237` sau khi Claude chốt `L42.json`)
1. `U42/1-GD-SPEC.md` §5 đã hoàn thiện dựng web + `L42.json` (`88` khối / `160` bond / `936` trang trí, `check.js exit 0`, lời giải `93.2 % Đ1`, spread 20 lượt TB `92.5 %` min `88.5 %`, bổ sung cờ `groundWall o.faces: ['x+', 'z+']` không làm đổi byte các màn cũ).
2. Sau khi Claude kiểm Unity (đứng yên, lời giải, sai hướng, chơi mù, khung `1080×1920`, `m6gate`) và chốt `L42.json`, lượt skin `U-237` trong `CityBackdrop.cs` sẽ tinh chỉnh đúng cặp tương phản granit `#8D8B86/#6F7378` (mặt trước + `F`) vs đá cát `#E5D5B8` + cột `#C2B7A3` + lõi kính hổ phách `#D99B43` (sân sau), `0` đổi JSON/vật lý/collider.

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tương phản 2 mặt cực sắc (phố granit tối kín ↔ sân sau đá cát ấm mở cột trần & lõi hổ phách), nhìn xuyên ngõ `2 m` đọc ngay điểm đặt bom |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Rãnh đứng đá granit + đai đá cát trên `T`, 2 cột trần `9 m` ôm lõi kính hổ phách ở mặt sau, dải cửa sổ ngang + tầng trệt kính trên `W1`/`W2`, gờ mái dày trên `F` |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp `62 m` chuẩn Khu 5, tỷ lệ `3:1` với hai cánh `20/18 m` và `6:1` với nhà gác `10 m` tạo cú đổ đè ngang đầy uy lực |
| Không phải đồ chơi / hộp xếp | **5/5** | Ngôn ngữ kiến trúc toà lưu trữ & viện văn hoá hiện đại thật, mặt phố kín – sân trong mở, không tên thật/logo, tuân đúng ngoại lệ `1/10` `U-211` |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm sau khi Claude kiểm & chốt `L42.json` trên Unity |
