# U13 · Deco Steps (Slot 13 · L13) — Hồ sơ bản vẽ kiến trúc (U-88 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U13/1-GD-SPEC.md` (U-83 / U-76, bậc Thường N — màn domino trước Khó L14, toà đặt thẳng trên đất, 24 TNT).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (góc xa nhất: `D1 (−15.0, −8.5)` ≈ `16.8 m ≤ 18 m`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `deco-steps-concept.png` | Phối cảnh diorama 3/4 nắng sáng: 3 toà chọc trời gạch Art Deco bậc thang cao dần từ phải sang trái (`50 / 38 / 28 m`), gờ đá kem, dải cửa sổ dọc, vương miện tia nắng & kim đỉnh + lối tàu điện nhỏ phía trước |
| `deco-steps-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 15 px`: `D1 50 m` (3 bậc lùi `30 / 42 / 50 m` + vương miện), `D2 38 m`, `D3 28 m`, lối tàu điện `S 5 m` |
| `deco-steps-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): 3 toà Art Deco bậc thang cao dần thành hàng (`LANDMARKS.md #2`) |
| `deco-steps-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): 1 toà Deco `50 m` + 2 nhà văn phòng gạch thấp cửa sổ lồi |
| `deco-steps-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): khách sạn Deco mặt cong + 2 toà nhỏ biển trống |
| `deco-steps-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: hàng domino trục `+X` (`D1 → D2 → D3`), khe `2.5 m` & `3.5 m`, 5 TNT mặt `+X` D1, camera `45° (+X, +Z)` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Ba toà Art Deco gạch bậc thang cao dần `50 / 38 / 28 m` + lối tàu điện `5 m`, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · 3 toà Deco bậc thang cao dần** | **#2 Toà chọc trời Art Deco bậc thang** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · 1 tháp Deco + 2 nhà văn phòng thấp | #2 một phần | 4 | 5 | 4 | 3 | **16/20** | So sánh |
| PA3 (`-opt3.png`) · Khách sạn mặt cong + 2 nhà biển trống | Biến thể cong | 3 | 4 | 4 | 3 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Nhịp bậc thang domino đọc trong `< 1 giây`:** đường chéo chiều cao `50 → 38 → 28 m` tự chỉ rõ trình tự *"Knock the tallest into the next one"* mà không cần lời nhắc.
2. **Sập từng tầng lùi cực phê:** mỗi bậc lùi có kệ đá kem là một nhóm bond riêng (`Shelf`), khi D1 đè D2 và D2 đè D3, từng tầng lùi gãy trượt nối tiếp trong ~3–4 giây.
3. **Loại PA2 & PA3:** PA2 hai toà sau thấp bằng nhau (`~21 m`) làm mất cú domino 3 nhịp; PA3 mặt cong khó dựng sạch bằng khối gạch trên Unity và kém độ sắc nét ở `393 px`.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### D1, D2, D3 · Bộ 3 toà Art Deco bậc thang (`g7uDecoTower`) — Tổng ~310 khối
| Toà | Tâm `(x, z)` | Mặt bằng đế (m) | Các bậc lùi `y0 → y1` (m) | Vật liệu & vai |
|---|---|---|---|---|
| **D1 · Cao nhất** | `(−10.0, −3.0)` | `10.0 × 11.0` | `0–30` (`10×11`) → `30–42` (`7.6×8.6`) → `42–50` (`5.2×6.2`) + vương miện/kim decor | Lõi `g7uBkCore` 3×3 cột, vỏ gạch nâu-vàng `#C87A4B`, 3 kệ đá kem `Shelf` nhóm bond riêng; 5 TNT mặt `+X` đổ `+X` |
| **D2 · Giữa** | `(2.0, −3.0)` | `9.0 × 10.0` (khe từ D1 = `2.5 m`) | `0–24` (`9×10`) → `24–33` (`6.8×7.8`) → `33–38` (`4.8×5.8`) | Gạch vàng ấm `#D89858` (tách tông D1/D3), hp lõi đích vừa để D1 đè ngã `+X` ≥ 70–80 % lượt |
| **D3 · Phải** | `(12.0, −2.5)` | `8.0 × 9.0` (khe từ D2 = `3.5 m`) | `0–18` (`8×9`) → `18–24` (`6.0×7.0`) → `24–28` (`4.2×5.2`) | Gạch đất nung `#B85B3C`, đích domino cuối (còn đứng thì 2–3 TNT dọn) |

### S · Lối vào tàu điện / sạp báo (đồ phụ tính điểm) — Tâm `(4.0, 8.0)`, ~6 khối
| Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai |
|---|---|---|---|
| Bệ gạch + khung mái vòm sắt | `0.0 → 5.0` | `4.0 × 3.0` | Gạch trầm + vòm sắt xanh xám `#506A78` (biển trống, 0 chữ); đích phụ nếu D1 đổ lệch `+Z` |

## 3. Bảng màu & vật liệu (sRGB, chặng gỗ + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Gạch D1 / D2 / D3 | `bk` / `g7uBkCore` | `#C87A4B` · `#D89858` · `#B85B3C` | 3 sắc gạch Art Deco đầu thế kỷ 20 tách rõ 3 khối |
| Gờ đá kem & bậc lùi (`Shelf`) | `stone` / `a1mdB` | `#EFE7D6` | Viền bậc rõ nét ở 393 px |
| Dải cửa sổ dọc | `glass` / decor | `#3B5266` | Sọc dọc nhấn chiều cao toà |
| Vương miện tia nắng & kim | decor | `#E6D2A2` / `#8C6A2E` / `#606E7B` | Điểm nhấn silhouette `50 m` |
| Lối tàu điện S | `bk` / decor | `#9A523B` / `#506A78` | Sạch chữ thật/biển hiệu |

## 4. Lưu ý dựng cho Claude (U-83)
- **Kiểm khung Plan `1080×1920` (toà cao nhất lô):** D1 `50 m` (+ kim decor); nếu chạm `y > 0.90`, hạ theo đúng ưu tiên spec §7: `D1 50 → 46 m`, `D2 38 → 35 m`, giữ nguyên bố cục và khe `2.5 / 3.5 m`.
- **Cân domino D1 → D2 trên Unity:** nếu gạch Unity làm D2 đứng lì khi D1 đập vào, hạ hp lõi `D2`/`D3` (toà đích) trước; không thu khe `< 2.5 m`.
- **Tổng khối:** ~316 khối (`≤ 450`), 0 keep/barrels, 0 tên thật/chữ biển hiệu.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 3 khối bậc thang 3 sắc gạch xếp hàng giảm dần cực dễ đọc |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Tầng lùi gờ đá kem, dải cửa sổ dọc giữa trụ gạch nổi, vương miện tia nắng + lối tàu điện |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | D1 50 m (cao nhất chặng gạch), D2 38 m, D3 28 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Phong cách chọc trời Art Deco gạch cổ điển (`LANDMARKS.md #2`) |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
