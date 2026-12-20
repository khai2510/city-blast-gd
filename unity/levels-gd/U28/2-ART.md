# U28 · Tank Farm (Slot 28 · L28 · KHÓ · THÙNG LÕI & BẪY) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U28/1-GD-SPEC.md` (U-83 / U-76, bậc **Khó (H)** — spike `x8` chặng 21–30, kết hợp cơ chế U-99 **#09 thùng đỏ kẹp trong lõi** + **#03 lớp chắn tiền cảnh** + **#05 toà xanh với bẫy va chạm WT→B**, không `layer7`, không `hit7`, toà đặt thẳng trên đất, 28 TNT).
Bãi vàng: tâm `(−1, 3)`, bán kính `r = 20 m` (kiểm toán góc/mép xa nhất: `P (−13.0, −7.0)` = `15.62 m`, `W (0.6, −6.5)` = `9.63 m`, `T1 (Ø10 m)` = `16.67 m` (bbox `18.74 m`), `T2 (Ø9 m)` = `14.80 m` (bbox `16.51 m`), `B (−11.5, 16.5)` = **`17.10 m ≤ 20 m`**, `WT (−3.5, 13.5)` = `10.79 m`; `0` vi phạm bãi).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`)
| File | Nội dung |
|---|---|
| `tank-farm-concept.png` | Phối cảnh diorama 3/4 nắng sáng khu bồn nhiên liệu công nghiệp: tháp xử lý bê tông 62 m có 2 ống đứng & 3 tầng sàn thao tác lưới thép, nhà bơm gạch đỏ thấp có khe cửa lưới hé sáng hàng thùng đỏ đai vàng bên trong khoang chân tháp, 2 bồn trụ tròn trắng-xám mái vòm có thang xoắn bên `+x`, và nhà điều khiển xanh B đứng sát tháp nước gạch WT mang 2 thùng đỏ bẫy lộ ở chân |
| `tank-farm-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: tháp xử lý `P` `62 m` (2 ống đứng, 3 sàn lưới, cột dày `pierTnt 3`, 4 thùng đỏ trong khoang), nhà bơm gạch `W` `5 m` có khe lưới hé ánh đỏ, 2 bồn trụ `T1` `16 m` / `T2` `14 m`, cụm bẫy nhà xanh `B` `8 m` + tháp nước `WT` `12 m` + 2 thùng đỏ lộ |
| `tank-farm-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp xử lý ống đứng + khoang 4 thùng sau nhà bơm gạch khe lưới + 2 bồn trụ mái vòm + bẫy WT cạnh B |
| `tank-farm-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp nạp nhiên liệu bến tàu + kho thùng mái vòm + 2 bồn |
| `tank-farm-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): trạm bơm nhà máy nước cũ + bể tròn thấp |
| `tank-farm-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px`: Đợt 1 phá nhà bơm `W` (mặt ngoài cách thùng `4.1 m > tầm TNT 3.8 m` → 0 kích sớm) → Đợt 2 châm 4 thùng lõi hạ `P` đè `T1/T2`; 2 thùng bẫy chân `WT` đẩy `WT` ngã `−x` đè nhà xanh `B` gây OOPS |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp xử lý bê tông 62 m ống đứng + Khoang 4 thùng sau nhà bơm gạch khe lưới W + 2 bồn trụ tròn mái vòm T1/T2 + Tháp nước bẫy WT cạnh nhà xanh B, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp xử lý + Nhà bơm khe lưới + 2 bồn vòm** | **Đọc ngay "mở nhà bơm châm thùng" & "tránh thùng cạnh nhà xanh" ở 393 px** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp nạp bến tàu + Kho thùng mái vòm | Kho mái vòm che khuất ánh đỏ thùng lõi hơn tường lưới W | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Trạm bơm nhà máy nước cũ + Bể thấp | Bể nước ít hợp thùng nhiên liệu nổ; dáng thấp kém ấn tượng | 4 | 4 | 4 | 3 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đúng luật "độ chắc & mục tiêu phải nhìn thấy được":** Cửa lưới ngang trên tường gạch nhà bơm `W` hé rõ sắc đỏ-vàng của 4 thùng nhiên liệu bên trong khoang chân tháp `P` ngay ở góc mở `45°` — người chơi nhìn thấy phần thưởng mà không bấm xuyên qua được cho tới khi phá `W` ở Đợt 1.
2. **Bẫy OOPS đọc trực quan (U-99 #05 + #09):** 2 thùng đỏ lộ trần ngay chân tháp nước gạch `WT` đứng sát nhà điều khiển xanh `B` — giải quyết triệt để đặc tính `Sim.Boom` bỏ qua `keep` bằng cú va chạm `WT` đổ `−x` đè `B`.
3. **Bản sắc công nghiệp khác biệt cho màn KHÓ (vignette tím Slot 28):** Tháp xử lý 62 m có ống đứng + 3 tầng sàn thao tác lưới thép + 2 bồn trụ tròn mái vòm thang xoắn cực kỳ nổi bật, không trùng bất kỳ màn nào từ L1–L27.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### P · Tháp xử lý công nghiệp — Tâm `(−8.0, −2.0)`, cao **62.0 m**, ~150 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Khoang chân & 4 cột dày | `0.0 → 8.0` | `10.0 × 10.0`, 4 cột dày **`pierTnt = 3`** | Bê tông dày (`BaseRule n = 2`); đánh thẳng mất 6 TNT chính xác, đường thùng lõi rẻ hơn |
| Sàn chuyển tầng 1 dày | `8.0 → 10.5` | `10.0 × 10.0` | Bê tông lõi dày chống nổ lan lên thân trên làm sập sớm kiểu L18 |
| Thân tháp + Ống đứng + 3 Sàn lưới | `10.5 → 62.0` | `10.0 × 10.0`, sàn lưới ở `y = 24 / 40 / 54 m` | Bê tông công nghiệp + 2 ống đứng & 3 sàn thao tác thép lưới (decor) |

### W · Nhà bơm gạch chắn chạm & 4 Thùng lõi (`tank`) — Cao **5.0 m**
| Phần | Tâm `(x, z)` | Kích thước (m) | Vật liệu & vai |
|---|---|---|---|
| W · Nhà bơm gạch | `(0.0, −2.0)` | `1.2 × 9.0`, cao `5.0 m` (khe `P–W = 2.4 m`) | Gạch thật che raycast `q0`, có khe cửa lưới nhìn thấy thùng; mặt ngoài `x = +0.6` cách mép thùng `4.1 m > tầm TNT 3.8 m` |
| 4 Thùng khoang lõi | `(−4.6, −5.0)` & `(−4.6, +1.0)` | 2 cặp `r = 1.1 m, h = 2.4 m` | `key "tank"` (`#FF3B30`, `U-107`), sát mặt trong 2 cột `+x` (khe `0.5 m` để tầm thùng `3.0 m` gãy cột) |

### T1, T2 · Hai bồn trụ tròn mái vòm — Cao **16.0 m / 14.0 m**, ~130 khối
| Toà | Tâm `(x, z)` | Kích thước (m) | Vật liệu & vai |
|---|---|---|---|
| T1 · Bồn trụ 1 | `(7.5, −5.0)` | `Ø 10.0 m`, cao `16.0 m` (khe `W–T1 ≥ 1.9 m`) | Bê tông vỏ trụ (`Sim.cs:303`) + mái vòm `brittle` + thang xoắn decor |
| T2 · Bồn trụ 2 | `(8.0, 8.0)` | `Ø 9.0 m`, cao `14.0 m` | Bê tông vỏ trụ + mái vòm `brittle` + thang xoắn decor (bỏ sót còn ~82 %, dọn Đ3) |

### B & WT · Cụm bẫy nhà điều khiển xanh (`keep`) + Tháp nước gạch + 2 Thùng bẫy
| Phần | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Vật liệu & vai |
|---|---|---|---|---|
| B · Nhà điều khiển xanh | `(−8.0, 14.0)` | `7.0 × 5.0` | `8.0` | `keep` (0 % hỏng) |
| WT · Tháp nước gạch | `(−2.0, 12.0)` *(xem §4)* | `3.0 × 3.0` | `12.0` | Gạch `weak-tip` (không phải `keep`), bị thùng bẫy đẩy ngã `−x` đè `B` |
| 2 Thùng bẫy lộ | `(0.6, 12.0)` | 1 cặp `r = 1.1 m, h = 2.4 m` | `2.4` | `key "tank"`, lộ hoàn toàn ở chân `+x` của `WT` |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông + gạch + thùng đỏ + toà xanh)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Tháp P & sàn lưới | `concrete` / `pier` | Thân `#C7C9CC` · cột dày `#94A3B8` · sàn lưới/ống `#475569` | Tông công nghiệp cứng cáp nổi bật trên nền vignette tím Hard |
| Nhà bơm W & Tháp nước WT | `bk` | Gạch `#BA4F37` · viền sẫm `#7C2D12` | Tách rõ lớp gạch phá đợt 1 khỏi tháp bê tông |
| 2 Bồn T1, T2 | `concrete` | Trắng-xám `#E8EDF2` · thang xoắn `#475569` | Bề mặt trụ tròn sáng sạch |
| 6 Thùng đỏ (4 lõi + 2 bẫy) | `tank` | **Bắt buộc `#FF3B30`** (shader `isBarrel` đai vàng) | Dễ đọc cả qua khe lưới W lẫn ở chân WT |
| Nhà điều khiển B | `keep` | Xanh bảo vệ `#3B82F6` | Tách hẳn khỏi tông xám/gạch |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi (`Pad (−1, 3) r = 20 m`):** Mọi công trình đều `≤ 18.74 m < 20 m` (bồn tròn thực tế `T1 = 16.67 m`, `T2 = 14.80 m`, `B = 17.10 m`).
- **Lưu ý khe `B–WT`:** Với toạ độ spec `B (−8, 14) 7×5` (mép phải `x = −4.5`) và `WT (−2, 12) 3×3` (mép trái `x = −3.5`), khoảng hở theo trục `x` hiện là **`1.0 m`** (trong spec §4 ghi "cách mép B 2.5 m"). Nếu cần đúng khe `2.5 m` (hoặc tránh bot OOPS quá mạnh theo §8), chỉ cần dịch `WT` sang `(−0.5, 12.0)` và 2 thùng bẫy sang `(2.1, 12.0)` (`d = 11.2 m ≤ 20 m` vẫn rộng rãi trong bãi).
- **Khoảng cách chống kích sớm `W → thùng`:** Mặt ngoài `W` ở `x = +0.6` cách mép thùng lõi (`x = −3.5`) = `4.1 m > tầm TNT 3.8 m` (cổng 3: `0` thùng lõi nổ khi đặt 3 TNT mặt ngoài `W`).

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp ống đứng, nhà bơm gạch hé thùng đỏ, 2 bồn vòm trắng & cụm bẫy xanh đọc rõ tức thì |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Khe lưới nhà bơm hé thùng lõi, 2 bồn trụ thang xoắn, ống đứng + 3 sàn thao tác lưới |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp P 62 m áp đảo cụm bồn 14–16 m, nhà bơm 5 m & cụm B/WT 8–12 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Bố cục khu công nghiệp lọc dầu/nhiên liệu sắc nét, đậm chất màn Khó |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng L28 trong Unity |
