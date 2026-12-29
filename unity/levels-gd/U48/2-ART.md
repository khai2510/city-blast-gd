# U48 · Steel Exchange (Slot 48 · L48 · KHÓ · KHU 5) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U48/1-GD-SPEC.md` (Khu 5 chặng **bê tông + thép**, bậc **Khó (H)** — đứng ngay sau màn Thường `L47 Crown Tower` và ngay trước màn Nghỉ chốt lô `L49 Spiral Row`; bài học **L6 dồn bom** kết hợp 3 mảnh catalog U-99: **#10 khung giằng thép** ở tháp `A` + **#01 trụ dày dồn bom** ở toà `B` & trụ bê tông `A:x+` + **#06 hai cụm tách rời, chia quỹ bom**; không thẻ mới, không cơ chế mới, `0` nhà xanh bảo vệ, `0` thùng đỏ; **`32 TNT`**, lời giải mẫu **`12 TNT`** gồm **`4 TNT`** ở trụ bê tông đơn `A:x+` + **`4 + 4 TNT`** ở cặp trụ kề `B:z+ [giữa] + [x+]`, chơi 1 đợt mở hình chữ V hoặc tách 2 đợt đều đạt `≥ 95 %`; bỏ 1 cụm chỉ đạt `~30–33 %`).
Bãi vàng §4: tâm `Pad (0, 0)`, bán kính `r = 19.0 m` (`A` `10×10×62 m` tại `(+4.0, −10.0)` → góc xa `(9.0, −15.0)` = **`17.49 m ≤ 17.70 m`** OK; `B` `15×9×58 m` tại `(−8.5, +1.0)` → góc xa `(−16.0, +5.5)` = **`16.92 m ≤ 17.70 m`** OK; khe tách theo `z` giữa `A` (`z ≤ −5.0`) và `B` (`z ≥ −3.5`) = **`1.5 m`**, hai dải đổ `+X` và `+Z` tách rời 100 %).
Tuân thủ **luật `U-211` (`0` cột trần)**: tầng trệt toà `B` (`10 m`) dùng `gwall { shop: ['z+', 'x+'] }` (hàng vòm cửa hàng kính tối lùi sâu giữa `6` trụ bản to `pw 2.6 m` ốp đá gồ ghề); tầng trệt tháp `A` (`8 m`) giữ sảnh kính tối lùi gọn sau khung thép `x−` và `1` trụ bê tông to `x+` như `L38` (không lưới cột trần).
Tuân thủ **khế ước màu `STYLE-GUIDE §0`** (`0` xanh dương bảo vệ trên `A`/`B`, `0` thùng đỏ, `0` tên/chữ/logo công trình thật) và **Gate 10 chống lặp hình** (tách hoàn toàn khỏi tháp đơn đỉnh lệch `L47 Crown Tower` ngay trước, tách khỏi `L38 Braced Tower` thép xanh-xám giằng X 1 tháp, và tạo đối lập tối/sáng giàu kịch tính trước màn Nghỉ xoắn ốc tươi sáng `L49 Spiral Row`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.8 px`, mặt bằng `1 m = 16.0 px`, `5` PNG không trùng byte, mỗi ảnh `≤ 806 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `steel-exchange-concept.png` | Phối cảnh diorama 3/4 nắng sáng (`768×768`, `806 KB`): **quảng trường lát đá trống rộng tách rõ 2 cụm hoàn toàn độc lập** trên bệ tròn (khắc phục dứt điểm lỗi dính khối); bên phải là **tháp `A` `62 m`** thép gunmetal tối `#475569` có **giằng chữ K / chevron lộ ngoài** trên kính khói `#324A5C` + dầm nhấn vàng `#E2A832` gờ sàn + lam đứng bê tông sáng mặt `x+` + tầng trệt khung thép `x−`, sảnh kính lùi và **1 trụ bê tông to đơn độc** ở giữa mặt `x+`; bên trái là **toà giao dịch `B` `58 m`** bê tông cát ấm `#D8C9B0` cửa băng hẹp, gờ mái phẳng đậm, hàng trụ bản to ốp đá thô `#9E8F7A` ôm vòm cửa hàng kính tối lùi sâu; `0` chữ/logo, `0` nhà xanh, `0` thùng đỏ *(lưu ý tỷ lệ concept: ảnh minh hoạ chất kiến trúc song cực, độ tách quảng trường, giằng chữ K và bảng màu PA1; lưới `gx 3 × gz 2` = `6` trụ `B`, khe tách `1.5 m z` và toạ độ chính xác dựng đúng theo `elevation` & `plan` §4)* |
| `steel-exchange-elevation.png` | **Mặt đứng phương án chọn (PA1)** (`1800×1120`, `1 m = 10.8 px`, `329 KB`): mặt đứng song cực nhìn từ góc mở `+X+Z` đặt cụm `B` (`15×58 m`, `6` trụ `pw 2.6 m`, vòm cửa hàng `gwall.shop`) bên trái và cụm `A` (`10×62 m`, giằng chữ K `P.chev`, dầm vàng, khung thép `x−` đinh tán, `1` trụ bê tông `x+`) bên phải qua quảng trường mở; quỹ đạo đổ chữ V ngược chiều (`B → +Z` trái, `A → +X` phải), nhãn callout sạch không cắt nét đứt, nút mục tiêu `4 + 4 TNT` & `4 TNT`, bảng vai trò/kích thước §2–§4, bảng màu `6` sắc sRGB và kiểm toán P2/`occ45`/Gate 10 *(5 PNG duy nhất không nhân bản `-elevation-opt1.png` trùng byte)* |
| `steel-exchange-elevation-opt2.png` | Mặt đứng PA2 (loại P2, `13/20`, `253 KB`): **hai tháp thép tối giống nhau** (giữ nguyên khối §2) — bọc thép + giằng X tối cho cả `B` làm xoá nhòa phân biệt giữa bài toán `#10` (thép kháng bom) và `#01` (cặp trụ bê tông dồn bom), mờ tín hiệu trụ `A:x+` ở `393 px`, và lặp mô-típ giằng X `L38` / tháp đôi `L10, L20, L30` |
| `steel-exchange-elevation-opt3.png` | Mặt đứng PA3 (loại P2, `14/20`, `214 KB`): **nhà kho thép thấp `24 m` + tháp bê tông cao `62 m`** — lệch chiều cao & khối lượng (`~72 %` vs `~28 %`, không đạt chuẩn `45–55 %` §4c và `≥ 60 m` Khu 5), mất hoàn toàn khoảnh khắc wow *"hai tháp mở chữ V"* và làm nhẹ bài chia bom `#06` |
| `steel-exchange-plan.png` | Mặt bằng tỷ lệ `1 m = 16.0 px` khớp **100 % toạ độ §4** (`304 KB`): `Pad (0, 0) r = 19.0 m` & biên an toàn `17.7 m`, `A (+4.0, −10.0)` `10×10 m` (`x−` thép `ftnt 14`, trụ `A:x+` `4T`), `B (−8.5, +1.0)` `15×9 m` (`6` trụ tâm `x = −14.7/−8.5/−2.3`, `z = −2.2/+4.2`, cặp `4T + 4T` ở `z+ [giữa] + [x+]`), khe tách `z = 1.5 m`, hai dải đổ chính `+X` / `+Z` tách rời + dải đổ phụ `B (+X)` qua sân trống, và các tia chiếu `45°` từ `q0 (+X, +Z)` chứng minh lộ `8/8` (`0` che khuất) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Quảng Trường Giao Dịch Song Cực: Tháp Thép Gunmetal `#475569` Giằng Chữ K Kính Khói `#324A5C` Dầm Vàng `#E2A832` (`62 m`) Đối Cực Toà Giao Dịch Bê Tông Cát `#D8C9B0` Trụ Đá Thô Bản To `#9E8F7A` (`58 m`), `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học `#10/#01/#06` | Vật liệu & Khế ước màu | Đọc `393 px` & Gate 10 | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-elevation.png`) · Quảng trường song cực thép K vs bê tông trụ dày** | **2 cao ốc tài chính đối nghịch `62 m` vs `58 m` qua quảng trường mở; tách hẳn `L47` & `L38`** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Hai tháp thép tối giống nhau | Dáng tháp đôi hiện đại nhưng mất hẳn đối cực `#10` vs `#01`, lặp giằng X `L38` & tháp đôi `L10/20/30` | 2 | 3 | 2 | 3 | **13/20** | Loại |
| PA3 (`-opt3.png`) · Kho thép thấp `24 m` + tháp bê tông `62 m` | Tách chất liệu được nhưng lệch khối lượng `72/28`, không đạt `60 m` Khu 5, mất chữ V ngã ngược | 2 | 4 | 3 | 2 | **14/20** | Loại |

**Lý do chọn PA1:**
1. **Nhìn 1 giây hiểu ngay "hai bài toán khác nhau" ở `393 px`:** Tháp `A` tối, mảnh, kính khói, giằng chữ K gunmetal + dầm vàng (`#10`: né khung thép `x−`, dồn `4 TNT` vào **1 trụ bê tông sáng đơn độc** ở `x+`); toà `B` sáng ấm, nặng khối, bê tông cát + `6` trụ đá thô bản to `pw 2.6 m` ôm vòm sâu (`#01`: dồn **`4 + 4 TNT`** vào **cặp trụ kề** trên mặt `z+`). Khoảng quảng trường mở ở giữa báo hiệu rõ hai cụm không đè lên nhau (`#06`: bắt buộc chia quỹ `32 TNT`).
2. **Phân tách tuyệt đối khỏi `L47 Crown Tower` (liền trước), `L38 Braced Tower` (cùng `#10`) và `L45 Glass Keep` (cùng đế `3×2` trụ):**

| Tiêu chí | `L38 Braced Tower` (Khu 4) | `L47 Crown Tower` (Slot 47) | `L48 Steel Exchange` PA1 (Slot 48) |
|---|---|---|---|
| Bố cục & Dáng | `1` tháp giằng X + nhà thấp để đè | `1` tháp mảnh `64 m` đỉnh đồng đua `+4.5 m` + `3` nhà chéo | **`2` tháp song cực `62 m` + `58 m` đứng hai bên quảng trường mở** |
| Bảng màu & Giằng | Thép xanh-xám `#5E6B7D`, giằng **X**, kính xanh đậm | Thân ngà `#EAE6DE`, đỉnh đồng `#5C4638`, đá cát `#D7C8B2` | **A: gunmetal tối `#475569` + giằng K (`P.chev`) + vàng `#E2A832` ↔ B: bê tông cát `#D8C9B0` + trụ đá `#9E8F7A`** |
| Khoảnh khắc wow | Tháp ngã `+X` quét nhà thấp | Quét chéo `26.5 m` + đỉnh đồng lăn qua `D3` | **Hai tháp cao ngã ngược chiều cùng lúc tạo hình chữ V mở ra giữa quảng trường** |

3. **Sạch khế ước màu & `0` shader mới:** Không xanh dương bảo vệ (`keep`), không đỏ tươi (`barrel`), dùng hoàn toàn kho texture có sẵn (`tx-steel`, `tx-concrete`, `tx-pier`, `tx-stone`, `WindowGlass`).

## 2. Kích thước dựng hình (mét) khớp 100 % `U48/1-GD-SPEC.md` (§2 & §4)

| Toà | Tâm `(x, z)` (m) | Mặt bằng `X × Z` (m) | Chiều cao & Kết cấu | Xa tâm `Pad (0,0)` | Vai trò & Vật liệu PA1 |
|---|---|---|---|---|---|
| **A** *(tháp giằng thép)* | `(+4.0, −10.0)` | `10.0 × 10.0` (`x −1..+9, z −15..−5`) | **62.0 m** (`gh 8 + hs 54`, `ns 8`, `pw 2.6`, `ptnt 4`, `ftnt 14`, `g7uBraced + P.pal + P.chev`, sàn chuyển `hp ×4`) | `17.49 m` OK | Khối lượng `~45 %`, ngã `+X` (phải); thép gunmetal `#475569` giằng K + kính khói `#324A5C` + dầm vàng `#E2A832` + mặt `x+` lam bê tông `#CFC7BA` & `1` trụ bê tông `x+` (`(+7.7, −10.0)`) + sảnh kính tối lùi |
| **B** *(toà giao dịch)* | `(−8.5, +1.0)` | `15.0 × 9.0` (`x −16..−1, z −3.5..+5.5`) | **58.0 m** (`gh 10 + hs 48`, `ns 6`, `gx 3 gz 2`, `pw 2.6`, `pierTnt 4`, `g7uPilotis P.band + P.pal + gwall.shop`, `stiff-tip reach 1.1`, `shove 7 + shoveAll`) | `16.92 m` OK | Khối lượng `~55 %`, ngã `+Z` (trái) hoặc `+X` (qua sân); bê tông cát `#D8C9B0` cửa băng hẹp + gờ mái phẳng + `6` trụ đá gồ ghề `#9E8F7A` (`x = −14.7/−8.5/−2.3`, `z = −2.2/+4.2`, nhịp `6.2 m`, khe mặt trụ `3.6 m > 2.9 m` tầm nổ `×4`) + vòm cửa hàng lùi sâu |

- **Khoảng cách tách & Bãi vàng (`U-52`):** khe tách theo `z` giữa `A` (`z ≤ −5.0`) và `B` (`z ≥ −3.5`) = **`1.5 m`**; hai góc xa nhất của thân nhà là `A (9.0, −15.0)` = **`17.493 m`** và `B (−16.0, +5.5)` = **`16.919 m`**, cả hai đều **`≤ 17.70 m`** (còn nằm gọn trong `Pad (0, 0) r = 19.0 m` kể cả khi cộng diềm mái/giằng trang trí web `far = 18.5 m`).
- **Ngưỡng khung hình Plan `1080×1920` (lưu ý §4):** hai tháp cao `62 m + 58 m` đứng hai bên — khi xuất `L48.json` sang Unity nếu mép trên chạm biên `y > 0.90` thì ưu tiên hạ `B` `hs 58 → 55 m` trước theo spec §4, không dời toà ra xa tâm `Pad`.

## 3. Kiểm toán `occ45`, Bãi vàng (`U-52`) & Cổng `m6gate`
1. **Chiếu tia `45°` (`pitch = 0.36 rad`, `D = ∞ / 60 / 90 / 130 m`):**
   - **Góc mở chuẩn `q0 (+X, +Z)` (`U-12a`):** **`8/8` trụ & góc khung thép lộ 100 %** trên mọi khoảng cách `D`! Cụ thể theo kiểm toán mặt tiếp xúc thật:
     - Trụ đơn `A:x+ (+7.7, −10.0)`: lộ **100 %** cả mặt `x+` lẫn mặt `z+`.
     - Đầu khung thép `A:x− (−0.5, −5.0)`: lộ **100 %** nhìn thẳng qua quảng trường trống.
     - Cả `3` trụ mặt tiền `B:z+ [x− / giữa / x+]` (`z = +4.2`): lộ **100 %**.
     - Trụ phụ `B:x+ [z−]` (`−2.3, −2.2`): lộ **100 %** (tia `z = x + 0.1` đi phía trước `A` `z ≤ −5`).
   - **Góc Unity cũ `(−X, +Z)`:** `6/8` (chỉ `A` khuất sau `B`, khớp báo cáo web §9 `A:2 sau B` — không ảnh hưởng góc mở chuẩn `+X+Z`).
   - Toàn bộ `12 TNT` lời giải mẫu (`4` ở `A:x+` + `4 + 4` ở `B:z+ [giữa] + [x+]`) chạm ngay từ góc mở `q0` mà không cần xoay camera.
2. **Kiểm chữ `m6gate.py` (`≤ 6` từ từ `L37+`):**
   - `ftip`: `"Save TNT for both towers."` → **`5` từ** (`≤ 6`, **ĐẠT**).
   - `dud`: `"Not yet. Pile them up!"` → **`5` từ** (`≤ 6`, **ĐẠT**).
3. **Cổng `U-211`:** `0` cột trần (`B` có `gwall.shop` vòm lùi, `A` có sảnh kính tối lùi như `L38`).

## 4. Bảng màu & vật liệu (sRGB, tương thích `CityBackdrop.cs` + `Fx.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Khung thép & giằng chữ K tháp `A` | `g7uBraced` (`P.pal`, `P.chev`, `ftnt 14`) | `tx-steel` | `#475569` | Gunmetal tối hơn hẳn xanh-xám `L38` (`#5E6B7D`); giữ key thép riêng cho `Fx` keng + tia lửa (`#10`) |
| Mặt dựng kính & sảnh lùi tháp `A` | Cửa kính `8` tầng + sảnh `gh 8 m` | `WindowGlass` | `#324A5C` | Kính khói xanh-xám trầm (không xanh dương `keep`) |
| Dầm nhấn gờ sàn tháp `A` | Băng ngang `8` tầng + mép sàn chuyển | `tx-steel` | `#E2A832` | Vàng công trường tạo nhịp đọc cực sắc ở `393 px` |
| Trụ đơn `A:x+` & lam mặt mềm | Trụ `pw 2.6` (`ptnt 4`) + lam dọc `x+` | `tx-concrete` | `#CFC7BA` | Sáng nổi bật hẳn khỏi khung thép gunmetal `x−` để người chơi đọc ngay mục tiêu `4 TNT` |
| Thân & gờ mái toà giao dịch `B` | `g7uPilotis P.band` (`6` tầng `10–58 m`) | `tx-concrete` | `#D8C9B0` | Bê tông cát sáng ấm, cửa băng tối `#334552`, tương phản tối đa với tháp `A` |
| `6` trụ bản to `pw 2.6 m` toà `B` | Trụ `gx 3 gz 2` (`pierTnt 4`) + vòm `gwall` | `tx-pier` / `tx-stone` | `#9E8F7A` | Đá thô gồ ghề bản rộng (`2.6 m` dày hơn hẳn `2.0 m` `L45`), ôm vòm cửa hàng kính tối `#243542` |

## 5. Lưu ý phối hợp cho builder & skin Unity (`U-236` / `U-237`)
1. **Giữ tách bạch key vật liệu thép trên `A` (`#10`):** bảo đảm khối khung thép `x−` & thanh giằng chữ K (`P.chev`) mang key/nhãn vật liệu thép giống `L38` để khi người chơi nổ TNT vào khung thép `A`, `Fx.cs` phát đúng hiệu ứng **tiếng keng + tia lửa thép** (báo tín hiệu trực quan "đốt bom vào thép" mà không cần chữ) trong khi khối bê tông `A:x+` và toà `B` vỡ thành **khối bê tông/đá lớn** (`MatClass.Concrete` / `MatClass.Stone`).
2. **Làm rõ độ dày trụ `pw 2.6 m` & vòm lùi `gwall.shop` của `B`:** tường cửa hàng `gwall.shop` nên lùi nhẹ (`~0.25–0.35 m`) sau mặt ngoài `6` trụ `pw 2.6 m`; khi triển khai skin Unity (`U-237` trong `CityBackdrop.cs`, `0 collider`) sẽ bổ sung **gờ vòm cuốn đá + khung cửa kính tối lùi sâu** giữa các trụ `B`, **đinh tán & gờ dầm vàng `#E2A832` + thanh giằng chữ K** trên tháp `A`, và **băng ốp đá thô** trên `6` trụ `B` để người chơi đọc ngay sức chịu lực `pierTnt 4` bằng mắt.
3. **Sân quảng trường sạch 100 %:** không đặt cây, đèn đường hay đồ trang trí nổi trong khoảng quảng trường giữa `A` và `B` để giữ tầm nhìn `occ45` sạch và đảm bảo mảnh rơi không bị kẹt.

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tương phản tối–sáng và mảnh–dày giữa tháp thép gunmetal-vàng `A` (`62 m`) với khối bê tông cát `B` (`58 m`) qua quảng trường mở giúp đọc ngay "2 cụm, 2 bài toán" trong 1 giây |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Giằng chữ K/chevron lộ ngoài + dầm nhấn vàng gờ sàn + 1 trụ bê tông đơn đối lập khung thép đinh tán trên `A` + hàng `6` trụ đá thô `pw 2.6 m` ôm vòm cửa hàng sâu & gờ mái phẳng đậm trên `B` |
| Tỷ lệ & bố cục song cực `#06` | **5/5** | Cân đối `62 m` (`45 %`) vs `58 m` (`55 %`) tách dải đổ `+X` / `+Z` tạo chữ V mở rộng, `far ≤ 17.49 m ≤ 17.7 m`, `occ45` lộ `8/8` (`100 %`) không cần xoay cam |
| Không phải đồ chơi / hộp xếp | **5/5** | Ngôn ngữ kiến trúc khu tài chính đương đại đối lập chất liệu thép–kính–bê tông–đá thô cực rõ, khác hẳn `L47`, `L38`, `L45`, `0` cột trần `U-211`, `0` tên thật/logo |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm sau khi Claude dựng, kiểm & chốt `L48.json` trên Unity |
