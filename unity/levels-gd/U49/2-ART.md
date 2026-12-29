# U49 · Spiral Row (Slot 49 · L49 · NGHỈ · KHU 5 · CHỐT LÔ L40–L49) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U49/1-GD-SPEC.md` (gồm cập nhật web **§9** `2f381abe` · Khu 5 chặng **bê tông + đá**, bậc **Nghỉ (R)** — màn chốt lô `L40–L49`, đứng ngay sau màn Khó tối-nặng `L48 Steel Exchange`; không thẻ mới, không cơ chế mới, `0` nhà xanh bảo vệ, `0` thùng đỏ; bố cục mặc định §0/§4 **"chong chóng xoáy" 5 toà** = 2 cánh × 2 nhà phố leo cao bất đối xứng `W1 16 m → W2 28 m` và `S1 22 m → S2 36 m` hướng vào **tháp đèn lồng `T 60 m`** ở tâm `(0, 0)`; **`26 TNT`**, lời giải mẫu web §9 **`8/26 TNT`** đợt 1 gồm **`1 TNT`** trụ góc `W1:x+[0]` + **`1 TNT`** trụ góc `S1:z+[0]` + **`3 + 3 TNT`** cặp trụ `x+` của tháp `T`, `W2/S2` `shove 2.5`; hai cánh đổ dồn vào lưng tháp `2–3 s`, tháp `T` ngã **`+X` (sang phải màn hình, dời trọng tâm `+17–19 m`) ra quảng trường trống bên phải tháp (`+X`)** sau cùng `4–5 s`, không ngã chéo, chóp đèn lồng xanh ngọc văng xa nhất; `check.js 49` web **98.3 %**, spread 20 TB **97.7 %** min **91.6 %**).
Bãi vàng §4 / §9: tâm `Pad (0, 0)`, bán kính `r = 19.0 m` (`T` `7.0×7.0×60 m` tại `(0, 0)` → `far = 4.95 m`; `W2` `4.0×4.4×28 m` tại `(−8.0, 0)` & `S2` `4.4×4.0×36 m` tại `(0, −8.0)` → `far = 10.24 m`; `W1` `4.0×4.4×16 m` tại `(−14.5, 0)` & `S1` `4.4×4.0×22 m` tại `(0, −14.5)` → **`farT = 16.65 m` / `far = 16.9 m` web `≤ 17.70 m`** OK; cả `4` khe `W1–W2`, `W2–T`, `S1–S2`, `S2–T` chuẩn **`2.50 m`**).
Tuân thủ **luật `U-211` (`0` cột trần)**: tầng trệt tháp `T` (`gh 9 m`, `gx 2 gz 2`, `pw 2.0 m`, nhịp tâm `5.0 m`) dùng `gwall { shop: ['x+', 'z+'] }` (tường đá + sảnh vòm kính tối kín giữa trụ); cả `4` nhà phố `W1/W2/S1/S2` dùng `g7uBrickHouse flat` có tầng trệt cửa hàng vòm kín + mái hiên (`P.awnX` mặt `x+` ở cánh `W`, mặt `z+` mặc định ở cánh `S`).
Tuân thủ **khế ước màu `STYLE-GUIDE §0`** (`0` xanh dương bảo vệ trên cả `5` toà, `0` thùng đỏ, `0` tên/chữ/logo công trình thật) và **Gate 10 chống lặp hình** (chuyển nhịp hoàn toàn từ 2 khối tối nặng thép–bê tông của `L48 Steel Exchange` sang đại cảnh 5 toà sáng ấm chuyển sắc + chóp ngọc tươi kết lô, đồng thời tách biệt hẳn khỏi 7 gian mái dốc đều nhau của `L46 Night Market`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.8 px`, mặt bằng `1 m = 16.0 px`, `5` PNG không trùng byte, mỗi ảnh `≤ 755 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `spiral-row-concept.png` | Phối cảnh diorama 3/4 nắng sáng (`768×768`, `755 KB`): bệ đá tròn hướng nhìn `q0 (+X, +Z)` mở ra **quảng trường lát gạch rộng trống hoàn toàn** phía trước tháp trung tâm; đúng **`5` toà độc lập có khe hở phố rõ ràng giữa mọi toà** — bên trái cánh `W` leo bậc từ `W1` đất nung `#CE7E5E` (`16 m`) lên `W2` vàng mật ong `#E3B463` (`28 m`), bên phải-sau cánh `S` leo bậc từ `S1` mật ong nhạt `#E8C98A` (`22 m`) lên `S2` đá cát mảnh `#EAD8B7` (`36 m`), chính giữa vươn cao tháp đá vôi sáng `T` `#F2EDE2` (`60 m`) có sảnh vòm kính tối kín (`U-211`) và **chóp đèn lồng 4 cột mái nhọn đồng xanh ngọc `#499488`**, góc sau-trái có bồn hoa thấp `≤ 1.5 m`, `0` cột đèn cao, `0` dây treo, `0` chữ/logo, `0` nhà xanh, `0` thùng đỏ *(lưu ý tỷ lệ concept: ảnh minh hoạ cảm hứng kiến trúc, phân bậc cao, chuyển sắc ấm→sáng và độ tách khe; kích thước/toạ độ chính xác dựng đúng theo `elevation` & `plan` §4)* |
| `spiral-row-elevation.png` | **Mặt đứng phương án chọn (PA1)** (`1800×1120`, `1 m = 10.8 px`, `321 KB`): mặt đứng trải phẳng hai cánh hội tụ vào tâm (`W1 16 m → W2 28 m → T 60 m ← S2 36 m ← S1 22 m`) đúng tỷ lệ `1 m = 10.8 px` cả chiều ngang (khe `2.5 m`) lẫn chiều cao (`51 m` thân + `9 m` chóp đèn lồng ngọc `P.lant`, trệt `9 m`), quỹ đạo domino thấp→cao vào lưng `T` (`W2/S2` `shove 2.5`), nhãn mục tiêu đỏ khớp **§9 (`8/26 TNT`: `1 TNT W1:x+[0]`, `3+3 TNT cặp T:x+`, `1 TNT S1:z+[0]`)**, chú thích tháp `T` ngã **`+X`** ra quảng trường trống bên phải (`0` ngã chéo), hộp callout sạch `0` nét đứt cắt chữ, bảng vai trò/kích thước §2–§4–§9, bảng màu `6` sắc sRGB và kiểm toán P2/`occ45`/Gate 10 *(5 PNG duy nhất không nhân bản `-elevation-opt1.png` trùng byte)* |
| `spiral-row-elevation-opt2.png` | Mặt đứng PA2 (loại P2, `13/20`, `154 KB`): **xoắn ốc bê tông xám đơn sắc** (giữ nguyên 5 khối §4) — cả 5 toà đồng tông xám lạnh khiến các khối dính liền thành một mảng ở `393 px`, không nhận ra ngay nhà thấp nhất `W1`, trùng không khí tối nặng của `L48 Steel Exchange` ngay trước và mất chóp đèn lồng xanh ngọc |
| `spiral-row-elevation-opt3.png` | Mặt đứng PA3 (loại P2, `14/20`, `150 KB`): **vòng 4 nhà phố cao bằng nhau (`24 m × 4`) mái dốc ngói than** quanh tháp `60 m` — đường chân trời phẳng ngang làm mất chiều xoáy leo cao (`16/22/28/36 m`), lặp trực diện dáng mái dốc đều nhau của `L46 Night Market` (vi phạm Gate 10) và trái câu gợi ý `ftip` *"Start from the smallest house."* |
| `spiral-row-plan.png` | Mặt bằng tỷ lệ `1 m = 16.0 px` khớp **100 % toạ độ §4 & số web §9** (`352 KB`): `Pad (0, 0) r = 19.0 m` & biên an toàn `17.7 m`, `T (0, 0)` `7×7 m` (`4` trụ `pw 2.0 m` tại `(±2.5, ±2.5)` + **cặp `3T + 3T` trên mặt `x+`** tại `(+2.5, +2.5)` & `(+2.5, −2.5)`), `W1 (−14.5, 0)` & `W2 (−8.0, 0)` (`4.0×4.4 m`, mái hiên `P.awnX`, nút `1T` ở `(−12.5, +1.8)`), `S1 (0, −14.5)` & `S2 (0, −8.0)` (`4.4×4.0 m`, mái hiên `z+`, nút `1T` ở `(+1.8, −12.5)` `[0]`), `4` khe `2.5 m`, **vùng đổ `+X` của tháp `T` (dời trọng tâm `+17–19 m`) ra quảng trường trống bên phải tháp (`+X`)** (giữ trống luôn khoảng `+X+Z` cho cặp `z+`), bồn hoa thấp `(−10, −10)` `kd`, và `5` tia chiếu `45°` từ `q0 (+X, +Z)` chứng minh lộ `7/7` (`100 %`, gồm trọn `4/4` vị trí đặt `8 TNT` lời giải §9) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Chong Chóng Xoáy Bậc Thang Chuyển Sắc Ấm→Sáng `16 / 22 / 28 / 36 m` & Tháp Đèn Lồng Đá Vôi `#F2EDE2` Chóp Đồng Ngọc `#499488` `60 m`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Đọc bậc xoắn & điểm mồi | Vật liệu & Khế ước màu | Đọc `393 px` & Gate 10 | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-elevation.png`) · Phố xoắn bậc thang chuyển sắc + tháp đèn lồng ngọc** | **5 toà sáng ấm leo bậc bất đối xứng quanh tháp đèn lồng `60 m`, kết lô Khu 5 tươi rực** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Xoắn ốc bê tông xám đơn sắc | Đúng khối 5 toà §4 nhưng mặt đứng xám tẻ nhạt, mất chóp ngọc | 2 | 3 | 2 | 3 | **13/20** | Loại |
| PA3 (`-opt3.png`) · 4 nhà cao bằng nhau (`24 m × 4`) mái dốc | Có màu ấm & chóp ngọc nhưng mất hoàn toàn bậc leo xoắn ốc, lặp mái dốc `L46` | 2 | 4 | 2 | 3 | **14/20** | Loại |

**Lý do chọn PA1:**
1. **Dẫn mắt tức thì ở `393 px` không cần lời giải thích:** Cả chiều cao (`16 → 22 → 28 → 36 → 60 m`) lẫn độ sáng sắc tường (`#CE7E5E` đất nung → `#E3B463` mật ong → `#E8C98A` mật ong nhạt → `#EAD8B7` cát → `#F2EDE2` đá vôi sáng) đều tăng dần vào tâm. Người chơi lập tức thấy `W1` thấp nhất, ấm nhất ở góc xa bên trái, lần theo vòng xoáy lên tháp đèn lồng chóp xanh ngọc `60 m` và nhận ra ngay ý tưởng đẩy từ ngoài vào tâm!
2. **Phân tách tuyệt đối khỏi `L48 Steel Exchange` (liền trước) và `L46 Night Market` (cùng Khu 5, 2 cánh chữ L):**

| Tiêu chí | `L46 Night Market` (Slot 46 · Nghỉ) | `L48 Steel Exchange` (Slot 48 · Khó) | `L49 Spiral Row` PA1 (Slot 49 · Nghỉ kết lô) |
|---|---|---|---|
| Bố cục & Dáng | `7` gian phố **mái dốc ngói than** cao đều `20–26 m` xếp chữ L đối xứng | **`2` tháp song cực `62 m` + `58 m`** đối lập tối/sáng ngã chữ V ngược hướng | **`5` toà leo bậc bất đối xứng `16/22/28/36 m` mái bằng + tháp đèn lồng `60 m` ở tâm** |
| Bảng màu chủ đạo | Vữa kem, gỗ trầm, ngói than, đèn lồng hổ phách | Gunmetal tối `#475569` + vàng `#E2A832` ↔ bê tông cát `#D8C9B0` | **Chuyển sắc ấm→sáng `#CE7E5E → #E3B463 → #E8C98A → #EAD8B7 → #F2EDE2` + chóp ngọc `#499488`** |
| Nhịp chuỗi & Wow | Chuỗi cao→thấp chạy dọc 2 cánh `26→20 m` | Hai khối nặng ngã tách rời không chạm nhau | **Chuỗi thấp→cao từ 2 cánh dồn vào lưng tháp `T`; tháp đổ `+X` (sang phải) ra quảng trường trống sau cùng** |

3. **Sạch khế ước màu & `0` shader mới:** Không xanh dương bảo vệ (`keep`), không thùng đỏ (`barrel`), dùng hoàn toàn kho texture có sẵn (`tx-concrete`, `tx-stone`, `tx-brick`, `WindowGlass`) cùng decor `P.lant` + `P.awnX` theo đúng §2.

## 2. Kích thước dựng hình (mét) khớp 100 % `U49/1-GD-SPEC.md` (§2, §4 & §9)

| Toà | Tâm `(x, z)` (m) | Mặt bằng `X × Z` (m) | Chiều cao & Kết cấu | Xa tâm `Pad (0,0)` | Vai trò & Vật liệu PA1 |
|---|---|---|---|---|---|
| **T** *(tháp đèn lồng)* | `(0.0, 0.0)` | `7.0 × 7.0` (`x −3.5..+3.5, z −3.5..+3.5`) | **60.0 m** (thân `51 m` gồm `gh 9 m` + chóp đèn lồng `9 m`, `gx 2 gz 2`, `pw 2.0 m`, nhịp tâm `5.0 m`, `g7uPilotis P.band + P.pal + P.lant`, `gwall { shop: ['x+', 'z+'] }`, `stiff-tip reach 1.25 pierTnt 3 shove 3 shoveAll`) | `4.95 m` OK | Khối lượng `50 %`, đánh **cặp trụ `x+` (`3 + 3 TNT`)** (1 trụ góc đứng `7 %`), nghiêng chậm rồi ngã **`+X` (sang phải màn hình, dời trọng tâm `+17–19 m`) ra quảng trường trống `+X`** sau cùng (`4–5 s`); đá vôi sáng `#F2EDE2` gân ngang + cửa sổ băng + chóp 4 cột mái nhọn xanh ngọc `#499488` |
| **W1** *(nhà phố trái-ngoài)* | `(−14.5, 0.0)` | `4.0 × 4.4` (`x −16.5..−12.5, z −2.2..+2.2`) | **16.0 m** (`g7uBrickHouse flat`, `fh 4.0, ns 4`, `P.awnX`, `weak-tip pierTnt 1 shove 1.5`) | `16.65 m` OK | Điểm mồi cánh trái (`1 TNT` góc `x+ [0]`, khối lượng `8 %`), thấp nhất & ấm nhất; đất nung `#CE7E5E`, mái bằng có lan can, tầng trệt cửa hàng vòm + mái hiên `x+` |
| **W2** *(nhà phố trái-trong)* | `(−8.0, 0.0)` | `4.0 × 4.4` (`x −10.0..−6.0, z −2.2..+2.2`) | **28.0 m** (`g7uBrickHouse flat`, `fh 4.67, ns 6`, `P.awnX`, `weak-tip pierTnt 1 shove 2.5` theo §9) | `10.24 m` OK | Mắt xích trong cánh trái (khối lượng `14 %`, đón `W1` chạm ở `~15.8 m`, đẩy lưng `x−` của `T`); vàng mật ong `#E3B463`, mái bằng lan can + vòm shop `P.awnX` |
| **S1** *(nhà phố sau-ngoài)* | `(0.0, −14.5)` | `4.4 × 4.0` (`x −2.2..+2.2, z −16.5..−12.5`) | **22.0 m** (`g7uBrickHouse flat`, `fh 4.4, ns 5`, mái hiên `z+`, `weak-tip pierTnt 1 shove 1.5`) | `16.65 m` OK | Điểm mồi cánh sau (`1 TNT` góc `z+ [0]` tại `x+`, khối lượng `11 %`); mật ong nhạt / cát ấm `#E8C98A`, mái bằng lan can + vòm shop `z+` |
| **S2** *(nhà phố sau-trong)* | `(0.0, −8.0)` | `4.4 × 4.0` (`x −2.2..+2.2, z −10.0..−6.0`) | **36.0 m** (`g7uBrickHouse flat`, `fh 4.5, ns 8`, mái hiên `z+`, `weak-tip pierTnt 1 shove 2.5` theo §9) | `10.24 m` OK | Mắt xích cao nhất trong 4 nhà (khối lượng `18 %`, đón `S1`, đẩy lưng `z−` của `T`); đá cát `#EAD8B7` + gờ đá vôi sáng, mái bằng lan can + vòm shop `z+` *(lưu ý §7 #1: kiểm đứng yên 8 s vì mảnh `4 × 36 m`)* |

- **Khoảng cách khe & Bãi vàng (`U-52`):** cả `4` khe `W1–W2`, `W2–T`, `S1–S2`, `S2–T` đều bằng **`2.50 m`**; góc xa tâm nhất là `W1 (−16.5, ±2.2)` và `S1 (±2.2, −16.5)` = **`16.646 m ≤ 17.70 m`** (dư biên `1.05 m` trong vòng an toàn và `2.35 m` trong `Pad (0, 0) r = 19.0 m`).
- **Ghi chú phương án chờ Lead (§0 & §8):** bản vẽ này chốt theo phương án mặc định **5 toà / 2 mồi** của `U49/1-GD-SPEC.md` §0 & §4. Nếu Lead chọn phương án `(b)` (thêm 2 nhà đuôi `12 m` ở `(−10, −10)` và `(−3, −13)`), giữ nguyên bảng màu chuyển sắc PA1 (hai nhà đuôi dùng tông đất nung trầm `#B96B4F` để tiếp tục dải ấm→sáng) và cập nhật lại `plan`/`elevation`.

## 3. Kiểm toán `occ45`, Bãi vàng (`U-52`) & Cổng `m6gate`
1. **Chiếu tia `45°` (`pitch = 0.36 rad`, `D = ∞ / 60 / 90 / 130 m`):**
   - **Góc mở chuẩn `q0 (+X, +Z)` (`U-12a`):** **`7/7` trụ lời giải & trụ phụ lộ 100 %** trên mọi khoảng cách `D`! Cụ thể:
     - `W1:x+[0]` `(−12.5, +1.8)`: tia `(+1, +1)` đi qua mép trái `W2` (`x = −10.0`) tại `z = +4.3 > +2.2` → **LỘ 100 %**.
     - `S1:z+[0]` `(+1.8, −12.5)`: đối xứng, đi qua mép sau `S2` (`z = −10.0`) tại `x = +4.3 > +2.2` → **LỘ 100 %**.
     - `W2:x+[0]` `(−6.0, +1.8)` & `S2:z+[0]` `(+1.8, −6.0)`: **LỘ 100 %**.
     - `3` trụ mặt tiền/cạnh của `T` (gồm trọn **cặp trụ `x+`** mặt ngoài `(+3.5, +2.5)` & `(+3.5, −2.5)` của lời giải `3 + 3 TNT`, cộng thêm trụ `z+` `(−2.5, +3.5)`): quay thẳng ra quảng trường trống → **LỘ 100 %**.
   - **Góc Unity cũ `(−X, +Z)`:** `5/7` (`S1`/`S2` khuất sau `W2`/`T` — không ảnh hưởng góc mở chuẩn web/Unity `+X+Z`).
   - Toàn bộ **`8/26 TNT` lời giải mẫu §9** (`1` ở `W1:x+[0]` + `1` ở `S1:z+[0]` + `3 + 3` ở cặp trụ `T:x+`) chạm trực tiếp từ góc mở `q0` mà không cần xoay camera — đúng chất màn Nghỉ kết lô.
2. **Kiểm chữ `m6gate.py` (`≤ 6` từ từ `L37+`):**
   - `ftip`: `"Start from the smallest house."` → **`5` từ** (`≤ 6`, **ĐẠT**).
   - `dud`: `"Let them knock each other!"` → **`5` từ** (`≤ 6`, **ĐẠT**).
3. **Cổng `U-211`:** `0` cột trần (`T` có `gwall.shop` kín giữa `4` trụ `pw 2.0 m`; `W1/W2/S1/S2` là `g7uBrickHouse flat` cửa hàng vòm kín).

## 4. Bảng màu & vật liệu (sRGB, tương thích `CityBackdrop.cs` + `Fx.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Nhà phố `W1` (`16 m`) | `g7uBrickHouse flat` (`ns 4`, `P.awnX`) | `tx-brick` / `tx-stone` | `#CE7E5E` | Đất nung ấm nhất — neo mắt người chơi vào điểm mồi trái |
| Nhà phố `W2` (`28 m`) | `g7uBrickHouse flat` (`ns 6`, `P.awnX`) | `tx-stone` | `#E3B463` | Vàng mật ong rực sáng, nâng bậc rõ khỏi `W1` |
| Nhà phố `S1` (`22 m`) | `g7uBrickHouse flat` (`ns 5`, `z+`) | `tx-stone` | `#E8C98A` | Mật ong nhạt / cát ấm, kết nối nhịp xoáy giữa `W1` (`16 m`) và `W2` (`28 m`) |
| Nhà phố `S2` (`36 m`) | `g7uBrickHouse flat` (`ns 8`, `z+`) | `tx-stone` | `#EAD8B7` | Đá cát sáng + gờ đá vôi ngang tạo chuyển tiếp mượt vào `T` |
| Tháp tâm `T` (`51 m` thân) | `g7uPilotis P.band + P.pal + gwall.shop` | `tx-concrete` | `#F2EDE2` | Đá vôi sáng nhất toàn màn + gân ngang `#C7BFB0` + cửa sổ băng `#314654` |
| Chóp đèn lồng `T` (`+9 m`) | Decor `P.lant` (`4` cột + mái nhọn) | `tx-steel` / `tx-stone` | `#499488` | Đồng xanh ngọc patin (khác hẳn xanh dương `keep` `#2F56C4`), văng xa nhất khi sập |

## 5. Lưu ý phối hợp cho builder & skin Unity (`U-236` / `U-237`)
1. **Giữ sắc chuyển mượt & tách rõ `P.lant` trên tháp `T`:** khi builder thêm `P.lant` cho `g7uPilotis` (không truyền thì giữ nguyên `L29/L41/L48` khớp byte), nên gán key/màu đồng xanh ngọc `#499488` (gắn cùng khối mái đỉnh `T`, `0 collider` hoặc khối đỉnh nhẹ theo spec) để khi `T` đổ cuối cùng, chóp đèn lồng xanh ngọc nổi bật hẳn trên nền đá vôi sáng khi văng ra quảng trường.
2. **Định hướng mái hiên 2 cánh:** cánh `W` (`W1`, `W2`) dùng `P.awnX` trên mặt `x+` hướng theo chiều chuỗi vào `T`; cánh `S` (`S1`, `S2`) dùng mái hiên `z+` mặc định — khi làm skin Unity (`U-237` trong `CityBackdrop.cs`, `0 collider`) sẽ nhấn sắc mái hiên ấm (`#B85C3A` cánh `W`, `#5E7F6E` cánh `S`) + gờ đá vôi phân tầng + lan can mái bằng gọn nhẹ.
3. **Quảng trường `+X` & `+X+Z` trống tuyệt đối (lưu ý §9):** tháp `T` ngã **`+X`** (dời trọng tâm `+17–19 m`) sang phải màn hình (và có thể ngã `+Z` nếu người chơi đánh cặp `z+`), nên toàn bộ quảng trường phía **`+X`** và **`+X+Z`** phải để trống sạch; mọi trang trí nền ngoài bãi (bồn hoa, ghế đá, hàng cây thấp ở góc sau-trái `(−10, −10)` và dọc mép ngoài) giữ chiều cao `kd ≤ 1.5 m`, **0 cột đèn cao, 0 dây treo ngang** trong vùng đổ của tháp `T`.
4. **Rủi ro khung hình Plan `1080×1920` (§7 #4):** `W1`/`S1` ở `±14.5 m` (mép ngoài `16.5 m`) kết hợp tháp `T` cao `60 m` — khi xuất `L49.json` cần kiểm kỹ cả mép trên chóp đèn lồng (`y ≤ 0.90`) lẫn mép trái/phải của `W1`/`S1` (`x 0.05–0.95`).

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Bậc cao leo xoắn `16 / 22 / 28 / 36 / 60 m` đi kèm chuyển sắc ấm→sáng và chóp ngọc `#499488` giúp nhận ra ngay điểm mồi `W1`/`S1` và tâm `T` trong 1 giây |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Chóp đèn lồng 4 cột mái nhọn đồng xanh ngọc + thân đá vôi gân ngang cửa sổ băng + sảnh vòm kính tối `U-211` + `4` nhà phố mái bằng lan can chuyển sắc có vòm shop & mái hiên `P.awnX`/`z+` |
| Tỷ lệ & bố cục xoáy §4 | **5/5** | Hai cánh bất đối xứng `16/28` vs `22/36` hội tụ vào tháp `60 m` qua `4` khe `2.5 m`, `far = 16.65 m ≤ 17.7 m`, `occ45` lộ `7/7` (`100 %`), quảng trường đón tháp rộng thoáng |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc quảng trường phố cổ Địa Trung Hải–đương đại giàu nhịp độ và sắc ấm tươi sáng, đối lập hoàn toàn `L48` (tối nặng) và `L46` (mái dốc đều), `0` cột trần `U-211`, `0` tên thật/logo |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm sau khi Claude dựng, kiểm & chốt `L49.json` trên Unity |
