# U12 · Tiered Pagoda (Slot 12 · L12) — Hồ sơ bản vẽ kiến trúc (U-88 · P2 · U-59 · U-76)

Nguồn spec: `unity/levels-gd/U12/1-GD-SPEC.md` (U-83 / U-76, bậc Thường N, toà đặt thẳng trên đất, vật liệu chắc, 24 TNT).
Bãi vàng: tâm `(0, −1)`, bán kính `r = 18 m` (góc xa nhất: `H (14.0, −11.5)` ≈ `17.5 m ≤ 18 m`).

## 1. Bộ ảnh bản vẽ (mặt đứng `1 m = 15 px`, mặt bằng `1 m = 16 px`)
| File | Nội dung |
|---|---|
| `tiered-pagoda-concept.png` | Phối cảnh diorama 3/4 nắng sáng: tháp chùa 5 tầng mái cong ngói đỏ sẫm trên bệ đá thấp + điện thờ rộng bên phải + lầu chuông 4 cột gạch phía trước-trái |
| `tiered-pagoda-elevation.png` | **Mặt đứng phương án chọn (PA1)**, tỷ lệ `1 m = 15 px`: tháp P `45 m` (bệ đá `2 m` + 5 tầng mái cong × `7.5 m` + chóp kim nhiều vòng `5.5 m`) + điện thờ H `15 m` + lầu chuông B `16 m` |
| `tiered-pagoda-elevation-opt1.png` | Mặt đứng PA1 (**CHỌN**): tháp chùa 5 tầng mái cong (`LANDMARKS.md #5`) + điện thờ H + lầu chuông B |
| `tiered-pagoda-elevation-opt2.png` | Mặt đứng PA2 (so sánh P2): tháp 7 tầng mảnh trên sân đá + cổng tam quan phía trước |
| `tiered-pagoda-elevation-opt3.png` | Mặt đứng PA3 (so sánh P2): lâu đài mái cong trên bệ đá dốc kiểu thành quách + 2 tháp canh nhỏ |
| `tiered-pagoda-plan.png` | Mặt bằng tỷ lệ `1 m = 16 px`: tháp P `(−6, −7)` có 2 hướng đổ đúng `+X → H (8, −7)` và `+Z → B (−6, 8)`, TNT đợt 1/2, kiểm toán bãi `r = 18 m` & `occ45` |

## Phương án chọn

**Chọn: Phương án 1 (PA1 — Tháp chùa 5 tầng mái cong ngói đỏ + Điện thờ H + Lầu chuông B, `20/20`).**

| Phương án | Cảm hứng `LANDMARKS.md` | Cấu trúc bài học | Vật liệu đúng chặng | Đồ sộ theo chiều cao | Hợp cảm giác thẻ | Tổng | Kết quả |
|---|---|---|---|---|---|---|---|
| **PA1 (`-opt1.png`) · Tháp chùa 5 tầng + điện thờ + lầu chuông** | **#5 Tháp chùa nhiều tầng mái cong** | **5** | **5** | **5** | **5** | **20/20** | **CHỌN** |
| PA2 (`-opt2.png`) · Tháp 7 tầng mảnh + cổng tam quan | #5 biến thể mảnh | 4 | 5 | 4 | 2 | **15/20** | So sánh |
| PA3 (`-opt3.png`) · Lâu đài thành quách bệ đá dốc | Biến thể thành quách | 3 | 4 | 4 | 3 | **14/20** | Không chọn |

**Lý do chọn PA1:**
1. **Dáng 5 tầng mái cong rõ ràng ở `393 px`:** tỷ lệ 5 mái rộng (`+1.5 m` mỗi bên) giúp người chơi cảm nhận ngay sức nặng trên đầu tháp — khớp trực tiếp bài học *"Heavy roofs fall far: pick the side"*.
2. **Hai hướng đổ tự do cực phê (`+X` hoặc `+Z`):** đặt 2 toà đích riêng (điện thờ H bên `+X`, lầu chuông B phía `+Z`) cho người chơi tự chọn hướng nghiêng tháp, còn rải 4 mặt thì tháp sụt thẳng tại chỗ.
3. **Loại PA2 & PA3:** PA2 7 tầng mảnh khó đọc ở màn điện thoại nhỏ và thiếu toà đích thứ 2; PA3 bệ đá dốc rộng `15 m` cản nghiêng đổ xa.

## 2. Kích thước dựng hình (mét) cho builder U-83 (theo PA1 chọn, đặt trên đất U-76)

### P · Tháp chùa 5 tầng (`g7uPagoda`) — Tâm `(−6.0, −7.0)`, cao **45.0 m**, ~130 khối
| Tầng / Phần | `y0 → y1` (m) | Kích thước X × Z (m) | Vật liệu & vai | Nhóm `bg` |
|---|---|---|---|---|
| Nền đá bậc cấp | `0.0 → 2.0` | `10.5 × 11.5` (đặt thẳng `y = 0`) | Khối `bk` hp nâng thấp `2 m` (tông đá xám ấm `#BDB5A6`) | `bgP0` |
| 5 tầng thân & mái nặng | `2.0 → 39.5` | 5 tầng × `7.5 m`; thân thu `9.0 → 5.2 m`; mỗi hộp mái rộng hơn thân `+1.5 m`/bên | Lõi `g7uBkCore` ẩn (3×3 cột, × mass nhẹ) + 5 tầng mái gỗ ngói nặng + lan can gỗ + đầu đao cong (decor) | `bgP1..P3` (rời mỗi 2 tầng → tách lớp khi chạm đất) |
| Chóp kim loại nhiều vòng | `39.5 → 45.0` | Trụ `icyl` decor + 6 vòng đồng | Decor đỉnh nhẹ, giữ silhouette `45 m` | gắn `bgP3` |

### H & B · Điện thờ và Lầu chuông — Cao **15 m / 16 m**, ~60 + 40 khối
| Toà | Tâm `(x, z)` | Mặt bằng (m) | Cao (m) | Vật liệu & vai |
|---|---|---|---|---|
| H · Điện thờ | `(8.0, −7.0)` | `12.0 × 9.0` (dài theo `z`, đỡ cả đống mái) | `0 → 10` tường + `10 → 15` mái cong | Gạch trát + mái gỗ ngói đỏ; tự phá cần 4–6 TNT, bị P đè thì sập trọn |
| B · Lầu chuông | `(−6.0, 8.0)` | `7.0 × 8.0` | `0 → 10` (4 cột gạch) + `10 → 16` mái nặng + chuông đồng | 4 cột gạch (2–3 TNT chân cùng phía đổ) hoặc đích cho P đổ `+Z` |

## 3. Bảng màu & vật liệu (sRGB, chặng gỗ + gạch)
| Bộ phận | Key vật liệu | Mã màu gợi ý (hex) | Ghi chú |
|---|---|---|---|
| Nền đá bậc cấp | `stone` / `bk` | `#BDB5A6` | Đặt thẳng cát `y = 0` |
| Tường thân tháp & điện thờ | `bk` (trát kem) | `#EAE2D0` | Tách biệt rõ với 5 tầng mái đỏ sẫm |
| 5 tầng mái cong & mái H/B | `g7uRoof` / `g7uShin` | `#A6342C` | Ngói đỏ trầm Á Đông, lì không lóa |
| Lan can, cột gỗ, cửa | `wd` / decor | `#8C532B` / `#5C3A22` | Tạo nhịp dọc ấm áp từng tầng |
| 4 cột lầu chuông B | `bk` | `#B8523A` | Gạch đỏ đọc ngay là đích phá 2–3 TNT |
| Chóp kim & chuông đồng | decor | `#C49A3E` / `#8C6A30` | Điểm nhấn đỉnh 45 m |

## 4. Lưu ý dựng cho Claude (U-83)
- **Tách lớp 5 tầng mái trên PhysX:** dùng hộp mái phẳng rộng hơn thân `1.2–1.5 m`/bên (nặng), nhóm bond rời mỗi 2 tầng; nếu các hộp mái kẹt chồng nhau khi rơi, thu gọn độ nhô vật lý về `+1.0 m` (giữ mái cong decor rộng `+1.6 m`).
- **Kiểm 2 phương án thắng & bài sai:** P đổ `+X` đập H (10/10), P đổ `+Z` đập B (5/5), rải 8 TNT đều 4 mặt chân P → P sụt thẳng, `< 70 %` sau Đ1.
- **Tổng khối:** ~230 khối (`≤ 450`), 0 keep/barrels, 0 tên thật/logo.

## 5. Chấm kiến trúc bản vẽ (U-59 · RULES §4)
| Tiêu chí RULES §4 | Điểm | Nhận xét |
|---|---|---|
| Đọc được ở cỡ điện thoại (393 px) | **5/5** | 5 tầng mái đỏ sẫm tương phản mạnh với thân kem & nền trời xanh |
| Chi tiết đặc trưng (≥ 3) | **5/5** | Mái cong đầu đao 5 tầng, lan can gỗ quanh tầng, chóp kim nhiều vòng + lầu chuông treo chuông đồng |
| Tỷ lệ & đồ sộ theo chiều cao | **5/5** | Tháp 45 m (≥ 45 m chặng gạch), điện 15 m, lầu chuông 16 m |
| Không phải đồ chơi / hộp xếp | **5/5** | Kiến trúc chùa cổ Đông Á (`LANDMARKS.md #5`), khác hẳn L1 Pillar Stage |
| Ảnh game khớp bản vẽ | *Chờ U-83* | Chấm chính thức ở U-51 sau khi Claude dựng trong Unity |
