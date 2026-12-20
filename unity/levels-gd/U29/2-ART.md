# U29 · Car Park Tower (Slot 29 · L29 · NGHỈ · SẬP BÁNH KẾP) — Hồ sơ bản vẽ kiến trúc (P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U29/1-GD-SPEC.md` (U-83 / U-76, bậc **Nghỉ (R)** — màn giải toả ngắn, phê, ≥ 70 % thắng Đợt 1 giữa Hard L28 và Boss L30, cơ chế U-99 **#08 lõi đổ quét khối phụ** mức nhẹ, 0 toà xanh, 0 thùng đỏ, toà đặt thẳng trên đất, 22 TNT).
Bãi vàng: tâm `(−1, 2)`, bán kính `r = 19 m` (kiểm toán góc xa nhất: `O (−14.5, −4.5)` = `14.98 m`, `C (15.5, −5.5)` = **`18.12 m ≤ 19 m`**, `V (6.5, 13.0)` = `13.31 m`; `0` chồng khối, `0` vi phạm bãi).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 10.5 px`, mặt bằng `1 m = 14.5 px`)
| File | Nội dung |
|---|---|
| `car-park-tower-concept.png` | Phối cảnh diorama 3/4 nắng sáng khu văn phòng hiện đại thập niên 70: tháp bê tông 60 m có dải cửa sổ băng ngang xen dải bê tông sáng & 4 cột góc mở tầng trệt, nhà xe bê tông 6 sàn hở dài nằm ngay bên phải chứa đầy xe đồ chơi màu sắc & đường dốc xoắn tròn ở đầu xa, cùng ki-ốt vé nhỏ ở tiền cảnh |
| `car-park-tower-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 10.5 px`: tháp văn phòng `O` `60 m` (dải cửa băng ngang + hộp kỹ thuật đỉnh + 4 cột mở), nhà xe 6 tầng hở `C` `18 m` (6 sàn mỏng `3 m/tầng` thấy xe màu + đường dốc xoắn tròn đầu `+x`), ki-ốt vé `V` `6 m` |
| `car-park-tower-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp văn phòng dải cửa ngang + nhà xe 6 sàn hở có đường dốc xoắn tròn & xe màu + ki-ốt vé |
| `car-park-tower-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): khách sạn tháp + bãi xe khung lộ không dốc xoắn |
| `car-park-tower-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): toà bưu điện hiện đại + nhà xe chở hàng kín mặt |
| `car-park-tower-plan.png` | Mặt bằng tỷ lệ `1 m = 14.5 px`: `O` `(−10, 0)` đổ `+x` dọc toàn bộ trục dài `18 m` của nhà xe `C` `(6.5, 0)` tạo chuỗi sập bánh kếp Đợt 1; ki-ốt `V` `(4, 11)` nằm ngoài hướng đổ (chỉ `5 %`, không bắt dọn) |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp văn phòng thập niên 70 dải cửa băng ngang 60 m + Nhà xe 6 sàn hở dốc xoắn tròn 18 m có xe màu + Ki-ốt vé 6 m, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp cửa băng ngang + Nhà xe 6 sàn dốc xoắn** | **Nhìn 1 giây ra ngay "nhà xe tầng chồng", báo trước cảnh sập bánh kếp ở 393 px** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Khách sạn tháp + Bãi xe khung lộ | Thiếu dốc xoắn làm nhà xe giống văn phòng thấp; lưới cửa trùng L27 | 4 | 4 | 4 | 4 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Toà bưu điện + Nhà xe kín mặt | Tường kín che 6 tầng sàn & xe màu, mất tín hiệu bánh kếp | 3 | 4 | 4 | 4 | **15/20** | Không chọn |

**Lý do chọn PA1:**
1. **Nhận diện chủ đề "Car Park" & hứa hẹn cảnh sập bánh kếp tức thì:** 6 tấm sàn hở xếp chồng đều nhau (`3 m/tầng`), điểm xuyết xe đồ chơi đỏ/vàng/xanh trên từng sàn và đường dốc xoắn tròn đặc trưng ở đầu xa `+x` khiến người chơi nhìn phát muốn xô tháp `O` đè dọc ngay lập tức.
2. **Tách biệt bản sắc thị giác với L27 & L28:** Dải cửa sổ băng ngang đậm xen dải bê tông sáng kiểu thập niên 70 của `O` tạo nhịp ngang cực thanh thoát, đối lập hoàn toàn với ô vuông L27 và ống công nghiệp L28.
3. **Loại PA2 & PA3:** PA2 thiếu biểu tượng dốc xoắn; PA3 bịt kín mặt đứng làm mất hoàn toàn cảnh 6 sàn xếp chồng.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### O · Tháp văn phòng thập niên 70 — Tâm `(−10.0, 0.0)`, cao **60.0 m**, ~145 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Tầng trệt mở (4 cột góc) | `0.0 → 8.0` | `9.0 × 9.0`, cột góc `2.0 × 2.0` | Bê tông **`pierTnt = 2`**, `BaseRule n = 2` → 4 TNT `+x` đổ dọc `+x` |
| Thân tháp cửa băng ngang | `8.0 → 57.0` | `9.0 × 9.0` | Bê tông xám sáng xen dải cửa kính ngang sẫm liên tục |
| Hộp kỹ thuật mái | `57.0 → 60.0` | `5.8 × 5.8` | Bê tông xám đậm hơn thân |

### C · Nhà xe 6 sàn hở + Dốc xoắn — Tâm `(6.5, 0.0)`, cao **18.0 m**, ~210 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| 6 sàn mỏng hở trên cột tròn | `0.0 → 18.0` (`6 × 3 m`) | `18.0 × 11.0` (khe `O–C = 3.0 m`) | Bê tông **`weak-tip`** (sàn rời theo tầng, gộp tấm lớn + ít cột để tổng màn `≤ 450` khối thay vì 468 khối web cũ) |
| Đường dốc xoắn tròn đầu `+x` | `0.0 → 18.0` | Gắn đầu `+x` (trong biên `18 m` hoặc `r ≈ 2.2 m`) | Tạo dấu ấn thị giác "bãi đỗ xe" rõ nét ở `393 px` |
| Xe đồ chơi màu trên sàn | Trên các sàn `0..18 m` | ~12–16 xe nhỏ | Decor nhẹ có vật lý (`≤ 3 %` khối lượng) hoặc decor không vật lý nếu sát ngưỡng 450 khối (§8) |

### V · Ki-ốt vé — Tâm `(4.0, 11.0)`, cao **6.0 m**, ~20 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Ki-ốt vé có mái đua nhỏ | `0.0 → 6.0` | `5.0 × 4.0` (khe `C–V = 3.5 m`) | Bê tông nhỏ (`~5 %` khối lượng, không bắt dọn) |

## 3. Bảng màu & vật liệu (sRGB, chặng bê tông)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Tháp văn phòng O | `concrete` / `glass` | Dải BT `#E2E8F0` · băng cửa `#334155` · cột `#94A3B8` | Nhịp sọc ngang rõ nét ở `393 px` |
| Nhà xe C & Dốc xoắn | `concrete` | Sàn/dốc `#CBD5E1` · cột tròn `#94A3B8` · vạch kẻ sáng | Đủ sáng để bật hàng xe màu |
| Xe đồ chơi trên sàn | Decor màu | `#EF4444` `#F59E0B` `#3B82F6` `#10B981` `#EC4899` | Điểm nhấn vui mắt khi văng ra lúc sập bánh kếp |
| Ki-ốt V | `concrete` / `glass` | Thân `#D6D3D1` · mái `#64748B` · kính `#7DD3FC` | Gọn nhẹ ở tiền cảnh |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi (`Pad (−1, 2) r = 19 m`):** `O = 14.98 m`, `C = 18.12 m`, `V = 13.31 m ≤ 19 m` (0 vi phạm bãi; khe `O–C = 3.0 m`, `C–V = 3.5 m`).
- **Ngân sách khối & khung Plan (§8):** C gom tấm sàn lớn + ít cột tròn để tổng màn `≤ 450` khối; kiểm khung mép phải `C` (`x = +15.5`) ở góc 45° — nếu sát `x 0.95` thì dịch cụm sang `x −1 m` trước khi hạ chiều cao `O`.
- **Mục tiêu phê:** Đảm bảo `≥ 5/6` sàn của `C` sập bánh kếp trong `≤ 3 s` sau va chạm và `≥ 7/10` lượt lời giải thắng ngay Đợt 1.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp sọc ngang 60 m + 6 sàn hở chứa xe màu + dốc xoắn tròn đọc ngay trong 1 giây |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Dải cửa băng ngang, đường dốc xoắn tròn, 6 tầng sàn hở có xe màu |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | O 60 m cân đối tuyệt đẹp với nhà xe trải dài 18×18 m và ki-ốt 6 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Tổ hợp đô thị thập niên 70 mạch lạc, tươi sáng, cực hợp vai màn nghỉ |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng L29 trong Unity |
