# U40 · Twin Stage (Slot 40 · L40 · BOSS · CUỐI KHU 4 · SÀN CHUYỂN #13) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-211 · U-237)

Nguồn spec: `unity/levels-gd/U40/1-GD-SPEC.md` (Claude `U-236` lô L40–L49, bậc **Boss (B)**, chặng **bê tông + thép** cuối khu 4, sau L39 Nghỉ *Block Party* và trước L41 Nghỉ *Harbour Hall*; kết cấu U-99 **#13 sàn chuyển tầng** + **#05 nhà xanh chắn hướng đổ dễ**, 0 thùng đỏ, 0 cơ chế mới, bài học `L4 phá trên`, 32 TNT).
Hồ sơ tham khảo tiền spec: `unity/.loop/reports/u237-20261229-L40-49-arch-ref.md` §2–§3.1.
Bãi vàng: tâm `(0, 0)`, bán kính `r = 19.0 m` (toạ độ web §4: `T (−4.0, −2.0)` đế `12×12 → 12.81 m` / sàn chuyển `13×13 → 13.51 m`, `S (−4.0, +11.0)` `11×6 → 16.92 m`, `K (+10.0, −2.0)` `6×6 → 13.93 m`, `far = 16.92 m ≤ 17.7 m` — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211`** (tầng trệt kín tường + sảnh kính cho cả `T` và `S`, **0 cột trần**), **Gate 10 chống lặp hình** (từ 9 khối gạch thấp đa sắc `L39` sang 1 đại tháp `64 m` đá kem – đồng – kính rêu), và **khế ước màu `STYLE-GUIDE §0`** (không kính/sơn xanh dương trên `T` và `S` để nhà xanh `K` nổi bật tuyệt đối).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`, mọi ảnh `≤ 1 MB`)
| File | Nội dung |
|---|---|
| `twin-stage-concept.png` | Phối cảnh diorama 3/4 nắng sáng (`1024×1024`): đại tháp `T` (`64 m`) chia 2 chặng bằng băng sàn chuyển đồng sẫm `#7B5D3F` gờ sâm-panh `#C8B08E` đua rộng phía trên tầng kỹ thuật lõm tối lộ rõ `3/4` trụ góc bê tông sáng; đế dưới travertine kem `#E4D8C4` có sảnh kính 2 tầng kín; thân trên kính rêu `#2D5A68` kẹp vây sâm-panh `#D4B57E`; phía trước là sảnh hội nghị `S` (`20 m`) và bên phải là thư viện nhà xanh `K` (`9 m`, khiên vàng) |
| `twin-stage-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: đủ `T` (`64 m`: đế `0–24 m`, tầng kỹ thuật `24–28 m` 4 trụ `1.4 m`, sàn chuyển `28–31 m` dày `3 m` đua `+1.5 m`, thân trên `31–64 m`), `K` (`9 m`, khe `5 m`) và mặt cắt `+Z` `S` (`20 m`, khe `4 m`) |
| `twin-stage-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): Cao ốc bệ chuyển tầng travertine – đồng – kính rêu vây sâm-panh + sảnh `S` + nhà xanh `K` |
| `twin-stage-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): Tầng chuyển giàn thép chữ X xám đậm — lặp ngôn ngữ thép tối của `L38 Braced Tower` |
| `twin-stage-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): Tháp bậc thang đá xám đơn sắc — khó đọc ranh giới sàn chuyển `#13` ở cỡ điện thoại `393 px` |
| `twin-stage-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` theo **toạ độ web §4**: `T (−4, −2)`, `S (−4, +11)`, `K (+10, −2)`, Pad `(0, 0) r = 19 m`, dấu `×2` trên 4 trụ tầng kỹ thuật, mũi tên xanh Đợt 2 ngã `+Z` qua khe `4 m` đè `S`, mũi tên đỏ bẫy OOPS `+X` qua khe `5 m` đè `K`, và tia camera 45° (`occ45` lộ `3/4` trụ ở cả 2 dấu) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Cao ốc bệ chuyển tầng travertine kem `#E4D8C4` + tầng kỹ thuật lam tối lộ 4 trụ bê tông sáng + băng sàn chuyển đồng sẫm `#7B5D3F` gờ sâm-panh `#C8B08E` đua `+1.5 m` + thân trên kính rêu `#2D5A68` kẹp vây `#D4B57E` + sảnh hội nghị `S` travertine + thư viện xanh `K`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Cao ốc bệ chuyển tầng travertine–đồng–kính rêu** | **Cao ốc văn phòng có tầng kỹ thuật đua rộng giữa thân; đọc sàn chuyển `#13` & 4 trụ mảnh trong 1 giây ở 393 px** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp tầng chuyển giàn thép chữ X | Đọc được tầng kỹ thuật nhưng toàn thân xám-thép tối lặp ngôn ngữ `L38 Braced Tower` ngay trước đó (Gate 10) | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp bậc thang đá xám đơn sắc | Bậc chuyển mềm và đồng màu làm mờ ranh giới sàn chuyển `#13` trên màn hình điện thoại `393 px` | 3 | 4 | 4 | 3 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc cơ chế `#13` trong 1 giây không cần chữ:** Toàn thân tháp tách rạch ròi 3 lớp tương phản mạnh — đế sáng ấm (`#E4D8C4`) → eo kỹ thuật lùi tối (`#33414D`) làm bật **4 trụ góc bê tông sáng `1.4 m`** → băng sàn chuyển dày `3 m` màu đồng sẫm (`#7B5D3F`) đua rộng `+1.5 m` mỗi phía → thân kính rêu (`#2D5A68`) vươn lên `64 m`. Người chơi thấy ngay sức nặng phía trên "eo mảnh" ở cao độ `24–28 m`.
2. **Bảo vệ ngữ nghĩa màu nhà xanh `K` (`STYLE-GUIDE §0`):** Toàn bộ kính của `T` và `S` dùng tông xanh rêu sẫm (`#2D5A68`, độ chệch sắc thái xa hẳn xanh cobalt `#2F56C4` của `K`), triệt tiêu 100 % rủi ro nhầm toà mục tiêu với nhà xanh bảo vệ.
3. **Tách biệt Gate 10 & tuân `U-211`:** Đối lập hoàn toàn với `L39 Block Party` (9 khối gạch thấp) và `L38 Braced Tower` (thép xám-đen), đồng thời tầng trệt của cả `T` và `S` đều kín tường + sảnh kính (`P.gwall`, 0 cột trần).

## 2. Kích thước dựng hình (mét) cho builder U-236 (theo PA1 chọn & toạ độ web §4)

### T · Tháp chuyển tầng 2 chặng — Tâm `(−4.0, −2.0)`, cao **64.0 m**, ~80 % khối lượng
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & kết cấu (khớp §2) |
|---|---|---|---|
| Nửa dưới (đế, ~45 %) | `0.0 → 24.0` | `12.0 × 12.0` | 4 trụ góc bê tông `2.4 m` + tường tầng trệt kín + sảnh kính 2 tầng `0–7.5 m` (`P.gwall`, **0 cột trần U-211**), `stiff-tip pierTnt 3`; 3 đoạn thân cửa băng ngang + lõi `3 × 3`. Key vật liệu: `lower` |
| Tầng kỹ thuật (điểm yếu `#13`) | `24.0 → 28.0` (`4 m`) | `10.0 × 10.0` (lùi `1 m` mỗi cạnh) | **4 trụ góc bê tông `1.4 m`** đặt ở `(−4 ± 4.3, −2 ± 4.3)`, `pierTnt 2` (`1 TNT` không gãy, `2 TNT` gãy) + lõi `2 × 2` (`chp 6`) bọc lam tối. Key vật liệu: `mech` / `pier` |
| Sàn chuyển tầng (`#13`, ~5 %) | `28.0 → 31.0` (`3 m`) | `13.0 × 13.0` (đua `+1.5 m` so với tầng KT, `+0.5 m` so với đế) | 1 khối bê tông `hp ×4` (chỉ rơi chứ không vỡ khi đứng), băng ốp đồng sẫm + gờ sâm-panh đua rõ. Key vật liệu: `slab` |
| Nửa trên (~30 %) | `31.0 → 64.0` (`33 m`) | Thân `9.0 × 9.0` (`31–57 m`), thu bậc đỉnh `7.6 × 7.6` (`57–61 m`), phòng máy `5.0 × 5.0` (`61–64 m`) | 4 trụ góc + 4 đoạn thân, `stiff-tip pierTnt 2` (đợt 2 hạ được bằng `2+2` trụ `+z`); kính rêu + vây sâm-panh đứng. Key vật liệu: `upper` |

### S & K · Sảnh hội nghị & Thư viện nhà xanh — toạ độ web §4
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Vai & tầng trệt (`U-211`) |
|---|---|---|---|---|
| **S · Sảnh hội nghị** (~20 %) | `(−4.0, +11.0)` | `11.0 × 6.0` (khe `T–S = 4.0 m`, `z = 4..8`) | `20.0` | `g7uPilotis band` có tường tầng trệt + kính mặt tiền (`0` cột trần), 3 đoạn, `pierTnt 2`, mái phẳng đua đồng; đón cú ngã `+Z` ở Đợt 2 |
| **K · Thư viện nhỏ (`keep`)** | `(+10.0, −2.0)` | `6.0 × 6.0` (khe `T–K = 5.0 m`, `x = 2..7`) | `9.0` | `keep: true`, `keepMax = 5 %`; đặt ngay mặt `x+` bẫy của `T` (dồn chân đế `x+` → `T` ngã `+X` đè `K` → OOPS) |

## 3. Bảng màu & tách key vật liệu (sRGB, chặng bê tông + thép, cho `CityBackdrop.cs`)
| Bộ phận | Key vật liệu đề nghị | Mã màu sRGB (hex) | Texture Unity sẵn có | Ghi chú |
|---|---|---|---|---|
| Đế dưới `T` (`0–24 m`) | `lower` / `stone` | Travertine chính `#E4D8C4` · trụ góc `#D5C6AE` · kính sảnh `#223845` | `tx-stone` / `tx-concrete` | Sáng ấm, tương phản mạnh với lam tối tầng kỹ thuật |
| Tầng kỹ thuật (`24–28 m`) | `mech` / `pier` | Lam lõi tối `#33414D` · **4 trụ góc lộ `#EAE2D3`** | `tx-concrete` / `tx-pier` | Trụ sáng đặt trên nền lõi tối để hút mắt ngay ở `393 px` |
| Sàn chuyển (`28–31 m`) | `slab` / `bronze` | Băng đồng sẫm `#7B5D3F` · gờ trên/dưới `#C8B08E` · ô lõm `#553D26` | `tx-steel` / `tx-stone` | Đường cắt ngang đậm nhất trên toàn toà tháp |
| Nửa trên `T` (`31–64 m`) | `upper` / `glass` | Kính rêu `#2D5A68` · vây sâm-panh `#D4B57E` · đai sàn `#74583B` | `WindowGlass` + `tx-steel` | **0 sắc xanh dương** (tránh nhầm `K`) |
| Sảnh hội nghị `S` (`20 m`) | `hall` / `stone` | Tường kem `#E8DEC9` · mái đua đồng `#7B5D3F` · kính rêu `#2D5A68` | `tx-stone` + `WindowGlass` | Đồng ngôn ngữ đế `T`, tạo cụm công trình thống nhất |
| Thư viện xanh `K` (`9 m`) | `keep` (có sẵn) | Tường `#D9E8FF` · mái `#2F56C4` · khiên vàng `#F5C443` | Shader `keep` sẵn có | Giữ nguyên chuẩn bảo vệ toàn game |

## 4. Kiểm toán hình học `occ45`, bãi vàng & lưu ý dựng cho Claude (`U-236`)
- **Bãi vàng (`U-52`):** Kiểm bằng `occ45.far(S)` trên toạ độ thật §4 → **`16.92 m ≤ 17.7 m`** (Pad `r = 19 m`): `T_base = 12.81 m`, `T_slab = 13.51 m`, `S = 16.92 m`, `K = 13.93 m`. **100 % sạch bãi.**
- **Che khuất 45° (`occ45`, pitch `20.6°`, `y = 24.8 / 26.0 / 27.2 m`):**
  - **Cam Web `+X+Z` (góc mở màn):** lộ **`3/4` trụ tầng kỹ thuật** (`+x+z`, `+x−z`, `−x+z` đều `67 %` lộ — chỉ mép đỉnh hơi khuất dưới gờ đua `+1.5 m` của sàn chuyển, **`0` bị `S` hay `K` che**); trụ góc sau `−x−z` lộ ngay khi xoay 90°.
  - **Cam Unity `−X+Z`:** lộ **`3/4` trụ** (`+x+z`, `−x+z`, `−x−z` đều `67 %` lộ). Đạt 100 % chuẩn §4 (`≥ 1` trụ lộ cho mọi cặp `x+`/`z+` ở cả 2 dấu).
  - **Mặt bẫy `x+` chân đế (`x = +2.0`):** lộ `100 %` ở `z = −2.0..+2.5` tại `y = 1.5–8.0 m` (`K` chỉ che thấp góc `z = −6.5`), giữ nguyên tính mời gọi của bẫy OOPS.
- **Tách key vật liệu cho skin sau khi dựng:** Đề nghị builder gán tách `lower` / `slab` / `upper` (hoặc `bid` / `k` phân biệt theo độ cao `y < 24`, `24..28`, `28..31`, `> 31`) để Gemini phủ skin `CityBackdrop.cs` đúng bảng màu PA1 mà không cần sửa JSON.
- **Phương án dự phòng PhysX (`§7.1`):** Nếu thử 5 lượt Unity mà `#13` bị trượt/nảy khỏi đế hoặc phá `< 30 %` đế và phải chuyển sang `#01 + #05 + #06`, toàn bộ bảng màu PA1 (travertine – đồng – kính rêu + sảnh `S` + nhà xanh `K`) vẫn giữ nguyên 100 % không cần vẽ lại.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (`393 px`) | **5/5** | Sàn chuyển đồng dày 3 m + eo kỹ thuật tối 4 trụ sáng + nhà xanh `K` đọc ra ngay trong 1 giây |
| Chi tiết đặc trưng (`≥ 3`) | **5/5** | Băng sàn chuyển có ô lõm đồng & gờ sâm-panh, 4 trụ tầng kỹ thuật trên nền lam tối, vây đứng kính rêu thu bậc đỉnh, sảnh `S` mái đua & nhà xanh khiên vàng |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Đại tháp `64 m` sừng sững trên sảnh `20 m` và thư viện `9 m`, xứng tầm Boss chốt Khu 4 |
| Không phải đồ chơi / hộp xếp | **5/5** | Cao ốc văn phòng + sảnh hội nghị hiện đại có tầng trệt sảnh kính kín (`U-211`), chia nhịp mặt đứng chuẩn kiến trúc |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm `P4` & hoàn thiện skin `CityBackdrop.cs` ngay khi Claude chốt `L40.json` trên Unity |
