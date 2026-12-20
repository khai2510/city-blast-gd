# U26 · Harbour Control (Slot 26 · L26 · THƯỜNG · TOÀ XANH) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U26/1-GD-SPEC.md` (U-83 / U-76, bậc **Thường (N)** — màn mở đầu lô cuối `L26–L30`, kết hợp cơ chế U-99 **#05 toà xanh chặn hướng đổ thuận tay** + **#01 cột bê tông dồn bom**, không thẻ mới, toà đặt thẳng trên đất, 24 TNT).
Bãi vàng: tâm `(0, 3)`, bán kính `r = 19 m` (kiểm toán góc xa nhất: `H (−11.5, −6.0)` = `14.60 m`, `K1 (13.0, −8.5)` = `17.36 m`, `K2 (13.0, 11.0)` = `15.26 m`, `B (−10.0, 18.0)` = **`18.03 m ≤ 19 m`**; `0` chồng khối, `0` vi phạm bãi).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.5 px`)
| File | Nội dung |
|---|---|
| `harbour-control-concept.png` | Phối cảnh diorama 3/4 nắng sáng bến cảng: tháp điều hành bê tông 62 m thân vuông thon dần + 4 cột góc mở + buồng điều khiển kính xanh đua rộng nặng đầu & radar đỉnh, 2 kho container K1/K2 xếp container đỏ/xanh/vàng bên `+x`, và trạm y tế xanh B có chữ thập trơn (0 chữ) đứng tách riêng trên thảm cỏ `+z` |
| `harbour-control-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: tháp điều hành `H` `62 m` (54 m thân + 8 m buồng kính đua rộng `+1.5 m/bên` + radar), kho `K1` `14 m` & `K2` `12 m` chất container màu, trạm y tế xanh `B` `9 m` tách biệt |
| `harbour-control-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp điều hành cảng buồng kính nghiêng đua rộng + 2 kho container màu + trạm y tế xanh |
| `harbour-control-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp hoa tiêu bến phà + nhà kho hàng rời mái dốc |
| `harbour-control-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tháp quan sát sân bay nhỏ + 2 hangar mái vòm |
| `harbour-control-plan.png` | Mặt bằng tỷ lệ `1 m = 14.5 px`: mặt mở `+x` lộ 100 % 2 cột `H` → 4 TNT đẩy `H` đổ `+x` quét `K1 + K2`; trạm xanh `B` tách xa `+z` (khe `10.0 m`) nên cú đặt thử 1 TNT cột `z+` không OOPS tức thì |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp điều hành cảng bê tông 62 m buồng kính nghiêng đua rộng + 2 kho container màu K1/K2 + Trạm y tế xanh B, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp điều hành cảng + Kho container** | **Đậm chất cảng biển hiện đại, buồng kính nặng đầu & container màu đọc rõ ở 393 px** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp hoa tiêu bến phà + Kho hàng rời | Kho hàng rời mái xám đơn điệu, lặp cảm giác kho bến L19/L22 | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Tháp sân bay nhỏ + 2 hangar mái vòm | Lệch chủ đề "Harbour Control", mái vòm ít mảnh văng rời | 4 | 4 | 4 | 3 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Đọc dáng "nặng đầu" và khoảnh khắc "phê" tức thì ở 393 px:** Buồng kính xanh dương nghiêng ra ngoài rộng hơn thân `1.5 m` mỗi phía + radar đỉnh tạo hình chữ T ngược cực kỳ đặc trưng; khi đập xuống mái kho `K1/K2`, kính vỡ cùng container đỏ/xanh/vàng văng tung toé.
2. **Đúng luật curve-review L17 cho màn Thường có toà xanh:** Mặt thuận tay nhất ở góc mở `45°` là mặt `+x` (2 cột lộ 100 %, đổ vào `K1/K2`), còn trạm y tế xanh `B` mang chữ thập trắng trơn đứng riêng trên nền cỏ ở `+z` (khe `10 m`), người chơi nhận diện ngay không đổ về `+z` mà không bị phạt OOPS tức thì.
3. **Loại PA2 & PA3:** PA2 có kho hàng rời xám kém vui mắt hơn container nhiều màu; PA3 đi chệch chủ đề bến cảng của thẻ màn.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### H · Tháp điều hành cảng — Tâm `(−7.0, −2.0)`, cao **62.0 m**, ~150 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt mở (`openSkin`, 4 cột góc) | `0.0 → 9.0` | `9.0 × 8.0`, cột góc `2.0 × 2.0` | Bê tông **`pierTnt = 2`**, `BaseRule n = 2` → 4 TNT mặt `+x` đổ `+x` |
| Thân tháp vuông thon dần | `9.0 → 54.0` | `9.0 × 8.0` thu nhẹ lên `7.4 × 6.8` | Bê tông xám sáng + các khe cửa sổ đứng lệch tầng |
| Buồng điều khiển kính + Radar | `54.0 → 62.0` | `12.0 × 11.0` (đua `+1.5 m` mỗi phía) + radar tĩnh `4 m` | Sàn bê tông + kính `WindowGlass` nghiêng; ưu tiên giữ trọng tâm cân để không đổ chéo `+x+z` (§8) |

### K1, K2 · Hai kho container — Cao **14.0 m / 12.0 m**, ~160 khối tổng
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Vật liệu & vai |
|---|---|---|---|---|
| K1 · Kho container 1 | `(7.0, −4.0)` | `12.0 × 9.0` | `14.0` (9 m kho + 5 m container) | Bê tông nhẹ + mái gỗ `weak-tip` + container vật lý nhẹ tính điểm (đỏ/xanh/vàng) |
| K2 · Kho container 2 | `(8.0, 7.0)` | `10.0 × 8.0` | `12.0` (9.5 m kho + 2.5 m container) | Bê tông nhẹ + mái gỗ `weak-tip`; `H` đè nửa, cần ~4 TNT Đ2 (bỏ sót còn ~80 %) |

### B · Trạm y tế xanh (`keep`) — Tâm `(−6.0, 15.0)`, cao **9.0 m**, ~30 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Khối nhà trạm y tế bảo vệ | `0.0 → 9.0` | `8.0 × 6.0` | `keep` (màu xanh dương nhận diện + chữ thập trắng trơn, **0 chữ**), khe `H–B = 10.0 m` |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông + kính + toà xanh)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Thân tháp H & cột góc | `concrete` / `pier` | Thân `#CBD5E1` · cột `#94A3B8` · hốc sảnh `#334155` | Sạch, sáng, tương phản mạnh với kính xanh & container |
| Buồng kính H | `glass` | `#38BDF8` / `#0369A1` (`WindowGlass`) | Kính phản chiếu trời + vệt sáng chéo |
| Kho K1/K2 & Container | `concrete` / `wood` | Thân kho `#CBD5E1`/`#D6D3D1` · container `#EF4444` `#2563EB` `#F59E0B` `#0D9488` | Tạo điểm nổ màu sắc cực đã mắt |
| Trạm y tế B | `keep` | Xanh bảo vệ `#3B82F6` · chữ thập trắng `#FFFFFF` | Đọc ngay là công trình bảo vệ ở `393 px` |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi (`Pad (0, 3) r = 19 m`):** `H = 14.60 m`, `K1 = 17.36 m`, `K2 = 15.26 m`, `B = 18.03 m ≤ 19 m` (0 vi phạm bãi).
- **Kiểm toán khe & occ45:** `H–K1 = 3.5 m`, `K1–K2 = 2.5 m`, `H–B = 10.0 m`; góc mở 45° (`+X, +Z`) lộ 100 % cả 2 cột `+x` của `H` lẫn toàn bộ `B`.
- **Dự phòng §8:** Nếu `H` đổ hơi lệch chéo `+x+z` hướng về `B`, chuyển phần kính buồng đỉnh sang decor nhẹ hơn; nếu `H` đổ ngắn chưa tới `K2`, dời `K2` về `(6, 5)` vẫn giữ khe `K1–K2 ≥ 2.5 m`.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp buồng kính chữ T, container màu và trạm xanh chữ thập tách biệt cực rõ |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Buồng kính nghiêng đua rộng, radar đỉnh, container xếp 2 tầng màu rực rỡ |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp H 62 m (≥ 60 m chặng bê tông) áp đảo dãy kho 12–14 m & trạm 9 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Tổ hợp cảng biển hiện đại mạch lạc, có câu chuyện rõ |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng L26 trong Unity |
