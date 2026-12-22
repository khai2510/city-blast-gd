# U37 · Office Row (Slot 37 · L37 · THƯỜNG · THÁP LƯỚI LAM ĐỔ DỌC DÃY DOMINO) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-200 · U-211)

Nguồn spec: `unity/levels-gd/U37/1-GD-SPEC.md` (U-200 lô L37–45, bậc **Thường (N)** — mở lô sau màn Nghỉ L36, trước màn Khó L38; kết cấu U-99 **#08 lõi đổ quét khối phụ** + **#01 trụ cứng dồn bom** `pierTnt = 3`, 24 TNT, 3 đợt; cập nhật luật **U-211** Khai 22/12 23h: tầng trệt dùng sảnh kính + tường xây `P.gwall`, KHÔNG để 4 cột chân trần trơ trọi).
Bãi vàng: tâm `(0, 0)`, bán kính `r = 19 m` (kiểm toán góc xa nhất: `T (−10.5, 3.5) 9×9` = `17.09 m`, `O1 (−1.0, −3.0) 5×10` = `8.14 m`, `O2 (6.0, −3.0) 5×10` = `11.67 m`, `O3 (13.0, −3.0) 5×10` = `17.44 m` — **100 % nằm gọn trong `r = 19 m`**, `far = 18.4 m`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.0 px`, mặt bằng `1 m = 14.0 px`)
| File | Nội dung |
|---|---|
| `office-row-concept.png` | Phối cảnh diorama 3/4 nắng sáng cụm văn phòng thập niên 60: tháp lưới lam bê tông cao `64 m` đội phòng máy + mái buồm cong ở đầu trái `T`, tầng trệt sảnh kính xanh-ngọc ôm trong khung trụ góc bê tông lớn (`U-211`); bên phải trải dài dãy 3 khối văn phòng mỏng `O1/O2/O3` thấp dần (`30 / 26 / 22 m`) tạo bậc domino rõ nét |
| `office-row-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.0 px`: vẽ chính diện trục `X` (`T` cao `64 m`, khe `2.5 m`, `O1` `30 m`, khe `2.0 m`, `O2` `26 m`, khe `2.0 m`, `O3` `22 m`), ghi rõ vai từng tầng (sảnh kính + 2 trụ góc chịu lực `x+` `pierTnt = 3`, thân 8 đoạn lưới lam bê tông, phòng máy + mái buồm cong) và mũi tên hướng đổ `+x` |
| `office-row-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp lưới lam bê tông sáng + kính xanh-ngọc + điểm nhấn dải nâu đất ấm + mái buồm cong & dãy 3 khối văn phòng mỏng đồng bộ |
| `office-row-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp kính khung đen-than + dãy 3 khối căn hộ ban công ngang |
| `office-row-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp bê tông "bánh quế" ô cửa vuông sâu + dãy cửa hàng 2–4 tầng mái hiên trơn |
| `office-row-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px`: `Pad (0, 0) r = 19 m`, toạ độ `T (−10.5, 3.5)`, `O1 (−1.0, −3.0)`, `O2 (6.0, −3.0)`, `O3 (13.0, −3.0)` (lệch `z` để lộ 100 % 2 trụ góc `T:x+` từ góc camera `45°` mở màn), vị trí lời giải mẫu `3 + 3 TNT` (2 chồng ×3 trên mặt `x+` của `T`) và trục đổ domino `+x` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp lưới lam bê tông sáng `64 m` đội mái buồm cong + tầng trệt sảnh kính tường xây `U-211` lộ 2 trụ góc `x+` + dãy 3 văn phòng mỏng thấp dần `30 / 26 / 22 m` điểm nhấn dải nâu đất ấm, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp lưới lam + Mái buồm + Dãy văn phòng mỏng** | **Biểu tượng văn phòng thập niên 60 sang, đọc tức thì bậc thang domino ở 393 px, tách hẳn bảng màu L21 & L24** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp kính khung đen + Căn hộ ban công | Khung đen-kính tối chìm trên nền bóng và lẫn ngôn ngữ tháp giằng thép L38 kế tiếp | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp "bánh quế" + Cửa hàng mái hiên trơn | Dãy cửa hàng mái hiên quá thấp, lệch tỷ lệ với tháp 64 m nên yếu hiệu ứng domino | 3 | 4 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc chuỗi domino & điểm đặt bom trong 1 giây ở `393 px`:** Hình bóng bậc thang `64 → 30 → 26 → 22 m` tạo trục đổ `+x` không cần chữ. Tầng trệt `T` tuân thủ luật **U-211** (sảnh kính xanh-ngọc + tường nền, không còn 4 chân trơ trọi) nhưng hai trụ góc bê tông `2.0 × 2.0 m` mặt `x+` vẫn nổi bật rõ ràng nhờ tương phản sáng-tối với kính sảnh.
2. **Chống lặp hình (Gate 10 vs L21 / L24 / L38):** Tách hẳn L21 (xám lạnh) và L24 (kem-be) bằng bảng màu bê tông đá vôi sáng `#DFE3E8` + kính xanh-ngọc `#2F6E8E` + dải spandrel nâu đất ấm `#C98B4B` + mái buồm cong thanh thoát; tránh khung thép tối để nhường đất cho L38 Braced Tower ngay màn sau.
3. **Loại PA2 & PA3:** PA2 dễ trùng ngôn ngữ thép-kính tối của L38; PA3 làm dãy phụ mất nhịp domino đồng điệu.

## 2. Kích thước dựng hình (mét) cho builder U-200 (theo PA1 chọn, áp luật U-211)

### T · Tháp văn phòng lưới lam — Tâm `(−10.5, 3.5)`, cao **64.0 m** (`~58 %` khối lượng)
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt sảnh kính + 2×2 trụ góc chịu lực (`U-211`) | `0.0 → 8.0` | `9.0 × 9.0` · trụ góc `2.0 × 2.0 m`, **`pierTnt = 3`** + tường sảnh kính `gwall: { shop: ['z+', 'x+'] }` | Bê tông `g7uPilotis` (`stiff-tip`): tầng trệt kín dáng sảnh văn phòng thật, 2 trụ mặt `x+` lộ rõ ở góc mở `45°` (đặt `3 + 3 TNT` hoặc 2 chồng ×3 để đẩy `T` đổ `+x`) |
| Thân tháp lưới lam 8 đoạn | `8.0 → 59.0` | `9.0 × 9.0` · 8 đoạn lõi `2 × 2` | Lưới lam bê tông đứng/ngang sâu trên kính xanh-ngọc, gờ sàn rõ từng tầng |
| Phòng máy + Mái "buồm" cong | `59.0 → 64.0` | `5.8 × 6.2` + mái buồm `7.4 × 5.2` (decor) | Chi tiết đỉnh nhận diện từ xa, tạo bóng đổ mềm và giữ khung gọn dưới HUD |

### O1, O2, O3 · Dãy 3 khối văn phòng mỏng thấp dần — Tâm `z = −3.0` (`~42 %` khối lượng)
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Tầng trệt (`U-211`) & vai |
|---|---|---|---|---|
| **O1** | `(−1.0, −3.0)` | `5.0 × 10.0` (khe `T–O1 = 2.5 m`) | **30.0** (4 đoạn) | `gh = 5.0 m`, `gwall: { shop: ['z+'] }`, `pierTnt = 2`, ~`16 %` KL — đón cú đổ trực diện từ `T` |
| **O2** | `(6.0, −3.0)` | `5.0 × 10.0` (khe `O1–O2 = 2.0 m`) | **26.0** (3 đoạn) | `gh = 5.0 m`, `gwall: { shop: ['z+'] }`, `pierTnt = 2`, ~`14 %` KL — ngã nối tiếp theo `O1` |
| **O3** | `(13.0, −3.0)` | `5.0 × 10.0` (khe `O2–O3 = 2.0 m`) | **22.0** (3 đoạn) | `gh = 5.0 m`, `gwall: { shop: ['z+'] }`, `pierTnt = 2`, ~`12 %` KL — chốt domino cuối dãy |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông khu 4 — chống lặp L21/L24/L38)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Lưới lam & gờ sàn tháp `T` | `concrete` | `#DFE3E8` · gờ sàn `#F1F5F9` | Bê tông đá vôi sáng, đọc nét lam dưới nắng 3/4 |
| Trụ góc chịu lực `T` (`pierTnt = 3`) | `pier` | `#7D8B99` · chân đế `#5A6774` | Đậm hơn thân để tách rõ điểm đặt TNT cạnh sảnh kính |
| Kính mặt đứng & sảnh `T`, `O1–O3` | `glass` | `#2F6E8E` · sảnh tối `#1E4B63` | Kính xanh-ngọc phản chiếu trời (đồng bộ `WindowGlass.shader`) |
| Thân & dải nhấn dãy `O1–O3` | `concrete` | Tường `#D6D9DF` · dải spandrel `#C98B4B` / `#4E7E8C` | Tách biệt rõ 3 nhịp domino, không lẫn xám trơn |
| Mái buồm cong & phòng máy | `concrete` | `#CBD5E1` · viền mái `#64748B` | Chi tiết đỉnh đặc trưng của `Office Row` |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-200)
- **Tương thích `U-211`:** Bản `PREP 151` (`b85f81d7`) đã gắn `gwall: { shop: ['z+', 'x+'] }` cho `T` và `gwall: { shop: ['z+'] }` cho `O1–O3`, giữ nguyên cột góc vật lý — khớp 100 % bản vẽ PA1.
- **Tầm nhìn góc `45°`:** Vì `O1–O3` lệch về `z = −3.0` trong khi `T` ở `z = +3.5`, cả 2 trụ góc `x+` của `T` (tại `z = 0.0` và `z = 7.0` theo trục toà) lộ 100 % từ góc mở màn không bị `O1` che.
- **Chống lặp hình (Gate 10):** Khi đánh bóng skin `U-43` cho L37 trong `CityBackdrop.cs`, dùng bảng màu đá vôi + kính xanh-ngọc + dải spandrel nâu đất ấm ở §3 để L37 không lặp vẻ xám lạnh của L21 hay kem của L24.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Hình bóng bậc thang `64 → 30 → 26 → 22 m` đọc tức thì là một hàng domino |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Lưới lam bê tông sâu, mái buồm cong + phòng máy, sảnh kính khung trụ góc `U-211`, dải spandrel phân tầng |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp `64 m` áp đảo gấp đôi dãy `O1–O3`, hứa hẹn cú đổ dài qua cả bãi |
| Không phải đồ chơi / hộp xếp | **5/5** | Ngôn ngữ kiến trúc văn phòng hiện đại thập niên 60 rõ ràng, tầng trệt có sảnh thật |
| Ảnh game khớp bản vẽ | *Chờ U-200/U-43* | Chấm chính thức sau khi L37 `U-211` chốt trong Unity |
