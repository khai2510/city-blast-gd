# U46 · Night Market (Slot 46 · L46 · NGHỈ · KHU 5) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U46/1-GD-SPEC.md` (**bản dựng web §4c — 7 gian `C0 + B1–B3 + L1–L3`, khe `3.0 m`**, bậc **Nghỉ (R)**, Khu 5 chặng **bê tông + thép** — ngoại lệ chiều cao `15–26 m` theo README vì là màn Nghỉ *"phá đã tay"*, ngay sau Khó `L45 Glass Keep` và trước Thường `L47 Crown Tower`; không bài học, không thẻ mới, không cơ chế mới, `0` nhà xanh bảo vệ, `0` thùng nổ; `26 TNT`, lời giải mẫu **`4 TNT`** trong `1` đợt đặt tại 4 trụ góc gần camera `[0]` của `C0:x+`, `L1:z+`, `B2:x+`, `L2:z+` đạt `95.7 %` trên web, spread-20 TB `95.9 %`, min `88.7 %`, `19/20 ≥ 90 %`).
Bãi vàng §4c: tâm `(0, 0)`, bán kính `r = 19 m` (`C0` `4.4×4.4 m` tại `(−9.2, −9.2)` → `16.12 m`; `B1/L1` `4.0×4.4 / 4.4×4.0 m` tại `(−2.0, −9.0) / (−9.0, −2.0)` → `11.89 m`; `B2/L2` tại `(+5.0, −8.6) / (−8.6, +5.0)` → `12.87 m`; `B3/L3` tại `(+12.0, −7.8) / (−7.8, +12.0)` → **`17.20 m`**; tính cả diềm/mái hiên web `far = 17.5 m ≤ 17.7 m` — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211` (`0` cột trần)**: cả `7/7` gian phố dùng `g7uBrickHouse` đặt trên đất với tường tầng trệt quầy hàng đầy đủ + mái hiên `P.awn` (`z+` trên `C0`, `B1–B3`) & `P.awnX` (`x+` trên `C0`, `L1–L3`), không dùng cột trần.
Tuân thủ **khế ước màu `STYLE-GUIDE §0`** (**0** nhà/mái xanh dương bảo vệ, **0** thùng nổ đỏ, **0** tên thật/chữ biển hiệu/logo) và **Gate 10 chống lặp hình** (chuyển nhịp ấm áp hoàn toàn sau tháp kính bạc–bạch kim lạnh `64 m` `L45 Glass Keep`, khác hẳn lưới vuông `3×3` mái bằng của `L39 Block Party`, và mở đà cho tháp đơn đỉnh lệch đồng–nâu `64 m` `L47 Crown Tower`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 16.0 px`, mặt bằng `1 m = 14.0 px`, `5` PNG không trùng byte, mỗi ảnh `≤ 856 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `night-market-concept.png` | Phối cảnh diorama 3/4 nắng ấm (`768×768`, `856 KB`): cụm `7` gian phố chợ đêm mái dốc ngói than `#4E5563` uốn thành vòng cung chữ L ôm quanh quảng trường đá lát mở về phía camera — gian góc `C0` vữa kem + khung gỗ trầm có mái hiên cả 2 mặt tiền, hai cánh đối xứng xen kẽ gạch đất `#B5614A` / vữa kem `#EFE3CE` / vàng cát `#E1BC82`, mái hiên đa sắc, dải đèn lồng hổ phách `#F5B83D` ấm dưới mái hiên & dưới diềm mái, bồn đài thấp `≤ 1.5 m` & 2 xe đẩy gỗ nhỏ ở lòng sân thoáng; `0` chữ/logo, `0` nhà xanh, `0` thùng đỏ *(lưu ý tỷ lệ concept: ảnh minh hoạ chất kiến trúc, bảng màu và bố cục vòng cung `7` gian; khe chuẩn `3.0 m` giữa từng gian và chiều cao chính xác `C0 24.5 m / B1,L1 26.0 m / B2,L2 23.0 m / B3,L3 20.0 m` dựng theo `elevation` & `plan` §4c)* |
| `night-market-elevation.png` | **Mặt đứng phương án chọn (PA1)** (`1800×1120`, mặt đứng chính `1 m = 16.0 px`, `461 KB`): mặt đứng cánh sau `C0 → B1 → B2 → B3` (chiếu trục `X`, nhìn từ `+Z` quảng trường) đúng tỷ lệ chiều cao `24.5 / 26.0 / 23.0 / 20.0 m` & khe `3.0 m` + mũi tên domino Nhánh 1 (`+X`), khung phụ mặt đứng cánh trái `C0 → L1 → L2 → L3` (`1 m = 8.0 px`, mặt tiền `+X` có mái hiên `P.awnX`) + Nhánh 2 (`+Z`), bảng vai trò/vật liệu, bảng màu sRGB `8` sắc và tổng hợp thông số web check §4c *(không nhân bản thêm `-elevation-opt1.png` trùng byte theo góp ý `test-20261230-0352.md` §4)* |
| `night-market-elevation-opt2.png` | Mặt đứng PA2 (không chọn P2, `13/20`, `241 KB`): khu ẩm thực **container xếp chồng mái bằng** — trùng lặp hình bóng hộp mái bằng với `L39 Block Party`, dễ mang cảm giác hộp đồ chơi (`RULES §4`), thiếu mái dốc ngói nặng đẩy domino qua khe `3.0 m`, và lặp chất thép công nghiệp lạnh ngay sau `L45` |
| `night-market-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2, `14/20`, `236 KB`): chợ **vữa trắng đơn sắc** mái xám nhạt — ít tương phản giữa 7 gian ở `393 px` làm mờ khe `3.0 m` & sóng domino hai nhánh, dễ chìm vào nền trời sáng và đánh mất hồn lễ hội ấm áp của thẻ màn |
| `night-market-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` khớp **100 % toạ độ §4c** (`455 KB`): `7` gian vòng cung (`C0`, `B1–B3`, `L1–L3`), bãi vàng `Pad (0, 0) r = 19 m` & biên `17.7 m`, khe `3.0 m`, dải mái hiên `P.awn` (`z+`) & `P.awnX` (`x+`), `4` ô đỏ `1T` tại trụ góc `[0]` lời giải mẫu (`C0:x+`, `L1:z+`, `B2:x+`, `L2:z+`), hai mũi tên domino `+X` / `+Z`, hướng sai đổ ra sân trống và tia nhìn camera mở `45°` chứng minh `7/7` trụ góc lộ 100 % |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Quảng Trường Chợ Đêm Vòng Cung 7 Gian Mái Dốc Ngói Than `#4E5563` + 3 Sắc Tường Ấm Xen Kẽ `#EFE3CE / #B5614A / #E1BC82` + Gỗ Trầm `#6E4932` + Đèn Lồng Hổ Phách `#F5B83D`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ & nhịp vòng cung | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-elevation.png`) · Chợ đêm vòng cung mái dốc đèn lồng** | **7 gian tách bạch ở `393 px` qua khe `3.0 m` & 3 sắc tường ấm xen kẽ; mái dốc ngói than nặng đẩy domino đẹp; đổi nhịp ấm áp sau `L45` kính lạnh; khác hẳn mái bằng `L39`** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA3 (`-opt3.png`) · Chợ vữa trắng đơn sắc mái xám nhạt | Đúng dáng phố mái dốc nhưng các gian đồng màu nhạt dễ dính khối ở `393 px`, khó đọc sóng domino và thiếu không khí chợ đêm đèn lồng | 4 | 3 | 4 | 3 | **14/20** | So sánh |
| PA2 (`-opt2.png`) · Khu ẩm thực container xếp chồng mái bằng | Lặp dáng hộp mái bằng của `L39 Block Party` & cảm giác khối đồ chơi (`RULES §4`), mất trọng lượng mái ngói dốc và lặp chất thép lạnh sau `L45` | 3 | 4 | 3 | 3 | **13/20** | Không chọn |

**Lý do chọn PA1:**
1. **Phân tách tuyệt đối khỏi `L39 Block Party` (Gate 10) và `L45 Glass Keep`:**

| Tiêu chí | `L39 Block Party` (Nghỉ) | `L45 Glass Keep` (Khó) | `L46 Night Market` PA1 (Nghỉ) |
|---|---|---|---|
| Bố cục | Lưới vuông `3×3`, 3 dãy song song | 1 tháp đơn `64 m` + `A/B` + nhà xanh `K` | **Vòng cung chữ L bo nhẹ (`7` gian, 2 nhánh) ôm quảng trường trống** |
| Dáng mái | Mái bằng chữ nhật | Đỉnh vát kính bạch kim | **Mái dốc ngói than nặng (`4.0–4.5 m`) răng cưa rõ nét** |
| Bảng màu | 9 sắc gạch ban ngày | Kính bạc–ngọc lam lạnh + bạch kim | **3 sắc tường ấm (vữa kem / gạch đất / vàng cát) + gỗ trầm + đèn lồng hổ phách** |
| Tầm nhìn `q0` | Các dãy trước che dãy sau (`11/48` trụ khuất) | Khó chọn cặp trụ tránh `K` | **Quảng trường mở về camera → `7/7` trụ góc `x+z+` lộ `100 %`** |

2. **Khớp 100 % vật lý đã kiểm chứng trên web (`§4c` — 7 gian khe `3.0 m`):** Mái dốc ngói thật (`g7uBrickHouse`, `!flat`) nâng khối lượng đỉnh giúp từng gian vượt gọn khe `3.0 m` mà không bị vỡ tại chỗ như thử nghiệm 9 gian khe hẹp; ba sắc tường xen kẽ + khung gỗ trầm giúp mắt người chơi đếm ngay 7 mắt xích và tận hưởng trọn khoảnh khắc 2 làn sóng domino chạy song song ra 2 mũi cung trong `≤ 3 s`.
3. **Không cần thêm shader/ánh sáng đêm mới:** Không khí *"chợ đêm"* được truyền tải trọn vẹn bằng tương phản ấm–trầm của tường vữa/gạch đất, mái ngói than, ô cửa sáng vàng và dải đèn lồng hổ phách `kd` trên nền ánh sáng `CityBackdrop` chuẩn hiện có (`0` đổi shader, `0` giảm fps).

## 2. Kích thước dựng hình (mét) khớp 100 % `U46/1-GD-SPEC.md §4c` (7 gian)

| Toà | Tâm `(x, z)` (m) | Mặt bằng `X × Z` (m) | Tầng × `fh` + mái | Tổng cao | Xa tâm `Pad (0,0)` | Mái hiên (`P.awn` / `P.awnX`) & Màu PA1 |
|---|---|---|---|---|---|---|
| **C0** *(đỉnh cung)* | `(−9.2, −9.2)` | `4.4 × 4.4` | `4 × 5.0 + 4.5` | **24.5 m** | `16.12 m` ✓ | Mái hiên **2 mặt (`z+` & `x+`)** xanh rừng `#2F6E56`; tường **vữa kem `#EFE3CE`** + gỗ trầm `#6E4932` + mái ngói than `4.5 m` *(gian góc rộng mái cao)* |
| **B1** *(cánh sau)* | `(−2.0, −9.0)` | `4.0 × 4.4` | `4 × 5.5 + 4.0` | **26.0 m** | `11.89 m` ✓ | Mái hiên **`z+`** cam đất `#C46A34`; tường **gạch đất `#B5614A`** + gỗ trầm + ngói than `4.0 m` *(cao nhất cánh sau)* |
| **B2** *(cánh sau)* | `(+5.0, −8.6)` | `4.0 × 4.4` | `4 × 4.75 + 4.0` | **23.0 m** | `12.87 m` ✓ | Mái hiên **`z+`** đỏ đất `#A6463B`; tường **vữa kem `#EFE3CE`** + gỗ trầm + ngói than `4.0 m` |
| **B3** *(mũi sau)* | `(+12.0, −7.8)` | `4.0 × 4.4` | `4 × 4.0 + 4.0` | **20.0 m** | `17.20 m` ✓ | Mái hiên **`z+`** xanh ô-liu `#3E7058`; tường **vàng cát `#E1BC82`** + gỗ trầm + ngói than `4.0 m` |
| **L1** *(cánh trái)* | `(−9.0, −2.0)` | `4.4 × 4.0` | `4 × 5.5 + 4.0` | **26.0 m** | `11.89 m` ✓ | Mái hiên **`x+` (`P.awnX`)** cam đất `#C46A34`; tường **gạch đất `#B5614A`** + gỗ trầm + ngói than `4.0 m` *(cao nhất cánh trái)* |
| **L2** *(cánh trái)* | `(−8.6, +5.0)` | `4.4 × 4.0` | `4 × 4.75 + 4.0` | **23.0 m** | `12.87 m` ✓ | Mái hiên **`x+` (`P.awnX`)** đỏ đất `#A6463B`; tường **vữa kem `#EFE3CE`** + gỗ trầm + ngói than `4.0 m` |
| **L3** *(mũi trái)* | `(−7.8, +12.0)` | `4.4 × 4.0` | `4 × 4.0 + 4.0` | **20.0 m** | `17.20 m` ✓ | Mái hiên **`x+` (`P.awnX`)** xanh ô-liu `#3E7058`; tường **vàng cát `#E1BC82`** + gỗ trầm + ngói than `4.0 m` |

- **Khe chuẩn giữa mọi gian kề:** đúng **`3.00 m`** trên cả hai cánh (`C0–B1`, `B1–B2`, `B2–B3` và đối xứng `C0–L1`, `L1–L2`, `L2–L3`).
- **Độ cong vòng cung vào trong:** `+0.20 m / +0.40 m / +0.80 m` (tổng lệch ngang `1.40 m`, nhỏ hơn dung sai chạm `2.0 m` → góc `45°` đọc như vòng cung mượt nhưng va chạm domino vẫn thẳng trục `+X` và `+Z`).
- **Quảng trường trung tâm & viền pad (`0` vật lý):** lòng sân lát đá sáng thoáng, bồn/đài trang trí thấp `≤ 1.5 m`; xe đẩy hàng rong, ghế gỗ, dây đèn viền đặt **ngoài mép pad phía camera (`≤ 3 m`)**, không giăng dây cắt ngang quảng trường che tầng trệt.

## 3. Kiểm toán che khuất `occ45`, Bãi vàng (`U-52`) & Cổng `m6gate`
- **Bãi vàng (`Pad (0, 0)`, `r = 19 m`, biên an toàn `≤ 17.7 m`):** toàn bộ 7 khối chính `≤ 17.20 m` (`B3/L3` xa nhất `17.20 m`; tính cả diềm/mái hiên web `far = 17.5 m ≤ 17.7 m`) → **7/7 ĐẠT `U-52`**.
- **Chiếu tia `45°` ở góc mở `q0 (+X, +Z, pitch = 0.36 rad, D = ∞ / 60 / 90 / 130 m)`:**
  - **`7/7` trụ góc `x+z+` (gần camera) lộ `100 %`** trên mọi khoảng cách `D` (quảng trường trống nằm giữa camera và vòng cung, `0` gian nào đứng chắn trước gian khác).
  - **`4/4` trụ lời giải mẫu lộ hoàn toàn** (`C0:x+[0]`, `L1:z+[0]`, `B2:x+[0]`, `L2:z+[0]`; khớp web `check.js 46`: `49/64` trụ lộ, `C0:8`, `L1:204`, `B2:106`, `L2:253` đều lộ rõ).
- **Cổng chữ `m6gate.py` (`≤ 6` từ từ `L37+`) & `U-211`:**
  - `ftip`: `"Start at the tall corner."` (`5` từ `≤ 6`) ✓
  - `dud`: `"Make them fall into each other!"` (`6` từ `≤ 6`) ✓
  - `U-211`: **`0` cột trần** (cả 7 gian đều là `g7uBrickHouse` tầng trệt quầy phố kín có mái hiên).

## 4. Bảng màu & vật liệu (sRGB, tương thích `CityBackdrop.cs` + `Fx.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Tường vữa kem (`C0, B2, L2`) | Tường phố (`bkw` / `wall`) | `tx-stone` / `tx-concrete` | `#EFE3CE` | Sáng ấm, tách sạch với gạch đất `B1/L1` |
| Tường gạch đất (`B1, L1`) | Tường gạch di sản (`bk`) | `tx-brick` | `#B5614A` | Gạch đất trầm ấm (không đỏ tươi thùng nổ) |
| Tường vàng cát (`B3, L3`) | Tường vữa cát (`wall`) | `tx-stone` | `#E1BC82` | Chuyển sắc dịu ở hai mũi cung gần camera |
| Khung gỗ & cửa hàng (`0–22 m`) | Thanh ngang, trụ góc, khung cửa | `tx-wood` | `#6E4932` | Khung gỗ trầm giữ đường nét rõ ở `393 px` |
| Mái dốc ngói than (`4.0–4.5 m`) | Mái kèo ngói thật (`roof`) | `tx-brick` / `tx-concrete` | `#4E5563` | Mảnh vỡ dùng `MatClass.RoofTile` khi sập |
| Mái hiên quầy hàng (`P.awn` / `P.awnX`) | Rèm vải sọc tầng trệt | `tx-concrete` | `#2F6E56` · `#C46A34` · `#A6463B` · `#3E7058` | Quay mặt ra quảng trường (`z+` & `x+`) |
| Đèn lồng chợ đêm (`kd`, 0 collider) | Dải đèn dưới hiên & diềm mái | `HybridCasualToy` (phát sáng ấm nhẹ) | `#F5B83D` / `#FCD34D` | Trang trí không vật lý, tạo điểm nhấn *"chợ đêm"* |

## 5. Lưu ý phối hợp cho builder & skin Unity (`U-236` / `U-237`)
1. **Giữ sạch `P.awnX` cho `C0` & `L1–L3`:** đã khớp bản dựng web PREP 220 (mái hiên mặt `x+` chỉ là decor, không truyền thì giữ nguyên `L6–L10 / L39` khớp byte).
2. **Đèn lồng trang trí (`kd`) không che trụ góc `[0]`:** đặt dải đèn lồng ôm sát diềm mái hiên (`y ≈ fh`) và dưới mái ngói (`y ≈ wall_h`), tuyệt đối không thả dây đèn chéo qua khoảng không quảng trường hay chắn vùng chạm trụ tầng trệt.
3. **Skin Unity `U-237` (triển khai sau khi `L46.json` PASS vào `ws-unity`):** phủ đủ 3 sắc tường xen kẽ (`C0/B2/L2` vữa kem, `B1/L1` gạch đất, `B3/L3` vàng cát) + khung gỗ trầm + ngói than + dải đèn lồng hổ phách phát sáng nhẹ trong `CityBackdrop.cs`, gán mảnh vỡ mái về `MatClass.RoofTile` trong `Fx.cs` (`0` đổi collider/vật lý/JSON, `0` shader mới).

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 7 gian mái dốc ngói than đậm tách rõ từng khối nhờ khe `3.0 m` và 3 sắc tường ấm xen kẽ trên nền sân sáng thoáng; 4 điểm đặt bom `[0]` lộ `100 %` |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Mái dốc ngói than 2 lớp + khung gỗ trầm + tầng trệt cửa hàng sáng ấm + mái hiên vải đa sắc 2 mặt `P.awn`/`P.awnX` + 2 tầng đèn lồng hổ phách + quảng trường bồn đài thấp |
| Tỷ lệ & bố cục vòng cung | **5/5** | Hai cánh đối xứng cao thấp nhịp nhàng (`24.5 / 26 / 23 / 20 m`), ngoại lệ màn Nghỉ đúng README, độ cong `0.2 / 0.6 / 1.4 m` đọc mượt như vòng cung mà giữ domino thẳng trục |
| Không phải đồ chơi / hộp xếp | **5/5** | Phố chợ đêm có kiến trúc mái ngói – gỗ – mái hiên giàu bản sắc, khác hẳn lưới hộp mái bằng `L39` và tháp kính `L45`, `0` cột trần `U-211`, `0` tên thật/logo |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm sau khi Claude dựng, kiểm & chốt `L46.json` trên Unity |
