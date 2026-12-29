# U47 · Crown Tower (Slot 47 · L47 · THƯỜNG · KHU 5) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U47/1-GD-SPEC.md` (Khu 5 chặng **bê tông + kính**, bậc **Thường (N)** — ngay sau màn Nghỉ `L46 Night Market` và ngay trước màn Khó `L48 Steel Exchange`; bài học **L2 quét** + cơ chế catalog U-99 **#11 đỉnh nặng lệch**; không thẻ mới, không cơ chế mới, `0` nhà xanh bảo vệ, `0` thùng đỏ; `26 TNT`, lời giải mẫu **`6 TNT`** (`3 + 3` ở 2 trụ `T:x+ [0],[1]`) + `2 TNT` dọn `D3` đợt 2 nếu vương miện chỉ sượt mép dải đổ).
Bãi vàng §4: tâm `Pad (3.0, −3.0)`, bán kính `r = 19 m` (`T` `7×9×64 m` tại `(−10.0, −3.0)` → `17.10 m`; `D1` `4×5×25 m` tại `(+6.5, −5.0)` → `7.11 m`; `D2` `4×5×22 m` tại `(+12.5, −2.5)` → `11.89 m`; `D3` `4×5×18 m` tại `(+18.0, −0.5)` → **`17.720 m`** — vượt ngưỡng `17.70 m` đúng `0.020 m`, xem lưu ý §3 bên dưới kéo `D2`/`D3` sang trái `0.5 m` để đạt `17.24 m ≤ 17.7 m` ngay cả khi có diềm/mái hiên).
Tuân thủ **luật `U-211` (`0` cột trần)**: tầng trệt tháp `T` dùng `gwall { shop: ['x+', 'z+'] }` (tường đá + sảnh kính lùi gọn giữa `4` trụ góc `pw 2.0, gh 9.0 m` để cả `2` trụ `x+` đọc rõ là trụ chịu lực mà không trống thành cột trần); cả `3` nhà trưng bày `D1–D3` là `g7uBrickHouse flat` ngồi kín trên đất.
Tuân thủ **khế ước màu `STYLE-GUIDE §0`** (`0` xanh dương đậm trên `T`/`D1–D3`, `0` thùng đỏ, `0` tên/chữ/logo công trình thật) và **Gate 10 chống lặp hình** (tách hoàn toàn khỏi chợ đêm vòng cung thấp `L46 Night Market` ngay trước, tách hoàn toàn khỏi `L27 Crown Exchange` xám-xanh đập 1 sảnh sát chân, và tạo đà sang 2 khối đối cực thép/bê tông `L48 Steel Exchange`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.8 px`, mặt bằng `1 m = 16.0 px`, `5` PNG không trùng byte, mỗi ảnh `≤ 648 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `crown-tower-concept.png` | Phối cảnh diorama 3/4 nắng sáng (`768×768`, `648 KB`): tháp mảnh ngà trắng `#EAE6DE` có gân ngang và cửa sổ băng, tầng trệt sảnh kính tối + đá lùi giữa 4 trụ góc lộ rõ; trên đỉnh là hộp quan sát đồng-nâu sẫm `#5C4638` viền vàng `#D4A34A` kính xanh-xám `#2C4759` đua hẫng hẳn về `+X` kèm công-xon xiên đỡ tạo bóng gầm đậm; khoảng sân trống thoáng trước mặt `x+` và `3` nhà trưng bày đá cát `#D7C8B2` mái phẳng thấp dần, nhà cuối có mái hiên trệt mỏng; `0` chữ/logo, `0` nhà xanh, `0` thùng đỏ *(lưu ý tỷ lệ concept: ảnh minh hoạ chất kiến trúc, bảng màu PA1, độ lệch nặng của đỉnh đồng và cụm 3 nhà thấp dần; khe chuẩn `T–D1 = 11.0 m`, khe `D1–D2–D3 = 2.0 / 1.5 m` và lệch chéo `+2.5 m z` dựng chính xác theo `elevation` & `plan` §4)* |
| `crown-tower-elevation.png` | **Mặt đứng phương án chọn (PA1)** (`1800×1120`, `1 m = 10.8 px`, `207 KB`): chiếu trục `X` nhìn từ `+Z` đầy đủ `T` (`7×64 m` = `9 m` sảnh trụ + `45 m` thân ngà + `10 m` hộp đồng đua `+4.5 m` kèm công-xon xiên), khe thoáng `11.0 m`, dãy `D1/D2/D3` (`25/22/18 m`), quỹ đạo đổ thân `54 m` & hộp đồng `64 m`, chuỗi quét wow `#11 + L2`, bảng vai trò/kích thước, bảng màu `6` sắc sRGB và kiểm toán `occ45`/`Gate 10` *(không nhân bản thêm `-elevation-opt1.png` trùng byte theo góp ý `test-20261230-0352.md` §4)* |
| `crown-tower-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2, `15/20`, `145 KB`): **khách sạn tháp bể bơi kính treo xám-lam** (giữ nguyên khối §2) — hộp bể bơi kính sáng ở đỉnh tạo cảm giác rỗng/nhẹ làm yếu dấu hiệu `#11`, mảng kính lam dễ lẫn tín hiệu xanh dương bảo vệ (`STYLE-GUIDE §0`), và lặp bảng màu lạnh của `L45 Glass Keep` |
| `crown-tower-elevation-opt3.png` | Mặt đứng PA3 (không chọn P2, `13/20`, `143 KB`): **toà báo chí đỉnh đua hai bậc đá sẫm–đất nung** (giữ nguyên khối §2) — thân xám-be và đỉnh nâu-xám tương phản thấp làm mờ dáng chữ L ngược ở `393 px`, lam đứng dày gây rối pixel, và tông đất nung của `D1–D3` lặp sắc gạch `L46 Night Market` ngay trước |
| `crown-tower-plan.png` | Mặt bằng tỷ lệ `1 m = 16.0 px` khớp **100 % toạ độ §4** (`185 KB`): `Pad (3.0, −3.0) r = 19 m` & biên an toàn `17.7 m`, tháp `T (−10.0, −3.0)` + nét đứt vùng đua `+4.5 m` tới `x = −2.0`, `4` trụ góc (`3T + 3T` đỏ ở `T:x+ [0],[1]`), `D1/D2/D3` xếp chéo trong dải đổ `+X` (`100 % / 100 % / 90 %`), `+2T` dọn `D3`, hai bẫy `(a) +Z` & `(b) −X`, và các tia chiếu camera mở `q0 (+X,+Z · 45°)` chứng minh `0` che khuất |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp Bê Tông Ngà Mảnh `#EAE6DE` Đội Hộp Quan Sát Đồng-Nâu Sẫm `#5C4638` Viền Vàng `#D4A34A` Đua Hẫng `+4.5 m` + Cụm 3 Nhà Trưng Bày Đá Cát `#D7C8B2` Xếp Chéo, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học `#11` | Vật liệu & Khế ước màu | Đọc `393 px` & Gate 10 | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-elevation.png`) · Tháp ngà + hộp đồng-nâu đua hẫng** | **Tháp nghệ thuật đương đại 64 m thanh mảnh, hộp đồng sẫm + công-xon xiên đọc trọng lượng lệch tức thì ở 393 px; tách hẳn L46 & L27** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Khách sạn bể bơi kính treo xám-lam | Dáng hiện đại nhưng hộp kính sáng trên đỉnh trông nhẹ, sắc lam dễ gần màu nhà xanh `keep`, lặp tông lạnh `L45` | 3 | 3 | 3 | 2 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Toà báo chí đỉnh đua 2 bậc xám-đất | Tương phản thân/đỉnh thấp làm yếu hình bóng `#11`, lam đứng dày gây nhiễu `393 px`, tông đất nung lặp `L46` | 3 | 3 | 2 | 2 | **13/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc sức kéo lệch `#11` trong 1 giây ở `393 px`:** Thân ngà trắng sáng `#EAE6DE` đặt tương phản trực tiếp với hộp quan sát đồng-nâu sẫm `#5C4638` (viền vàng `#D4A34A`) đua hẳn `+4.5 m` về `+X` và được nâng bởi công-xon xiên + bóng gầm đậm. Mắt người chơi lập tức hiểu "đầu tháp nặng kéo hẳn sang phải về phía 3 nhà đá cát".
2. **Phân tách tuyệt đối khỏi `L27 Crown Exchange` (cùng `#11`) và `L46 Night Market` (màn liền trước):**

| Tiêu chí | `L27 Crown Exchange` (Khu 3) | `L46 Night Market` (Slot 46) | `L47 Crown Tower` PA1 (Slot 47) |
|---|---|---|---|
| Dáng & Bố cục | Tháp to `9×10` (`6` trụ) sát `1` sảnh kính `12 m` (khe `2.5 m`) | `7` gian chợ mái dốc `20–26 m` vòng cung chữ L | **Tháp mảnh `7×9×64 m` (`4` trụ) + khe thoáng `11 m` + `3` nhà trưng bày xếp chéo `25/22/18 m`** |
| Bảng màu | Bê tông xám-xanh + vương miện xám | 3 sắc tường ấm + mái ngói than + đèn lồng | **Thân ngà trắng `#EAE6DE` + hộp đồng-nâu `#5C4638` viền vàng + đá cát `#D7C8B2`** |
| Khoảnh khắc wow | Gập ngắn xuống 1 mái sảnh | 2 nhánh domino vòng cung | **Quét chéo dài `26.5 m`: thân đè `D1 → D2`, hộp đồng tách ra lăn qua `D3`** |

3. **Sạch khế ước màu & `0` shader mới:** Không sử dụng xanh dương đậm (dành cho nhà xanh `keep`) hay đỏ tươi (dành cho thùng nổ); toàn bộ chất liệu dùng kho texture sẵn có (`tx-concrete`, `tx-steel`, `tx-stone`, `tx-pier`, `WindowGlass`).

## 2. Kích thước dựng hình (mét) khớp 100 % `U47/1-GD-SPEC.md` (§2 & §4)

| Toà | Tâm `(x, z)` (m) | Mặt bằng `X × Z` (m) | Chiều cao & Kết cấu | Xa tâm `Pad (3,−3)` | Vai trò & Vật liệu PA1 |
|---|---|---|---|---|---|
| **T** *(tháp chính)* | `(−10.0, −3.0)` | `7.0 × 9.0` *(hộp đỉnh `11.5 × 9.0` tới `x = −2.0`)* | **64.0 m** (`gh 9 + hs 54 + ch 10`, `gx 2 gz 2`, `pw 2.0`, `ov +4.5`, `gwall.shop`, `pierTnt 3`) | `17.10 m` OK | Thân bê tông ngà `#EAE6DE` gân ngang + sảnh đá-kính giữa 4 trụ `#F0ECE4`; hộp đỉnh đồng-nâu `#5C4638` viền vàng `#D4A34A` kính `#2C4759` + công-xon xiên |
| **D1** *(nhà lớn)* | `(+6.5, −5.0)` | `4.0 × 5.0` | **25.0 m** (`5 × 5.0 m`, `g7uBrickHouse flat brittle`, `pierTnt 2`) | `7.11 m` OK | Đích quét đầu (cách `T` `11.0 m`, `100 %` dải `+X`, góc chạm `66.3°`); đá cát `#D7C8B2`, ô kính đứng cao, mái đua mỏng |
| **D2** *(nhà vừa)* | `(+12.5, −2.5)` | `4.0 × 5.0` | **22.0 m** (`4 × 5.5 m`, `flat brittle`, `pierTnt 2`) | `11.89 m` OK | Đích quét giữa (lệch `+2.5 m z`, `100 %` dải `+X`, góc chạm `52.3°`); cùng ngôn ngữ đá cát `D1` |
| **D3** *(nhà nhỏ)* | `(+18.0, −0.5)` | `4.0 × 5.0` | **18.0 m** (`4 × 4.5 m`, `flat brittle`, `pierTnt 2` + mái hiên trệt) | `17.72 m` *(!)* | Đích vương miện (mép dải `+X` `90 %` `z −3..+2`, góc chạm `38.7°`); sượt thì `+2 TNT` dọn đợt 2 |

- **Trọng tâm hộp đỉnh tĩnh:** `x ∈ [−13.5, −2.0]` → tâm hộp tại `x = −7.75 m`, vẫn nằm trong đế tháp `[−13.5, −6.5]` với biên lề `+1.25 m` tới cạnh `x+` (đứng yên `10 s` vững; nếu vật lý web hơi nghiêng thì hạ `ov 4.5 → 4.0 m` như spec §5.1).

## 3. Kiểm toán `occ45`, Bãi vàng (`U-52`) & Cổng `m6gate` (Lưu ý sớm cho Claude `U-236`)
1. **Chiếu tia `45°` (`pitch = 0.36 rad`, `D = ∞ / 60 / 90 / 130 m`):**
   - **Góc mở `q0 (+X, +Z)`:** `T:x+[0] (−6.5, +1.5)` **lộ 100 %**, `T:x+[1] (−6.5, −7.5)` **lộ 100 %** (tia `z = x − 1` đi qua trước `D1` tại `x = 2.5 < 4.5`), `T:z+[0] (−13.5, +1.5)` **lộ 100 %**, và `D3:x+z+ (+20.0, +2.0)` **lộ 100 %** trên mọi khoảng cách `D`. Hai trụ lời giải mẫu `3 + 3 TNT` chạm ngay từ góc mở không cần xoay camera.
   - **Góc xoay `q1 (−X, +Z)`:** `T:x−[1]` và cả `3` nhà `D1–D3` đều lộ `100 %` (phục vụ bẫy `(b)` khi người chơi xoay ra sau).
2. **Lưu ý #1 — Bãi vàng `U-52` ở góc `D3 (+20.0, +2.0)`:** khoảng cách chính xác tới `Pad (3.0, −3.0)` là `√(17² + 5²) = 17.720 m` (dư `0.020 m` so với trần `17.70 m`, và nếu tính thêm diềm mái/mái hiên `+0.3–0.5 m` có thể lên `~18.0 m`). Theo đúng phương án dự phòng trong spec §4: chỉ cần thu khe `D1–D2` từ `2.0 m → 1.5 m` (kéo `D2` về `x = 12.0` và `D3` về `x = 17.5`, giữ nguyên khe `D2–D3 = 1.5 m` và mọi chiều cao) sẽ đưa `far(D3)` xuống **`17.24 m ≤ 17.70 m`** (còn dư lề `0.46 m` cho diềm mái & mái hiên, đồng thời tăng tỷ lệ quét trúng `D3` ở §5.6!).
3. **Lưu ý #2 — Số từ `dud` theo cổng chữ `≤ 6` từ từ `L37+`:**
   - `ftip`: `"Blast under the heavy top."` → **`5` từ** (`≤ 6`, ĐẠT).
   - `dud` trong phiếu §1: `"Not yet. The top pulls one way!"` → **`7` từ** (`Not / yet. / The / top / pulls / one / way!`, vượt `6` từ đúng `1` từ). Đề xuất rút gọn trước khi xuất JSON sang **`"The heavy top pulls one way!"`** (`6` từ) hoặc **`"Not yet. Watch the heavy top!"`** (`6` từ).
4. **Cổng `U-211`:** `0` cột trần (`gwall.shop` cho `T`, `g7uBrickHouse` cho `D1–D3`).

## 4. Bảng màu & vật liệu (sRGB, tương thích `CityBackdrop.cs` + `Fx.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Thân tháp `T` (`9–54 m`) | Tường thân bê tông + gân ngang | `tx-concrete` | `#EAE6DE` | Ngà sáng sạch, đổ bóng gầm dưới hộp đồng rất rõ |
| 4 trụ góc tầng trệt `T` (`0–9 m`) | Trụ chịu lực `pw 2.0` | `tx-pier` / `tx-concrete` | `#F0ECE4` | Sáng nhẹ hơn tường sảnh đá `#A89E90` để 2 trụ `x+` nổi bật |
| Hộp đỉnh đua hẫng `T` (`54–64 m`) | `xchCrown` (`P.pal` mở rộng §2) | `tx-steel` / `tx-concrete` | `#5C4638` | Đồng-nâu sẫm nặng mắt, tách hẳn xám `L27` |
| Viền đỉnh & công-xon xiên đỡ | Gờ trên/dưới hộp đỉnh + giằng xiên | `tx-steel` | `#D4A34A` | Vàng đồng ấm làm rõ đường đua `+4.5 m` ở `393 px` |
| Kính quan sát & sảnh trệt | Cửa sổ băng, hộp đỉnh, sảnh `gwall` | `WindowGlass` | `#2C4759` | Xanh-xám trầm (không xanh dương sáng `keep`) |
| 3 nhà trưng bày `D1–D3` | Thân đá cát + mái phẳng + mái hiên `D3` | `tx-stone` / `tx-brick` | `#D7C8B2` | Ấm, dịu, tương phản sắc nét với kính `#2C4759` & mái hiên `#5C4638` |

## 5. Lưu ý phối hợp cho builder & skin Unity (`U-236` / `U-237`)
1. **Cho phép `xchCrown` đọc `P.pal` (như spec §2 đã nêu):** giữ mặc định `K27` khi không truyền để `L27.json` khớp byte 100 %, và truyền bảng màu đồng-nâu `#5C4638` + viền vàng `#D4A34A` + kính `#2C4759` cho `L47`.
2. **Làm nổi 2 trụ góc `x+` ở tầng trệt `T`:** giữ tường đá/kính `gwall.shop` lùi nhẹ vào trong (`~0.15–0.25 m`) so với mặt ngoài 4 trụ góc `pw 2.0` để người chơi nhìn góc `q0` nhận diện ngay vị trí đặt `3 + 3 TNT` mà vẫn tuân thủ `0` cột trần `U-211`.
3. **Skin Unity `U-237` (triển khai sau khi `L47.json` PASS vào `ws-unity`):** tô thân `T` ngà sáng `#EAE6DE`, hộp đỉnh đồng-nâu `#5C4638` + viền vàng `#D4A34A` + công-xon xiên trang trí (`0 collider`) dưới gầm đua, 3 nhà `D1–D3` đá cát `#D7C8B2` + kính đứng `WindowGlass` `#2C4759` + mảnh vỡ tách chất liệu (`MatClass.Concrete`/`Metal` cho `T` & `MatClass.Stone` cho `D1–D3`) trong `CityBackdrop.cs` + `Fx.cs`.

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Hình bóng chữ L ngược `64 m` ngà sáng đội hộp đồng-nâu sẫm cực sắc nét; khe thoáng `11 m` giúp 2 trụ `x+` và dãy 3 nhà thấp dần đọc tức thì trong 1 giây |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Hộp quan sát đồng-nâu viền vàng đua `+4.5 m` + cặp công-xon xiên đỡ + bóng gầm đậm + gân ngang/cửa sổ băng thân ngà + sảnh đá-kính giữa 4 trụ góc + 3 nhà trưng bày đá cát ô kính đứng & mái hiên `D3` |
| Tỷ lệ & bố cục quét chéo | **5/5** | Tháp `64 m` (`≥ 60 m` Khu 5) đối xứng tỷ lệ đẹp với bậc thang `25 / 22 / 18 m` xếp chéo trong dải đổ `+X`, 100 % sạch che khuất `occ45` ở `q0` |
| Không phải đồ chơi / hộp xếp | **5/5** | Ngôn ngữ cao ốc nghệ thuật đương đại rõ chất liệu bê tông ngà – đồng – đá cát, khác hẳn `L46`, `L45`, `L27`, `0` cột trần `U-211`, `0` tên thật/logo |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm sau khi Claude dựng, kiểm & chốt `L47.json` trên Unity |
