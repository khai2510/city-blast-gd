# U38 · Braced Tower (Slot 38 · L38 · KHÓ · THÁP GIẰNG THÉP) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-200 · U-211)

Nguồn spec: `unity/levels-gd/U38/1-GD-SPEC.md` (cập nhật **v2 §9 PREP 150**, bậc **Khó (H)**, chặng bê tông + thép khu 4, sau L37 Thường và trước L39 Nghỉ; kết cấu U-99 **#10 khung giằng thép** + **#01 trụ cứng dồn bom**; 26 TNT, 0 toà xanh, 0 thùng đỏ).
Bãi vàng v2: tâm `(0, 0)`, bán kính `r = 18 m` (toạ độ v2: `T (−7.0, 7.5) 10×10 → 17.33 m`, `H (7.5, 7.5) 8×8 → 16.26 m`, `K (5.0, −12.0) 7×6 → 17.24 m`, `farT = 17.3 m ≤ 18 m` — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211` (Khai 22/12 23h)**, **cổng `U-216`** & **Gate 10 chống lặp hình L22/L29**: tầng trệt `H` và `K` dùng tường + mặt kính cửa hàng (`P.gwall`, 0 cột trần), đổi hẳn ngôn ngữ mặt đứng khỏi L29/L22 sang khối giao dịch đá-đồng cửa băng ngang (`H`) và khách sạn ban công đất nung-kem có sảnh vòm (`K`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`)
| File | Nội dung |
|---|---|
| `braced-tower-concept.png` | Phối cảnh diorama 3/4 nắng sáng: tháp kính xanh biển sẫm 66 m bọc khung giằng chữ X thép xám-than có cột ăng-ten đầu đỏ, tầng trệt lộ duy nhất **1 trụ bê tông cốp pha sáng màu cực to** đỡ phần công-xôn mặt `+x`; phía trước là khối giao dịch `H` (`26 m`) đá kem-đồng cửa băng ngang và cụm tách rời là khách sạn `K` (`32 m`) ban công đất nung-kem có khối đế tường-kính thật (`U-211`) |
| `braced-tower-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: đủ `T` (`66 m`, tách rõ khung thép giằng X `ftnt = 11` ở `−x` vs trụ bê tông đơn độc `2.6 m` `×4` ở `+x`), `H` (`26 m`), và `K` (`32 m`, ghi rõ khe tách `11.5 m` theo v2 §9) |
| `braced-tower-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp kính xanh biển giằng chữ X thép xám-than + trụ bê tông cốp pha + `H` đá-đồng + `K` khách sạn ban công đất nung-kem |
| `braced-tower-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp lưới mắt cáo diagrid thép đen + mặt trước bê tông trơn |
| `braced-tower-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp khung thép đỏ sẫm giằng chữ K kiểu nhà xưởng cải tạo |
| `braced-tower-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` theo **toạ độ v2 §9**: `T (−7, 7.5)`, `H (7.5, 7.5)`, `K (5, −12)`, Pad `(0, 0) r = 18 m`, mũi tên `×4` trụ `+x` đổ đè `H` (`72.1 %`), khe `11.5 m` chặn `T` quét `K`, mũi tên `2+2` hạ riêng `K`, và tia camera 45° (`occ45 = 1/1`) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp kính xanh biển sẫm giằng chữ X thép xám-than 66 m + 1 trụ bê tông cốp pha sáng mặt `+x` + Khối giao dịch `H` đá kem-đồng + Khách sạn `K` ban công đất nung-kem tầng trệt đặc-kính, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp giằng X thép xám-than + Trụ BT cốp pha + H/K mới** | **Đọc ngay "thép bất khuất vs 1 trụ bê tông" ở 393 px; H/K tách hẳn L29/L22 & sạch U-211** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp lưới mắt cáo diagrid thép đen | Lưới chéo phủ dày mặt kính hơi rối khi thu nhỏ 393 px, làm mờ đường đọc giữa mặt thép và mặt mềm | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp khung thép đỏ sẫm giằng chữ K | Thép sơn đỏ sẫm dễ làm người chơi tưởng gạch đỏ (mềm) thay vì thép cứng | 3 | 4 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Ngôn ngữ vật liệu không cần chữ:** Khung thép chữ X màu xám-than đậm (`#475569` / `#2B3A4B`) bao bọc 3 mặt truyền cảm giác cứng nặng ngay tức thì (đúng bài *"Steel holds"*), trong khi **trụ bê tông cốp pha sáng (`#E2DFD7`)** rộng `2.6 m` đứng đơn độc ở mặt `+x` dưới sảnh kính tối đóng vai tâm điểm hút mắt, mời người chơi dồn chồng `×4` TNT.
2. **Thay sạch mặt đứng `H` và `K` (Gate 10 + `U-211`):** Bỏ hoàn toàn 4 cột trần và diện mạo mượn từ L29/L22; `H` chuyển sang khối giao dịch đá kem-đồng có cửa băng mảnh + sảnh kính mặt `+z/+x`, còn `K` là khách sạn ban công đất nung-kem có mái giàn thép nhẹ + khối đế cửa hàng vòm mặt `+z`.
3. **Loại PA2 & PA3:** PA2 bị rối lưới chéo ở cỡ màn hình điện thoại; PA3 dùng thép sơn đỏ gây hiểu lầm là gạch dễ phá.

## 2. Kích thước dựng hình (mét) cho builder U-200 (theo PA1 chọn & toạ độ v2 §9)

### T · Tháp giằng thép chủ lực — Tâm v2 `(−7.0, 7.5)`, cao **66.0 m**, ~72 % khối lượng
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt công-xôn (`−x` thép, `+x` 1 trụ BT) | `0.0 → 8.0` | `10.0 × 10.0`: mặt `−x` khung thép đặc (`ftnt = 11`); mặt `+x` **1 trụ bê tông `2.6 m`** (`×4 TNT`, ×3 không gãy) giữa sảnh kính tối | Điểm yếu duy nhất dễ đọc; lưu ý thiết kế bản lề/neo chân thép `−x` để khi trụ `+x` gãy, thân T quay nghiêng `+x` (`shiftAt10 ≤ 1.5 m`, pass `m6phys 38:S`) |
| Thân tháp kính giằng thép chữ X | `8.0 → 60.0` | `10.0 × 10.0`, 5 tầng giằng X lộ ngoài mặt `−x`/`±z`, cột góc thép đinh tán, sàn chuyển `y = 8 m` `hp ×4` | Kính xanh biển sẫm `#265070` + giằng thép `#475569` + gờ sàn `#94A3B8` |
| Phòng máy & ăng-ten đầu đỏ (decor) | `60.0 → 66.0` | Phòng máy `6.0 × 6.0 m` + ăng-ten cao `6 m` chóp đèn đỏ | Tạo hình bóng cao ốc tài chính rõ nét ở góc mở 45° |

### H & K · Khối giao dịch & Khách sạn ban công — toạ độ v2 §9, ~28 % khối lượng tổng
| Toà | Tâm v2 `(x, z)` | Mặt bằng (m) | Cao (m) | Tầng trệt `0–5 m` (`U-211`) & vai |
|---|---|---|---|---|
| **H · Khối giao dịch** | `(7.5, 7.5)` | `8.0 × 8.0` (khe `T–H = 5.5 m`) | `26.0` | Tường đá kem + mặt kính cửa hàng `+z` & `+x` (`P.gwall`, 0 cột trần); đón cú đổ `+x` của `T` (`15 %`) |
| **K · Khách sạn ban công** | `(5.0, −12.0)` | `7.0 × 6.0` (khe từ dải đổ `T = 11.5 m`) | `32.0` | Khối đế đá kem + mặt kính cửa hàng `+z` (`P.gwall`, 0 cột trần); tách xa ngoài tầm `T` để buộc dùng `2+2 TNT` riêng (`13 %`) |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông + thép, tách biệt L22/L29/L37)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Khung giằng X & cột góc `T` | `steel` | Thép chính `#475569` · khung viền `#2B3A4B` · gờ sàn `#94A3B8` | Xám-than kim loại lì, tách hẳn màu bê tông sáng |
| Kính tháp `T` & sảnh tối | `glass` | Kính thân `#265070` · sảnh âm `#1E3042` | Tạo nền đậm để làm bật giằng X và trụ bê tông |
| Trụ bê tông đơn độc mặt `+x` | `concrete` / `pier` | `#E2DFD7` (vạch cốp pha `#B8B2A6`) | Điểm sáng nổi nhất ở chân tháp `T` |
| `H` Khối giao dịch | `stone` / `concrete` | Đá kem `#DFD3BF` · khung đồng `#9A7B56` · kính `#2F516B` | Thay hẳn diện mạo L29 `P.band` cũ |
| `K` Khách sạn ban công | `brick` / `concrete` | Tường đất nung dịu `#C78363` · ban công kem `#F1E9DC` · kính `#2B5266` | Thay hẳn diện mạo L22 `P.bal` cũ, ấm và gọn mắt |

## 4. Lưu ý dựng & cổng kiểm M6 cho Claude (U-200 / U-216)
- **Gỡ lỗi FAIL `38:S SLIDE` (`test-20261223-0125.md`):** Khi trụ bê tông `+x` bị phá, thân trên `T` bị trượt ngang `shiftAt10 = 2.72 m` (> `1.50 m`) qua đầu khung thép `−x`. Về hình học/kết cấu phần chân: nên giữ mặt trên khối thép `−x` khớp gờ/bản lề vào sàn chuyển `y = 8 m` (hoặc chia 2 trụ thép góc `−x` bám sàn chuyển với độ ma sát/khớp ngang đủ giữ chân không trượt, trong khi vẫn tách mô-men xoay nghiêng về `+x`). Phần nhìn PA1 giữ nguyên hình bóng khung thép X bên ngoài nên không bị ảnh hưởng khi chỉnh kết cấu khớp chân.
- **Sạch cổng `m6gate.py`:** Với toạ độ v2 §9 + `P.gwall` cho `H/K` + `ftip` 6 từ (`"Steel holds. Pile TNT on concrete."`) + `dud` 5 từ (`"Steel holds. Find what breaks!"`), hồ sơ L38 đạt trọn các mục offline của `U-216`.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp kính giằng chữ X + 1 trụ bê tông sáng mặt `+x` đọc ra cơ chế ngay lập tức |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Giằng thép X đinh tán, ăng-ten đèn đỏ, trụ cốp pha đơn độc, khối H đồng-đá & K ban công vòm |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Cao ốc 66 m sừng sững bên cụm thấp 26 m / 32 m xứng tầm màn Khó đầu khu 4 |
| Không phải đồ chơi / hộp xếp | **5/5** | Công trình tài chính/đô thị thật, khối đế tường-kính trọn vẹn theo U-211 |
| Ảnh game khớp bản vẽ | *Chờ U-200* | Chấm sau khi Claude gỡ `38:S SLIDE` & chốt `L38.json` |
