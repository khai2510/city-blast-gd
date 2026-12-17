# U5 · Octagon Farm (Slot 5 · L5) — Hồ sơ bản vẽ kiến trúc (U-41)

Nguồn spec: `unity/levels-gd/U5/1-GD-SPEC.md` (đã cập nhật U-46: đổi từ toả tròn N/S/E/W sang vành cung mở) · Kiểm che khuất: `unity/levels-gd/occ45.py` (lộ **8/8** chân trong ở cả hai dấu 45°, góc xa nhất **16.73 m** ≤ 17.7 m).

## 1. Bộ ảnh bản vẽ (tỷ lệ chuẩn `1 m = 22 px`)
| File | Nội dung |
|---|---|
| `octagon-farm-concept.png` | Phối cảnh diorama 3/4: nhà kho bát giác đế gạch + ván đỏ + mái xám + chòi trắng ở sau, 4 silo gỗ ván đai đứng thành vành cung mở phía trước (cặp bên cao hơn cặp trước) |
| `octagon-farm-elevation.png` | Mặt đứng tỷ lệ `1 m = 22 px`: silo bên W/E 30 m, silo trước F/G 24 m, nhà kho bát giác A 18 m (5 m gạch + 5 m gỗ + 6 m mái + 2 m chòi) |
| `octagon-farm-plan.png` | Mặt bằng tỷ lệ `1 m = 22 px`: cung tròn quanh tâm kho `(0, −9)` bán kính `R = 14 / 15 m`, góc xoay `φ = ±60° / ±20°`, 8 điểm TNT mẫu, 4 mũi tên đổ khép vào tâm kho |

## 2. Kích thước dựng hình (mét) cho builder U-42

### A · Nhà kho bát giác (`g7uOctoBarn`) — Tâm `(0, −9.0)`, cao **18.0 m**, ~120 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Tầng đế GẠCH (8 cạnh) | `0.0 → 5.0` | Bát giác đều ngoại tiếp `r = 6.0 m` (8 trụ góc gạch + tường gạch + cửa kho 2 cánh mặt `+Z`) | **`bk` / `bkw` (GẠCH)**, **KHÔNG `hit7`** (silo đổ đè làm bung tường thành mảng lớn) | `bgA1` |
| Tầng trên gỗ đỏ (8 cạnh) | `5.0 → 10.0` | Bát giác `r = 6.0 m`, nẹp góc trắng, hàng cửa sổ vuông viền trắng | `wwall` (gỗ sơn đỏ) + `glass` | `bgA1` |
| Mái chóp bát giác | `10.0 → 16.0` | 8 tấm hộp xoay dốc từ `r = 6.5 m` về `r = 1.3 m` | `g7roofL` (kiểm đứng yên 8 s không trượt) | `bgA2` |
| Chòi thông gió bát giác | `16.0 → 18.0` | Bát giác trắng `r = 1.3 m` (lam chớp) + chóp xám `17.2 → 18.4 m` | `wwall` + decor (sụp đẹp khi W/E đập chéo) | `bgA2` |

### W, E · Hai silo gỗ cao hai bên (`g7uStaveSilo`) — Tâm `(∓12.12, −2.0)`, `φ = ∓60°` (`R = 14.0 m` từ kho), cao **30.0 m**, ~60 khối/silo
| Tầng / Phần | `y0 → y1` (m) | Kích thước (theo trục cục bộ xoay `φ`) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 4 chân gỗ xoay vào kho | `0.0 → 6.0` | Khung chân **`5.5 × 5.5 m`** (`0.8 × 0.8 m`/chân). Chân trong W: `(−11.12, −4.76)` & `(−8.37, +0.01)`; chân trong E: `(+8.37, +0.01)` & `(+11.12, −4.76)` | `wpost` (**TRỤ CHỊU LỰC**, 1 TNT = 1 chân; 2 chân trong → đổ thẳng vào tâm kho A) | `bgW1`/`bgE1` |
| Thân silo ván dọc trụ tròn | `6.0 → 27.0` | Đường kính **`Ø 5.0 m`** (16 cạnh ván hộp; trụ tròn nhìn qua U-32) | `wwall`/`mdW` (tách `bg` đặt trên chân) | `bgW2`/`bgE2` |
| 3 đai sắt tối (decor / khớp gãy) | `11.0, 17.0, 23.0` | Vòng đai `Ø 5.3 m`, dày `0.7 m` | Decor tối màu, đồng thời đánh dấu 2–3 khúc gãy đẹp khi đập mái kho | `bgW2`/`bgE2` |
| Mái chóp nón | `27.0 → 30.0` | Đáy `Ø 5.8 m`, cao `3.0 m` | `g7roofL` | `bgW2`/`bgE2` |

### F, G · Hai silo gỗ trước (`g7uStaveSilo`) — Tâm `(∓5.13, +5.10)`, `φ = ∓20°` (`R = 15.0 m` từ kho), cao **24.0 m**, ~60 khối/silo
| Tầng / Phần | `y0 → y1` (m) | Kích thước (theo trục cục bộ xoay `φ`) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 4 chân gỗ chữ nhật xoay vào kho | `0.0 → 6.0` | Khung chân **`5.5 m` (trong–ngoài) × `6.5 m` (ngang)**. Chân trong F: `(−7.24, +2.40)` & `(−1.14, +4.62)`; chân trong G: `(+1.14, +4.62)` & `(+7.24, +2.40)` | `wpost` (**TRỤ CHỊU LỰC**, 2 chân trong lộ 100 % ở cả 2 dấu 45°) | `bgF1`/`bgG1` |
| Thân silo ván dọc trụ tròn | `6.0 → 21.5` | Đường kính **`Ø 4.5 m`** (thấp hơn W/E 6 m để không che nhà kho A) | `wwall`/`mdW` + 3 đai tối ở `10.0, 14.5, 19.0 m` | `bgF2`/`bgG2` |
| Mái chóp nón | `21.5 → 24.0` | Đáy `Ø 5.2 m`, cao `2.5 m` | `g7roofL` | `bgF2`/`bgG2` |

## 3. Bảng màu & vật liệu (sRGB, gỗ + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Tầng đế nhà kho A | `bk` / `bkw` | `#B84E38` (gạch đỏ) + góc đá `#D8D0C2` | Kế thừa bài học gạch từ L4 |
| Tầng trên nhà kho A | `wwall` | `#BA342C` (đỏ sơn nông trại) + nẹp `#F5F0E4` | Điểm nhấn thị giác ấm áp ở trung tâm |
| Mái bát giác & mái silo | `g7roofL` | `#70767E` (ván lợp xám trung tính) | Tách rõ khối mái khỏi thân đỏ & gỗ nâu |
| Chòi thông gió đỉnh kho | decor / `wwall` | `#F5F0E4` (trắng ngà) | Bắt mắt ở đỉnh 18 m, dễ thấy khoảnh khắc bị W/E đập gãy |
| Silo bên W/E & silo trước F/G | `wwall` | W/E `#B07C4C` (gỗ mật ong), F/G `#D8B07A` (gỗ sáng hơn nhẹ) | Phân lớp chiều sâu tự nhiên giữa cặp trước và cặp bên |
| 4 chân silo & 3 đai sắt | `wpost` / decor | Chân `#6A3626` (nâu đỏ), đai `#363A42` (sắt tối) | Đai sắt tạo nhịp dọc cho thân trụ mảnh |

## 4. Lưu ý dựng cho Claude (U-42)
- **Dung sai che khuất rất nhạy (`±0.5 m` / `±2°`):** giữ chính xác công thức cung `(R sin φ, −9 + R cos φ)` và kích thước chân `5.5 × 6.5 m` cho F/G. Dựng xong bắt buộc chạy lại `python3 unity/levels-gd/occ45.py` trên toạ độ thực; nếu vướng thì chỉ tinh chỉnh xoay F/G 1–2° hoặc dời 0.5 m dọc cung.
- **Tầm phủ đổ vào tâm kho:** chân trong W/E cách tâm kho `11.25 m` (silo cao `30 m` → dư sức phủ trọn qua tâm kho); chân trong F/G cách tâm kho `12.25 m` (silo cao `24 m` → đập thẳng mặt trước và mái kho).
- **Trụ gạch kho A chủ ý bị che lúc mở màn:** người chơi nhìn thấy 8/8 chân trong của 4 silo, buộc dùng hiệu ứng "cánh hoa khép" (8/11 TNT = 73 %) để sập kho mà không cần đục tường gạch trước; còn dư 3 TNT cho đợt 2 nếu sót.
- **Đứng yên 8 s:** kiểm kỹ 8 tấm mái chóp bát giác không bị trượt trên tầng gỗ (tăng ma sát/liên kết mái).
