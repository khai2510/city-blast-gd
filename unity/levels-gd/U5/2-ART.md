# U5 · Octagon Farm (Slot 5 · L5) — Hồ sơ bản vẽ kiến trúc (U-41 · U-49 · U-59)

Nguồn spec: `unity/levels-gd/U5/1-GD-SPEC.md` (đã cập nhật U-46: đổi từ toả tròn N/S/E/W sang vành cung mở) · Kiểm che khuất: `unity/levels-gd/occ45.py` (lộ **8/8** chân trong ở cả hai dấu 45°, góc xa nhất **16.73 m** ≤ 17.7 m).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 22 px`)
| File | Nội dung |
|---|---|
| `octagon-farm-concept.png` | Phối cảnh diorama 3/4: nhà kho bát giác đế gạch + ván đỏ + mái xám + chòi trắng ở sau, 4 silo gỗ ván đai đứng thành vành cung mở phía trước (cặp bên cao hơn cặp trước) |
| `octagon-farm-elevation.png` | **Mặt đứng phương án chọn (PA2)**, tỷ lệ `1 m = 22 px`: 4 silo tháp gỗ có vòng hành lang đỉnh & chóp 2 nấc (30/24 m) + nhà kho bát giác vòm gạch, 4 cửa mái & chòi chuông (18 m) |
| `octagon-farm-elevation-opt1.png` | Mặt đứng PA1 (bản U-41 gốc): 4 silo ván đai trơn chóp nón đơn + nhà kho bát giác mái trơn (đối chiếu P2) |
| `octagon-farm-elevation-opt2.png` | Mặt đứng PA2 (**CHỌN**): 4 silo tháp gỗ có vòng hành lang đỉnh & chóp 2 nấc (`LANDMARKS.md #3/#9`) + kho bát giác vòm gạch, cửa mái & chòi chuông |
| `octagon-farm-elevation-opt3.png` | Mặt đứng PA3: trạm ngũ cốc giật cấp kiểu Art Deco (`LANDMARKS.md #2`) — 4 tháp vuông giật bậc + kho 2 bậc (đối chiếu P2) |
| `octagon-farm-plan.png` | Mặt bằng tỷ lệ `1 m = 22 px`: cung tròn quanh tâm kho `(0, −9)` bán kính `R = 14 / 15 m`, góc xoay `φ = ±60° / ±20°`, 8 điểm TNT mẫu, 4 mũi tên đổ khép vào tâm kho |

## Phương án chọn

**Chọn: Phương án 2 (PA2 — 4 Silo tháp gỗ có vòng hành lang đỉnh & chóp 2 nấc + Nhà kho bát giác vòm gạch, cửa mái & chòi chuông, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| PA1 (`-opt1.png`) · 4 silo ván đai trơn + kho bát giác mái trơn | Nông trại bát giác thế kỷ 19 (thân trơn) | 5 | 5 | 4 | 5 | **19/20** | So sánh |
| **PA2 (`-opt2.png`) · 4 silo tháp có hành lang đỉnh & chóp 2 nấc + kho vòm & cửa mái** | **#3/#9 Tháp cổ châu Âu có vòng hành lang + kho bát giác chòi chuông** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA3 (`-opt3.png`) · Trạm ngũ cốc giật cấp vuông Art Deco | #2 Toà chọc trời Art Deco giật bậc | 4 | 4 | 5 | 3 | **16/20** | Không chọn |

**Lý do chọn PA2:**
1. **Nâng tầm thẩm mỹ mốc rương 5/5 (U-59):** PA1 vốn đã sạch bố cục nhưng 4 silo trụ trơn dễ hơi đơn điệu ở cỡ 393 px. PA2 bổ sung **vòng hành lang cửa chớp đỉnh + mái chóp 2 nấc** cho cả 4 silo và **cửa vòm gạch + 4 cửa mái (`dormer`) + chòi chuông** cho nhà kho A — biến toàn màn thành quần thể tháp nông trại cổ điển cực chỉn chu, bỏ hẳn cảm giác "4 cái ống".
2. **Đúng chất gỗ + gạch & bài học silo:** PA3 (`LANDMARKS.md #2`) dùng tháp vuông Art Deco rất ấn tượng nhưng hợp chặng bê tông/thép (L21+) hơn và làm mất nhận diện *"Each silo needs two legs on one side."*
3. **Giữ trọn toạ độ vành cung U-46 (`occ45.py`):** mọi tâm silo `(R sin φ, −9 + R cos φ)`, kích thước chân `5.5×5.5 m` (W/E) và `5.5×6.5 m` (F/G), chiều cao `30/24/18 m` giữ nguyên 100 %, lộ `8/8` chân trong ở cả 2 dấu góc 45°.

## 2. Kích thước dựng hình (mét) cho builder U-42 (theo PA2 chọn)

### A · Nhà kho bát giác (`g7uOctoBarn`) — Tâm `(0, −9.0)`, cao **18.0 m** (đỉnh chòi `18.5 m`), ~130 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Tầng đế GẠCH (8 cạnh) + vòm cửa (PA2) | `0.0 → 5.0` | Bát giác đều ngoại tiếp `r = 6.0 m` (8 trụ góc gạch + tường gạch + cửa kho 2 cánh có vòm đá mặt `+Z`) | **`bk` / `bkw` (GẠCH)**, **KHÔNG `hit7`** (silo đổ đè làm bung tường thành mảng lớn) | `bgA1` |
| Gờ đá phân tầng (decor) | `4.85 → 5.3` | Vòng gờ đá kem `r = 6.2 m` | Decor tách tầng gạch–gỗ | `bgA1` |
| Tầng trên gỗ đỏ (8 cạnh) | `5.3 → 10.0` | Bát giác `r = 6.0 m`, nẹp góc trắng, hàng cửa sổ vòm viền trắng | `wwall` (gỗ sơn đỏ) + `glass` | `bgA1` |
| Mái chóp bát giác + 4 cửa mái (PA2) | `10.0 → 15.8` | 8 tấm hộp xoay dốc từ `r = 6.5 m` về `r = 1.5 m` + 4 cửa mái (`dormer` `1.3 × 2.3 m` ở 4 hướng chính) | `g7roofL` (kiểm đứng yên 8 s không trượt) + decor | `bgA2` |
| Chòi thông gió chuông bát giác | `15.8 → 18.5` | Bát giác trắng `r = 1.35 m` (lam chớp) + mái chuông xám `17.3 → 18.5 m` + kim gió `19.3 m` | `wwall` + decor (sụp đẹp khi W/E đập chéo) | `bgA2` |

### W, E · Hai silo tháp gỗ cao hai bên (`g7uStaveSilo`) — Tâm `(∓12.12, −2.0)`, `φ = ∓60°` (`R = 14.0 m` từ kho), cao **30.0 m**, ~65 khối/silo
| Tầng / Phần | `y0 → y1` (m) | Kích thước (theo trục cục bộ xoay `φ`) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 4 chân gỗ + giằng X xoay vào kho | `0.0 → 6.0` | Khung chân **`5.5 × 5.5 m`** (`0.8 × 0.8 m`/chân). Chân trong W: `(−11.12, −4.76)` & `(−8.37, +0.01)`; chân trong E: `(+8.37, +0.01)` & `(+11.12, −4.76)` | `wpost` (**TRỤ CHỊU LỰC**, 1 TNT = 1 chân; 2 chân trong → đổ thẳng vào tâm kho A) | `bgW1`/`bgE1` |
| Thân silo ván dọc trụ tròn | `6.0 → 24.0` | Đường kính **`Ø 5.0 m`** (16 cạnh ván hộp; trụ tròn nhìn qua U-32) | `wwall`/`mdW` (tách `bg` đặt trên chân) | `bgW2`/`bgE2` |
| 3 đai sắt tối (decor / khớp gãy) | `10.5, 15.5, 20.5` | Vòng đai `Ø 5.35 m`, dày `0.7 m` | Decor tối màu, đánh dấu 2–3 khúc gãy đẹp khi đập mái kho | `bgW2`/`bgE2` |
| **Vòng hành lang đỉnh (PA2)** | `24.0 → 26.4` | Vòng nhô `Ø 5.9 m` ở đáy & đỉnh, thân cửa chớp gỗ `Ø 5.3 m` có khung cửa sáng | `wwall` + decor (gắn khối trên cùng thân silo) | `bgW2`/`bgE2` |
| **Mái chóp nón 2 nấc (PA2)** | `26.4 → 30.0` | Nấc dưới `Ø 6.1 → 2.8 m` (`26.4..28.4 m`), nấc trên nhọn về đỉnh `30.0 m` + chóp vàng | `g7roofL` | `bgW2`/`bgE2` |

### F, G · Hai silo tháp gỗ trước (`g7uStaveSilo`) — Tâm `(∓5.13, +5.10)`, `φ = ∓20°` (`R = 15.0 m` từ kho), cao **24.0 m**, ~65 khối/silo
| Tầng / Phần | `y0 → y1` (m) | Kích thước (theo trục cục bộ xoay `φ`) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 4 chân gỗ chữ nhật xoay vào kho | `0.0 → 6.0` | Khung chân **`5.5 m` (trong–ngoài) × `6.5 m` (ngang)**. Chân trong F: `(−7.24, +2.40)` & `(−1.14, +4.62)`; chân trong G: `(+1.14, +4.62)` & `(+7.24, +2.40)` | `wpost` (**TRỤ CHỊU LỰC**, 2 chân trong lộ 100 % ở cả 2 dấu 45°) | `bgF1`/`bgG1` |
| Thân silo ván dọc trụ tròn | `6.0 → 19.0` | Đường kính **`Ø 4.5 m`** (thấp hơn W/E 6 m để không che nhà kho A) + 3 đai tối ở `9.6, 13.5, 17.2 m` | `wwall`/`mdW` | `bgF2`/`bgG2` |
| **Vòng hành lang đỉnh (PA2)** | `19.0 → 21.4` | Vòng nhô `Ø 5.4 m`, thân cửa chớp gỗ `Ø 4.8 m` | `wwall` + decor | `bgF2`/`bgG2` |
| **Mái chóp nón 2 nấc (PA2)** | `21.4 → 24.0` | Nấc dưới `Ø 5.6 → 2.5 m` (`21.4..22.9 m`), chóp đỉnh `24.0 m` | `g7roofL` | `bgF2`/`bgG2` |

## 3. Bảng màu & vật liệu (sRGB, gỗ + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Tầng đế nhà kho A | `bk` / `bkw` | `#B84E38` (gạch đỏ) + góc & vòm đá `#DDD4C4` | Kế thừa bài học gạch từ L4 |
| Tầng trên nhà kho A | `wwall` | `#BA342C` (đỏ sơn nông trại) + nẹp `#F5F0E4` | Điểm nhấn thị giác ấm áp ở trung tâm |
| Mái bát giác & chóp 2 nấc silo | `g7roofL` | `#5F6770` – `#666E78` (ván lợp xám trung tính) | Tách rõ khối mái khỏi thân đỏ & gỗ nâu |
| Chòi chuông đỉnh kho & cửa mái | decor / `wwall` | `#F5F0E4` (trắng ngà) | Bắt mắt ở đỉnh 18.5 m, dễ thấy khoảnh khắc bị W/E đập gãy |
| Silo bên W/E & silo trước F/G | `wwall` | W/E `#B57F4D` (gỗ mật ong), F/G `#D9B079` (gỗ sáng hơn nhẹ) | Phân lớp chiều sâu tự nhiên giữa cặp trước và cặp bên |
| 4 chân silo, hành lang đỉnh & 3 đai | `wpost` / decor | Chân `#6A3626`, hành lang `#8A5B36`, đai `#363A42` | Tạo nhịp dọc và đầu tháp sang trọng |

## 4. Lưu ý dựng cho Claude (U-42)
- **Dung sai che khuất rất nhạy (`±0.5 m` / `±2°`):** giữ chính xác công thức cung `(R sin φ, −9 + R cos φ)` và kích thước chân `5.5 × 6.5 m` cho F/G. Dựng xong bắt buộc chạy lại `python3 unity/levels-gd/occ45.py` trên toạ độ thực; nếu vướng thì chỉ tinh chỉnh xoay F/G 1–2° hoặc dời 0.5 m dọc cung.
- **Tầm phủ đổ vào tâm kho:** chân trong W/E cách tâm kho `11.25 m` (silo cao `30 m` → dư sức phủ trọn qua tâm kho); chân trong F/G cách tâm kho `12.25 m` (silo cao `24 m` → đập thẳng mặt trước và mái kho).
- **Trụ gạch kho A chủ ý bị che lúc mở màn:** người chơi nhìn thấy 8/8 chân trong của 4 silo, buộc dùng hiệu ứng "cánh hoa khép" (8/11 TNT = 73 %) để sập kho mà không cần đục tường gạch trước; còn dư 3 TNT cho đợt 2 nếu sót.
- **Đứng yên 8 s:** kiểm kỹ 8 tấm mái chóp bát giác không bị trượt trên tầng gỗ (tăng ma sát/liên kết mái).

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 4 tháp gỗ ván đai cao-thấp tạo khung vành cung mở ôm trọn nhà kho bát giác đỏ mái xám ở trung tâm |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Vòng hành lang đỉnh + chóp 2 nấc trên 4 silo, 3 đai sắt khớp gãy, kho bát giác đế gạch vòm cửa + 4 cửa mái + chòi chuông trắng |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Silo bên 30 m (đạt mốc ≥ 30 m chặng gỗ), silo trước 24 m không che kho 18 m (gạch ≥ 15 m) |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc nông trại bát giác & tháp gỗ cổ châu Âu chỉn chu, có giằng X, vòm đá, cửa sổ vòm, xứng mốc rương L5 |
| Ảnh game khớp bản vẽ | *Chờ U-42/U-43* | Chấm chính thức ở U-51 sau khi dựng trong Unity |
