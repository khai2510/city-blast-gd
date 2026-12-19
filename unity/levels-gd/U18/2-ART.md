# U18 · Gate Keep (Slot 18 · L18 · KHÓ) — Hồ sơ bản vẽ kiến trúc (U-91 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U18/1-GD-SPEC.md` (U-83 / U-76 / U-19, bậc **Khó (H)** — luật `layer7` `n = 2` trên 4 trụ góc đá, toà đặt thẳng trên đất, 28 TNT).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (kiểm toán góc xa nhất: `G1/G2 (±15, −7)` = **`16.16 m ≤ 18 m`**, `T (±5, −6)` = `7.07 m`; `0` chồng khối).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `gate-keep-concept.png` | Phối cảnh diorama 3/4 nắng sáng: tháp cổng thành Trung cổ đá xám ấm đặt trên 4 trụ góc đá to dày, lối vòm nhọn lớn có song sắt portcullis xuyên qua, 4 tháp canh góc con + lỗ châu mai, mái chóp slate cao cắm cờ đuôi nheo trơn (không huy hiệu); hai bên là 2 nhà gác gạch đỏ mái ngói |
| `gate-keep-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 15 px`: tháp cổng đá T `46 m` (`0–13` 4 trụ góc đá `layer7` 3×3 m + lối vòm 4 m, `13–34` thân đá châu mai, `34–46` mái chóp slate) + 2 nhà gác `G1/G2` `16 m` |
| `gate-keep-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp cổng thành Trung cổ có 4 trụ góc đá + lối vòm song sắt + 4 tháp canh góc + 2 nhà gác |
| `gate-keep-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp cổng cầu đá trên sông mái bằng + 2 nhà thu thuế |
| `gate-keep-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): khải hoàn môn đá gắn tháp chuông đỉnh + 2 doanh trại |
| `gate-keep-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: lối vòm chạy theo trục `z`, **4 trụ góc đá `3×3 m` (`layer7 n = 2` cần 2 đợt × 3 TNT/trụ)**, hướng đúng `+x → G2` (thấy ngay) hoặc xoay `−x → G1`, `±z` trống |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp cổng thành Trung cổ 4 trụ góc đá + lối vòm song sắt + mái chóp slate 4 tháp canh góc + 2 Nhà gác gạch, `20/20`).**

| Phương án | Cảm hứng kiến trúc | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp cổng thành Trung cổ + 2 nhà gác** | **Tháp cổng thành đá Trung cổ (khác hẳn tường bao L8)** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp cổng cầu đá mái bằng + 2 nhà thu thuế | Kém đồ sộ phần đỉnh | 5 | 5 | 3 | 3 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Khải hoàn môn đá + tháp chuông + 2 doanh trại | Dáng ghép không tự nhiên | 4 | 4 | 3 | 3 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Dạy trực quan điểm chịu lực `layer7` không cần chữ:** khoảng trống lối vòm 4 m ở giữa loại bỏ mọi mục tiêu đánh giữa, tự nhiên gom mắt người chơi vào **4 trụ góc đá vuông `3×3 m`** siêu dày màu đá xám đậm ở 4 chân tháp.
2. **Đậm chất màn KHÓ (vignette tím):** khối đá xám ấm cao `46 m` + 4 tháp canh nhô góc + mái chóp slate cao vút nổi bật đầy uy lực trên nền tím màn Hard (Slot 18).
3. **Loại PA2 & PA3:** PA2 đỉnh bằng cắt mất điểm nhấn silhouette ở `393 px`; PA3 phải chồng thêm tháp chuông phụ trên khải hoàn môn nên tỷ lệ gượng.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### T · Tháp cổng thành đá (`g7uGateKeep`) — Tâm `(0.0, −2.0)`, cao **46.0 m**, ~125 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| 4 trụ góc đá `layer7` (`g7uGkPier`) | `0.0 → 13.0` | 4 trụ `3.0 × 3.0 m` ở 4 góc của `10.0 × 8.0 m` (lối vòm giữa rộng `4.0 m`, `x = −2..2`) | Key riêng `g7uGkPier` trong `rules.layer7.keys` (`n = 2`, mỗi đợt tối đa −½ hp; `pierTnt = 3`/đợt). **Đợt 1 nứt (còn ½ hp), đợt 2 gãy!** | `bgT0` (4 trụ góc) |
| Xà vòm & thân cổng thành đá | `12.0 → 34.0` | `10.0 × 8.0` | Lõi đá/gạch ẩn `g7uGkCore` + vỏ đá xám ấm + lỗ châu mai + song sắt portcullis (decor trong vòm) | `bgT1..T2` |
| 4 tháp canh góc & mái chóp slate | `34.0 → 46.0` | Mái chóp cao `12.0 m` + 4 tháp con góc nhô | Nhóm mái nặng + cờ đuôi nheo trơn không huy hiệu (decor) | `bgT3` |

### G1, G2 · Hai nhà gác gạch (`g7uBrickHouse`) — Cao **16.0 m**, ~48 khối/nhà
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao tường → mái (m) | Vật liệu & vai |
|---|---|---|---|---|
| G1 · Nhà gác trái (`−x`) | `(−11.5, −2.0)` | `7.0 × 10.0` (khe từ T = `3.0 m`) | `0 → 12.5` tường + `12.5 → 16.0` mái | Gạch `weak-tip` (`pierTnt = 3`), dọn đợt 3 (3 TNT) |
| G2 · Nhà gác phải (`+x`) | `(11.5, −2.0)` | `7.0 × 10.0` (khe từ T = `3.0 m`) | `0 → 12.5` tường + `12.5 → 16.0` mái | Gạch `weak-tip`, T đổ `+x` ở đợt 2 đè sập trọn |

## 3. Bảng màu & vật liệu (sRGB, chặng gạch + đá)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| 4 trụ góc `layer7` T | `g7uGkPier` (`tx-stone`) | `#7A7468` | Đá tảng dày sẫm hơn thân để đọc ngay độ cứng; **tối/nứt rõ khi `hp <= 0.55 hp0`** |
| Thân tháp cổng đá T | `stone` / `g7uGkCore` | `#9B9385` | Đá xám ấm, lõi vỡ ra mảnh đá xám sáng |
| Mái chóp & 4 tháp canh con | decor (`slate`) | `#465466` / `#3D4B5C` (lì) | Cờ đuôi nheo cam-vàng trơn `#D97706` (0 huy hiệu) |
| Song sắt portcullis | decor (`steel`) | `#334155` | Treo nửa trên lối vòm 4 m |
| Nhà gác G1 / G2 & mái ngói | `bk` / `g7uShin` | `#B8523A` · `#C86042` / ngói `#9A422B` | Gạch ấm tương phản mạnh với tháp đá xám lạnh |

## 4. Lưu ý dựng & kiểm toán hình học cho Claude (U-83)
- **Kiểm toán bãi & khe:** `Pad (0, −1) r = 18 m` — `G1/G2 = 16.16 m`, `T = 7.07 m` (0 vi phạm bãi, 0 chồng khối; khe `T–G1 = T–G2 = 3.0 m`).
- **Chống che khuất 45°:** Mặt bằng `10 × 8 m` (chênh 2 m) giữ 2 trụ góc mặt `+x` lệch hẳn đường tia 45°, lộ `100 %` ở góc mở màn.
- **Phản hồi thị giác trụ nứt sau Đợt 1 (`§8`):** `HybridCasualToy.shader` đã có `_Dmg` theo `hp / hp0`; ở lượt `U-43` cho L18, Gemini sẽ bảo đảm `g7uGkPier` hiện vết tối/nứt rõ rệt ở mức `dmg = 0.5` để người chơi đọc ngay "trụ đã nứt, nổ tiếp chỗ này!".

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | Tháp cổng đá có lối vòm xuyên suốt & 4 trụ góc dày nổi rõ cạnh 2 nhà gác gạch đỏ |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Lối vòm nhọn có song sắt portcullis, 4 tháp canh góc + lỗ châu mai, mái chóp slate cờ đuôi nheo trơn |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | T 46 m (≥ 45 m chặng gạch+đá), G1/G2 16 m cân đối |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc cổng thành đá Trung cổ uy nghi, phân biệt hoàn toàn với pháo đài tường bao L8 |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
