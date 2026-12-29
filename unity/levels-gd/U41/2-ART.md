# U41 · Harbour Hall (Slot 41 · L41 · NGHỈ · MỞ KHU 5) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-236 · U-237 · U-211)

Nguồn spec: `unity/levels-gd/U41/1-GD-SPEC.md` (bậc **Nghỉ (R)**, mở đầu Khu 5 chặng bê tông + thép, ngay sau Boss `L40 Twin Stage` và trước Thường `L42 Back Court`; kết cấu domino tháp cao đổ dọc đại sảnh mái vòm dài; `24 TNT`, `0` nhà xanh `keep`, `0` thùng đỏ, không thẻ mới).
Bãi vàng §4: tâm `(0, 0)`, bán kính `r = 19 m` (`T` `9×9 m` tại `(−11.0, 0.0)` → `16.14 m`; `H` `19×10 m` tại `(+6.8, 0.0)` → `17.05 m`; khe `T–H = 3.8 m`; góc xa nhất **`17.05 m ≤ 17.7 m`** — **100 % sạch bãi U-52**).
Tuân thủ **luật `U-211`** (0 cột trần tầng trệt trên tháp `T`: tầng trệt dùng tường + vòm cửa gỗ-kính `P.gwall { shop: ['x+', 'z+'] }`), **khế ước màu `STYLE-GUIDE §0`** (không sơn/kính xanh dương đậm trên `T`/`H`, giữ ngôn ngữ màu sạch) và **Gate 10 chống lặp hình** (từ 1 đại tháp Boss đá–đồng trầm `L40` sang cảnh cảng biển sáng tươi tương phản dọc `60 m` – ngang `19 m`, khác hẳn sàn hở xám bê tông của `L29 Car Park Tower`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.0 px`, mỗi ảnh `≤ 650 KB < 1 MB`)
| File | Nội dung |
|---|---|
| `harbour-hall-concept.png` | Phối cảnh diorama 3/4 nắng sáng ven cảng (`+X, +Z`): tháp cảng `T` (`60 m`) gạch nung ấm `#C9785B` viền đá kem `#EFE7D8` tầng trệt sảnh vòm cửa gỗ–kính + chóp lồng kính đồng ngọc `#4A8C7D`; kế bên qua khe `3.8 m` là đại sảnh vòm mở `H` (`19×10×12.4 m`) gồm `5×2` trụ gạch, hàng vòm đá kem thông thoáng và **4 khoang mái vòm cong đồng ngọc `#528E82`** tách rõ bằng sườn bê tông & khe tối; ngoài bãi có cần cẩu cảng, cọc neo, thuyền nhỏ và đèn kè |
| `harbour-hall-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: đầy đủ `T` (`60 m`, tầng trệt `gwall` 0 cột trần, `2` trụ góc `+X`, vạch đai đá kem mỗi 3 tầng, lồng đỉnh đồng ngọc) và `H` (`19 m`, cao `12.4 m` gồm tầng vòm mở `9.0 m` + tấm mái nặng `1.6 m` + 4 vòm cong sườn nổi `1.8 m`) cùng mũi tên cú đổ dọc `+X` quét `4/4` khoang |
| `harbour-hall-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp cảng gạch nung `#C9785B` viền đá kem `#EFE7D8` + lồng đỉnh đồng ngọc `#4A8C7D`; đại sảnh vòm mở đá kem `#F2ECE0` + 4 khoang mái vòm đồng ngọc `#528E82` có sườn bê tông & khe tối |
| `harbour-hall-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): xưởng phà bê tông xám `#8B949E` + tháp kho tròn xám chì (quá xám nặng ngay sau màn Boss `L40`, thiếu sắc tươi của màn Nghỉ mở Khu 5 và làm mờ đường dẫn hướng đổ dọc) |
| `harbour-hall-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): bến du thuyền kính xanh dương `#2F6FD6` + tháp trắng (dễ lẫn ngôn ngữ xanh dương độc quyền của nhà xanh bảo vệ `keep` theo `STYLE-GUIDE §0`) |
| `harbour-hall-plan.png` | Mặt bằng tỷ lệ `1 m = 14.0 px` theo **toạ độ §4**: `T (−11.0, 0.0)` `9×9 m` (lộ `2` trụ `+X` tại `x = −6.5`), `H (+6.8, 0.0)` `19×10 m` chia đúng `4` khoang mái (`4.75 m`/khoang, `5×2` trụ gạch), khe `T–H = 3.8 m`, Pad `(0, 0) r = 19 m`, đường đổ thắng `+X` (`~33 m > 23 m` cuối sảnh), hướng sai `+Z` ra bến trống và kiểm toán tia camera `45°` `occ45` xuyên qua vòm mở (`4/4`) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp Cảng Gạch Nung Viền Đá Kem `60 m` & Đại Sảnh Vòm Mở 4 Khoang Đồng Ngọc Sườn Bê Tông `19×10×12.4 m`, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp gạch–đá kem + Đại sảnh vòm mở 4 khoang đồng ngọc** | **Đọc ngay trục đổ dọc `+X` và 4 khoang mái vòm ở `393 px`; tương phản sáng tươi sau Boss `L40`; `0` xanh dương** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Xưởng phà bê tông xám + Tháp kho tròn | Hơi xám nặng ngay sau Boss `L40`; thân trụ tròn khó đọc cặp chân mặt `+X` ở góc `45°` | 4 | 4 | 4 | 3 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Bến du thuyền kính xanh dương + Tháp trắng | Dùng nhiều kính xanh dương, vi phạm tinh thần tách màu nhà xanh bảo vệ `keep` (`STYLE-GUIDE §0`) | 4 | 3 | 4 | 3 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Dẫn mắt tức thì ở cỡ điện thoại (`393 px`):** Tháp cảng mảnh `60 m` màu gạch nung ấm `#C9785B` đặt ngay đầu trục, đối diện là đại sảnh vòm mở dài `19 m` với **4 khoang mái vòm đồng ngọc `#528E82`** ngăn cách bằng sườn bê tông sáng và khe tối sâu — người chơi nhìn `1` giây là muốn hạ cặp chân `+X` của tháp để xem tháp đè sập nối tiếp `4/4` khoang như sóng.
2. **Đảm bảo `occ45 = 4/4` nhờ vòm mở `P.open`:** Không có tường kín chắn tầm nhìn, hai trụ góc `+X` của tháp `T` lộ rõ xuyên qua nhịp vòm của `H` ở cả hai dấu góc `45°`, đồng thời giữ trọn quy tắc `U-211` (tầng trệt tháp `T` dùng tường sảnh cửa gỗ-kính `gwall`, không cột trần).
3. **Tách biệt hoàn toàn các màn liền kề (`Gate 10`):** Chuyển đổi sắc độ rõ rệt từ Boss `L40 Twin Stage` (đá travertine–đồng trầm) sang không khí cảng biển sáng tươi mở Khu 5, và tách biệt hoàn toàn với `L29 Car Park Tower` (bãi đỗ xe sàn hở xám lạnh).

## 2. Kích thước dựng hình (mét) khớp 100 % `U41/1-GD-SPEC.md` (§2, §4, §5)

### T · Tháp cảng chủ lực — Tâm `(−11.0, 0.0)`, cao **60.0 m**, ~60 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Tầng trệt & 4 trụ góc** | `0.0 → 9.0` | `9.0 × 9.0` (4 trụ góc `2.0 × 2.0 m`) | `g7uPilotis` 2×2 trụ bê tông `2.0 m` (`stiff-tip pierTnt 2`, `BaseRule n=2`), bọc tường sảnh vòm cửa gỗ–kính `gwall { shop: ['x+', 'z+'] }` (**0 cột trần U-211**). Đặt `2+2 TNT` mặt `+X` để đổ dọc `+X` lên `H`. |
| **Thân tháp gạch viền kem** | `9.0 → 52.0` | `9.0 × 9.0` (~9 đoạn lõi) | Tường gạch nung ấm `#C9785B` chạy đai đá kem `#EFE7D8` mỗi 3 tầng, ô cửa sổ đứng cao kính sẫm `#2E4A52` tạo nhịp chiều cao rõ ràng ở `393 px`. |
| **Đỉnh lồng kính – đồng ngọc** | `52.0 → 60.0` | Thu bậc `7.4×7.4` (`52–55 m`) + lồng `5.4×5.4` (`55–60 m`) + cột cờ | Chóp đồng patin `#4A8C7D` & khung đèn lồng sáng; khi tháp đổ `+X`, cụm đỉnh rơi qua cuối sảnh tạo điểm nhấn wow. |

### H · Đại sảnh cảng vòm mở 4 khoang — Tâm `(+6.8, 0.0)`, `19.0 × 10.0 m`, cao **~12.4 m**, ~40 % khối lượng
| Bộ phận | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| **Hàng trụ & vòm mở (`P.open`)** | `0.0 → 9.0` | `19.0 (x: −2.7…+16.3) × 10.0 (z: −5.0…+5.0)` | 1 tầng cao `9.0 m`, `5 × 2` trụ gạch (`4` nhịp, `4.75 m`/khoang), `weak-tip pierTnt 1`; không có tường kín (diềm vòm, góc vòm đá kem `#F2ECE0`, bó vỉa là trang trí) nên `occ45` lộ `4/4` trụ `T`. |
| **4 tấm mái nặng (`g7uRoofK`)** | `9.0 → 10.6` | 4 tấm rời theo từng khoang (`dày 1.6 m`) | Mỗi khoang mang 1 tấm mái riêng nối bằng bond yếu; tháp `T` đè khoang 1 → gợn sóng domino sập `4/4` khoang trong `≤ 3 s`. |
| **4 vòm cong đồng ngọc (`P.vault`)** | `10.6 → 12.4` | 4 vòm cong + 5 gân sườn bê tông (`cao 1.8 m`) | Trang trí mái vòm đồng ngọc `#528E82` có sườn bê tông sáng `#D8D3C8` & khe bóng tối `#223F3B` giữa các khoang, đọc rõ từng khoang ở `393 px`. |

## 3. Kiểm toán che khuất `occ45` & Bãi vàng (`U-52`)
- **Bãi vàng (`Pad r = 19 m`):**
  - `T (−11.0, 0.0)` `9×9 m`: góc xa nhất `(−15.5, ±4.5)` = **`16.14 m ≤ 17.7 m`**.
  - `H (+6.8, 0.0)` `19×10 m`: góc xa nhất `(+16.3, ±5.0)` = **`17.05 m ≤ 17.7 m`**.
  - Khe `T–H = 3.8 m` (`−6.5 → −2.7`), tầm quét tháp `0.55 × 60 ≈ 33 m > 23 m` (từ chân `+X` của `T` tới đầu xa `H`).
- **Che khuất `occ45` (`pitch = 20.6°`):**
  - Nhờ `H` dùng **vòm mở `P.open` 4 khoang** (không tường kín), `occ45` đạt **`4/4` trên web (`+X+Z`)** và **`4/4` trên dấu ngược (`−X+Z`)** — cả `2` trụ `+X` của `T` lộ rõ qua nhịp vòm để người chơi đặt `2+2 TNT` ngay góc mở màn.

## 4. Bảng màu & vật liệu (sRGB, chặng bê tông + thép, tương thích `CityBackdrop.cs`)
| Bộ phận | Key / phần tử | Texture sẵn có | Mã màu sRGB | Ghi chú |
|---|---|---|---|---|
| Thân tháp `T` | Gạch cảng ấm | `tx-brick` | `#C9785B` · viền `#A85D43` | Gạch đất nung sáng ấm, không lẫn đỏ thùng nổ |
| Đai tầng `T` & vòm/tường trang trí `H` | Đá vôi kem | `tx-stone` | `#EFE7D8` / `#F2ECE0` | Tạo độ tươi sáng cho màn Nghỉ mở Khu 5 |
| Trụ tầng trệt `T` & gân sườn mái `H` | Bê tông sáng | `tx-concrete` / `tx-pier` | `#D8D3C8` / `#BDB7AA` | Tách rạch ròi 4 khoang vòm trên mái `H` |
| Mái vòm `H` & chóp lồng đỉnh `T` | Đồng patin xanh ngọc | `tx-steel` | `#528E82` / `#4A8C7D` | **0 xanh dương** (`STYLE-GUIDE §0`), đọc sắc ở `393 px` |
| Cửa sổ `T` & sảnh gỗ–kính `gwall` | Kính & gỗ cảng | `tx-glass` / `tx-wood` | Kính `#2E4A52` · Gỗ `#8C5A3C` | Đảm bảo tầng trệt `T` đầy đặn theo `U-211` |

## 5. Lưu ý phối hợp cho skin Unity (`U-237` sau khi Claude chốt `L41.json`)
1. `U41/1-GD-SPEC.md` §5 đã xác nhận builder `g7u.js` dùng `g7uMarket` (`P.open` + `P.vault`) và `g7uPilotis` (`P.pal`) với `61 khối / 116 bond / 424 trang trí`, web lời giải `94.9 %` đợt 1.
2. Sau khi Claude kiểm Unity & chốt `L41.json`, lượt skin `U-237` trong `CityBackdrop.cs` sẽ tinh chỉnh đúng sắc gạch `#C9785B`, đá kem `#EFE7D8/#F2ECE0`, mái vòm đồng ngọc `#528E82` và sườn bê tông sáng (tách rõ khe tối giữa 4 khoang), `0` đổi vật lý/JSON/collider.

## 6. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Cặp hình bóng tháp dọc `60 m` – đại sảnh ngang `19 m` với 4 vòm đồng ngọc tách sườn rõ rệt đọc ngay trong `1` giây |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Đai đá kem 3 tầng + chóp lồng kính đồng ngọc trên `T`, sảnh vòm cửa gỗ–kính `U-211`, hàng vòm mở `5×2` trụ & 4 vòm sườn nổi trên `H` |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp `60 m` đạt chuẩn Khu 5, tỷ lệ `5:1` với đại sảnh `12.4 m` tạo hiệu ứng đổ trùm cực đã mắt |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc nhà ga hàng hải & đại sảnh triển lãm ven cảng thật, `0` cột trần `T`, không tên thật/logo |
| Ảnh game khớp bản vẽ | *Chờ U-236* | Chấm sau khi Claude kiểm & chốt `L41.json` trên Unity |
