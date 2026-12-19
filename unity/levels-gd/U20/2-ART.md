# U20 · Twin Spire Minster (Slot 20 · L20 · BOSS) — Hồ sơ bản vẽ kiến trúc (U-91 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U20/1-GD-SPEC.md` (U-83 / U-76, bậc **BOSS** đầu tiên của game — banner BOSS, vignette cam, thưởng `100` xu, gộp xoay camera + toà xanh bảo vệ + 2 tháp, toà đặt thẳng trên đất, 30 TNT).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (kiểm toán góc xa nhất: `K (±5, 16)` = **`17.72 m ≤ 18 m`** [sát biên `0.28 m` — có dự phòng `9×5 m` ở `z = 12.5` → `14.23 m`], `N (±6, −15)` = `15.23 m`, `W1/W2 (±8.5, 8)` = `12.38 m`; `0` chồng khối).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `twin-spire-minster-concept.png` | Phối cảnh diorama 3/4 nắng sáng: nhà thờ lớn Gothic đá kem 2 tháp chuông cao đối xứng có trụ đỡ góc bậc thang, 3 cửa vòm nhọn & cửa sổ hoa hồng tròn giữa mặt tiền, 2 chóp nhọn 8 cạnh rỗng có móc trang trí & tháp con góc; phía sau là lòng nhà thờ dài mái slate dốc có hàng trụ bay hai bên; ngay trước cửa là ngôi trường học XANH 2 tầng |
| `twin-spire-minster-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 15 px`: 2 tháp `W1, W2` `46 m` (`0–32` thân + `32–38` tầng chuông nặng + `38–46` chóp 8 cạnh) + lòng `N` `24/28 m` + trường XANH `K` `10 m` |
| `twin-spire-minster-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): nhà thờ lớn Gothic 2 tháp chuông + cửa hoa hồng + lòng trụ bay + trường XANH (`keep`) |
| `twin-spire-minster-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): toà thị chính 2 tháp đồng hồ + hội trường dài + thư viện xanh (`keep`) |
| `twin-spire-minster-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): tu viện 2 tháp chuông mái ngói + nhà dài + nhà khách xanh (`keep`) |
| `twin-spire-minster-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: ghi rõ **mặt khuất `−z` của CẢ 2 THÁP `W1 & W2` là hướng đúng (cần xoay ¼ vòng `+X,+Z → +X,−Z`)**, bài sai mặt tiền `+z` đổ vào **trường XANH `K (0, 13)` → OOPS!** |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Nhà thờ lớn Gothic 2 tháp chuông đá kem có cửa sổ hoa hồng & chóp 8 cạnh + Lòng nhà thờ trụ bay + Trường XANH, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Nhà thờ lớn Gothic 2 tháp + lòng trụ bay + trường xanh** | **Nhà thờ lớn Gothic mặt tiền 2 tháp châu Âu (biểu tượng Boss)** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Toà thị chính 2 tháp đồng hồ + hội trường + thư viện xanh | Kém chất đại công trình Boss | 4 | 5 | 4 | 2 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Tu viện 2 tháp mái ngói + nhà dài + nhà khách xanh | Ít chi tiết nhận diện 393 px | 4 | 4 | 3 | 3 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Xứng tầm BOSS đầu tiên (Slot 20):** dáng nhà thờ lớn Gothic 2 chóp nhọn 8 cạnh + cửa sổ hoa hồng tròn + hàng trụ bay dọc lòng nhà thờ tạo cảm giác hoành tráng ngay ở màn hình `393 px`, hoàn toàn khác biệt với 19 màn trước (không sao chép một công trình cụ thể, không tên thật).
2. **Đọc đúng bài toán 2 tháp + xoay + bảo vệ:** mặt tiền `+z` lộng lẫy nhất với cửa hoa hồng lại đặt sát ngôi trường XANH `K` (`khe 2 m`) — bẫy tâm lý cực tốt buộc người chơi phải xoay ¼ vòng ra mặt khuất `−z` và đánh đồng thời cả 2 tháp ngửa đè lòng nhà thờ `N`.
3. **Loại PA2 & PA3:** PA2 dùng đồng hồ đôi dễ lặp ngôn ngữ L11; PA3 thiếu cửa hoa hồng & hàng trụ bay nên khối nhìn đơn điệu, chưa đạt tầm Boss.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### W1, W2 · Hai tháp chuông Gothic (`g7uMinsterTower`) — Tâm `(−5.0, 4.0)` & `(5.0, 4.0)`, cao **46.0 m**, ~90 khối/tháp
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Tầng trệt mở & thân tháp đá kem | `0.0 → 32.0` | `7.0 × 8.0` (đặt thẳng `y = 0`, khe giữa 2 tháp = `3.0 m`) | Tầng trệt mở 3×3 trụ: 4 trụ góc đá (`pierTnt = 4`, **không `layer7`**) + trụ giữa (`stiff-tip`, `n = 1`), thân gạch lõi ẩn `g7uMnCore` + vỏ đá kem trụ đỡ bậc thang | `bgW0..W1` |
| Tầng chuông nặng | `32.0 → 38.0` | `7.4 × 8.4` | Nhóm bond riêng **nặng** (vỡ tung khi đập xuống mái lòng N) + 2 vòm chuông cao | `bgW2` (rời riêng) |
| Chóp nhọn 8 cạnh & 4 tháp con góc | `38.0 → 46.0` | Cao `8.0 m`, thu nhọn đỉnh `46.0 m` | Decor đá phiến + gân đá có móc trang trí (crocket) + 4 tháp con góc | gắn `bgW2` |
| Mặt tiền nối khe & cửa sổ hoa hồng | `0.0 → 28.0` | Bắc qua khe `x = −1.5..+1.5` (`3.0 m`) | **Chỉ là decor không vật lý** gắn W1/W2 (cửa sổ hoa hồng tròn + 3 cửa vòm nhọn) để giữ khe độc lập cho 2 tháp | decor |

### N · Lòng nhà thờ dài (`g7uMinsterNave`) — Tâm `(0.0, −8.0)`, cao **24.0 m** (mái tới **28.0 m**), ~95 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Thân lòng nhà thờ & hàng trụ bay | `0.0 → 22.0` tường + `22.0 → 28.0` mái slate | `12.0 × 14.0` (dài theo trục Z, khe từ W1/W2 = `1.0 m`) | Gạch `stiff-tip` có hàng trụ hai bên; mỗi tháp đổ `−z` đè sập một nửa N → cần cả 2 tháp ngửa `−z` mới sập trọn |

### K · Trường học XANH bảo vệ (`keep`) — Tâm `(0.0, 13.0)`, cao **10.0 m**, ~35 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Trường học 2 tầng xanh ngọc | `0.0 → 7.6` tường + `7.6 → 10.0` mái | `10.0 × 6.0` (khe từ W1/W2 = `2.0 m`) | `keep` (`keepMax = 0.05`, `keep.name = "the school"`). Dự phòng `9.0 × 5.0` ở `z = 12.5` nếu bãi sát biên |

## 3. Bảng màu & vật liệu (sRGB, chặng gạch + đá)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Hai tháp W1 / W2 & trụ bay | `stone` / `g7uMnCore` | `#E4DAC6` / trụ đỡ `#D2C6AE` | Đá vôi kem ấm sang trọng dưới ánh vignette cam Boss |
| Cửa sổ hoa hồng | decor | Kính `#3B5B78` + nan vàng `#E6B84C` | Đọc rõ điểm nhấn mặt tiền ở 393 px |
| Chóp 8 cạnh & mái lòng N | decor (`slate`) | `#4A586A` / `#465466` (lì) | Khử lóa bạc, gân đá `#E4DAC6` |
| Tường lòng nhà thờ N | `bk` / `bkw` | `#B8644E` | Gạch cổ trầm tương phản với hàng trụ bay đá kem |
| Trường XANH bảo vệ K | `keep` (`isKeep`) | Giữ nguyên shader xanh `isKeep` | Tương phản cực mạnh trước mặt tiền đá kem |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi & khe:** `Pad (0, −1) r = 18 m` — `K (±5, 16) = 17.72 m` (chỉ dư `0.28 m` — nếu bản dựng thật trượt bãi ở `U-52`, dùng ngay phương án dự phòng trong spec: `K 9×5 m` ở `z = 12.5` → `14.23 m`), `N = 15.23 m`, `W1/W2 = 12.38 m` (0 chồng khối; khe `W1–W2 = 3.0 m`, `W–N = 1.0 m`, `W–K = 2.0 m`).
- **Mặt khuất `−z` & kiểm khung `keep`:** Sau khi xoay ¼ vòng sang `+X,−Z`, mặt `z−` của cả `W1` và `W2` lộ `100 %`; kiểm tra kỹ `K` ở `z = 13` trong khung Plan `1080×1920` (nếu `K` chạm mép dưới `y < 0.10`, báo kích hoạt `U-89`).
- **Cờ Boss & tổng khối:** Đảm bảo exporter ghi `boss: true`, `tier: "B"` để bật banner BOSS + vignette cam + thưởng `100` xu; giữ tổng khối `≈ 300` (`≤ 450`).

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Hai chóp nhọn 46 m + cửa hoa hồng + lòng nhà thờ mái slate & trường XANH đọc tức thì |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Cửa sổ hoa hồng tròn + 3 cửa vòm nhọn, 2 chóp 8 cạnh có móc & tháp con góc, hàng trụ bay dọc lòng N |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | 2 tháp 46 m, lòng 24/28 m, trường 10 m — tỷ lệ đại công trình Boss rất uy nghi |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc Gothic châu Âu kinh điển, hoàn toàn phi-sao-chép (0 tên thật/logo) |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
