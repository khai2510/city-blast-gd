# U25 · Tram Depot (Slot 25 · L25 · DẠY THÙNG ĐỎ) — Hồ sơ bản vẽ kiến trúc (U-106 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U25/1-GD-SPEC.md` (U-83 / U-76 / U-107, bậc **Dạy thùng đỏ (T)** — màn nghỉ sau Hard L24, mở khoá cơ chế thùng nổ thứ cấp `tank` (`noForce`), thẻ `NEW: BARRELS`, toà đặt thẳng trên đất, 22 TNT).
Bãi vàng: tâm `(0, 2)`, bán kính `r = 19 m` (kiểm toán góc xa nhất: `D (−12.5, −4.5)` = `14.09 m`, `Y (13.0, −10.0)` = **`17.69 m ≤ 19 m`**, `R (−12.0, 15.0)` = **`17.69 m ≤ 19 m`**; cả 6 thùng đỏ đều `≤ 15.6 m ≤ 19 m`; `0` chồng khối).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 15 px`)
| File | Nội dung |
|---|---|
| `tram-depot-concept.png` | Phối cảnh diorama 3/4 nắng sáng xưởng tàu điện đầu thế kỷ 20: tháp đồng hồ bê tông 62 m có bể nước vuông trên đỉnh & cột góc mở, xưởng tàu gạch đỏ mái răng cưa kính 16 m, nhà che ray 15 m bên đường ray thép, và **3 cụm thùng đỏ đai vàng** xếp nổi bật ngay chân cột lộ |
| `tram-depot-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: tháp đồng hồ + bể nước `D` `62 m` · xưởng tàu mái răng cưa `Y` `16 m` · nhà che ray `R` `15 m` · các cụm thùng đỏ đai vàng (`r ≥ 1.1 m, h ≥ 2.4 m`) sát chân cột |
| `tram-depot-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp đồng hồ + bể nước vuông trên xưởng tàu mái răng cưa kính + nhà ray + 3 cụm thùng đỏ |
| `tram-depot-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp silo văn phòng + kho xe buýt mái vòm cong + nhà điều hành |
| `tram-depot-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp trạm điện khung hộp + xưởng sửa chữa mái dốc 2 chiều |
| `tram-depot-plan.png` | Mặt bằng tỷ lệ `1 m = 15 px`: `D` `(−8, 0)` có **2 cụm × 2 thùng đỏ** sát 2 cột góc `+x` → `D` đổ `+x` đè `Y` `(7, −2)`; `R` `(−6, 12)` có **1 cụm × 2 thùng đỏ** ở mặt `+z` → `R` khuỵu `+z`; toàn bộ 6 thùng lộ 100 % ở góc mở `45°` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp đồng hồ & bể nước vuông 62 m + Xưởng tàu gạch mái răng cưa kính 16 m + Nhà ray 15 m + 3 cụm thùng đỏ đai vàng, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp đồng hồ + bể nước + Xưởng mái răng cưa** | **Đúng chất xưởng tàu điện lịch sử, đọc rõ ở 393 px** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp silo + kho xe buýt mái vòm | Silo trùng nét L19 Granary Wharf | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp trạm điện hộp + xưởng mái dốc | Dáng hộp công nghiệp xám đơn điệu | 4 | 4 | 4 | 3 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Thùng đỏ là tâm điểm thị giác ngay khung mở (U-99 #09):** Tháp `D` tông bê tông xám-kem trung tính đặt ngay nền tương phản hoàn hảo cho **2 cụm × 2 thùng đỏ tươi `#FF3B30` đai vàng** sát 2 cột góc `+x` (và cụm thứ 3 ở chân `R`), kích cỡ to (`r ≥ 1.1 m, h ≥ 2.4 m`) đọc tức thì ở `393 px`.
2. **Bản sắc riêng cho màn nghỉ sau Hard L24:** Bể nước vuông công nghiệp trên đỉnh tháp đồng hồ `62 m` + 4 nhịp mái răng cưa kính trên xưởng gạch đỏ `Y` tạo khung cảnh ấm áp, sảng khoái và có chuỗi nổ domino 6 thùng cực phê.
3. **Loại PA2 & PA3:** PA2 lặp mô-típ silo trụ tròn của L19; PA3 quá đơn điệu về hình khối và thiếu tương phản vật liệu gạch-bê tông.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### D · Tháp đồng hồ & bể nước — Tâm `(−8.0, 0.0)`, cao **62.0 m**, ~145 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt mở (4 cột góc bê tông) | `0.0 → 10.0` | `9.0 × 9.0`, cột góc `+x` tại `z = ±3.5` | Bê tông `stiff-tip` `pierTnt = 2` (1 TNT cạnh cụm thùng → chuỗi nổ gãy gọn cột; không dùng thùng: 2 TNT/cột vẫn đổ) |
| Thân tháp đồng hồ bê tông | `10.0 → 52.0` | `9.0 × 9.0`, gờ phào ở `11 m` & `52 m`, mặt đồng hồ kem trơn ở `y ≈ 45 m` | Bê tông công nghiệp ấm |
| Bể nước vuông đỉnh | `52.0 → 62.0` | `6.2 × 6.2` | Bê tông/thép xám sẫm + đai gia cố |

### Y · Xưởng tàu gạch mái răng cưa — Tâm `(7.0, −2.0)`, cao **16.0 m**, ~115 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Thân xưởng gạch 3 cửa vòm tàu | `0.0 → 12.0` | `12.0 × 16.0` | Gạch `weak-tip` (`D` đổ `+x` đè sập ≥ 80 %) |
| 4 nhịp mái răng cưa kính | `12.0 → 16.0` | `12.0 × 16.0` | Ngói đỏ sẫm + giếng trời kính decor (`WindowGlass`) |

### R · Nhà che ray — Tâm `(−6.0, 12.0)`, cao **15.0 m**, ~70 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Cột bê tông + thân gạch mái che | `0.0 → 15.0` | `12.0 × 6.0` | Bê tông + gạch `stiff-tip`, nằm ngoài vùng đổ `D` (+z) |

### 3 cụm Thùng đỏ nổ thứ cấp (`key "tank"`, chờ `U-107`) — 6 thùng
| Cụm | Vị trí `(x, z)` | Kích thước | Ghi chú |
|---|---|---|---|
| Cụm 1 (chân trước `+x` của D) | `(−2.6, −3.2)` & `(−2.6, −1.7)` | `r = 1.1 m, h = 2.4 m` | Khe tới cột `D` = `0.5–1.0 m`, giữ màu `#ff3b30` cho shader `isBarrel` |
| Cụm 2 (chân sau `+x` của D) | `(−2.6, +1.7)` & `(−2.6, +3.2)` | `r = 1.1 m, h = 2.4 m` | Nổ chuỗi nối tiếp Cụm 1 (`≤ 0.3 s`, `MatClass.Tank`) |
| Cụm 3 (chân `+z` của R) | `(−6.8, 15.9)` & `(−5.2, 15.9)` | `r = 1.1 m, h = 2.4 m` | 1 TNT hạ `R`; có thể bỏ cụm này nếu bot thường `> 90 %` (§8) |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Tháp đồng hồ D | `concrete` / `pier` | Thân `#C9C5BC` · cột `#9CA3AF` · bể nước `#64748B` · mặt đồng hồ `#FEF3C7` | Bê tông trung tính làm nền bật thùng đỏ |
| Xưởng tàu Y & Nhà ray R | `bk` + `glass` | Gạch `#BA4F37` / `#C97254` · mái đỏ sẫm `#8C3424` · kính mái `#7DD3FC` | Gạch ấm cổ điển |
| 6 Thùng đỏ | `tank` | **Bắt buộc `#FF3B30`** (kích `isBarrel` + đai vàng trong `HybridCasualToy.shader`) | Lộ 100 % ở góc mở 45° |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83 & U-107)
- **Điều kiện trước khi đo (`U-107`):** Port đúng nhánh nổ thứ cấp `key "tank"` từ web vào `Sim.cs` trước khi chốt L25.
- **Kiểm toán bãi (`Pad (0, 2) r = 19 m`):** `D = 14.09 m`, `Y = 17.69 m`, `R = 17.69 m`, cụm thùng xa nhất `(−6.8, 15.9)` = `15.47 m ≤ 19 m` (0 vi phạm bãi; khe `D–Y = 4.5 m`, `D–R = 4.5 m`).
- **Ghi chú thẻ `NEW: BARRELS` (`Overlays.cs:1063`, §8):** Hiện có dòng fallback `"Blast one to trigger a chain boom!"` — có thể bỏ dòng gợi ý này theo luật tự khám phá (như thẻ Brick) khi làm phần art L25.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp đồng hồ bể nước + xưởng răng cưa + 3 cụm thùng đỏ đai vàng cực kỳ dễ đọc |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Bể nước vuông + đồng hồ mặt trơn, mái răng cưa kính xưởng tàu, 6 thùng đỏ đai vàng lớn |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | D 62 m (≥ 60 m chặng bê tông), Y 16 m, R 15 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Không khí xưởng tàu điện công nghiệp đầu thế kỷ 20 giàu câu chuyện |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng L25 + U-107 trong Unity |
